namespace VGame.Rendering
{
	public static class DeviceGradeRTFormat
	{
		public const int LowMemoryGradeMax = 3;

		private static int s_deviceGrade = 5;

		public static int DeviceGrade => s_deviceGrade;

		public static void SetDeviceGrade(int grade)
		{
			s_deviceGrade = grade;
		}

		public static bool IsMiddleAndLowDevices()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((s_deviceGrade > 3) ? 1 : 0) == 0;
				case 0:
					return (byte)(0) != 0;
				}
				num = ((s_deviceGrade > 0) ? 2 : 0);
			}
		}

		public static bool IsLowMemoryGrade()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return Application.platform == (RuntimePlatform)8;
				case 2:
					return (byte)(0) != 0;
				}
				num = (DeviceGradeRTFormat.IsMiddleAndLowDevices() ? 1 : 2);
			}
		}

		public static RenderTextureFormat GetOpaqueCaptureFormat()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (SystemInfo.SupportsRenderTextureFormat((RenderTextureFormat)(4)))
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					return (RenderTextureFormat)(4);
				default:
					if (DeviceGradeRTFormat.IsMiddleAndLowDevices())
					{
						num = 1;
						continue;
					}
					break;
				}
				break;
			}
			return (RenderTextureFormat)7;
		}
	}
}
