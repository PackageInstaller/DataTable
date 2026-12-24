namespace VGame.Function
{
	public class SystemBGMDomainManager : StandardSingleton<SystemBGMDomainManager>
	{
		private ESystemType _curSystemTypeDomain;

		private ESystemType _preSystemTypeDomain;

		public ESystemType CurSystemTypeDomain => _curSystemTypeDomain;

		public ESystemType PreSystemTypeDomain => _preSystemTypeDomain;

		public void LeaveCurSystem()
		{
			((SystemBGMDomainManager)(this)).LeaveSystem((ESystemType)((int)((SystemBGMDomainManager)(this)).CurSystemTypeDomain));
		}

		public void EnterBeforeSystem()
		{
			((SystemBGMDomainManager)(this)).EnterSystem((ESystemType)((int)((SystemBGMDomainManager)(this)).PreSystemTypeDomain));
		}

		public void EnterSystem(ESystemType systemTypeDomain)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((SystemBGMDomainManager)(this)).CurSystemTypeDomain == systemTypeDomain)
					{
						return;
					}
					break;
				case 1:
					_preSystemTypeDomain = ((SystemBGMDomainManager)(this)).CurSystemTypeDomain;
					((SystemBGMDomainManager)(this)).SendAudioSignal((ESystemType)((int)((SystemBGMDomainManager)(this)).PreSystemTypeDomain), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					_curSystemTypeDomain = systemTypeDomain;
					((SystemBGMDomainManager)(this)).SendAudioSignal((ESystemType)((int)((SystemBGMDomainManager)(this)).CurSystemTypeDomain), (((byte)(1))) != 0);
					return;
				}
				num = 1;
			}
		}

		public void LeaveSystem(ESystemType systemTypeDomain)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((SystemBGMDomainManager)(this)).CurSystemTypeDomain != systemTypeDomain)
					{
						return;
					}
					break;
				case 0:
					_preSystemTypeDomain = ((SystemBGMDomainManager)(this)).CurSystemTypeDomain;
					((SystemBGMDomainManager)(this)).SendAudioSignal((ESystemType)((int)((SystemBGMDomainManager)(this)).PreSystemTypeDomain), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					_curSystemTypeDomain = (ESystemType)(0);
					return;
				}
				num = 0;
			}
		}

		private void SendAudioSignal(ESystemType systemType, bool isOn)
		{
			if (systemType == ESystemType.Unknown)
			{
				return;
			}
			int num = 2;
			EventSystem eventSystem4 = default;
			Scene scene4 = default;
			ref Evt_SystemBGM reference3 = default;
			EventSystem eventSystem2 = default;
			Scene scene2 = default;
			ref Evt_SystemBGM reference = default;
			int signalState = default;
			Evt_SystemBGM evt_SystemBGM2 = default;
			while (true)
			{
				EventSystem eventSystem3;
				Scene scene3;
				ref Evt_SystemBGM reference2;
				int num2;
				switch (num)
				{
				case 0:
					eventSystem3 = eventSystem4;
					scene3 = scene4;
					reference2 = ref reference3;
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00ba;
				case 3:
					eventSystem3 = eventSystem4;
					scene3 = scene4;
					reference2 = ref reference3;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00ba;
				case 1:
					{
						EventSystem eventSystem = eventSystem2;
						Scene scene = scene2;
						reference.signalState = (SignalStateType)signalState;
						Evt_SystemBGM evt_SystemBGM = evt_SystemBGM2;
						TraceRt.ViewEnter((453967711));
						((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_SystemBGM));
						TraceRt.ViewExit();
						return;
					}
					IL_00ba:
					signalState = num2;
					reference = ref reference2;
					scene2 = scene3;
					eventSystem2 = eventSystem3;
					num = 1;
					continue;
				}
				EventSystem eventSystem5 = Singleton<EventSystem>.Instance;
				Scene scene5 = SceneUtil.FirstClientScene();
				evt_SystemBGM2 = new Evt_SystemBGM
				{
					systemID = (int)systemType,
					stageType = (CommonState)2
				};
				if (!isOn)
				{
					reference3 = ref evt_SystemBGM2;
					scene4 = scene5;
					eventSystem4 = eventSystem5;
					num = 0;
				}
				else
				{
					reference3 = ref evt_SystemBGM2;
					scene4 = scene5;
					eventSystem4 = eventSystem5;
					num = 3;
				}
			}
		}
	}
}
