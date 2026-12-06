using System;
using System.Globalization;
using LitJson;

public static class HFCNKDNKFHF
{
	public const int JBFJPNPALEP = 1;

	public const int FJGKENMBLCB = 0;

	public const int FOAOBHBDEIB = -1;

	public static int HMJGALHBBFB(JsonData EANBKMBGOBJ, string JJHIEGJDPCP, bool ILCDJPJKMIA, out bool IMBDBDFDNLH, string AGFOOEIJDHF)
	{
		int num = HMJGALHBBFB(EANBKMBGOBJ, JJHIEGJDPCP, ILCDJPJKMIA, out IMBDBDFDNLH);
		AAGOJAIJANM(num, JJHIEGJDPCP, AGFOOEIJDHF);
		return num;
	}

	public static int ACMNDLPPGCA<TEnum>(JsonData EANBKMBGOBJ, string JJHIEGJDPCP, TEnum ILCDJPJKMIA, out TEnum IMBDBDFDNLH) where TEnum : struct
	{
		IMBDBDFDNLH = ILCDJPJKMIA;
		if (!NNBDGEFNIIM(EANBKMBGOBJ, JJHIEGJDPCP, out var NMHIDLMLBHE))
		{
			return 1;
		}
		if (!typeof(TEnum).IsEnum)
		{
			return -1;
		}
		try
		{
			if (DLNPKECBFEP(NMHIDLMLBHE, out var PLDNADKNAIA))
			{
				IMBDBDFDNLH = (TEnum)Enum.ToObject(typeof(TEnum), PLDNADKNAIA);
				return 0;
			}
			if (NMHIDLMLBHE.IsString && Enum.TryParse<TEnum>(((string)NMHIDLMLBHE).Trim(), ignoreCase: true, out var result))
			{
				IMBDBDFDNLH = result;
				return 0;
			}
		}
		catch
		{
		}
		return -1;
	}

	public static int ACMNDLPPGCA<TEnum>(JsonData EANBKMBGOBJ, string JJHIEGJDPCP, TEnum ILCDJPJKMIA, out TEnum IMBDBDFDNLH, string AGFOOEIJDHF) where TEnum : struct
	{
		int num = ACMNDLPPGCA(EANBKMBGOBJ, JJHIEGJDPCP, ILCDJPJKMIA, out IMBDBDFDNLH);
		AAGOJAIJANM(num, JJHIEGJDPCP, AGFOOEIJDHF);
		return num;
	}

	public static int JIEGBJCGBEH(JsonData EANBKMBGOBJ, string JJHIEGJDPCP, long ILCDJPJKMIA, out long IMBDBDFDNLH)
	{
		IMBDBDFDNLH = ILCDJPJKMIA;
		if (!NNBDGEFNIIM(EANBKMBGOBJ, JJHIEGJDPCP, out var NMHIDLMLBHE))
		{
			return 1;
		}
		if (!DLNPKECBFEP(NMHIDLMLBHE, out var PLDNADKNAIA))
		{
			return -1;
		}
		IMBDBDFDNLH = PLDNADKNAIA;
		return 0;
	}

	private static bool DLNPKECBFEP(JsonData NMHIDLMLBHE, out long PLDNADKNAIA)
	{
		PLDNADKNAIA = 0L;
		if (NMHIDLMLBHE == null)
		{
			return false;
		}
		try
		{
			if (NMHIDLMLBHE.IsInt)
			{
				PLDNADKNAIA = (int)NMHIDLMLBHE;
				return true;
			}
			if (NMHIDLMLBHE.IsLong)
			{
				PLDNADKNAIA = (long)NMHIDLMLBHE;
				return true;
			}
			if (NMHIDLMLBHE.IsDouble)
			{
				PLDNADKNAIA = (long)(double)NMHIDLMLBHE;
				return true;
			}
			if (NMHIDLMLBHE.IsBoolean)
			{
				PLDNADKNAIA = (((bool)NMHIDLMLBHE) ? 1 : 0);
				return true;
			}
			if (NMHIDLMLBHE.IsString)
			{
				return long.TryParse(((string)NMHIDLMLBHE).Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out PLDNADKNAIA);
			}
		}
		catch
		{
		}
		return false;
	}

	public static int HMJGALHBBFB(JsonData EANBKMBGOBJ, string JJHIEGJDPCP, bool ILCDJPJKMIA, out bool IMBDBDFDNLH)
	{
		IMBDBDFDNLH = ILCDJPJKMIA;
		if (!NNBDGEFNIIM(EANBKMBGOBJ, JJHIEGJDPCP, out var NMHIDLMLBHE))
		{
			return 1;
		}
		try
		{
			if (NMHIDLMLBHE.IsBoolean)
			{
				IMBDBDFDNLH = (bool)NMHIDLMLBHE;
				return 0;
			}
			if (NMHIDLMLBHE.IsString && bool.TryParse(((string)NMHIDLMLBHE).Trim(), out var result))
			{
				IMBDBDFDNLH = result;
				return 0;
			}
			if (LBCDCOHPIMI(NMHIDLMLBHE, out var PLDNADKNAIA))
			{
				IMBDBDFDNLH = Math.Abs(PLDNADKNAIA) > double.Epsilon;
				return 0;
			}
		}
		catch
		{
		}
		return -1;
	}

	public static int MLILENKCDAA(JsonData EANBKMBGOBJ, string JJHIEGJDPCP, double ILCDJPJKMIA, out double IMBDBDFDNLH)
	{
		IMBDBDFDNLH = ILCDJPJKMIA;
		if (!NNBDGEFNIIM(EANBKMBGOBJ, JJHIEGJDPCP, out var NMHIDLMLBHE))
		{
			return 1;
		}
		if (!LBCDCOHPIMI(NMHIDLMLBHE, out var PLDNADKNAIA))
		{
			return -1;
		}
		IMBDBDFDNLH = PLDNADKNAIA;
		return 0;
	}

	public static int EMNDFIBKDBE(JsonData EANBKMBGOBJ, string JJHIEGJDPCP, float ILCDJPJKMIA, out float IMBDBDFDNLH)
	{
		IMBDBDFDNLH = ILCDJPJKMIA;
		if (!NNBDGEFNIIM(EANBKMBGOBJ, JJHIEGJDPCP, out var NMHIDLMLBHE))
		{
			return 1;
		}
		if (!LBCDCOHPIMI(NMHIDLMLBHE, out var PLDNADKNAIA))
		{
			return -1;
		}
		IMBDBDFDNLH = (float)PLDNADKNAIA;
		return 0;
	}

	public static int OOCOIBFDPPE(JsonData EANBKMBGOBJ, string JJHIEGJDPCP, int ILCDJPJKMIA, out int IMBDBDFDNLH)
	{
		IMBDBDFDNLH = ILCDJPJKMIA;
		if (!NNBDGEFNIIM(EANBKMBGOBJ, JJHIEGJDPCP, out var NMHIDLMLBHE))
		{
			return 1;
		}
		if (!DLNPKECBFEP(NMHIDLMLBHE, out var PLDNADKNAIA))
		{
			return -1;
		}
		IMBDBDFDNLH = (int)PLDNADKNAIA;
		return 0;
	}

	public static int OOCOIBFDPPE(JsonData EANBKMBGOBJ, string JJHIEGJDPCP, int ILCDJPJKMIA, out int IMBDBDFDNLH, string AGFOOEIJDHF)
	{
		int num = OOCOIBFDPPE(EANBKMBGOBJ, JJHIEGJDPCP, ILCDJPJKMIA, out IMBDBDFDNLH);
		AAGOJAIJANM(num, JJHIEGJDPCP, AGFOOEIJDHF);
		return num;
	}

	public static int IEHPKLPNECJ(JsonData EANBKMBGOBJ, string JJHIEGJDPCP, string ILCDJPJKMIA, out string IMBDBDFDNLH)
	{
		IMBDBDFDNLH = ILCDJPJKMIA;
		if (!NNBDGEFNIIM(EANBKMBGOBJ, JJHIEGJDPCP, out var NMHIDLMLBHE))
		{
			return 1;
		}
		try
		{
			IMBDBDFDNLH = (NMHIDLMLBHE.IsString ? ((string)NMHIDLMLBHE) : NMHIDLMLBHE.ToJson());
			return 0;
		}
		catch
		{
			IMBDBDFDNLH = ILCDJPJKMIA;
			return -1;
		}
	}

	public static int MLILENKCDAA(JsonData EANBKMBGOBJ, string JJHIEGJDPCP, double ILCDJPJKMIA, out double IMBDBDFDNLH, string AGFOOEIJDHF)
	{
		int num = MLILENKCDAA(EANBKMBGOBJ, JJHIEGJDPCP, ILCDJPJKMIA, out IMBDBDFDNLH);
		AAGOJAIJANM(num, JJHIEGJDPCP, AGFOOEIJDHF);
		return num;
	}

	public static int IEHPKLPNECJ(JsonData EANBKMBGOBJ, string JJHIEGJDPCP, string ILCDJPJKMIA, out string IMBDBDFDNLH, string AGFOOEIJDHF)
	{
		int num = IEHPKLPNECJ(EANBKMBGOBJ, JJHIEGJDPCP, ILCDJPJKMIA, out IMBDBDFDNLH);
		AAGOJAIJANM(num, JJHIEGJDPCP, AGFOOEIJDHF);
		return num;
	}

	private static bool LBCDCOHPIMI(JsonData NMHIDLMLBHE, out double PLDNADKNAIA)
	{
		PLDNADKNAIA = 0.0;
		if (NMHIDLMLBHE == null)
		{
			return false;
		}
		try
		{
			if (NMHIDLMLBHE.IsDouble)
			{
				PLDNADKNAIA = (double)NMHIDLMLBHE;
				return true;
			}
			if (NMHIDLMLBHE.IsInt)
			{
				PLDNADKNAIA = (int)NMHIDLMLBHE;
				return true;
			}
			if (NMHIDLMLBHE.IsLong)
			{
				PLDNADKNAIA = (long)NMHIDLMLBHE;
				return true;
			}
			if (NMHIDLMLBHE.IsBoolean)
			{
				PLDNADKNAIA = (((bool)NMHIDLMLBHE) ? 1 : 0);
				return true;
			}
			if (NMHIDLMLBHE.IsString)
			{
				return double.TryParse(((string)NMHIDLMLBHE).Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out PLDNADKNAIA);
			}
		}
		catch
		{
		}
		return false;
	}

	public static void AAGOJAIJANM(int CLPIBAHMDDP, string JJHIEGJDPCP, string AGFOOEIJDHF = null)
	{
		if (CLPIBAHMDDP < 0)
		{
			string arg = (string.IsNullOrEmpty(AGFOOEIJDHF) ? "[DarkovAiSys]" : ("[DarkovAiSys] [" + AGFOOEIJDHF + "]"));
			ICGIBJMKKJL.HCACLDKOOCC($"{arg} 参数 '{JJHIEGJDPCP}' 类型不匹配（错误码={CLPIBAHMDDP}），已回退默认值。");
		}
	}

	public static int EMNDFIBKDBE(JsonData EANBKMBGOBJ, string JJHIEGJDPCP, float ILCDJPJKMIA, out float IMBDBDFDNLH, string AGFOOEIJDHF)
	{
		int num = EMNDFIBKDBE(EANBKMBGOBJ, JJHIEGJDPCP, ILCDJPJKMIA, out IMBDBDFDNLH);
		AAGOJAIJANM(num, JJHIEGJDPCP, AGFOOEIJDHF);
		return num;
	}

	public static int JIEGBJCGBEH(JsonData EANBKMBGOBJ, string JJHIEGJDPCP, long ILCDJPJKMIA, out long IMBDBDFDNLH, string AGFOOEIJDHF)
	{
		int num = JIEGBJCGBEH(EANBKMBGOBJ, JJHIEGJDPCP, ILCDJPJKMIA, out IMBDBDFDNLH);
		AAGOJAIJANM(num, JJHIEGJDPCP, AGFOOEIJDHF);
		return num;
	}

	private static bool NNBDGEFNIIM(JsonData EANBKMBGOBJ, string JJHIEGJDPCP, out JsonData NMHIDLMLBHE)
	{
		NMHIDLMLBHE = null;
		if (EANBKMBGOBJ == null || !EANBKMBGOBJ.IsObject || string.IsNullOrEmpty(JJHIEGJDPCP) || !EANBKMBGOBJ.Keys.Contains(JJHIEGJDPCP))
		{
			return false;
		}
		NMHIDLMLBHE = EANBKMBGOBJ.get_Item(JJHIEGJDPCP);
		return true;
	}
}
