namespace VGame.Mono
{
	public class SM_TransitionLayer : StateMachineBehaviour
	{
		public int layer;

		public float weight;

		public float duration;

		public float delay;

		private float elapsedTime;

		private float startWeight;

		private bool finish;

		private bool setStartWeight = (byte)(1) != 0;

		public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			((StateMachineBehaviour)(this)).OnStateEnter((Animator)(animator), (stateInfo), (layerIndex));
			elapsedTime = 1913848805;
			startWeight = 1913848805;
			finish = (byte)(0) != 0;
			setStartWeight = (byte)(1) != 0;
		}

		public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			int num = 6;
			float num2 = default;
			float num3 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					setStartWeight = (byte)(0) != 0;
					startWeight = ((Animator)(animator)).GetLayerWeight((layer));
					goto IL_00f3;
				case 4:
					if (setStartWeight)
					{
						num = 3;
						break;
					}
					goto IL_00f3;
				case 2:
					finish = (byte)(1) != 0;
					num2 = weight;
					goto IL_0031;
				case 5:
					num2 = Mathf.Lerp((startWeight), (weight), (ExprUtility.Divide((num3), (duration))));
					goto IL_0031;
				default:
					((StateMachineBehaviour)(this)).OnStateUpdate((Animator)(animator), (stateInfo), (layerIndex));
					if (!finish)
					{
						num = 7;
						break;
					}
					return;
				case 1:
					num3 = ExprUtility.Subtract((elapsedTime), (delay));
					num = ((num3 >= duration) ? 2 : 5);
					break;
				case 7:
					elapsedTime += Time.deltaTime;
					if (elapsedTime < delay)
					{
						return;
					}
					num = 4;
					break;
				case 0:
					{
						((Animator)(animator)).SetLayerWeight((layer), (num2));
						return;
					}
					IL_0031:
					num = 0;
					break;
					IL_00f3:
					num = 1;
					break;
				}
			}
		}
	}
}
