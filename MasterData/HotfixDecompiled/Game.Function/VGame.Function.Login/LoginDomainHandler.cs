namespace VGame.Function.Login
{
	[SystemDomainHandler(ESystemDomainCategory.Base, ESystemDomainType.Login)]
	public class LoginDomainHandler : SwitchableSystemDomainHandler
	{
		protected override ETTask OnEnterPreprocess(SystemDomainSwitchContext context)
		{
			int num = ExprUtility.Xor((-2097817526), (-2097817525));
			TraceRt.ViewEnter((494709340));
			UIHelper.ShowVideoBg((((byte)num)) != 0);
			TraceRt.ViewExit();
			return ((SwitchableSystemDomainHandler)(this)).OnEnterPreprocess((SystemDomainSwitchContext)(context));
		}

		protected override ETTask OnEnterPostprocess(SystemDomainSwitchContext context)
		{
			Scene scene = ((Entity)(((SwitchableSystemDomainHandler)(this)).DomainComp)).ClientScene();
			EventSystem eventSystem = Singleton<EventSystem>.Instance;
			Evt_ShowUIPanel evt_ShowUIPanel = new Evt_ShowUIPanel
			{
				PanelName = "LoginPanel"
			};
			TraceRt.ViewEnter((ExprUtility.Multiply((-1626765777), (770111179))));
			((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ShowUIPanel));
			TraceRt.ViewExit();
			EventSystem eventSystem2 = Singleton<EventSystem>.Instance;
			Evt_CloseUIPanel evt_CloseUIPanel = new Evt_CloseUIPanel
			{
				PanelName = "MapLoadingPanel"
			};
			TraceRt.ViewEnter((489673132));
			((EventSystem)(eventSystem2)).Publish((Scene)(scene), (evt_CloseUIPanel));
			TraceRt.ViewExit();
			EventSystem eventSystem3 = Singleton<EventSystem>.Instance;
			TraceRt.ViewEnter((134326294));
			((EventSystem)(eventSystem3)).Publish((Scene)(scene), (default));
			TraceRt.ViewExit();
			return ((SwitchableSystemDomainHandler)(this)).OnEnterPostprocess((SystemDomainSwitchContext)(context));
		}
	}
}
