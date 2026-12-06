using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BMBFDHLALDN : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class KBBCOBFEBDJ
	{
		public CCLIEPEBJPB CCLIEPEBJPB;

		public EOICOPLMKAL EOICOPLMKAL;

		public KBBCOBFEBDJ()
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
	private sealed class NMDHMINFMIE
	{
		public BMBFDHLALDN _003C_003E4__this;

		public int tmpHintId;

		public Action<int> weaponBreak;

		public Action _003C_003E9__2;

		public FPMEMJGMAJF _003C_003E9__4;

		public Action _003C_003E9__3;

		internal void LHGGGDOGDLB()
		{
			_003C_003E4__this.KFBOIEHNNEC();
		}

		public NMDHMINFMIE()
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

		internal void FPGJHCFAAGE(int ret)
		{
			if (ret == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
			{
				_003C_003E4__this.NGAHDLCHJLE.gameObject.KJKHOEOBEPE(_003C_003E4__this.AKJNFCFCPAM.OCPCPAPOHFG);
				weaponBreak(tmpHintId);
			}
		}

		internal void EODJDNDOBPD()
		{
			string jMMAOFKJOIM = HOMJKCMHFCE.OEFJKLGKDEC(40116);
			GNNJPGNLDAG.CAMMDEDJJCG lCHDHKPOFMB = new GNNJPGNLDAG.CAMMDEDJJCG(HOMJKCMHFCE.OEFJKLGKDEC(64), HOGJIIKOOPL: () =>
			{
				if (tmpHintId != 0)
				{
					Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIComDoubleCheckDialog);
					Singleton<KOBBPNOHLFJ>.Instance.NAGGGFLLAGE(_003C_003E4__this.AKJNFCFCPAM.IHCHOJFOAAJ, (int ret) =>
					{
						if (ret == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
						{
							_003C_003E4__this.NGAHDLCHJLE.gameObject.KJKHOEOBEPE(_003C_003E4__this.AKJNFCFCPAM.OCPCPAPOHFG);
							weaponBreak(tmpHintId);
						}
					});
				}
				else
				{
					_003C_003E4__this.KFBOIEHNNEC();
				}
			}, JMMAOFKJOIM: jMMAOFKJOIM, DGHIOOJCBNJ: "", HBFIOEDMGFI: true, JDMBDKPBADD: GNNJPGNLDAG.HFFBJIEBOAO.WeaponBreak, NGJLBBDGADF: _003C_003E4__this.AKJNFCFCPAM);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComDoubleCheckDialog, lCHDHKPOFMB);
		}

		internal void BHGNKONGBIG()
		{
			if (tmpHintId != 0)
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIComDoubleCheckDialog);
				Singleton<KOBBPNOHLFJ>.Instance.NAGGGFLLAGE(_003C_003E4__this.AKJNFCFCPAM.IHCHOJFOAAJ, (int ret) =>
				{
					if (ret == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
					{
						_003C_003E4__this.NGAHDLCHJLE.gameObject.KJKHOEOBEPE(_003C_003E4__this.AKJNFCFCPAM.OCPCPAPOHFG);
						weaponBreak(tmpHintId);
					}
				});
			}
			else
			{
				_003C_003E4__this.KFBOIEHNNEC();
			}
		}

		internal void ONNAONDKBIO(int hintId)
		{
			string jMMAOFKJOIM = HOMJKCMHFCE.OEFJKLGKDEC(hintId);
			GNNJPGNLDAG.CAMMDEDJJCG lCHDHKPOFMB = new GNNJPGNLDAG.CAMMDEDJJCG(HOMJKCMHFCE.OEFJKLGKDEC(64), HOGJIIKOOPL: () =>
			{
				_003C_003E4__this.KFBOIEHNNEC();
			}, JMMAOFKJOIM: jMMAOFKJOIM, DGHIOOJCBNJ: "", HBFIOEDMGFI: true, JDMBDKPBADD: GNNJPGNLDAG.HFFBJIEBOAO.WeaponBreak, NGJLBBDGADF: _003C_003E4__this.AKJNFCFCPAM);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComDoubleCheckDialog, lCHDHKPOFMB);
		}
	}

	[CompilerGenerated]
	private sealed class LDBFKJAEFAE
	{
		public BMBFDHLALDN _003C_003E4__this;

		public uint materialUid;

		public uint lastBreakTimes;

		internal void CDFIADBEBBC(int ret)
		{
			if (ret == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
			{
				if (!_003C_003E4__this.FCKEHKICBCN)
				{
					Singleton<KOBBPNOHLFJ>.Instance.LELBAINCEDC(materialUid);
				}
				Action jJKNCOLEFOO = () =>
				{
					//IL_0002: Invalid comparison between Unknown and I
					//IL_000a: Invalid comparison between Unknown and F4
					if ((nint)/*Error near IL_0004: Stack underflow*/ > (nint)4)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((float)/*Error near IL_000c: Stack underflow*/ <= ((float[])/*Error near IL_000a: Stack underflow*/)[/*Error near IL_000a: Stack underflow*/])
					{
						/*Error: Invalid branch target*/;
					}
					_ = null;
					_ = 8;
					/*Error: End of method reached without returning.*/;
				};
				MKDELEJNJJP.EFNOIKNHAMO lCHDHKPOFMB = new MKDELEJNJJP.EFNOIKNHAMO
				{
					GCJKPDLBMCJ = _003C_003E4__this.GCJKPDLBMCJ,
					KBACEGIIKHH = lastBreakTimes,
					JJKNCOLEFOO = jJKNCOLEFOO
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrWeaponPowerUpDialogV3, lCHDHKPOFMB);
			}
			_003C_003E4__this.NOKLFAJKHAO.enabled = true;
		}

		public LDBFKJAEFAE()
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

	public CCLIEPEBJPB GCJKPDLBMCJ;

	public EOICOPLMKAL HFFBNOLPGEK;

	public CCLIEPEBJPB AKJNFCFCPAM;

	public OIJFLKHENML BDEBHBPIJAF;

	public uint ODGJEMDOCFA;

	public uint AIHGJEJPJNN;

	public List<LuaBindingNew> FNBFHDIFNGL = new List<LuaBindingNew>();

	public bool HMNCJIGLJNK;

	public bool FCKEHKICBCN;

	public int FDEMIABAMLG;

	public Transform HLDHFFGKELM;

	public Transform BAOHHJPDPNJ;

	public Animator ONLDNGNFGND;

	private KBBCOBFEBDJ IDGJLKCJKIE;

	private Transform DMALIBBLINO;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MOEDAPCIJMG;

	private Text GAPBBEOBNKF;

	private Text NOHHBAEPKHK;

	private Text DBFHOHHAFIG;

	private Text DCLHIBHKHKB;

	private Text LOAACKJFAJN;

	private Text ALECGJNLLNK;

	private GFButton HJFFCPAJCLK;

	private Animator FEJAJHMENEH;

	private Button NOKLFAJKHAO;

	private TextFit BBCOIGJDEBN;

	private UIRichText GEAMLDDKMNK;

	private RectTransform KEKFBHDBEBD;

	private RectTransform ADBHIOICAMK;

	private Image NAIBMBBMOOF;

	private Image MFKJAPBBBAB;

	private Image GCLAMIDCKEG;

	private Image PMIFHILLFCF;

	private Component IFFKPHHMPPN;

	private Component KNGEOLAIADA;

	private Image IJMLIGLHBMD;

	private RectTransform MJKGDNNHMPL;

	private RectTransform KGGGNMMAKON;

	private Component LBJAMBJGDIO;

	private Component PPBEJFEFBMN;

	private RectTransform CJOJDCBCGLM;

	private RectTransform EKMEECDHOLH;

	private RectTransform NMKHJIEKJGH;

	private RectTransform NGAHDLCHJLE;

	private Button GDAFPBPJKPG;

	private Button MKKIEBOAPAL;

	public BMBFDHLALDN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		IDGJLKCJKIE = (KBBCOBFEBDJ)BLBAOLKJKLI.CEGOMBCLFEM;
	}

	[CompilerGenerated]
	private void CCANIHLCNCF(GameObject PJIBLJBPEAO)
	{
		ulong oLIMKAOJJDO = 0uL;
		if (AKJNFCFCPAM != null)
		{
			oLIMKAOJJDO = AKJNFCFCPAM.IHCHOJFOAAJ;
		}
		if (FCKEHKICBCN)
		{
			NLMJDPDDGON.JLKLAKGIIAK(GCJKPDLBMCJ.EEBMBHJBHII, 0, BIOLIGKLMKG: true, NHFOLONOJIO: false, 0uL);
		}
		else
		{
			NLMJDPDDGON.JLKLAKGIIAK(BDEBHBPIJAF, 0, BIOLIGKLMKG: true, NHFOLONOJIO: false, oLIMKAOJJDO);
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		HGPHAOJIIHC();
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		GCJKPDLBMCJ = IDGJLKCJKIE.CCLIEPEBJPB;
		HFFBNOLPGEK = IDGJLKCJKIE.EOICOPLMKAL;
		ODGJEMDOCFA = GCJKPDLBMCJ.JKBFIAPPDKF.GGCEHIGIJMO;
		BDEBHBPIJAF = HOMJKCMHFCE.OMFPOKKFHHO(GCJKPDLBMCJ.CMJCEJMNODO);
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG.gameObject).onClick = (GameObject go) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(MKKIEBOAPAL.gameObject).onClick = (GameObject go) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(HJFFCPAJCLK.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			ulong oLIMKAOJJDO = 0uL;
			if (AKJNFCFCPAM != null)
			{
				oLIMKAOJJDO = AKJNFCFCPAM.IHCHOJFOAAJ;
			}
			if (FCKEHKICBCN)
			{
				NLMJDPDDGON.JLKLAKGIIAK(GCJKPDLBMCJ.EEBMBHJBHII, 0, BIOLIGKLMKG: true, NHFOLONOJIO: false, 0uL);
			}
			else
			{
				NLMJDPDDGON.JLKLAKGIIAK(BDEBHBPIJAF, 0, BIOLIGKLMKG: true, NHFOLONOJIO: false, oLIMKAOJJDO);
			}
		};
		ButtonEventTriggerListener.GMBACJEEACH(NOKLFAJKHAO.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (AKJNFCFCPAM == null || !Singleton<JAFOLEPKFME>.Instance.CBDCBBELDMH(AKJNFCFCPAM.IHCHOJFOAAJ))
			{
				PLDEKMIFBBM();
			}
			else
			{
				string jMMAOFKJOIM = HOMJKCMHFCE.OEFJKLGKDEC(40122);
				GNNJPGNLDAG.CAMMDEDJJCG lCHDHKPOFMB = new GNNJPGNLDAG.CAMMDEDJJCG(HOMJKCMHFCE.OEFJKLGKDEC(64), HOGJIIKOOPL: () =>
				{
					PLDEKMIFBBM();
				}, JMMAOFKJOIM: jMMAOFKJOIM, DGHIOOJCBNJ: "", HBFIOEDMGFI: true, JDMBDKPBADD: GNNJPGNLDAG.HFFBJIEBOAO.WeaponBreak, NGJLBBDGADF: AKJNFCFCPAM);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComDoubleCheckDialog, lCHDHKPOFMB);
			}
		};
		UICommonContainer component = NOKLFAJKHAO.transform.Find("Root/Trans_RedPoint").gameObject.GetComponent<UICommonContainer>();
		DMALIBBLINO = component.transform;
		KLODOOLJFKI();
	}

	public void KLODOOLJFKI()
	{
		FNBFHDIFNGL = new List<LuaBindingNew>();
		Transform transform = KEKFBHDBEBD.transform;
		for (int i = 0; i < ODGJEMDOCFA; i++)
		{
			GameObject gameObject = ((i <= transform.childCount - 1) ? transform.GetChild(i).gameObject : UnityEngine.Object.Instantiate(ADBHIOICAMK.gameObject, transform));
			LuaBindingNew component = gameObject.GetComponent<LuaBindingNew>();
			FNBFHDIFNGL.Add(component);
		}
	}

	public void EBEKANKLNIF()
	{
		_ = GCJKPDLBMCJ.BOEJKPDMCBH;
		HOOKCBGHHLC hOOKCBGHHLC = GCJKPDLBMCJ.AMOOGBFOCCJ;
		if (hOOKCBGHHLC != null)
		{
			GAPBBEOBNKF.text = KOMCKEPGAAF.MJIJPLDACEL(hOOKCBGHHLC.CBLHHMLLKCE);
			MOEDAPCIJMG.text = hOOKCBGHHLC.LOFOELMBDBM.EFBNCCHMFCE;
			BBCOIGJDEBN.text = hOOKCBGHHLC.JNKJGPLPKNN.EFBNCCHMFCE;
		}
		HOOKCBGHHLC hOOKCBGHHLC2 = LKPKEOCIFAI.FHDAGNCLMFK(LKPKEOCIFAI.AGAFLMJCGHP.GetDataById(GCJKPDLBMCJ.CMJCEJMNODO * 10 + AIHGJEJPJNN).PAICNDDONKG);
		if (hOOKCBGHHLC2 != null)
		{
			DBFHOHHAFIG.text = KOMCKEPGAAF.MJIJPLDACEL(hOOKCBGHHLC2.CBLHHMLLKCE);
			NOHHBAEPKHK.text = hOOKCBGHHLC2.LOFOELMBDBM.EFBNCCHMFCE;
			string text = GCJKPDLBMCJ.AGIJELEGHFM(hOOKCBGHHLC2.IHCHOJFOAAJ);
			GEAMLDDKMNK.text = text;
		}
	}

	[CompilerGenerated]
	private void BPPBHFBBDGI(GameObject PJIBLJBPEAO)
	{
		if (AKJNFCFCPAM == null || !Singleton<JAFOLEPKFME>.Instance.CBDCBBELDMH(AKJNFCFCPAM.IHCHOJFOAAJ))
		{
			PLDEKMIFBBM();
			return;
		}
		string jMMAOFKJOIM = HOMJKCMHFCE.OEFJKLGKDEC(40122);
		GNNJPGNLDAG.CAMMDEDJJCG lCHDHKPOFMB = new GNNJPGNLDAG.CAMMDEDJJCG(HOMJKCMHFCE.OEFJKLGKDEC(64), HOGJIIKOOPL: () =>
		{
			PLDEKMIFBBM();
		}, JMMAOFKJOIM: jMMAOFKJOIM, DGHIOOJCBNJ: "", HBFIOEDMGFI: true, JDMBDKPBADD: GNNJPGNLDAG.HFFBJIEBOAO.WeaponBreak, NGJLBBDGADF: AKJNFCFCPAM);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComDoubleCheckDialog, lCHDHKPOFMB);
	}

	public void HJMCAHFHLBM(bool HAGLNLAFGNA)
	{
		HNPDKPBBNJF.EJIOKCJNFOL(KGGGNMMAKON.gameObject, !HAGLNLAFGNA);
		MJKGDNNHMPL.gameObject.KJKHOEOBEPE(HAGLNLAFGNA);
		CJOJDCBCGLM.gameObject.KJKHOEOBEPE(!HAGLNLAFGNA);
		EKMEECDHOLH.gameObject.KJKHOEOBEPE(!HAGLNLAFGNA);
		NMKHJIEKJGH.gameObject.KJKHOEOBEPE(!HAGLNLAFGNA);
	}

	public void HGPHAOJIIHC()
	{
		if (GCJKPDLBMCJ.ABNCCEFKMDP == ODGJEMDOCFA)
		{
			HJMCAHFHLBM(HAGLNLAFGNA: true);
		}
		else
		{
			Singleton<KOBBPNOHLFJ>.Instance.DOENJCHHOHD(GCJKPDLBMCJ.CMJCEJMNODO);
		}
		HLDHFFGKELM = BarrackHelper.JPLAOKPLEJF.JIOEMOJHACM.transform.Find("UI_ChrWeapon_Bg_Ring");
		BAOHHJPDPNJ = BarrackHelper.JPLAOKPLEJF.JIOEMOJHACM.transform.Find("GrpBg");
		ONLDNGNFGND = BAOHHJPDPNJ.GetComponent<Animator>();
		HLDHFFGKELM.KJKHOEOBEPE(JLDANEKNAAH: false);
		BAOHHJPDPNJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		ODGJEMDOCFA = GCJKPDLBMCJ.JKBFIAPPDKF.GGCEHIGIJMO;
		DEBHEGDPGKM();
		MAIFJPCNBGP();
		NOKLFAJKHAO.enabled = true;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		if (null != ONLDNGNFGND)
		{
			ONLDNGNFGND.SetTrigger("FadeOut");
		}
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		HGPHAOJIIHC();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		HLDHFFGKELM.KJKHOEOBEPE(JLDANEKNAAH: true);
		BAOHHJPDPNJ.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MOEDAPCIJMG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SkillName");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		NOHHBAEPKHK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SkillName1");
		DBFHOHHAFIG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv1");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		LOAACKJFAJN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv2");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		HJFFCPAJCLK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_GrpWeaponConsume");
		FEJAJHMENEH = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ChrWeaponBreakItem");
		NOKLFAJKHAO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBreak");
		BBCOIGJDEBN = EBPOFLJGDIC.GMBACJEEACH<TextFit>("mTextFit_Describe");
		GEAMLDDKMNK = EBPOFLJGDIC.GMBACJEEACH<UIRichText>("mTextFit_Describe1");
		KEKFBHDBEBD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Bar");
		ADBHIOICAMK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Level1");
		NAIBMBBMOOF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QualityBg");
		MFKJAPBBBAB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QualityLine");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		PMIFHILLFCF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_BreakNum");
		IFFKPHHMPPN = EBPOFLJGDIC.GMBACJEEACH<Component>("mTrans_Left");
		KNGEOLAIADA = EBPOFLJGDIC.GMBACJEEACH<Component>("mImg_Num");
		IJMLIGLHBMD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_TargetNum");
		MJKGDNNHMPL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MaxLevel");
		KGGGNMMAKON = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnBreak");
		LBJAMBJGDIO = EBPOFLJGDIC.GMBACJEEACH<Component>("mTrans_ImgLine");
		PPBEJFEFBMN = EBPOFLJGDIC.GMBACJEEACH<Component>("mTrans_WeaponSkillAfter");
		CJOJDCBCGLM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WeaponConsume");
		EKMEECDHOLH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextAim");
		NMKHJIEKJGH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextTip");
		NGAHDLCHJLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Locked");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MKKIEBOAPAL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close1");
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override float JOAAKFCOFED()
	{
		return 0.01f;
	}

	public void PLDEKMIFBBM()
	{
		NMDHMINFMIE CS_0024_003C_003E8__locals19 = new NMDHMINFMIE();
		CS_0024_003C_003E8__locals19._003C_003E4__this = this;
		if (!HMNCJIGLJNK && !FCKEHKICBCN)
		{
			NLMJDPDDGON.JLKLAKGIIAK(BDEBHBPIJAF, 0, BIOLIGKLMKG: true, NHFOLONOJIO: false, 0uL);
			return;
		}
		CS_0024_003C_003E8__locals19.weaponBreak = (int hintId) =>
		{
			string jMMAOFKJOIM = HOMJKCMHFCE.OEFJKLGKDEC(hintId);
			GNNJPGNLDAG.CAMMDEDJJCG lCHDHKPOFMB = new GNNJPGNLDAG.CAMMDEDJJCG(HOMJKCMHFCE.OEFJKLGKDEC(64), HOGJIIKOOPL: () =>
			{
				CS_0024_003C_003E8__locals19._003C_003E4__this.KFBOIEHNNEC();
			}, JMMAOFKJOIM: jMMAOFKJOIM, DGHIOOJCBNJ: "", HBFIOEDMGFI: true, JDMBDKPBADD: GNNJPGNLDAG.HFFBJIEBOAO.WeaponBreak, NGJLBBDGADF: CS_0024_003C_003E8__locals19._003C_003E4__this.AKJNFCFCPAM);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComDoubleCheckDialog, lCHDHKPOFMB);
		};
		CS_0024_003C_003E8__locals19.tmpHintId = 0;
		Action action = () =>
		{
			string jMMAOFKJOIM = HOMJKCMHFCE.OEFJKLGKDEC(40116);
			GNNJPGNLDAG.CAMMDEDJJCG lCHDHKPOFMB = new GNNJPGNLDAG.CAMMDEDJJCG(HOMJKCMHFCE.OEFJKLGKDEC(64), HOGJIIKOOPL: () =>
			{
				if (CS_0024_003C_003E8__locals19.tmpHintId != 0)
				{
					Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIComDoubleCheckDialog);
					Singleton<KOBBPNOHLFJ>.Instance.NAGGGFLLAGE(CS_0024_003C_003E8__locals19._003C_003E4__this.AKJNFCFCPAM.IHCHOJFOAAJ, (int ret) =>
					{
						if (ret == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
						{
							CS_0024_003C_003E8__locals19._003C_003E4__this.NGAHDLCHJLE.gameObject.KJKHOEOBEPE(CS_0024_003C_003E8__locals19._003C_003E4__this.AKJNFCFCPAM.OCPCPAPOHFG);
							CS_0024_003C_003E8__locals19.weaponBreak(CS_0024_003C_003E8__locals19.tmpHintId);
						}
					});
				}
				else
				{
					CS_0024_003C_003E8__locals19._003C_003E4__this.KFBOIEHNNEC();
				}
			}, JMMAOFKJOIM: jMMAOFKJOIM, DGHIOOJCBNJ: "", HBFIOEDMGFI: true, JDMBDKPBADD: GNNJPGNLDAG.HFFBJIEBOAO.WeaponBreak, NGJLBBDGADF: CS_0024_003C_003E8__locals19._003C_003E4__this.AKJNFCFCPAM);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComDoubleCheckDialog, lCHDHKPOFMB);
		};
		bool flag = !FCKEHKICBCN && AKJNFCFCPAM.OCPCPAPOHFG;
		bool flag2 = !FCKEHKICBCN && AKJNFCFCPAM.CBLHHMLLKCE > 1;
		bool flag3 = !FCKEHKICBCN && AKJNFCFCPAM.ABNCCEFKMDP > 1;
		bool flag4 = !FCKEHKICBCN && AKJNFCFCPAM.GLHFDANOOOB();
		if (!flag3 & flag2)
		{
			CS_0024_003C_003E8__locals19.tmpHintId = 40117;
		}
		else if (flag3 && !flag2)
		{
			CS_0024_003C_003E8__locals19.tmpHintId = 40118;
		}
		else if (flag3 & flag2)
		{
			CS_0024_003C_003E8__locals19.tmpHintId = 40119;
		}
		else if (flag4)
		{
			CS_0024_003C_003E8__locals19.tmpHintId = 40121;
		}
		else if (!flag)
		{
			KFBOIEHNNEC();
			return;
		}
		if (flag)
		{
			action();
		}
		else
		{
			CS_0024_003C_003E8__locals19.weaponBreak(CS_0024_003C_003E8__locals19.tmpHintId);
		}
	}

	public void MAIFJPCNBGP()
	{
		int num = GCJKPDLBMCJ.DFFGLBNPFIP();
		DMALIBBLINO.gameObject.SetActive(num > 0);
	}

	[CompilerGenerated]
	private void HLONMKOOGMO()
	{
		PLDEKMIFBBM();
	}

	public void KFBOIEHNNEC()
	{
		LDBFKJAEFAE CS_0024_003C_003E8__locals10 = new LDBFKJAEFAE();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		CS_0024_003C_003E8__locals10.lastBreakTimes = GCJKPDLBMCJ.ABNCCEFKMDP;
		NOKLFAJKHAO.enabled = false;
		if (FCKEHKICBCN)
		{
			CS_0024_003C_003E8__locals10.materialUid = 0u;
		}
		else
		{
			if (!HMNCJIGLJNK)
			{
				return;
			}
			CS_0024_003C_003E8__locals10.materialUid = AKJNFCFCPAM.IHCHOJFOAAJ;
		}
		Singleton<KOBBPNOHLFJ>.Instance.EKCPMHNBIHL(GCJKPDLBMCJ.IHCHOJFOAAJ, CS_0024_003C_003E8__locals10.materialUid, (int ret) =>
		{
			if (ret == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
			{
				if (!CS_0024_003C_003E8__locals10._003C_003E4__this.FCKEHKICBCN)
				{
					Singleton<KOBBPNOHLFJ>.Instance.LELBAINCEDC(CS_0024_003C_003E8__locals10.materialUid);
				}
				Action jJKNCOLEFOO = () =>
				{
					//IL_0002: Invalid comparison between Unknown and I
					//IL_000a: Invalid comparison between Unknown and F4
					if ((nint)/*Error near IL_0004: Stack underflow*/ > (nint)4)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((float)/*Error near IL_000c: Stack underflow*/ <= ((float[])/*Error near IL_000a: Stack underflow*/)[/*Error near IL_000a: Stack underflow*/])
					{
						/*Error: Invalid branch target*/;
					}
					_ = null;
					_ = 8;
					/*Error: End of method reached without returning.*/;
				};
				MKDELEJNJJP.EFNOIKNHAMO lCHDHKPOFMB = new MKDELEJNJJP.EFNOIKNHAMO
				{
					GCJKPDLBMCJ = CS_0024_003C_003E8__locals10._003C_003E4__this.GCJKPDLBMCJ,
					KBACEGIIKHH = CS_0024_003C_003E8__locals10.lastBreakTimes,
					JJKNCOLEFOO = jJKNCOLEFOO
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrWeaponPowerUpDialogV3, lCHDHKPOFMB);
			}
			CS_0024_003C_003E8__locals10._003C_003E4__this.NOKLFAJKHAO.enabled = true;
		});
	}

	public void DEBHEGDPGKM()
	{
		uint num = GCJKPDLBMCJ.ABNCCEFKMDP;
		AIHGJEJPJNN = num + 1;
		if (AIHGJEJPJNN > ODGJEMDOCFA)
		{
			AIHGJEJPJNN = ODGJEMDOCFA;
		}
		List<CCLIEPEBJPB> list = GCJKPDLBMCJ.MPEHHHJKIPN();
		int num2 = GCJKPDLBMCJ.GPPBCOEFIHG();
		FCKEHKICBCN = num2 > 0;
		HMNCJIGLJNK = list != null && list.Count > 0;
		NGAHDLCHJLE.gameObject.SetActive(value: false);
		MFKJAPBBBAB.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)GCJKPDLBMCJ.IILPPJKCLIO, MFKJAPBBBAB.color.a);
		NAIBMBBMOOF.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)GCJKPDLBMCJ.IILPPJKCLIO, NAIBMBBMOOF.color.a);
		GCLAMIDCKEG.sprite = APCFNMEIDEM.DFDJADKKMKI(GCJKPDLBMCJ.JKBFIAPPDKF.NOAHFPNCGBI);
		DCLHIBHKHKB.text = GCJKPDLBMCJ.MOLMKCBPIAH;
		PMIFHILLFCF.transform.parent.gameObject.SetActive(value: true);
		KOHOOBALENF.FJNDJDPCFMI(PMIFHILLFCF, 1u, ODGJEMDOCFA, true);
		LOAACKJFAJN.text = KOMCKEPGAAF.MJIJPLDACEL(1u);
		ALECGJNLLNK.text = "<color=#FF5E41>" + 0 + "</color>/1";
		if (HMNCJIGLJNK || FCKEHKICBCN)
		{
			if (FCKEHKICBCN)
			{
				PMIFHILLFCF.transform.parent.gameObject.SetActive(value: false);
				ALECGJNLLNK.text = num2 + "/1";
				LOAACKJFAJN.KJKHOEOBEPE(JLDANEKNAAH: false);
				NGAHDLCHJLE.gameObject.SetActive(value: false);
				MFKJAPBBBAB.color = HOMJKCMHFCE.BNKHNBLJLLJ(GCJKPDLBMCJ.EEBMBHJBHII.IILPPJKCLIO, MFKJAPBBBAB.color.a);
				NAIBMBBMOOF.color = HOMJKCMHFCE.BNKHNBLJLLJ(GCJKPDLBMCJ.EEBMBHJBHII.IILPPJKCLIO, NAIBMBBMOOF.color.a);
				Sprite sprite = APCFNMEIDEM.JDOODAFMHIC(GCJKPDLBMCJ.EEBMBHJBHII.IHCHOJFOAAJ);
				GCLAMIDCKEG.sprite = sprite;
				DCLHIBHKHKB.text = GCJKPDLBMCJ.EEBMBHJBHII.MOLMKCBPIAH.EFBNCCHMFCE;
			}
			else if (HMNCJIGLJNK)
			{
				AKJNFCFCPAM = list.get_Item(0);
				KOHOOBALENF.FJNDJDPCFMI(PMIFHILLFCF, AKJNFCFCPAM.ABNCCEFKMDP, AKJNFCFCPAM.IJFOLBMLCGD, true);
				string text = MHCKECCEIAH.PKONEOBPEJM(list.Count);
				ALECGJNLLNK.text = text + "/1";
				LOAACKJFAJN.text = KOMCKEPGAAF.MJIJPLDACEL(AKJNFCFCPAM.CBLHHMLLKCE);
				NGAHDLCHJLE.gameObject.SetActive(AKJNFCFCPAM.OCPCPAPOHFG);
			}
		}
		IJMLIGLHBMD.sprite = APCFNMEIDEM.IEBFHBLONCB("Img_BreakNum" + AIHGJEJPJNN);
		for (int i = 1; i <= FNBFHDIFNGL.Count; i++)
		{
			int value = 0;
			if (i == AIHGJEJPJNN && AIHGJEJPJNN != ODGJEMDOCFA)
			{
				value = 1;
			}
			else if (i < AIHGJEJPJNN || AIHGJEJPJNN == ODGJEMDOCFA)
			{
				value = 2;
			}
			LuaBindingNew luaBindingNew = FNBFHDIFNGL.get_Item(i - 1);
			if (null != luaBindingNew && null != luaBindingNew.JOKJKBCBJAG("mAnimator_ProgressBarAfter"))
			{
				Animator animator = luaBindingNew.JOKJKBCBJAG("mAnimator_ProgressBarAfter") as Animator;
				if (animator != null)
				{
					animator.SetInteger("Level_Bar", value);
				}
			}
		}
		HJMCAHFHLBM(num == ODGJEMDOCFA);
		EBEKANKLNIF();
	}
}
