using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Google.Protobuf.Collections;
using UnityEngine;

internal static class FNKIIADNNAA
{
	private static FNPEBMDEGJM CGIHCKDJHNA;

	internal const uint JHHAAMBGKMI = 5u;

	internal const uint MHCEHOMMKDO = 22u;

	private const uint AENANNMJABK = 1000u;

	private const uint NMGNPBEHDGC = 1u;

	private const string CINIMGLMMHI = "hud:";

	private const string MMJGAPCHPCD = "anchor:";

	private const string CEDCMIFNHIO = "world:";

	private const string GFCNBDJGLIC = "screen:";

	private const string JDNGLFICCOP = "InteractDotRing";

	private const uint DABBKDKKHIL = 3u;

	private const string IFDCGHDNGFD = "trigger:";

	private const string IFCMPNGOJFA = "camera";

	private const string JHMEHLMCNFF = "camera_fx";

	private const string OIFLDFKAEFN = "keep";

	private const char HKONNMFOIOK = '+';

	internal const float EGCFOFBEGLH = 100f;

	private const float MLPELJNHFAK = 1000f;

	private static readonly StringBuilder FCDAFOLLJKM = new StringBuilder();

	private static bool NCPPDMBOKJE(string LOFOELMBDBM, int NLMBIBJFFPJ, string MOFINOEMDNB, string JGKAHBPHPFO, ADHEICPFDLI HHFNBNJIJJB, ref bool JDJIODCJCFL, out LECJFHMHIPM FEEFMPNHIOM)
	{
		if (BNLJBJOCEDF(LOFOELMBDBM.Trim(), out FEEFMPNHIOM))
		{
			return true;
		}
		HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, JGKAHBPHPFO, "hud: 后面的元素名「" + LOFOELMBDBM + "」不在 " + JLJOHKJLELI.LHNLMDGKFEL + " 元素清单里。请对照程序附的 EGuideHudElement 元素名清单填写。");
		JDJIODCJCFL = false;
		return false;
	}

	private static void IAPIADFJEGF(GDNBCLFFKIK LHKIBIICEFP, int NLMBIBJFFPJ, string MOFINOEMDNB, DNNIMHLCOMN MMPPIFAFIOM, ADHEICPFDLI HHFNBNJIJJB, ref bool JDJIODCJCFL)
	{
		if (LHKIBIICEFP.HIJKKAEFEIB == 0)
		{
			return;
		}
		List<NBPIKMGAOKK> list = DCGDKKAOOKG();
		List<NBPIKMGAOKK> list2 = new List<NBPIKMGAOKK>();
		int num = 0;
		while (list != null && num < list.Count)
		{
			if (list.get_Item(num) != null && list.get_Item(num).HIJKKAEFEIB == LHKIBIICEFP.HIJKKAEFEIB)
			{
				list2.Add(list.get_Item(num));
			}
			num++;
		}
		if (list2.Count == 0)
		{
			HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "ppt_group", "图册组 " + LHKIBIICEFP.HIJKKAEFEIB + " 在 tutorial_ppt 里一行都查不到。请补图册行或清掉本列。");
			JDJIODCJCFL = false;
			return;
		}
		list2.Sort(JEKCLLCCENE);
		GJPJLHKCKFK[] array = new GJPJLHKCKFK[list2.Count];
		for (int i = 0; i < list2.Count; i++)
		{
			NBPIKMGAOKK nBPIKMGAOKK = list2.get_Item(i);
			if (string.IsNullOrEmpty(nBPIKMGAOKK.EDILFLBBNEL))
			{
				HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "ppt_group", "图册组 " + LHKIBIICEFP.HIJKKAEFEIB + " 的第 " + (i + 1) + " 页(行 " + nBPIKMGAOKK.BJHIGAPDGBP + ")没有填图片路径。");
				JDJIODCJCFL = false;
				return;
			}
			CCPPMNADHIC(nBPIKMGAOKK, out var EFAOABPGIJN, out var FGEANDDHBBM);
			array[i] = NKIJCLOBHBG.DKDHIFMDGBC(nBPIKMGAOKK.EDILFLBBNEL, EFAOABPGIJN, FGEANDDHBBM);
		}
		MMPPIFAFIOM.ECHOFNDHKJL("Album", NKIJCLOBHBG.CPHCCNCCEJL(array));
	}

	private static bool EBONFALDIIG(string OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.StartsWith("InteractDotRing", StringComparison.OrdinalIgnoreCase))
		{
			if (OIAPNLFMIFI.Length != "InteractDotRing".Length)
			{
				return OIAPNLFMIFI.get_Chars("InteractDotRing".Length) == ':';
			}
			return true;
		}
		return false;
	}

	private static bool BNLJBJOCEDF(string LOFOELMBDBM, out LECJFHMHIPM FEEFMPNHIOM)
	{
		if (Enum.TryParse<LECJFHMHIPM>(LOFOELMBDBM, ignoreCase: true, out FEEFMPNHIOM))
		{
			int num = (int)FEEFMPNHIOM;
			if (num >= 0)
			{
				return num < 61;
			}
			return false;
		}
		FEEFMPNHIOM = LECJFHMHIPM.Count;
		return false;
	}

	private static bool HAOPACOHJNK(string IMBDBDFDNLH, out int PLDNADKNAIA)
	{
		return int.TryParse(IMBDBDFDNLH.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out PLDNADKNAIA);
	}

	private static void AEAOGCHJGOH(GDNBCLFFKIK LHKIBIICEFP, DJCCKCFLIDA EPBGDCGFGFC, bool OECKEFLCAGD, string MOFINOEMDNB)
	{
		if (LHKIBIICEFP.ONFJAIKAFNB != 0)
		{
			if (OECKEFLCAGD)
			{
				ICGIBJMKKJL.JDBICMFCDPD("[DarKovGuide] click through already on flow=" + MOFINOEMDNB + $" page={LHKIBIICEFP.BJHIGAPDGBP}(点击组合类型自带洞内放行,本列多余)");
			}
			else
			{
				EPBGDCGFGFC.ONFJAIKAFNB();
			}
		}
	}

	private static void HBGFPAJPLBA(GDNBCLFFKIK LHKIBIICEFP, out string EFAOABPGIJN, out string BAIMPKFCIGM, out string FCLKOPMCDAO)
	{
		if (CGIHCKDJHNA == null || !CGIHCKDJHNA.PMGAONBEODA(LHKIBIICEFP.BJHIGAPDGBP, out EFAOABPGIJN, out BAIMPKFCIGM, out FCLKOPMCDAO))
		{
			EFAOABPGIJN = ((LHKIBIICEFP.ODABMLGKIBL != null) ? JPKBLHJDOAI.MEKONCAOKFG(LHKIBIICEFP.ODABMLGKIBL) : null);
			BAIMPKFCIGM = ((LHKIBIICEFP.MCGAKGFHJEA != null) ? JPKBLHJDOAI.MEKONCAOKFG(LHKIBIICEFP.MCGAKGFHJEA) : null);
			FCLKOPMCDAO = ((LHKIBIICEFP.MOLMKCBPIAH != null) ? JPKBLHJDOAI.MEKONCAOKFG(LHKIBIICEFP.MOLMKCBPIAH) : null);
		}
	}

	private static AMGPMBCLBIO[] DFFCBINPLBD(string IMBDBDFDNLH, int NLMBIBJFFPJ, string MOFINOEMDNB, string JGKAHBPHPFO, bool FOOHLFJDKBF, out bool BIPPNECCABJ, ADHEICPFDLI HHFNBNJIJJB, ref bool JDJIODCJCFL)
	{
		BIPPNECCABJ = false;
		string[] array = IMBDBDFDNLH.Split(',');
		List<AMGPMBCLBIO> list = new List<AMGPMBCLBIO>(array.Length);
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].Trim();
			if (text.Length == 0)
			{
				continue;
			}
			AMGPMBCLBIO result;
			if (string.Equals(text, "MouseLeft", StringComparison.OrdinalIgnoreCase))
			{
				if (FOOHLFJDKBF)
				{
					BIPPNECCABJ = true;
					continue;
				}
				HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, JGKAHBPHPFO, "「MouseLeft」只能填在 key_allow 白名单里(单独填=只留鼠标左键点击)。黑名单禁不掉鼠标点击,要吞点击请用 mask_control 透明拦截。");
				JDJIODCJCFL = false;
			}
			else if (!Enum.TryParse<AMGPMBCLBIO>(text, ignoreCase: true, out result) || result == AMGPMBCLBIO.None)
			{
				HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, JGKAHBPHPFO, "功能键名「" + text + "」不在功能热键清单里。请对照 EInputKey 的枚举名填写,如 Interact / Bag / QuickBar1;白名单还可填 MouseLeft(鼠标左键点击)。");
				JDJIODCJCFL = false;
			}
			else
			{
				list.Add(result);
			}
		}
		if (list.Count <= 0)
		{
			return null;
		}
		return list.ToArray();
	}

	private static void OBECPCLKMMI(GDNBCLFFKIK LHKIBIICEFP, int NLMBIBJFFPJ, string MOFINOEMDNB, DNNIMHLCOMN MMPPIFAFIOM, ADHEICPFDLI HHFNBNJIJJB, ref bool JDJIODCJCFL)
	{
		List<uint> list = new List<uint>();
		CJMFCAKPGOD(LHKIBIICEFP.EKHGNJMGLED, list, NLMBIBJFFPJ, MOFINOEMDNB, HHFNBNJIJJB, ref JDJIODCJCFL);
		if (LHKIBIICEFP.FGDGPFKEDMD == 3 && LHKIBIICEFP.MNKINNONIMG != 0 && !list.Contains(LHKIBIICEFP.MNKINNONIMG))
		{
			list.Add(LHKIBIICEFP.MNKINNONIMG);
		}
		if (list.Count > 0)
		{
			MMPPIFAFIOM.LGKOOFMBOPF(list.ToArray());
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Guide))
			{
				FCDAFOLLJKM.Clear();
				for (int i = 0; i < list.Count; i++)
				{
					FCDAFOLLJKM.Append(list.get_Item(i)).Append(' ');
				}
			}
		}
		else if (!string.IsNullOrEmpty(LHKIBIICEFP.EKHGNJMGLED) && LHKIBIICEFP.EKHGNJMGLED.IndexOf("InteractDotRing", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			ICGIBJMKKJL.JDBICMFCDPD(string.Format("{0} ring target unparsed flow={1} step={2}", "[DarKovGuide]", MOFINOEMDNB, NLMBIBJFFPJ) + string.Format(" page={0} hud_show=[{1}](写了 {2} 但没取到编号)", LHKIBIICEFP.BJHIGAPDGBP, LHKIBIICEFP.EKHGNJMGLED, "InteractDotRing"));
		}
	}

	private static float FPONPBHNPDM(uint CIGFNEBIHBM, int NLMBIBJFFPJ, string MOFINOEMDNB, ADHEICPFDLI HHFNBNJIJJB, ref bool JDJIODCJCFL, out bool GFFFGHLMNPN)
	{
		switch (CIGFNEBIHBM)
		{
		case 0u:
			GFFFGHLMNPN = true;
			return 0f;
		case 1u:
			GFFFGHLMNPN = false;
			return 0f;
		case 2u:
		case 3u:
		case 4u:
		case 5u:
		case 6u:
		case 7u:
		case 8u:
		case 9u:
		case 10u:
		case 11u:
		case 12u:
		case 13u:
		case 14u:
		case 15u:
		case 16u:
		case 17u:
		case 18u:
		case 19u:
		case 20u:
		case 21u:
		case 22u:
		case 23u:
		case 24u:
		case 25u:
		case 26u:
		case 27u:
		case 28u:
		case 29u:
		case 30u:
		case 31u:
		case 32u:
		case 33u:
		case 34u:
		case 35u:
		case 36u:
		case 37u:
		case 38u:
		case 39u:
		case 40u:
		case 41u:
		case 42u:
		case 43u:
		case 44u:
		case 45u:
		case 46u:
		case 47u:
		case 48u:
		case 49u:
		case 50u:
		case 51u:
		case 52u:
		case 53u:
		case 54u:
		case 55u:
		case 56u:
		case 57u:
		case 58u:
		case 59u:
		case 60u:
		case 61u:
		case 62u:
		case 63u:
		case 64u:
		case 65u:
		case 66u:
		case 67u:
		case 68u:
		case 69u:
		case 70u:
		case 71u:
		case 72u:
		case 73u:
		case 74u:
		case 75u:
		case 76u:
		case 77u:
		case 78u:
		case 79u:
		case 80u:
		case 81u:
		case 82u:
		case 83u:
		case 84u:
		case 85u:
		case 86u:
		case 87u:
		case 88u:
		case 89u:
		case 90u:
		case 91u:
		case 92u:
		case 93u:
		case 94u:
		case 95u:
		case 96u:
		case 97u:
		case 98u:
		case 99u:
		case 100u:
			GFFFGHLMNPN = true;
			return (float)CIGFNEBIHBM / 100f;
		default:
			HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "click_mask", "压暗遮罩 " + CIGFNEBIHBM + " 超出值域。0/空=不压暗,1=默认浓度,2~100=压暗百分比。");
			JDJIODCJCFL = false;
			GFFFGHLMNPN = false;
			return 0f;
		}
	}

	private static void CCPPMNADHIC(NBPIKMGAOKK MBGNAOPMGKG, out string EFAOABPGIJN, out string FGEANDDHBBM)
	{
		if (CGIHCKDJHNA == null || !CGIHCKDJHNA.HMAJFGKLHGE(MBGNAOPMGKG.BJHIGAPDGBP, out EFAOABPGIJN, out FGEANDDHBBM))
		{
			EFAOABPGIJN = ((MBGNAOPMGKG.ODABMLGKIBL != null) ? JPKBLHJDOAI.MEKONCAOKFG(MBGNAOPMGKG.ODABMLGKIBL) : null);
			FGEANDDHBBM = ((MBGNAOPMGKG.GOLAOIABNFD != null) ? JPKBLHJDOAI.MEKONCAOKFG(MBGNAOPMGKG.GOLAOIABNFD) : null);
		}
	}

	private static void DDDHMOECKHL(GDNBCLFFKIK LHKIBIICEFP, DNNIMHLCOMN MMPPIFAFIOM)
	{
		uint num = LHKIBIICEFP.OOKEJGOGFFC;
		if (num == 7 || (!string.IsNullOrEmpty(LHKIBIICEFP.DOGGPLPHBBI) && !DJNMGPEBMPF(LHKIBIICEFP.DOGGPLPHBBI)))
		{
			MMPPIFAFIOM.PELPPCAOJKM(JJBIPDIFJAP.Discard | JJBIPDIFJAP.DoubleClick | JJBIPDIFJAP.OtherActions);
		}
		else if (num == 1 || num == 4 || num == 13 || LHKIBIICEFP.ONFJAIKAFNB != 0)
		{
			MMPPIFAFIOM.PELPPCAOJKM(JJBIPDIFJAP.Discard | JJBIPDIFJAP.DragDrop);
		}
	}

	private static OFPAGOCENBP BBMAMPALAJL(bool GCPGFCLHGPG, bool CIEJJGFOIJP, bool AJIOOFDKOGB)
	{
		if (GCPGFCLHGPG & CIEJJGFOIJP)
		{
			return OFPAGOCENBP.Blocking;
		}
		if (AJIOOFDKOGB)
		{
			return OFPAGOCENBP.Cinematic;
		}
		return OFPAGOCENBP.None;
	}

	private static float FEFJEHHHBBJ(GDNBCLFFKIK LHKIBIICEFP, int NLMBIBJFFPJ, string MOFINOEMDNB, ADHEICPFDLI HHFNBNJIJJB, ref bool JDJIODCJCFL)
	{
		if (LHKIBIICEFP.MHNLELMDLHI < 0.0)
		{
			HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "delay", "延迟时间是负数。请填 0 或正数毫秒。");
			JDJIODCJCFL = false;
			return 0f;
		}
		return (float)(LHKIBIICEFP.MHNLELMDLHI / 1000.0);
	}

	private static void MDELBLEPPED(LIGDLENKEBD NLNIODAMACF, string MOFINOEMDNB, DNNIMHLCOMN MMPPIFAFIOM, ADHEICPFDLI HHFNBNJIJJB, ref bool JDJIODCJCFL)
	{
		RepeatedField<uint> repeatedField = NLNIODAMACF.KBOHHHCGPCA;
		if (repeatedField == null || repeatedField.Count == 0)
		{
			return;
		}
		for (int i = 0; i < repeatedField.Count; i++)
		{
			uint num = repeatedField[i];
			if (num != 0)
			{
				if (num == NLNIODAMACF.BJHIGAPDGBP)
				{
					HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, -1, "finish_group", "完成后接下一组填了本组自己(" + num + ")。这一列填的是本条跑完之后接哪一条,填自己会原地重开。");
					JDJIODCJCFL = false;
				}
				else
				{
					MMPPIFAFIOM.JMDGNNCIAOM(num);
				}
			}
		}
	}

	internal static bool BAIOGMPCNNN(LIGDLENKEBD NLNIODAMACF, List<GDNBCLFFKIK> CALELGLPLBN, string MOFINOEMDNB, ADHEICPFDLI HHFNBNJIJJB, out DIBNAMHNDIH CKDEHPPKOEB)
	{
		return BAIOGMPCNNN(NLNIODAMACF, CALELGLPLBN, MOFINOEMDNB, HHFNBNJIJJB, null, out CKDEHPPKOEB);
	}

	private static int JEKCLLCCENE(NBPIKMGAOKK ACCGGGPIHAM, NBPIKMGAOKK FMDHHEJLPML)
	{
		int num = ACCGGGPIHAM.LEFFCBEKPHF.CompareTo(FMDHHEJLPML.LEFFCBEKPHF);
		if (num == 0)
		{
			return ACCGGGPIHAM.BJHIGAPDGBP.CompareTo(FMDHHEJLPML.BJHIGAPDGBP);
		}
		return num;
	}

	private static void BFLLLLDEOGD(GDNBCLFFKIK LHKIBIICEFP, int NLMBIBJFFPJ, string MOFINOEMDNB, DNNIMHLCOMN MMPPIFAFIOM, ADHEICPFDLI HHFNBNJIJJB, ref bool JDJIODCJCFL)
	{
		if (LHKIBIICEFP.NKGAPKMELOC != 0)
		{
			if (LHKIBIICEFP.NKGAPKMELOC > 4)
			{
				HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "stage_end", "结束关卡 " + LHKIBIICEFP.NKGAPKMELOC + " 未定义。0/空=不结束,1=胜利结束,2=失败结束,3=胜利且不弹结算,4=失败且不弹结算。");
				JDJIODCJCFL = false;
			}
			else
			{
				bool oENNHHMNBJE = LHKIBIICEFP.NKGAPKMELOC == 1 || LHKIBIICEFP.NKGAPKMELOC == 3;
				bool iJLNGLMKLGF = LHKIBIICEFP.NKGAPKMELOC >= 3;
				MMPPIFAFIOM.ECHOFNDHKJL("StageEnd", NKIJCLOBHBG.NKGAPKMELOC(oENNHHMNBJE, iJLNGLMKLGF));
			}
		}
	}

	private static GIIIJJKFICF KDGPHAPBDAH(OONJNCHKKCN MBGNAOPMGKG, int NLMBIBJFFPJ, string MOFINOEMDNB, ADHEICPFDLI HHFNBNJIJJB, ref bool JDJIODCJCFL)
	{
		if (string.IsNullOrEmpty(MBGNAOPMGKG.LPKNPCOLKDJ))
		{
			HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "resource_ids", "资源行 " + MBGNAOPMGKG.BJHIGAPDGBP + " 没有填资源路径。请在 tutorial_resource 的 path 列补上。");
			JDJIODCJCFL = false;
			return null;
		}
		string text = MBGNAOPMGKG.AEOIJKKLFFG;
		if (string.IsNullOrEmpty(text))
		{
			HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "resource_ids", "资源行 " + MBGNAOPMGKG.BJHIGAPDGBP + " 没有填挂点。请按前缀约定填:camera=挂主相机,camera_fx=挂相机屏幕特效节点(适配分辨率),trigger:触发器编号,anchor:锚点id,world:x,y,z,screen:x,y,无前缀=界面路径。");
			JDJIODCJCFL = false;
			return null;
		}
		if (MBGNAOPMGKG.PILLIJMCNIG > 1)
		{
			HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "resource_ids", "资源行 " + MBGNAOPMGKG.BJHIGAPDGBP + " 的隐藏主界面 " + MBGNAOPMGKG.PILLIJMCNIG + " 未定义。0/空=不动 HUD,1=该资源存活期间隐藏全部战斗 HUD 元素与任务追踪/事件提示等主面板内容,不关主面板、不停输入。");
			JDJIODCJCFL = false;
			return null;
		}
		GIIIJJKFICF gIIIJJKFICF = new GIIIJJKFICF
		{
			BJHIGAPDGBP = MBGNAOPMGKG.BJHIGAPDGBP,
			BJHCINKIEBB = MBGNAOPMGKG.BJHCINKIEBB,
			LPKNPCOLKDJ = MBGNAOPMGKG.LPKNPCOLKDJ,
			COLIKCCFHME = (float)MBGNAOPMGKG.EKPALGJNNIE / 1000f,
			HBBGDJJBCPH = (float)MBGNAOPMGKG.JFDGPGHLCKL / 1000f,
			PILLIJMCNIG = (MBGNAOPMGKG.PILLIJMCNIG == 1)
		};
		if (text.StartsWith("anchor:", StringComparison.Ordinal))
		{
			gIIIJJKFICF.HPJHGCMDJAB = IOLJDCILMLN.Anchor;
			gIIIJJKFICF.MDLNJHNCODL = text.Substring("anchor:".Length).Trim();
			if (string.IsNullOrEmpty(gIIIJJKFICF.MDLNJHNCODL))
			{
				PHKKLFIEIBD(HHFNBNJIJJB, MOFINOEMDNB, NLMBIBJFFPJ, "resource_ids", text, "anchor:锚点id", ref JDJIODCJCFL);
				return null;
			}
			return gIIIJJKFICF;
		}
		if (text.StartsWith("world:", StringComparison.Ordinal))
		{
			float[] array = new float[3];
			if (!MBPLIOPEJOC(text.Substring("world:".Length), array))
			{
				PHKKLFIEIBD(HHFNBNJIJJB, MOFINOEMDNB, NLMBIBJFFPJ, "resource_ids", text, "world:x,y,z(坐标×100)", ref JDJIODCJCFL);
				return null;
			}
			gIIIJJKFICF.HPJHGCMDJAB = IOLJDCILMLN.World;
			gIIIJJKFICF.PKGABAEELAA = new Vector3(array[0], array[1], array[2]) / 100f;
			return gIIIJJKFICF;
		}
		if (text.StartsWith("trigger:", StringComparison.Ordinal))
		{
			if (!uint.TryParse(text.Substring("trigger:".Length).Trim(), out var result) || result == 0)
			{
				PHKKLFIEIBD(HHFNBNJIJJB, MOFINOEMDNB, NLMBIBJFFPJ, "resource_ids", text, "trigger:体积触发器编号", ref JDJIODCJCFL);
				return null;
			}
			gIIIJJKFICF.HPJHGCMDJAB = IOLJDCILMLN.Trigger;
			gIIIJJKFICF.NKADKGAMLLJ = result;
			return gIIIJJKFICF;
		}
		if (text.StartsWith("screen:", StringComparison.Ordinal))
		{
			float[] array2 = new float[2];
			if (!MBPLIOPEJOC(text.Substring("screen:".Length), array2))
			{
				PHKKLFIEIBD(HHFNBNJIJJB, MOFINOEMDNB, NLMBIBJFFPJ, "resource_ids", text, "screen:x,y(屏幕像素)", ref JDJIODCJCFL);
				return null;
			}
			gIIIJJKFICF.HPJHGCMDJAB = IOLJDCILMLN.ScreenPoint;
			gIIIJJKFICF.JGNGDKJLIDM = new Vector2(array2[0], array2[1]);
			return gIIIJJKFICF;
		}
		if (text.StartsWith("hud:", StringComparison.Ordinal))
		{
			HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "resource_ids", "资源行 " + MBGNAOPMGKG.BJHIGAPDGBP + " 的挂点不支持 hud: 前缀。资源挂点只支持 camera/camera_fx/trigger:/anchor:/world:/screen:/界面路径。");
			JDJIODCJCFL = false;
			return null;
		}
		if (string.Equals(text.Trim(), "camera_fx", StringComparison.OrdinalIgnoreCase))
		{
			gIIIJJKFICF.HPJHGCMDJAB = IOLJDCILMLN.CameraEffectRoot;
			return gIIIJJKFICF;
		}
		if (string.Equals(text.Trim(), "camera", StringComparison.OrdinalIgnoreCase) || text.StartsWith("camera:", StringComparison.OrdinalIgnoreCase))
		{
			Vector3 iMBDBDFDNLH = Vector3.zero;
			string text2 = text.Trim().Substring("camera".Length);
			if (text2.Length > 0)
			{
				float[] array3 = new float[3];
				if (!MBPLIOPEJOC(text2.Substring(1), array3))
				{
					PHKKLFIEIBD(HHFNBNJIJJB, MOFINOEMDNB, NLMBIBJFFPJ, "resource_ids", text, "camera 或 camera:x,y,z(相机本地偏移×100)", ref JDJIODCJCFL);
					return null;
				}
				iMBDBDFDNLH = new Vector3(array3[0], array3[1], array3[2]) / 100f;
			}
			gIIIJJKFICF.HPJHGCMDJAB = IOLJDCILMLN.Camera;
			gIIIJJKFICF.PKGABAEELAA = iMBDBDFDNLH;
			return gIIIJJKFICF;
		}
		gIIIJJKFICF.HPJHGCMDJAB = IOLJDCILMLN.UiPath;
		gIIIJJKFICF.LNICIIFNKFK = text;
		return gIIIJJKFICF;
	}

	private static bool AKOJEAHLMPO(string EFAOABPGIJN, out uint NLNIODAMACF)
	{
		NLNIODAMACF = 0u;
		string text = ((EFAOABPGIJN != null) ? EFAOABPGIJN.Trim() : string.Empty);
		if (text.Length == 0)
		{
			return true;
		}
		return uint.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out NLNIODAMACF);
	}

	private static void LCFOLEEBIBC(GDNBCLFFKIK LHKIBIICEFP, bool OECKEFLCAGD, bool IKHJIKDELOK, string FOKEDKHAPIF, bool EPLEBAAHBOC, int NLMBIBJFFPJ, string MOFINOEMDNB, ADHEICPFDLI HHFNBNJIJJB, ref bool JDJIODCJCFL)
	{
		if (LHKIBIICEFP.DMHCKOJOPNN != 0)
		{
			if ((OECKEFLCAGD | IKHJIKDELOK) || FOKEDKHAPIF == "ScreenTap")
			{
				HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "avg_id", "剧情步不能配点击/拖拽教学或点屏推进:引导遮罩压在剧情面板之上,会吃掉剧情对话的点击。推进条件用自动过(finish_type=0,next_button=0,delay=0)。");
				JDJIODCJCFL = false;
			}
			if (EPLEBAAHBOC)
			{
				HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "avg_id", "剧情步不能配透明拦截(mask_control=1):拦截层压在剧情面板之上,对话点不掉只能等超时。");
				JDJIODCJCFL = false;
			}
			if (LHKIBIICEFP.BBMEMCDLKCO != 0)
			{
				HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "avg_id", "剧情与演出不能同页:演出自带光标接管会压过剧情的对话光标。剧情要跟演出一起播时,请把剧情配进演出的剧情标记里。");
				JDJIODCJCFL = false;
			}
		}
	}

	private static bool GMPDCMHNJPP(GDNBCLFFKIK LHKIBIICEFP, int NLMBIBJFFPJ, string MOFINOEMDNB, ADHEICPFDLI HHFNBNJIJJB, ref bool JDJIODCJCFL)
	{
		if (LHKIBIICEFP.BNOMCGGPBKG == 0)
		{
			return false;
		}
		if (LHKIBIICEFP.BNOMCGGPBKG == 1)
		{
			return true;
		}
		HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "mask_control", "透明拦截 " + LHKIBIICEFP.BNOMCGGPBKG + " 未定义。0/空=不拦截,1=吞点击但不额外压暗(透明拦截)。");
		JDJIODCJCFL = false;
		return false;
	}

	private static OFPAGOCENBP HMLELNFOHGL(GDNBCLFFKIK LHKIBIICEFP, bool OECKEFLCAGD, bool IKHJIKDELOK, bool IBGEJNKPAIF, bool GCPGFCLHGPG, bool AJIOOFDKOGB, bool HOMKFNLPCMO, int NLMBIBJFFPJ, string MOFINOEMDNB, DNNIMHLCOMN MMPPIFAFIOM, ADHEICPFDLI HHFNBNJIJJB, ref bool JDJIODCJCFL)
	{
		if (LHKIBIICEFP.BBMEMCDLKCO != 0)
		{
			if (LHKIBIICEFP.AHHEGJHDLCE != 0)
			{
				ICGIBJMKKJL.JDBICMFCDPD("[DarKovGuide] cutscene step ignores profile" + $" flow={MOFINOEMDNB} page={LHKIBIICEFP.BJHIGAPDGBP} declared={LHKIBIICEFP.AHHEGJHDLCE}(演出步档位由演出接管,显式档位被覆盖)");
			}
			MMPPIFAFIOM.AHHEGJHDLCE(OFPAGOCENBP.None);
			return OFPAGOCENBP.None;
		}
		if (LHKIBIICEFP.DMHCKOJOPNN != 0)
		{
			if (LHKIBIICEFP.AHHEGJHDLCE != 0)
			{
				ICGIBJMKKJL.JDBICMFCDPD("[DarKovGuide] avg step ignores profile" + $" flow={MOFINOEMDNB} page={LHKIBIICEFP.BJHIGAPDGBP} declared={LHKIBIICEFP.AHHEGJHDLCE}(剧情步不接管,显式档位被覆盖)");
			}
			MMPPIFAFIOM.AHHEGJHDLCE(OFPAGOCENBP.None);
			return OFPAGOCENBP.None;
		}
		if (OECKEFLCAGD)
		{
			if (LHKIBIICEFP.AHHEGJHDLCE != 0 && LHKIBIICEFP.AHHEGJHDLCE != 2)
			{
				ICGIBJMKKJL.JDBICMFCDPD("[DarKovGuide] click combo forces blocking profile" + $" flow={MOFINOEMDNB} page={LHKIBIICEFP.BJHIGAPDGBP} declared={LHKIBIICEFP.AHHEGJHDLCE}(点击组合整体展开,显式档位被覆盖)");
			}
			MMPPIFAFIOM.AHHEGJHDLCE(OFPAGOCENBP.Blocking);
			return OFPAGOCENBP.Blocking;
		}
		if (IKHJIKDELOK)
		{
			if (LHKIBIICEFP.AHHEGJHDLCE != 0 && LHKIBIICEFP.AHHEGJHDLCE != 2)
			{
				ICGIBJMKKJL.JDBICMFCDPD("[DarKovGuide] drag combo forces blocking profile" + $" flow={MOFINOEMDNB} page={LHKIBIICEFP.BJHIGAPDGBP} declared={LHKIBIICEFP.AHHEGJHDLCE}(拖拽组合整体展开,显式档位被覆盖)");
			}
			MMPPIFAFIOM.AHHEGJHDLCE(OFPAGOCENBP.Blocking);
			return OFPAGOCENBP.Blocking;
		}
		switch (LHKIBIICEFP.AHHEGJHDLCE)
		{
		case 0u:
		{
			OFPAGOCENBP oFPAGOCENBP = ((!IBGEJNKPAIF && HOMKFNLPCMO) ? BBMAMPALAJL(GCPGFCLHGPG, LHKIBIICEFP.BNFCFLKDEGN == 1, AJIOOFDKOGB) : OFPAGOCENBP.None);
			MMPPIFAFIOM.AHHEGJHDLCE(oFPAGOCENBP);
			return oFPAGOCENBP;
		}
		case 1u:
			MMPPIFAFIOM.AHHEGJHDLCE(OFPAGOCENBP.Partial);
			return OFPAGOCENBP.Partial;
		case 2u:
			MMPPIFAFIOM.AHHEGJHDLCE(OFPAGOCENBP.Blocking);
			return OFPAGOCENBP.Blocking;
		case 3u:
			MMPPIFAFIOM.AHHEGJHDLCE(OFPAGOCENBP.Cinematic);
			return OFPAGOCENBP.Cinematic;
		default:
			HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "profile", "接管档位 " + LHKIBIICEFP.AHHEGJHDLCE + " 未定义。空/0=自动推导,1=禁疾跑翻滚,2=全禁+光标,3=演出档。");
			JDJIODCJCFL = false;
			return OFPAGOCENBP.None;
		}
	}

	private static void AOJCBLCIPHJ(GDNBCLFFKIK LHKIBIICEFP, DNNIMHLCOMN MMPPIFAFIOM)
	{
		RepeatedField<uint> repeatedField = LHKIBIICEFP.HOMMNCEDPBC;
		if (repeatedField != null && repeatedField.Count != 0)
		{
			uint[] array = new uint[repeatedField.Count];
			for (int i = 0; i < repeatedField.Count; i++)
			{
				array[i] = repeatedField[i];
			}
			MMPPIFAFIOM.HOMMNCEDPBC(array);
		}
	}

	private static void GPLHMLLLJEC(GDNBCLFFKIK LHKIBIICEFP, IFEIDCPPKLK AKPCOGEBAEI, bool OECKEFLCAGD, bool IKHJIKDELOK, string FOKEDKHAPIF, int NLMBIBJFFPJ, string MOFINOEMDNB, ADHEICPFDLI HHFNBNJIJJB, ref bool JDJIODCJCFL)
	{
		if (!AKPCOGEBAEI.ACNDBHHEABI && !LLIEDGEAIKA.BCGNBLFFFLI(AKPCOGEBAEI.GHPGOEEOFKJ) && ((OECKEFLCAGD | IKHJIKDELOK) || FOKEDKHAPIF == "ScreenTap"))
		{
			HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "kind", "剧本流程不锁死玩家,点击/拖拽教学与点屏推进都要全禁档或透明拦截的遮罩受理,这一步永远推不动。推进条件请改用事件计数、延时或触发器。");
			JDJIODCJCFL = false;
		}
		if (LHKIBIICEFP.AHHEGJHDLCE <= 3 && LHKIBIICEFP.AHHEGJHDLCE > (uint)AKPCOGEBAEI.GHPGOEEOFKJ)
		{
			HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "profile", "剧本组不允许全禁档:接管档位 " + LHKIBIICEFP.AHHEGJHDLCE + " 会把玩家锁死。剧本组只能填 0/空(不接管)或 1(禁疾跑翻滚,能走能打);要进一步收窄可用 key_allow/key_block 与 hud_show/hud_hide。");
			JDJIODCJCFL = false;
		}
		if (!AKPCOGEBAEI.ACNDBHHEABI && LHKIBIICEFP.BNOMCGGPBKG != 0)
		{
			HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "mask_control", "剧本组不允许透明拦截:拦截层吞掉全部点击,等同把玩家锁死。请清空 mask_control。");
			JDJIODCJCFL = false;
		}
	}

	private static GIIIJJKFICF[] AHPHHIJMAPO(uint NLNIODAMACF, int NLMBIBJFFPJ, string MOFINOEMDNB, ADHEICPFDLI HHFNBNJIJJB, ref bool JDJIODCJCFL)
	{
		List<OONJNCHKKCN> list = OPBEFJCKNOP();
		List<OONJNCHKKCN> list2 = new List<OONJNCHKKCN>();
		int num = 0;
		while (list != null && num < list.Count)
		{
			if (list.get_Item(num) != null && list.get_Item(num).BJHCINKIEBB == NLNIODAMACF)
			{
				list2.Add(list.get_Item(num));
			}
			num++;
		}
		if (list2.Count == 0)
		{
			HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "resource_ids", "出现组 " + NLNIODAMACF + " 在 tutorial_resource 里一行都查不到。请补资源行或清掉本列。");
			JDJIODCJCFL = false;
			return null;
		}
		list2.Sort(JFCELAIMBFA);
		GIIIJJKFICF[] array = new GIIIJJKFICF[list2.Count];
		for (int i = 0; i < list2.Count; i++)
		{
			GIIIJJKFICF gIIIJJKFICF = KDGPHAPBDAH(list2.get_Item(i), NLMBIBJFFPJ, MOFINOEMDNB, HHFNBNJIJJB, ref JDJIODCJCFL);
			if (gIIIJJKFICF == null)
			{
				return null;
			}
			array[i] = gIIIJJKFICF;
		}
		return array;
	}

	private static void MPJMALKPKPB(GDNBCLFFKIK LHKIBIICEFP, int NLMBIBJFFPJ, string MOFINOEMDNB, DNNIMHLCOMN MMPPIFAFIOM, ADHEICPFDLI HHFNBNJIJJB, ref bool JDJIODCJCFL)
	{
		if (string.IsNullOrEmpty(LHKIBIICEFP.KHMDGDADDAH))
		{
			return;
		}
		if (LHKIBIICEFP.KHMDGDADDAH.Split(',').Length == 4)
		{
			float[] array = new float[4];
			if (!MBPLIOPEJOC(LHKIBIICEFP.KHMDGDADDAH, array))
			{
				PHKKLFIEIBD(HHFNBNJIJJB, MOFINOEMDNB, NLMBIBJFFPJ, "actor_turn", LHKIBIICEFP.KHMDGDADDAH, "x,y,z,时限毫秒(面向世界点,坐标×100)或 相对角度,时限毫秒", ref JDJIODCJCFL);
			}
			else if (array[3] < 0f)
			{
				HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "actor_turn", "角色转身的时限是负数。填 0 表示用默认时限,或填一个正数毫秒。");
				JDJIODCJCFL = false;
			}
			else
			{
				MMPPIFAFIOM.ECHOFNDHKJL("ActorTurn", NKIJCLOBHBG.DGGBBAIHMDH(new Vector3(array[0], array[1], array[2]) / 100f, array[3] / 1000f));
			}
		}
		else
		{
			float[] array2 = new float[2];
			if (!MBPLIOPEJOC(LHKIBIICEFP.KHMDGDADDAH, array2))
			{
				PHKKLFIEIBD(HHFNBNJIJJB, MOFINOEMDNB, NLMBIBJFFPJ, "actor_turn", LHKIBIICEFP.KHMDGDADDAH, "相对角度,时限毫秒 或 x,y,z,时限毫秒(面向世界点,坐标×100)", ref JDJIODCJCFL);
			}
			else if (array2[1] < 0f)
			{
				HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "actor_turn", "角色转身的时限是负数。填 0 表示用默认时限,或填一个正数毫秒。");
				JDJIODCJCFL = false;
			}
			else
			{
				MMPPIFAFIOM.ECHOFNDHKJL("ActorTurn", NKIJCLOBHBG.KHMDGDADDAH(array2[0], array2[1] / 1000f));
			}
		}
	}

	private static string NOLEHMDDBIJ(GDNBCLFFKIK LHKIBIICEFP, uint ODMIBDPNFMB, bool OECKEFLCAGD, string OKEKMEGLMIF, string FIIFHFOOKKG, int NLMBIBJFFPJ, string MOFINOEMDNB, DNNIMHLCOMN MMPPIFAFIOM, ADHEICPFDLI HHFNBNJIJJB, ref bool JDJIODCJCFL)
	{
		if (ODMIBDPNFMB == 7)
		{
			if (string.IsNullOrEmpty(OKEKMEGLMIF) || string.IsNullOrEmpty(FIIFHFOOKKG))
			{
				return null;
			}
			MMPPIFAFIOM.GAFMKEAFHLD("UiDrag", GFNCPPLEDGG.EANIMIOFEDO(OKEKMEGLMIF, FIIFHFOOKKG));
			return NIJJFNNDOKK(LHKIBIICEFP, "UiDrag", NLMBIBJFFPJ, MOFINOEMDNB, MMPPIFAFIOM, HHFNBNJIJJB, ref JDJIODCJCFL);
		}
		if (OECKEFLCAGD)
		{
			JMAAMHALDJN jMAAMHALDJN = ECIAGKBFOBK(LHKIBIICEFP, ODMIBDPNFMB == 13, NLMBIBJFFPJ, MOFINOEMDNB, HHFNBNJIJJB, ref JDJIODCJCFL);
			if (jMAAMHALDJN == null)
			{
				return null;
			}
			MMPPIFAFIOM.GAFMKEAFHLD("UiClick", jMAAMHALDJN);
			return NIJJFNNDOKK(LHKIBIICEFP, "UiClick", NLMBIBJFFPJ, MOFINOEMDNB, MMPPIFAFIOM, HHFNBNJIJJB, ref JDJIODCJCFL);
		}
		if (ODMIBDPNFMB == 10 || ODMIBDPNFMB == 15)
		{
			MMPPIFAFIOM.GAFMKEAFHLD("Immediate", GFNCPPLEDGG.MHNLELMDLHI(FEFJEHHHBBJ(LHKIBIICEFP, NLMBIBJFFPJ, MOFINOEMDNB, HHFNBNJIJJB, ref JDJIODCJCFL)));
			return "Immediate";
		}
		return ENDOPOIBLCC(LHKIBIICEFP, NLMBIBJFFPJ, MOFINOEMDNB, MMPPIFAFIOM, HHFNBNJIJJB, ref JDJIODCJCFL);
	}

	private static bool CLCKBKMNLEI(uint IHCHOJFOAAJ, out LJGMKDNDGDC KIEJJIILIIG)
	{
		switch (IHCHOJFOAAJ)
		{
		case 1u:
			KIEJJIILIIG = LJGMKDNDGDC.ContainerOpened;
			return true;
		case 2u:
			KIEJJIILIIG = LJGMKDNDGDC.ItemAcquired;
			return true;
		case 3u:
			KIEJJIILIIG = LJGMKDNDGDC.ItemUsed;
			return true;
		case 4u:
			KIEJJIILIIG = LJGMKDNDGDC.ItemEquipped;
			return true;
		case 5u:
			KIEJJIILIIG = LJGMKDNDGDC.AmmoLoaded;
			return true;
		case 6u:
			KIEJJIILIIG = LJGMKDNDGDC.BulletSwitched;
			return true;
		case 7u:
			KIEJJIILIIG = LJGMKDNDGDC.MoveDistance;
			return true;
		case 8u:
			KIEJJIILIIG = LJGMKDNDGDC.SprintEnter;
			return true;
		case 9u:
			KIEJJIILIIG = LJGMKDNDGDC.RollTriggered;
			return true;
		case 10u:
			KIEJJIILIIG = LJGMKDNDGDC.AimEnter;
			return true;
		case 11u:
			KIEJJIILIIG = LJGMKDNDGDC.EnemyHit;
			return true;
		case 12u:
			KIEJJIILIIG = LJGMKDNDGDC.EnemyKilled;
			return true;
		case 13u:
			KIEJJIILIIG = LJGMKDNDGDC.SkillEffect;
			return true;
		case 14u:
			KIEJJIILIIG = LJGMKDNDGDC.VitalChanged;
			return true;
		case 15u:
			KIEJJIILIIG = LJGMKDNDGDC.HealthChanged;
			return true;
		case 16u:
			KIEJJIILIIG = LJGMKDNDGDC.ArmorChanged;
			return true;
		case 17u:
			KIEJJIILIIG = LJGMKDNDGDC.ThrowableReady;
			return true;
		case 18u:
			KIEJJIILIIG = LJGMKDNDGDC.ThrowableHit;
			return true;
		case 19u:
			KIEJJIILIIG = LJGMKDNDGDC.InteractFinished;
			return true;
		case 20u:
			KIEJJIILIIG = LJGMKDNDGDC.ExtractFinished;
			return true;
		case 22u:
			KIEJJIILIIG = LJGMKDNDGDC.AmmoAcquired;
			return true;
		default:
			KIEJJIILIIG = LJGMKDNDGDC.None;
			return false;
		}
	}

	private static void AHCELBCOBEP(GDNBCLFFKIK LHKIBIICEFP, DNNIMHLCOMN MMPPIFAFIOM)
	{
		if (LHKIBIICEFP.BBMEMCDLKCO != 0)
		{
			MMPPIFAFIOM.ECHOFNDHKJL("Cutscene", NKIJCLOBHBG.IOLGNNLCDIH(LHKIBIICEFP.BBMEMCDLKCO, LHKIBIICEFP.DGFNHEKFACP));
		}
	}

	private static void KACJJMEDIPD(string IMBDBDFDNLH, int NLMBIBJFFPJ, string MOFINOEMDNB, ADHEICPFDLI HHFNBNJIJJB, ref bool JDJIODCJCFL, out int BFJLIJLCNDM, out Vector2 MKEMAJFGGCH)
	{
		BFJLIJLCNDM = 0;
		MKEMAJFGGCH = Vector2.zero;
		string[] array = IMBDBDFDNLH.Split(',');
		if (array.Length < 1 || array.Length > 3 || !HAOPACOHJNK(array[0], out var PLDNADKNAIA))
		{
			PHKKLFIEIBD(HHFNBNJIJJB, MOFINOEMDNB, NLMBIBJFFPJ, "text_position", IMBDBDFDNLH, "锚位,偏移X,偏移Y", ref JDJIODCJCFL);
			return;
		}
		switch (PLDNADKNAIA)
		{
		case 7:
			BFJLIJLCNDM = 7;
			break;
		case 4:
			BFJLIJLCNDM = 4;
			break;
		case 1:
			BFJLIJLCNDM = 1;
			break;
		case 9:
			BFJLIJLCNDM = 9;
			break;
		case 6:
			BFJLIJLCNDM = 6;
			break;
		case 3:
			BFJLIJLCNDM = 3;
			break;
		default:
			HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "text_position", "锚位 " + PLDNADKNAIA + " 不在约定编号里。支持 7/4/1/9/6/3=左上/左中/左下/右上/右中/右下。");
			JDJIODCJCFL = false;
			return;
		}
		float PLDNADKNAIA2 = 0f;
		float PLDNADKNAIA3 = 0f;
		if ((array.Length > 1 && !ICJANPIPHMB(array[1], out PLDNADKNAIA2)) || (array.Length > 2 && !ICJANPIPHMB(array[2], out PLDNADKNAIA3)))
		{
			PHKKLFIEIBD(HHFNBNJIJJB, MOFINOEMDNB, NLMBIBJFFPJ, "text_position", IMBDBDFDNLH, "锚位,偏移X,偏移Y", ref JDJIODCJCFL);
		}
		else
		{
			MKEMAJFGGCH = new Vector2(PLDNADKNAIA2, PLDNADKNAIA3);
		}
	}

	private static bool AMMJLCIGDOH(GDNBCLFFKIK LHKIBIICEFP)
	{
		if (string.IsNullOrEmpty(LHKIBIICEFP.IPNCGAECFHJ))
		{
			return !string.IsNullOrEmpty(LHKIBIICEFP.NNFLAMACFFM);
		}
		return true;
	}

	private static bool ICJANPIPHMB(string IMBDBDFDNLH, out float PLDNADKNAIA)
	{
		return float.TryParse(IMBDBDFDNLH.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out PLDNADKNAIA);
	}

	private static bool BHFIOBBLAKF(string IMBDBDFDNLH, int NLMBIBJFFPJ, string MOFINOEMDNB, ADHEICPFDLI HHFNBNJIJJB, ref bool JDJIODCJCFL, out string PENLHNBOHIA)
	{
		PENLHNBOHIA = null;
		string[] array = IMBDBDFDNLH.Split(',');
		List<string> list = new List<string>(array.Length);
		int num = 0;
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].Trim();
			if (text.Length != 0)
			{
				if (text.get_Chars(0) == '+')
				{
					list.Add(text.Substring(1));
				}
				else
				{
					num++;
				}
			}
		}
		if (list.Count == 0)
		{
			return false;
		}
		if (num > 0)
		{
			HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "key_allow", "白名单里「+键名」(额外放行)与普通键名(只留这些键)不能混填:要放行 ESC 又保留其它键,全部写成 +键名;要只留几个键,全部不带加号。");
			JDJIODCJCFL = false;
		}
		PENLHNBOHIA = string.Join(",", list.ToArray());
		return true;
	}

	private static IFEIDCPPKLK AGDDFIOEFBM(LIGDLENKEBD NLNIODAMACF, List<GDNBCLFFKIK> CALELGLPLBN, string MOFINOEMDNB, DNNIMHLCOMN MMPPIFAFIOM, ADHEICPFDLI HHFNBNJIJJB, ref bool JDJIODCJCFL)
	{
		IFEIDCPPKLK iFEIDCPPKLK = AAPIHKKJMJH(NLNIODAMACF, MOFINOEMDNB, HHFNBNJIJJB, ref JDJIODCJCFL);
		switch (NLNIODAMACF.NBIFPAEECFE)
		{
		case 22u:
			MMPPIFAFIOM.NEHMDLHLKEL("Immediate", null);
			break;
		default:
			HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, -1, "timing", "触发时机 " + NLNIODAMACF.NBIFPAEECFE + " 在暗区局内不适用,只支持 5(场景碰撞盒,经 es_trigger)与 22(进入暗区场景)。其余编号是主游戏界面/SLG 时机,请改用支持的时机或走业务暗号。");
			JDJIODCJCFL = false;
			break;
		case 5u:
			break;
		}
		switch (NLNIODAMACF.MEMPOFNAOKJ)
		{
		case 0u:
			MMPPIFAFIOM.LMMOFFFLKKG(PMMPJKFDOKF.Always);
			break;
		case 1u:
			MMPPIFAFIOM.LMMOFFFLKKG(PMMPJKFDOKF.OncePerAccount);
			break;
		case 2u:
			MMPPIFAFIOM.LMMOFFFLKKG(PMMPJKFDOKF.OncePerRound);
			break;
		default:
			if (NLNIODAMACF.MEMPOFNAOKJ >= 1000)
			{
				MMPPIFAFIOM.LMMOFFFLKKG(PMMPJKFDOKF.Once);
				ICGIBJMKKJL.JDBICMFCDPD("[DarKovGuide] finish_condition stage-clear treated as once" + $" flow={MOFINOEMDNB} value={NLNIODAMACF.MEMPOFNAOKJ}(通关后不再的口径首版按永久一次处理)");
			}
			else
			{
				HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, -1, "finish_condition", "完成条件 " + NLNIODAMACF.MEMPOFNAOKJ + " 未定义。0=每次都触发,1=永久一次,2=每局一次,>=1000=通关后不再。");
				JDJIODCJCFL = false;
			}
			break;
		}
		MDELBLEPPED(NLNIODAMACF, MOFINOEMDNB, MMPPIFAFIOM, HHFNBNJIJJB, ref JDJIODCJCFL);
		if (NLNIODAMACF.LBOILJLNEOO < 0.0)
		{
			HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, -1, "flow_timeout", "整条超时是负数。请填 0 表示用默认硬顶,或填一个正数秒数。");
			JDJIODCJCFL = false;
		}
		else if (NLNIODAMACF.LBOILJLNEOO > 0.0)
		{
			MMPPIFAFIOM.LBOILJLNEOO((float)NLNIODAMACF.LBOILJLNEOO);
		}
		else if (iFEIDCPPKLK.ACKGMEAGJKB > 0f)
		{
			MMPPIFAFIOM.LBOILJLNEOO(iFEIDCPPKLK.ACKGMEAGJKB);
		}
		if (NLNIODAMACF.DPFECJPLKDN == 1)
		{
			MMPPIFAFIOM.GMOBJJFDKBF("EntityStateChanged", GFNCPPLEDGG.BFNMHCFDELN(MECPMNFJJNA.Dead));
		}
		MMPPIFAFIOM.HPJHGCMDJAB(iFEIDCPPKLK.HPJHGCMDJAB);
		MMPPIFAFIOM.MJKKDKBKLGF(iFEIDCPPKLK.OOKDACMBOGG);
		return iFEIDCPPKLK;
	}

	private static void NCKLJLDPFFI(GDNBCLFFKIK LHKIBIICEFP, bool IKHJIKDELOK, int NLMBIBJFFPJ, string MOFINOEMDNB, DNNIMHLCOMN MMPPIFAFIOM, ADHEICPFDLI HHFNBNJIJJB, ref bool JDJIODCJCFL)
	{
		if (string.IsNullOrEmpty(LHKIBIICEFP.DOGGPLPHBBI))
		{
			return;
		}
		if (IKHJIKDELOK)
		{
			ICGIBJMKKJL.JDBICMFCDPD("[DarKovGuide] drag hint ignored flow=" + MOFINOEMDNB + $" page={LHKIBIICEFP.BJHIGAPDGBP}(拖拽类型已自带手指演示,本列多余)");
			return;
		}
		if (DJNMGPEBMPF(LHKIBIICEFP.DOGGPLPHBBI))
		{
			if (!float.TryParse(LHKIBIICEFP.DOGGPLPHBBI.Trim().Substring("move_stick:".Length), NumberStyles.Float, CultureInfo.InvariantCulture, out var result) || float.IsNaN(result) || float.IsInfinity(result))
			{
				PHKKLFIEIBD(HHFNBNJIJJB, MOFINOEMDNB, NLMBIBJFFPJ, "drag_hint", LHKIBIICEFP.DOGGPLPHBBI, "move_stick:角度(0 向上,90 向左,-90 向右,180 向下)", ref JDJIODCJCFL);
			}
			else
			{
				MMPPIFAFIOM.ECHOFNDHKJL("MoveStick", NKIJCLOBHBG.EHGKDOHDAEI(result));
			}
			return;
		}
		string[] array = LHKIBIICEFP.DOGGPLPHBBI.Split(',');
		if (array.Length != 2)
		{
			PHKKLFIEIBD(HHFNBNJIJJB, MOFINOEMDNB, NLMBIBJFFPJ, "drag_hint", LHKIBIICEFP.DOGGPLPHBBI, "起点路径,终点路径(逗号分两段)", ref JDJIODCJCFL);
			return;
		}
		string text = array[0].Trim();
		string text2 = array[1].Trim();
		if (text.Length == 0 || text2.Length == 0)
		{
			PHKKLFIEIBD(HHFNBNJIJJB, MOFINOEMDNB, NLMBIBJFFPJ, "drag_hint", LHKIBIICEFP.DOGGPLPHBBI, "起点路径,终点路径(两段都不许为空)", ref JDJIODCJCFL);
		}
		else if (BBHHAMPLDCH(text) || BBHHAMPLDCH(text2))
		{
			HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "drag_hint", "拖拽提示的起点与终点必须是界面路径,hud:/anchor:/world:/screen: 形态定位不到真实节点。");
			JDJIODCJCFL = false;
		}
		else
		{
			MMPPIFAFIOM.ECHOFNDHKJL("DragHint", NKIJCLOBHBG.DOGGPLPHBBI(text, text2));
		}
	}

	private static JMAAMHALDJN ECIAGKBFOBK(GDNBCLFFKIK LHKIBIICEFP, bool LFKHPHHJGOP, int NLMBIBJFFPJ, string MOFINOEMDNB, ADHEICPFDLI HHFNBNJIJJB, ref bool JDJIODCJCFL)
	{
		string text = LHKIBIICEFP.DLMGKJEOPEP;
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		if (text.StartsWith("hud:", StringComparison.Ordinal))
		{
			if (!NCPPDMBOKJE(text.Substring("hud:".Length), NLMBIBJFFPJ, MOFINOEMDNB, "click_area_position", HHFNBNJIJJB, ref JDJIODCJCFL, out var FEEFMPNHIOM))
			{
				return null;
			}
			return GFNCPPLEDGG.IDDEEOJKGEI(FEEFMPNHIOM, LFKHPHHJGOP);
		}
		if (text.StartsWith("anchor:", StringComparison.Ordinal) || text.StartsWith("world:", StringComparison.Ordinal) || text.StartsWith("screen:", StringComparison.Ordinal))
		{
			HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "click_area_position", "点击 UI 类型(1/4/13)的目标必须是界面路径或 hud:元素名,anchor:/world:/screen: 形态点不到真实按钮。");
			JDJIODCJCFL = false;
			return null;
		}
		return GFNCPPLEDGG.NAEJIBDFFAE(text, LFKHPHHJGOP);
	}

	private static void DFDIAFGABNP(GDNBCLFFKIK LHKIBIICEFP, DNNIMHLCOMN MMPPIFAFIOM)
	{
		if (!string.IsNullOrEmpty(LHKIBIICEFP.DGGDFKCIBHD))
		{
			MMPPIFAFIOM.DGGDFKCIBHD(LHKIBIICEFP.DGGDFKCIBHD);
		}
	}

	private static string ENDOPOIBLCC(GDNBCLFFKIK LHKIBIICEFP, int NLMBIBJFFPJ, string MOFINOEMDNB, DNNIMHLCOMN MMPPIFAFIOM, ADHEICPFDLI HHFNBNJIJJB, ref bool JDJIODCJCFL)
	{
		switch (LHKIBIICEFP.FGDGPFKEDMD)
		{
		case 0u:
		case 1u:
			if (LHKIBIICEFP.BNFCFLKDEGN == 1)
			{
				MMPPIFAFIOM.GAFMKEAFHLD("ScreenTap");
				return "ScreenTap";
			}
			if (LHKIBIICEFP.BNFCFLKDEGN > 1)
			{
				HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "next_button", "需要玩家操作 " + LHKIBIICEFP.BNFCFLKDEGN + " 未定义。1=点屏幕推进,0=自动过。");
				JDJIODCJCFL = false;
				return null;
			}
			MMPPIFAFIOM.GAFMKEAFHLD("Immediate", GFNCPPLEDGG.MHNLELMDLHI(FEFJEHHHBBJ(LHKIBIICEFP, NLMBIBJFFPJ, MOFINOEMDNB, HHFNBNJIJJB, ref JDJIODCJCFL)));
			return "Immediate";
		case 2u:
			if (LHKIBIICEFP.MNKINNONIMG == 0)
			{
				HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "finish_par", "完成类型 2(经过碰撞盒)的参数1 要填触发器 id,现在是 0。");
				JDJIODCJCFL = false;
				return null;
			}
			MMPPIFAFIOM.GAFMKEAFHLD("VolumeTrigger", GFNCPPLEDGG.ICHJEBBFKBE(LHKIBIICEFP.MNKINNONIMG));
			return "VolumeTrigger";
		case 3u:
			MMPPIFAFIOM.GAFMKEAFHLD("BizEvent", GFNCPPLEDGG.FHGAHFJGAHP(LJGMKDNDGDC.InteractFinished, (int)LHKIBIICEFP.MNKINNONIMG));
			return "BizEvent";
		case 4u:
		{
			int mDGKPNMCALN = (int)LHKIBIICEFP.MNKINNONIMG;
			PCPJFPHINOD fJOHFBDLKDH = ((LHKIBIICEFP.BBPACOHGMJK <= 1) ? GFNCPPLEDGG.FHGAHFJGAHP(LJGMKDNDGDC.EnemyKilled, mDGKPNMCALN) : GFNCPPLEDGG.KKLIGEFMFLO(LJGMKDNDGDC.EnemyKilled, mDGKPNMCALN, (int)LHKIBIICEFP.BBPACOHGMJK));
			MMPPIFAFIOM.GAFMKEAFHLD("BizEvent", fJOHFBDLKDH);
			return "BizEvent";
		}
		case 5u:
			MMPPIFAFIOM.GAFMKEAFHLD("Immediate", GFNCPPLEDGG.MHNLELMDLHI((float)LHKIBIICEFP.MNKINNONIMG / 1000f));
			return "Immediate";
		case 6u:
		{
			if (LHKIBIICEFP.MNKINNONIMG == 0)
			{
				HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "finish_par", "完成类型 6(进入锚点区域)的参数1 要填锚点 id,现在是 0。");
				JDJIODCJCFL = false;
				return null;
			}
			float kKLLNAOJDIL = ((LHKIBIICEFP.BBPACOHGMJK != 0) ? ((float)LHKIBIICEFP.BBPACOHGMJK / 100f) : 5f);
			MMPPIFAFIOM.GAFMKEAFHLD("RegionEnter", GFNCPPLEDGG.IONIHECOKAH(LHKIBIICEFP.MNKINNONIMG.ToString(), kKLLNAOJDIL));
			return "RegionEnter";
		}
		case 7u:
		{
			if (!CLCKBKMNLEI(LHKIBIICEFP.MNKINNONIMG, out var KIEJJIILIIG))
			{
				HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "finish_par", "完成类型 7(业务事件)的事件枚举 id " + LHKIBIICEFP.MNKINNONIMG + " 不在对照表里。取值 1~20,见表内说明 sheet 的事件对照。");
				JDJIODCJCFL = false;
				return null;
			}
			int PLDNADKNAIA = 0;
			if (!string.IsNullOrEmpty(LHKIBIICEFP.IMLFCDPHHLJ) && !HAOPACOHJNK(LHKIBIICEFP.IMLFCDPHHLJ, out PLDNADKNAIA))
			{
				HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "finish_par_str", "完成类型 7 的参数文本要么留空要么填数字目标 id,现在是「" + LHKIBIICEFP.IMLFCDPHHLJ + "」。");
				JDJIODCJCFL = false;
				return null;
			}
			PCPJFPHINOD fJOHFBDLKDH2 = ((LHKIBIICEFP.BBPACOHGMJK <= 1) ? GFNCPPLEDGG.FHGAHFJGAHP(KIEJJIILIIG, PLDNADKNAIA) : GFNCPPLEDGG.KKLIGEFMFLO(KIEJJIILIIG, PLDNADKNAIA, (int)LHKIBIICEFP.BBPACOHGMJK));
			MMPPIFAFIOM.GAFMKEAFHLD("BizEvent", fJOHFBDLKDH2);
			return "BizEvent";
		}
		case 8u:
			if (string.IsNullOrEmpty(LHKIBIICEFP.IMLFCDPHHLJ))
			{
				HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "finish_par_str", "完成类型 8(业务暗号)的参数文本要填与业务约定的暗号串,现在是空的。");
				JDJIODCJCFL = false;
				return null;
			}
			MMPPIFAFIOM.GAFMKEAFHLD("BizKick", GFNCPPLEDGG.MJEFJAEAILJ(LHKIBIICEFP.IMLFCDPHHLJ));
			return "BizKick";
		case 9u:
		{
			JMNOHAABADC jMNOHAABADC = ADOBFLKGDKF(LHKIBIICEFP, NLMBIBJFFPJ, MOFINOEMDNB, HHFNBNJIJJB, ref JDJIODCJCFL);
			if (jMNOHAABADC == null)
			{
				return null;
			}
			MMPPIFAFIOM.GAFMKEAFHLD("UiVisible", jMNOHAABADC);
			return "UiVisible";
		}
		default:
			HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "finish_type", "完成类型 " + LHKIBIICEFP.FGDGPFKEDMD + " 未定义。取值 0~9,语义见表内说明 sheet。");
			JDJIODCJCFL = false;
			return null;
		}
	}

	private static float LMNNCIHEDBH(GDNBCLFFKIK LHKIBIICEFP)
	{
		float num = 0f;
		if (LHKIBIICEFP.BBMEMCDLKCO != 0)
		{
			num = 300f;
		}
		if (LHKIBIICEFP.DMHCKOJOPNN != 0 && 600f > num)
		{
			num = 600f;
		}
		if (LHKIBIICEFP.HIJKKAEFEIB != 0 && 600f > num)
		{
			num = 600f;
		}
		return num;
	}

	private static bool MBPLIOPEJOC(string IMBDBDFDNLH, float[] MHJJIJFELHB)
	{
		string[] array = IMBDBDFDNLH.Split(',');
		if (array.Length != MHJJIJFELHB.Length)
		{
			return false;
		}
		for (int i = 0; i < array.Length; i++)
		{
			if (!ICJANPIPHMB(array[i], out MHJJIJFELHB[i]))
			{
				return false;
			}
		}
		return true;
	}

	private static void IMEKCAFONGA(GDNBCLFFKIK LHKIBIICEFP, bool OECKEFLCAGD, bool IKHJIKDELOK, string FOKEDKHAPIF, int NLMBIBJFFPJ, string MOFINOEMDNB, ADHEICPFDLI HHFNBNJIJJB, ref bool JDJIODCJCFL)
	{
		if (LHKIBIICEFP.BBMEMCDLKCO != 0)
		{
			if ((OECKEFLCAGD | IKHJIKDELOK) || FOKEDKHAPIF == "ScreenTap")
			{
				HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "cutscene_id", "演出步不能配点击/拖拽教学或点屏推进:演出接管期间引导遮罩会吃掉演出对话的点击。推进条件用自动过(finish_type=0,next_button=0,delay=0)。");
				JDJIODCJCFL = false;
			}
			if (!string.IsNullOrEmpty(LHKIBIICEFP.EPDFAEKMDAI) || !string.IsNullOrEmpty(LHKIBIICEFP.KHMDGDADDAH))
			{
				HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "cutscene_id", "演出步不能同时配角色移动/转身:两者都要主控走位,自动移动令牌互斥。请把走位配进演出里。");
				JDJIODCJCFL = false;
			}
		}
	}

	private static bool OPMJHGNNMAC(string FOKEDKHAPIF)
	{
		switch (FOKEDKHAPIF)
		{
		default:
			return FOKEDKHAPIF == "UiDrag";
		case "BizEvent":
		case "BizKick":
		case "UiVisible":
		case "VolumeTrigger":
		case "UiClick":
			return true;
		}
	}

	private static bool IIHDMLHIGNB(string IMBDBDFDNLH, int NLMBIBJFFPJ, string MOFINOEMDNB, ADHEICPFDLI HHFNBNJIJJB, ref bool JDJIODCJCFL, out Vector2 MICLJJNHJEA)
	{
		MICLJJNHJEA = Vector2.zero;
		if (string.IsNullOrEmpty(IMBDBDFDNLH))
		{
			return false;
		}
		float[] array = new float[2];
		if (!MBPLIOPEJOC(IMBDBDFDNLH, array) || array[0] <= 0f || array[1] <= 0f)
		{
			PHKKLFIEIBD(HHFNBNJIJJB, MOFINOEMDNB, NLMBIBJFFPJ, "click_area_size", IMBDBDFDNLH, "宽,高(画布单位,正数)", ref JDJIODCJCFL);
			return false;
		}
		MICLJJNHJEA = new Vector2(array[0], array[1]);
		return true;
	}

	private static void IPEFECLMOPA(GDNBCLFFKIK LHKIBIICEFP, int NLMBIBJFFPJ, string MOFINOEMDNB, DNNIMHLCOMN MMPPIFAFIOM, ADHEICPFDLI HHFNBNJIJJB, ref bool JDJIODCJCFL)
	{
		if (!string.IsNullOrEmpty(LHKIBIICEFP.EPDFAEKMDAI))
		{
			float[] array = new float[4];
			if (!MBPLIOPEJOC(LHKIBIICEFP.EPDFAEKMDAI, array))
			{
				PHKKLFIEIBD(HHFNBNJIJJB, MOFINOEMDNB, NLMBIBJFFPJ, "actor_move", LHKIBIICEFP.EPDFAEKMDAI, "x,y,z,时限毫秒(坐标×100)", ref JDJIODCJCFL);
			}
			else if (array[3] < 0f)
			{
				HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "actor_move", "角色移动的时限是负数。填 0 表示用默认时限,或填一个正数毫秒。");
				JDJIODCJCFL = false;
			}
			else
			{
				MMPPIFAFIOM.ECHOFNDHKJL("ActorMove", NKIJCLOBHBG.EPDFAEKMDAI(new Vector3(array[0], array[1], array[2]) / 100f, array[3] / 1000f));
			}
		}
	}

	private static bool AGEFEHDDGEJ(uint NLNIODAMACF)
	{
		List<OONJNCHKKCN> list = OPBEFJCKNOP();
		int num = 0;
		while (list != null && num < list.Count)
		{
			if (list.get_Item(num) != null && list.get_Item(num).BJHCINKIEBB == NLNIODAMACF)
			{
				return true;
			}
			num++;
		}
		return false;
	}

	internal static bool BAIOGMPCNNN(LIGDLENKEBD NLNIODAMACF, List<GDNBCLFFKIK> CALELGLPLBN, string MOFINOEMDNB, ADHEICPFDLI HHFNBNJIJJB, FNPEBMDEGJM PPDIIAHNCHH, out DIBNAMHNDIH CKDEHPPKOEB)
	{
		CKDEHPPKOEB = null;
		if (NLNIODAMACF == null || CALELGLPLBN == null || CALELGLPLBN.Count == 0)
		{
			HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, -1, "数据", "组行或页行为空,无法装配。请确认 es_tutorial_group 与 es_tutorial_page 的组引用配对。");
			return false;
		}
		CGIHCKDJHNA = PPDIIAHNCHH;
		try
		{
			bool JDJIODCJCFL = true;
			DNNIMHLCOMN dNNIMHLCOMN = DIBNAMHNDIH.CPHAJOBJLKL(MOFINOEMDNB);
			IFEIDCPPKLK aKPCOGEBAEI = AGDDFIOEFBM(NLNIODAMACF, CALELGLPLBN, MOFINOEMDNB, dNNIMHLCOMN, HHFNBNJIJJB, ref JDJIODCJCFL);
			bool kCILNKKMMAA = NLNIODAMACF.BJOCDONIKOC == 1;
			DNBJPELLDBG OKLMJNLPHAL = DNBJPELLDBG.None;
			for (int i = 0; i < CALELGLPLBN.Count; i++)
			{
				ANGDHCNCGJH(CALELGLPLBN.get_Item(i), i, MOFINOEMDNB, dNNIMHLCOMN, kCILNKKMMAA, aKPCOGEBAEI, ref OKLMJNLPHAL, HHFNBNJIJJB, ref JDJIODCJCFL);
			}
			if (!JDJIODCJCFL)
			{
				return false;
			}
			CKDEHPPKOEB = dNNIMHLCOMN.LCDPGLOIAGK();
			return true;
		}
		finally
		{
			CGIHCKDJHNA = null;
		}
	}

	private static void HILMOIIMDGN(GDNBCLFFKIK LHKIBIICEFP, int NLMBIBJFFPJ, string MOFINOEMDNB, DNNIMHLCOMN MMPPIFAFIOM, ADHEICPFDLI HHFNBNJIJJB, ref bool JDJIODCJCFL)
	{
		if (string.IsNullOrEmpty(LHKIBIICEFP.MMGPGFBCAKD))
		{
			return;
		}
		string[] array = LHKIBIICEFP.MMGPGFBCAKD.Split(';');
		uint NLNIODAMACF = 0u;
		uint NLNIODAMACF2 = 0u;
		bool flag = array.Length == 2 && string.Equals(array[1].Trim(), "keep", StringComparison.OrdinalIgnoreCase);
		if (array.Length < 1 || array.Length > 2 || !AKOJEAHLMPO(array[0], out NLNIODAMACF) || (!((array.Length < 2) | flag) && !AKOJEAHLMPO(array[1], out NLNIODAMACF2)) || (NLNIODAMACF == 0 && NLNIODAMACF2 == 0))
		{
			PHKKLFIEIBD(HHFNBNJIJJB, MOFINOEMDNB, NLMBIBJFFPJ, "resource_ids", LHKIBIICEFP.MMGPGFBCAKD, "出现组;消失组(资源组编号,至少一侧非 0,只出现可省略分号;消失段填 keep=常驻且本步不收任何组)", ref JDJIODCJCFL);
			return;
		}
		GIIIJJKFICF[] array2 = null;
		if (NLNIODAMACF != 0)
		{
			array2 = AHPHHIJMAPO(NLNIODAMACF, NLMBIBJFFPJ, MOFINOEMDNB, HHFNBNJIJJB, ref JDJIODCJCFL);
			if (array2 == null)
			{
				return;
			}
		}
		uint[] dFEGMBHEBKL = null;
		if (NLNIODAMACF2 != 0)
		{
			if (!AGEFEHDDGEJ(NLNIODAMACF2))
			{
				HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "resource_ids", "消失组 " + NLNIODAMACF2 + " 在 tutorial_resource 里一行都查不到。请核对资源组编号。");
				JDJIODCJCFL = false;
				return;
			}
			dFEGMBHEBKL = new uint[1] { NLNIODAMACF2 };
		}
		KNHMBLKFIJM fJOHFBDLKDH = NKIJCLOBHBG.BCOCAKLHABK(array2, dFEGMBHEBKL);
		if (NLNIODAMACF2 == 0 && !flag)
		{
			MMPPIFAFIOM.ECHOFNDHKJL("Resource", fJOHFBDLKDH);
		}
		else
		{
			MMPPIFAFIOM.DINJOHCOCHJ("Resource", fJOHFBDLKDH);
		}
	}

	private static void DPIBGPIKFHD(GDNBCLFFKIK LHKIBIICEFP, int NLMBIBJFFPJ, string MOFINOEMDNB, DNNIMHLCOMN MMPPIFAFIOM, ADHEICPFDLI HHFNBNJIJJB, ref bool JDJIODCJCFL)
	{
		bool flag = !string.IsNullOrEmpty(LHKIBIICEFP.IPNCGAECFHJ);
		bool flag2 = !string.IsNullOrEmpty(LHKIBIICEFP.NNFLAMACFFM);
		if (!flag && !flag2)
		{
			return;
		}
		if (flag && BHFIOBBLAKF(LHKIBIICEFP.IPNCGAECFHJ, NLMBIBJFFPJ, MOFINOEMDNB, HHFNBNJIJJB, ref JDJIODCJCFL, out var PENLHNBOHIA))
		{
			AMGPMBCLBIO[] array = DFFCBINPLBD(PENLHNBOHIA, NLMBIBJFFPJ, MOFINOEMDNB, "key_allow", FOOHLFJDKBF: false, out var _, HHFNBNJIJJB, ref JDJIODCJCFL);
			if (array != null)
			{
				MMPPIFAFIOM.BGMPJPNCFGM(array);
			}
			flag = false;
			if (!flag2)
			{
				return;
			}
		}
		if (flag & flag2)
		{
			ICGIBJMKKJL.JDBICMFCDPD("[DarKovGuide] key allow overrides block flow=" + MOFINOEMDNB + $" page={LHKIBIICEFP.BJHIGAPDGBP}(白名单与黑名单同时填了,黑名单被忽略)");
		}
		string jGKAHBPHPFO = (flag ? "key_allow" : "key_block");
		AMGPMBCLBIO[] array2 = DFFCBINPLBD(flag ? LHKIBIICEFP.IPNCGAECFHJ : LHKIBIICEFP.NNFLAMACFFM, NLMBIBJFFPJ, MOFINOEMDNB, jGKAHBPHPFO, flag, out var BIPPNECCABJ2, HHFNBNJIJJB, ref JDJIODCJCFL);
		if (flag)
		{
			if (BIPPNECCABJ2)
			{
				MMPPIFAFIOM.IHCGHFFGCKN();
			}
			if (array2 != null)
			{
				MMPPIFAFIOM.NJIAJPLNCHD(array2);
			}
		}
		else if (array2 != null)
		{
			MMPPIFAFIOM.GBIDFHFFKAH(array2);
		}
	}

	private static List<NBPIKMGAOKK> DCGDKKAOOKG()
	{
		if (CGIHCKDJHNA == null)
		{
			return LKPKEOCIFAI.OHKEMGCBPOA.GetList();
		}
		return CGIHCKDJHNA.EGKHDCBEPNO();
	}

	private static bool DJNMGPEBMPF(string IMBDBDFDNLH)
	{
		if (!string.IsNullOrEmpty(IMBDBDFDNLH))
		{
			return IMBDBDFDNLH.Trim().StartsWith("move_stick:", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private static void MIKBCKIAEKF(GDNBCLFFKIK LHKIBIICEFP, DNNIMHLCOMN MMPPIFAFIOM)
	{
		if (LHKIBIICEFP.DMHCKOJOPNN != 0)
		{
			MMPPIFAFIOM.ECHOFNDHKJL("Avg", NKIJCLOBHBG.IFMOHDAGFMB(LHKIBIICEFP.DMHCKOJOPNN, LHKIBIICEFP.DGFNHEKFACP));
		}
	}

	private static void CKGIKNMIOHG(GDNBCLFFKIK LHKIBIICEFP, DNNIMHLCOMN MMPPIFAFIOM)
	{
		if (LHKIBIICEFP.KGFHPBMADND != 0)
		{
			MMPPIFAFIOM.ECHOFNDHKJL("Audio", NKIJCLOBHBG.PFMGBJIDGNE(LHKIBIICEFP.KGFHPBMADND));
		}
	}

	private static DJCCKCFLIDA KAPHPHIJJFN(GDNBCLFFKIK LHKIBIICEFP, int NLMBIBJFFPJ, string MOFINOEMDNB, ADHEICPFDLI HHFNBNJIJJB, ref bool JDJIODCJCFL, string OHMDFECFCGO = null)
	{
		string text = OHMDFECFCGO ?? LHKIBIICEFP.DLMGKJEOPEP;
		if (string.IsNullOrEmpty(text))
		{
			HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "click_area_position", "该点击类型需要点击区域,却没有填。请按前缀约定填目标:无前缀=UI 层级路径,hud:元素名,anchor:锚点id,world:x,y,z,screen:x,y,宽,高。");
			JDJIODCJCFL = false;
			return null;
		}
		bool flag = IIHDMLHIGNB(LHKIBIICEFP.LHGMLNPNEJD, NLMBIBJFFPJ, MOFINOEMDNB, HHFNBNJIJJB, ref JDJIODCJCFL, out var MICLJJNHJEA);
		DJCCKCFLIDA dJCCKCFLIDA = null;
		if (text.StartsWith("hud:", StringComparison.Ordinal))
		{
			if (NCPPDMBOKJE(text.Substring("hud:".Length), NLMBIBJFFPJ, MOFINOEMDNB, "click_area_position", HHFNBNJIJJB, ref JDJIODCJCFL, out var FEEFMPNHIOM))
			{
				dJCCKCFLIDA = NKIJCLOBHBG.JEDNPGCFAHJ(FEEFMPNHIOM);
			}
		}
		else if (text.StartsWith("anchor:", StringComparison.Ordinal))
		{
			dJCCKCFLIDA = NKIJCLOBHBG.PBMAAFFHAFO(text.Substring("anchor:".Length), MICLJJNHJEA);
		}
		else if (text.StartsWith("world:", StringComparison.Ordinal))
		{
			float[] array = new float[3];
			if (!MBPLIOPEJOC(text.Substring("world:".Length), array))
			{
				PHKKLFIEIBD(HHFNBNJIJJB, MOFINOEMDNB, NLMBIBJFFPJ, "click_area_position", text, "world:x,y,z(坐标×100)", ref JDJIODCJCFL);
			}
			else if (!flag)
			{
				HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "click_area_size", "world: 形态的点击区域必须在 click_area_size 里填洞口宽高(画布单位),世界坐标量不出尺寸。");
				JDJIODCJCFL = false;
			}
			else
			{
				dJCCKCFLIDA = NKIJCLOBHBG.NEAALKLBFBC(new Vector3(array[0], array[1], array[2]) / 100f, MICLJJNHJEA);
			}
		}
		else if (text.StartsWith("screen:", StringComparison.Ordinal))
		{
			float[] array2 = new float[4];
			if (MBPLIOPEJOC(text.Substring("screen:".Length), array2) && array2[2] > 0f && array2[3] > 0f)
			{
				dJCCKCFLIDA = NKIJCLOBHBG.KIKLGMPIIPN(new Rect(array2[0], array2[1], array2[2], array2[3]));
			}
			else
			{
				PHKKLFIEIBD(HHFNBNJIJJB, MOFINOEMDNB, NLMBIBJFFPJ, "click_area_position", text, "screen:x,y,宽,高(宽高为正数)", ref JDJIODCJCFL);
			}
		}
		else
		{
			dJCCKCFLIDA = NKIJCLOBHBG.PNNGAJGCNKL(text);
		}
		if (dJCCKCFLIDA == null)
		{
			return null;
		}
		if (flag && dJCCKCFLIDA.KKGEHCPMFDC != AGJEFPGJLMF.ScreenRect && dJCCKCFLIDA.KKGEHCPMFDC != AGJEFPGJLMF.World)
		{
			dJCCKCFLIDA.OCIPEFDNGOB = MICLJJNHJEA;
		}
		switch (LHKIBIICEFP.PBKAEAIGMIM)
		{
		case 1u:
			dJCCKCFLIDA.COFFNACHGHP();
			break;
		default:
			HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "click_area_effect_type", "引导圈类型 " + LHKIBIICEFP.PBKAEAIGMIM + " 未定义。0=不叠特效,1=圆(椭圆洞),2=方(矩形洞)。");
			JDJIODCJCFL = false;
			break;
		case 0u:
		case 2u:
			break;
		}
		if (LHKIBIICEFP.PBKAEAIGMIM >= 1 && LHKIBIICEFP.PBKAEAIGMIM <= 2)
		{
			float nLEPJEHDPIN = ((LHKIBIICEFP.IEGMBBIOBEE != 0) ? ((float)LHKIBIICEFP.IEGMBBIOBEE / 100f) : 0f);
			dJCCKCFLIDA.JBMFMJOCENK(LHKIBIICEFP.KOHLIFLNGJD, nLEPJEHDPIN);
		}
		else if (!string.IsNullOrEmpty(LHKIBIICEFP.KOHLIFLNGJD) || LHKIBIICEFP.IEGMBBIOBEE != 0)
		{
			ICGIBJMKKJL.JDBICMFCDPD("[DarKovGuide] click area effect res ignored flow=" + MOFINOEMDNB + $" page={LHKIBIICEFP.BJHIGAPDGBP}(引导圈类型为 0,资源与倍率被忽略)");
		}
		return dJCCKCFLIDA;
	}

	private static void FCKPKGJFGAA(GDNBCLFFKIK LHKIBIICEFP, int NLMBIBJFFPJ, string MOFINOEMDNB, DNNIMHLCOMN MMPPIFAFIOM, ADHEICPFDLI HHFNBNJIJJB, ref bool JDJIODCJCFL)
	{
		HBGFPAJPLBA(LHKIBIICEFP, out var EFAOABPGIJN, out var _, out var _);
		if (string.IsNullOrEmpty(EFAOABPGIJN))
		{
			HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "text", "气泡轻提示(click_type=15)没有填正文,这一步会飘一个空气泡。请在 text 列填提示文案。");
			JDJIODCJCFL = false;
		}
		else
		{
			float gBCDHGCNHLD = ((LHKIBIICEFP.MHNLELMDLHI > 0.0) ? ((float)(LHKIBIICEFP.MHNLELMDLHI / 1000.0)) : 0f);
			MMPPIFAFIOM.ECHOFNDHKJL("Toast", NKIJCLOBHBG.FJMKJDMDIJM(EFAOABPGIJN, gBCDHGCNHLD));
		}
	}

	private static JMNOHAABADC ADOBFLKGDKF(GDNBCLFFKIK LHKIBIICEFP, int NLMBIBJFFPJ, string MOFINOEMDNB, ADHEICPFDLI HHFNBNJIJJB, ref bool JDJIODCJCFL)
	{
		if (string.IsNullOrEmpty(LHKIBIICEFP.IMLFCDPHHLJ))
		{
			HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "finish_par_str", "完成类型 9(界面出现/消失)的参数文本要填 UI 路径或 hud:元素名,现在是空的。");
			JDJIODCJCFL = false;
			return null;
		}
		if (LHKIBIICEFP.BBPACOHGMJK > 2)
		{
			HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "finish_par2", "完成类型 9 的参数2 " + LHKIBIICEFP.BBPACOHGMJK + " 未定义。0/1=等出现(默认),2=等消失。");
			JDJIODCJCFL = false;
			return null;
		}
		bool oKELCOOBKGO = LHKIBIICEFP.BBPACOHGMJK == 2;
		if (LHKIBIICEFP.IMLFCDPHHLJ.StartsWith("hud:", StringComparison.Ordinal))
		{
			if (!NCPPDMBOKJE(LHKIBIICEFP.IMLFCDPHHLJ.Substring("hud:".Length), NLMBIBJFFPJ, MOFINOEMDNB, "finish_par_str", HHFNBNJIJJB, ref JDJIODCJCFL, out var FEEFMPNHIOM))
			{
				return null;
			}
			return GFNCPPLEDGG.FAEJNLEACPF(FEEFMPNHIOM, oKELCOOBKGO);
		}
		return GFNCPPLEDGG.CKKFDCBMGJJ(LHKIBIICEFP.IMLFCDPHHLJ, oKELCOOBKGO);
	}

	private static string NIJJFNNDOKK(GDNBCLFFKIK LHKIBIICEFP, string KJMLPMIIAHI, int NLMBIBJFFPJ, string MOFINOEMDNB, DNNIMHLCOMN MMPPIFAFIOM, ADHEICPFDLI HHFNBNJIJJB, ref bool JDJIODCJCFL)
	{
		if (LHKIBIICEFP.FGDGPFKEDMD < 2 || LHKIBIICEFP.FGDGPFKEDMD == 5)
		{
			return KJMLPMIIAHI;
		}
		DEJDBPAIABM dEJDBPAIABM = MMPPIFAFIOM.HMFCFODGGCJ;
		if (dEJDBPAIABM == null)
		{
			return KJMLPMIIAHI;
		}
		string text = ENDOPOIBLCC(LHKIBIICEFP, NLMBIBJFFPJ, MOFINOEMDNB, MMPPIFAFIOM, HHFNBNJIJJB, ref JDJIODCJCFL);
		DEJDBPAIABM dEJDBPAIABM2 = MMPPIFAFIOM.HMFCFODGGCJ;
		if (text == null || dEJDBPAIABM2 == null || dEJDBPAIABM2 == dEJDBPAIABM)
		{
			return null;
		}
		MMPPIFAFIOM.GAFMKEAFHLD("AnyOf", GFNCPPLEDGG.OPLKFHDAANF(dEJDBPAIABM.NLCEOGLCJCH, dEJDBPAIABM.JJJJFNFNCAI, dEJDBPAIABM2.NLCEOGLCJCH, dEJDBPAIABM2.JJJJFNFNCAI));
		IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Guide);
		return KJMLPMIIAHI;
	}

	private static void ANGDHCNCGJH(GDNBCLFFKIK LHKIBIICEFP, int NLMBIBJFFPJ, string MOFINOEMDNB, DNNIMHLCOMN MMPPIFAFIOM, bool KCILNKKMMAA, IFEIDCPPKLK AKPCOGEBAEI, ref DNBJPELLDBG OKLMJNLPHAL, ADHEICPFDLI HHFNBNJIJJB, ref bool JDJIODCJCFL)
	{
		if (LHKIBIICEFP == null)
		{
			HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "页行", "页行为空,请检查 ByGroup 反查与页数据。");
			JDJIODCJCFL = false;
			return;
		}
		MMPPIFAFIOM.DNGKFEIIPPF(LHKIBIICEFP.BJHIGAPDGBP.ToString()).MOLMKCBPIAH(LHKIBIICEFP.BJHIGAPDGBP.ToString());
		bool flag = KCILNKKMMAA && LHKIBIICEFP.BBMEMCDLKCO == 0;
		if (flag)
		{
			MMPPIFAFIOM.LGLPCFINNMG(GDOMFAOOJPD: true);
		}
		ACIGHKKAHKN(LHKIBIICEFP, NLMBIBJFFPJ, MOFINOEMDNB, MMPPIFAFIOM, ref OKLMJNLPHAL, HHFNBNJIJJB, ref JDJIODCJCFL);
		DPIBGPIKFHD(LHKIBIICEFP, NLMBIBJFFPJ, MOFINOEMDNB, MMPPIFAFIOM, HHFNBNJIJJB, ref JDJIODCJCFL);
		MMPPIFAFIOM.IHMDPNIOBOB(AKPCOGEBAEI.OOKDACMBOGG && LHKIBIICEFP.DGFNHEKFACP);
		AOJCBLCIPHJ(LHKIBIICEFP, MMPPIFAFIOM);
		OBECPCLKMMI(LHKIBIICEFP, NLMBIBJFFPJ, MOFINOEMDNB, MMPPIFAFIOM, HHFNBNJIJJB, ref JDJIODCJCFL);
		DDDHMOECKHL(LHKIBIICEFP, MMPPIFAFIOM);
		DFDIAFGABNP(LHKIBIICEFP, MMPPIFAFIOM);
		MMPPIFAFIOM.PHIJMHHIAPJ(!string.IsNullOrEmpty(LHKIBIICEFP.EPDFAEKMDAI) || !string.IsNullOrEmpty(LHKIBIICEFP.KHMDGDADDAH));
		IPEFECLMOPA(LHKIBIICEFP, NLMBIBJFFPJ, MOFINOEMDNB, MMPPIFAFIOM, HHFNBNJIJJB, ref JDJIODCJCFL);
		MPJMALKPKPB(LHKIBIICEFP, NLMBIBJFFPJ, MOFINOEMDNB, MMPPIFAFIOM, HHFNBNJIJJB, ref JDJIODCJCFL);
		AHCELBCOBEP(LHKIBIICEFP, MMPPIFAFIOM);
		MIKBCKIAEKF(LHKIBIICEFP, MMPPIFAFIOM);
		float num = FPONPBHNPDM(LHKIBIICEFP.PMDKHFALEEJ, NLMBIBJFFPJ, MOFINOEMDNB, HHFNBNJIJJB, ref JDJIODCJCFL, out var GFFFGHLMNPN);
		uint num2 = LHKIBIICEFP.OOKEJGOGFFC;
		bool oECKEFLCAGD = num2 == 1 || num2 == 4 || num2 == 13;
		bool flag2 = num2 == 15;
		bool flag3 = num2 == 7;
		string CONEILLICCH = null;
		string JCECOLIPJCB = null;
		if (flag3)
		{
			FBPNJCIHGPB(LHKIBIICEFP, NLMBIBJFFPJ, MOFINOEMDNB, HHFNBNJIJJB, ref JDJIODCJCFL, out CONEILLICCH, out JCECOLIPJCB);
		}
		bool gCPGFCLHGPG = false;
		if (flag2)
		{
			FCKPKGJFGAA(LHKIBIICEFP, NLMBIBJFFPJ, MOFINOEMDNB, MMPPIFAFIOM, HHFNBNJIJJB, ref JDJIODCJCFL);
		}
		else
		{
			gCPGFCLHGPG = AJJJOGJPGII(LHKIBIICEFP, NLMBIBJFFPJ, MOFINOEMDNB, MMPPIFAFIOM, GFFFGHLMNPN, num, HHFNBNJIJJB, ref JDJIODCJCFL);
		}
		DJCCKCFLIDA dJCCKCFLIDA = FDPMBONILDH(LHKIBIICEFP, num2, oECKEFLCAGD, CONEILLICCH, NLMBIBJFFPJ, MOFINOEMDNB, HHFNBNJIJJB, ref JDJIODCJCFL);
		if (dJCCKCFLIDA != null)
		{
			if (GFFFGHLMNPN)
			{
				dJCCKCFLIDA.HJIBMAFFAFP(num);
			}
			AEAOGCHJGOH(LHKIBIICEFP, dJCCKCFLIDA, oECKEFLCAGD, MOFINOEMDNB);
			MMPPIFAFIOM.ECHOFNDHKJL("Highlight", dJCCKCFLIDA);
		}
		if (dJCCKCFLIDA == null && (!string.IsNullOrEmpty(LHKIBIICEFP.KOHLIFLNGJD) || LHKIBIICEFP.IEGMBBIOBEE != 0))
		{
			ICGIBJMKKJL.JDBICMFCDPD("[DarKovGuide] click area effect without hole flow=" + MOFINOEMDNB + $" page={LHKIBIICEFP.BJHIGAPDGBP}(本步没有挖洞高亮,引导圈资源/倍率被忽略)");
		}
		if (flag3 && !string.IsNullOrEmpty(CONEILLICCH) && !string.IsNullOrEmpty(JCECOLIPJCB))
		{
			MMPPIFAFIOM.ECHOFNDHKJL("DragHint", NKIJCLOBHBG.DOGGPLPHBBI(CONEILLICCH, JCECOLIPJCB));
		}
		NCKLJLDPFFI(LHKIBIICEFP, flag3, NLMBIBJFFPJ, MOFINOEMDNB, MMPPIFAFIOM, HHFNBNJIJJB, ref JDJIODCJCFL);
		bool aJIOOFDKOGB = HALDIFIKFOB(LHKIBIICEFP, NLMBIBJFFPJ, MOFINOEMDNB, MMPPIFAFIOM, HHFNBNJIJJB, ref JDJIODCJCFL);
		IAPIADFJEGF(LHKIBIICEFP, NLMBIBJFFPJ, MOFINOEMDNB, MMPPIFAFIOM, HHFNBNJIJJB, ref JDJIODCJCFL);
		HILMOIIMDGN(LHKIBIICEFP, NLMBIBJFFPJ, MOFINOEMDNB, MMPPIFAFIOM, HHFNBNJIJJB, ref JDJIODCJCFL);
		CKGIKNMIOHG(LHKIBIICEFP, MMPPIFAFIOM);
		BFLLLLDEOGD(LHKIBIICEFP, NLMBIBJFFPJ, MOFINOEMDNB, MMPPIFAFIOM, HHFNBNJIJJB, ref JDJIODCJCFL);
		OJNCHIKPJHG(LHKIBIICEFP, NLMBIBJFFPJ, MOFINOEMDNB, MMPPIFAFIOM, HHFNBNJIJJB, ref JDJIODCJCFL);
		bool flag4 = AKPCOGEBAEI.ACNDBHHEABI && GMPDCMHNJPP(LHKIBIICEFP, NLMBIBJFFPJ, MOFINOEMDNB, HHFNBNJIJJB, ref JDJIODCJCFL);
		if (flag4)
		{
			MMPPIFAFIOM.KJFLGFCJDBO(POAAELKFHKN: true);
		}
		string fOKEDKHAPIF = NOLEHMDDBIJ(LHKIBIICEFP, num2, oECKEFLCAGD, CONEILLICCH, JCECOLIPJCB, NLMBIBJFFPJ, MOFINOEMDNB, MMPPIFAFIOM, HHFNBNJIJJB, ref JDJIODCJCFL);
		bool gDJJEALEMAH = ((HMLELNFOHGL(LHKIBIICEFP, oECKEFLCAGD, flag3, flag2, gCPGFCLHGPG, aJIOOFDKOGB, AKPCOGEBAEI.EEAHKHCMDLB, NLMBIBJFFPJ, MOFINOEMDNB, MMPPIFAFIOM, HHFNBNJIJJB, ref JDJIODCJCFL) != OFPAGOCENBP.None) | flag4 | flag) || AMMJLCIGDOH(LHKIBIICEFP);
		IMEKCAFONGA(LHKIBIICEFP, oECKEFLCAGD, flag3, fOKEDKHAPIF, NLMBIBJFFPJ, MOFINOEMDNB, HHFNBNJIJJB, ref JDJIODCJCFL);
		LCFOLEEBIBC(LHKIBIICEFP, oECKEFLCAGD, flag3, fOKEDKHAPIF, flag4, NLMBIBJFFPJ, MOFINOEMDNB, HHFNBNJIJJB, ref JDJIODCJCFL);
		GPLHMLLLJEC(LHKIBIICEFP, AKPCOGEBAEI, oECKEFLCAGD, flag3, fOKEDKHAPIF, NLMBIBJFFPJ, MOFINOEMDNB, HHFNBNJIJJB, ref JDJIODCJCFL);
		FILIKOEFBKJ(LHKIBIICEFP, fOKEDKHAPIF, gDJJEALEMAH, LMNNCIHEDBH(LHKIBIICEFP), NLMBIBJFFPJ, MOFINOEMDNB, MMPPIFAFIOM, HHFNBNJIJJB, ref JDJIODCJCFL);
	}

	private static void OJNCHIKPJHG(GDNBCLFFKIK LHKIBIICEFP, int NLMBIBJFFPJ, string MOFINOEMDNB, DNNIMHLCOMN MMPPIFAFIOM, ADHEICPFDLI HHFNBNJIJJB, ref bool JDJIODCJCFL)
	{
		if (string.IsNullOrEmpty(LHKIBIICEFP.PDIEGLGAGDH))
		{
			return;
		}
		string[] array = LHKIBIICEFP.PDIEGLGAGDH.Split(',');
		List<string> list = new List<string>(array.Length);
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].Trim();
			if (text.Length != 0)
			{
				if (text.StartsWith("hud:", StringComparison.Ordinal) || text.StartsWith("anchor:", StringComparison.Ordinal) || text.StartsWith("world:", StringComparison.Ordinal) || text.StartsWith("screen:", StringComparison.Ordinal) || text.StartsWith("trigger:", StringComparison.Ordinal))
				{
					HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "ui_block", "界面点击拦截只认界面节点路径(写法同 click_area_position 的无前缀形态),「" + text + "」带前缀定位不到按钮。");
					JDJIODCJCFL = false;
				}
				else
				{
					list.Add(text);
				}
			}
		}
		if (list.Count != 0)
		{
			MMPPIFAFIOM.ECHOFNDHKJL("UiBlock", NKIJCLOBHBG.PDIEGLGAGDH(list.ToArray()));
		}
	}

	private static void PHKKLFIEIBD(ADHEICPFDLI HHFNBNJIJJB, string MOFINOEMDNB, int NLMBIBJFFPJ, string JGKAHBPHPFO, string IMBDBDFDNLH, string MBAAGKLBEDO, ref bool JDJIODCJCFL)
	{
		HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, JGKAHBPHPFO, "「" + IMBDBDFDNLH + "」不符合格式。期望格式:" + MBAAGKLBEDO + "。");
		JDJIODCJCFL = false;
	}

	private static bool BBHHAMPLDCH(string IMBDBDFDNLH)
	{
		if (!IMBDBDFDNLH.StartsWith("hud:", StringComparison.Ordinal) && !IMBDBDFDNLH.StartsWith("anchor:", StringComparison.Ordinal) && !IMBDBDFDNLH.StartsWith("world:", StringComparison.Ordinal))
		{
			return IMBDBDFDNLH.StartsWith("screen:", StringComparison.Ordinal);
		}
		return true;
	}

	private static LECJFHMHIPM[] JFEPGIPEDBF(string IMBDBDFDNLH, int NLMBIBJFFPJ, string MOFINOEMDNB, string JGKAHBPHPFO, ADHEICPFDLI HHFNBNJIJJB, ref bool JDJIODCJCFL)
	{
		if (string.IsNullOrEmpty(IMBDBDFDNLH))
		{
			return null;
		}
		string[] array = IMBDBDFDNLH.Split(',');
		List<LECJFHMHIPM> list = new List<LECJFHMHIPM>(array.Length);
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].Trim();
			if (text.Length != 0 && !EBONFALDIIG(text))
			{
				if (!BNLJBJOCEDF(text, out var FEEFMPNHIOM))
				{
					HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, JGKAHBPHPFO, "HUD 元素名「" + text + "」不在 " + JLJOHKJLELI.LHNLMDGKFEL + " 元素清单里。请对照程序附的 EGuideHudElement 元素名清单填写。");
					JDJIODCJCFL = false;
				}
				else
				{
					list.Add(FEEFMPNHIOM);
				}
			}
		}
		if (list.Count <= 0)
		{
			return null;
		}
		return list.ToArray();
	}

	private static DJCCKCFLIDA FDPMBONILDH(GDNBCLFFKIK LHKIBIICEFP, uint ODMIBDPNFMB, bool OECKEFLCAGD, string OKEKMEGLMIF, int NLMBIBJFFPJ, string MOFINOEMDNB, ADHEICPFDLI HHFNBNJIJJB, ref bool JDJIODCJCFL)
	{
		switch (ODMIBDPNFMB)
		{
		case 0u:
		case 5u:
		case 10u:
		case 15u:
			return null;
		case 1u:
		case 4u:
		case 6u:
		case 9u:
		case 13u:
		case 14u:
		{
			DJCCKCFLIDA dJCCKCFLIDA = KAPHPHIJJFN(LHKIBIICEFP, NLMBIBJFFPJ, MOFINOEMDNB, HHFNBNJIJJB, ref JDJIODCJCFL);
			if ((dJCCKCFLIDA != null) & OECKEFLCAGD)
			{
				dJCCKCFLIDA.ONFJAIKAFNB();
			}
			return dJCCKCFLIDA;
		}
		case 7u:
			if (string.IsNullOrEmpty(OKEKMEGLMIF))
			{
				return null;
			}
			return KAPHPHIJJFN(LHKIBIICEFP, NLMBIBJFFPJ, MOFINOEMDNB, HHFNBNJIJJB, ref JDJIODCJCFL, OKEKMEGLMIF);
		default:
			HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "click_type", "点击区域类型 " + ODMIBDPNFMB + " 是主游戏专属语义,暗区不支持。支持 0/1/4/5/6/7/9/10/13/14/15,取值语义见表内 click_type sheet。");
			JDJIODCJCFL = false;
			return null;
		}
	}

	private static void ACIGHKKAHKN(GDNBCLFFKIK LHKIBIICEFP, int NLMBIBJFFPJ, string MOFINOEMDNB, DNNIMHLCOMN MMPPIFAFIOM, ref DNBJPELLDBG OKLMJNLPHAL, ADHEICPFDLI HHFNBNJIJJB, ref bool JDJIODCJCFL)
	{
		if (LHKIBIICEFP.PPOHPMKOJOO != 0)
		{
			if (LHKIBIICEFP.PPOHPMKOJOO >= 1 && LHKIBIICEFP.PPOHPMKOJOO <= 9)
			{
				OKLMJNLPHAL = (DNBJPELLDBG)LHKIBIICEFP.PPOHPMKOJOO;
			}
			else
			{
				HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "hud_stage", "HUD 解锁档 " + LHKIBIICEFP.PPOHPMKOJOO + " 超出 1~" + 9u + " 的档位范围。");
				JDJIODCJCFL = false;
			}
		}
		if (LHKIBIICEFP.CBFJLDCOAAM == 2)
		{
			if (!string.IsNullOrEmpty(LHKIBIICEFP.EKHGNJMGLED) || !string.IsNullOrEmpty(LHKIBIICEFP.GEPJEBLPAMB))
			{
				HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "hide_ui", "hide_ui=2(本步不管 HUD)与 hud_show/hud_hide 同时填了,两边互相矛盾。请清掉其中一边。");
				JDJIODCJCFL = false;
			}
			return;
		}
		if (LHKIBIICEFP.CBFJLDCOAAM > 2)
		{
			HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "hide_ui", "整屏隐藏 " + LHKIBIICEFP.CBFJLDCOAAM + " 未定义。0/空=不使用,1=隐藏全部战斗 HUD,2=本步不管 HUD(归还业务)。");
			JDJIODCJCFL = false;
			return;
		}
		if (OKLMJNLPHAL != DNBJPELLDBG.None)
		{
			MMPPIFAFIOM.PPOHPMKOJOO(OKLMJNLPHAL);
		}
		LECJFHMHIPM[] array = JFEPGIPEDBF(LHKIBIICEFP.EKHGNJMGLED, NLMBIBJFFPJ, MOFINOEMDNB, "hud_show", HHFNBNJIJJB, ref JDJIODCJCFL);
		if (array != null)
		{
			MMPPIFAFIOM.EKHGNJMGLED(array);
		}
		if (LHKIBIICEFP.CBFJLDCOAAM == 1)
		{
			if (!string.IsNullOrEmpty(LHKIBIICEFP.GEPJEBLPAMB))
			{
				ICGIBJMKKJL.JDBICMFCDPD("[DarKovGuide] hud_hide overridden by hide_ui flow=" + MOFINOEMDNB + $" page={LHKIBIICEFP.BJHIGAPDGBP}(hide_ui=1 已隐藏全部战斗 HUD,点名隐藏列被覆盖)");
			}
			MMPPIFAFIOM.GEPJEBLPAMB(JLJOHKJLELI.IPNHALNLBLO);
		}
		else
		{
			LECJFHMHIPM[] array2 = JFEPGIPEDBF(LHKIBIICEFP.GEPJEBLPAMB, NLMBIBJFFPJ, MOFINOEMDNB, "hud_hide", HHFNBNJIJJB, ref JDJIODCJCFL);
			if (array2 != null)
			{
				MMPPIFAFIOM.GEPJEBLPAMB(array2);
			}
		}
	}

	private static bool AJJJOGJPGII(GDNBCLFFKIK LHKIBIICEFP, int NLMBIBJFFPJ, string MOFINOEMDNB, DNNIMHLCOMN MMPPIFAFIOM, bool GFFFGHLMNPN, float KNKILHBPHCK, ADHEICPFDLI HHFNBNJIJJB, ref bool JDJIODCJCFL)
	{
		HBGFPAJPLBA(LHKIBIICEFP, out var EFAOABPGIJN, out var BAIMPKFCIGM, out var FCLKOPMCDAO);
		if (string.IsNullOrEmpty(EFAOABPGIJN))
		{
			if (!string.IsNullOrEmpty(LHKIBIICEFP.PDJMDMHCPIL))
			{
				MMPPIFAFIOM.MIPIOAMACEN(LHKIBIICEFP.PDJMDMHCPIL);
				IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Guide);
			}
			return false;
		}
		int BFJLIJLCNDM = 0;
		Vector2 MKEMAJFGGCH = Vector2.zero;
		if (!string.IsNullOrEmpty(LHKIBIICEFP.JINKPGKGOIF))
		{
			KACJJMEDIPD(LHKIBIICEFP.JINKPGKGOIF, NLMBIBJFFPJ, MOFINOEMDNB, HHFNBNJIJJB, ref JDJIODCJCFL, out BFJLIJLCNDM, out MKEMAJFGGCH);
		}
		NMGHKCGJHOH nMGHKCGJHOH = NKIJCLOBHBG.ODABMLGKIBL(EFAOABPGIJN, FCLKOPMCDAO, LHKIBIICEFP.FJFJHNBDGDA, LHKIBIICEFP.FOBAMNDJMAL, BFJLIJLCNDM, MKEMAJFGGCH);
		if (!string.IsNullOrEmpty(BAIMPKFCIGM))
		{
			nMGHKCGJHOH.HKKIENAFIBO(BAIMPKFCIGM);
		}
		if (GFFFGHLMNPN)
		{
			nMGHKCGJHOH.HJIBMAFFAFP(KNKILHBPHCK);
		}
		if (LHKIBIICEFP.ENOKIPILAGG > 0.0)
		{
			nMGHKCGJHOH.CFOPGNLDDMM((float)LHKIBIICEFP.ENOKIPILAGG);
		}
		else if (LHKIBIICEFP.ENOKIPILAGG < 0.0)
		{
			HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "text_seconds", "文本停留秒数是负数。填 0 表示随本步收,或填一个正数秒数。");
			JDJIODCJCFL = false;
		}
		if (!string.IsNullOrEmpty(LHKIBIICEFP.PDJMDMHCPIL))
		{
			MMPPIFAFIOM.DINJOHCOCHJ("Text", LHKIBIICEFP.PDJMDMHCPIL, nMGHKCGJHOH);
		}
		else
		{
			MMPPIFAFIOM.ECHOFNDHKJL("Text", nMGHKCGJHOH);
		}
		return true;
	}

	private static bool HALDIFIKFOB(GDNBCLFFKIK LHKIBIICEFP, int NLMBIBJFFPJ, string MOFINOEMDNB, DNNIMHLCOMN MMPPIFAFIOM, ADHEICPFDLI HHFNBNJIJJB, ref bool JDJIODCJCFL)
	{
		bool flag = !string.IsNullOrEmpty(LHKIBIICEFP.BNCPPBLJPDE);
		bool flag2 = !string.IsNullOrEmpty(LHKIBIICEFP.OODCGAFFCGG);
		if (!flag && !flag2)
		{
			return false;
		}
		if (flag & flag2)
		{
			HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "camera_target", "focus_point 与 camera_target 同时填了,两列二选一:坐标运镜用 focus_point,玩家/实体/还原用 camera_target。");
			JDJIODCJCFL = false;
			return false;
		}
		if (flag)
		{
			float[] array = new float[4];
			if (!MBPLIOPEJOC(LHKIBIICEFP.BNCPPBLJPDE, array))
			{
				PHKKLFIEIBD(HHFNBNJIJJB, MOFINOEMDNB, NLMBIBJFFPJ, "focus_point", LHKIBIICEFP.BNCPPBLJPDE, "x,y,z,时长(坐标×100、时长×1000)", ref JDJIODCJCFL);
				return false;
			}
			MMPPIFAFIOM.LGCJKDGOOIP("CameraFocus", NKIJCLOBHBG.NFKDCJBKGPI(new Vector3(array[0], array[1], array[2]) / 100f, array[3] / 1000f));
			return true;
		}
		string[] array2 = LHKIBIICEFP.OODCGAFFCGG.Split(',');
		if (array2.Length != 2 || !ICJANPIPHMB(array2[1], out var PLDNADKNAIA) || PLDNADKNAIA < 0f)
		{
			PHKKLFIEIBD(HHFNBNJIJJB, MOFINOEMDNB, NLMBIBJFFPJ, "camera_target", LHKIBIICEFP.OODCGAFFCGG, "player,毫秒 / restore,毫秒 / 实体id,毫秒", ref JDJIODCJCFL);
			return false;
		}
		float num = PLDNADKNAIA / 1000f;
		string text = array2[0].Trim();
		if (string.Equals(text, "player", StringComparison.OrdinalIgnoreCase))
		{
			MMPPIFAFIOM.LGCJKDGOOIP("CameraFocus", NKIJCLOBHBG.MGOKEDIJEHN(num));
			return true;
		}
		if (string.Equals(text, "restore", StringComparison.OrdinalIgnoreCase))
		{
			MMPPIFAFIOM.LGCJKDGOOIP("CameraRestore", NKIJCLOBHBG.BBHKDGHOMAO(num));
			return false;
		}
		if (uint.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) && result != 0)
		{
			MMPPIFAFIOM.LGCJKDGOOIP("CameraFocus", NKIJCLOBHBG.FIPPICKELCH(result, num));
			return true;
		}
		PHKKLFIEIBD(HHFNBNJIJJB, MOFINOEMDNB, NLMBIBJFFPJ, "camera_target", LHKIBIICEFP.OODCGAFFCGG, "player,毫秒 / restore,毫秒 / 实体id,毫秒", ref JDJIODCJCFL);
		return false;
	}

	private static int JFCELAIMBFA(OONJNCHKKCN ACCGGGPIHAM, OONJNCHKKCN FMDHHEJLPML)
	{
		return ACCGGGPIHAM.BJHIGAPDGBP.CompareTo(FMDHHEJLPML.BJHIGAPDGBP);
	}

	private static void CJMFCAKPGOD(string IMBDBDFDNLH, List<uint> FCCLKAPJDNH, int NLMBIBJFFPJ, string MOFINOEMDNB, ADHEICPFDLI HHFNBNJIJJB, ref bool JDJIODCJCFL)
	{
		if (string.IsNullOrEmpty(IMBDBDFDNLH))
		{
			return;
		}
		string[] array = IMBDBDFDNLH.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].Trim();
			if (EBONFALDIIG(text))
			{
				int num = text.IndexOf(':');
				if (!uint.TryParse((num >= 0) ? text.Substring(num + 1).Trim() : string.Empty, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) || result == 0)
				{
					HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "hud_show", "提示光圈要点名交互物:填 InteractDotRing:交互物离线编号(关卡配置里的 instanceId),多个就在本列重复写。当前填的是「" + text + "」,取不到编号。");
					JDJIODCJCFL = false;
				}
				else if (!FCCLKAPJDNH.Contains(result))
				{
					FCCLKAPJDNH.Add(result);
				}
			}
		}
	}

	private static bool FBPNJCIHGPB(GDNBCLFFKIK LHKIBIICEFP, int NLMBIBJFFPJ, string MOFINOEMDNB, ADHEICPFDLI HHFNBNJIJJB, ref bool JDJIODCJCFL, out string CONEILLICCH, out string JCECOLIPJCB)
	{
		CONEILLICCH = null;
		JCECOLIPJCB = null;
		string text = LHKIBIICEFP.DLMGKJEOPEP;
		if (string.IsNullOrEmpty(text))
		{
			HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "click_area_position", "拖拽类型(7)要填“起点路径,终点路径”两段,现在是空的。两段都是相对全局界面根的节点名链。");
			JDJIODCJCFL = false;
			return false;
		}
		string[] array = text.Split(',');
		if (array.Length < 2)
		{
			PHKKLFIEIBD(HHFNBNJIJJB, MOFINOEMDNB, NLMBIBJFFPJ, "click_area_position", text, "起点路径,终点路径(逗号分两段)", ref JDJIODCJCFL);
			return false;
		}
		if (array.Length > 2)
		{
			ICGIBJMKKJL.JDBICMFCDPD("[DarKovGuide] drag effect segment ignored flow=" + MOFINOEMDNB + $" page={LHKIBIICEFP.BJHIGAPDGBP}(第三段是老引导的拖拽特效配置,本批忽略)");
		}
		string text2 = array[0].Trim();
		string text3 = array[1].Trim();
		if (text2.Length == 0 || text3.Length == 0)
		{
			PHKKLFIEIBD(HHFNBNJIJJB, MOFINOEMDNB, NLMBIBJFFPJ, "click_area_position", text, "起点路径,终点路径(两段都不许为空)", ref JDJIODCJCFL);
			return false;
		}
		if (BBHHAMPLDCH(text2) || BBHHAMPLDCH(text3))
		{
			HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "click_area_position", "拖拽的起点与终点必须是界面路径,hud:/anchor:/world:/screen: 形态转发不到真实节点。");
			JDJIODCJCFL = false;
			return false;
		}
		CONEILLICCH = text2;
		JCECOLIPJCB = text3;
		return true;
	}

	private static List<OONJNCHKKCN> OPBEFJCKNOP()
	{
		if (CGIHCKDJHNA == null)
		{
			return LKPKEOCIFAI.BJOGPNMMCBI.GetList();
		}
		return CGIHCKDJHNA.OCANKKCHICK();
	}

	private static void FILIKOEFBKJ(GDNBCLFFKIK LHKIBIICEFP, string FOKEDKHAPIF, bool GDJJEALEMAH, float MEGHCIFHLAM, int NLMBIBJFFPJ, string MOFINOEMDNB, DNNIMHLCOMN MMPPIFAFIOM, ADHEICPFDLI HHFNBNJIJJB, ref bool JDJIODCJCFL)
	{
		NCMMDHBHMBD eKKHGACDHMG = NCMMDHBHMBD.SkipStep;
		if (LHKIBIICEFP.EMANEIMOAOK == 1)
		{
			eKKHGACDHMG = NCMMDHBHMBD.EndFlow;
		}
		else if (LHKIBIICEFP.EMANEIMOAOK > 1)
		{
			HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "timeout_action", "超时处置 " + LHKIBIICEFP.EMANEIMOAOK + " 未定义。0=只跳过本步,1=整条收场。");
			JDJIODCJCFL = false;
		}
		if (LHKIBIICEFP.DKMNLKNMCJG < 0.0)
		{
			HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, NLMBIBJFFPJ, "step_timeout", "本步超时是负数。请填 0 表示用默认,或填一个正数秒数。");
			JDJIODCJCFL = false;
			return;
		}
		float num = (float)LHKIBIICEFP.DKMNLKNMCJG;
		if (num <= 0f && MEGHCIFHLAM > 0f)
		{
			num = MEGHCIFHLAM;
		}
		else if (((num <= 0f) & GDJJEALEMAH) && OPMJHGNNMAC(FOKEDKHAPIF))
		{
			num = 90f;
		}
		if (num > 0f)
		{
			MMPPIFAFIOM.EGGNJHAPOBA(num, eKKHGACDHMG);
		}
	}

	private static IFEIDCPPKLK AAPIHKKJMJH(LIGDLENKEBD NLNIODAMACF, string MOFINOEMDNB, ADHEICPFDLI HHFNBNJIJJB, ref bool JDJIODCJCFL)
	{
		if (NLNIODAMACF.HPJHGCMDJAB > 1)
		{
			HHFNBNJIJJB.KEOEILEBBKO("表格装配器", MOFINOEMDNB, -1, "kind", "组类型 " + NLNIODAMACF.HPJHGCMDJAB + " 未定义。0/空=教学,1=剧本(不自动接管、档位最多填 1、无跳过、逃生键不作用)。");
			JDJIODCJCFL = false;
			return IFEIDCPPKLK.AIKNNEHDGEG;
		}
		return IFEIDCPPKLK.BHEOKIBOMJF((NLNIODAMACF.HPJHGCMDJAB == 1) ? CNIHNGHGBGD.Script : CNIHNGHGBGD.Tutorial);
	}
}
