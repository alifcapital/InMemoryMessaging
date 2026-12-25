using System.Diagnostics;

namespace InMemoryMessaging.Instrumentation.Trace;

/// <summary>
/// The EventBus instrumentation to create a trace activity 
/// </summary>
public struct InMemoryMessagingTraceInstrumentation
{
    #region Constants
    
    /// <summary>
    /// The instrumentation name
    /// </summary>
    internal const string InstrumentationName = "InMemoryMessaging";
    
    /// <summary>
    /// The tag to add the event payload to a trace. Since it is used to add an OpenTelemetry event, it should be uppercase.
    /// </summary>
    public const string EventPayloadTag = "Event.Payload";
    
    /// <summary>
    /// The tag to add the event id to a trace
    /// </summary>
    public const string EventIdTag = "event.id";

    /// <summary>
    /// The tag to add the messaging system name to a trace for being able to filter the spans from the tracing system.
    /// </summary>
    public const string TraceMessagingTagName = "messaging.system";
    
    /// <summary>
    /// The tag to add the event type to a trace
    /// </summary>
    public const string EventTypeTag = "event.type";
    
    /// <summary>
    /// The tag to add the span/category type of event to a trace
    /// </summary>
    private const string SpanTypeValue = "In-memory";

    #endregion
    
    /// <summary>
    /// Determines whether the instrumentation is enabled or not.
    /// </summary>
    public static bool IsEnabled { get; internal set; }

    /// <summary>
    /// The activity source to create a new activity
    /// </summary>
    private static readonly ActivitySource ActivitySource = new(InstrumentationName);

    /// <summary>
    /// For creating activity and use it to add a span.
    /// Also adds span type for being able to filter the spans from the tracing system.
    /// </summary>
    /// <param name="name">Name of new activity</param>
    /// <param name="messageType">The type name of processing in-memory message.</param>
    /// <param name="kind">Type of new activity. The default is <see cref="ActivityKind.Internal"/></param>
    /// <returns>Newly created an OpenTelemetry activity</returns>
    internal static Activity StartActivity(string name, string messageType, ActivityKind kind = ActivityKind.Producer)
    {
        if (!IsEnabled) return null;

        var traceParentId = Activity.Current?.Id;
        ActivityContext.TryParse(traceParentId, null, out ActivityContext parentContext);
        var tags = new ActivityTagsCollection
        {
            { TraceMessagingTagName, SpanTypeValue },
            { EventTypeTag, messageType }
        };
        var activity = ActivitySource.StartActivity(name, kind, parentContext, tags);

        return activity;
    }
}