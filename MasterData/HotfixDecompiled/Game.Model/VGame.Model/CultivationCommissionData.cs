namespace VGame.Model
{
	public class CultivationCommissionData
	{
		public EnumCommissionStatus State { get; set; }

		public long FinishTs { get; set; }

		public int UnlockState { get; set; }

		public static CultivationCommissionData FromPreview(int state, long finishTs, int unlockState)
		{
			CultivationCommissionData cultivationCommissionData = new CultivationCommissionData();
			((CultivationCommissionData)(cultivationCommissionData)).ApplyPreview((EnumCommissionStatus)(state), (finishTs), (unlockState));
			return cultivationCommissionData;
		}

		public void ApplyPreview(EnumCommissionStatus state, long finishTs, int unlockState)
		{
			((CultivationCommissionData)(this)).State = (EnumCommissionStatus)((int)state);
			((CultivationCommissionData)(this)).FinishTs = (finishTs);
			((CultivationCommissionData)(this)).UnlockState = (unlockState);
		}

		public void ClearState()
		{
			((CultivationCommissionData)(this)).State = (EnumCommissionStatus)(ExprUtility.Multiply((-1691519837), (0)));
			((CultivationCommissionData)(this)).FinishTs = (0);
		}
	}
}
