namespace VGame.ModelView.Profile.AdaptiveLod
{
	public class ConditionLogicBase
	{
		public TriggerData data;

		public ConditionLogicBase(TriggerData data)
		{
			this.data = data;
		}

		public virtual bool IsAttachDown()
		{
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		public virtual bool IsAttachUp()
		{
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		public virtual void ResetHoldTimer()
		{
		}

		public virtual int GetTriggerDownValue()
		{
			return data.triggerDownValue;
		}

		public virtual int GetTriggerUpValue()
		{
			return data.triggerUpValue;
		}

		public int GetCustomScore()
		{
			return data.customScore;
		}
	}
}
