namespace VGame.Battle.Model
{
	public struct SPreInputValue
	{
		public SInputValue InputValue;

		public long RequestId;

		public FP TriggerTimestamp;

		public FP AvailableTime;

		public void ResetAvailableTime(FP deltaTime)
		{
			AvailableTime = (ET.Game.FixedTime) + (deltaTime);
		}

		public override string ToString()
		{
			return ZString.Concat((string)(ZString.Format((string)("RequestId: {0}, "), (RequestId))), (string)(ZString.Format((string)("InputKey: {0}, "), (EInputKey)((int)InputValue.InputKey))), (string)(ZString.Format((string)("TriggerTimestamp: {0}, "), (TriggerTimestamp))), (string)(ZString.Format((string)("AvailableTime: {0}"), (AvailableTime))));
		}
	}
}
