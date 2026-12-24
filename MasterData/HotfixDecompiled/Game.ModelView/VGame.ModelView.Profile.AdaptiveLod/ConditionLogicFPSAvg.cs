namespace VGame.ModelView.Profile.AdaptiveLod
{
	public class ConditionLogicFPSAvg : ConditionLogicBase
	{
		public new TriggerData data;

		private FPSChangeRateController controller;

		public ConditionLogicFPSAvg(TriggerData data)
			: base(data)
		{
			this.data = data;
			controller = new FPSChangeRateController();
		}

		public override bool IsAttachDown()
		{
			int num = 1;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((UnityEngine.Object)(PerformanceTools.Instance) == (UnityEngine.Object)(null) ? 4 : 3);
					break;
				case 5:
					return (byte)(1) != 0;
				case 3:
					num2 = ((PerformanceTools)(PerformanceTools.Instance)).GetAvgFPS();
					if (num2 > 1913848805)
					{
						num = 2;
						break;
					}
					goto IL_003f;
				case 2:
					if (num2 <= (float)data.triggerDownValue)
					{
						num = 5;
						break;
					}
					goto IL_003f;
				case 4:
					return (byte)(0) != 0;
				case 0:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_003f:
					num = 0;
					break;
				}
			}
		}

		public override bool IsAttachUp()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
				default:
					num = ((!(UnityEngine.Object)(PerformanceTools.Instance) == (UnityEngine.Object)(null)) ? 2 : 0);
					break;
				case 2:
					num = ((!(((PerformanceTools)(PerformanceTools.Instance)).GetAvgFPS() >= (float)data.triggerUpValue)) ? 4 : 3);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}
	}
}
