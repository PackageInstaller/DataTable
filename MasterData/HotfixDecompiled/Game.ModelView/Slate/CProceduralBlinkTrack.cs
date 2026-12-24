namespace Slate
{
	[Name("C类编辑器_程序化眨眼轨道")]
	[Attachable(new System.Type[] { typeof(ActorGroup) })]
	[Category("C类编辑器")]
	public class CProceduralBlinkTrack : ActionTrack
	{
		public override string info => "procedural blink track info";

		protected override void OnCreate()
		{
			((CutsceneTrack)(this)).OnCreate();
			((CutsceneTrack)(this)).name = (string)("C类编辑器_程序化眨眼轨道");
		}

		protected override void OnSceneGUI()
		{
			((CutsceneTrack)(this)).OnSceneGUI();
			((CutsceneTrack)(this)).name = (string)("C类编辑器_程序化眨眼轨道");
		}
	}
}
