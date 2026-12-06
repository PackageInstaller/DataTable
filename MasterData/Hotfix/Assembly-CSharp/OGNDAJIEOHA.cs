using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Audio;
using GF2.Battle.Meta;
using GF2.Message;
using LogEngine;
using ProtoObject;
using Unity.Mathematics;
using UnityEngine;

public class OGNDAJIEOHA : Singleton<OGNDAJIEOHA>, CIIEOGNMMGP, ODNDGNACLCE, AANBDOODFMI
{
	public struct ENDMMDMBANB
	{
		public LHKFBABNPMG DCNCKLOKFJM;

		public DDHFNMNJJGP DMLAAAJAFLL;
	}

	public enum NNBHOMELDPG
	{
		Nothing,
		HasForceBindSummon,
		MasterNotDone
	}

	[CompilerGenerated]
	private sealed class DMGNLMPILFF
	{
		public NCNLJOAEJGK mainRoleGrid;

		internal int IOPNHPMFPDI(GEDOJPFMCMG role1, GEDOJPFMCMG role2)
		{
			int num = OEOECJDKKGM.MKPBIDFIDEH(role1.BHHDFGNPJGE.HMAFMFPMMAA, role1.BHHDFGNPJGE.PDJKLHDPGMC, mainRoleGrid.HMAFMFPMMAA, mainRoleGrid.PDJKLHDPGMC);
			int value = OEOECJDKKGM.MKPBIDFIDEH(role2.BHHDFGNPJGE.HMAFMFPMMAA, role2.BHHDFGNPJGE.PDJKLHDPGMC, mainRoleGrid.HMAFMFPMMAA, mainRoleGrid.PDJKLHDPGMC);
			return num.CompareTo(value);
		}

		public DMGNLMPILFF()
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

	private COFKOADEIAK PGKMBDOLAHE;

	[CompilerGenerated]
	private bool NEBHJJBIBLO__BackingField = true;

	[CompilerGenerated]
	private MLGCBFDMNPA HGMDICBGEGP__BackingField;

	[CompilerGenerated]
	private NLJMIDDLAFP LOKGHCGLBJH__BackingField;

	[CompilerGenerated]
	private HNOIJIAPLAD AHNBLDPOPOL__BackingField;

	[CompilerGenerated]
	private StageSide AFMKONIKEIO__BackingField;

	public IFDEFEMHOCJ ENGPICKCHCL = new IFDEFEMHOCJ();

	[CompilerGenerated]
	private long KPFDNFGBLFF__BackingField;

	[CompilerGenerated]
	private bool DGMPDLKKAFK__BackingField;

	[CompilerGenerated]
	private bool KMCECHLJDEC__BackingField = true;

	private GEDOJPFMCMG KNKAEBODKCG;

	private NCNLJOAEJGK NIOJDEDCJON;

	private GEDOJPFMCMG BAMFPGGINAK;

	[CompilerGenerated]
	private NCNLJOAEJGK OPFMKFPKNOK__BackingField;

	[CompilerGenerated]
	private bool OCNAMBAGJIE__BackingField;

	[CompilerGenerated]
	private bool IHHEAPLFGDO__BackingField;

	[CompilerGenerated]
	private bool EDKFKHFHPJN__BackingField;

	[CompilerGenerated]
	private bool NOHHALCLEAP__BackingField;

	[CompilerGenerated]
	private bool NDIKFPFJIKJ__BackingField;

	[CompilerGenerated]
	private bool EFNPMNOAHIH__BackingField;

	[CompilerGenerated]
	private bool JEGDENHAGMP__BackingField;

	[CompilerGenerated]
	private int JHFJPOLKACL__BackingField;

	[CompilerGenerated]
	private bool GPINIEMMPLK__BackingField;

	private KMPMBPGNKBN LBPMHODEKFN;

	public readonly List<GEDOJPFMCMG> CHIFNAOACJL = new List<GEDOJPFMCMG>(16);

	public int BIGBPEDOMMO;

	public readonly List<GLKMFDJKPKJ> FJNDENGEJBG = new List<GLKMFDJKPKJ>(128);

	[CompilerGenerated]
	private int GDAAIEAODLB__BackingField;

	[CompilerGenerated]
	private int NLBBDHGCMCG__BackingField;

	[CompilerGenerated]
	private bool NMPMFHCGPIJ__BackingField;

	[CompilerGenerated]
	private bool AAFNEBMAOLC__BackingField;

	[CompilerGenerated]
	private bool CODJJLCDKGH__BackingField;

	[CompilerGenerated]
	private bool BGBHCEMCHOI__BackingField;

	[CompilerGenerated]
	private bool BDNBKHCLFAN__BackingField;

	[CompilerGenerated]
	private bool IPNPCNGMHDO__BackingField;

	[CompilerGenerated]
	private readonly HashSet<uint> CJHDHGAAFIF__BackingField = new HashSet<uint>();

	[CompilerGenerated]
	private DOIAAKIFOEE.JEIFNAKHAIM CBPJPKDNEDD__BackingField;

	[CompilerGenerated]
	private bool GELJEABIEOE__BackingField;

	[CompilerGenerated]
	private bool INDDDFHNNJD__BackingField;

	[CompilerGenerated]
	private bool GLFIABJCOJH__BackingField;

	private uint CBNFIGPGPBK;

	[CompilerGenerated]
	private bool KJILFMIGJDJ__BackingField;

	[CompilerGenerated]
	private DOIAAKIFOEE.JEIFNAKHAIM INFNCGBJPBL__BackingField;

	public int DCPOKIOEPFN;

	private bool EGIPHAPNDMJ;

	private MHNANCHBMJF EPOPKMJFPMO;

	private MDDKDLDGMAF ENPGHMIDAKF;

	private JIOPDPDJLNI EPLELGKIPMN;

	private DHGNLBAFFDO NBFEPNMCHFF;

	private NCIIIHOMKHO MOILCNAFGDM;

	private JCIHICCNEEC LEBLNACOKPJ;

	private MJKMFEBCKDJ ECMFPPNAIJB;

	private FNHHJLNCDCI KABDBLCJGHN;

	private TurnAnimationController DGCNFHCIHFP;

	private readonly Dictionary<StageSide, bool> HPAELABOHDD = new Dictionary<StageSide, bool>();

	private List<HCMEGELGGDA> DAGPDPOAKJP = new List<HCMEGELGGDA>();

	private List<NONONOMHIAO> LPOPPMCHBAD = new List<NONONOMHIAO>();

	public Dictionary<uint, HJOAHIHDJEL> PACOKBOOLNI = new Dictionary<uint, HJOAHIHDJEL>();

	public List<BACCHCMECOO> JLKKHPJHGGG = new List<BACCHCMECOO>();

	public HDNNIADDKFP EPECFMKCCGA;

	private KNKNEEEJJCL PDHLEDAGPFI;

	[CompilerGenerated]
	private bool AKAOPINDOLG__BackingField = true;

	public bool GNIMGCPOOOO;

	[CompilerGenerated]
	private Quaternion GPBNBJIILFJ__BackingField;

	public BHJKFCLIGPC HDJBLLMJFGP;

	public bool CJOFMJJGBHP;

	[CompilerGenerated]
	private GEDOJPFMCMG MGNIELGNAKP__BackingField;

	public HashSet<long> KGNGEJIKNCI = new HashSet<long>();

	[CompilerGenerated]
	private HCMEGELGGDA JOOGCEKPKIC__BackingField;

	[CompilerGenerated]
	private HOOKCBGHHLC JEHHCAOHMKP__BackingField;

	[CompilerGenerated]
	private HOOKCBGHHLC ALKGNOKMACD__BackingField;

	[CompilerGenerated]
	private HCMEGELGGDA BINKJHGHDGD__BackingField;

	public Queue<ENDMMDMBANB> EGDMGJKHIKH = new Queue<ENDMMDMBANB>();

	public List<ENDMMDMBANB> GPECKNBFODK = new List<ENDMMDMBANB>();

	public Queue<DHJEDKBKDOD> FLOCAMLOCGB = new Queue<DHJEDKBKDOD>();

	public bool AJNIFEDJPCL;

	public int NHHOLJNHJHG;

	private float NGMLBCOMMJG;

	private bool PHJFMIBDCIG;

	public string GJMDEBILONP;

	private long DHJELDIMEFG;

	private GameObject OEKBNKMNFFF;

	public IMACBEIAMOK.GGBGFEBMBIA BFGIAEAFNHC;

	[CompilerGenerated]
	private StageBattle.Types.SLGAddtionalEvent NIFNAIHADHP__BackingField;

	private bool PGFIHABBJNB;

	public readonly Dictionary<NNBHOMELDPG, int> NGDCBNCMKOJ = new Dictionary<NNBHOMELDPG, int>
	{
		{
			NNBHOMELDPG.Nothing,
			0
		},
		{
			NNBHOMELDPG.HasForceBindSummon,
			80414
		},
		{
			NNBHOMELDPG.MasterNotDone,
			80413
		}
	};

	public StageBattle GKEIOKFAKAH => PGKMBDOLAHE?.GKBKHEAFBFG;

	public bool EJPFDKHOJBE
	{
		[CompilerGenerated]
		get
		{
			return NEBHJJBIBLO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NEBHJJBIBLO__BackingField = value;
		}
	}

	public MLGCBFDMNPA IMGJCKONECM
	{
		[CompilerGenerated]
		get
		{
			return HGMDICBGEGP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HGMDICBGEGP__BackingField = value;
		}
	}

	[Obsolete("表现层禁止访问逻辑层对象数据")]
	public IABCJINPGJE APKALADMIMI => PGKMBDOLAHE?.AKKOFPMMLNN;

	public JPIBEPHOMCD DKOAFMOOAJI => IMGJCKONECM?.DKOAFMOOAJI;

	public NLJMIDDLAFP MKFKIGOPDGB
	{
		[CompilerGenerated]
		get
		{
			return LOKGHCGLBJH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LOKGHCGLBJH__BackingField = value;
		}
	}

	public HNOIJIAPLAD PLIAKPIMEOB
	{
		[CompilerGenerated]
		get
		{
			return AHNBLDPOPOL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AHNBLDPOPOL__BackingField = value;
		}
	}

	public int JOFKANPGNHN
	{
		get
		{
			if (MKFKIGOPDGB != null && MKFKIGOPDGB.JJPFELPADHE && EIDNMJOFNFF.PCBDPMJFDGN(PLIAKPIMEOB))
			{
				return 0;
			}
			return PLIAKPIMEOB.NLCEOGLCJCH;
		}
	}

	public int OEOKGIFEJKG => IMGJCKONECM?.EDFGGBOLIEP?.OEOKGIFEJKG ?? 0;

	public StageSide PLPMIMIMGCB
	{
		[CompilerGenerated]
		get
		{
			return AFMKONIKEIO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AFMKONIKEIO__BackingField = value;
		}
	}

	public StageSide GBMIEDHBDOM => IMGJCKONECM.FGCKOIFMBFB.EMJLFHOMIFE.PFLIGICDMCP;

	public long PJCMFIJOAJA
	{
		[CompilerGenerated]
		get
		{
			return KPFDNFGBLFF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KPFDNFGBLFF__BackingField = value;
		}
	}

	public bool DBMGDBBBBCD
	{
		[CompilerGenerated]
		get
		{
			return DGMPDLKKAFK__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DGMPDLKKAFK__BackingField = value;
		}
	}

	public bool LNPMLNGOOPK
	{
		[CompilerGenerated]
		get
		{
			return KMCECHLJDEC__BackingField;
		}
		[CompilerGenerated]
		set
		{
			KMCECHLJDEC__BackingField = value;
		}
	}

	public NCNLJOAEJGK JEGKFCOOABH
	{
		[CompilerGenerated]
		get
		{
			return OPFMKFPKNOK__BackingField;
		}
		[CompilerGenerated]
		set
		{
			OPFMKFPKNOK__BackingField = value;
		}
	}

	public bool IHJAMAJDEKL
	{
		[CompilerGenerated]
		get
		{
			return OCNAMBAGJIE__BackingField;
		}
		[CompilerGenerated]
		set
		{
			OCNAMBAGJIE__BackingField = value;
		}
	}

	public bool NJFDMCHBFHK
	{
		[CompilerGenerated]
		get
		{
			return IHHEAPLFGDO__BackingField;
		}
		[CompilerGenerated]
		set
		{
			IHHEAPLFGDO__BackingField = value;
		}
	}

	public bool GGCGLHNKPDB
	{
		[CompilerGenerated]
		get
		{
			return EDKFKHFHPJN__BackingField;
		}
		[CompilerGenerated]
		set
		{
			EDKFKHFHPJN__BackingField = value;
		}
	}

	public bool NHFPDMLHCEM
	{
		[CompilerGenerated]
		get
		{
			return NOHHALCLEAP__BackingField;
		}
		[CompilerGenerated]
		set
		{
			NOHHALCLEAP__BackingField = value;
		}
	}

	public bool GHLLKHOMPEM
	{
		[CompilerGenerated]
		get
		{
			return NDIKFPFJIKJ__BackingField;
		}
		[CompilerGenerated]
		set
		{
			NDIKFPFJIKJ__BackingField = value;
		}
	}

	public bool EBEAAFMGODF
	{
		[CompilerGenerated]
		get
		{
			return EFNPMNOAHIH__BackingField;
		}
		[CompilerGenerated]
		set
		{
			EFNPMNOAHIH__BackingField = value;
		}
	}

	public bool JKBOKGMPBGF
	{
		[CompilerGenerated]
		get
		{
			return JEGDENHAGMP__BackingField;
		}
		[CompilerGenerated]
		set
		{
			JEGDENHAGMP__BackingField = value;
		}
	}

	public int PHGFDNIAIAN
	{
		[CompilerGenerated]
		get
		{
			return JHFJPOLKACL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JHFJPOLKACL__BackingField = value;
		}
	}

	public int FLELAEACHCH => GFMath.CeilToInt(IMGJCKONECM.FGCKOIFMBFB.EMJLFHOMIFE.PNMJLDNDKMG);

	public int PDAELJDCAJG => GFMath.CeilToInt(IMGJCKONECM.FGCKOIFMBFB.EMJLFHOMIFE.PDAELJDCAJG);

	public bool BEIBGEIJAFF
	{
		[CompilerGenerated]
		get
		{
			return GPINIEMMPLK__BackingField;
		}
		[CompilerGenerated]
		set
		{
			GPINIEMMPLK__BackingField = value;
		}
	}

	public KMPMBPGNKBN MFFEIOGHBEC => LBPMHODEKFN;

	public int NBKMBLKFDFK
	{
		[CompilerGenerated]
		get
		{
			return GDAAIEAODLB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GDAAIEAODLB__BackingField = value;
		}
	}

	public int CAOPDILONBK
	{
		[CompilerGenerated]
		get
		{
			return NLBBDHGCMCG__BackingField;
		}
		[CompilerGenerated]
		set
		{
			NLBBDHGCMCG__BackingField = value;
		}
	}

	public bool MKDBFMFNLME
	{
		[CompilerGenerated]
		get
		{
			return NMPMFHCGPIJ__BackingField;
		}
		[CompilerGenerated]
		set
		{
			NMPMFHCGPIJ__BackingField = value;
		}
	}

	public bool OHODCPJOEHE
	{
		[CompilerGenerated]
		get
		{
			return AAFNEBMAOLC__BackingField;
		}
		[CompilerGenerated]
		set
		{
			AAFNEBMAOLC__BackingField = value;
		}
	}

	public bool DOKMAFJFFFB
	{
		[CompilerGenerated]
		get
		{
			return CODJJLCDKGH__BackingField;
		}
		[CompilerGenerated]
		set
		{
			CODJJLCDKGH__BackingField = value;
		}
	}

	public bool CEBLJALDKEF
	{
		[CompilerGenerated]
		get
		{
			return BGBHCEMCHOI__BackingField;
		}
		[CompilerGenerated]
		set
		{
			BGBHCEMCHOI__BackingField = value;
		}
	}

	public bool KCHPONNKJLN
	{
		[CompilerGenerated]
		get
		{
			return BDNBKHCLFAN__BackingField;
		}
		[CompilerGenerated]
		set
		{
			BDNBKHCLFAN__BackingField = value;
		}
	}

	public bool JLJGFBOEFOD
	{
		[CompilerGenerated]
		get
		{
			return IPNPCNGMHDO__BackingField;
		}
		[CompilerGenerated]
		set
		{
			IPNPCNGMHDO__BackingField = value;
		}
	}

	public HashSet<uint> MNEEDKFAEAC
	{
		[CompilerGenerated]
		get
		{
			return CJHDHGAAFIF__BackingField;
		}
	}

	public DOIAAKIFOEE.JEIFNAKHAIM AJMJMLOJEIL
	{
		[CompilerGenerated]
		get
		{
			return CBPJPKDNEDD__BackingField;
		}
		[CompilerGenerated]
		set
		{
			CBPJPKDNEDD__BackingField = value;
		}
	}

	public bool KGHLEPGFPFG
	{
		[CompilerGenerated]
		get
		{
			return GELJEABIEOE__BackingField;
		}
		[CompilerGenerated]
		set
		{
			GELJEABIEOE__BackingField = value;
		}
	}

	public bool PHPILMBAHHK
	{
		[CompilerGenerated]
		get
		{
			return INDDDFHNNJD__BackingField;
		}
		[CompilerGenerated]
		set
		{
			INDDDFHNNJD__BackingField = value;
		}
	}

	public bool FAGJOOGJMAL
	{
		[CompilerGenerated]
		get
		{
			return GLFIABJCOJH__BackingField;
		}
		[CompilerGenerated]
		set
		{
			GLFIABJCOJH__BackingField = value;
		}
	}

	public bool IKLDBOIPDDN
	{
		[CompilerGenerated]
		get
		{
			return KJILFMIGJDJ__BackingField;
		}
		[CompilerGenerated]
		set
		{
			KJILFMIGJDJ__BackingField = value;
		}
	}

	public DOIAAKIFOEE.JEIFNAKHAIM FFIJBOIFDHI
	{
		[CompilerGenerated]
		get
		{
			return INFNCGBJPBL__BackingField;
		}
		[CompilerGenerated]
		set
		{
			INFNCGBJPBL__BackingField = value;
		}
	}

	public bool CKLEBMNFDDA => Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is IIOGOAAHIJH;

	public int KHCGLGNNPJK
	{
		get
		{
			if (PLIAKPIMEOB.IMBIMBAHBLL.Count <= 0)
			{
				return 0;
			}
			return PLIAKPIMEOB.IMBIMBAHBLL[0];
		}
	}

	public bool MHJGCKIIDDE => EGIPHAPNDMJ;

	public MHNANCHBMJF MHNANCHBMJF => EPOPKMJFPMO;

	public JIOPDPDJLNI EOCIJMOMOBJ => EPLELGKIPMN;

	public NCIIIHOMKHO NCIIIHOMKHO => MOILCNAFGDM;

	public JCIHICCNEEC JCIHICCNEEC => LEBLNACOKPJ;

	public MJKMFEBCKDJ BAEDCOHHKIJ => ECMFPPNAIJB;

	public DHGNLBAFFDO HPGBPBFDLJD => NBFEPNMCHFF;

	public FNHHJLNCDCI FNHHJLNCDCI => KABDBLCJGHN;

	public List<NONONOMHIAO> EGAMOEBLLLB => LPOPPMCHBAD;

	public bool NPKHNPLPEAI => DPCHHDNPKLJ(GBMIEDHBDOM);

	public KNKNEEEJJCL BOEAEJOGBBO
	{
		get
		{
			if (PDHLEDAGPFI == null)
			{
				PDHLEDAGPFI = new PGOGDHDBMMD();
			}
			return PDHLEDAGPFI;
		}
	}

	public JEDDCELOEPH.JEEDBIGHHOM JJBEPKGGLCI
	{
		get
		{
			if (!LJNOABFALEH.FPNJNENBGJD && (!DOIAAKIFOEE.DMBKNJJLPEJ || !DPCHHDNPKLJ(PLPMIMIMGCB) || FAGJOOGJMAL))
			{
				return DOIAAKIFOEE.HGIFCJABNKJ;
			}
			return JEDDCELOEPH.JEEDBIGHHOM.Auto;
		}
	}

	public bool GIPAOGEONLP
	{
		[CompilerGenerated]
		get
		{
			return AKAOPINDOLG__BackingField;
		}
		[CompilerGenerated]
		set
		{
			AKAOPINDOLG__BackingField = value;
		}
	}

	public Quaternion HJAEABIOCNA
	{
		[CompilerGenerated]
		get
		{
			return GPBNBJIILFJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GPBNBJIILFJ__BackingField = value;
		}
	}

	public BHJKFCLIGPC KGDOBEAFEIE
	{
		get
		{
			return HDJBLLMJFGP;
		}
		set
		{
			HDJBLLMJFGP = value;
		}
	}

	public bool LMJKKCCJNNG
	{
		get
		{
			return CJOFMJJGBHP;
		}
		set
		{
			CJOFMJJGBHP = value;
		}
	}

	public GEDOJPFMCMG OPMAEOECDFP
	{
		[CompilerGenerated]
		get
		{
			return MGNIELGNAKP__BackingField;
		}
		[CompilerGenerated]
		set
		{
			MGNIELGNAKP__BackingField = value;
		}
	}

	public GEDOJPFMCMG JONCJHGAKLE
	{
		get
		{
			return KNKAEBODKCG;
		}
		set
		{
			GEDOJPFMCMG kNKAEBODKCG = KNKAEBODKCG;
			if (value == null)
			{
				LoggerHelper.Error("UIManager CurMainRole不能赋值为空！");
				return;
			}
			KNKAEBODKCG = value;
			MPENGFBMNJI = KNKAEBODKCG;
			if (BattleSceneAudioListener.IMEHFOJFKKB != null)
			{
				BattleSceneAudioListener.IMEHFOJFKKB.MLCBIPNBJLE(KNKAEBODKCG.AEMIODFJKKJ.JLJJLHALGAD as GameObject);
			}
			if (value != kNKAEBODKCG)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(510u, JONCJHGAKLE);
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(580u, kNKAEBODKCG, JONCJHGAKLE);
		}
	}

	public NCNLJOAEJGK BMOOKBGPDKJ
	{
		get
		{
			return NIOJDEDCJON;
		}
		set
		{
			if (value == null)
			{
				LoggerHelper.Error("当前我方角色最新位置输入为空，找藤藤菜问他代码咋写的？");
			}
			else
			{
				NIOJDEDCJON = value;
			}
		}
	}

	public HCMEGELGGDA JHJDBECCFKK
	{
		[CompilerGenerated]
		get
		{
			return JOOGCEKPKIC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JOOGCEKPKIC__BackingField = value;
		}
	}

	public HOOKCBGHHLC HFCNFLKKPKL
	{
		[CompilerGenerated]
		get
		{
			return JEHHCAOHMKP__BackingField;
		}
		[CompilerGenerated]
		set
		{
			JEHHCAOHMKP__BackingField = value;
		}
	}

	public HOOKCBGHHLC KPMHNELMAEK
	{
		[CompilerGenerated]
		get
		{
			return ALKGNOKMACD__BackingField;
		}
		[CompilerGenerated]
		set
		{
			ALKGNOKMACD__BackingField = value;
		}
	}

	public HCMEGELGGDA GFBNLIOALJA
	{
		[CompilerGenerated]
		get
		{
			return BINKJHGHDGD__BackingField;
		}
		[CompilerGenerated]
		set
		{
			BINKJHGHDGD__BackingField = value;
		}
	}

	public GEDOJPFMCMG MPENGFBMNJI
	{
		get
		{
			return BAMFPGGINAK;
		}
		set
		{
			BAMFPGGINAK = value;
			if (BAMFPGGINAK == null)
			{
				EMKPGLBFOED.CFFHPHLMJFF("CurrentRole == null");
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(625u, value);
		}
	}

	public float HDLBGJMLGIM => NGMLBCOMMJG;

	public bool CMJMHIBLKGH
	{
		get
		{
			return PHJFMIBDCIG;
		}
		set
		{
			PHJFMIBDCIG = value;
		}
	}

	public long IMHKCEKGNAG
	{
		get
		{
			return DHJELDIMEFG;
		}
		set
		{
			if (DHJELDIMEFG != value)
			{
				DHJELDIMEFG = value;
				Singleton<MessageSystemEx>.Instance.SendMessage(731u);
			}
		}
	}

	public IMACBEIAMOK.GGBGFEBMBIA HEIDPBLHENE
	{
		get
		{
			return BFGIAEAFNHC;
		}
		set
		{
			BFGIAEAFNHC = value;
		}
	}

	public StageBattle.Types.SLGAddtionalEvent HLCAGMFLHHD
	{
		[CompilerGenerated]
		get
		{
			return NIFNAIHADHP__BackingField;
		}
		[CompilerGenerated]
		set
		{
			NIFNAIHADHP__BackingField = value;
		}
	}

	public NDDDLCFHEHL MAEKONGFNPP => (NDDDLCFHEHL)IMGJCKONECM.MLELCDCCKKC;

	public bool GFOKEEHLKJK
	{
		get
		{
			return PGFIHABBJNB;
		}
		set
		{
			if (PGFIHABBJNB != value)
			{
				PGFIHABBJNB = value;
				Singleton<MessageSystemEx>.Instance.SendMessage(730u);
			}
		}
	}

	public GEDOJPFMCMG HIMPBGHLEBJ(bool HLMFEMPKOEP = true)
	{
		return BIMCLOHHBJJ();
	}

	public GEDOJPFMCMG MELGOEAMLCP(bool GNNMPHMIFFF = true, bool CJCAAIDDFLI = true)
	{
		GEDOJPFMCMG gEDOJPFMCMG = JONCJHGAKLE;
		Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FIODGKHBNAF(GBMIEDHBDOM, DAGPDPOAKJP);
		for (int num = DAGPDPOAKJP.Count - 1; num >= 0; num--)
		{
			HCMEGELGGDA hCMEGELGGDA = DAGPDPOAKJP.get_Item(num);
			if (hCMEGELGGDA != null && ((!(hCMEGELGGDA is IMIPKEGHHMP) && CJCAAIDDFLI) || hCMEGELGGDA.LADOMFNPHAO || hCMEGELGGDA.IIKLIGKJFEH))
			{
				DAGPDPOAKJP.Remove(hCMEGELGGDA);
			}
		}
		if (DAGPDPOAKJP.Count <= 0)
		{
			return null;
		}
		if (gEDOJPFMCMG == null)
		{
			return DAGPDPOAKJP.get_Item(0);
		}
		int num2 = -1;
		for (int i = 0; i < DAGPDPOAKJP.Count; i++)
		{
			if (DAGPDPOAKJP.get_Item(i).GPNEDNDNELJ == gEDOJPFMCMG.GPNEDNDNELJ)
			{
				num2 = i;
			}
		}
		if (num2 >= 0)
		{
			if (GNNMPHMIFFF)
			{
				num2 = ((num2 != DAGPDPOAKJP.Count - 1) ? (num2 + 1) : 0);
			}
			else
			{
				num2 = ((num2 != 0) ? (num2 - 1) : (DAGPDPOAKJP.Count - 1));
			}
			return DAGPDPOAKJP.get_Item(num2);
		}
		return null;
	}

	public bool JPFEGKINDPE(long IHCHOJFOAAJ)
	{
		if (HDJBLLMJFGP != null && HDJBLLMJFGP.BPICINGCFAP(IHCHOJFOAAJ, out var GJDBMFBMHBB))
		{
			return !GJDBMFBMHBB.BPILEHJOEJO;
		}
		return false;
	}

	public NNBHOMELDPG LJPIBCIJCKJ(bool HLMFEMPKOEP = true)
	{
		return NNBHOMELDPG.Nothing;
	}

	public void BCFPBHNMAOC()
	{
		CAOPDILONBK = 0;
		IHJAMAJDEKL = false;
		NJFDMCHBFHK = false;
		NHFPDMLHCEM = false;
		CEBLJALDKEF = false;
		KCHPONNKJLN = false;
		JKBOKGMPBGF = false;
		GGCGLHNKPDB = false;
		EBEAAFMGODF = false;
		FAGJOOGJMAL = false;
		JLJGFBOEFOD = false;
		if (EGIPHAPNDMJ)
		{
			EGIPHAPNDMJ = false;
			MKDBFMFNLME = false;
			Singleton<MessageSystemEx>.Instance.RemoveListener(659u, NEPGGHMKFPB);
			if (DGCNFHCIHFP != null)
			{
				UnityEngine.Object.Destroy(DGCNFHCIHFP.gameObject);
				DGCNFHCIHFP = null;
			}
			if (OEKBNKMNFFF != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(OEKBNKMNFFF);
			}
			OEKBNKMNFFF = null;
			AJMJMLOJEIL = DOIAAKIFOEE.JEIFNAKHAIM.Normal;
			FFIJBOIFDHI = DOIAAKIFOEE.JEIFNAKHAIM.Normal;
			DPNLECBGFGI();
			ENGPICKCHCL?.NIJCKENBIHJ();
			JHJDBECCFKK = null;
			OPMAEOECDFP = null;
			KNKAEBODKCG = null;
			BAMFPGGINAK = null;
			NIOJDEDCJON = null;
			JEGKFCOOABH = null;
			BEIBGEIJAFF = false;
			HFCNFLKKPKL = null;
			KPMHNELMAEK = null;
			GFBNLIOALJA = null;
			EPECFMKCCGA = null;
			DAGPDPOAKJP.Clear();
			FLOCAMLOCGB.Clear();
			MNEEDKFAEAC.Clear();
			NBKMBLKFDFK = 0;
			IMHKCEKGNAG = 0L;
			DOKMAFJFFFB = false;
			LMJKKCCJNNG = false;
			KGHLEPGFPFG = false;
			GHLLKHOMPEM = false;
			LPOPPMCHBAD?.Clear();
			PDHLEDAGPFI = null;
			IKLDBOIPDDN = false;
			EGDMGJKHIKH.Clear();
			GPECKNBFODK.Clear();
			FLOCAMLOCGB.Clear();
			HPAELABOHDD?.Clear();
			PACOKBOOLNI?.Clear();
			JLKKHPJHGGG?.Clear();
			HDJBLLMJFGP = null;
			HLCAGMFLHHD = null;
			BFGIAEAFNHC = null;
			PLIAKPIMEOB = null;
			MKFKIGOPDGB = null;
			PGKMBDOLAHE = null;
			IMGJCKONECM = null;
		}
	}

	public uint HPCEELMELLF()
	{
		return CBNFIGPGPBK++;
	}

	public string HJDLFOCBJPE(Unique DOGCJFDKLOB)
	{
		if (APKALADMIMI != null && APKALADMIMI is DKEDLAFMGNI dKEDLAFMGNI)
		{
			return dKEDLAFMGNI.NFMKJCPHOFH(DOGCJFDKLOB);
		}
		return string.Empty;
	}

	public void MEAHIGIOONE(NNBHOMELDPG PLDNADKNAIA, HCMEGELGGDA BCEIOAPBEGC)
	{
		if (NGDCBNCMKOJ.TryGetValue(PLDNADKNAIA, out var value) && value != 0)
		{
			PDOCNHDPILG.CBBIHBMBHCF(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(value), BCEIOAPBEGC.BOJNNPENBGF.HEAKDELLBPK));
		}
		IMGJCKONECM.DBKDFKOEEIF.SendMessage(81u, null, BCEIOAPBEGC);
		Singleton<MessageSystemEx>.Instance.SendMessage(221003u, JONCJHGAKLE, BCEIOAPBEGC);
	}

	public void EDEEJPGNJDP()
	{
		if (PGKMBDOLAHE != null)
		{
			((DKEDLAFMGNI)PGKMBDOLAHE.AKKOFPMMLNN).BIGJLLADPJK();
		}
	}

	public void OLFJIELPBMD()
	{
		FFLOGEICGNF fFLOGEICGNF = IMGJCKONECM.NKGFNBPBCGI<FFLOGEICGNF>();
		LPOPPMCHBAD.Clear();
		foreach (BOOLOCPEPFN item2 in fFLOGEICGNF.JLACLGKNGDE())
		{
			if (item2.BFNMHCFDELN != IFCEHBFCGPK.Create)
			{
				continue;
			}
			foreach (NONONOMHIAO item3 in LPOPPMCHBAD)
			{
				if (item3.HCJPPENCLFB == item2.HCJPPENCLFB)
				{
					LoggerHelper.Error("重复加入delayskill");
				}
			}
			NONONOMHIAO item = new NONONOMHIAO(item2);
			LPOPPMCHBAD.Add(item);
		}
	}

	public void FEHAEIAOIAM()
	{
		foreach (int item in LKPKEOCIFAI.NFHGNKKDPII.FJEOHIMEANO.ToList())
		{
			if (PLIAKPIMEOB.IHCHOJFOAAJ == item)
			{
				OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(PLIAKPIMEOB.IHCHOJFOAAJ);
				if (oJKLJBHFLLF != null && oJKLJBHFLLF.IGAHIEELFOG < 1)
				{
					DOIAAKIFOEE.NKHPFEJAKMB = 40f;
					DOIAAKIFOEE.JJCKEGMLLEG = DOIAAKIFOEE.APPKFCMCALF;
					DOIAAKIFOEE.HGIFCJABNKJ = JEDDCELOEPH.JEEDBIGHHOM.Performance;
					break;
				}
			}
		}
	}

	public void AKINLDGCAFN()
	{
		GNIMGCPOOOO = true;
		KGNGEJIKNCI.Clear();
	}

	public void MOIGGPHCFAL()
	{
		DMGNLMPILFF CS_0024_003C_003E8__locals5 = new DMGNLMPILFF();
		if (CHIFNAOACJL.Count != 0)
		{
			CS_0024_003C_003E8__locals5.mainRoleGrid = JONCJHGAKLE.BHHDFGNPJGE;
			CHIFNAOACJL.Sort((GEDOJPFMCMG role1, GEDOJPFMCMG role2) =>
			{
				int num = OEOECJDKKGM.MKPBIDFIDEH(role1.BHHDFGNPJGE.HMAFMFPMMAA, role1.BHHDFGNPJGE.PDJKLHDPGMC, CS_0024_003C_003E8__locals5.mainRoleGrid.HMAFMFPMMAA, CS_0024_003C_003E8__locals5.mainRoleGrid.PDJKLHDPGMC);
				int value = OEOECJDKKGM.MKPBIDFIDEH(role2.BHHDFGNPJGE.HMAFMFPMMAA, role2.BHHDFGNPJGE.PDJKLHDPGMC, CS_0024_003C_003E8__locals5.mainRoleGrid.HMAFMFPMMAA, CS_0024_003C_003E8__locals5.mainRoleGrid.PDJKLHDPGMC);
				return num.CompareTo(value);
			});
		}
	}

	private TurnAnimationController BGODAMGJCFN()
	{
		GameObject gameObject = Singleton<KOOODOBOGBA>.Instance.PKOABFKOMGC.gameObject;
		OEKBNKMNFFF = Singleton<JIHMNDGPNMF>.Instance.FEFGPJKFHJM("TurnSwitch/TurnChangeV2.prefab", MOAEJIFDJCF: false);
		GameObject gameObject2 = UnityEngine.Object.Instantiate(OEKBNKMNFFF, gameObject.transform);
		gameObject2.SetActive(value: false);
		return gameObject2.GetComponent<TurnAnimationController>();
	}

	public void KGMIGKMNCKA(int LMPKNNDBFFF = 1)
	{
		NBKMBLKFDFK -= LMPKNNDBFFF;
		NBKMBLKFDFK = math.max(NBKMBLKFDFK, 0);
	}

	public void FIPCMNMDGAD(COFKOADEIAK BHKANBKGFNA, FIKEIAGFHKJ FGFDEEDIBAO)
	{
		IMGJCKONECM = BHKANBKGFNA.EMLACPILNKI() as MLGCBFDMNPA;
		PGKMBDOLAHE = BHKANBKGFNA;
		PLIAKPIMEOB = FGFDEEDIBAO.PLIAKPIMEOB;
		EGIPHAPNDMJ = true;
		PLPMIMIMGCB = BHKANBKGFNA.PLPMIMIMGCB;
		DBMGDBBBBCD = false;
		LNPMLNGOOPK = true;
		GPECKNBFODK.Clear();
	}

	private void NHNONIFNDPM(long AKLFCLCNLME, bool MNGLPOFPAMO = true)
	{
		IMHKCEKGNAG = AKLFCLCNLME;
		PHJFMIBDCIG = DHJELDIMEFG != 0L && KNKAEBODKCG.GPNEDNDNELJ != DHJELDIMEFG;
		if (MNGLPOFPAMO)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(5001224u, DHJELDIMEFG);
		}
		if (PHJFMIBDCIG)
		{
			HCMEGELGGDA hCMEGELGGDA = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(DHJELDIMEFG);
			if (hCMEGELGGDA != null)
			{
				if (hCMEGELGGDA.LADOMFNPHAO)
				{
					PHJFMIBDCIG = false;
					return;
				}
				GJMDEBILONP = hCMEGELGGDA.BOJNNPENBGF.HEAKDELLBPK;
			}
		}
		if (MNGLPOFPAMO)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(649u, DHJELDIMEFG);
		}
	}

	public void KOLGOMADMEO()
	{
		NHNONIFNDPM(IMGJCKONECM.FGCKOIFMBFB.OKKOBIGLBFL, MNGLPOFPAMO: false);
	}

	public void PLGFPFNMKKI(LHKFBABNPMG AAINHOHBDGH, DDHFNMNJJGP ENLGEOBCHGM)
	{
		if (AAINHOHBDGH != LHKFBABNPMG.State_None)
		{
			ENDMMDMBANB item = new ENDMMDMBANB
			{
				DCNCKLOKFJM = AAINHOHBDGH,
				DMLAAAJAFLL = ENLGEOBCHGM
			};
			EGDMGJKHIKH.Enqueue(item);
			NGMLBCOMMJG = Time.time;
			Singleton<MessageSystemEx>.Instance.SendMessage(101126u, this);
			GPECKNBFODK.Add(item);
		}
	}

	public void EJOPDDLKKON(long IOJPEFJHEJM)
	{
		PJCMFIJOAJA = IOJPEFJHEJM;
	}

	private void CNPBKPOBKKB()
	{
		if (EPOPKMJFPMO != null)
		{
			EPOPKMJFPMO.CNPBKPOBKKB();
		}
	}

	public bool BEBHIIAMDKK(HKGPJAKNMDP EELLGMAJIBP, NCNLJOAEJGK AHPBDLGGLLM)
	{
		JGLEJONPJJG jGLEJONPJJG = EELLGMAJIBP.GIHKAGKCKEL;
		if (jGLEJONPJJG == null)
		{
			return false;
		}
		if (EELLGMAJIBP.OHJJNCNJCCN.GFNLOHAAFDH.Count != 0)
		{
			if (EELLGMAJIBP.OHJJNCNJCCN.IMOIABNBOED && !EELLGMAJIBP.OHJJNCNJCCN.LKCGJIDKNHG && IMGJCKONECM.PHOLBPNDNGM.BEPLNHDONMN(AHPBDLGGLLM.GPNEDNDNELJ))
			{
				return false;
			}
			if ((EELLGMAJIBP.OHJJNCNJCCN.PHOIOIIFILL || !EELLGMAJIBP.OHJJNCNJCCN.IMOIABNBOED || AHPBDLGGLLM.GPNEDNDNELJ != jGLEJONPJJG.BHHDFGNPJGE.GPNEDNDNELJ) && IMGJCKONECM.NKGFNBPBCGI<FHFLFCAJMLJ>().CPMIADLLDOB(AHPBDLGGLLM, jGLEJONPJJG.BHHDFGNPJGE, EELLGMAJIBP) != null)
			{
				return true;
			}
		}
		else if (EELLGMAJIBP.OHJJNCNJCCN.PHOIOIIFILL || !EELLGMAJIBP.OHJJNCNJCCN.IMOIABNBOED || AHPBDLGGLLM.GPNEDNDNELJ != jGLEJONPJJG.BHHDFGNPJGE.GPNEDNDNELJ)
		{
			foreach (GLKMFDJKPKJ item in FJNDENGEJBG)
			{
				if (item.BHHDFGNPJGE.GPNEDNDNELJ == AHPBDLGGLLM.GPNEDNDNELJ)
				{
					return true;
				}
			}
		}
		return false;
	}

	public GEDOJPFMCMG BIMCLOHHBJJ(bool HOPEMEIHGEJ = false)
	{
		GEDOJPFMCMG gEDOJPFMCMG = JONCJHGAKLE;
		if (gEDOJPFMCMG == null || (!HOPEMEIHGEJ && gEDOJPFMCMG is HDNNIADDKFP) || gEDOJPFMCMG.GFBBPOKJGNF != GFBBPOKJGNF.kAlive || !gEDOJPFMCMG.OHAAPMNAEPF || !gEDOJPFMCMG.NFOLIDFJLEO)
		{
			GEDOJPFMCMG gEDOJPFMCMG2 = null;
			if (gEDOJPFMCMG == null)
			{
				gEDOJPFMCMG2 = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.JLMABJHLONF(GBMIEDHBDOM);
			}
			else
			{
				float num = float.MaxValue;
				List<GEDOJPFMCMG> list = global::CBJBMMNFNCJ<List<GEDOJPFMCMG>>.BPNNBLKPKGL();
				Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.PDNNEGPDELJ(GBMIEDHBDOM, list, GIPEKEEIOOH: true, HOPEMEIHGEJ);
				for (int i = 0; i < list.Count; i++)
				{
					if (list.get_Item(i).GFBBPOKJGNF == GFBBPOKJGNF.kAlive && list.get_Item(i).OHAAPMNAEPF && !list.get_Item(i).NFOLIDFJLEO && !list.get_Item(i).IIKLIGKJFEH && !Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.LHLBGHPDBGC(list.get_Item(i)))
					{
						float magnitude = (list.get_Item(i).AMPNKEIAONA - gEDOJPFMCMG.AMPNKEIAONA).magnitude;
						if (magnitude < num)
						{
							num = magnitude;
							gEDOJPFMCMG2 = list.get_Item(i);
						}
					}
				}
				global::CBJBMMNFNCJ<List<GEDOJPFMCMG>>.ReleaseGlobal(list);
			}
			if (gEDOJPFMCMG2 == null)
			{
				return null;
			}
			gEDOJPFMCMG = gEDOJPFMCMG2;
		}
		return gEDOJPFMCMG;
	}

	public bool LIPDEGNHBBO()
	{
		if (APKALADMIMI != null)
		{
			return APKALADMIMI.EEJDOMEICDN.PLICGIHDNMN;
		}
		return false;
	}

	public void NMIJDALPKFI()
	{
		PHGFDNIAIAN++;
		JHJDBECCFKK = null;
	}

	public void NILOENAJNFF()
	{
		GEDOJPFMCMG gEDOJPFMCMG = JONCJHGAKLE;
		if (gEDOJPFMCMG == null || gEDOJPFMCMG.GFBBPOKJGNF != GFBBPOKJGNF.kAlive || !gEDOJPFMCMG.OHAAPMNAEPF || gEDOJPFMCMG.NFOLIDFJLEO)
		{
			GEDOJPFMCMG gEDOJPFMCMG2 = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.JLMABJHLONF(PLPMIMIMGCB);
			if (gEDOJPFMCMG2 != null)
			{
				JONCJHGAKLE = gEDOJPFMCMG2;
				MPENGFBMNJI = JONCJHGAKLE;
			}
		}
	}

	public void OJHEIGGJAME(DHJEDKBKDOD IHIJNGMLPPK, bool HLMFEMPKOEP)
	{
		FLOCAMLOCGB.Enqueue(IHIJNGMLPPK);
		if (HLMFEMPKOEP)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(15u, this);
		}
	}

	private void NEPGGHMKFPB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if ((OJEFCEALLMA)DKMPBDOFJNA.NGKDJOAJPGD == OJEFCEALLMA.MandatoryTurnRole)
		{
			LDDOBJNCDCO();
		}
	}

	public bool ABFJIIMHKGB(out List<int> JALDDFCLHIK, out long MGCHOMNCHKJ)
	{
		JALDDFCLHIK = global::CBJBMMNFNCJ<List<int>>.BPNNBLKPKGL();
		JALDDFCLHIK.Clear();
		MGCHOMNCHKJ = 0L;
		bool result = false;
		OGNDAJIEOHA oGNDAJIEOHA = Singleton<OGNDAJIEOHA>.Instance;
		if (IMHKCEKGNAG != 0L)
		{
			GEDOJPFMCMG gEDOJPFMCMG = oGNDAJIEOHA.DKOAFMOOAJI.FCEHIPINJJN(oGNDAJIEOHA.IMHKCEKGNAG);
			if (gEDOJPFMCMG != null && gEDOJPFMCMG.ECMOHAMMPLH)
			{
				result = true;
				JALDDFCLHIK = gEDOJPFMCMG.MDJBHGPEGOD;
				MGCHOMNCHKJ = gEDOJPFMCMG.GPNEDNDNELJ;
			}
		}
		else if (oGNDAJIEOHA.JONCJHGAKLE.ECMOHAMMPLH)
		{
			GEDOJPFMCMG gEDOJPFMCMG2 = oGNDAJIEOHA.JONCJHGAKLE;
			JALDDFCLHIK = gEDOJPFMCMG2.MDJBHGPEGOD;
			MGCHOMNCHKJ = gEDOJPFMCMG2.GPNEDNDNELJ;
			result = true;
		}
		return result;
	}

	public JMONJFCHFJH KBJEEOMGKAI()
	{
		EPOPKMJFPMO = new MHNANCHBMJF(PLPMIMIMGCB, IMGJCKONECM);
		ENPGHMIDAKF = new MDDKDLDGMAF();
		ENPGHMIDAKF.LPGHBBNLIFA();
		EPLELGKIPMN = new JIOPDPDJLNI();
		EPLELGKIPMN.LPGHBBNLIFA();
		NBFEPNMCHFF = new DHGNLBAFFDO();
		NBFEPNMCHFF.LPGHBBNLIFA();
		MOILCNAFGDM = new NCIIIHOMKHO();
		MOILCNAFGDM.LPGHBBNLIFA();
		LEBLNACOKPJ = new JCIHICCNEEC();
		LEBLNACOKPJ.LPGHBBNLIFA(this, PLIAKPIMEOB);
		ECMFPPNAIJB = new MJKMFEBCKDJ();
		ECMFPPNAIJB.LPGHBBNLIFA(this);
		KABDBLCJGHN = new FNHHJLNCDCI();
		FNHHJLNCDCI.LPGHBBNLIFA(PLIAKPIMEOB.IHCHOJFOAAJ);
		Singleton<BACPBJAAMDE>.Instance.LPGHBBNLIFA(this, PLIAKPIMEOB);
		Singleton<INKLJKHHPFJ>.Instance.LPGHBBNLIFA();
		DGCNFHCIHFP = BGODAMGJCFN();
		NILOENAJNFF();
		JEPIDOGOOKG(StageSide.NAN, FMDHHEJLPML: false);
		CNPBKPOBKKB();
		FEHAEIAOIAM();
		JMONJFCHFJH result = Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICombatMainPanel, null, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		Singleton<JKKJNAHBGNJ>.Instance.LPGHBBNLIFA();
		return result;
	}

	public void NNPJODLHJNH(HCMEGELGGDA PDHFAINNMEP)
	{
		JHJDBECCFKK = PDHFAINNMEP;
		if (NPKHNPLPEAI)
		{
			JONCJHGAKLE = PDHFAINNMEP;
			MPENGFBMNJI = JONCJHGAKLE;
		}
	}

	public void AGOCBNJKFCJ()
	{
		DBMGDBBBBCD = false;
		LNPMLNGOOPK = true;
		BAMFPGGINAK = null;
		JEGKFCOOABH = null;
		IHJAMAJDEKL = false;
		GGCGLHNKPDB = true;
		JKBOKGMPBGF = true;
		BFGIAEAFNHC = null;
		FLOCAMLOCGB.Clear();
		IMGJCKONECM.DBKDFKOEEIF.SendMessage(101167u, this);
		Singleton<BACPBJAAMDE>.Instance.IPKFIHBCGGK();
		EOCIJMOMOBJ?.MDMHEPHHKKG();
		NCIIIHOMKHO?.MDMHEPHHKKG();
		EGDMGJKHIKH?.Clear();
		GPECKNBFODK?.Clear();
		PACOKBOOLNI.Clear();
		JLKKHPJHGGG.Clear();
	}

	public void FDCHEKJPFDJ(IBNIPDLJNJP MJCKAFAFJCH)
	{
		long num = MJCKAFAFJCH.KNKCELILFHF;
		if (num <= 0)
		{
			GEDOJPFMCMG gEDOJPFMCMG = DKOAFMOOAJI.LDFIKPKCBHF(PLPMIMIMGCB);
			if (gEDOJPFMCMG == null)
			{
				gEDOJPFMCMG = DKOAFMOOAJI.NDKHEIJFOGF(PLPMIMIMGCB);
			}
			JONCJHGAKLE = gEDOJPFMCMG;
		}
		else
		{
			GEDOJPFMCMG gEDOJPFMCMG2 = DKOAFMOOAJI.FCEHIPINJJN(num);
			if (gEDOJPFMCMG2 != null)
			{
				JONCJHGAKLE = gEDOJPFMCMG2;
			}
		}
		if (JONCJHGAKLE == null)
		{
			LoggerHelper.Error($"[Rebuild] 致命错误: BattleContext  nextRoleId:{num} CurMainRole is null!    下面打印所有BattleUnit:");
			foreach (KeyValuePair<long, GEDOJPFMCMG> item in DKOAFMOOAJI.OLIDDNBAMOL)
			{
				long key = item.Key;
				GEDOJPFMCMG value = item.Value;
				LoggerHelper.Error($"[Rebuild]   id:{key}  ConfigID:{value?.FFBPLOIDHDG}  gridId:{value?.BMIIGAFHLBN}  Name:{value?.HCDICJNFFIK}");
			}
		}
		else
		{
			LoggerHelper.Info($"[Rebuild] BattleContext  nextRoleId:{num}  ConfigID:{JONCJHGAKLE.FFBPLOIDHDG}  gridId:{JONCJHGAKLE.BMIIGAFHLBN}  Name:{JONCJHGAKLE.HCDICJNFFIK}");
		}
		HPGBPBFDLJD.NIJCKENBIHJ();
		PHGFDNIAIAN = 0;
	}

	public bool DPCHHDNPKLJ(StageSide ECPLMNIMDGH)
	{
		if (!HPAELABOHDD.TryGetValue(ECPLMNIMDGH, out var value))
		{
			value = true;
			HPAELABOHDD.Add(ECPLMNIMDGH, value: true);
		}
		return value;
	}

	public void JEPIDOGOOKG(StageSide ECPLMNIMDGH, bool FMDHHEJLPML)
	{
		if (!HPAELABOHDD.TryGetValue(ECPLMNIMDGH, out var value) || value != FMDHHEJLPML)
		{
			HPAELABOHDD.set_Item(ECPLMNIMDGH, FMDHHEJLPML);
			Singleton<MessageSystemEx>.Instance.SendMessage(546u, ECPLMNIMDGH);
		}
	}

	public bool MBOPBIPCMEP(StageSide ECPLMNIMDGH)
	{
		if (HPAELABOHDD.TryGetValue(ECPLMNIMDGH, out var value))
		{
			return value;
		}
		return false;
	}

	public void HFJHMFAIAAE(int APJEAGOCGHJ)
	{
		NBKMBLKFDFK = APJEAGOCGHJ;
		CAOPDILONBK = APJEAGOCGHJ;
	}

	public void KDPHBIDEFIL()
	{
		PHGFDNIAIAN = 0;
	}

	public void CMPLEDEJONM(NKHLABCOKNA MBAFEMAKGLC)
	{
		foreach (NONONOMHIAO item2 in LPOPPMCHBAD)
		{
			if (item2.HCJPPENCLFB == MBAFEMAKGLC.HCJPPENCLFB)
			{
				LoggerHelper.Error("重复加入delayskill");
				return;
			}
		}
		NONONOMHIAO item = new NONONOMHIAO(MBAFEMAKGLC);
		LPOPPMCHBAD.Add(item);
	}

	public uint OAECLABODEA()
	{
		if (CKLEBMNFDDA)
		{
			return DMAIBPDOCDD.CNEGNMJOJDI.JLPDCPNLMEA();
		}
		return PLIAKPIMEOB.OFPNIJOJJPE;
	}

	public void LDDOBJNCDCO()
	{
		NHNONIFNDPM(IMGJCKONECM.FGCKOIFMBFB.OKKOBIGLBFL);
	}

	public void DPNLECBGFGI()
	{
		if (EPOPKMJFPMO != null)
		{
			EPOPKMJFPMO.MHEEICBDOEE();
			EPOPKMJFPMO = null;
		}
		if (ENPGHMIDAKF != null)
		{
			ENPGHMIDAKF.BCFPBHNMAOC();
			ENPGHMIDAKF = null;
		}
		if (EPLELGKIPMN != null)
		{
			EPLELGKIPMN.GCOIBHGFMOC();
			EPLELGKIPMN = null;
		}
		if (NBFEPNMCHFF != null)
		{
			NBFEPNMCHFF.GCOIBHGFMOC();
			NBFEPNMCHFF = null;
		}
		if (MOILCNAFGDM != null)
		{
			MOILCNAFGDM.GCOIBHGFMOC();
			MOILCNAFGDM = null;
		}
		if (LEBLNACOKPJ != null)
		{
			LEBLNACOKPJ.GCOIBHGFMOC();
			LEBLNACOKPJ = null;
		}
		if (ECMFPPNAIJB != null)
		{
			ECMFPPNAIJB.GCOIBHGFMOC();
			ECMFPPNAIJB = null;
		}
		if (KABDBLCJGHN != null)
		{
			KABDBLCJGHN.GCOIBHGFMOC();
			KABDBLCJGHN = null;
		}
		if (LBPMHODEKFN != null)
		{
			LBPMHODEKFN.FKBEHNIDJED();
			LBPMHODEKFN = null;
		}
	}

	public bool MBJDMDONNHL()
	{
		if (APKALADMIMI != null)
		{
			return APKALADMIMI.GIEBGMMIGJD() > 0;
		}
		return true;
	}

	public void LPGHBBNLIFA(COFKOADEIAK BHKANBKGFNA, NLJMIDDLAFP FGFDEEDIBAO)
	{
		IMGJCKONECM = BHKANBKGFNA.EMLACPILNKI() as MLGCBFDMNPA;
		PGKMBDOLAHE = BHKANBKGFNA;
		PLIAKPIMEOB = FGFDEEDIBAO.PLIAKPIMEOB;
		EGIPHAPNDMJ = true;
		CAOPDILONBK = 0;
		MKDBFMFNLME = false;
		MKFKIGOPDGB = FGFDEEDIBAO;
		PLPMIMIMGCB = BHKANBKGFNA.PLPMIMIMGCB;
		DBMGDBBBBCD = false;
		LNPMLNGOOPK = true;
		GHLLKHOMPEM = false;
		FAGJOOGJMAL = false;
		JLJGFBOEFOD = false;
		GPECKNBFODK.Clear();
		PACOKBOOLNI.Clear();
		JLKKHPJHGGG.Clear();
		DCPOKIOEPFN = KHCGLGNNPJK;
		Singleton<MessageSystemEx>.Instance.AddListener(659u, NEPGGHMKFPB);
		Singleton<LEHIILJECNA>.Instance.NPDMGKJOMDO(IMGJCKONECM);
		ENGPICKCHCL?.LPGHBBNLIFA();
		IKLDBOIPDDN = true;
		FFIJBOIFDHI = DOIAAKIFOEE.JEIFNAKHAIM.Normal;
		EPECFMKCCGA = null;
		GameObject gameObject = BFKNODAKDKC.PHJDLEJBGBD(Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB);
		if (gameObject != null)
		{
			HJAEABIOCNA = gameObject.transform.rotation;
		}
		LBPMHODEKFN = new KMPMBPGNKBN();
	}

	public uint IGBLLONHDDJ()
	{
		uint result = 0u;
		if (CKLEBMNFDDA)
		{
			if (DMAIBPDOCDD.CNEGNMJOJDI.INJGIONHOLP)
			{
				return LKPKEOCIFAI.FNDKCHDODEH.PDCKPFFCFFH;
			}
			return DMAIBPDOCDD.CNEGNMJOJDI.FFEEEDMMDNO();
		}
		return result;
	}

	public T NBIBKCPKFHF<T>() where T : GBGKODMIKAO
	{
		if (IMGJCKONECM != null)
		{
			return IMGJCKONECM.NKGFNBPBCGI<T>();
		}
		return default;
	}
}
