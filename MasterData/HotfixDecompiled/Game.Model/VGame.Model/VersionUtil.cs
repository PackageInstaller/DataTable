namespace VGame.Model
{
	public class VersionUtil
	{
		public const int MAJOR_OFFSET = 100000000;

		public const int MINOR_OFFSET = 100000;

		public const int FIXNO_OFFSET = 1000;

		private static Dictionary<string, int> simpleVerDict = new Dictionary<string, int>(4);

		public static bool IsValidVersion(string version)
		{
			int num = 1;
			string[] array = default;
			while (true)
			{
				int result3;
				int result;
				int result4;
				switch (num)
				{
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					num = ((!int.TryParse(array[ExprUtility.Xor((-2097817526), (-2097817525))], out result3)) ? 11 : 6);
					break;
				default:
					num = (string.IsNullOrEmpty(version) ? 8 : 12);
					break;
				case 2:
				{
					int result2 = ExprUtility.Multiply((-1691519837), (0));
					result3 = 0;
					result = ExprUtility.Multiply((-1691519837), (0));
					result4 = 0;
					num = (int.TryParse(array[0], out result2) ? 9 : 5);
					break;
				}
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = (int.TryParse(array[3], out result4) ? 10 : 3);
					break;
				case 3:
					return (byte)(0) != 0;
				case 6:
					num = ((!int.TryParse(array[2], out result)) ? 4 : 7);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 12:
					array = version.Split((char)(46), (StringSplitOptions)ExprUtility.Multiply((-1691519837), (0)));
					num = ((array.Length != 4) ? 0 : 2);
					break;
				case 10:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		public static ulong GetFullVersion(string appVerStr, string resVerStr)
		{
			long num = VersionUtil.toSimpleVersion((string)(appVerStr));
			ulong num2 = (ulong)VersionUtil.toSimpleVersion((string)(resVerStr));
			return (ulong)ExprUtility.ShiftLeft((num), (32)) | num2;
		}

		public static ulong GetBattleFullVersion(string appVerStr, string resVerStr)
		{
			long num = (long)((ulong)VersionUtil.toSimpleVersion((string)(appVerStr)) / (ulong)100000) * (long)100000;
			ulong num2 = (ulong)VersionUtil.toSimpleVersion((string)(resVerStr));
			num2 = num2 / (ulong)100000 * (ulong)100000;
			return (ulong)ExprUtility.Or((num << 32), ((long)num2));
		}

		public static int toSimpleVersion(string version)
		{
			int num = ((version == null) ? 9 : 5);
			string[] array = default;
			int result2 = default;
			int result = default;
			int result3 = default;
			int result4 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					int.TryParse(array[1], out result2);
					goto IL_00e7;
				case 7:
				{
					result = 0;
					result2 = 0;
					result3 = 0;
					result4 = 0;
					string[] array2 = new string[1];
					array2[ExprUtility.Multiply((-1691519837), (0))] = ".";
					array = version.Split(array2, (StringSplitOptions)(1));
					if (array.Length != 0)
					{
						num = 10;
						break;
					}
					goto IL_0110;
				}
				case 0:
					return simpleVerDict[version];
				default:
					Log.Error((string)("[VersionUtil] version can't be null!"));
					return 0;
				case 4:
					if (array.Length > 2)
					{
						num = 6;
						break;
					}
					goto IL_0140;
				case 11:
					int.TryParse(array[3], out result4);
					goto IL_011c;
				case 10:
					int.TryParse(array[0], out result);
					goto IL_0110;
				case 6:
					int.TryParse(array[2], out result3);
					goto IL_0140;
				case 5:
					num = (simpleVerDict.ContainsKey(version) ? 0 : 7);
					break;
				case 8:
					if (array.Length > ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 1;
						break;
					}
					goto IL_00e7;
				case 3:
					if (array.Length > 3)
					{
						num = 11;
						break;
					}
					goto IL_011c;
				case 2:
					{
						int num2 = ExprUtility.Multiply((result), (100000000)) + result2 * 100000 + result3 * ExprUtility.Multiply((654786763), (-1431824712)) + result4;
						simpleVerDict.Add(version, num2);
						return num2;
					}
					IL_00e7:
					num = 4;
					break;
					IL_0110:
					num = 8;
					break;
					IL_011c:
					num = 2;
					break;
					IL_0140:
					num = 3;
					break;
				}
			}
		}

		public static bool Il2cppVersionToSimpleVersion(string rawVersion, out int simplever)
		{
			int num = 1;
			string[] array = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					Log.Error((string)("[VersionUtil] Version is not an integer"));
					return (byte)(0) != 0;
				case 0:
				{
					string[] array2 = new string[1];
					array2[0] = "|";
					array = rawVersion.Split(array2, (StringSplitOptions)(1));
					num = ((array.Length == 2) ? 4 : 3);
					break;
				}
				case 3:
					Log.Error((string)("[VersionUtil] RawVersion length is not 2"));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					Log.Error((string)("[VersionUtil] Empty rawVersion"));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					simplever = 0;
					num = (string.IsNullOrEmpty(rawVersion) ? 2 : 0);
					break;
				case 4:
					num = (int.TryParse(array[0], out simplever) ? 5 : 6);
					break;
				case 5:
					return (byte)(1) != 0;
				}
			}
		}

		public static int CompareVersion(string version1, string version2)
		{
			int num = VersionUtil.toSimpleVersion((string)(version1));
			int value = VersionUtil.toSimpleVersion((string)(version2));
			return num.CompareTo(value);
		}

		public static bool CompareBattleVersion(int ver1, int ver2)
		{
			return ver1 / 100000 == ExprUtility.Divide((ver2), (100000));
		}

		public static bool CompareBusTeamBattleResVersion(int ver1, int ver2)
		{
			return ((Math.Abs(ExprUtility.Subtract((ver1 / 100000), (ver2 / 100000))) > 10) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
		}

		public static bool CompareCCVersion(int ver1, int ver2)
		{
			return ver1 % 100000 / ExprUtility.Multiply((654786763), (-1431824712)) == ver2 % 100000 / (1000);
		}

		public static string toStringVersion(int vernum)
		{
			int num = vernum / 100000000;
			vernum %= 100000000;
			int num2 = ExprUtility.Divide((vernum), (100000));
			vernum = ExprUtility.Rem((vernum), (100000));
			int num3 = vernum / ExprUtility.Multiply((654786763), (-1431824712));
			vernum %= ExprUtility.Multiply((654786763), (-1431824712));
			int num4 = vernum;
			return ZString.Concat((num), (string)("."), (num2), (string)("."), (num3), (string)("."), (num4));
		}

		public static uint GetAppVer(ulong ver64)
		{
			return (uint)(ver64 >> 32);
		}

		public static uint GetResVer(ulong ver64)
		{
			return (uint)ExprUtility.And(((long)ver64), ((uint)-1));
		}

		public static int compareForPVP(ulong ver1, uint appver2, uint resver2)
		{
			uint num = (uint)(ver1 >> 32);
			uint num2 = (uint)(ver1 & (uint)-1);
			return VersionUtil.compareForPVP((num), (num2), (appver2), (resver2));
		}

		public static int compareForPVP(ulong ver1, ulong ver2)
		{
			uint num = (uint)(ver1 >> 32);
			uint num2 = (uint)(ver1 & (uint)-1);
			uint num3 = (uint)(ver2 >> 32);
			uint num4 = (uint)ExprUtility.And(((long)ver2), ((uint)-1));
			return VersionUtil.compareForPVP((num), (num2), (num3), (num4));
		}

		public static int compareForPVP(uint appver1, uint resver1, uint appver2, uint resver2)
		{
			int num = 0;
			ulong num2 = default;
			ulong num3 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return 1;
				case 2:
					if (num2 >= num3)
					{
						num = 1;
						break;
					}
					return -1;
				default:
					appver1 = appver1 / (uint)100000 * (uint)100000;
					resver1 = (uint)(ExprUtility.DivideUn(((int)resver1), (100000)) * 100000);
					appver2 = appver2 / (uint)100000 * (uint)100000;
					resver2 = resver2 / (uint)100000 * (uint)100000;
					num2 = ((ulong)appver1 << 32) | resver1;
					num3 = (ulong)ExprUtility.Or((ExprUtility.ShiftLeft((appver2), (32))), (resver2));
					num = ((num2 <= num3) ? 2 : 3);
					break;
				case 1:
					return 0;
				}
			}
		}
	}
}
