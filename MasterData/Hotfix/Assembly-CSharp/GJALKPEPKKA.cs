using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GJALKPEPKKA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public struct ONBLCBBCPEF
	{
		public DECNAKOAMAE IAODALOHIHI;

		public uint LINMANFIKPA;

		public uint ELKEANBLGFJ;
	}

	private DECNAKOAMAE ACMELIIHHHB;

	private uint OLICBJOCLCC;

	private uint BFGJCENKOEE;

	private float JAPJANMBPBK = 0.3f;

	private AJKNCHEJGEA LHOHBODNCDL;

	private bool DJGDEDBABLJ;

	private bool JKNIHHJADHA;

	private uint IMDGAADHMEO;

	private List<uint> MKEBLHOHNND = new List<uint>();

	private List<PBLLDDPJBOL> IOOMKFHKBBA = new List<PBLLDDPJBOL>();

	private List<IBDLKBOEKOK> HKDKIDHOBFH = new List<IBDLKBOEKOK>();

	private List<KFEBKNPCMMG> MNOAHCLKHFN = new List<KFEBKNPCMMG>();

	private Dictionary<uint, KFEBKNPCMMG> LFPJLNGAIBC = new Dictionary<uint, KFEBKNPCMMG>();

	private Queue<Tuple<uint, int>> EEEKIMHMAHB = new Queue<Tuple<uint, int>>();

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild KFPHODBJGMN;

	private GFButton MMOAIAOANNK;

	private ScrollListChild FAALMOIFKAC;

	private Button NLCAGIHDEDF;

	private Button NLHEFBAELJH;

	private ScrollListChild LAHJBBGMINK;

	private Text GAPBBEOBNKF;

	private Text BFJFLDAMIPC;

	private SmoothMask JIOGBBNINNP;

	private Text HOCBFALEKIO;

	private AutoScrollFade DGCBHFJCAIB;

	private RectTransform LBGMPBKGKBO;

	private Button MHEFLNCCLNO;

	private RectTransform BANMAPIFICH;

	private void EAIELJDFLDI()
	{
		NLHEFBAELJH.HNHNMLLJGOI(ELNDJNFKFON);
		MMOAIAOANNK.HNHNMLLJGOI(CCMDDHGIOIF);
		NLCAGIHDEDF.HNHNMLLJGOI(MBNAJINPMNC);
		MHEFLNCCLNO.HNHNMLLJGOI(OCGCEDMNPNB);
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		KEGFGNCGFKM();
		DGCBHFJCAIB.JIIOAIEHLDE();
	}

	[CompilerGenerated]
	private void GKMFOOPFCGO(object BPHHALPPCME)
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

	private void GBAIFKLNJBL(IBDLKBOEKOK OIAPNLFMIFI)
	{
		if (JKNIHHJADHA)
		{
			return;
		}
		JKNIHHJADHA = true;
		Singleton<IKLGPGLPCHM>.Instance.CFDHHOLAGDG(OIAPNLFMIFI.FPFOLIDNJCA, OIAPNLFMIFI.HBEHFGPMAON);
		Singleton<MessageSystemEx>.Instance.SendMessage(FAHAJLEKHAM.OnFunctionLevelUp, null, null);
		if (LFPJLNGAIBC.TryGetValue(OIAPNLFMIFI.FPFOLIDNJCA, out var value))
		{
			value.CEOEIJCBNPE(OIAPNLFMIFI.HBEHFGPMAON);
		}
		NBGFAFICHPM nBGFAFICHPM = Singleton<IKLGPGLPCHM>.Instance.KOFIMAGJNLG(OIAPNLFMIFI.FPFOLIDNJCA, OIAPNLFMIFI.HBEHFGPMAON);
		uint item = Singleton<IKLGPGLPCHM>.Instance.JNBAFCLLJKI(OIAPNLFMIFI.FPFOLIDNJCA, OIAPNLFMIFI.HBEHFGPMAON);
		EEEKIMHMAHB.Enqueue(Tuple.Create(nBGFAFICHPM.HOPNIEACGGL, (int)item));
		if (GHHAOLPNAED())
		{
			NNNAJEOAPKG();
			KEGFGNCGFKM();
			DGCBHFJCAIB.JIIOAIEHLDE();
			JKNIHHJADHA = false;
			if (MKEBLHOHNND.Count == 0)
			{
				OBBAHOMKLNP();
			}
			return;
		}
		LHOHBODNCDL = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(JAPJANMBPBK, (object BPHHALPPCME) =>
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
		});
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void NIKKIFOKLAP()
	{
		uint num = Singleton<IKLGPGLPCHM>.Instance.GHAALJEGJLP + Singleton<CCIBFPNNJGO>.Instance.IBAIEGLONHO;
		(uint, uint) tuple = Singleton<IKLGPGLPCHM>.Instance.ABHBOKNCFLA(ACMELIIHHHB.IHCHOJFOAAJ, num, out var JJDBINEHHEK);
		GAPBBEOBNKF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(660048), JJDBINEHHEK);
		BFJFLDAMIPC.text = $"{num}/{tuple.Item2}";
		JIOGBBNINNP.FillAmount = (float)(num - tuple.Item1) / (float)(tuple.Item2 - tuple.Item1);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		EAIELJDFLDI();
		CCEEBGDMMBF();
		OHFOLBAEIIP();
		BANMAPIFICH.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override float GOHGCLHMAKJ()
	{
		return 0.01f;
	}

	private void ELNDJNFKFON(GameObject PJIBLJBPEAO)
	{
		DLPLGNHPJKE.JLJLBADHDBO(HOMJKCMHFCE.OEFJKLGKDEC(660102), "CombatExitTip", () =>
		{
			DLPLGNHPJKE.BLLBNFNCDLH();
		});
	}

	private bool GHHAOLPNAED()
	{
		IMDGAADHMEO++;
		if (IMDGAADHMEO <= BFGJCENKOEE)
		{
			NEKBCONKJAN nEKBCONKJAN = Singleton<IKLGPGLPCHM>.Instance.DLMKOKFAPLC(ACMELIIHHHB.IHCHOJFOAAJ, IMDGAADHMEO);
			if (nEKBCONKJAN != null && nEKBCONKJAN.JMDKKAMADDJ)
			{
				return true;
			}
		}
		return false;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		foreach (IBDLKBOEKOK item in HKDKIDHOBFH)
		{
			item.MHEEICBDOEE();
		}
		HKDKIDHOBFH.Clear();
		foreach (KFEBKNPCMMG item2 in MNOAHCLKHFN)
		{
			item2.MHEEICBDOEE();
		}
		MNOAHCLKHFN.Clear();
		LFPJLNGAIBC.Clear();
		if (LHOHBODNCDL != null)
		{
			LHOHBODNCDL.OFCHJEBIIKP();
			LHOHBODNCDL = null;
		}
		DLPLGNHPJKE.DGCOGCFCDML();
		while (EEEKIMHMAHB.Count > 0)
		{
			Tuple<uint, int> tuple = EEEKIMHMAHB.Dequeue();
			PDOCNHDPILG.LJENALOMADP(tuple.Item1, tuple.Item2);
		}
	}

	private void NNNAJEOAPKG()
	{
		List<(uint, PBLLDDPJBOL)> list = DLPLGNHPJKE.AMBFKBBFODB();
		MKEBLHOHNND.Clear();
		IOOMKFHKBBA.Clear();
		foreach (var item in list)
		{
			MKEBLHOHNND.Add(item.Item1);
			IOOMKFHKBBA.Add(item.Item2);
		}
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

	[CompilerGenerated]
	private void KFBLMFLMMLB()
	{
		Singleton<IKLGPGLPCHM>.Instance.OPJPBAAOJMK(ACMELIIHHHB.IHCHOJFOAAJ, (int JDDALMNFPKL) =>
		{
			if (JDDALMNFPKL == -1000001)
			{
				NNNAJEOAPKG();
				KEGFGNCGFKM();
				DGCBHFJCAIB.JIIOAIEHLDE();
			}
		});
	}

	private void MBNAJINPMNC(GameObject PJIBLJBPEAO)
	{
		if (!DJGDEDBABLJ)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(660110));
			return;
		}
		DLPLGNHPJKE.JLJLBADHDBO(HOMJKCMHFCE.OEFJKLGKDEC(660049), "ChessRefreshFunctionTip", () =>
		{
			Singleton<IKLGPGLPCHM>.Instance.OPJPBAAOJMK(ACMELIIHHHB.IHCHOJFOAAJ, (int JDDALMNFPKL) =>
			{
				if (JDDALMNFPKL == -1000001)
				{
					NNNAJEOAPKG();
					KEGFGNCGFKM();
					DGCBHFJCAIB.JIIOAIEHLDE();
				}
			});
		});
	}

	private void CBODFPHILIG(KFEBKNPCMMG OIAPNLFMIFI)
	{
		OOGJAIHBLPG.CAODEIDDDED cAODEIDDDED = new OOGJAIHBLPG.CAODEIDDDED
		{
			JBNLGMDCFFI = ACMELIIHHHB.IHCHOJFOAAJ,
			GLMHFKJLMDP = OIAPNLFMIFI.FPFOLIDNJCA
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChessFunctionInfoDialog, cAODEIDDDED);
	}

	[CompilerGenerated]
	private void FAABAJNMNEI(int JDDALMNFPKL)
	{
		if (JDDALMNFPKL == -1000001)
		{
			NNNAJEOAPKG();
			KEGFGNCGFKM();
			DGCBHFJCAIB.JIIOAIEHLDE();
		}
	}

	private void OHFOLBAEIIP()
	{
		KFPHODBJGMN.PNIJEOPHBEE();
		LHLOIAGEOLL lHLOIAGEOLL = Singleton<IKLGPGLPCHM>.Instance.MDNLDCOGPDD;
		if (lHLOIAGEOLL == null)
		{
			Debug.LogError("房间信息错误，检查");
			return;
		}
		if (ACMELIIHHHB.LLOHBGOPOMH == 0)
		{
			LBGMPBKGKBO.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		LBGMPBKGKBO.KJKHOEOBEPE(JLDANEKNAAH: true);
		for (int i = 0; i < IKLGPGLPCHM.MIOBMOBOHHL; i++)
		{
			DCFOAJDCEBF dCFOAJDCEBF = new DCFOAJDCEBF(KFPHODBJGMN.JBJILGPFMHJ());
			if (i >= lHLOIAGEOLL.BJJKNIFBDJK.Count)
			{
				dCFOAJDCEBF.NBOILJEKBNC();
			}
			else
			{
				dCFOAJDCEBF.PKBKGFGNFBL(lHLOIAGEOLL.BJJKNIFBDJK[i], MJNNEELLBIL);
			}
		}
	}

	public GJALKPEPKKA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		ONBLCBBCPEF oNBLCBBCPEF = (ONBLCBBCPEF)BLBAOLKJKLI.CEGOMBCLFEM;
		ACMELIIHHHB = oNBLCBBCPEF.IAODALOHIHI;
		OLICBJOCLCC = oNBLCBBCPEF.LINMANFIKPA;
		BFGJCENKOEE = oNBLCBBCPEF.ELKEANBLGFJ;
		IMDGAADHMEO = OLICBJOCLCC + 1;
		EEEKIMHMAHB.Clear();
		JKNIHHJADHA = false;
		NNNAJEOAPKG();
	}

	private void KEGFGNCGFKM()
	{
		foreach (IBDLKBOEKOK item in HKDKIDHOBFH)
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int i = 0; i < MKEBLHOHNND.Count; i++)
		{
			IBDLKBOEKOK iBDLKBOEKOK;
			if (i < HKDKIDHOBFH.Count)
			{
				iBDLKBOEKOK = HKDKIDHOBFH.get_Item(i);
			}
			else
			{
				iBDLKBOEKOK = new IBDLKBOEKOK(FAALMOIFKAC.GHHMGPGKEBD());
				HKDKIDHOBFH.Add(iBDLKBOEKOK);
			}
			iBDLKBOEKOK.AGHHMENBCAK(IDJOLHPECMD: true);
			iBDLKBOEKOK.PKBKGFGNFBL(MKEBLHOHNND.get_Item(i), IOOMKFHKBBA.get_Item(i), GBAIFKLNJBL);
		}
		uint num = Singleton<IKLGPGLPCHM>.Instance.CACHPIPBLBF();
		HOCBFALEKIO.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(660046), ACMELIIHHHB.LAAJIGEPMFG - num);
		DJGDEDBABLJ = ACMELIIHHHB.LAAJIGEPMFG - num != 0;
	}

	private void CCEEBGDMMBF()
	{
		LFPJLNGAIBC.Clear();
		foreach (KFEBKNPCMMG item in MNOAHCLKHFN)
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int i = 0; i < ACMELIIHHHB.AHIMLLJCLLP.Count; i++)
		{
			KFEBKNPCMMG kFEBKNPCMMG;
			if (i < MNOAHCLKHFN.Count)
			{
				kFEBKNPCMMG = MNOAHCLKHFN.get_Item(i);
			}
			else
			{
				kFEBKNPCMMG = new KFEBKNPCMMG(LAHJBBGMINK.GHHMGPGKEBD());
				MNOAHCLKHFN.Add(kFEBKNPCMMG);
			}
			kFEBKNPCMMG.PKBKGFGNFBL(ACMELIIHHHB.AHIMLLJCLLP[i], CBODFPHILIG);
			kFEBKNPCMMG.AGHHMENBCAK(IDJOLHPECMD: true);
			LFPJLNGAIBC.Add(ACMELIIHHHB.AHIMLLJCLLP[i], kFEBKNPCMMG);
		}
		NIKKIFOKLAP();
	}

	private void OCGCEDMNPNB(GameObject PJIBLJBPEAO)
	{
		//IL_0002: Expected F4, but got I4
		((float[])/*Error near IL_0002: Stack underflow*/)[/*Error near IL_0002: Stack underflow*/] = 6f;
		/*Error near IL_0002: Invalid branch target*/;
	}

	private void MJNNEELLBIL(int JFDBEBMJNEE, CEJMNIIBLGD OIAPNLFMIFI)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChessBlessInfoDialog);
	}

	protected override float JOAAKFCOFED()
	{
		return 0.01f;
	}

	private void CCMDDHGIOIF(GameObject PJIBLJBPEAO)
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KFPHODBJGMN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpBlessList");
		MMOAIAOANNK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Archives");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		NLCAGIHDEDF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnRefresh");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		LAHJBBGMINK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpAvatarList");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		BFJFLDAMIPC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ExpNum");
		JIOGBBNINNP = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_GrpBar");
		HOCBFALEKIO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Hint");
		DGCBHFJCAIB = EBPOFLJGDIC.GMBACJEEACH<AutoScrollFade>("mAutoScrollFade_Content");
		LBGMPBKGKBO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBless");
		MHEFLNCCLNO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnInfo");
		BANMAPIFICH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnBack");
	}
}
