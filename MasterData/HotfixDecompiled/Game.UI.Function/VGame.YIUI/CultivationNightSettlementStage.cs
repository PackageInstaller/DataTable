namespace VGame.YIUI
{
	[CultivationStageBinding(cfg.Cultivation.EScheduleStageType.NightSettlement)]
	public class CultivationNightSettlementStage : CultivationScheduleStage
	{
		public override bool HasAnythingToDo()
		{
			return (byte)(0) != 0;
		}
	}
}
