namespace VGame.Model
{
	public interface ICultivationScheduleStage : IResCollector, IExtraResPreloader
	{
		cfg.Cultivation.EScheduleStageType StageType { get; set; }

		CultivationComponent Owner { get; set; }

		bool HasAnythingToDo();

		LoadingConfig GetLoadingName(CultivationStageSwitchContext context);

		ETTask<bool> Prepare(CultivationStageSwitchContext context);

		ETTask ExitPreprocess(CultivationStageSwitchContext context);

		ETTask ExitPostprocess(CultivationStageSwitchContext context);

		ETTask EnterPreprocess(CultivationStageSwitchContext context);

		ETTask EnterPostprocess(CultivationStageSwitchContext context);

		ETTask Suspend(CultivationStageSwitchContext context);

		ETTask Resume(CultivationStageSwitchContext context);
	}
}
