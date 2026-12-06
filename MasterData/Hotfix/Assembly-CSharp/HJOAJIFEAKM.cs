using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HJOAJIFEAKM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class MPCNJAACAOF
	{
		public uint CNDOPKAALBE;

		public MPCNJAACAOF(uint GHKGFMEAKCM)
		{
			CNDOPKAALBE = GHKGFMEAKCM;
		}
	}

	[CompilerGenerated]
	private sealed class JJLBGNBMLEO
	{
		public Canvas canvas;

		public HJOAJIFEAKM _003C_003E4__this;

		public JJLBGNBMLEO()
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

		internal void GCEJKMIAHNJ()
		{
			_003C_003E4__this.BLHKGHIELEL.BNJCHEDMEAE(canvas.sortingOrder + 10);
		}
	}

	private uint GHKGFMEAKCM;

	private List<uint> DGENDJHBAOM = new List<uint>();

	private uint DKOMJJHFLFI;

	private IFPCAFJHDPN ICEEOKIEEPA;

	private PPFOGGEBJNC PBFNDMDPOBJ;

	private ComScreenItemV2GachaGun BLHKGHIELEL;

	private List<EOICOPLMKAL> CCIHMFCHFHP = new List<EOICOPLMKAL>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button HLBCLDBCECP;

	private Button EKLHLCICAGO;

	private SuperGridScrollerController JGEMGFBLDLH;

	private Text ALECGJNLLNK;

	private Button DFKHKPJCBEP;

	private RectTransform JHFDAJPAKPJ;

	private Text DCMBJCNLOPN;

	private ScrollListChild EIOLKJPFNDD;

	private RectTransform ABDALNLHEPI;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Cancel");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		JGEMGFBLDLH = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mList_Gun");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		DFKHKPJCBEP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BgClose");
		JHFDAJPAKPJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_UpSelectTip");
		DCMBJCNLOPN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Desc");
		EIOLKJPFNDD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpScreen");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
	}

	public HJOAJIFEAKM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void NHFEMGHNHNM()
	{
		DGENDJHBAOM.Clear();
		ALECGJNLLNK.text = "0/1";
		DGENDJHBAOM.AddRange(PBFNDMDPOBJ.KPLGEAHEPBG);
		JHFDAJPAKPJ.KJKHOEOBEPE(PBFNDMDPOBJ.PAPJDGEPNMB != 5);
		DCMBJCNLOPN.text = HOMJKCMHFCE.OEFJKLGKDEC((PBFNDMDPOBJ.PAPJDGEPNMB != 5) ? 440007 : 107097);
		DKOMJJHFLFI = 0u;
		IECBCGLGBGM iECBCGLGBGM = Singleton<HAICIEFCEOB>.Instance.EJPMLIBEKFI(GHKGFMEAKCM);
		if (iECBCGLGBGM != null)
		{
			DKOMJJHFLFI = iECBCGLGBGM.LCHBPNMACIJ;
			int num = (iECBCGLGBGM.FDDLILPKBME ? 1 : 0);
			ALECGJNLLNK.text = $"{num}/1";
		}
		JGEMGFBLDLH.FNDPOPNPFMI = IMEGMNLEKDE;
		JGEMGFBLDLH.PLPAJEHLGFB = IBKHNIKNMJB;
		GGNOHNOPOAE();
		GHIJHNBBEBK();
		IDPLBNHBINH();
		EBPOFLJGDIC.DHNDPMHPEJB(JGEMGFBLDLH.transform);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void IMEGMNLEKDE(LoopGridViewItem OIAPNLFMIFI)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0003: Stack underflow*/<< (int)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0009: Stack underflow*/>> (int)/*Error near IL_0009: Stack underflow*/;
		/*Error near IL_0009: Invalid branch target*/;
	}

	[CompilerGenerated]
	private int BNFJDDCKLCN(EOICOPLMKAL GLMFLEDLPEK)
	{
		if (GLMFLEDLPEK.OMPKIALFHKL != DKOMJJHFLFI)
		{
			return 1;
		}
		return 0;
	}

	private void IDPLBNHBINH()
	{
		List<EOICOPLMKAL> list = (List<EOICOPLMKAL>)BLHKGHIELEL.FNOOFEDENDP();
		CCIHMFCHFHP = list ?? new List<EOICOPLMKAL>();
		ICEEOKIEEPA = null;
		JGEMGFBLDLH.NDHGHLJMJKB = CCIHMFCHFHP.Count;
		JGEMGFBLDLH.OOBMAFNFHCM();
		JCNDOENKMAO();
		ABDALNLHEPI.KJKHOEOBEPE(CCIHMFCHFHP.Count == 0);
		JGEMGFBLDLH.KJKHOEOBEPE(CCIHMFCHFHP.Count > 0);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		DKOMJJHFLFI = 0u;
		if (ICEEOKIEEPA != null)
		{
			ICEEOKIEEPA.OCJHPGDFPFE(GFDABLKFBKG: false);
		}
		if (BLHKGHIELEL != null)
		{
			BLHKGHIELEL.ADAEDOPGKGA();
			BLHKGHIELEL.MHEEICBDOEE();
			BLHKGHIELEL = null;
		}
	}

	[CompilerGenerated]
	private void JMOJEECOLOK(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		}
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < CCIHMFCHFHP.Count && OIAPNLFMIFI.DMLAAAJAFLL is IFPCAFJHDPN iFPCAFJHDPN)
		{
			uint num = CCIHMFCHFHP.get_Item(JFDBEBMJNEE).OMPKIALFHKL;
			iFPCAFJHDPN.NEEABHNAAGI(num, NGDBENFKADG, PBFNDMDPOBJ.PAPJDGEPNMB == 5);
			if (num == DKOMJJHFLFI)
			{
				ICEEOKIEEPA = iFPCAFJHDPN;
			}
			iFPCAFJHDPN.OCJHPGDFPFE(num == DKOMJJHFLFI);
		}
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void ADKMKDNDAGE(GameObject PJIBLJBPEAO)
	{
		if (DKOMJJHFLFI == 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(440013));
			return;
		}
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(DKOMJJHFLFI);
		MessageBox.KMAIKLFCPGD(string.Format(HOMJKCMHFCE.OEFJKLGKDEC((PBFNDMDPOBJ.PAPJDGEPNMB == 5) ? 440059 : 440015), dataById.LOFOELMBDBM.EFBNCCHMFCE), (object BPHHALPPCME) =>
		{
			Singleton<HAICIEFCEOB>.Instance.PFABBAGJOOD(GHKGFMEAKCM, DKOMJJHFLFI, (int FBALCCPOKGO) =>
			{
				if (FBALCCPOKGO == -1000001)
				{
					Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
				}
			});
		});
	}

	private void JCNDOENKMAO()
	{
		for (int i = 0; i < CCIHMFCHFHP.Count; i++)
		{
			if (CCIHMFCHFHP.get_Item(i).OMPKIALFHKL == DKOMJJHFLFI)
			{
				JGEMGFBLDLH.CHMBEHKCGJE(i);
				break;
			}
		}
	}

	private void GGNOHNOPOAE()
	{
		CCIHMFCHFHP = new List<EOICOPLMKAL>();
		foreach (uint item in DGENDJHBAOM)
		{
			EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(item);
			if (eOICOPLMKAL == null)
			{
				eOICOPLMKAL = EOICOPLMKAL.PBCOECDDLNF(item, 0u, new List<uint>());
			}
			if (eOICOPLMKAL != null)
			{
				CCIHMFCHFHP.Add(eOICOPLMKAL);
			}
		}
		CCIHMFCHFHP = CCIHMFCHFHP.OrderBy((EOICOPLMKAL GLMFLEDLPEK) => (GLMFLEDLPEK.OMPKIALFHKL != DKOMJJHFLFI) ? 1 : 0).ToList();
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

	private void NGDBENFKADG(IFPCAFJHDPN OIAPNLFMIFI)
	{
		if (ICEEOKIEEPA != null)
		{
			ICEEOKIEEPA.OCJHPGDFPFE(GFDABLKFBKG: false);
		}
		if (DKOMJJHFLFI == OIAPNLFMIFI.BJHIGAPDGBP)
		{
			DKOMJJHFLFI = 0u;
			ICEEOKIEEPA = null;
		}
		else
		{
			DKOMJJHFLFI = OIAPNLFMIFI.BJHIGAPDGBP;
			ICEEOKIEEPA = OIAPNLFMIFI;
			OIAPNLFMIFI.OCJHPGDFPFE(GFDABLKFBKG: true);
		}
	}

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = ADKMKDNDAGE;
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(HLBCLDBCECP).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(DFKHKPJCBEP).onClick = PMFPKGHKKNI;
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void FEAEBOAGAFD()
	{
		IDPLBNHBINH();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	[CompilerGenerated]
	private void JKNEEOJBPFG(object BPHHALPPCME)
	{
		Singleton<HAICIEFCEOB>.Instance.PFABBAGJOOD(GHKGFMEAKCM, DKOMJJHFLFI, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			}
		});
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		MPCNJAACAOF mPCNJAACAOF = MMCIMBBDCPD.CEGOMBCLFEM as MPCNJAACAOF;
		GHKGFMEAKCM = mPCNJAACAOF.CNDOPKAALBE;
		PBFNDMDPOBJ = LKPKEOCIFAI.GJLHJFLIMKG.GetDataById(GHKGFMEAKCM);
		CABFAEFNFJI();
		EAIELJDFLDI();
		NHFEMGHNHNM();
	}

	private void GHIJHNBBEBK()
	{
		if (BLHKGHIELEL == null)
		{
			JJLBGNBMLEO CS_0024_003C_003E8__locals5 = new JJLBGNBMLEO();
			CS_0024_003C_003E8__locals5._003C_003E4__this = this;
			BLHKGHIELEL = Singleton<NNHAJKKJGGJ>.Instance.HOCMECHPDEF(EIOLKJPFNDD.gameObject, CCIHMFCHFHP, FEAEBOAGAFD, null, MJFOEKIIKNI: true);
			BLHKGHIELEL.EEPHCCGGNCD(DNKBNPIIJHJ: true);
			CS_0024_003C_003E8__locals5.canvas = EANLGNOHIBE.GetComponent<Canvas>();
			if (CS_0024_003C_003E8__locals5.canvas != null)
			{
				BLHKGHIELEL.KDGHHGAAEKE(HFAKLOGEFPC);
				BLHKGHIELEL.MJDAJBNFPFI(() =>
				{
					CS_0024_003C_003E8__locals5._003C_003E4__this.BLHKGHIELEL.BNJCHEDMEAE(CS_0024_003C_003E8__locals5.canvas.sortingOrder + 10);
				});
			}
		}
		else
		{
			BLHKGHIELEL.ELJBEGGFCNM(CCIHMFCHFHP);
		}
	}
}
