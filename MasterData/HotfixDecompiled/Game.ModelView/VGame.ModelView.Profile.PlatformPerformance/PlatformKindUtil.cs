namespace VGame.ModelView.Profile.PlatformPerformance
{
	public static class PlatformKindUtil
	{
		public static PlatformKind Current
		{
			get
			{
				try
				{
					int num = 0;
					DeviceProfileManager deviceProfileManager = default;
					while (true)
					{
						switch (num)
						{
						default:
							deviceProfileManager = DeviceProfileManager.Instance;
							if (deviceProfileManager != null)
							{
								goto IL_001e;
							}
							break;
						case 1:
							return PlatformKindUtil.FromETCPlatform((ETCPlatform)((int)((DeviceProfileManager)(deviceProfileManager)).GetCurrentPlatform()));
						}
						break;
						IL_001e:
						num = 1;
					}
				}
				catch
				{
					switch (0)
					{
					case 0:
						break;
					}
				}
				return 0 switch
				{
					_ => PlatformKindUtil.FromApplicationPlatform(), 
				};
			}
		}

		public static PlatformKind FromETCPlatform(ETCPlatform platform)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (PlatformKind)ExprUtility.Xor((-2097817526), (-2097817525));
				case 1:
					return (PlatformKind)(0);
				case 3:
					return (PlatformKind)ExprUtility.Multiply((-1691519837), (0));
				}
				switch (platform - ExprUtility.Xor((-2097817526), (-2097817525)))
				{
				case ETCPlatform.Android:
					return (PlatformKind)2;
				case (ETCPlatform)0:
					num = 1;
					break;
				case ETCPlatform.PC:
					num = 0;
					break;
				default:
					num = 3;
					break;
				}
			}
		}

		public static PlatformKind FromApplicationPlatform()
		{
			int num = 0;
			RuntimePlatform runtimePlatform = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (PlatformKind)ExprUtility.Xor((-2097817526), (-2097817525));
				case 1:
					num = ((runtimePlatform != (RuntimePlatform)(11)) ? 3 : 2);
					continue;
				case 3:
					return (PlatformKind)ExprUtility.Multiply((-1691519837), (0));
				}
				runtimePlatform = Application.platform;
				if (runtimePlatform == (RuntimePlatform)8)
				{
					return (PlatformKind)2;
				}
				num = 1;
			}
		}
	}
}
