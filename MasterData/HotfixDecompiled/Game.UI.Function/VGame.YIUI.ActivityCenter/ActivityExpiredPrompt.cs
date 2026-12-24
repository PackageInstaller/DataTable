namespace VGame.YIUI.ActivityCenter
{
	internal sealed class ActivityExpiredPrompt
	{
		private const int TipsTextId = 1500003;

		private bool m_Shown;

		public void Reset()
		{
			m_Shown = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		public void Show()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (m_Shown)
					{
						return;
					}
					break;
				case 1:
				{
					m_Shown = (byte)(1) != 0;
					string text = Lang.GetText((1500003), (((byte)(0))) != 0);
					Action<MessageBoxCallbackData> action = OnConfirmed;
					int num2 = 1;
					int num3 = 1;
					int num4 = ExprUtility.Xor((-2097817526), (-2097817525));
					int num5 = ExprUtility.Xor((-2097817526), (-2097817525));
					TraceRt.ViewEnter((36171557));
					UIHelper.ShowMessageBox((string)(text), (Action<MessageBoxCallbackData>)(action), (MessageBoxStyle)(num2), (MessageBoxType)(num3), (string)("确 认"), (string)("取 消"), (((byte)num4)) != 0, (BtnColor)(num5), (System.Action)(null));
					TraceRt.ViewExit();
					return;
				}
				}
				num = 1;
			}
		}

		private static void OnConfirmed(MessageBoxCallbackData data)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (data.style != (MessageBoxStyle)(1))
					{
						return;
					}
					break;
				case 1:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					TraceRt.ViewEnter((ExprUtility.Add((1051709969), (-964987763))));
					ETTask eTTask = SystemDomainChangeHelper.GotoLobbyAsync((Scene)(clientScene), (string)(""));
					TraceRt.ViewExit();
					((ETTask)(eTTask)).Coroutine();
					return;
				}
				}
				num = 1;
			}
		}
	}
}
