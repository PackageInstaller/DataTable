using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public sealed class HFHIMJHOMIA : NHAGLADGJAC
{
	private const string AFAAAMFPJIH = "$INPUT";

	private readonly List<PJCEIEGFODM> GLLLDDJLFHM = new List<PJCEIEGFODM>();

	private readonly List<MKFAADNDJKO> BDDEJDIFOFP = new List<MKFAADNDJKO>();

	private readonly List<PJCEIEGFODM> GMCIHHJEGKL = new List<PJCEIEGFODM>();

	private readonly List<int> KLDKJFCHMCD = new List<int>();

	private GFButton OPMPOFNDHOH;

	private RectTransform JEACBLLFPKN;

	private RectTransform MADKEHEJJIN;

	private InputField JDIAKDKLMDL;

	private Text JANPJNKLNHD;

	private GridLayoutGroup AFCNNBHAJKO;

	private bool DHLPMOJABOA;

	protected override void CBNHIAGIGNK()
	{
		JDIAKDKLMDL.onValueChanged.RemoveListener(JEPKLEJDKKO);
	}

	private void GKAKGENMOGH(MKFAADNDJKO IPGDKGJKDNO)
	{
		BDDEJDIFOFP.Add(IPGDKGJKDNO);
		GLLLDDJLFHM.Add(PJCEIEGFODM.CPHAJOBJLKL(OPMPOFNDHOH.gameObject, JEACBLLFPKN, IPGDKGJKDNO, HCILPMKOLJN, KCNIBKDOFAE));
	}

	private void HCILPMKOLJN(MKFAADNDJKO IPGDKGJKDNO)
	{
		string text = IPGDKGJKDNO.FIEBNBKOBBP ?? string.Empty;
		if (text.Contains("$INPUT"))
		{
			string text2 = IMGJCKONECM.MKKBGFEOMCK();
			if (string.IsNullOrEmpty(text2) && IPGDKGJKDNO.NGIPKCINNBP == null)
			{
				IMGJCKONECM.HDJFEHEIBIF("请输入GM命令参数！", arg2: false);
				return;
			}
			text = text.Replace("$INPUT", text2);
		}
		IMGJCKONECM.DGFCIHCNDKP(text);
	}

	private void JEPKLEJDKKO(string KPCLALOPPDC)
	{
		MGOHOKIHECP();
	}

	private void MGOHOKIHECP()
	{
		string text = OHPKHDJMEGA.BDOIKGFFFLP(JDIAKDKLMDL.text);
		if (text.Length == 0)
		{
			for (int i = 0; i < GLLLDDJLFHM.Count; i++)
			{
				GLLLDDJLFHM.get_Item(i).FPNPPHIPMGF(ECACABAAFDJ: true);
				GLLLDDJLFHM.get_Item(i).NHEEOCIMLBN(i);
			}
			JANPJNKLNHD.text = string.Empty;
			return;
		}
		KLDKJFCHMCD.Clear();
		OHPKHDJMEGA.ALODDBLOHII(BDDEJDIFOFP, text, int.MaxValue, DGGCGKPIAMP, CNMLGMJEBEC, KLDKJFCHMCD, out var KJINGCOFNIN);
		foreach (PJCEIEGFODM item in GLLLDDJLFHM)
		{
			item.FPNPPHIPMGF(ECACABAAFDJ: false);
		}
		for (int j = 0; j < KLDKJFCHMCD.Count; j++)
		{
			PJCEIEGFODM pJCEIEGFODM = GLLLDDJLFHM.get_Item(KLDKJFCHMCD.get_Item(j));
			pJCEIEGFODM.FPNPPHIPMGF(ECACABAAFDJ: true);
			pJCEIEGFODM.NHEEOCIMLBN(j);
		}
		JANPJNKLNHD.text = ((KJINGCOFNIN > 0) ? $"匹配 {KJINGCOFNIN} 条" : "没有匹配的指令");
	}

	private static uint DGGCGKPIAMP(MKFAADNDJKO IPGDKGJKDNO)
	{
		return IPGDKGJKDNO.BJHIGAPDGBP;
	}

	private void CKMBHHLEAGM()
	{
		if (LMPEDABGEMK.AMMPLFAJLPB)
		{
			foreach (HFHOINHBGLN item in FDOLLMJIFDA.FDGPIHIEPKD)
			{
				GKAKGENMOGH(new MKFAADNDJKO(0u, item.PAHHECFAHGK(), item.LLKENHOMIHL, item));
			}
		}
		LKPKEOCIFAI.AMEENMNMPGD.ForcePreLoadAll();
		foreach (MKFAADNDJKO item2 in from data in LKPKEOCIFAI.AMEENMNMPGD.GetList()
			orderby data.IHCHOJFOAAJ
			select new MKFAADNDJKO(data.IHCHOJFOAAJ, data.LOFOELMBDBM, data.CHLOOJCBMLD))
		{
			GKAKGENMOGH(item2);
		}
	}

	protected override void DNPIGGOHBAF()
	{
		LuaBindingNew componentInChildren = MEEDMDMIPFM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OPMPOFNDHOH = componentInChildren.GMBACJEEACH<GFButton>("mBtn_ButtonTemplete");
		JEACBLLFPKN = componentInChildren.GMBACJEEACH<RectTransform>("mScrollContent");
		JDIAKDKLMDL = componentInChildren.GMBACJEEACH<InputField>("mInput_CommandSearch");
		MADKEHEJJIN = componentInChildren.GMBACJEEACH<RectTransform>("mScrollContent_CmdRecent");
		JANPJNKLNHD = componentInChildren.GMBACJEEACH<Text>("mText_CommandHint");
		AFCNNBHAJKO = JEACBLLFPKN.GetComponent<GridLayoutGroup>();
	}

	private void MNEFFHGAMBO()
	{
		List<string> list = NIGAPDCMHBN.GFHGJMJPGJL();
		for (int i = 0; i < list.Count; i++)
		{
			MKFAADNDJKO mKFAADNDJKO = new MKFAADNDJKO(0u, list.get_Item(i), list.get_Item(i));
			if (i < GMCIHHJEGKL.Count)
			{
				GMCIHHJEGKL.get_Item(i).LMJEEKKJPBE(mKFAADNDJKO, HCILPMKOLJN, KCNIBKDOFAE);
			}
			else
			{
				GMCIHHJEGKL.Add(PJCEIEGFODM.CPHAJOBJLKL(OPMPOFNDHOH.gameObject, MADKEHEJJIN, mKFAADNDJKO, HCILPMKOLJN, KCNIBKDOFAE));
			}
		}
		for (int j = list.Count; j < GMCIHHJEGKL.Count; j++)
		{
			GMCIHHJEGKL.get_Item(j).FPNPPHIPMGF(ECACABAAFDJ: false);
		}
	}

	private void KCNIBKDOFAE(MKFAADNDJKO IPGDKGJKDNO)
	{
		string text = IPGDKGJKDNO.FIEBNBKOBBP ?? string.Empty;
		string text2 = IMGJCKONECM.MKKBGFEOMCK();
		if (text2.Length > 0)
		{
			text = text.Replace("$INPUT", text2);
		}
		COIELHJGFJF.CFNAOEAFCEB(text);
		IMGJCKONECM.HDJFEHEIBIF("已复制：" + text, arg2: true);
	}

	protected override void MHEEICBDOEE()
	{
		JDIAKDKLMDL.onValueChanged.RemoveListener(JEPKLEJDKKO);
		foreach (PJCEIEGFODM item in GLLLDDJLFHM)
		{
			item.GCOIBHGFMOC();
		}
		foreach (PJCEIEGFODM item2 in GMCIHHJEGKL)
		{
			item2.GCOIBHGFMOC();
		}
		GLLLDDJLFHM.Clear();
		BDDEJDIFOFP.Clear();
		GMCIHHJEGKL.Clear();
		DHLPMOJABOA = false;
	}

	protected override void OHFINPJHGHO()
	{
		if (AFCNNBHAJKO != null)
		{
			AFCNNBHAJKO.cellSize = NIGAPDCMHBN.NDFNBFGNHFF;
		}
		if (!DHLPMOJABOA)
		{
			CKMBHHLEAGM();
			DHLPMOJABOA = true;
		}
		JDIAKDKLMDL.onValueChanged.AddListener(JEPKLEJDKKO);
		JDIAKDKLMDL.SetTextWithoutNotify(string.Empty);
		MGOHOKIHECP();
		MNEFFHGAMBO();
		KFKPPLBNHGN();
	}

	private static string CNMLGMJEBEC(MKFAADNDJKO IPGDKGJKDNO)
	{
		return IPGDKGJKDNO.AJNEJGFMAND;
	}

	public override void AICMOAGMDPG()
	{
		KFKPPLBNHGN();
		MNEFFHGAMBO();
		MGOHOKIHECP();
	}

	private void KFKPPLBNHGN()
	{
		foreach (PJCEIEGFODM item in GLLLDDJLFHM)
		{
			item.FJIIPFOOBHM();
		}
	}
}
