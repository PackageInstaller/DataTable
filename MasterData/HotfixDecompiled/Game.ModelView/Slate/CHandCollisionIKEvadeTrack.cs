namespace Slate
{
	[Name("C类编辑器_手部IK修正轨道")]
	[Attachable(new System.Type[] { typeof(ActorGroup) })]
	[Category("C类编辑器")]
	public class CHandCollisionIKEvadeTrack : ActionTrack
	{
		public override string info => "hand collision track info";

		protected override void OnCreate()
		{
			((CutsceneTrack)(this)).OnCreate();
			((CutsceneTrack)(this)).name = (string)("C类编辑器_手部IK修正轨道");
		}

		protected override void OnSceneGUI()
		{
			((CutsceneTrack)(this)).OnSceneGUI();
			((CutsceneTrack)(this)).name = (string)("C类编辑器_手部IK修正轨道");
		}

		protected override void OnEnter()
		{
			((CutsceneTrack)(this)).OnEnter();
		}
	}
}
