using System;
using System.Diagnostics;
using UnityEngine;

internal sealed class DFIMDKEMGFB
{
	internal enum GGCDOCNGCEF
	{
		None,
		Request,
		Loading,
		Validating,
		PreparingView
	}

	internal sealed class NIBCPOHBOBF
	{
		internal readonly string IMGJCKONECM;

		internal readonly string HCACLDKOOCC;

		internal readonly string NLNIOFKGBOH;

		internal NIBCPOHBOBF(string LBAGFFMFJLC, string PGJKIKKCAPJ, string MAFGBGEHLBJ)
		{
			IMGJCKONECM = LBAGFFMFJLC;
			HCACLDKOOCC = PGJKIKKCAPJ;
			NLNIOFKGBOH = MAFGBGEHLBJ;
		}

		internal string EJIKDPKMAHE()
		{
			string[] array = HCACLDKOOCC.Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
			string iMBDBDFDNLH = ((array.Length > 1) ? (JEOOIECEMAO(array[0], 100) + "\n" + JEOOIECEMAO(array[1], 119)) : HCACLDKOOCC);
			return JEOOIECEMAO((JEOOIECEMAO(IMGJCKONECM, 180) + "\n原因：" + JEOOIECEMAO(iMBDBDFDNLH, 220) + "\n建议排查：" + JEOOIECEMAO(NLNIOFKGBOH, 140) + "\n完整日志：[AVGDiag]").Replace('<', '＜').Replace('>', '＞'), 600);
		}
	}

	internal GGCDOCNGCEF NAJGOAKOHFA;

	private uint NGBEEPBMILL;

	private string MAKBIMHDFHJ;

	private string CBMIPHLMPMM;

	internal void DPKIFEBIKEK(uint KANBFHACCCK, string BHOGADKFOCF, string AKOPIEPIMGE)
	{
		NGBEEPBMILL = KANBFHACCCK;
		MAKBIMHDFHJ = BHOGADKFOCF;
		CBMIPHLMPMM = AKOPIEPIMGE;
		NAJGOAKOHFA = GGCDOCNGCEF.Request;
	}

	internal void GGMBBFPLMHH()
	{
		NAJGOAKOHFA = GGCDOCNGCEF.None;
		NGBEEPBMILL = 0u;
		MAKBIMHDFHJ = null;
		CBMIPHLMPMM = null;
	}

	private static string JEOOIECEMAO(string IMBDBDFDNLH, int JKGKBGCPPDN)
	{
		if (IMBDBDFDNLH.Length > JKGKBGCPPDN)
		{
			return IMBDBDFDNLH.Substring(0, JKGKBGCPPDN - 1) + "…";
		}
		return IMBDBDFDNLH;
	}

	internal NIBCPOHBOBF CGDGFIMPEEE(string PGJKIKKCAPJ, string BHOGADKFOCF)
	{
		if (NAJGOAKOHFA == GGCDOCNGCEF.None)
		{
			return null;
		}
		NIBCPOHBOBF result = new NIBCPOHBOBF("阶段：" + IIGPOLBFAPO(NAJGOAKOHFA) + "\n来源：" + CBMIPHLMPMM + "\n" + string.Format("avgId={0} plotId={1}", NGBEEPBMILL, BHOGADKFOCF ?? MAKBIMHDFHJ ?? "-"), PGJKIKKCAPJ ?? "未知 AVG 错误", FALOGGGHMHL(NAJGOAKOHFA, PGJKIKKCAPJ));
		GGMBBFPLMHH();
		return result;
	}

	private static string FALOGGGHMHL(GGCDOCNGCEF GEGHENLENEF, string PGJKIKKCAPJ)
	{
		if (IFJABGMAMOB(PGJKIKKCAPJ, "MissingMethodException") || IFJABGMAMOB(PGJKIKKCAPJ, "MethodNotFind") || IFJABGMAMOB(PGJKIKKCAPJ, "TypeLoadException"))
		{
			return "检查 AOT 类型/方法保留、主包与热更新 DLL 版本匹配；这是排查方向，尚未确认根因。";
		}
		switch (GEGHENLENEF)
		{
		case GGCDOCNGCEF.Request:
			return "检查外部调用传入的 avgId/plotId 是否为空或为 0。";
		case GGCDOCNGCEF.PreparingView:
			return "检查初始 AVG 面板、主 HUD 的 NpcTalking 节点及场景/UI 初始化时机。";
		case GGCDOCNGCEF.Validating:
			return "检查页面列表、入口/指定页面 ID，以及当前播放宿主支持的 UI 格式。";
		default:
			if (IFJABGMAMOB(PGJKIKKCAPJ, "解析失败") || IFJABGMAMOB(PGJKIKKCAPJ, "JSON 包含") || IFJABGMAMOB(PGJKIKKCAPJ, "必须为 bool"))
			{
				return "检查 AVG JSON 格式、导出字段和版本兼容；请结合日志中的异常类型定位。";
			}
			if (IFJABGMAMOB(PGJKIKKCAPJ, "JSON 加载失败"))
			{
				return "检查整段 JSON/索引的路径、资源打包和资源版本同步。";
			}
			return "检查 es_avg_plot 的 ID/语言映射、AVG 索引，以及整段 JSON 的页面和入口配置。";
		}
	}

	private static bool IFJABGMAMOB(string IMBDBDFDNLH, string EFAOABPGIJN)
	{
		if (IMBDBDFDNLH != null)
		{
			return IMBDBDFDNLH.IndexOf(EFAOABPGIJN, StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return false;
	}

	public DFIMDKEMGFB()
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

	private static string IIGPOLBFAPO(GGCDOCNGCEF GEGHENLENEF)
	{
		return GEGHENLENEF switch
		{
			GGCDOCNGCEF.Request => "请求参数", 
			GGCDOCNGCEF.Loading => "剧情加载/解析", 
			GGCDOCNGCEF.Validating => "剧情/宿主校验", 
			GGCDOCNGCEF.PreparingView => "初始 UI 准备", 
			_ => "未知", 
		};
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	internal static void PNHKPNAADGN(string CLJAGNNBCDP, uint KANBFHACCCK, string BHOGADKFOCF, string AKOPIEPIMGE)
	{
		try
		{
			UnityEngine.Debug.Log(string.Format("[AVGDiag] {0} entry={1} avgId={2} plotId={3}", CLJAGNNBCDP, AKOPIEPIMGE, KANBFHACCCK, BHOGADKFOCF ?? "-"));
		}
		catch (Exception)
		{
		}
	}

	internal static void KEOEILEBBKO(NIBCPOHBOBF FEIMEFLPJGM)
	{
		if (FEIMEFLPJGM == null)
		{
			return;
		}
		try
		{
			UnityEngine.Debug.LogError("[AVGDiag] 整段起播失败\n" + FEIMEFLPJGM.IMGJCKONECM + "\n原因：" + FEIMEFLPJGM.HCACLDKOOCC + "\n建议排查：" + FEIMEFLPJGM.NLNIOFKGBOH);
		}
		catch (Exception)
		{
		}
	}

	internal void IDOPKDJHEKH(string BHOGADKFOCF)
	{
		_ = NGBEEPBMILL;
		_ = CBMIPHLMPMM;
		GGMBBFPLMHH();
	}
}
