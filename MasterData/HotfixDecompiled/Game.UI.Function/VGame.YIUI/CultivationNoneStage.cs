namespace VGame.YIUI
{
	[CultivationStageBinding(cfg.Cultivation.EScheduleStageType.None)]
	public class CultivationNoneStage : CultivationScheduleStage
	{
		public override bool HasAnythingToDo()
		{
			return (byte)(0) != 0;
		}
	}
}
