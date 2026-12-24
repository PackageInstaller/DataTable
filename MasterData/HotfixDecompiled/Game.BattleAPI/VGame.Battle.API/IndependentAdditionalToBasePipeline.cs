namespace VGame.Battle.API
{
	internal class IndependentAdditionalToBasePipeline : SystemIndependentDomainSwitchPipeline
	{
		public IndependentAdditionalToBasePipeline(Scene clientScene, SystemDomainSwitchContext context)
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
				num = (((SystemDomainSwitchContext)(DomainContext)).IsNextDomainResumed ? 0 : 2);
			}
		}

		protected override void UpdateActiveDomain()
		{
						goto __obf_state_110_default;
			__obf_state_110_default:
				if (!((SystemDomainSwitchContext)(DomainContext)).IsNextDomainResumed)
				{
					goto __obf_state_110_1;
				}
				goto IL_002e;
			__obf_state_110_1:
				((SystemDomainComponent)(DomainComp)).PushDomain((ESystemDomainType)((int)DomainContext.NextDomainType));
				goto IL_002e;
			__obf_state_110_0:
				{
					Log.LogInfo((string)("[System][Domain] 系统域由 {0} 切换至 {1}，切换方式：{2}，切换级别：场景内"), (ESystemDomainType)((int)DomainContext.PrevDomainType), (ESystemDomainType)((int)DomainContext.NextDomainType), (ESystemDomainSwitchType)((int)DomainContext.SwitchType));
					return;
				}
			IL_002e:
				goto __obf_state_110_0;


		}

		protected override string GetLoadingPanelName()
		{
						goto __obf_state_111_default;
			__obf_state_111_2:
				if (!((SystemDomainSwitchContext)(DomainContext)).IsNextDomainResumed)
				{
					goto __obf_state_111_0;
				}
				return string.Empty;
			__obf_state_111_0:
				return ((SystemIndependentDomainSwitchPipeline)(this)).GetLoadingPanelName();
			__obf_state_111_default:
				if (!((SystemDomainComponent)(DomainComp)).HasBaseDomain())
				{
					return "CommonLoadingPanel";
				}
				goto __obf_state_111_2;


		}
	}
}
