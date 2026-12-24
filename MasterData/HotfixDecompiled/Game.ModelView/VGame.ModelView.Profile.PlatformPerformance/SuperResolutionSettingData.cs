namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	public struct SuperResolutionSettingData
	{
		public SuperResolutionType superResolutionType;

		[HideInInspector]
		public SuperResolutionType superResolutionTypeAndroid;

		[HideInInspector]
		public SuperResolutionType superResolutionTypeIOS;

		[HideInInspector]
		public bool hasPlatformSettings;

		public TaaSettingData taaSettings;

		public SuperResolutionDetailData detailSettings;

		public SuperResolutionSettingData(bool enable = true)
		{
			superResolutionType = (SuperResolutionType)(0);
			superResolutionTypeAndroid = superResolutionType;
			superResolutionTypeIOS = superResolutionType;
			hasPlatformSettings = (byte)(1) != 0;
			taaSettings = default;
			detailSettings = SuperResolutionDetailData.Create();
		}

		public SuperResolutionType GetSuperResolutionType(PlatformKind platform)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return superResolutionType;
				case 5:
					return superResolutionType;
				case 4:
					return superResolutionTypeIOS;
				default:
					num = ((!hasPlatformSettings) ? 2 : 0);
					break;
				case 6:
					return superResolutionTypeAndroid;
				case 0:
					num = ((platform != (PlatformKind)(1)) ? 3 : 6);
					break;
				case 3:
					num = ((platform == (PlatformKind)2) ? 4 : 5);
					break;
				}
			}
		}

		internal void InitializePlatformSettings()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (hasPlatformSettings)
					{
						return;
					}
					break;
				case 1:
					superResolutionTypeAndroid = superResolutionType;
					superResolutionTypeIOS = superResolutionType;
					detailSettings.pc.sgsr2 = detailSettings.android.sgsr2;
					hasPlatformSettings = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return;
				}
				num = 1;
			}
		}

		public static bool IsTaaBased(SuperResolutionType type)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return type == (SuperResolutionType)(1);
				case 1:
					return (byte)(1) != 0;
				}
				num = ((type != (SuperResolutionType)2) ? 2 : 1);
			}
		}

		public static bool IsUpscalerBased(SuperResolutionType type)
		{
			return type == (SuperResolutionType)(0);
		}
	}
}
