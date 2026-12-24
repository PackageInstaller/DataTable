namespace Slate
{
	[Description("** This Track is deprecated. Please use Animator Track instead. **\n\nThe Mecanim Track works with an 'Animator' component attached on the actor and with it's assigned Controller by modifying the Controller's parameters.\n\nConsider working with the new Animator Track instead to playback animation clips directly without the need of a Controller, which is more intuitive for animations.")]
	[Icon(typeof(Animator))]
	[Category("Legacy")]
	[Attachable(new System.Type[] { typeof(ActorGroup) })]
	public class MecanimTrack : CutsceneTrack
	{
		private Animator animator;

		protected override bool OnInitialize()
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 2:
					UnityEngine.Debug.LogWarning(($"The Mecanim Track requires the target actor '{((UnityEngine.Object)(((CutsceneTrack)(this)).actor)).name}' to have an assigned Runtime Animator Controller"));
					return (byte)(0) != 0;
				default:
					animator = ((GameObject)(((CutsceneTrack)(this)).actor)).GetComponent<Animator>();
					num = ((!(UnityEngine.Object)(animator) == (UnityEngine.Object)(null)) ? 3 : 1);
					break;
				case 1:
					UnityEngine.Debug.LogError(("Mecanim Track requires that the actor has the Animator Component attached."), (UnityEngine.Object)(((CutsceneTrack)(this)).actor));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((UnityEngine.Object)(((Animator)(animator)).runtimeAnimatorController) == (UnityEngine.Object)(null) ? 2 : 0);
					break;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		protected override void OnReverse()
		{
			((MecanimTrack)(this)).DestroyDispatcher();
		}

		protected override void OnExit()
		{
			((MecanimTrack)(this)).DestroyDispatcher();
		}

		private void DestroyDispatcher()
		{
			int num = 0;
			AnimatorDispatcher animatorDispatcher = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(animatorDispatcher));
					return;
				}
				animatorDispatcher = ((GameObject)(((CutsceneTrack)(this)).actor)).GetComponent<AnimatorDispatcher>();
				if ((UnityEngine.Object)(animatorDispatcher) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}
	}
}
