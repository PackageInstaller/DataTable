using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Lobby.World;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EDODHNGHJBN : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public List<OJCKAPJJMJO> BFOFIAPBMME = new List<OJCKAPJJMJO>();

	private List<IPCNDHACCMC> LFFPAELOAJE = new List<IPCNDHACCMC>();

	private AJKNCHEJGEA GIBDAGEPGCL;

	private bool AGMMACCKCEI = true;

	private List<RectTransform> AHODIDPBHCG = new List<RectTransform>();

	private LuaBindingNew EBPOFLJGDIC;

	private Component LDIMAGLOLCN;

	private Text AEAEMNGPIFA;

	private Text ALECGJNLLNK;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Button CLGCPGOHAND;

	private Button NMLEDDFACCG;

	private RectTransform INDJIGPILHB;

	private ScrollListChild FAALMOIFKAC;

	private SmoothMask JIOGBBNINNP;

	private RectTransform BPHFDKHMCAP;

	private RectTransform OLOGEPBAGOD;

	private RectTransform CAHDMLJAEHJ;

	private RectTransform BDCIECAKPMC;

	private RectTransform EKOIKEELOBI;

	private RectTransform GIIIKMAEINM;

	private RectTransform LFMIPCAGLKE;

	public EDODHNGHJBN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	[CompilerGenerated]
	private void HLGGNOJEFFH()
	{
		AGMMACCKCEI = true;
	}

	private void BKLNOBHICGJ()
	{
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(MDOKDHOMPNJ).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(CLGCPGOHAND).onClick = IEIJMLEOECL;
		MHCKECCEIAH.DCCGIKDBLPO(NMLEDDFACCG).onClick = POHAOLHHBGC;
		MLMKNPCIAIB(41307u, JOACFLLIMAN);
		MLMKNPCIAIB(41306u, JDOCBLCNHHN);
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Component>("mText_Text");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		CLGCPGOHAND = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Detail");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReceive");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		JIOGBBNINNP = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_GrpBar");
		BPHFDKHMCAP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgDot");
		OLOGEPBAGOD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnReceive");
		CAHDMLJAEHJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RewardDot1");
		BDCIECAKPMC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RewardDot2");
		EKOIKEELOBI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RewardDot3");
		GIIIKMAEINM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RewardDot4");
		LFMIPCAGLKE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RewardDot5");
	}

	[CompilerGenerated]
	private void POBDFMFJFKI(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void JOACFLLIMAN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		GIBDAGEPGCL?.OFCHJEBIIKP();
		GIBDAGEPGCL = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object BPNAMLNEDMJ) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Not a type handle*/;
		});
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BKLNOBHICGJ();
		MPCNKJNKGOL();
		OCNNJDAGFNM();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBOONDNMPED<JBMPEAODOLC>();
	}

	[CompilerGenerated]
	private void GAOIOCCGIDM(object BPNAMLNEDMJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	[CompilerGenerated]
	private void FILAANCANOE(int JENJHNLHGFO)
	{
		PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(() =>
		{
			AGMMACCKCEI = true;
		});
		Singleton<KOOODOBOGBA>.Instance.FFDLOOPMLEG(hEOHPEAKKPJ);
	}

	private void IEIJMLEOECL(GameObject PJIBLJBPEAO)
	{
		_ = null;
		/*Error near IL_0001: Invalid branch target*/;
	}

	protected override bool HCDKEKMLENA()
	{
		return AGMMACCKCEI;
	}

	private void JDOCBLCNHHN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void POHAOLHHBGC(GameObject PJIBLJBPEAO)
	{
		AGMMACCKCEI = false;
		Singleton<BNBBMLJDNKF>.Instance.KHBCIGLABGJ((int JENJHNLHGFO) =>
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(() =>
			{
				AGMMACCKCEI = true;
			});
			Singleton<KOOODOBOGBA>.Instance.FFDLOOPMLEG(hEOHPEAKKPJ);
		});
	}

	public GDANBLNFMNO DGDGFEGHLPG(OJCKAPJJMJO ILIEJECHCID)
	{
		GDANBLNFMNO gDANBLNFMNO = GDANBLNFMNO.NotComplete;
		if (Singleton<BNBBMLJDNKF>.Instance.DDBFNFMKLKJ < ILIEJECHCID.KDJGOMNJJDG)
		{
			return GDANBLNFMNO.NotComplete;
		}
		if (Singleton<BNBBMLJDNKF>.Instance.GAPLGCECFMK(ILIEJECHCID.BJHIGAPDGBP))
		{
			return GDANBLNFMNO.Received;
		}
		return GDANBLNFMNO.CanReceive;
	}

	[CompilerGenerated]
	private void FJDMJMIFAIA(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void FKKHFNPNKLA(IPCNDHACCMC CHLOOJCBMLD)
	{
	}

	private void BGLBOEBEJMO()
	{
		string arg = NJLJGIPKOMP.DPNHHMCGAOC(NJLJGIPKOMP.PHBHBGLDNPB(LKPKEOCIFAI.NMFNAFAPICH.GetDataById(24L, ignoreEmpty: true)));
		AEAEMNGPIFA.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(108153), arg);
	}

	private void OCNNJDAGFNM()
	{
		AHODIDPBHCG.Clear();
		AHODIDPBHCG.Add(CAHDMLJAEHJ);
		AHODIDPBHCG.Add(BDCIECAKPMC);
		AHODIDPBHCG.Add(EKOIKEELOBI);
		AHODIDPBHCG.Add(GIIIKMAEINM);
		AHODIDPBHCG.Add(LFMIPCAGLKE);
		ALECGJNLLNK.text = $"<color=#f26c1c>{Singleton<BNBBMLJDNKF>.Instance.DDBFNFMKLKJ}</color>/{LKPKEOCIFAI.IHMIGPPBMCB.HFNCDDAMLPF}";
		float fillAmount = 0f;
		if (LKPKEOCIFAI.IHMIGPPBMCB.HFNCDDAMLPF != 0)
		{
			fillAmount = (float)Singleton<BNBBMLJDNKF>.Instance.DDBFNFMKLKJ * 1f / (float)LKPKEOCIFAI.IHMIGPPBMCB.HFNCDDAMLPF;
		}
		JIOGBBNINNP.FillAmount = fillAmount;
		float num = JIOGBBNINNP.rectTransform.rect.width * JIOGBBNINNP.FillAmount;
		float num2 = 3f;
		BPHFDKHMCAP.anchoredPosition = new Vector2(num - num2, 0f);
		BPHFDKHMCAP.KJKHOEOBEPE(Singleton<BNBBMLJDNKF>.Instance.DDBFNFMKLKJ != 0 && Singleton<BNBBMLJDNKF>.Instance.DDBFNFMKLKJ < LKPKEOCIFAI.IHMIGPPBMCB.HFNCDDAMLPF);
		BGLBOEBEJMO();
		bool jLDANEKNAAH = false;
		for (int i = 0; i < BFOFIAPBMME.Count; i++)
		{
			IPCNDHACCMC iPCNDHACCMC = null;
			if (LFFPAELOAJE.Count > i)
			{
				iPCNDHACCMC = LFFPAELOAJE.get_Item(i);
			}
			else
			{
				iPCNDHACCMC = new IPCNDHACCMC(FAALMOIFKAC.GHHMGPGKEBD());
				LFFPAELOAJE.Add(iPCNDHACCMC);
			}
			iPCNDHACCMC.PKBKGFGNFBL(BFOFIAPBMME.get_Item(i), FKKHFNPNKLA);
			if (DGDGFEGHLPG(BFOFIAPBMME.get_Item(i)) == GDANBLNFMNO.CanReceive)
			{
				jLDANEKNAAH = true;
			}
			bool jLDANEKNAAH2 = DGDGFEGHLPG(BFOFIAPBMME.get_Item(i)) == GDANBLNFMNO.CanReceive || DGDGFEGHLPG(BFOFIAPBMME.get_Item(i)) == GDANBLNFMNO.Received;
			if (AHODIDPBHCG.Count > i)
			{
				AHODIDPBHCG.get_Item(i).KJKHOEOBEPE(jLDANEKNAAH2);
			}
		}
		NMLEDDFACCG.KJKHOEOBEPE(jLDANEKNAAH);
		OLOGEPBAGOD.KJKHOEOBEPE(jLDANEKNAAH);
	}

	private void KCPNHEOEHBD()
	{
		BFOFIAPBMME.Sort((OJCKAPJJMJO x, OJCKAPJJMJO y) =>
		{
			int num = Singleton<BNBBMLJDNKF>.Instance.GAPLGCECFMK(x.BJHIGAPDGBP).CompareTo(Singleton<BNBBMLJDNKF>.Instance.GAPLGCECFMK(y.BJHIGAPDGBP));
			return (num != 0) ? num : x.BJHIGAPDGBP.CompareTo(y.BJHIGAPDGBP);
		});
	}

	private void MJKGNKHGHOI()
	{
		KCPNHEOEHBD();
		ALECGJNLLNK.text = $"<color=#f26c1c>{Singleton<BNBBMLJDNKF>.Instance.DDBFNFMKLKJ}</color>/{LKPKEOCIFAI.IHMIGPPBMCB.HFNCDDAMLPF}";
		float fillAmount = 0f;
		if (LKPKEOCIFAI.IHMIGPPBMCB.HFNCDDAMLPF != 0)
		{
			fillAmount = (float)Singleton<BNBBMLJDNKF>.Instance.DDBFNFMKLKJ * 1f / (float)LKPKEOCIFAI.IHMIGPPBMCB.HFNCDDAMLPF;
		}
		JIOGBBNINNP.FillAmount = fillAmount;
		BGLBOEBEJMO();
		bool jLDANEKNAAH = false;
		for (int i = 0; i < BFOFIAPBMME.Count; i++)
		{
			IPCNDHACCMC iPCNDHACCMC = null;
			if (LFFPAELOAJE.Count > i)
			{
				iPCNDHACCMC = LFFPAELOAJE.get_Item(i);
			}
			else
			{
				iPCNDHACCMC = new IPCNDHACCMC(FAALMOIFKAC.GHHMGPGKEBD());
				LFFPAELOAJE.Add(iPCNDHACCMC);
			}
			iPCNDHACCMC.PKBKGFGNFBL(BFOFIAPBMME.get_Item(i), FKKHFNPNKLA);
			if (DGDGFEGHLPG(BFOFIAPBMME.get_Item(i)) == GDANBLNFMNO.CanReceive)
			{
				jLDANEKNAAH = true;
			}
			bool jLDANEKNAAH2 = DGDGFEGHLPG(BFOFIAPBMME.get_Item(i)) == GDANBLNFMNO.CanReceive || DGDGFEGHLPG(BFOFIAPBMME.get_Item(i)) == GDANBLNFMNO.Received;
			if (AHODIDPBHCG.Count > i)
			{
				AHODIDPBHCG.get_Item(i).KJKHOEOBEPE(jLDANEKNAAH2);
			}
		}
		NMLEDDFACCG.KJKHOEOBEPE(jLDANEKNAAH);
		OLOGEPBAGOD.KJKHOEOBEPE(jLDANEKNAAH);
	}

	private void MPCNKJNKGOL()
	{
		BFOFIAPBMME.Clear();
		foreach (OJCKAPJJMJO item in LKPKEOCIFAI.NICFBNOONBK.GetList())
		{
			BFOFIAPBMME.Add(LKPKEOCIFAI.NICFBNOONBK.GetDataById(item.BJHIGAPDGBP));
		}
		KCPNHEOEHBD();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		foreach (IPCNDHACCMC item in LFFPAELOAJE)
		{
			item.MHEEICBDOEE();
		}
		LFFPAELOAJE.Clear();
		BFOFIAPBMME.Clear();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}
}
