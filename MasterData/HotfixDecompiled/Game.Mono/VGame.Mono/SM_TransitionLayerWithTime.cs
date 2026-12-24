namespace VGame.Mono
{
	public class SM_TransitionLayerWithTime : SM_TransitionLayerWeight
	{
		[Serializable]
		public class WeightTime
		{
			public int Layer;

			public float TargetWeightValue = 1908845755;

			public float FadeInTime;

			public float FadeOutTime;

			public float DefaultWeightValue { get; set; }
		}

		public WeightTime[] WeightTimes;

		public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex, AnimatorControllerPlayable controller)
		{
			int num = 0;
			WeightTime weightTime = default;
			while (true)
			{
				switch (num)
				{
				default:
					((StateMachineBehaviour)(this)).OnStateEnter((Animator)(animator), (stateInfo), (layerIndex), (controller));
					weightTime = ((SM_TransitionLayerWithTime)(this)).GetWeightSet((layerIndex));
					if (weightTime != null)
					{
						break;
					}
					return;
				case 1:
					((SM_TransitionLayerWithTime.WeightTime)(weightTime)).DefaultWeightValue = (((Animator)(animator)).GetLayerWeight((layerIndex)));
					return;
				}
				num = 1;
			}
		}

		public unsafe override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex, AnimatorControllerPlayable controller)
		{
			int num = 0;
			float num2 = default;
			WeightTime weightTime = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = Mathf.Lerp((weightTime.TargetWeightValue), (((SM_TransitionLayerWithTime.WeightTime)(weightTime)).DefaultWeightValue), ((((SM_TransitionLayerWeight)(this)).ElapsedTime - ((AnimatorStateInfo*)((nint)(&stateInfo)))->length + weightTime.FadeOutTime) / weightTime.FadeOutTime));
					goto IL_008f;
				case 1:
					num2 = weightTime.TargetWeightValue;
					num = ((((SM_TransitionLayerWeight)(this)).ElapsedTime < weightTime.FadeInTime) ? 5 : 3);
					continue;
				case 5:
					num2 = Mathf.Lerp((((SM_TransitionLayerWithTime.WeightTime)(weightTime)).DefaultWeightValue), (weightTime.TargetWeightValue), (((SM_TransitionLayerWeight)(this)).ElapsedTime / weightTime.FadeInTime));
					goto IL_008f;
				case 3:
					if (((SM_TransitionLayerWeight)(this)).ElapsedTime > ExprUtility.Subtract((((AnimatorStateInfo*)((nint)(&stateInfo)))->length), (weightTime.FadeOutTime)))
					{
						num = 2;
						continue;
					}
					goto IL_008f;
				case 4:
					{
						((Animator)(animator)).SetLayerWeight((layerIndex), (num2));
						return;
					}
					IL_008f:
					num = 4;
					continue;
				}
				((SM_TransitionLayerWeight)(this)).OnStateUpdate((Animator)(animator), (stateInfo), (layerIndex), (controller));
				weightTime = ((SM_TransitionLayerWithTime)(this)).GetWeightSet((layerIndex));
				if (weightTime != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private WeightTime GetWeightSet(int layerIndex)
		{
			int num2 = default;
			WeightTime[] weightTimes = default;
						goto __obf_state_64_default;
			__obf_state_64_0:
				if (num2 < weightTimes.Length)
				{
					goto __obf_state_64_2;
				}
				return null;
			__obf_state_64_2:
				{
					WeightTime weightTime = weightTimes[num2];
					if (weightTime.Layer == layerIndex)
					{
						return weightTime;
					}
					goto __obf_state_64_1;
				}
			__obf_state_64_default:
				weightTimes = WeightTimes;
				num2 = 0;
				goto IL_001e;
			__obf_state_64_1:
				{
					num2 = ExprUtility.Add((num2), (1));
					goto IL_001e;
				}
			IL_001e:
				goto __obf_state_64_0;


		}
	}
}
