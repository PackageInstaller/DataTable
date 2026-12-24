namespace VGame.Battle.API
{
	internal class IndependentBaseToBasePipeline : SystemIndependentDomainSwitchPipeline
	{
		public IndependentBaseToBasePipeline(Scene clientScene, SystemDomainSwitchContext context)
			: base(clientScene, context)
		{
		}

		protected override ETTask ExitPrevDomainPreprocess()
		{
			return ((SystemDomainSwitchPipeline)(this)).ExitDomainsPreprocess();
		}

		protected override ETTask ExitPrevDomainPostprocess()
		{
			return ((SystemDomainSwitchPipeline)(this)).ExitDomainsPostprocess();
		}

		protected override ETTask EnterNextDomainPreprocess()
		{
			return ((ISwitchableSystemDomainHandler)(((SystemDomainComponent)(DomainComp)).GetSwitchableHandler((ESystemDomainType)((int)DomainContext.NextDomainType)))).EnterPreprocess((SystemDomainSwitchContext)(DomainContext));
		}

		protected override ETTask EnterNextDomainPostprocess()
		{
			return ((ISwitchableSystemDomainHandler)(((SystemDomainComponent)(DomainComp)).GetSwitchableHandler((ESystemDomainType)((int)DomainContext.NextDomainType)))).EnterPostprocess((SystemDomainSwitchContext)(DomainContext));
		}

		protected override void UpdateActiveDomain()
		{
			((SystemDomainComponent)(DomainComp)).PushDomain((ESystemDomainType)((int)DomainContext.NextDomainType));
			Log.LogInfo((string)("[System][Domain] 系统域由 {0} 切换至 {1}，切换方式：{2}，切换级别：场景内"), (ESystemDomainType)((int)DomainContext.PrevDomainType), (ESystemDomainType)((int)DomainContext.NextDomainType), (ESystemDomainSwitchType)((int)DomainContext.SwitchType));
		}

		protected override bool CloseAllPanelExceptionLoading()
		{
			return (byte)(1) != 0;
		}
	}
}
