using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LAHMFOBEOJH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class EHPNEAJNHLC
	{
		public HLKFLFOGKJA tabItem;

		public LAHMFOBEOJH _003C_003E4__this;

		internal void NLJFGNKJLPI(PJOKPBJCEIJ.NEKNMNMDMGF contentType)
		{
			if (Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE((int)tabItem.BIHGBDDFFIH))
			{
				if (_003C_003E4__this.LDACHIEHMGH != null)
				{
					_003C_003E4__this.EBPOFLJGDIC.JDDIIOKDCEM(_003C_003E4__this.BMDAIMJLDDA, _003C_003E4__this.LDACHIEHMGH.IIOABMACGMK, MJCHDMEICGH: true);
				}
			}
			else
			{
				PJOKPBJCEIJ.CBFJGBPAGKE(contentType);
				_003C_003E4__this.BIOACNIEHNH(contentType);
				Singleton<MessageSystemEx>.Instance.SendMessage(301083u, LODPNJFOIBN.UIChrPowerUpPanelV3, tabItem.BNMGLCDJFAD());
			}
		}

		public EHPNEAJNHLC()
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
	private sealed class DLPALDGHEJF
	{
		public LAHMFOBEOJH _003C_003E4__this;

		public PJOKPBJCEIJ.NEKNMNMDMGF contentType;

		public bool needBlending;

		public DLPALDGHEJF()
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

		internal void PFOGDLIGEEN()
		{
			_003C_003E4__this.EGFDJLEJCOL(HAGLNLAFGNA: true);
			_003C_003E4__this.MLKMFMOKJNP(HAGLNLAFGNA: true);
			_003C_003E4__this.ENNLKKNAMON.get_Item(_003C_003E4__this.POHNNMKGDLE).FALCDMCOLAO();
			_003C_003E4__this.BDKPGNIDMIL();
			_003C_003E4__this.GNLMPLONGEA(HAGLNLAFGNA: false);
			_003C_003E4__this.GALCAOFLBBH(FMDHHEJLPML: true);
			if (contentType == PJOKPBJCEIJ.NEKNMNMDMGF.UIChrOverviewPanel)
			{
				PJOKPBJCEIJ.AGLCFCFLHEA(HAGLNLAFGNA: true);
			}
		}
	}

	[CompilerGenerated]
	private sealed class MPPPHOEHMAP
	{
		public Action cameraMoveEnd;

		public DLPALDGHEJF CS_0024_003C_003E8__locals1;

		public Action<object> _003C_003E9__2;

		internal void LLHBAGDIHNG(object o)
		{
			cameraMoveEnd();
		}

		public MPPPHOEHMAP()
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

		internal void OMHIPBKFMME(BKKAJGFFAHG barrackCameraOperate)
		{
			CS_0024_003C_003E8__locals1._003C_003E4__this.EGFDJLEJCOL(HAGLNLAFGNA: false);
			BarrackHelper.JPLAOKPLEJF.DECCGFMOFKA(barrackCameraOperate, !CS_0024_003C_003E8__locals1.needBlending);
			if (CS_0024_003C_003E8__locals1.needBlending)
			{
				float pBJNMIALFIJ = (float)((double)BarrackHelper.JPLAOKPLEJF.KLFHBMENDAD(barrackCameraOperate) + 0.4);
				CS_0024_003C_003E8__locals1._003C_003E4__this.CMLJNLFGHPF = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(pBJNMIALFIJ, (object o) =>
				{
					cameraMoveEnd();
				});
			}
			else
			{
				cameraMoveEnd();
			}
		}
	}

	private Dictionary<PJOKPBJCEIJ.NEKNMNMDMGF, HGIJGJADKDD> ENNLKKNAMON = new Dictionary<PJOKPBJCEIJ.NEKNMNMDMGF, HGIJGJADKDD>();

	private HGIJGJADKDD PEPPCLHCOKF;

	private Dictionary<PJOKPBJCEIJ.NEKNMNMDMGF, HLKFLFOGKJA> HBGEGDEBLMF = new Dictionary<PJOKPBJCEIJ.NEKNMNMDMGF, HLKFLFOGKJA>();

	private HLKFLFOGKJA LDACHIEHMGH;

	private KIBBHKACAFD FGPCEGHHOOO;

	public EOICOPLMKAL EPKCNLCKBAA;

	public PCODPEIDJAH MJIOEDAMNJH;

	private CALCBGMAOGP HPBCAMGEABA;

	private Canvas MMBDAOJIBDL;

	public bool NEIEJBPNNHC;

	private bool AFJBHENALFN;

	private PJOKPBJCEIJ.NEKNMNMDMGF POHNNMKGDLE;

	private PJOKPBJCEIJ.NEKNMNMDMGF GIEGOAAIPBO;

	public int BNGBDKFKIFH;

	public int BFINPLPAOON;

	private AJKNCHEJGEA CMLJNLFGHPF;

	private AJKNCHEJGEA HAJFPLGGHCC;

	public bool FOONEFDNIBD;

	public bool NDEHCNHCAEP;

	public bool AOGKEKFMLHP;

	private uint DOPPICAPKOJ;

	private ELFHGMIKNKC LPIGHDCKCBB;

	private bool MMNOGJFAOEI;

	private object LCHDHKPOFMB;

	private static Dictionary<PJOKPBJCEIJ.NEKNMNMDMGF, Dictionary<PJOKPBJCEIJ.NEKNMNMDMGF, BKKAJGFFAHG>> DOHNNGDBPKF = new Dictionary<PJOKPBJCEIJ.NEKNMNMDMGF, Dictionary<PJOKPBJCEIJ.NEKNMNMDMGF, BKKAJGFFAHG>>
	{
		{
			PJOKPBJCEIJ.NEKNMNMDMGF.UIChrOverviewPanel,
			new Dictionary<PJOKPBJCEIJ.NEKNMNMDMGF, BKKAJGFFAHG>
			{
				{
					PJOKPBJCEIJ.NEKNMNMDMGF.UIChrStageUpPanel,
					BKKAJGFFAHG.OverviewToGrade
				},
				{
					PJOKPBJCEIJ.NEKNMNMDMGF.UIChrTalentPanel,
					BKKAJGFFAHG.OverviewToTalentTree
				}
			}
		},
		{
			PJOKPBJCEIJ.NEKNMNMDMGF.UIChrStageUpPanel,
			new Dictionary<PJOKPBJCEIJ.NEKNMNMDMGF, BKKAJGFFAHG>
			{
				{
					PJOKPBJCEIJ.NEKNMNMDMGF.UIChrOverviewPanel,
					BKKAJGFFAHG.GradeToOverview
				},
				{
					PJOKPBJCEIJ.NEKNMNMDMGF.UIChrTalentPanel,
					BKKAJGFFAHG.GradeToTalentTree
				}
			}
		},
		{
			PJOKPBJCEIJ.NEKNMNMDMGF.UIChrTalentPanel,
			new Dictionary<PJOKPBJCEIJ.NEKNMNMDMGF, BKKAJGFFAHG>
			{
				{
					PJOKPBJCEIJ.NEKNMNMDMGF.UIChrOverviewPanel,
					BKKAJGFFAHG.TalentTreeToOverview
				},
				{
					PJOKPBJCEIJ.NEKNMNMDMGF.UIChrStageUpPanel,
					BKKAJGFFAHG.TalentTreeToGrade
				}
			}
		}
	};

	public bool OIELBIDIANI;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton OMBLGEKENFA;

	private GFButton EOEFCKDNDBN;

	private ScrollListChild PGDGAFBNIPD;

	private RectTransform DGNLMNNEDDP;

	private RectTransform OHNHEMCCPMO;

	private RectTransform ECIFKJPJFMH;

	private RectTransform DGFCKADBGDL;

	private GFButton OEHFEGDHIBB;

	private GFButton GOBJDDJFKMG;

	private Button JAILEGEKDNG;

	private Button CDEPHLPOLII;

	private Image COKLBIDBOBB;

	private Image AIKJDEEDLFJ;

	private RectTransform LCPALPCKOJN;

	private RectTransform NHLNEHOFMHE;

	private RectTransform HMFCJOEIOIM;

	private TouchPad FPKBBHPOEKB;

	private Animator KNLOEPNJDIK;

	private Animator ONLIOHFNHKP;

	private GFButton HKOJPDINBFE;

	private ScrollListChild CDEOPOKILPA;

	private ScrollListChild MNLMBLLNAED;

	private ScrollListChild AEMDBFPPLGH;

	private RectTransform BMDAIMJLDDA;

	public TouchPad OMBCCPBHLBA => FPKBBHPOEKB;

	protected override void BLCJCOKPOPD()
	{
		PJOKPBJCEIJ.CBFJGBPAGKE(GIEGOAAIPBO);
		NEIEJBPNNHC = true;
	}

	[CompilerGenerated]
	private void DCMCNEJOMLB(PAKFDMOIIFN BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = -128;
		/*Error near IL_0004: Unknown opcode: 0xAB*/;
	}

	[CompilerGenerated]
	private unsafe void KMNODGDNNNE(object BPNAMLNEDMJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(float*)checked((sbyte)(*unchecked((nint*)(nint)/*Error near IL_0003: Stack underflow*/)));
		/*Error near IL_0005: Invalid branch target*/;
	}

	protected unsafe override void HEIOIBOCHLK()
	{
		if (NDEHCNHCAEP)
		{
			OIELBIDIANI = false;
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.7f, (object BPNAMLNEDMJ) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = *(float*)checked((sbyte)(*unchecked((nint*)(nint)/*Error near IL_0003: Stack underflow*/)));
				/*Error near IL_0005: Invalid branch target*/;
			});
		}
		else
		{
			OIELBIDIANI = true;
		}
		HEIOIBOCHLK(CCJIGFFJDJF: true, PPLFPJKCCOJ: true);
	}

	protected void COEDOFKFFCO()
	{
		List<PJOKPBJCEIJ.NEKNMNMDMGF> list = new List<PJOKPBJCEIJ.NEKNMNMDMGF>
		{
			PJOKPBJCEIJ.NEKNMNMDMGF.UIChrOverviewPanel,
			PJOKPBJCEIJ.NEKNMNMDMGF.UIChrStageUpPanel,
			PJOKPBJCEIJ.NEKNMNMDMGF.UIChrTalentPanel
		};
		for (int i = 0; i <= list.Count - 1; i++)
		{
			EHPNEAJNHLC CS_0024_003C_003E8__locals11 = new EHPNEAJNHLC();
			CS_0024_003C_003E8__locals11._003C_003E4__this = this;
			PJOKPBJCEIJ.NEKNMNMDMGF nEKNMNMDMGF = list.get_Item(i);
			CS_0024_003C_003E8__locals11.tabItem = new HLKFLFOGKJA(PGDGAFBNIPD.GHHMGPGKEBD());
			CS_0024_003C_003E8__locals11.tabItem.BIPHEMFGAFD(nEKNMNMDMGF, (PJOKPBJCEIJ.NEKNMNMDMGF contentType) =>
			{
				if (Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE((int)CS_0024_003C_003E8__locals11.tabItem.BIHGBDDFFIH))
				{
					if (CS_0024_003C_003E8__locals11._003C_003E4__this.LDACHIEHMGH != null)
					{
						CS_0024_003C_003E8__locals11._003C_003E4__this.EBPOFLJGDIC.JDDIIOKDCEM(CS_0024_003C_003E8__locals11._003C_003E4__this.BMDAIMJLDDA, CS_0024_003C_003E8__locals11._003C_003E4__this.LDACHIEHMGH.IIOABMACGMK, MJCHDMEICGH: true);
					}
				}
				else
				{
					PJOKPBJCEIJ.CBFJGBPAGKE(contentType);
					CS_0024_003C_003E8__locals11._003C_003E4__this.BIOACNIEHNH(contentType);
					Singleton<MessageSystemEx>.Instance.SendMessage(301083u, LODPNJFOIBN.UIChrPowerUpPanelV3, CS_0024_003C_003E8__locals11.tabItem.BNMGLCDJFAD());
				}
			});
			HBGEGDEBLMF.Add(nEKNMNMDMGF, CS_0024_003C_003E8__locals11.tabItem);
		}
	}

	protected void FOJHKFIAEMA(bool PPLFPJKCCOJ = true)
	{
		PJOKPBJCEIJ.NEKNMNMDMGF nEKNMNMDMGF = PJOKPBJCEIJ.AEAHGPBICAB();
		if (nEKNMNMDMGF == PJOKPBJCEIJ.NEKNMNMDMGF.None && GIEGOAAIPBO != nEKNMNMDMGF)
		{
			nEKNMNMDMGF = GIEGOAAIPBO;
		}
		Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.Barrack);
		NEIEJBPNNHC = false;
		Singleton<KPAPOJAFCEN>.Instance.OEEGIHNKBGK(ECACABAAFDJ: true);
		FPGAOOJCGCC();
		KJLEAABBGKH();
		HEIOIBOCHLK(CCJIGFFJDJF: false, PPLFPJKCCOJ);
		if (nEKNMNMDMGF == PJOKPBJCEIJ.NEKNMNMDMGF.None)
		{
			BIOACNIEHNH(PJOKPBJCEIJ.NEKNMNMDMGF.UIChrOverviewPanel, HPMKKJHLDFO: false);
		}
		else
		{
			BIOACNIEHNH(nEKNMNMDMGF, HPMKKJHLDFO: false);
		}
		PJOKPBJCEIJ.CBFJGBPAGKE();
		PEPPCLHCOKF?.IMMBAAMFMKB();
		if (PJOKPBJCEIJ.FNNMFMEDHIM() == PJOKPBJCEIJ.IBHEFAGGOHF.UIGachaPreview)
		{
			PJOKPBJCEIJ.AGLCFCFLHEA(HAGLNLAFGNA: true);
		}
	}

	protected override void CBNHIAGIGNK()
	{
		LPIGHDCKCBB?.OFCHJEBIIKP();
		foreach (KeyValuePair<PJOKPBJCEIJ.NEKNMNMDMGF, HGIJGJADKDD> item in ENNLKKNAMON)
		{
			item.Value.CBNHIAGIGNK(NOIAGHPCDMI: true);
		}
		MLKMFMOKJNP(HAGLNLAFGNA: false, KDEMCFDLELJ: true, NEOPMLKIEEF: true);
	}

	private void ANEHBNHOPKL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		ANEHBNHOPKL();
	}

	private void BDKPGNIDMIL()
	{
		if (GIEGOAAIPBO == PJOKPBJCEIJ.NEKNMNMDMGF.UIChrTalentPanel)
		{
			ENNLKKNAMON.get_Item(GIEGOAAIPBO).HEIOIBOCHLK(PJOKPBJCEIJ.FNNMFMEDHIM() == PJOKPBJCEIJ.IBHEFAGGOHF.UIGachaPreview);
		}
		else
		{
			ENNLKKNAMON.get_Item(GIEGOAAIPBO).HEIOIBOCHLK();
		}
	}

	[CompilerGenerated]
	private void FEDLFGLDEBN(PAKFDMOIIFN BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = -105;
		/*Error near IL_0004: Unknown opcode: 0xAB*/;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		COEDOFKFFCO();
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = FENJIAHOIMJ;
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN).onClick = ANEHBNHOPKL;
		MHCKECCEIAH.DCCGIKDBLPO(HKOJPDINBFE).onClick = AGADPGEMEPL;
		MHCKECCEIAH.DCCGIKDBLPO(OEHFEGDHIBB).onClick = (GameObject BPHHALPPCME) =>
		{
			MGOPHNFALDN(GNNMPHMIFFF: false);
		};
		MHCKECCEIAH.DCCGIKDBLPO(GOBJDDJFKMG).onClick = (GameObject BPHHALPPCME) =>
		{
			MGOPHNFALDN();
		};
		NEIEJBPNNHC = false;
		BarrackHelper.JPLAOKPLEJF.BKLFACCKGDF(HAGLNLAFGNA: false);
		PJOKPBJCEIJ.ICDKOAKFLGO(PJOKPBJCEIJ.IBHEFAGGOHF.UIChrOverview);
		if (LCHDHKPOFMB is PKEMFFJHEPD pKEMFFJHEPD)
		{
			FOONEFDNIBD = pKEMFFJHEPD.FOONEFDNIBD;
			NDEHCNHCAEP = pKEMFFJHEPD.NDEHCNHCAEP;
		}
		if (FOONEFDNIBD)
		{
			Singleton<AOBGNMCNGKP>.Instance.FPOLHIKDPCK();
			BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.ANIGOFMDJNJ(IMBDBDFDNLH: true);
		}
		else
		{
			BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.JHPBCEBBOJJ();
		}
		if (LCHDHKPOFMB is int[] array)
		{
			if (array.Length > 1 && array[1] != 1)
			{
				PJOKPBJCEIJ.CBFJGBPAGKE();
			}
			if (array.Length > 1)
			{
				switch ((PJOKPBJCEIJ.IBHEFAGGOHF)array[1])
				{
				case PJOKPBJCEIJ.IBHEFAGGOHF.UIGachaPreview:
					BNGBDKFKIFH = array[2];
					BFINPLPAOON = array[0];
					EPKCNLCKBAA = Singleton<JPNCPBHPNLA>.Instance.IKJBAPAJMNH(array[0]);
					break;
				case PJOKPBJCEIJ.IBHEFAGGOHF.UIBpClothes:
				case PJOKPBJCEIJ.IBHEFAGGOHF.UIShopClothes:
				case PJOKPBJCEIJ.IBHEFAGGOHF.UIClothesPreview:
					EPKCNLCKBAA = Singleton<JPNCPBHPNLA>.Instance.JDDCMJIBDFD(array[0], GLOELFEHPNK: true);
					break;
				case PJOKPBJCEIJ.IBHEFAGGOHF.UIChrOverview:
					Singleton<KPAPOJAFCEN>.Instance.IFCMBCDCDEO();
					EPKCNLCKBAA = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(array[0]);
					if (EPKCNLCKBAA == null)
					{
						EPKCNLCKBAA = Singleton<JPNCPBHPNLA>.Instance.EGJIMMJDCPM();
					}
					break;
				}
				PJOKPBJCEIJ.ICDKOAKFLGO((PJOKPBJCEIJ.IBHEFAGGOHF)array[1]);
			}
		}
		else if (Singleton<KPAPOJAFCEN>.Instance.AOGLCINKCFP == 0L || Singleton<JPNCPBHPNLA>.Instance.MLDLCHMLBNA(Singleton<KPAPOJAFCEN>.Instance.AOGLCINKCFP) == null)
		{
			EPKCNLCKBAA = Singleton<JPNCPBHPNLA>.Instance.EGJIMMJDCPM();
			List<EOICOPLMKAL> list = Singleton<JPNCPBHPNLA>.Instance.CPLIINGDIPN();
			if (list.Count > 0)
			{
				EPKCNLCKBAA = list.get_Item(0);
			}
		}
		else
		{
			IJEFBFBKDCG();
		}
		MJIOEDAMNJH = EPKCNLCKBAA.GOPBIHCCKAD;
		if (PJOKPBJCEIJ.FNNMFMEDHIM() == PJOKPBJCEIJ.IBHEFAGGOHF.UIChrBattlePass)
		{
			PJOKPBJCEIJ.EMLLKGHJHNN = false;
		}
		LuaBindingNew component = DGFCKADBGDL.GetComponent<LuaBindingNew>();
		component.PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_LT, LCPALPCKOJN);
		component.PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_RT, NHLNEHOFMHE);
		EJHFIKILGHD();
		BKLNOBHICGJ();
		EBPOFLJGDIC.MANDOPDKCMK(OLNJLCGMCGL: false);
		BarrackHelper.JPDJAOLLJPE.JGILMGLBKIK(HBEMDBMDAOB: false);
	}

	protected override void CGECMKLPJAO()
	{
		AKHFMIBBBKO();
		FPGAOOJCGCC();
		PELLPNAAIFC(GIEGOAAIPBO != PJOKPBJCEIJ.NEKNMNMDMGF.UIChrOverviewPanel);
		PEPPCLHCOKF?.CGECMKLPJAO();
	}

	private void MGOPHNFALDN(bool GNNMPHMIFFF = true)
	{
		Singleton<KPAPOJAFCEN>.Instance.CCJIGFFJDJF = GIEGOAAIPBO == PJOKPBJCEIJ.NEKNMNMDMGF.UIChrOverviewPanel && !AFJBHENALFN;
		if (GNNMPHMIFFF)
		{
			Singleton<KPAPOJAFCEN>.Instance.KEGMCEPFHGI((PAKFDMOIIFN BPHHALPPCME) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = -105;
				/*Error near IL_0004: Unknown opcode: 0xAB*/;
			});
		}
		else
		{
			Singleton<KPAPOJAFCEN>.Instance.HIBNODEEAMA((PAKFDMOIIFN BPHHALPPCME) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = -105;
				/*Error near IL_0004: Unknown opcode: 0xAB*/;
			});
		}
		PJOKPBJCEIJ.FIIGFMKMLMK(BBBNMHJHDJO.Base);
		PEPPCLHCOKF?.MGOPHNFALDN(GNNMPHMIFFF);
		IJEFBFBKDCG();
		PEPPCLHCOKF?.PEFPIKNIMCM();
		EGFDJLEJCOL(HAGLNLAFGNA: false);
		HAJFPLGGHCC = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.2f, (object BPHHALPPCME) =>
		{
			EGFDJLEJCOL(HAGLNLAFGNA: true);
		});
	}

	public void MLKMFMOKJNP(bool HAGLNLAFGNA, bool KDEMCFDLELJ = false, bool NEOPMLKIEEF = false)
	{
		if (KDEMCFDLELJ)
		{
			JCAGGFOAOOJ(KNLOEPNJDIK, HAGLNLAFGNA);
		}
		if (NEOPMLKIEEF)
		{
			JCAGGFOAOOJ(ONLIOHFNHKP, HAGLNLAFGNA);
		}
		if (PEPPCLHCOKF != null)
		{
			JCAGGFOAOOJ(PEPPCLHCOKF.HIPIJIIHMJH(), HAGLNLAFGNA);
		}
	}

	public void ANEHBNHOPKL(GameObject PJIBLJBPEAO = null)
	{
		PJOKPBJCEIJ.DIOKCGDFONC();
		PJOKPBJCEIJ.CBFJGBPAGKE();
		Singleton<KPAPOJAFCEN>.Instance.IFCMBCDCDEO();
		Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
	}

	private void MFIGKICNJOP()
	{
		KIBBHKACAFD kIBBHKACAFD = Singleton<KPAPOJAFCEN>.Instance.HAFOJLFGHPJ;
		if (Singleton<KPAPOJAFCEN>.Instance.AOGLCINKCFP == EPKCNLCKBAA.IHCHOJFOAAJ && kIBBHKACAFD?.LLJMDMEOLKJ != null && kIBBHKACAFD.LLJMDMEOLKJ.activeSelf && Singleton<KPAPOJAFCEN>.Instance.CCJIGFFJDJF)
		{
			kIBBHKACAFD.FJCKNDEFDKB(KGLHBNLBMMA: false);
			kIBBHKACAFD.FJCKNDEFDKB(KGLHBNLBMMA: true);
			Singleton<KPAPOJAFCEN>.Instance.CCJIGFFJDJF = false;
		}
		PJOKPBJCEIJ.IBHEFAGGOHF iBHEFAGGOHF = PJOKPBJCEIJ.FNNMFMEDHIM();
		if (iBHEFAGGOHF == PJOKPBJCEIJ.IBHEFAGGOHF.UIGachaPreview || iBHEFAGGOHF == PJOKPBJCEIJ.IBHEFAGGOHF.UIChrBattlePass || iBHEFAGGOHF == PJOKPBJCEIJ.IBHEFAGGOHF.UIChrBattlePassCollection || PJOKPBJCEIJ.GLNKDNMBJPN)
		{
			Singleton<KPAPOJAFCEN>.Instance.CDODJDILIDJ(EPKCNLCKBAA, null, LIIDBBPNFOI: false);
		}
		else
		{
			Singleton<KPAPOJAFCEN>.Instance.CDODJDILIDJ(EPKCNLCKBAA);
		}
	}

	private void KMMJMDNPABH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!(DKMPBDOFJNA.NGKDJOAJPGD is bool flag))
		{
			return;
		}
		PJOKPBJCEIJ.AGLCFCFLHEA();
		if (flag)
		{
			Singleton<KPAPOJAFCEN>.Instance.KEGMCEPFHGI((PAKFDMOIIFN BPHHALPPCME) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = -128;
				/*Error near IL_0004: Unknown opcode: 0xAB*/;
			});
		}
		else
		{
			Singleton<KPAPOJAFCEN>.Instance.HIBNODEEAMA((PAKFDMOIIFN BPHHALPPCME) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = -128;
				/*Error near IL_0004: Unknown opcode: 0xAB*/;
			});
		}
		PJOKPBJCEIJ.FIIGFMKMLMK(BBBNMHJHDJO.Base);
		Singleton<KPAPOJAFCEN>.Instance.OMKLOEPJDKP();
	}

	protected void HEIOIBOCHLK(bool CCJIGFFJDJF, bool PPLFPJKCCOJ)
	{
		Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.Barrack);
		(Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE(OPAIOHOAACK.Barrack) as PLDJEJPNAMB)?.FCHGPGONDMM(KGLHBNLBMMA: true, PLDJEJPNAMB.KEFDPJLHFCE.Barrack);
		Singleton<KPAPOJAFCEN>.Instance.CCJIGFFJDJF = CCJIGFFJDJF;
		Singleton<KOOODOBOGBA>.Instance.OFGMEIJKOIF.HCLHKANHJGB.KJKHOEOBEPE(JLDANEKNAAH: true);
		MFIGKICNJOP();
		if (PEPPCLHCOKF != null && LDACHIEHMGH != null)
		{
			LDACHIEHMGH.NKKEJDKGIKJ(DOPNDNCHIAB: true);
			EBPOFLJGDIC.JDDIIOKDCEM(BMDAIMJLDDA, LDACHIEHMGH.IIOABMACGMK, MJCHDMEICGH: true);
		}
		if (PPLFPJKCCOJ)
		{
			BIOACNIEHNH(PJOKPBJCEIJ.NEKNMNMDMGF.UIChrOverviewPanel, HPMKKJHLDFO: false);
			if (FOONEFDNIBD)
			{
				ENNLKKNAMON.get_Item(PJOKPBJCEIJ.NEKNMNMDMGF.UIChrOverviewPanel).OJGBGBJAKBO(NMBFAHLNFFF: true, MOBMFPEBLLF: false);
			}
		}
		if (!FOONEFDNIBD)
		{
			if (NDEHCNHCAEP)
			{
				ENNLKKNAMON.get_Item(PJOKPBJCEIJ.NEKNMNMDMGF.UIChrOverviewPanel).OJGBGBJAKBO(NMBFAHLNFFF: false, MOBMFPEBLLF: true);
			}
			else
			{
				PJOKPBJCEIJ.FIIGFMKMLMK(BBBNMHJHDJO.Base, HPMKKJHLDFO: false);
			}
		}
		FPGAOOJCGCC();
		Singleton<KPAPOJAFCEN>.Instance.OEEGIHNKBGK(ECACABAAFDJ: true);
		KOHOOBALENF.LDKOOJIPNPH();
		if (!FOONEFDNIBD)
		{
			MLKMFMOKJNP(HAGLNLAFGNA: true, KDEMCFDLELJ: true);
		}
	}

	public void CMOPPPLIABL()
	{
		foreach (KeyValuePair<PJOKPBJCEIJ.NEKNMNMDMGF, HLKFLFOGKJA> item in HBGEGDEBLMF)
		{
			item.Value.AGHHMENBCAK(!AFJBHENALFN);
		}
		PGDGAFBNIPD.KJKHOEOBEPE(!AFJBHENALFN);
		if (ENNLKKNAMON.ContainsKey(PJOKPBJCEIJ.NEKNMNMDMGF.UIChrOverviewPanel))
		{
			(ENNLKKNAMON.get_Item(PJOKPBJCEIJ.NEKNMNMDMGF.UIChrOverviewPanel) as HDJPEECPMEI).HFBOALFIJME(!AFJBHENALFN);
		}
		FPGAOOJCGCC();
	}

	public void IJEFBFBKDCG()
	{
		uint num = (uint)BarrackHelper.JNODPEICECO.AOGLCINKCFP;
		if (num == 0)
		{
			return;
		}
		AFJBHENALFN = Singleton<JPNCPBHPNLA>.Instance.DLHPIHMPJFI(num) == null && PJOKPBJCEIJ.FNNMFMEDHIM() != PJOKPBJCEIJ.IBHEFAGGOHF.UIGachaPreview;
		if (PJOKPBJCEIJ.FNNMFMEDHIM() == PJOKPBJCEIJ.IBHEFAGGOHF.UIGachaPreview)
		{
			EPKCNLCKBAA = Singleton<JPNCPBHPNLA>.Instance.IKJBAPAJMNH(BFINPLPAOON);
		}
		else if (PJOKPBJCEIJ.GLNKDNMBJPN)
		{
			EPKCNLCKBAA = Singleton<JPNCPBHPNLA>.Instance.IKJBAPAJMNH(PJOKPBJCEIJ.CJBEEFOKOJB);
		}
		else if (AFJBHENALFN)
		{
			if (!Singleton<JPNCPBHPNLA>.Instance.LDMMHBGKLHF(num))
			{
				EPKCNLCKBAA = Singleton<JPNCPBHPNLA>.Instance.EDIDLJDOPMF(num);
			}
			else
			{
				EPKCNLCKBAA = new EOICOPLMKAL().PKBKGFGNFBL(num);
			}
		}
		else
		{
			EPKCNLCKBAA = Singleton<JPNCPBHPNLA>.Instance.DLHPIHMPJFI(num);
		}
		MJIOEDAMNJH = EPKCNLCKBAA.GOPBIHCCKAD;
	}

	private void DLMBINAIEIB()
	{
		if (Singleton<KOOODOBOGBA>.Instance.LIMOMLFDKAH() == this)
		{
			Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(3, (object BPHHALPPCME) =>
			{
				PJOKPBJCEIJ.AGLCFCFLHEA(LKBDJKAPIIH());
				ALNPJLAMFAE();
			});
		}
	}

	private void BNEIFCFMJPP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!(DKMPBDOFJNA.PGLIFEADPLM is AnimatorStateInfo animatorStateInfo) || Singleton<KOOODOBOGBA>.Instance.LIMOMLFDKAH() != this)
		{
			return;
		}
		if (animatorStateInfo.IsName("BarrackIdle"))
		{
			if (GIEGOAAIPBO == PJOKPBJCEIJ.NEKNMNMDMGF.UIChrTalentPanel)
			{
				PJOKPBJCEIJ.AGLCFCFLHEA();
			}
			if (GIEGOAAIPBO == PJOKPBJCEIJ.NEKNMNMDMGF.UIChrStageUpPanel)
			{
				PJOKPBJCEIJ.AGLCFCFLHEA();
			}
		}
		ALNPJLAMFAE();
	}

	private void LELHJCJLEHL()
	{
		PJOKPBJCEIJ.NEKNMNMDMGF nEKNMNMDMGF = PJOKPBJCEIJ.AEAHGPBICAB();
		if (nEKNMNMDMGF != PJOKPBJCEIJ.NEKNMNMDMGF.None && nEKNMNMDMGF != GIEGOAAIPBO)
		{
			BIOACNIEHNH(nEKNMNMDMGF, !MMNOGJFAOEI);
			PJOKPBJCEIJ.CBFJGBPAGKE();
		}
		else if (PEPPCLHCOKF == null)
		{
			BIOACNIEHNH(PJOKPBJCEIJ.NEKNMNMDMGF.UIChrOverviewPanel);
		}
	}

	private void AKHFMIBBBKO()
	{
		foreach (KeyValuePair<PJOKPBJCEIJ.NEKNMNMDMGF, HLKFLFOGKJA> item in HBGEGDEBLMF)
		{
			HLKFLFOGKJA value = item.Value;
			int num = 0;
			bool flag = !AFJBHENALFN;
			bool flag2 = PJOKPBJCEIJ.FNNMFMEDHIM() == PJOKPBJCEIJ.IBHEFAGGOHF.UIGachaPreview;
			if (value.BAHMLNBGDEE == PJOKPBJCEIJ.NEKNMNMDMGF.UIChrOverviewPanel)
			{
				if (!flag2)
				{
					if (flag)
					{
						num = Singleton<KOBBPNOHLFJ>.Instance.DELHDAAOGJI(EPKCNLCKBAA.HOHEFNPLCLH, EPKCNLCKBAA.OMPKIALFHKL);
						if (EPKCNLCKBAA.GOOJKACKHMK != null)
						{
							num += EPKCNLCKBAA.GOOJKACKHMK.NLDIHLEBACJ();
						}
						if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.GundetailWeaponpart))
						{
							num += Singleton<JPNCPBHPNLA>.Instance.ELOHFPJBFPL(EPKCNLCKBAA);
						}
						num += Singleton<IPOOJMGOLIE>.Instance.FNEFIGIFGAO(EPKCNLCKBAA.OMPKIALFHKL);
						if (Singleton<HGEHPKLBIDM>.Instance.FLHJDEMNJOP(EPKCNLCKBAA.OMPKIALFHKL) && Singleton<HGEHPKLBIDM>.Instance.IAJEAFBLOHF())
						{
							num++;
						}
						if (Singleton<CPEBOKAGMIK>.Instance.PDAIDFFEFFF((uint)EPKCNLCKBAA.IHCHOJFOAAJ))
						{
							num++;
						}
					}
					else
					{
						num = Singleton<JPNCPBHPNLA>.Instance.BDHCIDKGAEF(EPKCNLCKBAA.GOPBIHCCKAD);
					}
					if (ENNLKKNAMON.ContainsKey(PJOKPBJCEIJ.NEKNMNMDMGF.UIChrOverviewPanel) && ENNLKKNAMON.get_Item(PJOKPBJCEIJ.NEKNMNMDMGF.UIChrOverviewPanel) is HDJPEECPMEI hDJPEECPMEI)
					{
						num += (int)hDJPEECPMEI.MAIFJPCNBGP();
					}
				}
			}
			else if (value.BAHMLNBGDEE == PJOKPBJCEIJ.NEKNMNMDMGF.UIChrStageUpPanel)
			{
				if (flag && !flag2)
				{
					num = Singleton<JPNCPBHPNLA>.Instance.MMOOLEBAIPI(EPKCNLCKBAA);
				}
			}
			else if (value.BAHMLNBGDEE == PJOKPBJCEIJ.NEKNMNMDMGF.UIChrTalentPanel && flag && !flag2 && Singleton<IPOOJMGOLIE>.Instance.OBOKDBGKPAL((uint)EPKCNLCKBAA.IHCHOJFOAAJ))
			{
				num++;
			}
			value.MAIFJPCNBGP(num > 0);
		}
	}

	private void EJOCEMALLCP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!(DKMPBDOFJNA.NGKDJOAJPGD is object[] array) || array.Length == 0 || !(array[0] is PJOKPBJCEIJ.NEKNMNMDMGF bAHMLNBGDEE))
		{
			return;
		}
		bool flag = default;
		int num;
		if (array.Length > 1)
		{
			object obj;
			if ((obj = array[1]) is bool)
			{
				flag = (bool)obj;
				num = 1;
			}
			else
			{
				num = 0;
			}
		}
		else
		{
			num = 0;
		}
		MMNOGJFAOEI = (byte)((uint)num & (flag ? 1u : 0u)) != 0;
		PJOKPBJCEIJ.CBFJGBPAGKE(bAHMLNBGDEE);
	}

	[CompilerGenerated]
	private unsafe void ACPJFEPANOP(object BPNAMLNEDMJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(float*)checked((sbyte)(*unchecked((nint*)(nint)/*Error near IL_0003: Stack underflow*/)));
		/*Error near IL_0005: Invalid branch target*/;
	}

	private void EGFDJLEJCOL(bool HAGLNLAFGNA)
	{
		OEHFEGDHIBB.interactable = HAGLNLAFGNA;
		GOBJDDJFKMG.interactable = HAGLNLAFGNA;
	}

	protected unsafe override void CADMIGPKNIM()
	{
		if (GIEGOAAIPBO == PJOKPBJCEIJ.NEKNMNMDMGF.UIChrStageUpPanel)
		{
			FOJHKFIAEMA(PPLFPJKCCOJ: false);
			return;
		}
		if (PJOKPBJCEIJ.FFNEGJMKDPD)
		{
			BNGBDKFKIFH = -1;
			BFINPLPAOON = (int)PJOKPBJCEIJ.CEODOBPNNNB;
			EPKCNLCKBAA = Singleton<JPNCPBHPNLA>.Instance.IKJBAPAJMNH(PJOKPBJCEIJ.CEODOBPNNNB);
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.2f);
		}
		Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.Barrack);
		if (EPKCNLCKBAA == null)
		{
			EPKCNLCKBAA = Singleton<JPNCPBHPNLA>.Instance.EGJIMMJDCPM();
			MJIOEDAMNJH = EPKCNLCKBAA.GOPBIHCCKAD;
		}
		else
		{
			IJEFBFBKDCG();
			if (!PJOKPBJCEIJ.GLNKDNMBJPN)
			{
				MFIGKICNJOP();
			}
		}
		PEPPCLHCOKF?.CADMIGPKNIM();
		LELHJCJLEHL();
		FPGAOOJCGCC();
		Singleton<KPAPOJAFCEN>.Instance.OEEGIHNKBGK(ECACABAAFDJ: true);
		if (GIEGOAAIPBO == PJOKPBJCEIJ.NEKNMNMDMGF.UIChrOverviewPanel)
		{
			if (!PJOKPBJCEIJ.GLNKDNMBJPN)
			{
				ENNLKKNAMON.get_Item(PJOKPBJCEIJ.NEKNMNMDMGF.UIChrOverviewPanel).OJGBGBJAKBO(NMBFAHLNFFF: false, MOBMFPEBLLF: true);
			}
			OIELBIDIANI = false;
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.8f, (object BPNAMLNEDMJ) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = *(float*)checked((sbyte)(*unchecked((nint*)(nint)/*Error near IL_0003: Stack underflow*/)));
				/*Error near IL_0005: Invalid branch target*/;
			});
		}
		else
		{
			DLMBINAIEIB();
		}
		if (GIEGOAAIPBO == PJOKPBJCEIJ.NEKNMNMDMGF.UIChrTalentPanel)
		{
			PJOKPBJCEIJ.AGLCFCFLHEA();
		}
		if (PJOKPBJCEIJ.FNNMFMEDHIM() == PJOKPBJCEIJ.IBHEFAGGOHF.UIGachaPreview)
		{
			PJOKPBJCEIJ.AGLCFCFLHEA(HAGLNLAFGNA: true);
		}
		if (!FOONEFDNIBD && !PJOKPBJCEIJ.GLNKDNMBJPN)
		{
			MLKMFMOKJNP(HAGLNLAFGNA: true, KDEMCFDLELJ: true);
		}
		GNLMPLONGEA(HAGLNLAFGNA: false);
	}

	private void FKOIGEMLJEB(PAKFDMOIIFN IDFFHLDMBCL)
	{
		IJEFBFBKDCG();
		CMOPPPLIABL();
		FGPCEGHHOOO = IDFFHLDMBCL as KIBBHKACAFD;
		AKHFMIBBBKO();
		if (FGPCEGHHOOO != null && FGPCEGHHOOO.LLJMDMEOLKJ != null)
		{
			FGPCEGHHOOO.FJCKNDEFDKB(KGLHBNLBMMA: true);
			DLMBINAIEIB();
		}
	}

	[CompilerGenerated]
	private void CAFEPBOLCFI(GameObject BPHHALPPCME)
	{
		MGOPHNFALDN();
	}

	protected override float GOHGCLHMAKJ()
	{
		if (GIEGOAAIPBO == PJOKPBJCEIJ.NEKNMNMDMGF.UIChrOverviewPanel)
		{
			return 0f;
		}
		return base.GOHGCLHMAKJ();
	}

	private void JHLKELCCCPL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		foreach (KeyValuePair<PJOKPBJCEIJ.NEKNMNMDMGF, HGIJGJADKDD> item in ENNLKKNAMON)
		{
			item.Value.JHLKELCCCPL();
		}
	}

	protected override void MHEEICBDOEE()
	{
		foreach (KeyValuePair<PJOKPBJCEIJ.NEKNMNMDMGF, HGIJGJADKDD> item in ENNLKKNAMON)
		{
			item.Value.MHEEICBDOEE();
		}
	}

	private void GALCAOFLBBH(bool FMDHHEJLPML)
	{
		foreach (KeyValuePair<PJOKPBJCEIJ.NEKNMNMDMGF, HLKFLFOGKJA> item in HBGEGDEBLMF)
		{
			if (FMDHHEJLPML)
			{
				item.Value.CPAPOBALMFM(OKOFJJMGFKA: true);
			}
			else
			{
				item.Value.CPAPOBALMFM(GIEGOAAIPBO == item.Key);
			}
		}
	}

	private void FPGAOOJCGCC()
	{
		foreach (KeyValuePair<PJOKPBJCEIJ.NEKNMNMDMGF, HLKFLFOGKJA> item in HBGEGDEBLMF)
		{
			item.Value.MKODDEKHALE();
		}
	}

	private void DLODMMBEMDK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA.NGKDJOAJPGD is bool nGADOECMJMP)
		{
			DLODMMBEMDK(nGADOECMJMP);
		}
	}

	protected override float JOAAKFCOFED()
	{
		if (PJOKPBJCEIJ.MGJHPBMEPGL)
		{
			PJOKPBJCEIJ.MGJHPBMEPGL = false;
			return 0.01f;
		}
		return 0f;
	}

	public void FENJIAHOIMJ(GameObject PJIBLJBPEAO = null)
	{
		if (PJOKPBJCEIJ.GLNKDNMBJPN)
		{
			ENNLKKNAMON.get_Item(PJOKPBJCEIJ.NEKNMNMDMGF.UIChrOverviewPanel).FCHGPGONDMM(NECKPKCEBJM: false);
			MMOPEINCAAO.INAEELMAPPM iNAEELMAPPM = default;
			List<uint> list = Singleton<JPNCPBHPNLA>.Instance.IGDDKNFGGNP(PJOKPBJCEIJ.CJBEEFOKOJB);
			iNAEELMAPPM.GLMHFKJLMDP = list.get_Item(1);
			iNAEELMAPPM.NKDDOIAODFF = PJOKPBJCEIJ.IBHEFAGGOHF.UIChrOverview;
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.2f);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrRenovationPanel, iNAEELMAPPM, 0u, KOOODOBOGBA.OFPKOLFGBEM.Default, null, () =>
			{
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.2f);
			});
			PJOKPBJCEIJ.ICDKOAKFLGO(PJOKPBJCEIJ.IBHEFAGGOHF.UIChrOverview);
			PJOKPBJCEIJ.DIOKCGDFONC();
		}
		else if (GIEGOAAIPBO != PJOKPBJCEIJ.NEKNMNMDMGF.UIChrOverviewPanel)
		{
			BIOACNIEHNH(PJOKPBJCEIJ.NEKNMNMDMGF.UIChrOverviewPanel);
			PJOKPBJCEIJ.CBFJGBPAGKE();
		}
		else if (PJOKPBJCEIJ.FFNEGJMKDPD)
		{
			MMOPEINCAAO.INAEELMAPPM iNAEELMAPPM2 = default;
			List<uint> list2 = Singleton<JPNCPBHPNLA>.Instance.IGDDKNFGGNP(PJOKPBJCEIJ.CEODOBPNNNB);
			iNAEELMAPPM2.GLMHFKJLMDP = list2.get_Item(1);
			iNAEELMAPPM2.NKDDOIAODFF = PJOKPBJCEIJ.IBHEFAGGOHF.UIChrOverview;
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.2f);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrRenovationPanel, iNAEELMAPPM2, 0u, KOOODOBOGBA.OFPKOLFGBEM.Default, null, () =>
			{
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.2f);
			});
			PJOKPBJCEIJ.ICDKOAKFLGO(PJOKPBJCEIJ.IBHEFAGGOHF.UIChrOverview);
			PJOKPBJCEIJ.DIOKCGDFONC();
		}
		else
		{
			Singleton<KPAPOJAFCEN>.Instance.IFCMBCDCDEO();
			OBBAHOMKLNP();
		}
	}

	private void BIOACNIEHNH(PJOKPBJCEIJ.NEKNMNMDMGF BAHMLNBGDEE, bool HPMKKJHLDFO = true)
	{
		DLPALDGHEJF dLPALDGHEJF = new DLPALDGHEJF();
		dLPALDGHEJF._003C_003E4__this = this;
		dLPALDGHEJF.contentType = BAHMLNBGDEE;
		dLPALDGHEJF.needBlending = HPMKKJHLDFO;
		if (dLPALDGHEJF.contentType == PJOKPBJCEIJ.NEKNMNMDMGF.UIChrOverviewPanel)
		{
			DOPPICAPKOJ = 1101u;
		}
		if (dLPALDGHEJF.contentType == PJOKPBJCEIJ.NEKNMNMDMGF.UIChrStageUpPanel)
		{
			DOPPICAPKOJ = 1103u;
		}
		if (dLPALDGHEJF.contentType == PJOKPBJCEIJ.NEKNMNMDMGF.UIChrTalentPanel)
		{
			DOPPICAPKOJ = 1208u;
		}
		OEHFEGDHIBB.EJIOKCJNFOL(Singleton<JPNCPBHPNLA>.Instance.GNMALOHMGEH());
		GOBJDDJFKMG.EJIOKCJNFOL(Singleton<JPNCPBHPNLA>.Instance.GNMALOHMGEH());
		POHNNMKGDLE = GIEGOAAIPBO;
		GIEGOAAIPBO = dLPALDGHEJF.contentType;
		if (LDACHIEHMGH != null && LDACHIEHMGH.BAHMLNBGDEE == dLPALDGHEJF.contentType)
		{
			ENNLKKNAMON.get_Item(GIEGOAAIPBO).CNCMJJGDIDN();
			if (!dLPALDGHEJF.needBlending && dLPALDGHEJF.contentType != PJOKPBJCEIJ.NEKNMNMDMGF.UIChrOverviewPanel)
			{
				BarrackHelper.JPLAOKPLEJF.DECCGFMOFKA(DOHNNGDBPKF.get_Item(PJOKPBJCEIJ.NEKNMNMDMGF.UIChrOverviewPanel).get_Item(dLPALDGHEJF.contentType), !dLPALDGHEJF.needBlending);
			}
			return;
		}
		GNLMPLONGEA(HAGLNLAFGNA: true);
		if (!ENNLKKNAMON.ContainsKey(dLPALDGHEJF.contentType))
		{
			ENNLKKNAMON.Add(dLPALDGHEJF.contentType, PENPDNHKPBF(dLPALDGHEJF.contentType));
		}
		ENNLKKNAMON.get_Item(dLPALDGHEJF.contentType).LPGHBBNLIFA(EPKCNLCKBAA);
		if (LDACHIEHMGH != null)
		{
			MPPPHOEHMAP CS_0024_003C_003E8__locals20 = new MPPPHOEHMAP();
			CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1 = dLPALDGHEJF;
			MLKMFMOKJNP(HAGLNLAFGNA: false);
			PELLPNAAIFC(CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1.contentType != PJOKPBJCEIJ.NEKNMNMDMGF.UIChrOverviewPanel);
			CS_0024_003C_003E8__locals20.cameraMoveEnd = () =>
			{
				CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1._003C_003E4__this.EGFDJLEJCOL(HAGLNLAFGNA: true);
				CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1._003C_003E4__this.MLKMFMOKJNP(HAGLNLAFGNA: true);
				CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1._003C_003E4__this.ENNLKKNAMON.get_Item(CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1._003C_003E4__this.POHNNMKGDLE).FALCDMCOLAO();
				CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1._003C_003E4__this.BDKPGNIDMIL();
				CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1._003C_003E4__this.GNLMPLONGEA(HAGLNLAFGNA: false);
				CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1._003C_003E4__this.GALCAOFLBBH(FMDHHEJLPML: true);
				if (CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1.contentType == PJOKPBJCEIJ.NEKNMNMDMGF.UIChrOverviewPanel)
				{
					PJOKPBJCEIJ.AGLCFCFLHEA(HAGLNLAFGNA: true);
				}
			};
			Action<BKKAJGFFAHG> action = (BKKAJGFFAHG barrackCameraOperate) =>
			{
				CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1._003C_003E4__this.EGFDJLEJCOL(HAGLNLAFGNA: false);
				BarrackHelper.JPLAOKPLEJF.DECCGFMOFKA(barrackCameraOperate, !CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1.needBlending);
				if (CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1.needBlending)
				{
					float pBJNMIALFIJ = (float)((double)BarrackHelper.JPLAOKPLEJF.KLFHBMENDAD(barrackCameraOperate) + 0.4);
					CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1._003C_003E4__this.CMLJNLFGHPF = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(pBJNMIALFIJ, (object o) =>
					{
						CS_0024_003C_003E8__locals20.cameraMoveEnd();
					});
				}
				else
				{
					CS_0024_003C_003E8__locals20.cameraMoveEnd();
				}
			};
			if (POHNNMKGDLE == PJOKPBJCEIJ.NEKNMNMDMGF.UIChrOverviewPanel)
			{
				PJOKPBJCEIJ.AGLCFCFLHEA();
				Singleton<KPAPOJAFCEN>.Instance.OGGJMOACEFK();
			}
			action(DOHNNGDBPKF.get_Item(POHNNMKGDLE).get_Item(CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1.contentType));
			if (POHNNMKGDLE == PJOKPBJCEIJ.NEKNMNMDMGF.UIChrOverviewPanel || CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1.contentType == PJOKPBJCEIJ.NEKNMNMDMGF.UIChrOverviewPanel)
			{
				FPKBBHPOEKB.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			if (POHNNMKGDLE == PJOKPBJCEIJ.NEKNMNMDMGF.UIChrStageUpPanel && CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1.contentType == PJOKPBJCEIJ.NEKNMNMDMGF.UIChrOverviewPanel)
			{
				PJOKPBJCEIJ.FIIGFMKMLMK(BBBNMHJHDJO.Base, HPMKKJHLDFO: false);
			}
		}
		else
		{
			GNLMPLONGEA(HAGLNLAFGNA: false);
			BDKPGNIDMIL();
		}
		if (PEPPCLHCOKF != null)
		{
			PEPPCLHCOKF.CBNHIAGIGNK();
		}
		PEPPCLHCOKF = ENNLKKNAMON.get_Item(dLPALDGHEJF.contentType);
		LDACHIEHMGH = HBGEGDEBLMF.get_Item(dLPALDGHEJF.contentType);
		KJLEAABBGKH();
		if (dLPALDGHEJF.contentType == PJOKPBJCEIJ.NEKNMNMDMGF.UIChrOverviewPanel)
		{
			EBPOFLJGDIC.IJHDOHIDJAF(DGFCKADBGDL);
		}
		else
		{
			EBPOFLJGDIC.LOBPLAJMABN(DGFCKADBGDL);
		}
		if (dLPALDGHEJF.needBlending)
		{
			GALCAOFLBBH(FMDHHEJLPML: false);
		}
		MMNOGJFAOEI = false;
	}

	[CompilerGenerated]
	private void FJKNAMECHJA(object BPHHALPPCME)
	{
		EGFDJLEJCOL(HAGLNLAFGNA: true);
	}

	public void AGADPGEMEPL(GameObject PJIBLJBPEAO = null)
	{
		if (DOPPICAPKOJ == 0)
		{
			DOPPICAPKOJ = 1101u;
		}
		if (Singleton<EAEEOLAIHFF>.Instance.DMKJADKIIBF(OLPOAGEFGMA.All).IndexOf(DOPPICAPKOJ) != -1)
		{
			OIEOAAKHNDM oIEOAAKHNDM = new OIEOAAKHNDM();
			oIEOAAKHNDM.NIGNAOPNOIE = DOPPICAPKOJ;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuidePPTDialog, oIEOAAKHNDM);
		}
		else
		{
			DLHAOHNLNBL dLHAOHNLNBL = new DLHAOHNLNBL();
			dLHAOHNLNBL.NIGNAOPNOIE = (int)DOPPICAPKOJ;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComGuideDialogV2PPT, dLHAOHNLNBL);
		}
	}

	[CompilerGenerated]
	private void CBHIOBFBEPC(GameObject BPHHALPPCME)
	{
		MGOPHNFALDN(GNNMPHMIFFF: false);
	}

	[CompilerGenerated]
	private void DIDHADDLKLB(PAKFDMOIIFN BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = -105;
		/*Error near IL_0004: Unknown opcode: 0xAB*/;
	}

	public void GNLMPLONGEA(bool HAGLNLAFGNA)
	{
		Singleton<BOKKNKBDPAP>.Instance.FPNPPHIPMGF(!HAGLNLAFGNA);
		EBPOFLJGDIC.DGMIHEGPOFM(HAGLNLAFGNA);
		HMFCJOEIOIM.KJKHOEOBEPE(HAGLNLAFGNA);
	}

	protected override void HEKGDJBHLCE()
	{
		if (Singleton<FBMILMFLJFI>.Instance.OIFHJLCBDCL != OPAIOHOAACK.Barrack)
		{
			Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.Barrack);
		}
		if (PEPPCLHCOKF != null && GIEGOAAIPBO == PJOKPBJCEIJ.NEKNMNMDMGF.UIChrOverviewPanel && PEPPCLHCOKF.LCPPKIEJDDC)
		{
			PEPPCLHCOKF.GJFKEOOHGHB();
			PEPPCLHCOKF.FCHGPGONDMM(NECKPKCEBJM: true);
			PEPPCLHCOKF.FENCEGOBEAK();
			PEPPCLHCOKF.LCPPKIEJDDC = false;
		}
		PEPPCLHCOKF?.HEKGDJBHLCE();
		LELHJCJLEHL();
		FPGAOOJCGCC();
		Singleton<KPAPOJAFCEN>.Instance.OEEGIHNKBGK(ECACABAAFDJ: true);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Talentpedia");
	}

	private void BPJFHDCAMAI(PAKFDMOIIFN KKJNOCOJFFI)
	{
		FGPCEGHHOOO = KKJNOCOJFFI as KIBBHKACAFD;
		if (FGPCEGHHOOO?.LLJMDMEOLKJ != null)
		{
			Singleton<KPAPOJAFCEN>.Instance.CCJIGFFJDJF = false;
			FGPCEGHHOOO.FJCKNDEFDKB(KGLHBNLBMMA: true);
		}
		PJOKPBJCEIJ.AGLCFCFLHEA();
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		FOJHKFIAEMA(CEHPAIFMFEJ);
	}

	private HGIJGJADKDD PENPDNHKPBF(PJOKPBJCEIJ.NEKNMNMDMGF BAHMLNBGDEE)
	{
		return BAHMLNBGDEE switch
		{
			PJOKPBJCEIJ.NEKNMNMDMGF.UIChrOverviewPanel => (HGIJGJADKDD)new HDJPEECPMEI(CDEOPOKILPA.GHHMGPGKEBD(), this), 
			PJOKPBJCEIJ.NEKNMNMDMGF.UIChrStageUpPanel => new OHCONDIFHON(AEMDBFPPLGH.GHHMGPGKEBD(), EPKCNLCKBAA), 
			PJOKPBJCEIJ.NEKNMNMDMGF.UIChrTalentPanel => new CPNAHOKGJCG(MNLMBLLNAED.GHHMGPGKEBD()), 
			_ => null, 
		};
	}

	protected override void LKOLLIOIEBI()
	{
		PJOKPBJCEIJ.NEKNMNMDMGF key = PJOKPBJCEIJ.NEKNMNMDMGF.UIChrTalentPanel;
		if (ENNLKKNAMON.ContainsKey(key))
		{
			ENNLKKNAMON.get_Item(key).LKOLLIOIEBI();
		}
	}

	private void ALNPJLAMFAE()
	{
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(EPKCNLCKBAA.BOHJCMEPBHO);
		if (dataById != null)
		{
			LHADPNKPPBN dataById2 = LKPKEOCIFAI.HLLJDFHBBKI.GetDataById(dataById.DHHOFLAJEIH);
			if (dataById2 != null)
			{
				PJOKPBJCEIJ.HEKCPCGLJCE(dataById2.JMEMMDFNENH);
			}
		}
	}

	protected override void ALOHINJCNFG()
	{
		IJEFBFBKDCG();
		CMOPPPLIABL();
		if (PJOKPBJCEIJ.FNNMFMEDHIM() == PJOKPBJCEIJ.IBHEFAGGOHF.UIChrBattlePass || PJOKPBJCEIJ.FNNMFMEDHIM() == PJOKPBJCEIJ.IBHEFAGGOHF.UIChrBattlePassCollection)
		{
			Singleton<KPAPOJAFCEN>.Instance.KABNJDKPAML(OLNJLCGMCGL: false);
		}
		else if (PJOKPBJCEIJ.GLNKDNMBJPN)
		{
			Singleton<KPAPOJAFCEN>.Instance.KABNJDKPAML(OLNJLCGMCGL: false);
		}
		else
		{
			Singleton<KPAPOJAFCEN>.Instance.KABNJDKPAML(AFJBHENALFN);
		}
		PEPPCLHCOKF?.ALOHINJCNFG();
		AKHFMIBBBKO();
		bool flag = PJOKPBJCEIJ.FNNMFMEDHIM() == PJOKPBJCEIJ.IBHEFAGGOHF.UIChrOverview;
		bool flag2 = PJOKPBJCEIJ.FNNMFMEDHIM() == PJOKPBJCEIJ.IBHEFAGGOHF.UIGachaPreview;
		PGDGAFBNIPD.KJKHOEOBEPE((flag && !AFJBHENALFN) | flag2);
		ONLIOHFNHKP.KJKHOEOBEPE(flag);
		FPGAOOJCGCC();
		PELLPNAAIFC(GIEGOAAIPBO == PJOKPBJCEIJ.NEKNMNMDMGF.UIChrStageUpPanel || GIEGOAAIPBO == PJOKPBJCEIJ.NEKNMNMDMGF.UIChrTalentPanel);
		LPIGHDCKCBB = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object BPHHALPPCME) =>
		{
			PJOKPBJCEIJ.NEKNMNMDMGF nEKNMNMDMGF = PJOKPBJCEIJ.NEKNMNMDMGF.UIChrTalentPanel;
			if (!ENNLKKNAMON.ContainsKey(nEKNMNMDMGF))
			{
				ENNLKKNAMON.set_Item(nEKNMNMDMGF, PENPDNHKPBF(nEKNMNMDMGF));
			}
		});
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Talentpedia");
		if (Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<FCBGDDIAMML>(LODPNJFOIBN.UIChrSupportMainPanel) != null)
		{
			Singleton<KOOODOBOGBA>.Instance.KDLPEJGIOJG(LODPNJFOIBN.UIChrSupportMainPanel);
		}
	}

	public void MLPNPAIOKED(bool HAGLNLAFGNA, Button ILBHDFODPJI = null)
	{
		HBOFFMCBFLO(KeyCode.Escape);
		if (HAGLNLAFGNA)
		{
			CPABNECANMF(KeyCode.Escape, ILBHDFODPJI);
		}
		else
		{
			EJHFIKILGHD();
		}
	}

	private void FKOIGEMLJEB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		FKOIGEMLJEB((PAKFDMOIIFN)DKMPBDOFJNA.PGLIFEADPLM);
	}

	private void JCAGGFOAOOJ(Animator JODIKCJCEIP, bool HAGLNLAFGNA)
	{
		if (JODIKCJCEIP != null)
		{
			if (HAGLNLAFGNA)
			{
				JODIKCJCEIP.ResetTrigger("FadeOut");
				JODIKCJCEIP.SetTrigger("FadeIn");
			}
			else
			{
				JODIKCJCEIP.ResetTrigger("FadeIn");
				JODIKCJCEIP.SetTrigger("FadeOut");
			}
			JODIKCJCEIP.keepAnimatorControllerStateOnDisable = true;
		}
	}

	protected override void IAADGMJOODK()
	{
		foreach (KeyValuePair<PJOKPBJCEIJ.NEKNMNMDMGF, HGIJGJADKDD> item in ENNLKKNAMON)
		{
			item.Value.IAADGMJOODK(NOIAGHPCDMI: true);
		}
	}

	protected override void FALCDMCOLAO()
	{
		LDACHIEHMGH?.NKKEJDKGIKJ(DOPNDNCHIAB: false);
		foreach (KeyValuePair<PJOKPBJCEIJ.NEKNMNMDMGF, HGIJGJADKDD> item in ENNLKKNAMON)
		{
			item.Value.FALCDMCOLAO(EJOLAHEIBPN: true);
		}
		ENNLKKNAMON.Clear();
		PJOKPBJCEIJ.CBFJGBPAGKE();
		CMLJNLFGHPF?.OFCHJEBIIKP();
		HAJFPLGGHCC?.OFCHJEBIIKP();
		Singleton<KPAPOJAFCEN>.Instance.HAFOJLFGHPJ?.KNIJAEIAICJ();
		if (!NEIEJBPNNHC)
		{
			switch (PJOKPBJCEIJ.FNNMFMEDHIM())
			{
			case PJOKPBJCEIJ.IBHEFAGGOHF.UIChrBattlePass:
			case PJOKPBJCEIJ.IBHEFAGGOHF.UIChrBattlePassCollection:
				Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.BattlePass);
				break;
			case PJOKPBJCEIJ.IBHEFAGGOHF.UIShopClothes:
				Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.None);
				break;
			default:
				if (AOGKEKFMLHP && Singleton<EBENCENPCAO>.Instance.IENFAKKIPEM == EBENCENPCAO.BGGGBIECFDL)
				{
					Singleton<FBMILMFLJFI>.Instance.PKNMDDKMCLH().IEHELNOGDLE(Singleton<EBENCENPCAO>.Instance.IENFAKKIPEM);
				}
				Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.HallScene);
				PJOKPBJCEIJ.PIPDEMPLGPK(ECACABAAFDJ: false);
				if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is JPNOPJHMLHB jPNOPJHMLHB)
				{
					jPNOPJHMLHB.PAFFFEENJIE(PAIPGHBKPIK: false);
				}
				break;
			}
			PJOKPBJCEIJ.EGAPBFEBONE.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		MODICEEOPPK();
	}

	[CompilerGenerated]
	private void MAOCGHMJLAB(object BPHHALPPCME)
	{
		PJOKPBJCEIJ.NEKNMNMDMGF nEKNMNMDMGF = PJOKPBJCEIJ.NEKNMNMDMGF.UIChrTalentPanel;
		if (!ENNLKKNAMON.ContainsKey(nEKNMNMDMGF))
		{
			ENNLKKNAMON.set_Item(nEKNMNMDMGF, PENPDNHKPBF(nEKNMNMDMGF));
		}
	}

	private void FENJIAHOIMJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		FENJIAHOIMJ();
	}

	private void GNLMPLONGEA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA.NGKDJOAJPGD is bool hAGLNLAFGNA)
		{
			GNLMPLONGEA(hAGLNLAFGNA);
		}
	}

	private void MODICEEOPPK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(29003u, DCKMFDKAHCJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(29001u, AKHFMIBBBKO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(29004u, PBFDEHDJGGA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(29006u, FKOIGEMLJEB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(29009u, BNEIFCFMJPP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(29024u, EJOCEMALLCP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1148u, JHLKELCCCPL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1950u, AKHFMIBBBKO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1951u, GNLMPLONGEA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1952u, DLODMMBEMDK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1954u, KMMJMDNPABH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(29100u, FENJIAHOIMJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(29101u, AGADPGEMEPL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(29102u, ANEHBNHOPKL);
	}

	private void PBFDEHDJGGA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA.PGLIFEADPLM is bool hAGLNLAFGNA)
		{
			MLKMFMOKJNP(hAGLNLAFGNA, KDEMCFDLELJ: true);
		}
	}

	private void KJLEAABBGKH()
	{
		foreach (KeyValuePair<PJOKPBJCEIJ.NEKNMNMDMGF, HLKFLFOGKJA> item in HBGEGDEBLMF)
		{
			item.Value.NKKEJDKGIKJ(GIEGOAAIPBO == item.Key);
			if (GIEGOAAIPBO == item.Key)
			{
				EBPOFLJGDIC.JDDIIOKDCEM(BMDAIMJLDDA, item.Value.IIOABMACGMK, MJCHDMEICGH: true);
			}
		}
	}

	[CompilerGenerated]
	private void JLAFIAGMDAI(PAKFDMOIIFN BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = -128;
		/*Error near IL_0004: Unknown opcode: 0xAB*/;
	}

	[CompilerGenerated]
	private void BJDHKMIGECK(object BPHHALPPCME)
	{
		PJOKPBJCEIJ.AGLCFCFLHEA(LKBDJKAPIIH());
		ALNPJLAMFAE();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Home");
		PGDGAFBNIPD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_TopRightBtn");
		DGNLMNNEDDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Overview");
		OHNHEMCCPMO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChrTalent");
		ECIFKJPJFMH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_StageUp");
		DGFCKADBGDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_Arrow");
		OEHFEGDHIBB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_PreGun");
		GOBJDDJFKMG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_NextGun");
		JAILEGEKDNG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_RedPointLeft");
		CDEPHLPOLII = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_RedPointRight");
		COKLBIDBOBB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ArrowLeft");
		AIKJDEEDLFJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ArrowRight");
		LCPALPCKOJN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mPs_ArrowLeft");
		NHLNEHOFMHE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mPs_ArrowRight");
		HMFCJOEIOIM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Mask");
		FPKBBHPOEKB = EBPOFLJGDIC.GMBACJEEACH<TouchPad>("mTrans_TouchPad");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		ONLIOHFNHKP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Arrow");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnDescription");
		CDEOPOKILPA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Overview");
		MNLMBLLNAED = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Talent");
		AEMDBFPPLGH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_StageUp");
		BMDAIMJLDDA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PsTabGrid");
	}

	private void AKHFMIBBBKO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		AKHFMIBBBKO();
	}

	private void AGADPGEMEPL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		AGADPGEMEPL();
	}

	public LAHMFOBEOJH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
		LCHDHKPOFMB = BLBAOLKJKLI.CEGOMBCLFEM;
		EIJFLKEIEOB = false;
	}

	private void BKLNOBHICGJ()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(29003u, DCKMFDKAHCJ);
		Singleton<MessageSystemEx>.Instance.AddListener(29001u, AKHFMIBBBKO);
		Singleton<MessageSystemEx>.Instance.AddListener(29004u, PBFDEHDJGGA);
		Singleton<MessageSystemEx>.Instance.AddListener(29006u, FKOIGEMLJEB);
		Singleton<MessageSystemEx>.Instance.AddListener(29009u, BNEIFCFMJPP);
		Singleton<MessageSystemEx>.Instance.AddListener(29024u, EJOCEMALLCP);
		Singleton<MessageSystemEx>.Instance.AddListener(1148u, JHLKELCCCPL);
		Singleton<MessageSystemEx>.Instance.AddListener(1950u, AKHFMIBBBKO);
		Singleton<MessageSystemEx>.Instance.AddListener(1951u, GNLMPLONGEA);
		Singleton<MessageSystemEx>.Instance.AddListener(1952u, DLODMMBEMDK);
		Singleton<MessageSystemEx>.Instance.AddListener(1954u, KMMJMDNPABH);
		Singleton<MessageSystemEx>.Instance.AddListener(29100u, FENJIAHOIMJ);
		Singleton<MessageSystemEx>.Instance.AddListener(29101u, AGADPGEMEPL);
		Singleton<MessageSystemEx>.Instance.AddListener(29102u, ANEHBNHOPKL);
	}

	private void DCKMFDKAHCJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA.PGLIFEADPLM is bool hAGLNLAFGNA)
		{
			GNLMPLONGEA(hAGLNLAFGNA);
		}
	}

	public void PELLPNAAIFC(bool HAGLNLAFGNA)
	{
		JCAGGFOAOOJ(ONLIOHFNHKP, HAGLNLAFGNA);
	}

	private bool LKBDJKAPIIH()
	{
		bool flag = BarrackHelper.JPDJAOLLJPE.IGCOOBEOBAN();
		if (!AFJBHENALFN && !flag && GIEGOAAIPBO == PJOKPBJCEIJ.NEKNMNMDMGF.UIChrOverviewPanel)
		{
			return OIELBIDIANI;
		}
		return false;
	}
}
