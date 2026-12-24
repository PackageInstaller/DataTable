namespace Slate
{
	[Name("C类编辑器_手持物轨道_左手")]
	[Attachable(new System.Type[] { typeof(ActorGroup) })]
	[Category("C类编辑器")]
	public class CLeftHandheldTrack : ActionTrack
	{
		public override string info => "left handheld track info";

		protected override void OnCreate()
		{
			((CutsceneTrack)(this)).OnCreate();
			((CutsceneTrack)(this)).name = (string)("C类编辑器_手持物轨道_左手");
		}

		protected override void OnSceneGUI()
		{
			((CutsceneTrack)(this)).OnSceneGUI();
			((CutsceneTrack)(this)).name = (string)("C类编辑器_手持物轨道_左手");
		}

		protected override void OnEnter()
		{
			((CutsceneTrack)(this)).OnEnter();
		}
	}
}
