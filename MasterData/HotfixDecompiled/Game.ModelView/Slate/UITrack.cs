namespace Slate
{
	[Name("UI轨道")]
	[Attachable(new System.Type[] { typeof(DirectorGroup) })]
	public class UITrack : CutsceneTrack
	{
		public override string info => "UI Track";
	}
}
