namespace Slate
{
	[Name("C类编辑器_全身IK轨道")]
	[Attachable(new System.Type[] { typeof(ActorGroup) })]
	[Category("C类编辑器")]
	public class CFullBodyIKTransTrack : ActionTrack
	{
		public override string info => "full body ik track info";

		protected override void OnCreate()
		{
			((CutsceneTrack)(this)).OnCreate();
			((CutsceneTrack)(this)).name = (string)("C类编辑器_全身IK轨道");
		}

		protected override void OnSceneGUI()
		{
			((CutsceneTrack)(this)).OnSceneGUI();
			((CutsceneTrack)(this)).name = (string)("C类编辑器_全身IK轨道");
		}
	}
}
