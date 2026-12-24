namespace Animancer
{
	[Serializable]
	public class ControllerTransition : ControllerTransition<ControllerState>, ICopyable<ControllerTransition>
	{
		public override ControllerState CreateState()
		{
			ControllerState controllerState = new ControllerState(Controller, ActionsOnStop)
			{
				SerializedParameterBindings = ParameterBindings
			};
			ControllerState result = controllerState;
			State = controllerState;
			return result;
		}

		public ControllerTransition()
		{
		}

		public ControllerTransition(RuntimeAnimatorController controller)
		{
			Controller = controller;
		}

		public static implicit operator ControllerTransition(RuntimeAnimatorController controller)
		{
			return new ControllerTransition(controller);
		}

		public override Transition<ControllerState> Clone(CloneContext context)
		{
			return new ControllerTransition();
		}

		public sealed override void CopyFrom(ControllerTransition<ControllerState> copyFrom, CloneContext context)
		{
			this.CopyFromBase(copyFrom, context);
		}

		public virtual void CopyFrom(ControllerTransition copyFrom, CloneContext context)
		{
			base.CopyFrom(copyFrom, context);
		}

		[TryCreateTransition]
		public static ITransitionDetailed TryCreateTransition(UnityEngine.Object target)
		{
			if (target is RuntimeAnimatorController runtimeAnimatorController)
			{
				ControllerTransition controllerTransition = new ControllerTransition();
				controllerTransition.Controller = runtimeAnimatorController;
				return controllerTransition;
			}
			return null;
		}
	}
}
