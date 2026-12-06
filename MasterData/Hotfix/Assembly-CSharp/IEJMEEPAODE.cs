using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

public static class IEJMEEPAODE
{
	private const float KAMJKFADLAO = 1E-06f;

	private static readonly List<KCCLINFAIGP> LHGJAAAEAKC = new List<KCCLINFAIGP>();

	private static bool BJANOHGBNGC;

	public static IReadOnlyList<KCCLINFAIGP> IJKEAFKNBND
	{
		get
		{
			NMIOIHNAHIA();
			return LHGJAAAEAKC;
		}
	}

	public static bool HCKCEEOAFBC(out KCCLINFAIGP PLBJLNMMDCI, out string PGJKIKKCAPJ)
	{
		PLBJLNMMDCI = null;
		PGJKIKKCAPJ = string.Empty;
		NOIBENINIII nOIBENINIII = ((PHLALMOHEID.NJDAHKKCOKB != null) ? PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL : null);
		if (nOIBENINIII == null)
		{
			PGJKIKKCAPJ = "局外或无主控玩家";
			return false;
		}
		float y = PHLALMOHEID.EAPLGEOICCM(nOIBENINIII.KEDKDBNFCJF);
		PLBJLNMMDCI = KIPLBJAPPDH(OGHLFKDLPNF.PlayerFoot, "脚下", nOIBENINIII.FGFGFDDKLPC, new Vector3(0f, y, 0f));
		return true;
	}

	private static KCCLINFAIGP KIPLBJAPPDH(OGHLFKDLPNF IMJEPJKHLDA, string DOBECFGDNCH, Vector3 OPADFCOKLIM, Vector3 NHLPKFFGLCK)
	{
		NMIOIHNAHIA();
		KCCLINFAIGP kCCLINFAIGP = new KCCLINFAIGP();
		kCCLINFAIGP.LOFOELMBDBM = OODICCNEFFE(DOBECFGDNCH);
		kCCLINFAIGP.IMJEPJKHLDA = IMJEPJKHLDA;
		kCCLINFAIGP.OPADFCOKLIM = OPADFCOKLIM;
		kCCLINFAIGP.NHLPKFFGLCK = NHLPKFFGLCK;
		kCCLINFAIGP.NAJIIMOICOE = KGFJAHMKCIL();
		kCCLINFAIGP.LMPKNNDBFFF = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
		LHGJAAAEAKC.Add(kCCLINFAIGP);
		HCLJGHNJPND();
		return kCCLINFAIGP;
	}

	private static bool ICJANPIPHMB(string EFAOABPGIJN, out float IMBDBDFDNLH)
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

	public static bool KBAPJFMGHMM(string ODKPJDPIGOE, out KCCLINFAIGP PLBJLNMMDCI)
	{
		PLBJLNMMDCI = null;
		if (string.IsNullOrEmpty(ODKPJDPIGOE))
		{
			return false;
		}
		string[] array = ODKPJDPIGOE.Trim().Split('|');
		if (array.Length < 12 || !string.Equals(array[0], "DKCUT", StringComparison.Ordinal) || !string.Equals(array[1], "v1", StringComparison.Ordinal))
		{
			return false;
		}
		if (!AGDPFOCEHCP(array[3], out var IMJEPJKHLDA) || !uint.TryParse(array[4], NumberStyles.None, CultureInfo.InvariantCulture, out var result) || !ICJANPIPHMB(array[5], out var IMBDBDFDNLH) || !ICJANPIPHMB(array[6], out var IMBDBDFDNLH2) || !ICJANPIPHMB(array[7], out var IMBDBDFDNLH3) || !ICJANPIPHMB(array[8], out var IMBDBDFDNLH4) || !ICJANPIPHMB(array[9], out var IMBDBDFDNLH5) || !ICJANPIPHMB(array[10], out var IMBDBDFDNLH6))
		{
			return false;
		}
		PLBJLNMMDCI = new KCCLINFAIGP();
		PLBJLNMMDCI.LOFOELMBDBM = DLDGJFIJEBG(array[2]);
		PLBJLNMMDCI.IMJEPJKHLDA = IMJEPJKHLDA;
		PLBJLNMMDCI.NAJIIMOICOE = result;
		PLBJLNMMDCI.OPADFCOKLIM = new Vector3(IMBDBDFDNLH, IMBDBDFDNLH2, IMBDBDFDNLH3);
		PLBJLNMMDCI.NHLPKFFGLCK = new Vector3(IMBDBDFDNLH4, IMBDBDFDNLH5, IMBDBDFDNLH6);
		PLBJLNMMDCI.LMPKNNDBFFF = array[11];
		return true;
	}

	public static bool LCGOKFGNFKB(out KCCLINFAIGP PLBJLNMMDCI, out string PGJKIKKCAPJ)
	{
		PLBJLNMMDCI = null;
		PGJKIKKCAPJ = string.Empty;
		PGJKIKKCAPJ = "Scene 视图相机仅编辑器可用";
		return false;
	}

	private static string DLDGJFIJEBG(string LOFOELMBDBM)
	{
		if (string.IsNullOrEmpty(LOFOELMBDBM))
		{
			return string.Empty;
		}
		return LOFOELMBDBM.Replace('|', '·').Replace('\n', ' ').Replace('\r', ' ')
			.Trim();
	}

	private static string OODICCNEFFE(string DOBECFGDNCH)
	{
		string text = DLDGJFIJEBG(DOBECFGDNCH);
		if (string.IsNullOrEmpty(text))
		{
			text = "采点";
		}
		int num = LHGJAAAEAKC.Count + 1;
		string text2 = text + "_" + num.ToString("00", CultureInfo.InvariantCulture);
		while (NJDDIPKKEFO(text2) != null)
		{
			num++;
			text2 = text + "_" + num.ToString("00", CultureInfo.InvariantCulture);
		}
		return text2;
	}

	private static void NMIOIHNAHIA()
	{
		if (!BJANOHGBNGC)
		{
			BJANOHGBNGC = true;
		}
	}

	public static string AMJAFINMEHA()
	{
		NMIOIHNAHIA();
		StringBuilder stringBuilder = new StringBuilder(LHGJAAAEAKC.Count * 160 + 16);
		for (int i = 0; i < LHGJAAAEAKC.Count; i++)
		{
			stringBuilder.Append(CHBPFNPALAC(LHGJAAAEAKC.get_Item(i))).Append('\n');
		}
		return stringBuilder.ToString();
	}

	public static bool DNNAJHPJKIP(int PPOBNPLCMNF)
	{
		return MCCPNGGNPFC(PPOBNPLCMNF) != null;
	}

	public static float IFCKEKDGGLI()
	{
		return ((PHLALMOHEID.NJDAHKKCOKB != null) ? PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL : null)?.FGFGFDDKLPC.y ?? 0f;
	}

	public static bool IJOCPFMLFJO(out string LJOKKHADJFE, out string PGJKIKKCAPJ)
	{
		LJOKKHADJFE = string.Empty;
		PGJKIKKCAPJ = string.Empty;
		NMIOIHNAHIA();
		try
		{
			string text = Path.Combine(Application.persistentDataPath, "CutsceneCapture");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			LJOKKHADJFE = Path.Combine(text, "capture_" + DateTime.Now.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture) + ".txt");
			File.WriteAllText(LJOKKHADJFE, AMJAFINMEHA(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			return true;
		}
		catch (Exception ex)
		{
			PGJKIKKCAPJ = ex.Message;
			return false;
		}
	}

	public static bool KKAAILKKLCG(Ray PFBDLDGDKLI, float HGNFGKAIBNG, out KCCLINFAIGP PLBJLNMMDCI, out string DKMPBDOFJNA)
	{
		PLBJLNMMDCI = null;
		DKMPBDOFJNA = string.Empty;
		Vector3 point;
		if (Physics.Raycast(PFBDLDGDKLI, out var hitInfo, 500f, -1, QueryTriggerInteraction.Ignore))
		{
			point = hitInfo.point;
		}
		else
		{
			if (!new Plane(Vector3.up, new Vector3(0f, HGNFGKAIBNG, 0f)).Raycast(PFBDLDGDKLI, out var enter))
			{
				DKMPBDOFJNA = "射线未命中:物理与同高平面都落空";
				return false;
			}
			point = PFBDLDGDKLI.GetPoint(enter);
		}
		if (!NFNIADBKNNF(point, out var GPJHHKJPODC, out DKMPBDOFJNA))
		{
			return false;
		}
		float num = Vector3.Distance(point, GPJHHKJPODC);
		if (num > 0.2f)
		{
			DKMPBDOFJNA = "吸附偏移 " + num.ToString("F2", CultureInfo.InvariantCulture) + " 米";
		}
		Vector3 direction = PFBDLDGDKLI.direction;
		direction.y = 0f;
		float y = ((direction.sqrMagnitude > 1E-06f) ? PHLALMOHEID.EAPLGEOICCM(direction.normalized) : 0f);
		PLBJLNMMDCI = KIPLBJAPPDH(OGHLFKDLPNF.MouseRay, "落点", GPJHHKJPODC, new Vector3(0f, y, 0f));
		return true;
	}

	public static bool GGMBECCIDBD(out KCCLINFAIGP PLBJLNMMDCI, out string DKMPBDOFJNA)
	{
		PLBJLNMMDCI = null;
		Camera main = Camera.main;
		if (main == null)
		{
			DKMPBDOFJNA = "找不到主相机";
			return false;
		}
		return KKAAILKKLCG(main.ScreenPointToRay(Input.mousePosition), IFCKEKDGGLI(), out PLBJLNMMDCI, out DKMPBDOFJNA);
	}

	private static string EPGMOELGHEM(float IMBDBDFDNLH)
	{
		return IMBDBDFDNLH.ToString("R", CultureInfo.InvariantCulture);
	}

	public static int BDHBIACACJA(string EFAOABPGIJN, out int HDIKONIEIFE)
	{
		HDIKONIEIFE = 0;
		NMIOIHNAHIA();
		if (string.IsNullOrEmpty(EFAOABPGIJN))
		{
			return 0;
		}
		int num = 0;
		string[] array = EFAOABPGIJN.Split('\n');
		for (int i = 0; i < array.Length; i++)
		{
			if (!KBAPJFMGHMM(array[i], out var PLBJLNMMDCI))
			{
				if (FENBNOPCHHM(array[i]))
				{
					HDIKONIEIFE++;
				}
				continue;
			}
			if (string.IsNullOrEmpty(PLBJLNMMDCI.LOFOELMBDBM))
			{
				PLBJLNMMDCI.LOFOELMBDBM = OODICCNEFFE("导入");
			}
			else if (NJDDIPKKEFO(PLBJLNMMDCI.LOFOELMBDBM) != null)
			{
				PLBJLNMMDCI.LOFOELMBDBM = OODICCNEFFE(PLBJLNMMDCI.LOFOELMBDBM);
			}
			LHGJAAAEAKC.Add(PLBJLNMMDCI);
			num++;
		}
		if (num > 0)
		{
			HCLJGHNJPND();
		}
		return num;
	}

	private static void HCLJGHNJPND()
	{
	}

	public static bool AMHOAKMCGEA(int PPOBNPLCMNF, out KCCLINFAIGP PLBJLNMMDCI, out string PGJKIKKCAPJ)
	{
		PLBJLNMMDCI = null;
		PGJKIKKCAPJ = string.Empty;
		ONCCJEMAPMK oNCCJEMAPMK = MCCPNGGNPFC(PPOBNPLCMNF);
		if (oNCCJEMAPMK == null)
		{
			PGJKIKKCAPJ = "演员不可采:无演出在播、编号不存在、未解析或表现已回收";
			return false;
		}
		float y = PHLALMOHEID.EAPLGEOICCM(oNCCJEMAPMK.KEDKDBNFCJF);
		PLBJLNMMDCI = KIPLBJAPPDH(OGHLFKDLPNF.CutsceneActor, "演员" + PPOBNPLCMNF, oNCCJEMAPMK.BMPKMJAHGJB, new Vector3(0f, y, 0f));
		return true;
	}

	public static string DBJJLNEBCOH(Vector3 IEELGIJIDAL)
	{
		NOIBENINIII nOIBENINIII = ((PHLALMOHEID.NJDAHKKCOKB != null) ? PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL : null);
		if (nOIBENINIII == null)
		{
			return string.Empty;
		}
		float num = Vector3.Distance(nOIBENINIII.FGFGFDDKLPC, IEELGIJIDAL);
		if (num <= 20f)
		{
			return string.Empty;
		}
		return "目标距玩家 " + num.ToString("F1", CultureInfo.InvariantCulture) + " 米,超过第一层安全半径 " + 20f + " 米:超半径实体表现被回收,演出中途演员会消失";
	}

	public static string CHBPFNPALAC(KCCLINFAIGP PLBJLNMMDCI)
	{
		if (PLBJLNMMDCI == null)
		{
			return string.Empty;
		}
		char value = '|';
		StringBuilder stringBuilder = new StringBuilder(160);
		stringBuilder.Append("DKCUT").Append(value);
		stringBuilder.Append("v1").Append(value);
		stringBuilder.Append(DLDGJFIJEBG(PLBJLNMMDCI.LOFOELMBDBM)).Append(value);
		stringBuilder.Append(PLBJLNMMDCI.IMJEPJKHLDA.ToString()).Append(value);
		stringBuilder.Append(PLBJLNMMDCI.NAJIIMOICOE.ToString(CultureInfo.InvariantCulture)).Append(value);
		stringBuilder.Append(EPGMOELGHEM(PLBJLNMMDCI.OPADFCOKLIM.x)).Append(value);
		stringBuilder.Append(EPGMOELGHEM(PLBJLNMMDCI.OPADFCOKLIM.y)).Append(value);
		stringBuilder.Append(EPGMOELGHEM(PLBJLNMMDCI.OPADFCOKLIM.z)).Append(value);
		stringBuilder.Append(EPGMOELGHEM(PLBJLNMMDCI.NHLPKFFGLCK.x)).Append(value);
		stringBuilder.Append(EPGMOELGHEM(PLBJLNMMDCI.NHLPKFFGLCK.y)).Append(value);
		stringBuilder.Append(EPGMOELGHEM(PLBJLNMMDCI.NHLPKFFGLCK.z)).Append(value);
		stringBuilder.Append(PLBJLNMMDCI.LMPKNNDBFFF);
		return stringBuilder.ToString();
	}

	private static uint KGFJAHMKCIL()
	{
		//IL_0002: Invalid comparison between Unknown and I8
		//IL_000e: Invalid comparison between Unknown and I4
		//IL_0017: Invalid comparison between Unknown and I4
		if ((long)/*Error near IL_0004: Stack underflow*/ > 7L)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ < /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0010: Stack underflow*/ != -967166434)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0014: Stack underflow*/ < /*Error near IL_0010: ldloca 61 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0016: Stack underflow*/ < /*Error near IL_0016: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0019: Stack underflow*/ < 8)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0019: ldarg 2 (out-of-bounds)*/;
		/*Error near IL_001a: Read out of bounds.*/;
	}

	public static bool BPHECINOEEH(KCCLINFAIGP PLBJLNMMDCI)
	{
		NMIOIHNAHIA();
		if (!LHGJAAAEAKC.Remove(PLBJLNMMDCI))
		{
			return false;
		}
		HCLJGHNJPND();
		return true;
	}

	public static bool BBIDJKAPJKA(KCCLINFAIGP PLBJLNMMDCI, string PKLAGNOAFOO, out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = string.Empty;
		NMIOIHNAHIA();
		if (PLBJLNMMDCI == null)
		{
			PGJKIKKCAPJ = "记录不存在";
			return false;
		}
		string text = DLDGJFIJEBG(PKLAGNOAFOO);
		if (string.IsNullOrEmpty(text))
		{
			PGJKIKKCAPJ = "名字为空";
			return false;
		}
		if (string.Equals(text, PLBJLNMMDCI.LOFOELMBDBM, StringComparison.Ordinal))
		{
			PGJKIKKCAPJ = "名字未变化";
			return false;
		}
		if (NJDDIPKKEFO(text) != null)
		{
			PGJKIKKCAPJ = "已有同名采点「" + text + "」";
			return false;
		}
		PLBJLNMMDCI.LOFOELMBDBM = text;
		HCLJGHNJPND();
		return true;
	}

	private static ONCCJEMAPMK MCCPNGGNPFC(int PPOBNPLCMNF)
	{
		ONCCJEMAPMK oNCCJEMAPMK = (MADPHEKFNMM.IMEHFOJFKKB?.EPMGGJIIBHF)?.PJOPLFMLOPC(PPOBNPLCMNF);
		if (oNCCJEMAPMK == null || !oNCCJEMAPMK.CBMHAIPELEG || oNCCJEMAPMK.MEEDMDMIPFM == null)
		{
			return null;
		}
		return oNCCJEMAPMK;
	}

	private static bool FENBNOPCHHM(string ODKPJDPIGOE)
	{
		if (!string.IsNullOrEmpty(ODKPJDPIGOE))
		{
			return ODKPJDPIGOE.TrimStart().StartsWith("DKCUT", StringComparison.Ordinal);
		}
		return false;
	}

	private static bool AGDPFOCEHCP(string EFAOABPGIJN, out OGHLFKDLPNF IMJEPJKHLDA)
	{
		try
		{
			IMJEPJKHLDA = (OGHLFKDLPNF)Enum.Parse(typeof(OGHLFKDLPNF), EFAOABPGIJN);
			if (Enum.IsDefined(typeof(OGHLFKDLPNF), IMJEPJKHLDA))
			{
				return true;
			}
			IMJEPJKHLDA = OGHLFKDLPNF.PlayerFoot;
			return false;
		}
		catch (Exception)
		{
			IMJEPJKHLDA = OGHLFKDLPNF.PlayerFoot;
			return false;
		}
	}

	public static void NIJCKENBIHJ()
	{
		NMIOIHNAHIA();
		LHGJAAAEAKC.Clear();
		HCLJGHNJPND();
	}

	private static bool NFNIADBKNNF(Vector3 IMJEPJKHLDA, out Vector3 GPJHHKJPODC, out string DKMPBDOFJNA)
	{
		GPJHHKJPODC = IMJEPJKHLDA;
		try
		{
			if (EMKDCEAOPID.FMGGODHBDBA(IMJEPJKHLDA, out GPJHHKJPODC, 2f, -1, CJKIGPHMAKG: false))
			{
				DKMPBDOFJNA = string.Empty;
				return true;
			}
			DKMPBDOFJNA = "该点不在可行走网格附近(" + 2f + "米内无网格)";
			return false;
		}
		catch (Exception)
		{
			DKMPBDOFJNA = "导航系统未就绪,落点采集只在局内可用";
			return false;
		}
	}

	private static void FHEPBOJJCIF()
	{
	}

	private static KCCLINFAIGP NJDDIPKKEFO(string LOFOELMBDBM)
	{
		for (int i = 0; i < LHGJAAAEAKC.Count; i++)
		{
			if (string.Equals(LHGJAAAEAKC.get_Item(i).LOFOELMBDBM, LOFOELMBDBM, StringComparison.Ordinal))
			{
				return LHGJAAAEAKC.get_Item(i);
			}
		}
		return null;
	}
}
