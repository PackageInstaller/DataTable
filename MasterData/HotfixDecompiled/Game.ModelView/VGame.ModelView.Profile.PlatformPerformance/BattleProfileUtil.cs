namespace VGame.ModelView.Profile.PlatformPerformance
{
	public static class BattleProfileUtil
	{
		public const string PCFieldName = "_battlePC";

		public const string AndroidFieldName = "_battleAndroid";

		public const string IOSFieldName = "_battleIOS";

		public const string TabletAndroidFieldName = "_tabletAndroid";

		public const string TabletIOSFieldName = "_tabletIOS";

		public const string TabletBattleAndroidFieldName = "_tabletBattleAndroid";

		public const string TabletBattleIOSFieldName = "_tabletBattleIOS";

		public static bool IsInBattle => UnityEngine.Rendering.Universal.RenderManager.isInBattleScene;

		public static bool UseBattleData
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return (BattleProfileUtil.ForceOutOfBattle ? 1 : 0) == 0;
					case 1:
						return (byte)(0) != 0;
					}
					num = ((!BattleProfileUtil.IsInBattle) ? 1 : 0);
				}
			}
		}

		public static bool IsTablet => ((DeviceProfileManager)(DeviceProfileManager.Instance)).IsTablet;

		public static bool ForceOutOfBattle { get; internal set; }

		public static BattleProfile<TPair> GetTablet<TPair>(PlatformKind platform, BattleProfile<TPair> android, BattleProfile<TPair> ios)
		{
			if (platform != (PlatformKind)(1))
			{
				if (platform == (PlatformKind)2)
				{
					return ios;
				}
				return null;
			}
			return android;
		}

		public static BattleProfile<TPair> Get<TPair>(PlatformKind platform, BattleProfile<TPair> pc, BattleProfile<TPair> android, BattleProfile<TPair> ios)
		{
			if (platform != (PlatformKind)(1))
			{
				if (platform == (PlatformKind)2)
				{
					return ios;
				}
				return pc;
			}
			return android;
		}

		public unsafe static bool TryGetPlatformFromPropertyPath(string propertyPath, out PlatformKind platform)
		{
			bool flag = default;
			bool flag2 = default;
			return BattleProfileUtil.TryParseProfilePath((string)(propertyPath), out platform, out *(bool*)((UIntPtr)(&flag)), out *(bool*)((UIntPtr)(&flag2)));
		}

		public static bool TryParseProfilePath(string propertyPath, out PlatformKind platform, out bool tablet, out bool battle)
		{
			int num = 6;
			while (true)
			{
				switch (num)
				{
				default:
					platform = (PlatformKind)(0);
					tablet = (byte)(0) != 0;
					battle = (byte)(1) != 0;
					num = (string.IsNullOrEmpty(propertyPath) ? 11 : 15);
					break;
				case 17:
					num = ((!propertyPath.StartsWith("_tabletBattleAndroid", (StringComparison)(4))) ? 3 : 16);
					break;
				case 15:
					num = (propertyPath.StartsWith("_battlePC", (StringComparison)(4)) ? 14 : 10);
					break;
				case 14:
					platform = (PlatformKind)(0);
					goto IL_0186;
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(0) != 0;
				case 9:
					num = ((!propertyPath.StartsWith("_tabletAndroid", (StringComparison)ExprUtility.Add((2018297415), (-2018297411)))) ? 8 : 1);
					break;
				case 4:
					platform = (PlatformKind)2;
					goto IL_0186;
				case 5:
					platform = (PlatformKind)2;
					tablet = (byte)(1) != 0;
					goto IL_0186;
				case 16:
					platform = (PlatformKind)ExprUtility.Xor((-2097817526), (-2097817525));
					tablet = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_0186;
				case 13:
					platform = (PlatformKind)2;
					tablet = (byte)(1) != 0;
					battle = (byte)(0) != 0;
					goto IL_0186;
				case 3:
					num = ((!propertyPath.StartsWith("_tabletBattleIOS", (StringComparison)(4))) ? 9 : 5);
					break;
				case 12:
					platform = (PlatformKind)ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0186;
				case 1:
					platform = (PlatformKind)(1);
					tablet = (byte)(1) != 0;
					battle = (byte)(0) != 0;
					goto IL_0186;
				case 7:
					num = ((!propertyPath.StartsWith("_battleIOS", (StringComparison)(4))) ? 17 : 4);
					break;
				case 8:
					num = ((!propertyPath.StartsWith("_tabletIOS", (StringComparison)ExprUtility.Add((2018297415), (-2018297411)))) ? 2 : 13);
					break;
				case 10:
					num = ((!propertyPath.StartsWith("_battleAndroid", (StringComparison)(4))) ? 7 : 12);
					break;
				case 0:
					{
						return (byte)(1) != 0;
					}
					IL_0186:
					num = 0;
					break;
				}
			}
		}
	}
}
