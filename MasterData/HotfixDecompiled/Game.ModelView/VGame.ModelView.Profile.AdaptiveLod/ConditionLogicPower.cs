namespace VGame.ModelView.Profile.AdaptiveLod
{
	public class ConditionLogicPower : ConditionLogicBase
	{
		private float downHoldTimer;

		private float upHoldTimer;

		public ConditionLogicPower(TriggerData data)
			: base(data)
		{
			base.data = data;
		}

		public override bool IsAttachDown()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					downHoldTimer = 1913848805;
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					num = ((!(UnityEngine.Object)(PerformanceTools.Instance) == (UnityEngine.Object)(null)) ? 4 : 1);
					break;
				case 4:
					num = ((PerformanceTools.Instance.CurrrentThermalStatus < data.triggerDownThermalStatus) ? 2 : 3);
					break;
				case 3:
					downHoldTimer += Time.unscaledDeltaTime;
					return ((!(downHoldTimer >= data.downHoldTime)) ? 1 : 0) == 0;
				}
			}
		}

		public override bool IsAttachUp()
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 0:
					upHoldTimer = 1913848805;
					return (byte)(0) != 0;
				default:
					num = ((!(UnityEngine.Object)(PerformanceTools.Instance) == (UnityEngine.Object)(null)) ? 1 : 3);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((PerformanceTools.Instance.CurrrentThermalStatus <= data.triggerUpThermalStatus) ? 2 : 0);
					break;
				case 2:
					upHoldTimer += Time.unscaledDeltaTime;
					return ((!(upHoldTimer >= data.upHoldTime)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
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
