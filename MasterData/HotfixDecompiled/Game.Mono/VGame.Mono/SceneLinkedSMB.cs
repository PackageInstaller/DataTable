namespace VGame.Mono
{
	public class SceneLinkedSMB<TMonoBehaviour> : SealedSMB where TMonoBehaviour : MonoBehaviour
	{
		protected TMonoBehaviour m_MonoBehaviour;

		private bool m_FirstFrameHappened;

		private bool m_LastFrameHappened;

		public static void Initialise(Animator animator, TMonoBehaviour monoBehaviour)
		{
			SceneLinkedSMB<TMonoBehaviour>[] behaviours = animator.GetBehaviours<SceneLinkedSMB<TMonoBehaviour>>();
			for (int i = 0; i < behaviours.Length; i += ExprUtility.Xor((-2097817526), (-2097817525)))
			{
				behaviours[i].InternalInitialise(animator, monoBehaviour);
			}
		}

		protected void InternalInitialise(Animator animator, TMonoBehaviour monoBehaviour)
		{
			m_MonoBehaviour = monoBehaviour;
			OnStart(animator);
		}

		public sealed override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex, AnimatorControllerPlayable controller)
		{
			m_FirstFrameHappened = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			OnSLStateEnter(animator, stateInfo, layerIndex);
			OnSLStateEnter(animator, stateInfo, layerIndex, controller);
		}

		public unsafe sealed override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex, AnimatorControllerPlayable controller)
		{
			if (!((GameObject)(((UnityEngine.Component)(animator)).gameObject)).activeSelf)
			{
				return;
			}
			AnimatorStateInfo animatorStateInfo;
			if (((Animator)(animator)).IsInTransition((layerIndex)))
			{
				animatorStateInfo = ((Animator)(animator)).GetNextAnimatorStateInfo((layerIndex));
				if (((AnimatorStateInfo*)((nint)(&animatorStateInfo)))->fullPathHash == ((AnimatorStateInfo*)((nint)(&stateInfo)))->fullPathHash)
				{
					OnSLTransitionToStateUpdate(animator, stateInfo, layerIndex);
					OnSLTransitionToStateUpdate(animator, stateInfo, layerIndex, controller);
				}
			}
			if (!((Animator)(animator)).IsInTransition((layerIndex)) && m_FirstFrameHappened)
			{
				OnSLStateNoTransitionUpdate(animator, stateInfo, layerIndex);
				OnSLStateNoTransitionUpdate(animator, stateInfo, layerIndex, controller);
			}
			if (((Animator)(animator)).IsInTransition((layerIndex)) && !m_LastFrameHappened && m_FirstFrameHappened)
			{
				m_LastFrameHappened = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				OnSLStatePreExit(animator, stateInfo, layerIndex);
				OnSLStatePreExit(animator, stateInfo, layerIndex, controller);
			}
			if (!((Animator)(animator)).IsInTransition((layerIndex)) && !m_FirstFrameHappened)
			{
				m_FirstFrameHappened = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				OnSLStatePostEnter(animator, stateInfo, layerIndex);
				OnSLStatePostEnter(animator, stateInfo, layerIndex, controller);
			}
			if (((Animator)(animator)).IsInTransition((layerIndex)))
			{
				animatorStateInfo = ((Animator)(animator)).GetCurrentAnimatorStateInfo((layerIndex));
				if (((AnimatorStateInfo*)((nint)(&animatorStateInfo)))->fullPathHash == ((AnimatorStateInfo*)((nint)(&stateInfo)))->fullPathHash)
				{
					OnSLTransitionFromStateUpdate(animator, stateInfo, layerIndex);
					OnSLTransitionFromStateUpdate(animator, stateInfo, layerIndex, controller);
				}
			}
		}

		public sealed override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex, AnimatorControllerPlayable controller)
		{
			m_LastFrameHappened = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			OnSLStateExit(animator, stateInfo, layerIndex);
			OnSLStateExit(animator, stateInfo, layerIndex, controller);
		}

		public virtual void OnStart(Animator animator)
		{
		}

		public virtual void OnSLStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}

		public virtual void OnSLTransitionToStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}

		public virtual void OnSLStatePostEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}

		public virtual void OnSLStateNoTransitionUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}

		public virtual void OnSLStatePreExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}

		public virtual void OnSLTransitionFromStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}

		public virtual void OnSLStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}

		public virtual void OnSLStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex, AnimatorControllerPlayable controller)
		{
		}

		public virtual void OnSLTransitionToStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex, AnimatorControllerPlayable controller)
		{
		}

		public virtual void OnSLStatePostEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex, AnimatorControllerPlayable controller)
		{
		}

		public virtual void OnSLStateNoTransitionUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex, AnimatorControllerPlayable controller)
		{
		}

		public virtual void OnSLStatePreExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex, AnimatorControllerPlayable controller)
		{
		}

		public virtual void OnSLTransitionFromStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex, AnimatorControllerPlayable controller)
		{
		}

		public virtual void OnSLStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex, AnimatorControllerPlayable controller)
		{
		}
	}
}
