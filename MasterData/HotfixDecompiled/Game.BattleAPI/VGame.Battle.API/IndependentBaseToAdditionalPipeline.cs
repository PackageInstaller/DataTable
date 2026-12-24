namespace VGame.Battle.API
{
	internal class IndependentBaseToAdditionalPipeline : SystemIndependentDomainSwitchPipeline
	{
		public IndependentBaseToAdditionalPipeline(Scene clientScene, SystemDomainSwitchContext context)
			: base(clientScene, context)
		{
		}

		protected override ETTask ExitPrevDomainPreprocess()
		{
			int num = 0;
			ISwitchableSystemDomainHandler switchableSystemDomainHandler = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((ISwitchableSystemDomainHandler)(switchableSystemDomainHandler)).Suspend((SystemDomainSwitchContext)(DomainContext));
				case 2:
					return ETTask.CompletedTask;
				}
				switchableSystemDomainHandler = ((SystemDomainComponent)(DomainComp)).GetSwitchableHandler((ESystemDomainType)((int)DomainContext.PrevDomainType));
				num = ((switchableSystemDomainHandler == null) ? 2 : 1);
			}
		}

		protected override ETTask ExitPrevDomainPostprocess()
		{
			return ETTask.CompletedTask;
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
	}
}
