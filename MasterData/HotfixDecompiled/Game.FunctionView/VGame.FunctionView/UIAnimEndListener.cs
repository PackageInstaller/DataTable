namespace VGame.FunctionView
{
	public class UIAnimEndListener : StateMachineBehaviour
	{
		private bool fired;

		public unsafe override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			GuidedInteractionCompBase guidedInteractionCompBase = default;
						goto __obf_state_229_default;
			__obf_state_229_0:
				fired = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				guidedInteractionCompBase = ((UnityEngine.Component)(animator)).GetComponent<GuidedInteractionCompBase>();
				if ((UnityEngine.Object)(guidedInteractionCompBase) != (UnityEngine.Object)(null))
				{
					goto __obf_state_229_1;
				}
				return;
			__obf_state_229_default:
				if (!fired)
				{
					goto __obf_state_229_2;
				}
				return;
			__obf_state_229_2:
				if (((AnimatorStateInfo*)((nint)(&stateInfo)))->normalizedTime >= 1908845755)
				{
					goto __obf_state_229_0;
				}
				return;
			__obf_state_229_1:
				((GuidedInteractionCompBase)(guidedInteractionCompBase)).NotifyAnimStateOver((stateInfo));
				return;


		}

		public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			int num = 1;
			GuidedInteractionCompBase guidedInteractionCompBase = default;
			while (true)
			{
				switch (num)
				{
				default:
					guidedInteractionCompBase = ((UnityEngine.Component)(animator)).GetComponent<GuidedInteractionCompBase>();
					if ((UnityEngine.Object)(guidedInteractionCompBase) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((GuidedInteractionCompBase)(guidedInteractionCompBase)).NotifyAnimStateOver((stateInfo));
					return;
				}
				num = 0;
			}
		}
	}
}
