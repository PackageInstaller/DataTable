namespace CustomGamePlay;

public class LogicTimelineActionEventTrack : LogicTimelineTrackBase
{
	public override ELogicTimelineExecuteType LogicTimelineExecuteType => ELogicTimelineExecuteType.Replicated;
}
