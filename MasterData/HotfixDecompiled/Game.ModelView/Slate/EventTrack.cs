namespace Slate
{
	[Name("事件轨道")]
	[Attachable(new System.Type[] { typeof(DirectorGroup) })]
	public class EventTrack : CutsceneTrack
	{
		public override string info => "Event Track";
	}
}
