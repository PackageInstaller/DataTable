namespace VGame.Battle.Model
{
	public interface ISwitchableSystemDomainHandler : ISystemDomainHandler, IResCollector
	{
		LoadingConfig GetLoadingConfig(SystemDomainSwitchContext context);

		ETTask<bool> Prepare(SystemDomainSwitchContext context);

		ETTask PreloadResources();

		ETTask EnterPreprocess(SystemDomainSwitchContext context);

		ETTask EnterPostprocess(SystemDomainSwitchContext context);

		ETTask ExitPreprocess(SystemDomainSwitchContext context);

		ETTask ExitPostprocess(SystemDomainSwitchContext context);

		ETTask Resume(SystemDomainSwitchContext context);

		ETTask Suspend(SystemDomainSwitchContext context);
	}
}
