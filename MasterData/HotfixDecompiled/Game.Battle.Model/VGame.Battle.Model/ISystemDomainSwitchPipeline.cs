namespace VGame.Battle.Model
{
	public interface ISystemDomainSwitchPipeline
	{
		ETTask<bool> Prepare();

		void GatherNextDomainResources(List<string> lstRes);

		ETTask PreloadNextDomainResources();

		ETTask BeginExitPrevDomain(Func<ETTask> showLoading);

		ETTask<bool> ExitPrevDomain();

		ETTask EnterNextDomain(Func<ETTask> hideLoading);

		void SwitchDomainType();

		LoadingOptions GetLoadingOptions();
	}
}
