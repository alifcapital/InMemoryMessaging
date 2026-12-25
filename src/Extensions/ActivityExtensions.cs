using System.Diagnostics;

namespace InMemoryMessaging.Extensions;

public static class ActivityExtensions
{
    /// <summary>
    /// Creates and attaches event to the activity.
    /// When both parameters are empty, adding activity event will be skipped.
    /// </summary>
    /// <param name="activity">The activity to attach information to.</param>
    /// <param name="key">The key of event.</param>
    /// <param name="value">The value of event.</param>
    public static void AddEvent(this Activity activity, string key, string value)
    {
        if (string.IsNullOrWhiteSpace(key) && string.IsNullOrWhiteSpace(value))
            return;

        activity?.AddEvent(new ActivityEvent($"{key}: {value}"));
    }
}