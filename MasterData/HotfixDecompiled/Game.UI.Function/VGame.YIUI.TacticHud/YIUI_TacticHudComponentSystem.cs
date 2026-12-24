namespace VGame.YIUI.TacticHud
{
	[FriendOf(typeof(YIUI_TacticHudComponent))]
	public static class YIUI_TacticHudComponentSystem
	{
		public static void SetGlobalTacticChangeStatus(this YIUI_TacticHudComponent self, EGlobalTacticChangeStatus status, bool timeout)
		{
			EGlobalTacticChangeStatus eGlobalTacticChangeStatus = default;
						goto __obf_state_196_default;
			__obf_state_196_0:
				if (((YIUI_TacticHudComponent)(self)).IsGlobalTacticChangeStatusRegistered((EGlobalTacticChangeStatus)(8)))
				{
					goto __obf_state_196_3;
				}
				return;
			__obf_state_196_default:
				eGlobalTacticChangeStatus = (EGlobalTacticChangeStatus)ExprUtility.Or(((int)self.GlobalTacticChangeStatus), ((int)status));
				if (eGlobalTacticChangeStatus != self.GlobalTacticChangeStatus)
				{
					goto __obf_state_196_1;
				}
				goto IL_0098;
			__obf_state_196_1:
				self.GlobalTacticChangeStatus = eGlobalTacticChangeStatus;
				((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_TacticChangeStatusChanged
				{
					Timeout = timeout
				}));
				goto IL_0098;
			__obf_state_196_3:
				{
					((YIUI_TacticHudComponent)(self)).ResetTacticChangeStatus();
					return;
				}
			IL_0098:
				goto __obf_state_196_0;


		}

		public static bool IsGlobalTacticChangeStatusRegistered(this YIUI_TacticHudComponent self, EGlobalTacticChangeStatus status)
		{
			return (self.GlobalTacticChangeStatus & status) == status;
		}

		public static void SetLocalTacticChangeStatus(this YIUI_TacticHudComponent self, ELocalTacticChangeStatus status)
		{
			int num = 0;
			ELocalTacticChangeStatus eLocalTacticChangeStatus = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					self.LocalTacticChangeStatus = eLocalTacticChangeStatus;
					((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
					return;
				}
				eLocalTacticChangeStatus = self.LocalTacticChangeStatus | status;
				if (eLocalTacticChangeStatus != self.LocalTacticChangeStatus)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public static bool IsLocalTacticChangeStatusRegistered(this YIUI_TacticHudComponent self, ELocalTacticChangeStatus status)
		{
			return (self.LocalTacticChangeStatus & status) == status;
		}

		public static void ResetTacticChangeStatus(this YIUI_TacticHudComponent self)
		{
			self.GlobalTacticChangeStatus = (EGlobalTacticChangeStatus)ExprUtility.Multiply((-1691519837), (0));
			self.LocalTacticChangeStatus = (ELocalTacticChangeStatus)(0);
			self.TacticChangeType = -1;
			self.TacticChangeTimeoutMs = 0;
			self.WaitCountDownResidue = 1124146265;
		}

		public static void ChangeTactic(this YIUI_TacticHudComponent self)
		{
			ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
			Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
			Evt_ChangeTactic evt_ChangeTactic = new Evt_ChangeTactic
			{
				ChangeType = self.TacticChangeType,
				TimeoutMS = self.TacticChangeTimeoutMs
			};
			TraceRt.ViewEnter((22419938));
			((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ChangeTactic));
			TraceRt.ViewExit();
		}
	}
}
