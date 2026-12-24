namespace Slate
{
	[Name("C类编辑器_手持物轨道_自定义槽位")]
	[Attachable(new System.Type[] { typeof(ActorGroup) })]
	[Category("C类编辑器")]
	public class CCustomIDHandheldTrack : ActionTrack
	{
		public override string info => "custom ID handheld track info";

		protected override void OnCreate()
		{
			((CutsceneTrack)(this)).OnCreate();
			((CutsceneTrack)(this)).name = (string)("C类编辑器_手持物轨道_自定义槽位");
		}

		protected override void OnSceneGUI()
		{
			((CutsceneTrack)(this)).OnSceneGUI();
			((CutsceneTrack)(this)).name = (string)("C类编辑器_手持物轨道_自定义槽位");
		}

		protected override void OnEnter()
		{
			((CutsceneTrack)(this)).OnEnter();
		}
	}
}
