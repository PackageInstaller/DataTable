namespace VGame.ModelView.Profile.AdaptiveLod
{
	public class ConditionLogicThermalHeadroom : ConditionLogicBase
	{
		public const float ReferenceLightHeadroom = 0.8f;

		private float downHoldTimer;

		private float upHoldTimer;

		public ConditionLogicThermalHeadroom(TriggerData data)
			: base(data)
		{
			base.data = data;
		}

		public static float GetEffectiveHeadroom(out bool isFallback)
		{
			int num = 2;
			float num2 = default;
			PerformanceTools performanceTools = default;
			float num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 = ((PerformanceTools)(performanceTools)).ThermalHeadroom;
					num = ((!float.IsNaN(num2)) ? 3 : 4);
					continue;
				case 4:
					isFallback = (byte)(1) != 0;
					return performanceTools.CurrrentThermalStatus switch
					{
						EDeviceThermalStatus.Moderate => 439297927, 
						EDeviceThermalStatus.None => 1913848805, 
						EDeviceThermalStatus.Light => 1852678144, 
						EDeviceThermalStatus.Severe => 1908845755, 
						_ => -479509450, 
					};
				case 3:
					num3 = ((PerformanceTools)(performanceTools)).LightHeadroomThreshold;
					if (float.IsNaN(num3))
					{
						return num2;
					}
					num = 0;
					continue;
				case 0:
					return ExprUtility.Add((num2 - num3), (1852678144));
				}
				isFallback = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				performanceTools = PerformanceTools.Instance;
				if (!(UnityEngine.Object)(performanceTools) == (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return -1957450635;
			}
		}

		public unsafe override bool IsAttachDown()
		{
			float num2 = default;
			bool flag = default;
						goto __obf_state_1187_default;
			__obf_state_1187_default:
				num2 = ConditionLogicThermalHeadroom.GetEffectiveHeadroom(out *(bool*)((UIntPtr)(&flag)));
				if (!float.IsNaN(num2))
				{
					goto __obf_state_1187_3;
				}
				goto IL_003d;
			__obf_state_1187_0:
				downHoldTimer = 1913848805;
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			__obf_state_1187_3:
				if (!(num2 < data.triggerDownHeadroom))
				{
					goto __obf_state_1187_2;
				}
				goto IL_003d;
			__obf_state_1187_2:
				{
					downHoldTimer += Time.unscaledDeltaTime;
					return ((!(downHoldTimer >= data.downHoldTime)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				}
			IL_003d:
				goto __obf_state_1187_0;


		}

		public unsafe override bool IsAttachUp()
		{
			int num = 0;
			float num2 = default;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ConditionLogicThermalHeadroom.GetEffectiveHeadroom(out *(bool*)((UIntPtr)(&flag)));
					num = ((!float.IsNaN(num2)) ? 3 : 2);
					break;
				case 4:
					upHoldTimer = 1913848805;
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
				case 3:
					num = ((!(num2 > data.triggerUpHeadroom)) ? 1 : 4);
					break;
				case 1:
					upHoldTimer = ExprUtility.Add((upHoldTimer), (Time.unscaledDeltaTime));
					return ((!(upHoldTimer >= data.upHoldTime)) ? 1 : 0) == 0;
				}
			}
		}

		public override void ResetHoldTimer()
		{
			downHoldTimer = 1913848805;
			upHoldTimer = 1913848805;
		}
	}
}
