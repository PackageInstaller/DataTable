namespace Lens.Gameplay.Modules.BigWorld;

public sealed class MyMath
{
	public static MyFloat Pi = MyFloat.Pi;

	public static MyFloat PI = MyFloat.Pi;

	public static MyFloat PiOver2 = MyFloat.PiOver2;

	public static MyFloat Epsilon = MyFloat.Epsilon;

	public static MyFloat Deg2Rad = MyFloat.Deg2Rad;

	public static MyFloat Rad2Deg = MyFloat.Rad2Deg;

	private static readonly int[] MultiplyDeBruijnBitPosition = new int[32]
	{
		0, 9, 1, 10, 13, 21, 2, 29, 11, 14,
		16, 18, 22, 25, 3, 30, 8, 12, 20, 28,
		15, 17, 24, 7, 19, 27, 23, 6, 26, 5,
		4, 31
	};

	public static readonly int[] logValue = new int[1000]
	{
		-6907, -6214, -5809, -5521, -5298, -5115, -4961, -4828, -4710, -4605,
		-4509, -4422, -4342, -4268, -4199, -4135, -4074, -4017, -3963, -3912,
		-3863, -3816, -3772, -3729, -3688, -3649, -3611, -3575, -3540, -3506,
		-3473, -3442, -3411, -3381, -3352, -3324, -3296, -3270, -3244, -3218,
		-3194, -3170, -3146, -3123, -3101, -3079, -3057, -3036, -3015, -2995,
		-2975, -2956, -2937, -2918, -2900, -2882, -2864, -2847, -2830, -2813,
		-2796, -2780, -2764, -2748, -2733, -2718, -2703, -2688, -2673, -2659,
		-2645, -2631, -2617, -2603, -2590, -2577, -2563, -2551, -2538, -2525,
		-2513, -2501, -2488, -2476, -2465, -2453, -2441, -2430, -2419, -2407,
		-2396, -2385, -2375, -2364, -2353, -2343, -2333, -2322, -2312, -2302,
		-2292, -2282, -2273, -2263, -2253, -2244, -2234, -2225, -2216, -2207,
		-2198, -2189, -2180, -2171, -2162, -2154, -2145, -2137, -2128, -2120,
		-2111, -2103, -2095, -2087, -2079, -2071, -2063, -2055, -2047, -2040,
		-2032, -2024, -2017, -2009, -2002, -1995, -1987, -1980, -1973, -1966,
		-1958, -1951, -1944, -1937, -1931, -1924, -1917, -1910, -1903, -1897,
		-1890, -1883, -1877, -1870, -1864, -1857, -1851, -1845, -1838, -1832,
		-1826, -1820, -1814, -1807, -1801, -1795, -1789, -1783, -1777, -1771,
		-1766, -1760, -1754, -1748, -1742, -1737, -1731, -1725, -1720, -1714,
		-1709, -1703, -1698, -1692, -1687, -1682, -1676, -1671, -1666, -1660,
		-1655, -1650, -1645, -1639, -1634, -1629, -1624, -1619, -1614, -1609,
		-1604, -1599, -1594, -1589, -1584, -1579, -1575, -1570, -1565, -1560,
		-1555, -1551, -1546, -1541, -1537, -1532, -1527, -1523, -1518, -1514,
		-1509, -1505, -1500, -1496, -1491, -1487, -1482, -1478, -1474, -1469,
		-1465, -1461, -1456, -1452, -1448, -1443, -1439, -1435, -1431, -1427,
		-1422, -1418, -1414, -1410, -1406, -1402, -1398, -1394, -1390, -1386,
		-1382, -1378, -1374, -1370, -1366, -1362, -1358, -1354, -1350, -1347,
		-1343, -1339, -1335, -1331, -1328, -1324, -1320, -1316, -1313, -1309,
		-1305, -1301, -1298, -1294, -1290, -1287, -1283, -1280, -1276, -1272,
		-1269, -1265, -1262, -1258, -1255, -1251, -1248, -1244, -1241, -1237,
		-1234, -1231, -1227, -1224, -1220, -1217, -1214, -1210, -1207, -1203,
		-1200, -1197, -1194, -1190, -1187, -1184, -1180, -1177, -1174, -1171,
		-1167, -1164, -1161, -1158, -1155, -1152, -1148, -1145, -1142, -1139,
		-1136, -1133, -1130, -1127, -1123, -1120, -1117, -1114, -1111, -1108,
		-1105, -1102, -1099, -1096, -1093, -1090, -1087, -1084, -1081, -1078,
		-1075, -1072, -1070, -1067, -1064, -1061, -1058, -1055, -1052, -1049,
		-1046, -1044, -1041, -1038, -1035, -1032, -1030, -1027, -1024, -1021,
		-1018, -1016, -1013, -1010, -1007, -1005, -1002, -999, -996, -994,
		-991, -988, -986, -983, -980, -978, -975, -972, -970, -967,
		-964, -962, -959, -957, -954, -951, -949, -946, -944, -941,
		-939, -936, -933, -931, -928, -926, -923, -921, -918, -916,
		-913, -911, -908, -906, -903, -901, -898, -896, -894, -891,
		-889, -886, -884, -881, -879, -877, -874, -872, -869, -867,
		-865, -862, -860, -858, -855, -853, -850, -848, -846, -843,
		-841, -839, -837, -834, -832, -830, -827, -825, -823, -820,
		-818, -816, -814, -811, -809, -807, -805, -802, -800, -798,
		-796, -794, -791, -789, -787, -785, -783, -780, -778, -776,
		-774, -772, -770, -767, -765, -763, -761, -759, -757, -755,
		-752, -750, -748, -746, -744, -742, -740, -738, -736, -733,
		-731, -729, -727, -725, -723, -721, -719, -717, -715, -713,
		-711, -709, -707, -705, -703, -701, -699, -697, -695, -693,
		-691, -689, -687, -685, -683, -681, -679, -677, -675, -673,
		-671, -669, -667, -665, -663, -661, -659, -657, -655, -653,
		-652, -650, -648, -646, -644, -642, -640, -638, -636, -634,
		-632, -631, -629, -627, -625, -623, -621, -619, -618, -616,
		-614, -612, -610, -608, -606, -605, -603, -601, -599, -597,
		-596, -594, -592, -590, -588, -586, -585, -583, -581, -579,
		-578, -576, -574, -572, -570, -569, -567, -565, -563, -562,
		-560, -558, -556, -555, -553, -551, -549, -548, -546, -544,
		-543, -541, -539, -537, -536, -534, -532, -531, -529, -527,
		-525, -524, -522, -520, -519, -517, -515, -514, -512, -510,
		-509, -507, -505, -504, -502, -500, -499, -497, -495, -494,
		-492, -491, -489, -487, -486, -484, -482, -481, -479, -478,
		-476, -474, -473, -471, -470, -468, -466, -465, -463, -462,
		-460, -458, -457, -455, -454, -452, -450, -449, -447, -446,
		-444, -443, -441, -440, -438, -436, -435, -433, -432, -430,
		-429, -427, -426, -424, -423, -421, -420, -418, -417, -415,
		-414, -412, -410, -409, -407, -406, -404, -403, -401, -400,
		-398, -397, -396, -394, -393, -391, -390, -388, -387, -385,
		-384, -382, -381, -379, -378, -376, -375, -373, -372, -371,
		-369, -368, -366, -365, -363, -362, -360, -359, -358, -356,
		-355, -353, -352, -350, -349, -348, -346, -345, -343, -342,
		-341, -339, -338, -336, -335, -334, -332, -331, -329, -328,
		-327, -325, -324, -322, -321, -320, -318, -317, -316, -314,
		-313, -311, -310, -309, -307, -306, -305, -303, -302, -301,
		-299, -298, -297, -295, -294, -293, -291, -290, -289, -287,
		-286, -285, -283, -282, -281, -279, -278, -277, -275, -274,
		-273, -271, -270, -269, -267, -266, -265, -263, -262, -261,
		-260, -258, -257, -256, -254, -253, -252, -251, -249, -248,
		-247, -245, -244, -243, -242, -240, -239, -238, -236, -235,
		-234, -233, -231, -230, -229, -228, -226, -225, -224, -223,
		-221, -220, -219, -218, -216, -215, -214, -213, -211, -210,
		-209, -208, -207, -205, -204, -203, -202, -200, -199, -198,
		-197, -196, -194, -193, -192, -191, -189, -188, -187, -186,
		-185, -183, -182, -181, -180, -179, -177, -176, -175, -174,
		-173, -171, -170, -169, -168, -167, -166, -164, -163, -162,
		-161, -160, -158, -157, -156, -155, -154, -153, -151, -150,
		-149, -148, -147, -146, -145, -143, -142, -141, -140, -139,
		-138, -136, -135, -134, -133, -132, -131, -130, -128, -127,
		-126, -125, -124, -123, -122, -121, -119, -118, -117, -116,
		-115, -114, -113, -112, -110, -109, -108, -107, -106, -105,
		-104, -103, -102, -100, -99, -98, -97, -96, -95, -94,
		-93, -92, -91, -89, -88, -87, -86, -85, -84, -83,
		-82, -81, -80, -79, -77, -76, -75, -74, -73, -72,
		-71, -70, -69, -68, -67, -66, -65, -64, -62, -61,
		-60, -59, -58, -57, -56, -55, -54, -53, -52, -51,
		-50, -49, -48, -47, -46, -44, -43, -42, -41, -40,
		-39, -38, -37, -36, -35, -34, -33, -32, -31, -30,
		-29, -28, -27, -26, -25, -24, -23, -22, -21, -20,
		-19, -18, -17, -16, -15, -14, -13, -12, -11, -10,
		-9, -8, -7, -6, -5, -4, -3, -2, -1, 0
	};

	public static MyFloat Sqrt(MyFloat number)
	{
		return MyFloat.Sqrt(number);
	}

	public static int Log2(int v)
	{
		v |= v >> 1;
		v |= v >> 2;
		v |= v >> 4;
		v |= v >> 8;
		v |= v >> 16;
		return MultiplyDeBruijnBitPosition[(uint)((long)v * 130329821L) >> 27];
	}

	public static MyFloat Max(MyFloat val1, MyFloat val2)
	{
		if (!(val1 > val2))
		{
			return val2;
		}
		return val1;
	}

	public static int Max(int val1, int val2)
	{
		if (val1 <= val2)
		{
			return val2;
		}
		return val1;
	}

	public static MyFloat Min(MyFloat val1, MyFloat val2)
	{
		if (!(val1 < val2))
		{
			return val2;
		}
		return val1;
	}

	public static int Min(int val1, int val2)
	{
		if (val1 >= val2)
		{
			return val2;
		}
		return val1;
	}

	public static MyFloat Max(MyFloat val1, MyFloat val2, MyFloat val3)
	{
		MyFloat myFloat = ((val1 > val2) ? val1 : val2);
		if (!(myFloat > val3))
		{
			return val3;
		}
		return myFloat;
	}

	public static MyFloat Clamp(MyFloat value, MyFloat min, MyFloat max)
	{
		value = ((value > max) ? max : value);
		value = ((value < min) ? min : value);
		return value;
	}

	public static MyFloat Clamp01(MyFloat a)
	{
		if (a < MyFloat.Zero)
		{
			return MyFloat.Zero;
		}
		if (a > MyFloat.One)
		{
			return MyFloat.One;
		}
		return a;
	}

	public static void Absolute(ref MyMatrix matrix, out MyMatrix result)
	{
		result.M11 = MyFloat.Abs(matrix.M11);
		result.M12 = MyFloat.Abs(matrix.M12);
		result.M13 = MyFloat.Abs(matrix.M13);
		result.M21 = MyFloat.Abs(matrix.M21);
		result.M22 = MyFloat.Abs(matrix.M22);
		result.M23 = MyFloat.Abs(matrix.M23);
		result.M31 = MyFloat.Abs(matrix.M31);
		result.M32 = MyFloat.Abs(matrix.M32);
		result.M33 = MyFloat.Abs(matrix.M33);
	}

	public static MyFloat Sin(MyFloat value)
	{
		return MyFloat.Sin(value);
	}

	public static MyFloat Cos(MyFloat value)
	{
		return MyFloat.Cos(value);
	}

	public static void SinCos(out MyFloat s, out MyFloat c, MyFloat radians)
	{
		s = MyFloat.Sin(radians);
		c = MyFloat.Cos(radians);
	}

	public static MyFloat Tan(MyFloat value)
	{
		return MyFloat.Tan(value);
	}

	public static MyFloat Asin(MyFloat value)
	{
		return MyFloat.Asin(value);
	}

	public static MyFloat Acos(MyFloat value)
	{
		return MyFloat.Acos(value);
	}

	public static MyFloat Atan(MyFloat value)
	{
		return MyFloat.Atan(value);
	}

	public static MyFloat Atan2(MyFloat y, MyFloat x)
	{
		return MyFloat.Atan2(y, x);
	}

	public static MyFloat Floor(MyFloat value)
	{
		return MyFloat.Floor(value);
	}

	public static int FloorToInt(MyFloat a)
	{
		return a;
	}

	public static MyFloat Ceiling(MyFloat value)
	{
		return value;
	}

	public static MyFloat Round(MyFloat value)
	{
		return MyFloat.Round(value);
	}

	public static int Sign(MyFloat value)
	{
		return MyFloat.Sign(value);
	}

	public static MyFloat Abs(MyFloat value)
	{
		return MyFloat.Abs(value);
	}

	public static MyFloat Barycentric(MyFloat value1, MyFloat value2, MyFloat value3, MyFloat amount1, MyFloat amount2)
	{
		return value1 + (value2 - value1) * amount1 + (value3 - value1) * amount2;
	}

	public static MyFloat CatmullRom(MyFloat value1, MyFloat value2, MyFloat value3, MyFloat value4, MyFloat amount)
	{
		MyFloat myFloat = amount * amount;
		MyFloat myFloat2 = myFloat * amount;
		return MyFloat.Half * (2 * value2 + (value3 - value1) * amount + (2 * value1 - 5 * value2 + 4 * value3 - value4) * myFloat + (3 * value2 - value1 - 3 * value3 + value4) * myFloat2);
	}

	public static MyFloat Distance(MyFloat value1, MyFloat value2)
	{
		return MyFloat.Abs(value1 - value2);
	}

	public static MyFloat Hermite(MyFloat value1, MyFloat tangent1, MyFloat value2, MyFloat tangent2, MyFloat amount)
	{
		MyFloat myFloat = amount * amount * amount;
		MyFloat myFloat2 = amount * amount;
		if (amount == MyFloat.Zero)
		{
			return value1;
		}
		if (amount == MyFloat.One)
		{
			return value2;
		}
		return (2 * value1 - 2 * value2 + tangent2 + tangent1) * myFloat + (3 * value2 - 3 * value1 - 2 * tangent1 - tangent2) * myFloat2 + tangent1 * amount + value1;
	}

	public static MyFloat Lerp(MyFloat value1, MyFloat value2, MyFloat amount)
	{
		return value1 + (value2 - value1) * amount;
	}

	public static MyFloat SmoothStep(MyFloat value1, MyFloat value2, MyFloat amount)
	{
		MyFloat amount2 = Clamp(amount, 0, 1);
		return Hermite(value1, 0, value2, 0, amount2);
	}

	public static MyFloat Dot(MyVector2 u, MyVector2 v)
	{
		return MyVector2.Dot(u, v);
	}

	public static MyFloat Dot(MyVector3 lhs, MyVector3 rhs)
	{
		return MyVector3.Dot(lhs, rhs);
	}

	public static MyVector3 Cross(MyVector3 lhs, MyVector3 rhs)
	{
		return MyVector3.Cross(lhs, rhs);
	}

	public static MyFloat Cross(MyVector2 u, MyVector2 v)
	{
		return MyVector2.Cross(u, v);
	}

	public static MyFloat Sqr(MyFloat v)
	{
		return v * v;
	}

	public static bool IsClockWise(MyVector2 v1, MyVector2 v2)
	{
		MyVector3 vector = new MyVector3(v1.x, MyFloat.Zero, v1.y);
		MyVector3 vector2 = new MyVector3(v2.x, MyFloat.Zero, v2.y);
		return MyVector3.Cross(vector, vector2).y._serializedValue > 0;
	}

	public static MyFloat Pow(MyFloat a, MyFloat b)
	{
		return MyFloat.Pow(a, b);
	}
}
