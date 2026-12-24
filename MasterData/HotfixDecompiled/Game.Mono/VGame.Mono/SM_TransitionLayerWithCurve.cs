namespace VGame.Mono
{
	public class SM_TransitionLayerWithCurve : SM_TransitionLayerWeight
	{
		[Serializable]
		public class WeightCurve
		{
			public int Layer;

			public AnimationCurve Curve = AnimationCurve.Constant((1913848805), (1913848805), (1913848805));
		}

		public bool AbsTime = (byte)(1) != 0;

		public WeightCurve[] WeightCurves;

		private WeightCurve GetCurve(int layerIndex)
		{
			WeightCurve[] weightCurves = default;
			int num2 = default;
						goto __obf_state_63_default;
			__obf_state_63_default:
				weightCurves = WeightCurves;
				num2 = 0;
				goto IL_0035;
			__obf_state_63_0:
				if (num2 < weightCurves.Length)
				{
					goto __obf_state_63_3;
				}
				return null;
			__obf_state_63_3:
				{
					WeightCurve weightCurve = weightCurves[num2];
					if (weightCurve.Layer == layerIndex)
					{
						return weightCurve;
					}
					goto __obf_state_63_2;
				}
			__obf_state_63_2:
				{
					num2 += 1;
					goto IL_0035;
				}
			IL_0035:
				goto __obf_state_63_0;


		}

		public unsafe override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex, AnimatorControllerPlayable controller)
		{
			int num = 0;
			float num2 = default;
			WeightCurve weightCurve = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 = ((AnimationCurve)(weightCurve.Curve)).Evaluate((((AnimatorStateInfo*)((nint)(&stateInfo)))->normalizedTime));
					goto IL_0049;
				case 3:
					num2 = 1908845755;
					num = (AbsTime ? 1 : 4);
					continue;
				case 1:
					num2 = ((AnimationCurve)(weightCurve.Curve)).Evaluate((((SM_TransitionLayerWeight)(this)).ElapsedTime));
					goto IL_0049;
				case 2:
					{
						((Animator)(animator)).SetLayerWeight((layerIndex), (num2));
						return;
					}
					IL_0049:
					num = 2;
					continue;
				}
				((SM_TransitionLayerWeight)(this)).OnStateUpdate((Animator)(animator), (stateInfo), (layerIndex), (controller));
				weightCurve = ((SM_TransitionLayerWithCurve)(this)).GetCurve((layerIndex));
				if (weightCurve != null)
				{
					num = 3;
					continue;
				}
				return;
			}
		}
	}
}
