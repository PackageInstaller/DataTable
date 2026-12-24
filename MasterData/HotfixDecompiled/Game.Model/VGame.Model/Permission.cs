namespace VGame.Model
{
	public static class Permission
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass16_0
		{
			public bool request;

			public string permission;

			public Action<bool> callback;

			internal void <ShowPermissionTips>b__0(MessageBoxCallbackData button)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						if (callback != null)
						{
							num = 2;
							break;
						}
						return;
					case 3:
						Permission.RequestPermission((string)(permission), (Action<bool>)(callback));
						return;
					default:
						num = (request ? 3 : 1);
						break;
					case 2:
						callback((byte)(1) != 0);
						return;
					}
				}
			}
		}

		public const string PERMISSION_WRITE_EXTERNAL_STORAGE = "android.permission.WRITE_EXTERNAL_STORAGE";

		public const string PERMISSION_RECORD_AUDIO = "android.permission.RECORD_AUDIO";

		public const string PERMISSION_LOCATION = "android.permission.ACCESS_FINE_LOCATION";

		public const string PERMISSION_READ_PHONE_STATE = "android.permission.READ_PHONE_STATE";

		public const string TIPS_READ_EXTERNAL_STORAGE = "请开启读写手机储存权限来保存或上传图片";

		public const string TIPS_WRITE_EXTERNAL_STORAGE = "请开启读写手机储存权限来保存或上传图片";

		public const string TIPS_RECORD_AUDIO = "请开启录音权限来使用语音功能";

		public const string TIPS_CAMERA = "请开启前置摄像头权限来进行未成年人防沉迷面部识别";

		public const string TIPS_LOCATION = "请开启定位权限来启用“网络加速服务”或“蓝牙搜索外设功能”";

		public const string TIPS_LOCATION_IN_USE = "请开启定位权限来启用“网络加速服务”或“蓝牙搜索外设功能”";

		public const string TIPS_LOCATION_ALWAYS = "请开启定位权限来启用“网络加速服务”或“蓝牙搜索外设功能”";

		public const string TIPS_BLUETOOTH = "请开启蓝牙权限来链接外部设备";

		public const string TIPS_READ_PHONE_STATE = "请开启设备权限(包括电话权限和设备信息)以正常识别手机设备、提供个性化服务和保证运营商网络免流服务";

		public const string TIPS_LOCAL_NETWORK = "开启本地缓存服务，提高访问速度";

		public const string TIPS_APP_TRACKING_TRANSPARENCY = "获取IDFA等广告标识符权限向您提供更优质、安全的个性化服务及内容；开启后，您也可以前往系统“设置-隐私 ”中随时关闭。";

		private static PermissionReceiver receiver;

		public static void ShowPermissionTips(string permission, string tips, bool request, Action<bool> callback)
		{
			int num = 8;
			<>c__DisplayClass16_0 obj = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (obj.request ? 7 : 2);
					break;
				case 3:
					text = ZString.Concat((string)(obj.permission), (string)("_Tips"));
					num = ((PlayerPrefs.GetInt((string)(text), (0)) != 0) ? 0 : 1);
					break;
				default:
					obj = new <>c__DisplayClass16_0();
					obj.request = request;
					obj.permission = permission;
					obj.callback = callback;
					num = (Permission.CheckPermission((string)(obj.permission)) ? 4 : 3);
					break;
				case 6:
					obj.callback((byte)(1) != 0);
					return;
				case 2:
					if (obj.callback != null)
					{
						num = 5;
						break;
					}
					return;
				case 1:
				{
					PlayerPrefs.SetInt((string)(text), (ExprUtility.Xor((-2097817526), (-2097817525))));
					Action<MessageBoxCallbackData> action = obj.<ShowPermissionTips>b__0;
					int num2 = 1;
					int num3 = 1;
					int num4 = 1;
					int num5 = 1;
					TraceRt.ViewEnter((290620594));
					UIHelper.ShowMessageBox((string)(tips), (Action<MessageBoxCallbackData>)(action), (MessageBoxStyle)(num2), (MessageBoxType)(num3), (string)("确 认"), (string)("取 消"), (((byte)num4)) != 0, (BtnColor)(num5), (System.Action)(null));
					TraceRt.ViewExit();
					return;
				}
				case 4:
					Log.Info((string)(ZString.Concat((string)("[Permission] Check permission finish: "), (string)(obj.permission))));
					if (obj.callback == null)
					{
						return;
					}
					num = 6;
					break;
				case 5:
					obj.callback((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0);
					return;
				case 7:
					Permission.RequestPermission((string)(obj.permission), (Action<bool>)(obj.callback));
					return;
				}
			}
		}

		public static bool CheckPermission(string permission)
		{
			try
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						Log.Info((string)(ZString.Concat((string)("[Permission] Already have the permission: "), (string)(permission))));
						return (byte)(1) != 0;
					case 0:
						return (byte)(0) != 0;
					}
					AndroidJavaClass androidJavaClass = PlatformUtil.ApolloClass;
					object[] array = new object[1];
					array[0] = permission;
					num = ((!((AndroidJavaObject)(androidJavaClass)).CallStatic<bool>((string)("checkPermission"), (array))) ? 0 : 2);
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
					Log.Error((string)(ex.Message));
					return (byte)(0) != 0;
				}
			}
		}

		private static void RequestPermission(string permission, Action<bool> callback)
		{
			switch (0)
			{
			}
			UnityEngine.Debug.Log((ZString.Format((string)("[Permission] Request permission for {0}"), (string)(permission))));
			PermissionReceiver.RegisterMessageCallback((Action<string, bool>)((Action<string, bool>)((string p, bool s) =>
			{
				int num2 = 1;
				while (true)
				{
					switch (num2)
					{
					case 2:
						UnityEngine.Debug.LogError((ZString.Format((string)("[Permission] Permission not match! permission: {0}, received permission: {1}"), (string)(permission), (string)(p))));
						return;
					case 3:
						if (callback == null)
						{
							return;
						}
						num2 = 0;
						break;
					case 0:
						callback(s);
						return;
					default:
						num2 = ((!(p != permission)) ? 3 : 2);
						break;
					}
				}
			})));
			try
			{
				switch (0)
				{
				}
				AndroidJavaClass androidJavaClass = PlatformUtil.ApolloClass;
				object[] array = new object[1];
				array[0] = permission;
				((AndroidJavaObject)(androidJavaClass)).CallStatic((string)("requestPermission"), (array));
			}
			catch (Exception ex)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						UnityEngine.Debug.LogError((ex.Message));
						if (callback != null)
						{
							break;
						}
						return;
					case 1:
						callback((byte)(0) != 0);
						return;
					}
					num = 1;
				}
			}
		}
	}
}
