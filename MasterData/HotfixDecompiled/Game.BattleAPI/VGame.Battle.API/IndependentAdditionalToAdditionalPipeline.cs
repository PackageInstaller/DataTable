namespace VGame.Battle.API
{
	internal class IndependentAdditionalToAdditionalPipeline : SystemIndependentDomainSwitchPipeline
	{
		public IndependentAdditionalToAdditionalPipeline(Scene clientScene, SystemDomainSwitchContext context)
			: base(clientScene, context)
		{
		}

		protected override ETTask ExitPrevDomainPreprocess()
		{
			int num = 1;
			ISwitchableSystemDomainHandler switchableSystemDomainHandler = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					switchableSystemDomainHandler = ((SystemDomainComponent)(DomainComp)).GetSwitchableHandler((ESystemDomainType)((int)DomainContext.PrevDomainType));
					num = ((switchableSystemDomainHandler == null) ? 3 : 0);
					break;
				default:
					num = ((!DomainContext.IsNextDomainEntered) ? 4 : 2);
					break;
				case 0:
					return ((ISwitchableSystemDomainHandler)(switchableSystemDomainHandler)).Suspend((SystemDomainSwitchContext)(DomainContext));
				case 3:
					return ETTask.CompletedTask;
				case 2:
					return ((SystemDomainSwitchPipeline)(this)).ExitDomainsPreprocess();
				}
			}
		}

		protected override ETTask ExitPrevDomainPostprocess()
		{
			return ((SystemDomainSwitchPipeline)(this)).ExitDomainsPostprocess();
		}

		protected override ETTask EnterNextDomainPreprocess()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((ISwitchableSystemDomainHandler)(((SystemDomainComponent)(DomainComp)).GetSwitchableHandler((ESystemDomainType)((int)DomainContext.NextDomainType)))).EnterPreprocess((SystemDomainSwitchContext)(DomainContext));
				case 1:
					return ETTask.CompletedTask;
				}
				num = ((!((SystemDomainSwitchContext)(DomainContext)).IsNextDomainResumed) ? 2 : 1);
			}
		}

		protected override ETTask EnterNextDomainPostprocess()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((ISwitchableSystemDomainHandler)(((SystemDomainComponent)(DomainComp)).GetSwitchableHandler((ESystemDomainType)((int)DomainContext.NextDomainType)))).EnterPostprocess((SystemDomainSwitchContext)(DomainContext));
				case 0:
					return ((ISwitchableSystemDomainHandler)(((SystemDomainComponent)(DomainComp)).GetSwitchableHandler((ESystemDomainType)((int)DomainContext.NextDomainType)))).Resume((SystemDomainSwitchContext)(DomainContext));
				}
				num = ((!((SystemDomainSwitchContext)(DomainContext)).IsNextDomainResumed) ? 2 : 0);
			}
		}

		protected override void UpdateActiveDomain()
		{
						goto __obf_state_112_default;
			__obf_state_112_default:
				if (!((SystemDomainSwitchContext)(DomainContext)).IsNextDomainResumed)
				{
					goto __obf_state_112_1;
				}
				goto IL_002e;
			__obf_state_112_1:
				((SystemDomainComponent)(DomainComp)).PushDomain((ESystemDomainType)((int)DomainContext.NextDomainType));
				goto IL_002e;
			__obf_state_112_2:
				{
					Log.LogInfo((string)("[System][Domain] 系统域由 {0} 切换至 {1}，切换方式：{2}，切换级别：场景内"), (ESystemDomainType)((int)DomainContext.PrevDomainType), (ESystemDomainType)((int)DomainContext.NextDomainType), (ESystemDomainSwitchType)((int)DomainContext.SwitchType));
					return;
				}
			IL_002e:
				goto __obf_state_112_2;


		}

		protected override string GetLoadingPanelName()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((SystemDomainSwitchContext)(DomainContext)).IsNextDomainResumed)
					{
						break;
					}
					return string.Empty;
				case 1:
					return ((SystemIndependentDomainSwitchPipeline)(this)).GetLoadingPanelName();
				}
				num = 1;
			}
		}
	}
}
