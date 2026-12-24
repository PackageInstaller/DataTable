namespace VGame.FunctionView
{
	[Invoke(0)]
	[FriendOf(typeof(InputComponent))]
	public class GI_GetOssInfo : AInvokeHandler<Evt_GI_GetOssInfo, OssInfo>
	{
		public override OssInfo Handle(Evt_GI_GetOssInfo a)
		{
			int num = 4;
			OssInfo ossInfo = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((OssInfo)(ossInfo)).Network = (string)("None");
					goto IL_0060;
				case 0:
					num = ((UnityEngine.Application.internetReachability == (NetworkReachability)ExprUtility.Xor((-2097817526), (-2097817525))) ? 5 : 2);
					continue;
				case 5:
					((OssInfo)(ossInfo)).Network = (string)("Cellular");
					goto IL_0060;
				case 1:
					((OssInfo)(ossInfo)).Network = (string)("WIFI");
					goto IL_0060;
				case 3:
					{
						((OssInfo)(ossInfo)).Memory = (string)(UnityEngine.SystemInfo.systemMemorySize.ToString());
						((OssInfo)(ossInfo)).TelecomOper = (string)("Other");
						return ossInfo;
					}
					IL_0060:
					num = 3;
					continue;
				}
				ossInfo = new OssInfo();
				((OssInfo)(ossInfo)).Density = (UnityEngine.Device.Screen.dpi);
				((OssInfo)(ossInfo)).GlRender = (string)(UnityEngine.SystemInfo.graphicsDeviceName);
				((OssInfo)(ossInfo)).GlVersion = (string)("");
				Log.Info((string)(UnityEngine.SystemInfo.graphicsDeviceVersion));
				((OssInfo)(ossInfo)).RegChannel = (string)(ZoneSession.Channel);
				((OssInfo)(ossInfo)).ScreenHeight = (UnityEngine.Device.Screen.width);
				((OssInfo)(ossInfo)).ScreenWidth = (UnityEngine.Device.Screen.height);
				((OssInfo)(ossInfo)).ClientVersion = (string)(GameVer.vernum.Replace((char)ExprUtility.Xor((-1358065151), (-1358065105)), (char)(95)));
				((OssInfo)(ossInfo)).Cpu = (string)(ZString.Concat((string)(UnityEngine.SystemInfo.processorType), (string)("")));
				((OssInfo)(ossInfo)).DeviceId = (string)(PlatformUtil.GetDeviceId());
				((OssInfo)(ossInfo)).SysSofrware = (string)(UnityEngine.SystemInfo.operatingSystem);
				((OssInfo)(ossInfo)).SysHardware = (string)(UnityEngine.SystemInfo.deviceModel);
				num = ((UnityEngine.Application.internetReachability == (NetworkReachability)2) ? 1 : 0);
			}
		}
	}
}
