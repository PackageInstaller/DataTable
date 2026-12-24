namespace VGame.YIUI.Settings
{
	public sealed class LogintBtnItem : LogintBtnItemBase
	{
		private CClientSetting settingData;

		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		public void SetData(CClientSetting data)
		{
			settingData = data;
			((TMP_Text)(((LogintBtnItemBase)(this)).u_ComTxt_LogoutTextMeshProUGUI)).text = (string)(Lang.GetText((300867), (((byte)(0))) != 0));
		}

		protected override void OnEventClickLogoutBtnAction()
		{
			Action<MessageBoxCallbackData> action = ClickLogoutCallback;
			int num = 3;
			int num2 = ExprUtility.Xor((-2097817526), (-2097817525));
			int num3 = ExprUtility.Xor((-2097817526), (-2097817525));
			int num4 = ExprUtility.Xor((-2097817526), (-2097817525));
			TraceRt.ViewEnter((ExprUtility.Multiply((-1319265265), (-974352716))));
			UIHelper.ShowMessageBox((string)("确定要退出登录吗？"), (Action<MessageBoxCallbackData>)(action), (MessageBoxStyle)(num), (MessageBoxType)(num2), (string)("确定"), (string)("取消"), (((byte)num3)) != 0, (BtnColor)(num4), (System.Action)(null));
			TraceRt.ViewExit();
		}

		private void ClickLogoutCallback(MessageBoxCallbackData callbackData)
		{
			int num = 1;
			ActivityCenterComponent activityCenterComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((ActivityCenterComponent)(activityCenterComponent)).ClearActRedDots();
					goto case 3;
				case 5:
				{
					((RedPointComponent)(((Entity)(YIUIComponent.ClientScene)).RedPointComp())).ResetAllRedPoint();
					ActivityCenterComponent activityCenterComponent2 = ((Entity)(YIUIComponent.ClientScene)).ActivityCenterComp();
					if (activityCenterComponent2 == null)
					{
						activityCenterComponent = activityCenterComponent2;
						num = 3;
					}
					else
					{
						activityCenterComponent = activityCenterComponent2;
						num = 2;
					}
					break;
				}
				case 3:
					num = 0;
					break;
				default:
					num = ((callbackData.style == (MessageBoxStyle)(1)) ? 5 : 4);
					break;
				case 0:
					SDKUtil.LogoutGame((((byte)(1))) != 0);
					return;
				case 4:
					_ = callbackData.style;
					_ = 2;
					return;
				}
			}
		}
	}
}
