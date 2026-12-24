namespace Slate
{
	[Name("C类编辑器_手持物轨道_右手")]
	[Attachable(new System.Type[] { typeof(ActorGroup) })]
	[Category("C类编辑器")]
	public class CRightHandheldTrack : ActionTrack
	{
		public override string info => "right handheld track info";

		protected override void OnCreate()
		{
			((CutsceneTrack)(this)).OnCreate();
			((CutsceneTrack)(this)).name = (string)("C类编辑器_手持物轨道_右手");
		}

		protected override void OnSceneGUI()
		{
			((CutsceneTrack)(this)).OnSceneGUI();
			((CutsceneTrack)(this)).name = (string)("C类编辑器_手持物轨道_右手");
		}

		protected override void OnEnter()
		{
			((CutsceneTrack)(this)).OnEnter();
		}
	}
}
