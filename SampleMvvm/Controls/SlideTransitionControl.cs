using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace SampleMvvm.Controls;

/// <summary>
/// A <see cref="ContentControl"/> that slides between content values. When the
/// <see cref="ContentControl.Content"/> changes, the outgoing content slides off
/// one edge while the incoming content slides in from the opposite edge.
///
/// The template hosts two content presenters (previous + current); both are moved
/// in tandem by <see cref="TranslateTransform"/>s so they stay edge-to-edge during
/// the slide. Set <see cref="IsReversed"/> to flip the direction (used when the user
/// navigates "back" to an earlier view).
/// </summary>
[TemplatePart(Name = PreviousPart, Type = typeof(ContentPresenter))]
[TemplatePart(Name = CurrentPart, Type = typeof(ContentPresenter))]
public class SlideTransitionControl : ContentControl
{
    private const string PreviousPart = "PART_PreviousContent";
    private const string CurrentPart = "PART_CurrentContent";

    private ContentPresenter? _previous;
    private ContentPresenter? _current;
    private TranslateTransform? _previousTransform;
    private TranslateTransform? _currentTransform;
    private int _transitionToken;

    static SlideTransitionControl()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(SlideTransitionControl),
            new FrameworkPropertyMetadata(typeof(SlideTransitionControl)));
    }

    /// <summary>When <c>true</c>, the incoming content enters from the left (back navigation).</summary>
    public static readonly DependencyProperty IsReversedProperty =
        DependencyProperty.Register(
            nameof(IsReversed), typeof(bool), typeof(SlideTransitionControl),
            new PropertyMetadata(false));

    public bool IsReversed
    {
        get => (bool)GetValue(IsReversedProperty);
        set => SetValue(IsReversedProperty, value);
    }

    /// <summary>How long the slide takes.</summary>
    public static readonly DependencyProperty SlideDurationProperty =
        DependencyProperty.Register(
            nameof(SlideDuration), typeof(Duration), typeof(SlideTransitionControl),
            new PropertyMetadata(new Duration(TimeSpan.FromMilliseconds(350))));

    public Duration SlideDuration
    {
        get => (Duration)GetValue(SlideDurationProperty);
        set => SetValue(SlideDurationProperty, value);
    }

    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _previous = GetTemplateChild(PreviousPart) as ContentPresenter;
        _current = GetTemplateChild(CurrentPart) as ContentPresenter;

        // Assign fresh (non-frozen) transforms in code. A TranslateTransform declared
        // inline in the ControlTemplate gets frozen by WPF's template optimization and
        // therefore cannot be animated.
        if (_previous is not null)
            _previous.RenderTransform = _previousTransform = new TranslateTransform();

        if (_current is not null)
        {
            _current.RenderTransform = _currentTransform = new TranslateTransform();
            // Show whatever content is already set, without animating the first frame.
            _current.Content = Content;
        }
    }

    protected override void OnContentChanged(object oldContent, object newContent)
    {
        base.OnContentChanged(oldContent, newContent);

        // Template not applied yet — OnApplyTemplate will pick up the current value.
        if (_current is null || _previous is null || _currentTransform is null || _previousTransform is null)
            return;

        // First assignment (or a cleared value): just show it, no animation.
        if (oldContent is null || newContent is null || ActualWidth <= 0)
        {
            _current.Content = newContent;
            return;
        }

        AnimateTransition(oldContent, newContent);
    }

    private void AnimateTransition(object oldContent, object newContent)
    {
        var width = ActualWidth;
        var token = ++_transitionToken;

        _previous!.Content = oldContent;
        _current!.Content = newContent;

        // Forward: new content comes from the right (+width), old exits left (-width).
        // Reversed: mirror it.
        var incomingFrom = IsReversed ? -width : width;
        var outgoingTo = IsReversed ? width : -width;

        var ease = new CubicEase { EasingMode = EasingMode.EaseInOut };
        var outgoing = new DoubleAnimation(0, outgoingTo, SlideDuration) { EasingFunction = ease };
        var incoming = new DoubleAnimation(incomingFrom, 0, SlideDuration) { EasingFunction = ease };

        // Once the slide is done, drop the outgoing view so it stops consuming resources.
        // Skip if another transition has started since (rapid navigation) so we don't
        // blank out a view that is mid-slide.
        outgoing.Completed += (_, _) =>
        {
            if (_previous is not null && token == _transitionToken)
                _previous.Content = null;
        };

        _previousTransform!.BeginAnimation(TranslateTransform.XProperty, outgoing);
        _currentTransform!.BeginAnimation(TranslateTransform.XProperty, incoming);
    }
}
