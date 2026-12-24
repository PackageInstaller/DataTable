namespace VGame.Model
{
	[AttributeUsage(AttributeTargets.Class)]
	public class CultivationStageBindingAttribute : BaseAttribute
	{
		public cfg.Cultivation.EScheduleStageType StageType { get; }

		public CultivationStageBindingAttribute(cfg.Cultivation.EScheduleStageType stageType)
		{
			StageType = stageType;
		}
	}
}
