using System;
using System.Collections.Generic;
using System.Globalization;
using CommonFrameWork;
using UnityEngine;

public sealed class PNIPONLFCAK
{
	private const float LEBBALAPMAH = 100f;

	private static readonly string[] PIEODMFCFNP = new string[3] { "yyyyMMdd,HH:mm:ss", "yyyyMMdd HH:mm:ss", "yyyyMMdd|HH|mm|ss" };

	private static DJBOAAOECFO LPHJFJJMDLJ(string OHONBAIHFMB)
	{
		if (!GGBKICGLDJP(OHONBAIHFMB, out var IMBDBDFDNLH))
		{
			return new DJBOAAOECFO(LJFHNGCDIMH: false, BAIKEJMNMLB: true, "当前天气=指定Id", "参数1解析失败:\"" + OHONBAIHFMB + "\"");
		}
		NNPMFOJLHLO nNPMFOJLHLO = DMAIBPDOCDD.NLLDHFAACJG;
		if (nNPMFOJLHLO == null)
		{
			return new DJBOAAOECFO(LJFHNGCDIMH: false, BAIKEJMNMLB: false, $"当前天气={IMBDBDFDNLH}", "天气管理器未初始化");
		}
		return new DJBOAAOECFO(nNPMFOJLHLO.HJAJDIOHKIK == IMBDBDFDNLH, BAIKEJMNMLB: false, $"当前天气={IMBDBDFDNLH}", $"当前天气={nNPMFOJLHLO.HJAJDIOHKIK}");
	}

	public static DJBOAAOECFO MLHKAJMOIDA(OILMGFLEBNC FJPEDDJOIPP)
	{
		if (FJPEDDJOIPP == null)
		{
			return new DJBOAAOECFO(LJFHNGCDIMH: false, BAIKEJMNMLB: true, "有效条件", "条件对象为空");
		}
		return FJPEDDJOIPP.NLCEOGLCJCH switch
		{
			KNILGICBDAN.EsConditionWeatherNow => LPHJFJJMDLJ(FJPEDDJOIPP.EIJHCFIFEOE), 
			KNILGICBDAN.EsConditionItemGet => AGKLECDHBPC(FJPEDDJOIPP.EIJHCFIFEOE, FJPEDDJOIPP.MOMDNMIEKKE), 
			KNILGICBDAN.EsConditionPositionIn => JFFEAMHLNAN(FJPEDDJOIPP.EIJHCFIFEOE, FJPEDDJOIPP.MOMDNMIEKKE), 
			KNILGICBDAN.EsConditionServerTime => IFEIEOPDJBM(FJPEDDJOIPP.EIJHCFIFEOE), 
			KNILGICBDAN.EsConditionTimeNow => GJEHDCFFOGA(FJPEDDJOIPP.EIJHCFIFEOE), 
			KNILGICBDAN.EsConditionStageNow => NOHNPFINNOM(FJPEDDJOIPP.EIJHCFIFEOE), 
			KNILGICBDAN.EsConditionGunGet => LKPGDIKKKCI(FJPEDDJOIPP.EIJHCFIFEOE), 
			_ => new DJBOAAOECFO(LJFHNGCDIMH: false, BAIKEJMNMLB: true, "已知条件类型", $"未知/缺失类型({(int)FJPEDDJOIPP.NLCEOGLCJCH}),恒不满足"), 
		};
	}

	public static bool DOKFFFJFPCG(OILMGFLEBNC FJPEDDJOIPP, out Vector3 OEKBDIEELED, out float KKLLNAOJDIL)
	{
		OEKBDIEELED = Vector3.zero;
		KKLLNAOJDIL = 0f;
		if (FJPEDDJOIPP == null || FJPEDDJOIPP.NLCEOGLCJCH != KNILGICBDAN.EsConditionPositionIn)
		{
			return false;
		}
		if (!PMBEEJMHJCK(FJPEDDJOIPP.EIJHCFIFEOE, out OEKBDIEELED) || !ICJANPIPHMB(FJPEDDJOIPP.MOMDNMIEKKE, out var IMBDBDFDNLH) || IMBDBDFDNLH <= 0f)
		{
			return false;
		}
		KKLLNAOJDIL = IMBDBDFDNLH / 100f;
		return true;
	}

	private static DJBOAAOECFO GJEHDCFFOGA(string OHONBAIHFMB)
	{
		if (!int.TryParse(OHONBAIHFMB, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) || result < 0 || result > 24)
		{
			return new DJBOAAOECFO(LJFHNGCDIMH: false, BAIKEJMNMLB: true, "游戏时辰达标", "参数1须为0~24:\"" + OHONBAIHFMB + "\"");
		}
		if (result == 24)
		{
			result = 0;
		}
		NNPMFOJLHLO nNPMFOJLHLO = DMAIBPDOCDD.NLLDHFAACJG;
		if (nNPMFOJLHLO == null)
		{
			return new DJBOAAOECFO(LJFHNGCDIMH: false, BAIKEJMNMLB: false, $"游戏时辰={result}点", "时间天气管理器未初始化");
		}
		return new DJBOAAOECFO(nNPMFOJLHLO.AIIEFCPAAPD == result, BAIKEJMNMLB: false, $"游戏时辰={result}点(整点相等判定,非区间)", $"当前时辰={nNPMFOJLHLO.AIIEFCPAAPD}点");
	}

	private static DJBOAAOECFO AGKLECDHBPC(string AOOIKDNGDCE, string LEIMKEIIKAK)
	{
		if (!GGBKICGLDJP(AOOIKDNGDCE, out var IMBDBDFDNLH))
		{
			return new DJBOAAOECFO(LJFHNGCDIMH: false, BAIKEJMNMLB: true, "持有指定道具", "参数1道具Id解析失败:\"" + AOOIKDNGDCE + "\"");
		}
		if (!int.TryParse(LEIMKEIIKAK, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) || result <= 0)
		{
			return new DJBOAAOECFO(LJFHNGCDIMH: false, BAIKEJMNMLB: true, $"持有道具{IMBDBDFDNLH}", "参数2数量解析失败或≤0:\"" + LEIMKEIIKAK + "\"");
		}
		EFCOCGGDIFI eFCOCGGDIFI = JCFBEKBMEJI.AFHDFIAFOOI;
		if (eFCOCGGDIFI == null)
		{
			return new DJBOAAOECFO(LJFHNGCDIMH: false, BAIKEJMNMLB: false, $"道具{IMBDBDFDNLH}数量≥{result}", "背包代理未初始化");
		}
		int num = eFCOCGGDIFI.HPLADNICFDB(IMBDBDFDNLH);
		return new DJBOAAOECFO(num >= result, BAIKEJMNMLB: false, $"道具{IMBDBDFDNLH}数量≥{result}", $"当前持有={num}");
	}

	private static DJBOAAOECFO LKPGDIKKKCI(string OHONBAIHFMB)
	{
		if (!GGBKICGLDJP(OHONBAIHFMB, out var IMBDBDFDNLH))
		{
			return new DJBOAAOECFO(LJFHNGCDIMH: false, BAIKEJMNMLB: true, "持有指定枪械", "参数1枪械Id解析失败:\"" + OHONBAIHFMB + "\"");
		}
		if (Singleton<JPNCPBHPNLA>.Instance == null)
		{
			return new DJBOAAOECFO(LJFHNGCDIMH: false, BAIKEJMNMLB: false, $"持有枪械{IMBDBDFDNLH}", "队伍数据未初始化");
		}
		bool flag = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(IMBDBDFDNLH) != null;
		return new DJBOAAOECFO(flag, BAIKEJMNMLB: false, $"持有枪械{IMBDBDFDNLH}", flag ? "已持有" : "未持有");
	}

	public PNIPONLFCAK()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private static DJBOAAOECFO JFFEAMHLNAN(string OFFEDOOEBDE, string BOIOEBFOFFA)
	{
		if (!PMBEEJMHJCK(OFFEDOOEBDE, out var OPADFCOKLIM))
		{
			return new DJBOAAOECFO(LJFHNGCDIMH: false, BAIKEJMNMLB: true, "进入指定区域", "参数1坐标解析失败:\"" + OFFEDOOEBDE + "\"");
		}
		if (!ICJANPIPHMB(BOIOEBFOFFA, out var IMBDBDFDNLH) || IMBDBDFDNLH <= 0f)
		{
			return new DJBOAAOECFO(LJFHNGCDIMH: false, BAIKEJMNMLB: true, "进入指定区域", "参数2半径解析失败或≤0:\"" + BOIOEBFOFFA + "\"");
		}
		NOIBENINIII nOIBENINIII = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL;
		if (nOIBENINIII == null)
		{
			return new DJBOAAOECFO(LJFHNGCDIMH: false, BAIKEJMNMLB: false, "进入指定区域", "主控角色未创建");
		}
		float num = IMBDBDFDNLH / 100f;
		Vector3 vector = nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI - OPADFCOKLIM;
		bool flag = vector.sqrMagnitude < num * num;
		float magnitude = vector.magnitude;
		return new DJBOAAOECFO(JKLGCAIGMML: flag ? $"距圆心{magnitude:F1}m(圈内)" : $"距圆心{magnitude:F1}m(还差{magnitude - num:F1}m)", LJFHNGCDIMH: flag, BAIKEJMNMLB: false, MBAAGKLBEDO: $"进入({OPADFCOKLIM.x:F0},{OPADFCOKLIM.y:F0},{OPADFCOKLIM.z:F0})半径{num:F1}m");
	}

	public bool NOFBJBJNPMA(IReadOnlyList<OILMGFLEBNC> GDOIMPJOAPF)
	{
		if (GDOIMPJOAPF == null || GDOIMPJOAPF.Count == 0)
		{
			return true;
		}
		for (int i = 0; i < GDOIMPJOAPF.Count; i++)
		{
			if (!OPABPJIDHKN(GDOIMPJOAPF.get_Item(i)))
			{
				return false;
			}
		}
		return true;
	}

	public static bool ODNGJMNICPA(KNILGICBDAN PAPJDGEPNMB, string BGHNGDJOPPC, string MLFAICGELIL, out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = null;
		uint IMBDBDFDNLH;
		switch (PAPJDGEPNMB)
		{
		case KNILGICBDAN.EsConditionWeatherNow:
			if (!GGBKICGLDJP(BGHNGDJOPPC, out IMBDBDFDNLH))
			{
				PGJKIKKCAPJ = "参数1须为非0天气Id,当前=\"" + BGHNGDJOPPC + "\"";
			}
			break;
		case KNILGICBDAN.EsConditionItemGet:
		{
			int result3;
			if (!GGBKICGLDJP(BGHNGDJOPPC, out IMBDBDFDNLH))
			{
				PGJKIKKCAPJ = "参数1须为非0道具Id,当前=\"" + BGHNGDJOPPC + "\"";
			}
			else if (!int.TryParse(MLFAICGELIL, NumberStyles.Integer, CultureInfo.InvariantCulture, out result3) || result3 <= 0)
			{
				PGJKIKKCAPJ = "参数2须为>0数量,当前=\"" + MLFAICGELIL + "\"";
			}
			break;
		}
		case KNILGICBDAN.EsConditionPositionIn:
		{
			float IMBDBDFDNLH2;
			if (!PMBEEJMHJCK(BGHNGDJOPPC, out var _))
			{
				PGJKIKKCAPJ = "参数1须为\"x,y,z\"厘米坐标,当前=\"" + BGHNGDJOPPC + "\"";
			}
			else if (!ICJANPIPHMB(MLFAICGELIL, out IMBDBDFDNLH2) || IMBDBDFDNLH2 <= 0f)
			{
				PGJKIKKCAPJ = "参数2须为>0半径(厘米),当前=\"" + MLFAICGELIL + "\"";
			}
			break;
		}
		case KNILGICBDAN.EsConditionServerTime:
		{
			if (!DateTime.TryParseExact(BGHNGDJOPPC?.Trim(), PIEODMFCFNP, CultureInfo.InvariantCulture, DateTimeStyles.None, out var _))
			{
				PGJKIKKCAPJ = "参数1时间格式错(应如 yyyyMMdd,HH:mm:ss),当前=\"" + BGHNGDJOPPC + "\"";
			}
			break;
		}
		case KNILGICBDAN.EsConditionTimeNow:
		{
			if (!int.TryParse(BGHNGDJOPPC, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2) || result2 < 0 || result2 > 24)
			{
				PGJKIKKCAPJ = "参数1须为0~24整点,当前=\"" + BGHNGDJOPPC + "\"";
			}
			break;
		}
		case KNILGICBDAN.EsConditionStageNow:
			if (!GGBKICGLDJP(BGHNGDJOPPC, out IMBDBDFDNLH))
			{
				PGJKIKKCAPJ = "参数1须为非0关卡Id,当前=\"" + BGHNGDJOPPC + "\"";
			}
			break;
		case KNILGICBDAN.EsConditionGunGet:
			if (!GGBKICGLDJP(BGHNGDJOPPC, out IMBDBDFDNLH))
			{
				PGJKIKKCAPJ = "参数1须为非0枪械Id,当前=\"" + BGHNGDJOPPC + "\"";
			}
			break;
		default:
			PGJKIKKCAPJ = $"未知条件类型({(int)PAPJDGEPNMB}),运行时恒不满足";
			break;
		}
		return PGJKIKKCAPJ == null;
	}

	private static DJBOAAOECFO NOHNPFINNOM(string OHONBAIHFMB)
	{
		if (!GGBKICGLDJP(OHONBAIHFMB, out var IMBDBDFDNLH))
		{
			return new DJBOAAOECFO(LJFHNGCDIMH: false, BAIKEJMNMLB: true, "处于指定关卡", "参数1关卡Id解析失败:\"" + OHONBAIHFMB + "\"");
		}
		BKMDJICAOOE bKMDJICAOOE = DMAIBPDOCDD.PFHNHIIOKBJ?.ODCBCLAGCEA<BKMDJICAOOE>();
		if (bKMDJICAOOE == null)
		{
			return new DJBOAAOECFO(LJFHNGCDIMH: false, BAIKEJMNMLB: false, $"关卡={IMBDBDFDNLH}", "关卡配置模块未初始化");
		}
		return new DJBOAAOECFO(bKMDJICAOOE.ILBMFDOIADL == IMBDBDFDNLH, BAIKEJMNMLB: false, $"关卡={IMBDBDFDNLH}", $"当前关卡={bKMDJICAOOE.ILBMFDOIADL}");
	}

	private static bool OPABPJIDHKN(OILMGFLEBNC FJPEDDJOIPP)
	{
		return MLHKAJMOIDA(FJPEDDJOIPP).FMHHEHFIOLK;
	}

	private static bool ICJANPIPHMB(string OHONBAIHFMB, out float IMBDBDFDNLH)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((int[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (int)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0009: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ != /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000d: Stack underflow*/ < /*Error near IL_000d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		return (byte)/*Error near IL_000e: Stack underflow*/ != 0;
	}

	public static string EAHNGIEMEHA(KNILGICBDAN PAPJDGEPNMB)
	{
		return PAPJDGEPNMB switch
		{
			KNILGICBDAN.EsConditionWeatherNow => "当前天气", 
			KNILGICBDAN.EsConditionItemGet => "持有道具", 
			KNILGICBDAN.EsConditionPositionIn => "进入区域", 
			KNILGICBDAN.EsConditionServerTime => "服务器时间", 
			KNILGICBDAN.EsConditionTimeNow => "游戏时辰", 
			KNILGICBDAN.EsConditionStageNow => "所在关卡", 
			KNILGICBDAN.EsConditionGunGet => "持有枪械", 
			_ => $"未知类型({(int)PAPJDGEPNMB})", 
		};
	}

	private static DJBOAAOECFO IFEIEOPDJBM(string OHONBAIHFMB)
	{
		if (!DateTime.TryParseExact(OHONBAIHFMB?.Trim(), PIEODMFCFNP, CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
		{
			return new DJBOAAOECFO(LJFHNGCDIMH: false, BAIKEJMNMLB: true, "服务器时间达标", "参数1时间格式错:\"" + OHONBAIHFMB + "\"");
		}
		DateTime dateTime = DKPKAKAEJLO.EEOAMDDGONL(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		return new DJBOAAOECFO(dateTime >= result, BAIKEJMNMLB: false, $"服务器时间≥{result:yyyy-MM-dd HH:mm:ss}", $"当前={dateTime:yyyy-MM-dd HH:mm:ss}");
	}

	private static bool PMBEEJMHJCK(string OHONBAIHFMB, out Vector3 OPADFCOKLIM)
	{
		OPADFCOKLIM = Vector3.zero;
		if (string.IsNullOrWhiteSpace(OHONBAIHFMB))
		{
			return false;
		}
		string[] array = OHONBAIHFMB.Split(',');
		if (array.Length < 3 || !ICJANPIPHMB(array[0], out var IMBDBDFDNLH) || !ICJANPIPHMB(array[1], out var IMBDBDFDNLH2) || !ICJANPIPHMB(array[2], out var IMBDBDFDNLH3))
		{
			return false;
		}
		OPADFCOKLIM = new Vector3(IMBDBDFDNLH, IMBDBDFDNLH2, IMBDBDFDNLH3) / 100f;
		return true;
	}

	private static bool GGBKICGLDJP(string OHONBAIHFMB, out uint IMBDBDFDNLH)
	{
		if (uint.TryParse(OHONBAIHFMB, NumberStyles.Integer, CultureInfo.InvariantCulture, out IMBDBDFDNLH))
		{
			return IMBDBDFDNLH != 0;
		}
		return false;
	}
}
