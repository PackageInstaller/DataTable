namespace Slate
{
	[UniqueElement]
	[Name("角色动画编辑轨道")]
	[Attachable(new System.Type[] { typeof(ActorGroup) })]
	[Category("动画编辑")]
	public class ActorAnimEditTrack : ActionTrack
	{
		public override string info => "actor animation clip edit track info";

		protected override void OnCreate()
		{
			((CutsceneTrack)(this)).OnCreate();
			((CutsceneTrack)(this)).name = (string)("动画编辑轨道");
		}

		protected override void OnSceneGUI()
		{
			((CutsceneTrack)(this)).OnSceneGUI();
			((CutsceneTrack)(this)).name = (string)("动画编辑轨道");
		}
	}
}
