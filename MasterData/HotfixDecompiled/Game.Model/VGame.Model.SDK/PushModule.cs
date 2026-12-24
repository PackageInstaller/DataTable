namespace VGame.Model.SDK
{
	public class PushModule : SDKModuleBase
	{
		public override string ModuleName => "Push";

		public override void Initialize(Scene scene)
		{
			((SDKModuleBase)(this)).Initialize((Scene)(scene));
			((PushModule)(this)).AddEventListener();
		}

		public override void Dispose()
		{
			((PushModule)(this)).RemoveEventListener();
			((SDKModuleBase)(this)).Dispose();
		}

		private void AddEventListener()
		{
			MSDKPush.PushBaseRetEvent += (OnMSDKRetEventHandler<MSDKBaseRet>)(new OnMSDKRetEventHandler<MSDKBaseRet>(OnPushBaseRetEvent));
			MSDKPush.PushNotificationEvent += (OnMSDKRetEventHandler<MSDKPushRet>)(new OnMSDKRetEventHandler<MSDKPushRet>(OnPushNotificationEvent));
		}

		private void RemoveEventListener()
		{
			MSDKPush.PushBaseRetEvent -= (OnMSDKRetEventHandler<MSDKBaseRet>)(new OnMSDKRetEventHandler<MSDKBaseRet>(OnPushBaseRetEvent));
			MSDKPush.PushNotificationEvent -= (OnMSDKRetEventHandler<MSDKPushRet>)(new OnMSDKRetEventHandler<MSDKPushRet>(OnPushNotificationEvent));
		}

		public void OnPushBaseRetEvent(MSDKBaseRet baseRet)
		{
			int num = 0;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					text = "UnregisterPush";
					goto IL_0066;
				case 5:
					num = ((((MSDKBaseRet)(baseRet)).MethodNameId == 513) ? 7 : 1);
					break;
				case 4:
					num = ((((MSDKBaseRet)(baseRet)).MethodNameId == 512) ? 6 : 5);
					break;
				case 1:
					if (((MSDKBaseRet)(baseRet)).MethodNameId == (514))
					{
						text = "DeleteTag";
					}
					goto IL_0066;
				case 7:
					text = "SetTag";
					goto IL_0066;
				default:
					text = "";
					num = ((((MSDKBaseRet)(baseRet)).MethodNameId != (511)) ? 4 : 3);
					break;
				case 3:
					text = "RegisterPush";
					goto IL_0066;
				case 2:
					{
						Log.LogInfo((string)(ZString.Format((string)("XG OnPushBaseRetEvent methodTag：{0}"), (string)(text))));
						return;
					}
					IL_0066:
					num = 2;
					break;
				}
			}
		}

		public void OnPushNotificationEvent(MSDKPushRet pushRet)
		{
			int num = 2;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((((MSDKBaseRet)(pushRet)).MethodNameId != 516) ? 5 : 3);
					break;
				case 4:
					text = "AddLocalNotification";
					goto IL_0026;
				case 5:
					if (((MSDKBaseRet)(pushRet)).MethodNameId == 517)
					{
						text = "NotificationCallback";
					}
					goto IL_0026;
				default:
					text = "";
					num = ((((MSDKBaseRet)(pushRet)).MethodNameId != ExprUtility.Multiply((567266493), (-782117441))) ? 0 : 4);
					break;
				case 3:
					text = "ClearLocalNotification";
					goto IL_0026;
				case 1:
					{
						Log.LogInfo((string)(ZString.Format((string)("XG OnPushNotificationEvent methodTag：{0},Notification:{1}"), (string)(text), (string)(((MSDKPushRet)(pushRet)).Notification))));
						return;
					}
					IL_0026:
					num = 1;
					break;
				}
			}
		}

		public void ResisterXGPush()
		{
			string text = ((MSDKLoginRet)(NetworkComponent.AccountInfo)).OpenId;
			Log.LogInfo((string)(ZString.Format((string)("XG ResisterXGPush openid：{0}"), (string)(text))));
			MSDKPush.RegisterPush((string)("XG"), (string)(text));
		}

		public void UnResisterXGPush()
		{
			MSDKPush.UnregisterPush((string)("XG"));
		}
	}
}
