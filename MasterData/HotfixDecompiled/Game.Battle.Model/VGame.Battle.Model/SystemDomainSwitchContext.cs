namespace VGame.Battle.Model
{
	public class SystemDomainSwitchContext
	{
		public readonly cfg.common.ESceneType PrevSceneType;

		public readonly cfg.common.ESceneType NextSceneType;

		public readonly cfg.SysCommon.ESystemDomainCategory PrevDomainCategory;

		public readonly cfg.SysCommon.ESystemDomainCategory NextDomainCategory;

		public readonly cfg.SysCommon.ESystemDomainType PrevDomainType;

		public readonly cfg.SysCommon.ESystemDomainType NextDomainType;

		public readonly ESystemDomainSwitchType SwitchType;

		public readonly bool IsSceneLevelSwitch;

		public readonly bool IsNextDomainEntered;

		public readonly bool IsNextDomainReentered;

		public readonly PanelOpenOptions PanelOpenOptions;

		public string LoadingPanelName;

		public bool IsNextDomainResumed
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return (IsNextDomainReentered ? 1 : 0) == 0;
					case 1:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					num = (IsNextDomainEntered ? 2 : 1);
				}
			}
		}

		public SystemDomainSwitchContext(cfg.common.ESceneType prevSceneType, cfg.common.ESceneType nextSceneType, cfg.SysCommon.ESystemDomainCategory prevDomainCategory, cfg.SysCommon.ESystemDomainCategory nextDomainCategory, cfg.SysCommon.ESystemDomainType prevDomainType, cfg.SysCommon.ESystemDomainType nextDomainType, ESystemDomainSwitchType switchType, bool isSceneLevelSwitch, bool isNextDomainEntered, bool isNextDomainReentered, PanelOpenOptions panelOpenOptions, string loadingPanelName)
		{
			PrevSceneType = prevSceneType;
			NextSceneType = nextSceneType;
			PrevDomainCategory = prevDomainCategory;
			NextDomainCategory = nextDomainCategory;
			PrevDomainType = prevDomainType;
			NextDomainType = nextDomainType;
			SwitchType = switchType;
			IsSceneLevelSwitch = isSceneLevelSwitch;
			IsNextDomainEntered = isNextDomainEntered;
			IsNextDomainReentered = isNextDomainReentered;
			PanelOpenOptions = panelOpenOptions;
			LoadingPanelName = loadingPanelName;
		}
	}
}
