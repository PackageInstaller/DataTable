namespace VGame.Function.Network
{
	public sealed class ClientReconnectorFeedback : IReconnectorFeedback
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass5_0
		{
			public Reconnector reconnector;

			internal void <OnReconnectFailed>b__0(MessageBoxCallbackData data)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						((Reconnector)(reconnector)).RetryReconnect();
						return;
					default:
						num = ((data.style != (MessageBoxStyle)(1)) ? 2 : 0);
						break;
					case 2:
						ClientReconnectorFeedback.BackToLogin((Reconnector)(reconnector));
						return;
					}
				}
			}
		}

		public static readonly ClientReconnectorFeedback Instance = new ClientReconnectorFeedback();

		private static readonly int ConnectReconnectingLoadingCode = "ConnectReconnecting".GetHashCode();

		private ClientReconnectorFeedback()
		{
		}

		public void OnReconnectStarted(Reconnector reconnector)
		{
			EventSystem eventSystem = Singleton<EventSystem>.Instance;
			Scene scene = ((Entity)(reconnector)).ClientScene();
			Evt_ShowMiniLoading evt_ShowMiniLoading = new Evt_ShowMiniLoading
			{
				Code = ConnectReconnectingLoadingCode,
				ShowMask = ((byte)(1) != 0),
				Content = "网络连接中...",
				ShowLoad = ((byte)(1) != 0)
			};
			TraceRt.ViewEnter((470086898));
			((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ShowMiniLoading));
			TraceRt.ViewExit();
		}

		public void OnReconnectStopped(Reconnector reconnector)
		{
			EventSystem eventSystem = Singleton<EventSystem>.Instance;
			Scene scene = ((Entity)(reconnector)).ClientScene();
			Evt_HideMiniLoading evt_HideMiniLoading = new Evt_HideMiniLoading
			{
				Code = ConnectReconnectingLoadingCode
			};
			TraceRt.ViewEnter((38250856));
			((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_HideMiniLoading));
			TraceRt.ViewExit();
		}

		public void OnReconnectFailed(Reconnector reconnector, int errorCode)
		{
			int num = 1;
			<>c__DisplayClass5_0 obj = default;
			while (true)
			{
				switch (num)
				{
				default:
					obj = new <>c__DisplayClass5_0();
					obj.reconnector = reconnector;
					num = (NetWorkUtils.IsTokenError((ConnectorErrorCode)(errorCode)) ? 2 : 0);
					break;
				case 2:
					((Reconnector)(obj.reconnector)).CancelReconnect();
					return;
				case 0:
				{
					Action<MessageBoxCallbackData> action = obj.<OnReconnectFailed>b__0;
					int num2 = 3;
					int num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					int num4 = 1;
					int num5 = 1;
					TraceRt.ViewEnter((476589195));
					UIHelper.ShowMessageBox((string)("网络连接失败，是否重试？"), (Action<MessageBoxCallbackData>)(action), (MessageBoxStyle)(num2), (MessageBoxType)(num3), (string)("重试"), (string)("返回登录"), (((byte)num4)) != 0, (BtnColor)(num5), (System.Action)(null));
					TraceRt.ViewExit();
					return;
				}
				}
			}
		}

		private static void BackToLogin(Reconnector reconnector)
		{
			int num = 1;
			ZoneSession zoneSession = default;
			while (true)
			{
				switch (num)
				{
				default:
					zoneSession = ((Entity)(reconnector)).GetParent<ZoneSession>();
					num = ((zoneSession == null) ? 2 : 0);
					break;
				case 0:
					((ZoneSession)(zoneSession)).AbortRecoveryAndBackToLogin();
					return;
				case 2:
					((Reconnector)(reconnector)).StopReconnect();
					SDKUtil.LogoutGame((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
			}
		}
	}
}
