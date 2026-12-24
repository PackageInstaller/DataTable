namespace VGame.Mono
{
	public class SM_TransitionFloat : StateMachineBehaviour
	{
		public new string name;

		public float duration;

		private float elapsedTime;

		private float currentValue;

		private bool flag;

		public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			((StateMachineBehaviour)(this)).OnStateEnter((Animator)(animator), (stateInfo), (layerIndex));
			elapsedTime = 1913848805;
			currentValue = 1913848805;
			flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			int num = 6;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					currentValue = num2;
					goto IL_00f6;
				case 5:
					currentValue = Mathf.Lerp((currentValue), (num2), (ExprUtility.Divide((elapsedTime), (duration))));
					goto IL_00f6;
				case 2:
					if (!flag)
					{
						num = 0;
						break;
					}
					goto IL_0132;
				case 0:
					flag = (byte)(1) != 0;
					elapsedTime = 1913848805;
					goto IL_0132;
				default:
					((StateMachineBehaviour)(this)).OnStateUpdate((Animator)(animator), (stateInfo), (layerIndex));
					num2 = ((Animator)(animator)).GetFloat((string)(name));
					num = (Mathf.Approximately((currentValue), (num2)) ? 4 : 2);
					break;
				case 4:
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return;
				case 7:
					elapsedTime += Time.deltaTime;
					num = ((elapsedTime >= duration) ? 1 : 5);
					break;
				case 3:
					{
						((Animator)(animator)).SetFloat((string)(name), (currentValue));
						return;
					}
					IL_00f6:
					num = 3;
					break;
					IL_0132:
					num = 7;
					break;
				}
			}
		}
	}
}
