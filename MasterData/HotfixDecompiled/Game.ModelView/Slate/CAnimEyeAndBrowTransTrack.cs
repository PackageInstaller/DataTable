namespace Slate
{
	[Name("C类编辑器_面部眉眼轨道")]
	[Attachable(new System.Type[] { typeof(ActorGroup) })]
	[Category("C类编辑器")]
	public class CAnimEyeAndBrowTransTrack : ActionTrack
	{
		public override string info => "face trans track info";

		protected override void OnCreate()
		{
			((CutsceneTrack)(this)).OnCreate();
			((CutsceneTrack)(this)).name = (string)("C类编辑器_面部眉眼轨道");
		}

		protected override void OnSceneGUI()
		{
			((CutsceneTrack)(this)).OnSceneGUI();
			((CutsceneTrack)(this)).name = (string)("C类编辑器_眉眼轨道");
		}

		protected override void OnEnter()
		{
			((CutsceneTrack)(this)).OnEnter();
		}
	}
}
