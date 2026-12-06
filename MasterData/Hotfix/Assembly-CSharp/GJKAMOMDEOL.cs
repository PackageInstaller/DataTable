using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GJKAMOMDEOL : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class DMMEBDGPHMI
	{
		public int loadVersion;

		public GJKAMOMDEOL _003C_003E4__this;

		public string commanderName;

		internal void EPJFMMHGGCP(string path, Object o, object u)
		{
			GameObject gameObject = o as GameObject;
			if (gameObject == null)
			{
				return;
			}
			if (loadVersion != _003C_003E4__this.MCOIMJFLNFJ)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
				return;
			}
			_003C_003E4__this.OHINFCCBHBP = gameObject;
			_003C_003E4__this.CLJBBAKNJCO = _003C_003E4__this.OHINFCCBHBP.GetComponent<GFSpineUI>();
			if (_003C_003E4__this.CLJBBAKNJCO != null)
			{
				_003C_003E4__this.CLJBBAKNJCO.DFGBMGNIAOB(NMBFAHLNFFF: true);
				_003C_003E4__this.CLJBBAKNJCO.PBEDHJLFBHF(commanderName);
				_003C_003E4__this.CLJBBAKNJCO.PADJHECFOCO("idle", EIJJJNEBLLN: true);
				_003C_003E4__this.CLJBBAKNJCO.GCOMOJDHOPL(IGFSpine.PPLAIOHHFIO.Left);
				_003C_003E4__this.DFCNNIKAOHI();
			}
			_003C_003E4__this.OHINFCCBHBP.transform.SetParent(_003C_003E4__this.IMMNKBPCEGH, worldPositionStays: false);
			_003C_003E4__this.OHINFCCBHBP.transform.localPosition = Vector3.zero;
		}

		internal void HCHNOMIMNGK(string path, Object o, object u)
		{
			GameObject gameObject = o as GameObject;
			if (gameObject == null)
			{
				return;
			}
			if (loadVersion != _003C_003E4__this.MCOIMJFLNFJ)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
				return;
			}
			_003C_003E4__this.PNGMAAKPIDH = gameObject;
			_003C_003E4__this.FLAPEOKDPHD = _003C_003E4__this.PNGMAAKPIDH.GetComponent<GFSpineUI>();
			if (_003C_003E4__this.FLAPEOKDPHD != null)
			{
				_003C_003E4__this.FLAPEOKDPHD.DFGBMGNIAOB(NMBFAHLNFFF: true);
				_003C_003E4__this.FLAPEOKDPHD.PBEDHJLFBHF(commanderName);
				_003C_003E4__this.FLAPEOKDPHD.PADJHECFOCO("idle", EIJJJNEBLLN: true);
				_003C_003E4__this.FLAPEOKDPHD.GCOMOJDHOPL(IGFSpine.PPLAIOHHFIO.Left);
				_003C_003E4__this.DFCNNIKAOHI();
			}
			_003C_003E4__this.PNGMAAKPIDH.transform.SetParent(_003C_003E4__this.CMCHDCOMLNC, worldPositionStays: false);
			_003C_003E4__this.PNGMAAKPIDH.transform.localPosition = Vector3.zero;
		}

		public DMMEBDGPHMI()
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
	}

	[CompilerGenerated]
	private sealed class DCMDBNIGBLD
	{
		public int loadVersion;

		public GJKAMOMDEOL _003C_003E4__this;

		public string spineName;

		internal void DHLIFDHAGHB(string path, Object o, object u)
		{
			GameObject gameObject = o as GameObject;
			if (gameObject == null)
			{
				return;
			}
			if (loadVersion != _003C_003E4__this.JBGBIAIBFGK)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
				return;
			}
			_003C_003E4__this.AHBENOHEPDN = gameObject;
			GFSpineUI component = _003C_003E4__this.AHBENOHEPDN.GetComponent<GFSpineUI>();
			if (component != null)
			{
				component.DFGBMGNIAOB(NMBFAHLNFFF: true);
				component.PBEDHJLFBHF(spineName);
				component.PADJHECFOCO("idle", EIJJJNEBLLN: true);
			}
			_003C_003E4__this.AHBENOHEPDN.transform.SetParent(_003C_003E4__this.LJJAKNJDLEI, worldPositionStays: false);
			_003C_003E4__this.AHBENOHEPDN.transform.localPosition = Vector3.zero;
		}

		internal void GOPGLIJLKND(string path, Object o, object u)
		{
			GameObject gameObject = o as GameObject;
			if (gameObject == null)
			{
				return;
			}
			if (loadVersion != _003C_003E4__this.JBGBIAIBFGK)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
				return;
			}
			_003C_003E4__this.CMGAFLCJEIO = gameObject;
			GFSpineUI component = _003C_003E4__this.CMGAFLCJEIO.GetComponent<GFSpineUI>();
			if (component != null)
			{
				component.DFGBMGNIAOB(NMBFAHLNFFF: true);
				component.PBEDHJLFBHF(spineName);
				component.PADJHECFOCO("idle", EIJJJNEBLLN: true);
			}
			_003C_003E4__this.CMGAFLCJEIO.transform.SetParent(_003C_003E4__this.OJAGBOKKAON, worldPositionStays: false);
			_003C_003E4__this.CMGAFLCJEIO.transform.localPosition = Vector3.zero;
			_003C_003E4__this.OHINFCCBHBP.KJKHOEOBEPE(JLDANEKNAAH: true);
		}

		public DCMDBNIGBLD()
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
	}

	private int MCOIMJFLNFJ;

	private int JBGBIAIBFGK;

	private uint FPFOLIDNJCA;

	private uint IMECOLOAFOK;

	private uint FLONLLDHKHJ;

	private uint JIJFCGCCCPB;

	private uint BOLMDGKBGBN;

	private uint MJHIDINCOFL;

	private uint GGDJCDKJEOJ;

	private List<uint> OBHJJEGAHAH = new List<uint>();

	private List<uint> GFFDPFHDOOI = new List<uint>();

	private List<uint> AMPCBAENBGD = new List<uint>();

	private List<GEGKLCGDMDJ> GOONPFAFBKF = new List<GEGKLCGDMDJ>();

	private List<GEGKLCGDMDJ> MBMFJPMBFAC = new List<GEGKLCGDMDJ>();

	private List<GEGKLCGDMDJ> BCAPDLFPMIK = new List<GEGKLCGDMDJ>();

	private GEGKLCGDMDJ NFLHIEAGGCO;

	private GEGKLCGDMDJ MMLDJALJGBO;

	private GEGKLCGDMDJ GDDCGINPOBG;

	private GameObject OHINFCCBHBP;

	private GameObject PNGMAAKPIDH;

	private GameObject CMGAFLCJEIO;

	private GameObject AHBENOHEPDN;

	private GameObject LFACCJCDCOI;

	private GameObject HDGKLJKDPAO;

	private GFSpineUI CLJBBAKNJCO;

	private GFSpineUI FLAPEOKDPHD;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator KNLOEPNJDIK;

	private GFButton HACJHOFGBCN;

	private RectTransform NFKIDPLLFGA;

	private RectTransform KCLJHJBGHGG;

	private ScrollListChild LBPFMPOGGDF;

	private ScrollListChild KDNLDAEMEMD;

	private GFButton EKLHLCICAGO;

	private Button GDAFPBPJKPG;

	private Image GBPKIOJKBPO;

	private RectTransform OJAGBOKKAON;

	private RectTransform IMMNKBPCEGH;

	private Image LBHEJMDLBEI;

	private Text DCLHIBHKHKB;

	private Image HJJFKAAPBBD;

	private Image BHOPBAJFIPI;

	private RectTransform LJJAKNJDLEI;

	private RectTransform CMCHDCOMLNC;

	private Image KAJMOBOFDBA;

	private ScrollListChild FAALMOIFKAC;

	private Image FOBCCEGPHCE;

	private void BLNADMDHGNK()
	{
		ECGLGONCHLD();
		PFCILGMKBEG();
		PEOOCECNJLH();
		PEOEAFMAICJ();
		EPPHFCHAHJB();
	}

	private void LJDKJIPLJMP()
	{
		MCOIMJFLNFJ++;
		if (OHINFCCBHBP != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(OHINFCCBHBP);
			OHINFCCBHBP = null;
		}
		if (PNGMAAKPIDH != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(PNGMAAKPIDH);
			PNGMAAKPIDH = null;
		}
		CLJBBAKNJCO = null;
		FLAPEOKDPHD = null;
	}

	private void IOPBGGCBCPM(uint GLMHFKJLMDP)
	{
		DCMDBNIGBLD CS_0024_003C_003E8__locals22 = new DCMDBNIGBLD();
		CS_0024_003C_003E8__locals22._003C_003E4__this = this;
		EMJFKEMOAEJ();
		CS_0024_003C_003E8__locals22.loadVersion = JBGBIAIBFGK;
		if (GLMHFKJLMDP == 0)
		{
			return;
		}
		uint num = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP).HFEHAIICHFN;
		CS_0024_003C_003E8__locals22.spineName = LKPKEOCIFAI.DBHBPOIKAPB.GetDataById(num).ENLMGGLOEFO;
		Singleton<JIHMNDGPNMF>.Instance.FNKKNOJAHDD(CS_0024_003C_003E8__locals22.spineName, (string path, Object o, object u) =>
		{
			GameObject gameObject = o as GameObject;
			if (!(gameObject == null))
			{
				if (CS_0024_003C_003E8__locals22.loadVersion != CS_0024_003C_003E8__locals22._003C_003E4__this.JBGBIAIBFGK)
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
				}
				else
				{
					CS_0024_003C_003E8__locals22._003C_003E4__this.CMGAFLCJEIO = gameObject;
					GFSpineUI component = CS_0024_003C_003E8__locals22._003C_003E4__this.CMGAFLCJEIO.GetComponent<GFSpineUI>();
					if (component != null)
					{
						component.DFGBMGNIAOB(NMBFAHLNFFF: true);
						component.PBEDHJLFBHF(CS_0024_003C_003E8__locals22.spineName);
						component.PADJHECFOCO("idle", EIJJJNEBLLN: true);
					}
					CS_0024_003C_003E8__locals22._003C_003E4__this.CMGAFLCJEIO.transform.SetParent(CS_0024_003C_003E8__locals22._003C_003E4__this.OJAGBOKKAON, worldPositionStays: false);
					CS_0024_003C_003E8__locals22._003C_003E4__this.CMGAFLCJEIO.transform.localPosition = Vector3.zero;
					CS_0024_003C_003E8__locals22._003C_003E4__this.OHINFCCBHBP.KJKHOEOBEPE(JLDANEKNAAH: true);
				}
			}
		});
		Singleton<JIHMNDGPNMF>.Instance.FNKKNOJAHDD(CS_0024_003C_003E8__locals22.spineName, (string path, Object o, object u) =>
		{
			GameObject gameObject = o as GameObject;
			if (!(gameObject == null))
			{
				if (CS_0024_003C_003E8__locals22.loadVersion != CS_0024_003C_003E8__locals22._003C_003E4__this.JBGBIAIBFGK)
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
				}
				else
				{
					CS_0024_003C_003E8__locals22._003C_003E4__this.AHBENOHEPDN = gameObject;
					GFSpineUI component = CS_0024_003C_003E8__locals22._003C_003E4__this.AHBENOHEPDN.GetComponent<GFSpineUI>();
					if (component != null)
					{
						component.DFGBMGNIAOB(NMBFAHLNFFF: true);
						component.PBEDHJLFBHF(CS_0024_003C_003E8__locals22.spineName);
						component.PADJHECFOCO("idle", EIJJJNEBLLN: true);
					}
					CS_0024_003C_003E8__locals22._003C_003E4__this.AHBENOHEPDN.transform.SetParent(CS_0024_003C_003E8__locals22._003C_003E4__this.LJJAKNJDLEI, worldPositionStays: false);
					CS_0024_003C_003E8__locals22._003C_003E4__this.AHBENOHEPDN.transform.localPosition = Vector3.zero;
				}
			}
		});
	}

	private void PEOEAFMAICJ()
	{
		foreach (GEGKLCGDMDJ item in MBMFJPMBFAC)
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int i = 0; i < OBHJJEGAHAH.Count; i++)
		{
			GEGKLCGDMDJ gEGKLCGDMDJ;
			if (i < MBMFJPMBFAC.Count)
			{
				gEGKLCGDMDJ = MBMFJPMBFAC.get_Item(i);
			}
			else
			{
				gEGKLCGDMDJ = new GEGKLCGDMDJ(KDNLDAEMEMD.GHHMGPGKEBD());
				MBMFJPMBFAC.Add(gEGKLCGDMDJ);
			}
			gEGKLCGDMDJ.AGHHMENBCAK(IDJOLHPECMD: true);
			gEGKLCGDMDJ.EMLGHKCPLJK(OBHJJEGAHAH.get_Item(i), i, ALIHFANLAKJ);
		}
		ALIHFANLAKJ(MBMFJPMBFAC.get_Item(0));
	}

	private void PEOOCECNJLH()
	{
		foreach (GEGKLCGDMDJ item in GOONPFAFBKF)
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int i = 0; i < GFFDPFHDOOI.Count; i++)
		{
			GEGKLCGDMDJ gEGKLCGDMDJ;
			if (i < GOONPFAFBKF.Count)
			{
				gEGKLCGDMDJ = GOONPFAFBKF.get_Item(i);
			}
			else
			{
				gEGKLCGDMDJ = new GEGKLCGDMDJ(LBPFMPOGGDF.GHHMGPGKEBD());
				GOONPFAFBKF.Add(gEGKLCGDMDJ);
			}
			gEGKLCGDMDJ.AGHHMENBCAK(IDJOLHPECMD: true);
			gEGKLCGDMDJ.OGKLBJPHHIK(GFFDPFHDOOI.get_Item(i), MIIPDLHMANP);
		}
		MIIPDLHMANP(GOONPFAFBKF.get_Item(0));
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void MIIPDLHMANP(GEGKLCGDMDJ OIAPNLFMIFI)
	{
		if (NFLHIEAGGCO != null)
		{
			NFLHIEAGGCO.OnSelect(GFDABLKFBKG: false);
		}
		NFLHIEAGGCO = OIAPNLFMIFI;
		NFLHIEAGGCO.OnSelect(GFDABLKFBKG: true);
		PGCFGCPGOCP dataById = LKPKEOCIFAI.PLFAJKCKDAA.GetDataById(NFLHIEAGGCO.HHIGMHJBDFC);
		Sprite sprite = APCFNMEIDEM.PCLPIGFBFFL("Qixi1", dataById.AOPHCNDJFIO);
		GBPKIOJKBPO.sprite = sprite;
	}

	private void NHLOMINDDPJ(GameObject PJIBLJBPEAO)
	{
		if (FPFOLIDNJCA == 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(824008));
			return;
		}
		BOLMDGKBGBN = MMLDJALJGBO?.HHIGMHJBDFC ?? 0;
		MJHIDINCOFL = NFLHIEAGGCO?.HHIGMHJBDFC ?? 0;
		GGDJCDKJEOJ = GDDCGINPOBG?.HHIGMHJBDFC ?? 0;
		if (BOLMDGKBGBN == 0 || MJHIDINCOFL == 0 || GGDJCDKJEOJ == 0 || CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(FPFOLIDNJCA);
		string fCMKJABEDAA = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(824025), eOICOPLMKAL.FFHKAFDGNAD.LOFOELMBDBM.EFBNCCHMFCE);
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), fCMKJABEDAA, null, (object BPNAMLNEDMJ) =>
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			Singleton<EFGLCGLPMEC>.Instance.FIKPCBCLBMB(FLONLLDHKHJ, FPFOLIDNJCA, BOLMDGKBGBN, MJHIDINCOFL, GGDJCDKJEOJ, (int JDDALMNFPKL) =>
			{
				if (JDDALMNFPKL == -1000001)
				{
					OBBAHOMKLNP();
					ABJOGHMAAGF = NPDLCIIBOLC(KNLOEPNJDIK, "Ani_LetterQixi1Dialog_FadeOut01");
					KNLOEPNJDIK.SetTrigger("FadeOut01");
					Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
				}
			});
		});
	}

	private void EMJFKEMOAEJ()
	{
		JBGBIAIBFGK++;
		if (CMGAFLCJEIO != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(CMGAFLCJEIO);
			CMGAFLCJEIO = null;
		}
		if (AHBENOHEPDN != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(AHBENOHEPDN);
			AHBENOHEPDN = null;
		}
	}

	protected override void FALCDMCOLAO()
	{
		LJDKJIPLJMP();
		EMJFKEMOAEJ();
		base.FALCDMCOLAO();
	}

	public GJKAMOMDEOL(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		FLONLLDHKHJ = (uint)BLBAOLKJKLI.CEGOMBCLFEM;
		JIJFCGCCCPB = (uint)LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(FLONLLDHKHJ).FJOHFBDLKDH[0];
	}

	private void MCJILEPNEJM(GameObject PJIBLJBPEAO)
	{
		List<uint> list = new List<uint>();
		if (FPFOLIDNJCA != 0)
		{
			list.Add(FPFOLIDNJCA);
		}
		EFEAFMAHAIN.OFMEJNLIEHO oFMEJNLIEHO = new EFEAFMAHAIN.OFMEJNLIEHO(list, async (IList<uint> EGEPAPIPAOE) =>
		{
			if (EGEPAPIPAOE.Count > 0)
			{
				FPFOLIDNJCA = EGEPAPIPAOE.get_Item(0);
				PFCILGMKBEG();
			}
			else
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(824008));
			}
		}, 1u, HOMJKCMHFCE.OEFJKLGKDEC(824005));
		oFMEJNLIEHO.FDADIKLAIHG = true;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChooseChrDialog, oFMEJNLIEHO);
	}

	public float NPDLCIIBOLC(Animator JODIKCJCEIP, string BJJOMCGHLOM)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xFA*/;
	}

	private void DFCNNIKAOHI()
	{
		if (CLJBBAKNJCO != null && FLAPEOKDPHD != null && GDDCGINPOBG != null)
		{
			PGCFGCPGOCP dataById = LKPKEOCIFAI.PLFAJKCKDAA.GetDataById(GDDCGINPOBG.HHIGMHJBDFC);
			CLJBBAKNJCO.PADJHECFOCO(1, dataById.EILNLHFLFDP, EIJJJNEBLLN: true);
			FLAPEOKDPHD.PADJHECFOCO(1, dataById.EILNLHFLFDP, EIJJJNEBLLN: true);
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void ALIHFANLAKJ(GEGKLCGDMDJ OIAPNLFMIFI)
	{
		if (MMLDJALJGBO != null)
		{
			MMLDJALJGBO.OnSelect(GFDABLKFBKG: false);
		}
		MMLDJALJGBO = OIAPNLFMIFI;
		MMLDJALJGBO.OnSelect(GFDABLKFBKG: true);
		PGCFGCPGOCP dataById = LKPKEOCIFAI.PLFAJKCKDAA.GetDataById(MMLDJALJGBO.HHIGMHJBDFC);
		Sprite sprite = APCFNMEIDEM.PCLPIGFBFFL("Qixi1", dataById.AOPHCNDJFIO);
		FOBCCEGPHCE.sprite = sprite;
	}

	private void MPCNKJNKGOL()
	{
		OBHJJEGAHAH.Clear();
		foreach (uint item in LKPKEOCIFAI.BAJOPIILBJM.GetDataById(2L).BJHIGAPDGBP)
		{
			if (LKPKEOCIFAI.PLFAJKCKDAA.GetDataById(item).JPMGOPHONFK == JIJFCGCCCPB)
			{
				OBHJJEGAHAH.Add(item);
			}
		}
		GFFDPFHDOOI.Clear();
		foreach (uint item2 in LKPKEOCIFAI.BAJOPIILBJM.GetDataById(1L).BJHIGAPDGBP)
		{
			if (LKPKEOCIFAI.PLFAJKCKDAA.GetDataById(item2).JPMGOPHONFK == JIJFCGCCCPB)
			{
				GFFDPFHDOOI.Add(item2);
			}
		}
		AMPCBAENBGD.Clear();
		foreach (uint item3 in LKPKEOCIFAI.BAJOPIILBJM.GetDataById(3L).BJHIGAPDGBP)
		{
			if (LKPKEOCIFAI.PLFAJKCKDAA.GetDataById(item3).JPMGOPHONFK == JIJFCGCCCPB)
			{
				AMPCBAENBGD.Add(item3);
			}
		}
	}

	[CompilerGenerated]
	private async void BJEBKDKEJGM(IList<uint> EGEPAPIPAOE)
	{
		if (EGEPAPIPAOE.Count > 0)
		{
			FPFOLIDNJCA = EGEPAPIPAOE.get_Item(0);
			PFCILGMKBEG();
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(824008));
		}
	}

	private void PFCILGMKBEG()
	{
		HACJHOFGBCN.KJKHOEOBEPE(JLDANEKNAAH: true);
		NFKIDPLLFGA.KJKHOEOBEPE(FPFOLIDNJCA == 0);
		KCLJHJBGHGG.KJKHOEOBEPE(FPFOLIDNJCA != 0);
		if (FPFOLIDNJCA != 0)
		{
			EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(FPFOLIDNJCA);
			if (eOICOPLMKAL == null)
			{
				return;
			}
			LBHEJMDLBEI.sprite = APCFNMEIDEM.AIKEBNBJCPK("Avatar", eOICOPLMKAL.FFHKAFDGNAD.EIKDDGKKAMG);
			HJJFKAAPBBD.color = HOMJKCMHFCE.BNKHNBLJLLJ(eOICOPLMKAL.LLHOLOLDGHL, HJJFKAAPBBD.color.a);
			DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(eOICOPLMKAL.FFHKAFDGNAD.LOFOELMBDBM);
		}
		if (FPFOLIDNJCA != 0 && IMECOLOAFOK != FPFOLIDNJCA)
		{
			IMECOLOAFOK = FPFOLIDNJCA;
			OHINFCCBHBP.KJKHOEOBEPE(JLDANEKNAAH: false);
			IOPBGGCBCPM(FPFOLIDNJCA);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		HJOMJBKODMC();
		MPCNKJNKGOL();
		BLNADMDHGNK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		HACJHOFGBCN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Chr");
		NFKIDPLLFGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEmpty");
		KCLJHJBGHGG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSel");
		LBPFMPOGGDF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ContentBg");
		KDNLDAEMEMD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ContentDeco");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Confirm");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
		OJAGBOKKAON = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SpineL");
		IMMNKBPCEGH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SpineR");
		LBHEJMDLBEI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Chr");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		HJJFKAAPBBD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Quality");
		BHOPBAJFIPI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIcon2");
		LJJAKNJDLEI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SpineL_1");
		CMCHDCOMLNC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SpineR_1");
		KAJMOBOFDBA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgFrame");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		FOBCCEGPHCE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Pic");
	}

	[CompilerGenerated]
	private void AODOGHHFMME(object BPNAMLNEDMJ)
	{
		CPCHHGOFGPK.HLOBHDPCLOL();
		Singleton<EFGLCGLPMEC>.Instance.FIKPCBCLBMB(FLONLLDHKHJ, FPFOLIDNJCA, BOLMDGKBGBN, MJHIDINCOFL, GGDJCDKJEOJ, (int JDDALMNFPKL) =>
		{
			if (JDDALMNFPKL == -1000001)
			{
				OBBAHOMKLNP();
				ABJOGHMAAGF = NPDLCIIBOLC(KNLOEPNJDIK, "Ani_LetterQixi1Dialog_FadeOut01");
				KNLOEPNJDIK.SetTrigger("FadeOut01");
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			}
		});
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

	[CompilerGenerated]
	private void CABLMKFCNJJ(int JDDALMNFPKL)
	{
		if (JDDALMNFPKL == -1000001)
		{
			OBBAHOMKLNP();
			ABJOGHMAAGF = NPDLCIIBOLC(KNLOEPNJDIK, "Ani_LetterQixi1Dialog_FadeOut01");
			KNLOEPNJDIK.SetTrigger("FadeOut01");
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
		}
	}

	protected override void MHEEICBDOEE()
	{
		LJDKJIPLJMP();
		EMJFKEMOAEJ();
		base.MHEEICBDOEE();
	}

	private void EPPHFCHAHJB()
	{
		foreach (GEGKLCGDMDJ item in BCAPDLFPMIK)
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int i = 0; i < AMPCBAENBGD.Count; i++)
		{
			GEGKLCGDMDJ gEGKLCGDMDJ;
			if (i < BCAPDLFPMIK.Count)
			{
				gEGKLCGDMDJ = BCAPDLFPMIK.get_Item(i);
			}
			else
			{
				gEGKLCGDMDJ = new GEGKLCGDMDJ(FAALMOIFKAC.GHHMGPGKEBD());
				BCAPDLFPMIK.Add(gEGKLCGDMDJ);
			}
			gEGKLCGDMDJ.AGHHMENBCAK(IDJOLHPECMD: true);
			gEGKLCGDMDJ.PJDKHEPAMEK(AMPCBAENBGD.get_Item(i), ODFEDDDINAA);
		}
		ODFEDDDINAA(BCAPDLFPMIK.get_Item(0));
	}

	private void ODFEDDDINAA(GEGKLCGDMDJ OIAPNLFMIFI)
	{
		if (GDDCGINPOBG != null)
		{
			GDDCGINPOBG.OnSelect(GFDABLKFBKG: false);
		}
		GDDCGINPOBG = OIAPNLFMIFI;
		GDDCGINPOBG.OnSelect(GFDABLKFBKG: true);
		DFCNNIKAOHI();
	}

	private void ELNDJNFKFON(GameObject PJIBLJBPEAO)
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

	private void ECGLGONCHLD()
	{
		DMMEBDGPHMI CS_0024_003C_003E8__locals35 = new DMMEBDGPHMI();
		CS_0024_003C_003E8__locals35._003C_003E4__this = this;
		if (OHINFCCBHBP != null && PNGMAAKPIDH != null)
		{
			return;
		}
		LJDKJIPLJMP();
		CS_0024_003C_003E8__locals35.loadVersion = MCOIMJFLNFJ;
		CS_0024_003C_003E8__locals35.commanderName = ((Singleton<AccountNetCmdHandler>.Instance.INKHHLBJPNH() == CKAPHICAFCE.Male) ? "Player_M" : "Player_F");
		Singleton<JIHMNDGPNMF>.Instance.FNKKNOJAHDD(CS_0024_003C_003E8__locals35.commanderName, (string path, Object o, object u) =>
		{
			GameObject gameObject = o as GameObject;
			if (!(gameObject == null))
			{
				if (CS_0024_003C_003E8__locals35.loadVersion != CS_0024_003C_003E8__locals35._003C_003E4__this.MCOIMJFLNFJ)
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
				}
				else
				{
					CS_0024_003C_003E8__locals35._003C_003E4__this.OHINFCCBHBP = gameObject;
					CS_0024_003C_003E8__locals35._003C_003E4__this.CLJBBAKNJCO = CS_0024_003C_003E8__locals35._003C_003E4__this.OHINFCCBHBP.GetComponent<GFSpineUI>();
					if (CS_0024_003C_003E8__locals35._003C_003E4__this.CLJBBAKNJCO != null)
					{
						CS_0024_003C_003E8__locals35._003C_003E4__this.CLJBBAKNJCO.DFGBMGNIAOB(NMBFAHLNFFF: true);
						CS_0024_003C_003E8__locals35._003C_003E4__this.CLJBBAKNJCO.PBEDHJLFBHF(CS_0024_003C_003E8__locals35.commanderName);
						CS_0024_003C_003E8__locals35._003C_003E4__this.CLJBBAKNJCO.PADJHECFOCO("idle", EIJJJNEBLLN: true);
						CS_0024_003C_003E8__locals35._003C_003E4__this.CLJBBAKNJCO.GCOMOJDHOPL(IGFSpine.PPLAIOHHFIO.Left);
						CS_0024_003C_003E8__locals35._003C_003E4__this.DFCNNIKAOHI();
					}
					CS_0024_003C_003E8__locals35._003C_003E4__this.OHINFCCBHBP.transform.SetParent(CS_0024_003C_003E8__locals35._003C_003E4__this.IMMNKBPCEGH, worldPositionStays: false);
					CS_0024_003C_003E8__locals35._003C_003E4__this.OHINFCCBHBP.transform.localPosition = Vector3.zero;
				}
			}
		});
		Singleton<JIHMNDGPNMF>.Instance.FNKKNOJAHDD(CS_0024_003C_003E8__locals35.commanderName, (string path, Object o, object u) =>
		{
			GameObject gameObject = o as GameObject;
			if (!(gameObject == null))
			{
				if (CS_0024_003C_003E8__locals35.loadVersion != CS_0024_003C_003E8__locals35._003C_003E4__this.MCOIMJFLNFJ)
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
				}
				else
				{
					CS_0024_003C_003E8__locals35._003C_003E4__this.PNGMAAKPIDH = gameObject;
					CS_0024_003C_003E8__locals35._003C_003E4__this.FLAPEOKDPHD = CS_0024_003C_003E8__locals35._003C_003E4__this.PNGMAAKPIDH.GetComponent<GFSpineUI>();
					if (CS_0024_003C_003E8__locals35._003C_003E4__this.FLAPEOKDPHD != null)
					{
						CS_0024_003C_003E8__locals35._003C_003E4__this.FLAPEOKDPHD.DFGBMGNIAOB(NMBFAHLNFFF: true);
						CS_0024_003C_003E8__locals35._003C_003E4__this.FLAPEOKDPHD.PBEDHJLFBHF(CS_0024_003C_003E8__locals35.commanderName);
						CS_0024_003C_003E8__locals35._003C_003E4__this.FLAPEOKDPHD.PADJHECFOCO("idle", EIJJJNEBLLN: true);
						CS_0024_003C_003E8__locals35._003C_003E4__this.FLAPEOKDPHD.GCOMOJDHOPL(IGFSpine.PPLAIOHHFIO.Left);
						CS_0024_003C_003E8__locals35._003C_003E4__this.DFCNNIKAOHI();
					}
					CS_0024_003C_003E8__locals35._003C_003E4__this.PNGMAAKPIDH.transform.SetParent(CS_0024_003C_003E8__locals35._003C_003E4__this.CMCHDCOMLNC, worldPositionStays: false);
					CS_0024_003C_003E8__locals35._003C_003E4__this.PNGMAAKPIDH.transform.localPosition = Vector3.zero;
				}
			}
		});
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

	private void HJOMJBKODMC()
	{
		GDAFPBPJKPG.HNHNMLLJGOI(ELNDJNFKFON);
		HACJHOFGBCN.HNHNMLLJGOI(MCJILEPNEJM);
		EKLHLCICAGO.HNHNMLLJGOI(NHLOMINDDPJ);
	}
}
