namespace Slate
{
	[Name("C类编辑器_看向轨道")]
	[Attachable(new System.Type[] { typeof(ActorGroup) })]
	[Category("C类编辑器")]
	public class CLookAtTransTrack : ActionTrack
	{
		public override string info => "look at track info";

		protected override void OnCreate()
		{
			((CutsceneTrack)(this)).OnCreate();
			((CutsceneTrack)(this)).name = (string)("C类编辑器_看向轨道");
		}

		protected override void OnSceneGUI()
		{
			((CutsceneTrack)(this)).OnSceneGUI();
			((CutsceneTrack)(this)).name = (string)("C类编辑器_看向轨道");
		}

		protected override void OnEnter()
		{
			((CutsceneTrack)(this)).OnEnter();
		}

		protected override void OnRootDestroyed()
		{
			((CutsceneTrack)(this)).OnRootDestroyed();
		}
	}
}
