namespace Animancer
{
	[Serializable]
	public abstract class ControllerTransition<TState> : Transition<TState>, IAnimationClipCollection, ICopyable<ControllerTransition<TState>> where TState : ControllerState
	{
		[SerializeField]
		private RuntimeAnimatorController _Controller;

		[Tooltip("Configure parameters in the Animator Controller to follow the values of Animancer parameters")]
		[SerializeField]
		private ControllerState.SerializableParameterBindings _ParameterBindings;

		[SerializeField]
		[Tooltip("Determines what each layer does when ControllerState.Stop is called.\n• If empty, all layers will reset to their default state.\n• If this array is smaller than the layer count, any additional layers will use the last value in this array.")]
		private ControllerState.ActionOnStop[] _ActionsOnStop;

		public ref RuntimeAnimatorController Controller => ref _Controller;

		public override UnityEngine.Object MainObject => _Controller;

		public ref ControllerState.SerializableParameterBindings ParameterBindings => ref _ParameterBindings;

		public ref ControllerState.ActionOnStop[] ActionsOnStop => ref _ActionsOnStop;

		public override float MaximumDuration
		{
			get
			{
				if (_Controller == null)
				{
					return 0f;
				}
				float num = 0f;
				AnimationClip[] animationClips = _Controller.animationClips;
				for (int i = 0; i < animationClips.Length; i++)
				{
					float length = animationClips[i].length;
					if (num < length)
					{
						num = length;
					}
				}
				return num;
			}
		}

		public override bool IsValid => _Controller != null;

		public static implicit operator RuntimeAnimatorController(ControllerTransition<TState> transition)
		{
			return transition?._Controller;
		}

		public override void Apply(AnimancerState state)
		{
			if (state is ControllerState controllerState)
			{
				controllerState.ActionsOnStop = _ActionsOnStop;
			}
			base.Apply(state);
		}

		void IAnimationClipCollection.GatherAnimationClips(ICollection<AnimationClip> clips)
		{
			if (_Controller != null)
			{
				clips.Gather(_Controller.animationClips);
			}
		}

		public sealed override void CopyFrom(Transition<TState> copyFrom, CloneContext context)
		{
			this.CopyFromBase(copyFrom, context);
		}

		public virtual void CopyFrom(ControllerTransition<TState> copyFrom, CloneContext context)
		{
			base.CopyFrom(copyFrom, context);
			if (copyFrom == null)
			{
				_Controller = null;
				_ActionsOnStop = Array.Empty<ControllerState.ActionOnStop>();
			}
			else
			{
				_Controller = copyFrom._Controller;
				_ActionsOnStop = copyFrom._ActionsOnStop;
				_ParameterBindings = context.GetOrCreateClone(copyFrom._ParameterBindings);
			}
		}
	}
}
