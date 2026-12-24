namespace VGame.Model
{
	public static class PlatformUtil
	{
		private static AndroidJavaClass _appoloClass;

		private static int AndroidSdkVersion = -1;

		public static AndroidJavaClass ApolloClass
		{
			get
			{
				if (_appoloClass == null)
				{
					try
					{
						switch (0)
						{
						default:
							_appoloClass = new AndroidJavaClass("com.tencent.VGame.MainActivity");
							break;
						}
					}
					catch (Exception ex)
					{
						switch (0)
						{
						default:
							UnityEngine.Debug.LogError((ex.Message));
							break;
						}
					}
				}
				return _appoloClass;
			}
		}

		public static string GetDeviceId()
		{
			return PlatformUtil.GetAndroidID();
		}

		public static int GetAndroidSdkVersion()
		{
			switch (0)
			{
			default:
				if (AndroidSdkVersion == -1)
				{
					try
					{
						switch (0)
						{
						default:
						{
							using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("android.os.Build$VERSION"))
							{
								switch (0)
								{
								default:
									AndroidSdkVersion = ((AndroidJavaObject)(androidJavaClass)).GetStatic<int>((string)("SDK_INT"));
									break;
								}
							}
							break;
						}
						}
					}
					catch (Exception ex)
					{
						switch (0)
						{
						default:
						{
							Exception ex2 = ex;
							Log.Warning((string)(ZString.Concat((string)("[Game.IsInMultiWindowMode]:"), (string)(ex2.ToString()))));
							break;
						}
						}
					}
				}
				switch (0)
				{
				default:
					Log.Warning((string)(ZString.Concat((string)("[Game.IsInMultiWindowMode]SDK_INT:"), (string)(AndroidSdkVersion.ToString()))));
					return AndroidSdkVersion;
				}
			}
		}

		public static bool IsLargeEqualSDK(int sdk)
		{
			PlatformUtil.GetAndroidSdkVersion();
			return ((AndroidSdkVersion < sdk) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
		}

		public static string GetAndroidID()
		{
			return SystemInfo.deviceUniqueIdentifier;
		}
	}
}
