using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using Sirenix.Utilities;
using Unity.Mathematics;
using UnityEngine;

public class DJPFBGFCPHG : global::IDMLPJNFGGC<DJPFBGFCPHG>
{
	public enum EPHFCPDEKGL
	{
		Explore = 1,
		Boss
	}

	public enum DOHLLONNFMI
	{
		WorldQuest = 1,
		GuildQuest,
		BossRush,
		EndReward
	}

	public enum LIKPMHEOGHO
	{
		Monster = 1,
		Collect,
		Exploration,
		Mapping
	}

	public enum MHPDHOEOGKF
	{
		Force = 1,
		Character,
		SupportTeam,
		Geography,
		Collection
	}

	public enum IHPBLDMPKBK
	{
		None,
		Tip,
		Completed,
		OnGoing
	}

	public enum GGPGJNPBINC
	{
		AreaPointsUp = 2,
		SupportTeamLevelUp = 40,
		SupportTeamIntensity = 41,
		AreaResourceUp = 43,
		AreaResourceUpByCollection = 44
	}

	public enum FOIJJDNBJFE
	{
		Common = 1,
		Difficult = 2,
		LowLevel = 8,
		Guidance = 9
	}

	public enum KGEOOMPPDFE
	{
		WorldQuest = 1,
		DailyQuest
	}

	public enum HCLIOCKFDBN
	{
		Finished,
		CanReceive,
		CanNotReceive,
		Expired
	}

	public class GLFENGBPAEA
	{
		public float KOHENAGFNJB;

		public float DPGBJOENADJ;

		public GLFENGBPAEA()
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

	public class BFDOCKHJAJG
	{
		public float KOHENAGFNJB;

		public float DPGBJOENADJ;

		public bool FAFOCFANPHH;

		public bool JOEHCBDOCIB;

		public uint OINLJGAIAHL;

		public uint FGBMALDIONO;

		public uint IFAGJBMDIEC;

		public uint BIMCAKCFJMN;

		public uint FINHGMBAMBJ;

		public uint HMINBPCJKPF;

		public BFDOCKHJAJG()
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

	public enum EILEBCMJJEJ
	{
		InvestigationPoints = 1,
		SupportIntensity,
		BaseActionPoints,
		CombatEfficiency,
		SupportUnitLevel,
		InGameBuff,
		SupportStrength,
		ResourceAbundance,
		BaseSupplies,
		ResourceEventWeight,
		ResourceOutput
	}

	[CompilerGenerated]
	private sealed class POGKADBJJBB
	{
		public DJPFBGFCPHG _003C_003E4__this;

		public bool isPast;

		internal bool JCFBBLILIEF(PKHHCCFIGGL iNode)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			throw /*Error near IL_0003: Stack underflow*/;
		}

		public POGKADBJJBB()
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

		internal bool OMJPLGJLCEB(PKHHCCFIGGL oNode)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			throw /*Error near IL_0003: Stack underflow*/;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct LHLAMIBAMHH
	{
		public CGKCKCMMIPA graph;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct EHLHHOCDAFD
	{
		public uint id;
	}

	[CompilerGenerated]
	private sealed class LJMNPHHFCMG
	{
		public DJPFBGFCPHG _003C_003E4__this;

		public uint questId;

		public LJMNPHHFCMG()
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

		internal long DIJPOJCMIBA(uint forceId)
		{
			return _003C_003E4__this.CAMEKMNNJPL(questId, forceId);
		}
	}

	[CompilerGenerated]
	private sealed class EJJEGLHFFMP
	{
		public uint phaseId;

		internal int GPKKJIHPEBG(uint a, uint b)
		{
			CEIFHFJPLJE cEIFHFJPLJE = Singleton<DJPFBGFCPHG>.Instance.NHNFIGFOCKK(a, phaseId);
			CEIFHFJPLJE cEIFHFJPLJE2 = Singleton<DJPFBGFCPHG>.Instance.NHNFIGFOCKK(b, phaseId);
			if (cEIFHFJPLJE.IJKEAFKNBND != cEIFHFJPLJE2.IJKEAFKNBND)
			{
				if (cEIFHFJPLJE.IJKEAFKNBND <= cEIFHFJPLJE2.IJKEAFKNBND)
				{
					return 1;
				}
				return -1;
			}
			if (cEIFHFJPLJE.MCGICLOLOFP != cEIFHFJPLJE2.MCGICLOLOFP)
			{
				if (cEIFHFJPLJE.MCGICLOLOFP >= cEIFHFJPLJE2.MCGICLOLOFP)
				{
					return 1;
				}
				return -1;
			}
			return a.CompareTo(b);
		}

		public EJJEGLHFFMP()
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
	private sealed class BEIDCMHENJO
	{
		public DJPFBGFCPHG _003C_003E4__this;

		public Func<bool> onBeforeOpen;

		public FPMEMJGMAJF _003C_003E9__1;

		internal void ILJEGPMINDO(int err2)
		{
			if (err2 == -1000001)
			{
				Func<bool> func = onBeforeOpen;
				if (func == null || func())
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarHuntReportPanel);
				}
				else
				{
					LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
				}
			}
		}

		public BEIDCMHENJO()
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

		internal void MPFLJEHGBEP(int err1)
		{
			if (err1 != -1000001)
			{
				return;
			}
			if (Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL() != 0)
			{
				_003C_003E4__this.KIJPJDEDNOA(NKGGHPAMPLD: false, (int num) =>
				{
					if (num == -1000001)
					{
						Func<bool> func2 = onBeforeOpen;
						if (func2 == null || func2())
						{
							Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarHuntReportPanel);
						}
						else
						{
							LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
						}
					}
				});
			}
			else
			{
				Func<bool> func = onBeforeOpen;
				if (func == null || func())
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarHuntReportPanel);
				}
				else
				{
					LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class FEGBHCPLIOH
	{
		public Func<bool> onBeforeOpen;

		public PBMKKOOMCDD showData;

		public FPMEMJGMAJF _003C_003E9__1;

		public FEGBHCPLIOH()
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

		internal void PPKFBICNGHB(int err3)
		{
			if (err3 == -1000001)
			{
				Func<bool> func = onBeforeOpen;
				if (func == null || func())
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarSurveyPanel, showData);
				}
				else
				{
					LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
				}
			}
		}

		internal void CPPCLPMJAFM(int err2)
		{
			if (err2 != -1000001)
			{
				return;
			}
			Singleton<BGOLELMCJCK>.Instance.BJHBBDCNAGG((int num) =>
			{
				if (num == -1000001)
				{
					Func<bool> func = onBeforeOpen;
					if (func == null || func())
					{
						Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarSurveyPanel, showData);
					}
					else
					{
						LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
					}
				}
			});
		}
	}

	[CompilerGenerated]
	private sealed class COEKJCAENHA
	{
		public DJPFBGFCPHG _003C_003E4__this;

		public Func<bool> onBeforeOpen;

		public FPMEMJGMAJF _003C_003E9__1;

		internal void KJAOKCMAKEI(int err2)
		{
			if (err2 == -1000001)
			{
				Func<bool> func = onBeforeOpen;
				if (func == null || func())
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarReportPanel);
				}
				else
				{
					LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
				}
			}
		}

		public COEKJCAENHA()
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

		internal void ELMKLOFIIPE(int err1)
		{
			if (err1 != -1000001)
			{
				return;
			}
			if (Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL() != 0)
			{
				_003C_003E4__this.CDBIDOCEJLI(NKGGHPAMPLD: false, 0u, (int num) =>
				{
					if (num == -1000001)
					{
						Func<bool> func2 = onBeforeOpen;
						if (func2 == null || func2())
						{
							Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarReportPanel);
						}
						else
						{
							LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
						}
					}
				});
			}
			else
			{
				Func<bool> func = onBeforeOpen;
				if (func == null || func())
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarReportPanel);
				}
				else
				{
					LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class PMNCHGJIPDP
	{
		public int current;

		public DJPFBGFCPHG _003C_003E4__this;

		internal int ABOJHLGMDNB(MFIGHDBBMCJ _)
		{
			return _003C_003E4__this.DNAIAKKPPFF(current);
		}

		public PMNCHGJIPDP()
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
	private sealed class PNHNEPLDOBJ
	{
		public Func<bool> onBeforeOpen;

		internal void GNKJHMAJECF(int err1)
		{
			if (err1 == -1000001)
			{
				Func<bool> func = onBeforeOpen;
				if (func == null || func())
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarSurveyPointPanel);
				}
				else
				{
					LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
				}
			}
		}

		public PNHNEPLDOBJ()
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

	private bool IGCFLMEGHLB;

	private uint CLNLEADAPPM;

	private MapField<uint, JHDIIKMDBDH> LPJGJFPCJOM = new MapField<uint, JHDIIKMDBDH>();

	private MapField<uint, bool> HILAABBFJJK = new MapField<uint, bool>();

	private MapField<uint, bool> HMKCKIJHNCI = new MapField<uint, bool>();

	private RepeatedField<uint> NGDMJJHGCMB = new RepeatedField<uint>();

	private MapField<uint, NDPEGOMGDOJ> HPMAKLFBBBB = new MapField<uint, NDPEGOMGDOJ>();

	private MapField<uint, OGINJDPJKKG.KPPENPGDPDN.GAJHIJGCLKE> FIOJJJKAFON = new MapField<uint, OGINJDPJKKG.KPPENPGDPDN.GAJHIJGCLKE>();

	private Dictionary<uint, CGKCKCMMIPA> DCNCFINLINJ = new Dictionary<uint, CGKCKCMMIPA>();

	private Dictionary<uint, CGKCKCMMIPA> OKCIILGEHEE = new Dictionary<uint, CGKCKCMMIPA>();

	private HashSet<uint> GJHGNHCEPLH = new HashSet<uint>();

	private HashSet<uint> IFMEAAIHADB = new HashSet<uint>();

	private Dictionary<uint, List<uint>> MAFHACLEILP = new Dictionary<uint, List<uint>>();

	private Dictionary<string, List<uint>> AOHECEPMHFB = new Dictionary<string, List<uint>>();

	private Dictionary<uint, uint> APEDGAIMFIM = new Dictionary<uint, uint>();

	[CompilerGenerated]
	private uint AHFCNGAGPGD__BackingField;

	[CompilerGenerated]
	private uint MKNGBFLNFDH__BackingField;

	private const string FEFCAGFOPNL = "GUILD_WAR_STAGE_CHANGE_POPPED";

	[CompilerGenerated]
	private uint NHPLHDGEMKA__BackingField;

	[CompilerGenerated]
	private uint FCFFGENJIAG__BackingField;

	public MapField<uint, uint> JFEPKJJNBMO;

	public MapField<uint, NDPEGOMGDOJ> BMIIHMFMMMA;

	private MapField<uint, uint> DBLAJHHIEOM;

	private MapField<uint, PBDLLBOKHMJ> OEDMNJJIJDP = new MapField<uint, PBDLLBOKHMJ>();

	private MapField<uint, CEIFHFJPLJE> HBDOINPGDIF = new MapField<uint, CEIFHFJPLJE>();

	private MapField<uint, uint> FNJGNBDCKLH = new MapField<uint, uint>();

	private MapField<uint, uint> MJJKGFGGKMA = new MapField<uint, uint>();

	private MapField<uint, uint> EOGIKNIHDJB = new MapField<uint, uint>();

	private bool ADOJCOBBJFH;

	private MapField<uint, uint> JMJGGOLOMNP = new MapField<uint, uint>();

	private Dictionary<uint, List<(uint, CEIFHFJPLJE)>> DMNNLIEJBIO = new Dictionary<uint, List<(uint, CEIFHFJPLJE)>>();

	private List<(uint, CEIFHFJPLJE)> PDEAOLADFFP = new List<(uint, CEIFHFJPLJE)>();

	private Dictionary<uint, HashSet<uint>> DFGOCEMENEE = new Dictionary<uint, HashSet<uint>>();

	private HashSet<uint> MBCGOKFGMII = new HashSet<uint>();

	private Dictionary<uint, HashSet<uint>> IHFLDMACHLA = new Dictionary<uint, HashSet<uint>>();

	private Dictionary<uint, MGJFKCGNEBJ> DCLEGJPJPNP = new Dictionary<uint, MGJFKCGNEBJ>();

	private Dictionary<uint, HashSet<uint>> CFEFKDKCMKB = new Dictionary<uint, HashSet<uint>>();

	private Dictionary<uint, int> JHKFFBEKJGA = new Dictionary<uint, int>();

	private List<(uint, int)> LBLPNEIHEIL = new List<(uint, int)>();

	private MapField<uint, PBDLLBOKHMJ> CKHFCFBCHKF = new MapField<uint, PBDLLBOKHMJ>();

	private MapField<uint, uint> PAPACIDHEFD = new MapField<uint, uint>();

	private GJKGCALKGAH PBPEDCOJOOP = new GJKGCALKGAH();

	private RepeatedField<uint> GJHNLCKPHMP = new RepeatedField<uint>();

	private CEIFHFJPLJE ECBKHFDHFPF = new CEIFHFJPLJE();

	private MCMAIMLKOCP KCBGOKIPAJF;

	[CompilerGenerated]
	private bool MOGAPKKCPCJ__BackingField;

	public MapField<uint, uint> CDEGEMGMABC = new MapField<uint, uint>();

	public RepeatedField<INFKLANCKHF> BJAMLOIFLBD = new RepeatedField<INFKLANCKHF>();

	public FBLHJKBNBMI CAPDKMPMLEC = new FBLHJKBNBMI();

	public RepeatedField<FBLHJKBNBMI> PDCPMLDAHLM = new RepeatedField<FBLHJKBNBMI>();

	public MapField<uint, uint> EHKHMHCBPHP = new MapField<uint, uint>();

	public RepeatedField<uint> PCDMDCIAPAO = new RepeatedField<uint>();

	public RepeatedField<JMPDKMGJHGP> PFNNHMHAEMI = new RepeatedField<JMPDKMGJHGP>();

	public RepeatedField<JMPDKMGJHGP> GAKLDEGMJIJ = new RepeatedField<JMPDKMGJHGP>();

	public RepeatedField<FDILLEHIEAH> ICLCLMHMEBD = new RepeatedField<FDILLEHIEAH>();

	public FDILLEHIEAH KGFNFFCCAPE = new FDILLEHIEAH();

	public uint GCMCHBAAIPK;

	public RepeatedField<HHMIHELLKCN> LLINDKNFABI = new RepeatedField<HHMIHELLKCN>();

	public RepeatedField<HHMIHELLKCN> GMFHKBFHMOM = new RepeatedField<HHMIHELLKCN>();

	public RepeatedField<NBCLEJGIAPP> KIMCNAMBACH = new RepeatedField<NBCLEJGIAPP>();

	public RepeatedField<NBCLEJGIAPP> NMPGPBLOCMJ = new RepeatedField<NBCLEJGIAPP>();

	private RepeatedField<NBCLEJGIAPP> DNAPCAPOKOM = new RepeatedField<NBCLEJGIAPP>();

	private const int GMIHMDJMCAB = 3;

	public const string HPBDAAFAEAN = "GuildWarReverseGunKey";

	private NCLIIFJBPNP HACFLICJODJ;

	private Dictionary<EILEBCMJJEJ, List<BFDOCKHJAJG>> JPJDDMMECMI = new Dictionary<EILEBCMJJEJ, List<BFDOCKHJAJG>>();

	public Dictionary<uint, uint> ELOLHFKDDAK = new Dictionary<uint, uint>();

	public Dictionary<uint, RepeatedField<uint>> GDMODBHNBAP = new Dictionary<uint, RepeatedField<uint>>();

	public uint EINIAHKENKF
	{
		[CompilerGenerated]
		get
		{
			return AHFCNGAGPGD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AHFCNGAGPGD__BackingField = value;
		}
	}

	public uint MAHOCGJIBAE
	{
		[CompilerGenerated]
		get
		{
			return MKNGBFLNFDH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MKNGBFLNFDH__BackingField = value;
		}
	}

	public string OIJFLAJCFAN => string.Format("{0}_{1}", "GUILD_WAR_STAGE_CHANGE_POPPED", NPNLLFBIADA());

	public uint FPHFDAOIECL
	{
		[CompilerGenerated]
		get
		{
			return NHPLHDGEMKA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NHPLHDGEMKA__BackingField = value;
		}
	}

	public uint JFKBNAJGFMN
	{
		[CompilerGenerated]
		get
		{
			return FCFFGENJIAG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FCFFGENJIAG__BackingField = value;
		}
	}

	public bool BMDNMBGINNA
	{
		[CompilerGenerated]
		get
		{
			return MOGAPKKCPCJ__BackingField;
		}
		[CompilerGenerated]
		set
		{
			MOGAPKKCPCJ__BackingField = value;
		}
	}

	public List<uint> KDKEBEDGODK => MNANDMHMCNN();

	public uint MGHAHEAOMCA
	{
		get
		{
			if (Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL() != 0)
			{
				return JFKBNAJGFMN;
			}
			return FPHFDAOIECL;
		}
	}

	public uint DOHNOKOAENJ
	{
		get
		{
			if (JFEPKJJNBMO != null && JFEPKJJNBMO.TryGetValue(MGHAHEAOMCA, out var value))
			{
				return value;
			}
			return 0u;
		}
	}

	public uint EDJOGLDMKIF => LGDJIOLOCEO(DOHNOKOAENJ, MGHAHEAOMCA);

	public uint FHKOLGJMMGN => LKPKEOCIFAI.KOIDGBKCHDA.GetDataById(NPNLLFBIADA()).APBBPHNOEAD;

	public RepeatedField<uint> CDKDAGLFIOM
	{
		get
		{
			uint num = 0u;
			uint num2 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			List<PNNLADICLEM> list = LKPKEOCIFAI.NHNOFHMEPIK.GetList();
			for (int i = 0; i < list.Count; i++)
			{
				if (list.get_Item(i).PAPJDGEPNMB == 2)
				{
					PNNLADICLEM pNNLADICLEM = list.get_Item(i);
					if (pNNLADICLEM.ACFFDNHHDGH <= num2 && num2 <= pNNLADICLEM.GINCOJIAGKC)
					{
						num = pNNLADICLEM.IHCHOJFOAAJ;
						break;
					}
				}
			}
			if (num != 0)
			{
				PNNLADICLEM dataById = LKPKEOCIFAI.NHNOFHMEPIK.GetDataById(num);
				if (dataById != null)
				{
					return dataById.AMCINFDGPOO;
				}
			}
			return new RepeatedField<uint>();
		}
	}

	public RepeatedField<NBCLEJGIAPP> MJFDPNPHDCJ
	{
		get
		{
			if (DNAPCAPOKOM.Count == 0)
			{
				DNAPCAPOKOM = new RepeatedField<NBCLEJGIAPP>();
				DNAPCAPOKOM.AddRange(KIMCNAMBACH);
				DNAPCAPOKOM.AddRange(NMPGPBLOCMJ);
				DNAPCAPOKOM.Sort((NBCLEJGIAPP a, NBCLEJGIAPP b) => b.CFAGEAGKLIM.KBHCBAHHAOO.CompareTo(a.CFAGEAGKLIM.KBHCBAHHAOO));
			}
			return DNAPCAPOKOM;
		}
	}

	public bool APKMDCCKLED()
	{
		if (!IKEFAGEKPMH())
		{
			return false;
		}
		KFJCEKBMONE kFJCEKBMONE = Singleton<BGOLELMCJCK>.Instance.PGPKHKBJJCN(Singleton<AccountNetCmdHandler>.Instance.GetUID());
		if (kFJCEKBMONE == null)
		{
			return false;
		}
		return kFJCEKBMONE.AHPPPHNPKEJ == LIPACBGJBON.JobLeader;
	}

	public uint CGMDOALAOID(uint NLNIODAMACF)
	{
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.BPJELIONLHO.GetDataById(NLNIODAMACF)?.BJHIGAPDGBP;
		if (repeatedField != null)
		{
			uint num = 0u;
			for (int i = 0; i < repeatedField.Count; i++)
			{
				INCHONNIDCI dataById = LKPKEOCIFAI.KJICDPDCKND.GetDataById(repeatedField[i]);
				num = Math.Max(num, dataById.PLBJLNMMDCI);
			}
			return num;
		}
		return 0u;
	}

	public bool INCEDHNOBDP(uint NHGLLMAGEMD)
	{
		return PGCDLFJOLEL.OOCOIBFDPPE(IKPPAKDAGPI(NHGLLMAGEMD), 0) == 1;
	}

	public bool JBOFPACNNKH(uint NDEOIFKAKOH)
	{
		MGJFKCGNEBJ dataById = LKPKEOCIFAI.NONLAAPKMGM.GetDataById(NDEOIFKAKOH);
		if (dataById == null)
		{
			return false;
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		return dataById.ACFFDNHHDGH <= num;
	}

	private void OCFGOCOEPMP(GEAEHGAMAFG IALCNEAMIKK)
	{
		for (int i = 0; i < IALCNEAMIKK.FNBBNBMIJLN.Count; i++)
		{
			JHGHDCBOGME dataById = LKPKEOCIFAI.DBDEMPBCFAM.GetDataById(IALCNEAMIKK.FNBBNBMIJLN[i]);
			if (dataById != null)
			{
				DOHAABGHFML(dataById.GEGHENLENEF).Add(IALCNEAMIKK.FNBBNBMIJLN[i]);
			}
		}
		OPLCAHFGOPJ();
	}

	private void OBLBAIACCLN()
	{
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/Activity/Activity_GuildWar/Root/WorldQuest", PAAJEECJNFO);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/Activity/Activity_GuildWar/Root/GuildQuest", DGHHKNCBOOI);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/Activity/Activity_GuildWar/Root/StoryInformation/Story", LOGEBPADFMH);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Activity_GuildWar_Information", KNGHBGBDHCF);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/Activity/Activity_GuildWar/Root/BossRushReward", KCIJIOHKBFK);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/Activity/Activity_GuildWar/Root/OutsideMission", EAAJDNDJNGJ);
	}

	public List<string> LJJEKLPOGCJ(uint JDIOPLGDMBD)
	{
		List<string> result = new List<string>();
		ANADPOOBMNK dataById = LKPKEOCIFAI.GLALCDMKPFL.GetDataById(JDIOPLGDMBD);
		if (dataById == null)
		{
			return result;
		}
		return dataById.AAIHONDHEGA.Split(':').ToList();
	}

	public void MEBBPEPODGP()
	{
		HILAABBFJJK.Clear();
		HMKCKIJHNCI.Clear();
		NGDMJJHGCMB.Clear();
		HPMAKLFBBBB.Clear();
		FIOJJJKAFON.Clear();
		DCNCFINLINJ.Clear();
		OKCIILGEHEE.Clear();
		GJHGNHCEPLH.Clear();
		IFMEAAIHADB.Clear();
		AOHECEPMHFB.Clear();
		MAFHACLEILP.Clear();
	}

	public bool IHOAHFPDGBL()
	{
		GGCJNLGIJMO gGCJNLGIJMO = EGEGKPAEANK();
		if (gGCJNLGIJMO == null)
		{
			return false;
		}
		if (gGCJNLGIJMO.BJIPADJCAAE != 1)
		{
			return gGCJNLGIJMO.BJIPADJCAAE == 3;
		}
		return true;
	}

	public void ONDPHDHPIPA(Func<bool> IOJCGOLHKMO = null)
	{
		BEIDCMHENJO CS_0024_003C_003E8__locals5 = new BEIDCMHENJO();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.onBeforeOpen = IOJCGOLHKMO;
		KIJPJDEDNOA(NKGGHPAMPLD: true, (int err1) =>
		{
			if (err1 == -1000001)
			{
				if (Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL() != 0)
				{
					CS_0024_003C_003E8__locals5._003C_003E4__this.KIJPJDEDNOA(NKGGHPAMPLD: false, (int num) =>
					{
						if (num == -1000001)
						{
							Func<bool> func2 = CS_0024_003C_003E8__locals5.onBeforeOpen;
							if (func2 == null || func2())
							{
								Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarHuntReportPanel);
							}
							else
							{
								LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
							}
						}
					});
				}
				else
				{
					Func<bool> func = CS_0024_003C_003E8__locals5.onBeforeOpen;
					if (func == null || func())
					{
						Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarHuntReportPanel);
					}
					else
					{
						LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
					}
				}
			}
		});
	}

	public bool PNFJJJBGNKC(long DPKPBBLKPHN, long GMHMHHBFNOP)
	{
		DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(DPKPBBLKPHN);
		DateTime dateTime2 = DKPKAKAEJLO.ODOGCFLNIEM(GMHMHHBFNOP);
		DateTime dateTime3 = NJLJGIPKOMP.PACNCHCJCGJ(dateTime.Year, dateTime.Month, dateTime.Day);
		DateTime dateTime4 = NJLJGIPKOMP.PACNCHCJCGJ(dateTime2.Year, dateTime2.Month, dateTime2.Day);
		if (dateTime3.Day == dateTime4.Day && dateTime3.Month == dateTime4.Month)
		{
			return dateTime3.Year == dateTime4.Year;
		}
		return false;
	}

	public uint KFFPALMPDGA(uint AMBEGJFIDFJ)
	{
		if (!ELOLHFKDDAK.TryGetValue(AMBEGJFIDFJ, out var value))
		{
			return 0u;
		}
		return value;
	}

	private int LOGEBPADFMH(MFIGHDBBMCJ CBJNHMPKKCN = null)
	{
		if (!IOLCMMJJNBC())
		{
			return 0;
		}
		GGCJNLGIJMO gGCJNLGIJMO = EGEGKPAEANK();
		if (gGCJNLGIJMO == null || gGCJNLGIJMO.BJIPADJCAAE == 1)
		{
			return 0;
		}
		uint num = FNPFEPLPGJC()?.ECEBHMECOGM ?? 0;
		if (num == 0)
		{
			return 0;
		}
		if ((HILAABBFJJK?.Count ?? 0) > 0)
		{
			foreach (KeyValuePair<uint, bool> item in HILAABBFJJK)
			{
				uint key = item.Key;
				if (!KDOMFABEJCI(key) || !PHMGHFPBBOE(key))
				{
					continue;
				}
				LJKBBEJFMPI dataById = LKPKEOCIFAI.MDKIHBNFKCG.GetDataById(key);
				if (dataById == null || dataById.NLNIODAMACF != num || dataById.PAPJDGEPNMB == 7 || dataById.PAPJDGEPNMB == 6)
				{
					continue;
				}
				if (!item.Value)
				{
					return 1;
				}
				foreach (uint item2 in dataById.NBLHJDLOIOB)
				{
					if (IDMJNGLGMMN(item2) && !KBPCLJEIBPM(item2))
					{
						return 1;
					}
				}
			}
		}
		return 0;
	}

	public bool GNPHIMNJBIK(AFOCEKCODKG OIMLABPHOKG)
	{
		GGCJNLGIJMO gGCJNLGIJMO = EGEGKPAEANK();
		if (gGCJNLGIJMO == null)
		{
			return false;
		}
		return gGCJNLGIJMO.BJIPADJCAAE == (uint)OIMLABPHOKG;
	}

	public bool BIJHFFNHIKL(uint JIIPEPEMJPO, uint JJDBINEHHEK)
	{
		JMECHAHFEJB dataById = LKPKEOCIFAI.PBHHAHIGFKH.GetDataById(JIIPEPEMJPO);
		if (dataById == null)
		{
			return true;
		}
		return BIJHFFNHIKL(dataById, JJDBINEHHEK);
	}

	public void KOLCFLHGCCE(Func<bool> IOJCGOLHKMO = null)
	{
		PNHNEPLDOBJ CS_0024_003C_003E8__locals2 = new PNHNEPLDOBJ();
		CS_0024_003C_003E8__locals2.onBeforeOpen = IOJCGOLHKMO;
		PKMHDPBJLPG((int err1) =>
		{
			if (err1 == -1000001)
			{
				Func<bool> func = CS_0024_003C_003E8__locals2.onBeforeOpen;
				if (func == null || func())
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarSurveyPointPanel);
				}
				else
				{
					LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
				}
			}
		});
	}

	public void BFIJHPPPFIJ()
	{
		OEDMNJJIJDP = null;
		HBDOINPGDIF = null;
		FNJGNBDCKLH = null;
		MJJKGFGGKMA = null;
		EOGIKNIHDJB = null;
		ADOJCOBBJFH = false;
		DMNNLIEJBIO.Clear();
		PDEAOLADFFP.Clear();
		DFGOCEMENEE.Clear();
		IHFLDMACHLA.Clear();
		CFEFKDKCMKB.Clear();
		MBCGOKFGMII.Clear();
		JHKFFBEKJGA.Clear();
		LBLPNEIHEIL.Clear();
		DCLEGJPJPNP.Clear();
		JMJGGOLOMNP.Clear();
		CKHFCFBCHKF.Clear();
		PAPACIDHEFD.Clear();
		PBPEDCOJOOP = new GJKGCALKGAH();
		GJHNLCKPHMP.Clear();
	}

	public bool NNGLFCNPEBM(uint IPOPMAMCKGL)
	{
		LJKBBEJFMPI dataById = LKPKEOCIFAI.MDKIHBNFKCG.GetDataById(IPOPMAMCKGL);
		if (dataById == null)
		{
			return false;
		}
		if ((FNPFEPLPGJC()?.ECEBHMECOGM ?? 0) != dataById.NLNIODAMACF)
		{
			return false;
		}
		long num = dataById.ACFFDNHHDGH;
		GGCJNLGIJMO gGCJNLGIJMO = EGEGKPAEANK();
		if (gGCJNLGIJMO == null)
		{
			return false;
		}
		return num <= gGCJNLGIJMO.GINCOJIAGKC;
	}

	private void IDIENAMHODL()
	{
		if (KCBGOKIPAJF != null)
		{
			KCBGOKIPAJF.OFCHJEBIIKP();
			KCBGOKIPAJF = null;
		}
	}

	public EKGHIEDEMBA LAIDPFCHFEB(uint GOLBJICPKEE, uint NLNIODAMACF)
	{
		KCLHJMIBIGJ dataById = LKPKEOCIFAI.NCJNKAMDEOH.GetDataById(NLNIODAMACF);
		if (dataById == null)
		{
			return null;
		}
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.EDGGLLGJMLH.GetDataById(dataById.IFPHLBGDADC)?.BJHIGAPDGBP;
		if (repeatedField != null)
		{
			uint num = 0u;
			for (int i = 0; i < repeatedField.Count; i++)
			{
				EKGHIEDEMBA dataById2 = LKPKEOCIFAI.GDLHHABMMDM.GetDataById(repeatedField[i]);
				if (!dataById2.OPPEMAANBJG)
				{
					if (GOLBJICPKEE >= num && GOLBJICPKEE < num + dataById2.GOLBJICPKEE)
					{
						return dataById2;
					}
					num += dataById2.GOLBJICPKEE;
					continue;
				}
				return dataById2;
			}
		}
		return null;
	}

	private void GEPCGLPOAPD(List<(uint, CEIFHFJPLJE)> OMIMAPFNPAL, (uint, CEIFHFJPLJE) DMLAAAJAFLL)
	{
		if (!BCGGHIEEFMK().Contains(DMLAAAJAFLL.Item1))
		{
			LoggerHelper.Info($"[GuildWar] 势力id不合法: {DMLAAAJAFLL.Item1}");
		}
		else
		{
			OMIMAPFNPAL.Add(DMLAAAJAFLL);
		}
	}

	public void PJOJIILMKMO()
	{
		PMJLFALIJAJ(HILAABBFJJK.Keys.ToList(), HMKCKIJHNCI.Keys.ToList(), (int code) =>
		{
			Singleton<EDKIFPKEJCF>.Instance.CHBLHFDLFMF("Main/Activity/Activity_GuildWar/Root/StoryInformation/Story");
		});
	}

	public bool MFANCJEHAIP(uint AMBEGJFIDFJ)
	{
		return KKLNCPLMLMM(AMBEGJFIDFJ) == HCLIOCKFDBN.CanReceive;
	}

	public void NLCIJFHFEOF(NPGJAHDHLAI IHIJNGMLPPK)
	{
		NGDMJJHGCMB = IHIJNGMLPPK.POEPPAICDGN;
		HPMAKLFBBBB = IHIJNGMLPPK.PBOAIIHLMIN;
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Activity_GuildWar_Information");
	}

	public bool AAKLBEOLMJD(uint PCBGAALPLEI)
	{
		KFKOHHDIAKG dataById = LKPKEOCIFAI.BKEBIMINHNF.GetDataById(PCBGAALPLEI);
		if (dataById == null)
		{
			return false;
		}
		return dataById.PAPJDGEPNMB == 2;
	}

	public PNNLADICLEM HOOINNPIBLL(uint ALILHFIFOGH, uint AMBEGJFIDFJ)
	{
		LKPKEOCIFAI.NHNOFHMEPIK.ForcePreLoadAll();
		foreach (PNNLADICLEM item in LKPKEOCIFAI.NHNOFHMEPIK.GetList())
		{
			if (item.KOIOGLNOFPH == ALILHFIFOGH && item.GEGHENLENEF == AMBEGJFIDFJ)
			{
				return item;
			}
		}
		return null;
	}

	public bool IDHAIIMLNOE(uint ACOGBFCMBAL)
	{
		if (IFMEAAIHADB.Count == 0)
		{
			PFHDFBCBEDJ();
		}
		return IFMEAAIHADB.Contains(ACOGBFCMBAL);
	}

	public List<uint> MLCLIOEOJMB(uint JIIPEPEMJPO)
	{
		List<uint> list = new List<uint>();
		if (!NKJAMLPNIJL(JIIPEPEMJPO))
		{
			return list;
		}
		if (LKPKEOCIFAI.NHNOFHMEPIK.GetDataById(JIIPEPEMJPO) == null)
		{
			return list;
		}
		for (uint num = 1u; num <= 3; num++)
		{
			if (!CGJIMELAKFI(JIIPEPEMJPO, num) && FMBMMHNBCKC(JIIPEPEMJPO, num) && EBLDMJEJDJE(JIIPEPEMJPO))
			{
				list.Add(num);
			}
		}
		return list;
	}

	public void ELFOOINGMFM(uint ALILHFIFOGH, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		JFBDDHPEMHG jFBDDHPEMHG = new JFBDDHPEMHG();
		jFBDDHPEMHG.LMCKFHOGJDO = NPNLLFBIADA();
		jFBDDHPEMHG.FKIOOCKKJKG = ALILHFIFOGH;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(jFBDDHPEMHG, JJKNCOLEFOO);
	}

	public void BFNEEDHFOJG(OBJOLGFCDLG IHIJNGMLPPK)
	{
		CLNLEADAPPM = 0u;
		IGCFLMEGHLB = false;
	}

	private int DNAIAKKPPFF(int JFDBEBMJNEE)
	{
		if (!IOLCMMJJNBC())
		{
			return 0;
		}
		GGCJNLGIJMO gGCJNLGIJMO = EGEGKPAEANK();
		if (gGCJNLGIJMO == null || gGCJNLGIJMO.BJIPADJCAAE == 3)
		{
			return 0;
		}
		Dictionary<uint, List<uint>> dictionary = EFAJANDIFIB();
		List<uint> list = new List<uint>();
		foreach (KeyValuePair<uint, List<uint>> item in dictionary)
		{
			list.Add(item.Key);
		}
		list.Sort((uint x, uint y) => x.CompareTo(y));
		if (JFDBEBMJNEE >= list.Count)
		{
			return 0;
		}
		uint num = list.get_Item(JFDBEBMJNEE);
		dictionary.TryGetValue(num, out var value);
		if (value == null)
		{
			return 0;
		}
		uint num2 = KFFPALMPDGA(num);
		RepeatedField<uint> repeatedField = DOHAABGHFML(num);
		for (int num3 = 0; num3 < value.Count; num3++)
		{
			if (LKPKEOCIFAI.DBDEMPBCFAM.GetDataById(value.get_Item(num3)).CFPDINLKEEA <= num2 && !repeatedField.Contains(value.get_Item(num3)))
			{
				return 1;
			}
		}
		return 0;
	}

	public void DJODDPAOIDM()
	{
		PGCDLFJOLEL.IAJOODHADFC("GuildWar_EveryDay_WorldJudge", DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD().ToString());
	}

	public CEIFHFJPLJE NHNFIGFOCKK(uint ALILHFIFOGH, uint AMBEGJFIDFJ)
	{
		PNNLADICLEM pNNLADICLEM = HOOINNPIBLL(ALILHFIFOGH, AMBEGJFIDFJ);
		if (pNNLADICLEM != null && CKHFCFBCHKF.TryGetValue(pNNLADICLEM.IHCHOJFOAAJ, out var value) && value != null && value.BHIIBCPEPKG.TryGetValue(ALILHFIFOGH, out var value2))
		{
			return value2;
		}
		return ECBKHFDHFPF;
	}

	public bool FNIEDNCOEKP()
	{
		return ADOJCOBBJFH;
	}

	public Dictionary<uint, List<uint>> EFAJANDIFIB()
	{
		Dictionary<uint, List<uint>> dictionary = new Dictionary<uint, List<uint>>();
		Dictionary<uint, List<uint>> dictionary2 = new Dictionary<uint, List<uint>>();
		uint num = NPNLLFBIADA();
		ALKDEBFOGJD dataById = LKPKEOCIFAI.KOIDGBKCHDA.GetDataById(num);
		if (dataById == null)
		{
			return dictionary2;
		}
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.MPCCEALCGAN.GetDataById(dataById.CGPCNEJMHPD)?.BJHIGAPDGBP;
		if (repeatedField != null)
		{
			for (int i = 0; i < repeatedField.Count; i++)
			{
				JHGHDCBOGME dataById2 = LKPKEOCIFAI.DBDEMPBCFAM.GetDataById(repeatedField[i]);
				if (!dictionary.TryGetValue(dataById2.GEGHENLENEF, out var value))
				{
					value = new List<uint>();
					dictionary.Add(dataById2.GEGHENLENEF, value);
				}
				value.Add(repeatedField[i]);
			}
			foreach (KeyValuePair<uint, List<uint>> item in dictionary)
			{
				dictionary2.Add(item.Key, item.Value.OrderBy((uint o) => LKPKEOCIFAI.DBDEMPBCFAM.GetDataById(o).CFPDINLKEEA).ToList());
			}
		}
		return dictionary2;
	}

	public int DGHHKNCBOOI(MFIGHDBBMCJ CBJNHMPKKCN = null)
	{
		if (!IOLCMMJJNBC())
		{
			return 0;
		}
		GEHFOOKPGAI gEHFOOKPGAI = LFLJDDMIPHP();
		if (gEHFOOKPGAI == null)
		{
			return 0;
		}
		List<uint> list = FLFOJJHDGPO(gEHFOOKPGAI.IHCHOJFOAAJ);
		bool flag = CMMIFKMIIJO(gEHFOOKPGAI.IHCHOJFOAAJ);
		if (!((list.Count > 0) | flag))
		{
			return 0;
		}
		return 1;
	}

	public void GDFMMMMFDJM(LDKAHEBLBMJ PNAABFMFOBI, Func<bool> IOJCGOLHKMO = null)
	{
		FEGBHCPLIOH CS_0024_003C_003E8__locals4 = new FEGBHCPLIOH();
		CS_0024_003C_003E8__locals4.onBeforeOpen = IOJCGOLHKMO;
		CS_0024_003C_003E8__locals4.showData = new PBMKKOOMCDD
		{
			CJNHNOMOOOA = PNAABFMFOBI
		};
		if (Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL() == 0)
		{
			return;
		}
		BPMNIONDNHL(GMDHDIBKINA.DFBAMJMDJBB, GMDHDIBKINA.GJDGDAFFBNL, (int err2) =>
		{
			if (err2 == -1000001)
			{
				Singleton<BGOLELMCJCK>.Instance.BJHBBDCNAGG((int num) =>
				{
					if (num == -1000001)
					{
						Func<bool> func = CS_0024_003C_003E8__locals4.onBeforeOpen;
						if (func == null || func())
						{
							Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarSurveyPanel, CS_0024_003C_003E8__locals4.showData);
						}
						else
						{
							LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
						}
					}
				});
			}
		});
	}

	public GGCJNLGIJMO PCBOBAOHPLA()
	{
		ALKDEBFOGJD aLKDEBFOGJD = FNPFEPLPGJC();
		CBKAPIIHNKG dataById = LKPKEOCIFAI.GMAHKDHHPPO.GetDataById(aLKDEBFOGJD?.OEHOAGIEBKF ?? 0);
		if (dataById == null || dataById.BJHIGAPDGBP.Count == 0)
		{
			return null;
		}
		return LKPKEOCIFAI.MPGNODMMEAI.GetDataById(dataById.BJHIGAPDGBP[dataById.BJHIGAPDGBP.Count - 1]);
	}

	public bool DMLILHMBKIH()
	{
		return Singleton<AccountNetCmdHandler>.Instance.GetLevel() < LKPKEOCIFAI.HJEOEEHIBHG.BAOEPAKCDLP;
	}

	public bool GJLBIHJEJAK(uint JIIPEPEMJPO, uint JJDBINEHHEK)
	{
		JMECHAHFEJB dataById = LKPKEOCIFAI.PBHHAHIGFKH.GetDataById(JIIPEPEMJPO);
		if (dataById == null)
		{
			return false;
		}
		uint num = KIHGAMPGKPI(JIIPEPEMJPO);
		uint num2 = 0u;
		switch (JJDBINEHHEK)
		{
		case 1u:
			num2 = dataById.DGGAMPLJNPD;
			break;
		case 2u:
			num2 = dataById.BCGIFDMLMHD;
			break;
		case 3u:
			num2 = dataById.PJMBNHJDAJN;
			break;
		case 4u:
			num2 = dataById.JBPAPOGIEDA;
			break;
		default:
			return false;
		}
		return num >= num2;
	}

	public uint NHJNLNNLINM(uint GOLBJICPKEE, uint NLNIODAMACF, List<(uint, string)> PECHCGIGDGI = null)
	{
		uint num = 1u;
		if (NLNIODAMACF == 0)
		{
			return num;
		}
		PHFKIILDCHI dataById = LKPKEOCIFAI.EDGGLLGJMLH.GetDataById(NLNIODAMACF);
		uint num2 = 0u;
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			EKGHIEDEMBA dataById2 = LKPKEOCIFAI.GDLHHABMMDM.GetDataById(item);
			PECHCGIGDGI?.Add((dataById2.OEHBJHOIKDN, dataById2.OHONBAIHFMB));
			if (dataById2.OPPEMAANBJG)
			{
				if (dataById2.GOLBJICPKEE == 0)
				{
					LoggerHelper.Error("[GuildWar] Repeat 声望升至下一级所需 exp = 0!");
					break;
				}
				for (num2 += dataById2.GOLBJICPKEE; GOLBJICPKEE >= num2; num2 += dataById2.GOLBJICPKEE)
				{
					num++;
					PECHCGIGDGI?.Add((dataById2.OEHBJHOIKDN, dataById2.OHONBAIHFMB));
				}
				break;
			}
			num2 += dataById2.GOLBJICPKEE;
			if (GOLBJICPKEE < num2)
			{
				break;
			}
			num++;
		}
		return num;
	}

	public (uint, int) LDMDBKBHGMG(uint JIIPEPEMJPO, int LLHOLOLDGHL)
	{
		if (!DMNNLIEJBIO.TryGetValue(JIIPEPEMJPO, out var value))
		{
			LoggerHelper.Info($"[GuildWar-WorldQuest] 没有找到世界任务排名数据:questId[{JIIPEPEMJPO}]");
			value = new List<(uint, CEIFHFJPLJE)>();
			JFALPPBEEDB(value);
			DMNNLIEJBIO.set_Item(JIIPEPEMJPO, value);
		}
		if (LLHOLOLDGHL > value.Count)
		{
			LoggerHelper.Info($"[GuildWar-WorldQuest] 目标排名超过数据数量:questId[{JIIPEPEMJPO}] | rank[{LLHOLOLDGHL}] | Count[{value.Count}]");
			return (0u, 0);
		}
		return (value.get_Item(LLHOLOLDGHL - 1).Item1, (int)value.get_Item(LLHOLOLDGHL - 1).Item2.IJKEAFKNBND);
	}

	public List<uint> HOBAOCDBFCL(uint ALILHFIFOGH, uint AMBEGJFIDFJ)
	{
		List<uint> list = new List<uint>();
		for (int i = 0; i < 5; i++)
		{
			if (NPOIBMJBAJG(ALILHFIFOGH, AMBEGJFIDFJ, i) == HCLIOCKFDBN.CanReceive)
			{
				list.Add((uint)(i + 1));
			}
		}
		return list;
	}

	public void KIJPJDEDNOA(bool NKGGHPAMPLD, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		GOIFFNPCJAN gOIFFNPCJAN = new GOIFFNPCJAN();
		gOIFFNPCJAN.LMCKFHOGJDO = NPNLLFBIADA();
		gOIFFNPCJAN.COLCLFFJDDI = NKGGHPAMPLD;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(gOIFFNPCJAN, JJKNCOLEFOO);
	}

	public bool MONPLHCLHEE(uint JIIPEPEMJPO, uint JJDBINEHHEK)
	{
		if (!IHFLDMACHLA.TryGetValue(JIIPEPEMJPO, out var value))
		{
			return false;
		}
		return value.Contains(JJDBINEHHEK);
	}

	public List<(INFKLANCKHF, ANADPOOBMNK)> NBACECCCDIN()
	{
		List<(INFKLANCKHF, ANADPOOBMNK)> list = new List<(INFKLANCKHF, ANADPOOBMNK)>();
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		foreach (INFKLANCKHF item in BJAMLOIFLBD)
		{
			if (num < item.JJPKPKAPMCI)
			{
				ANADPOOBMNK dataById = LKPKEOCIFAI.GLALCDMKPFL.GetDataById(item.MCECGOJNAPA);
				if (dataById != null)
				{
					list.Add((item, dataById));
				}
			}
		}
		list.Sort(((INFKLANCKHF, ANADPOOBMNK) a, (INFKLANCKHF, ANADPOOBMNK) b) => a.Item2.IHCHOJFOAAJ.CompareTo(b.Item2.IHCHOJFOAAJ));
		return list;
	}

	public CGKCKCMMIPA OEHDJHKAMFC(uint OAENJCJJELG, bool MAILEKIFOGK = false, bool ECPOKAPOICN = false)
	{
		Dictionary<uint, CGKCKCMMIPA> dictionary = (ECPOKAPOICN ? OKCIILGEHEE : DCNCFINLINJ);
		LHLAMIBAMHH lHLAMIBAMHH = default;
		if (!dictionary.TryGetValue(OAENJCJJELG, out lHLAMIBAMHH.graph) | MAILEKIFOGK)
		{
			lHLAMIBAMHH.graph = new CGKCKCMMIPA();
			ALKDEBFOGJD dataById = LKPKEOCIFAI.KOIDGBKCHDA.GetDataById(OAENJCJJELG);
			DKMAGOGOAMK dataById2 = LKPKEOCIFAI.FDNEFCHFOGD.GetDataById(dataById?.ECEBHMECOGM ?? 0);
			if (dataById2 != null)
			{
				EHLHHOCDAFD eHLHHOCDAFD = default;
				foreach (uint item in dataById2.BJHIGAPDGBP)
				{
					eHLHHOCDAFD.id = item;
					LJKBBEJFMPI dataById3 = LKPKEOCIFAI.MDKIHBNFKCG.GetDataById(eHLHHOCDAFD.id);
					if (dataById3.OKGKBFHAJIE.Count <= 0)
					{
						continue;
					}
					if (ECPOKAPOICN)
					{
						if (dataById3.PAPJDGEPNMB == 6)
						{
							continue;
						}
						foreach (uint item2 in dataById3.OKGKBFHAJIE)
						{
							JILBBFEHALN(item2, ref lHLAMIBAMHH, ref eHLHHOCDAFD);
						}
						continue;
					}
					foreach (uint item3 in dataById3.OKGKBFHAJIE)
					{
						lHLAMIBAMHH.graph.NNOGEEDJIGN(item3, eHLHHOCDAFD.id);
					}
				}
			}
			if (lHLAMIBAMHH.graph.GFICHDHAEEP())
			{
				LoggerHelper.Error($"配置图中存在环！请检查配置, base group:{dataById.ECEBHMECOGM}");
				LoggerHelper.Error($"配置图中存在环！请检查配置, base group:{dataById.ECEBHMECOGM}");
				LoggerHelper.Error($"配置图中存在环！请检查配置, base group:{dataById.ECEBHMECOGM}");
				lHLAMIBAMHH.graph = new CGKCKCMMIPA();
			}
			dictionary.set_Item(OAENJCJJELG, lHLAMIBAMHH.graph);
		}
		return lHLAMIBAMHH.graph;
	}

	public HCLIOCKFDBN KKLNCPLMLMM(uint AMBEGJFIDFJ)
	{
		if (GJHNLCKPHMP.Contains(AMBEGJFIDFJ))
		{
			return HCLIOCKFDBN.Finished;
		}
		GGCJNLGIJMO dataById = LKPKEOCIFAI.MPGNODMMEAI.GetDataById(AMBEGJFIDFJ);
		if (dataById != null && DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= dataById.GINCOJIAGKC)
		{
			return HCLIOCKFDBN.CanReceive;
		}
		return HCLIOCKFDBN.CanNotReceive;
	}

	public void PKMHDPBJLPG(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		PKDLAAKIJCO pKDLAAKIJCO = new PKDLAAKIJCO();
		pKDLAAKIJCO.LMCKFHOGJDO = NPNLLFBIADA();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(pKDLAAKIJCO, JJKNCOLEFOO);
	}

	public long LIHHAAMAFFP(uint JIIPEPEMJPO)
	{
		LJMNPHHFCMG CS_0024_003C_003E8__locals4 = new LJMNPHHFCMG();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.questId = JIIPEPEMJPO;
		return BCGGHIEEFMK().Sum((uint forceId) => CS_0024_003C_003E8__locals4._003C_003E4__this.CAMEKMNNJPL(CS_0024_003C_003E8__locals4.questId, forceId));
	}

	private void MFFBDCGLDKD(out int CHELPAKEKJD, out int FAANHOOCANF)
	{
		string[] array = LKPKEOCIFAI.NMFNAFAPICH.GetDataById(39L).JAEAJPOPOIN.Split(':');
		int.TryParse(array[0], out CHELPAKEKJD);
		int.TryParse(array[1], out FAANHOOCANF);
	}

	public override NKBNNLJBDCN BBEDDENLMAH()
	{
		return NKBNNLJBDCN.EventGuildWar;
	}

	private int KCIJIOHKBFK(MFIGHDBBMCJ CBJNHMPKKCN = null)
	{
		if (!IOLCMMJJNBC())
		{
			return 0;
		}
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.AOAKBHCPGAH.GetDataById(FHKOLGJMMGN)?.BJHIGAPDGBP;
		if (repeatedField == null || repeatedField.Count == 0)
		{
			return 0;
		}
		foreach (uint item in repeatedField)
		{
			if (JLLJCDIDCGA(item).Count > 0)
			{
				return 1;
			}
		}
		return 0;
	}

	public string CJHFMEIDHMJ(long LMPKNNDBFFF, int OJPNDEOKDPA = 0)
	{
		long num = LMPKNNDBFFF - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num <= 0)
		{
			if (OJPNDEOKDPA > 0)
			{
				return $"{0:D2}:{0:D2}:{0:D2}";
			}
			return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(OJPNDEOKDPA), $"{0:D2}:{0:D2}:{0:D2}");
		}
		TimeSpan timeSpan = TimeSpan.FromSeconds(num);
		if (timeSpan.Days > 0)
		{
			if (OJPNDEOKDPA > 0)
			{
				return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(OJPNDEOKDPA), string.Format(HOMJKCMHFCE.OEFJKLGKDEC(1117), timeSpan.Days));
			}
			return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(1117), timeSpan.Days);
		}
		if (OJPNDEOKDPA > 0)
		{
			return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(OJPNDEOKDPA), $"{timeSpan.Hours:D2}:{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}");
		}
		return $"{timeSpan.Hours:D2}:{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}";
	}

	public BGEEAGJOFJG MFPIBKPBIJA(uint CABMHIFLLGP, uint JJDBINEHHEK)
	{
		uint num = DKIJOHJBPKM(CABMHIFLLGP, JJDBINEHHEK);
		if (num != 0)
		{
			return LKPKEOCIFAI.DAEENJKOEEM.GetDataById(num);
		}
		return null;
	}

	public void GKEOINEPPEB()
	{
		IGCFLMEGHLB = false;
		CLNLEADAPPM = 0u;
		LPJGJFPCJOM.Clear();
	}

	public PNNLADICLEM JDLAHMIJPBC()
	{
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		ALKDEBFOGJD aLKDEBFOGJD = FNPFEPLPGJC();
		if (aLKDEBFOGJD == null)
		{
			return null;
		}
		ANMFMFEAPFL dataById = LKPKEOCIFAI.DNJKNNLAEAC.GetDataById(aLKDEBFOGJD.ONIBNFMODDG);
		if (dataById == null)
		{
			return null;
		}
		PNNLADICLEM pNNLADICLEM = null;
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			PNNLADICLEM dataById2 = LKPKEOCIFAI.NHNOFHMEPIK.GetDataById(item);
			if (num >= dataById2.GINCOJIAGKC && (pNNLADICLEM?.GINCOJIAGKC ?? 0) < dataById2.GINCOJIAGKC)
			{
				pNNLADICLEM = dataById2;
			}
		}
		return pNNLADICLEM;
	}

	private void IEBIMENGKEF()
	{
		for (int i = 0; i < 3; i++)
		{
			PMNCHGJIPDP CS_0024_003C_003E8__locals5 = new PMNCHGJIPDP();
			CS_0024_003C_003E8__locals5._003C_003E4__this = this;
			CS_0024_003C_003E8__locals5.current = i;
			Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/Activity/Activity_GuildWar/Root/SurveyPoint" + CS_0024_003C_003E8__locals5.current, (MFIGHDBBMCJ _) => CS_0024_003C_003E8__locals5._003C_003E4__this.DNAIAKKPPFF(CS_0024_003C_003E8__locals5.current));
		}
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/Activity/Activity_GuildWar/Root/SurveyPoint", FALIOOJNAKE);
	}

	private void PKJCNICLMID(PHCLFOOEHFF BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ.COLCLFFJDDI)
		{
			GAKLDEGMJIJ = BPNAMLNEDMJ.AKPBPMDOOCA;
			GAKLDEGMJIJ.Sort((JMPDKMGJHGP a, JMPDKMGJHGP b) =>
			{
				//IL_0004: Invalid comparison between I4 and Unknown
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (checked((byte)/*Error near IL_0003: Stack underflow*/) != (int)/*Error near IL_0003: ldloc 1 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_0007: Stack underflow*// /*Error near IL_0007: Stack underflow*/;
				/*Error near IL_0007: ldloc 0 (out-of-bounds)*/;
				/*Error near IL_0008: Unknown opcode: 0xB2*/;
			});
			return;
		}
		PFNNHMHAEMI = BPNAMLNEDMJ.AKPBPMDOOCA;
		PFNNHMHAEMI.Sort((JMPDKMGJHGP a, JMPDKMGJHGP b) =>
		{
			//IL_0004: Invalid comparison between I4 and Unknown
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (checked((byte)/*Error near IL_0003: Stack underflow*/) != (int)/*Error near IL_0003: ldloc 1 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_0007: Stack underflow*// /*Error near IL_0007: Stack underflow*/;
			/*Error near IL_0007: ldloc 0 (out-of-bounds)*/;
			/*Error near IL_0008: Unknown opcode: 0xB2*/;
		});
	}

	public uint MAIOLGIMJMO(uint IPOPMAMCKGL)
	{
		if (APEDGAIMFIM.TryGetValue(IPOPMAMCKGL, out var value))
		{
			return value;
		}
		LJKBBEJFMPI dataById = LKPKEOCIFAI.MDKIHBNFKCG.GetDataById(IPOPMAMCKGL);
		if (dataById == null)
		{
			return 0u;
		}
		LKPKEOCIFAI.KOIDGBKCHDA.ForcePreLoadAll();
		for (int i = 0; i < LKPKEOCIFAI.KOIDGBKCHDA.Count; i++)
		{
			ALKDEBFOGJD dataByIndex = LKPKEOCIFAI.KOIDGBKCHDA.GetDataByIndex(i);
			if (dataByIndex.ECEBHMECOGM == dataById.NLNIODAMACF)
			{
				APEDGAIMFIM.set_Item(IPOPMAMCKGL, dataByIndex.IHCHOJFOAAJ);
				return dataByIndex.IHCHOJFOAAJ;
			}
		}
		return 0u;
	}

	public List<uint> JLLJCDIDCGA(uint PDFAFCMDPPF)
	{
		List<uint> list = new List<uint>();
		uint num = Singleton<DJPFBGFCPHG>.Instance.POLLIOIBDEG(PDFAFCMDPPF);
		HashSet<uint> hashSet = Singleton<DJPFBGFCPHG>.Instance.FIDLLFLDOLM(PDFAFCMDPPF);
		AGGEMAPOHCO dataById = LKPKEOCIFAI.OJCNIEEJMPM.GetDataById(PDFAFCMDPPF);
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.BPJELIONLHO.GetDataById(dataById.NNOIDBNBAEH)?.BJHIGAPDGBP;
		if (repeatedField != null)
		{
			for (int i = 0; i < repeatedField.Count; i++)
			{
				INCHONNIDCI dataById2 = LKPKEOCIFAI.KJICDPDCKND.GetDataById(repeatedField[i]);
				if ((hashSet == null || !hashSet.Contains(dataById2.JJDBINEHHEK)) && num >= dataById2.PLBJLNMMDCI)
				{
					list.Add(repeatedField[i]);
				}
			}
		}
		return list;
	}

	public HCLIOCKFDBN KPHHKHIKADK(uint EEIHBPMCIGP, uint JIIPEPEMJPO)
	{
		uint num = IOANCMCDCJG();
		List<uint> list = new List<uint>();
		GEHFOOKPGAI dataById = LKPKEOCIFAI.IGCHHLPGDFJ.GetDataById(EEIHBPMCIGP);
		if (dataById != null)
		{
			if (num == dataById.CFCAMLPFFJL)
			{
				list.AddRange(dataById.NCJHKNKJBHM);
			}
			else if (num == dataById.AOGDNDDDPNH)
			{
				list.AddRange(dataById.BANHFBBHMNO);
			}
			else if (num == dataById.BFLHKFNMEIK)
			{
				list.AddRange(dataById.GHOBLLJJPPA);
			}
		}
		int num2 = list.IndexOf(JIIPEPEMJPO);
		if (num2 >= 0 && ((PBPEDCOJOOP.PFJOPNHAJGA >> num2) & 1) != 0)
		{
			return HCLIOCKFDBN.Finished;
		}
		JJPOIMFEJPD dataById2 = LKPKEOCIFAI.CIMBCMFDEHI.GetDataById(JIIPEPEMJPO);
		if (PBPEDCOJOOP.CJBLFEMMNPC.TryGetValue(JIIPEPEMJPO, out var value) && value >= dataById2.IEELGIJIDAL)
		{
			return HCLIOCKFDBN.CanReceive;
		}
		return HCLIOCKFDBN.CanNotReceive;
	}

	public int PPJGBEINDKE(uint IPOPMAMCKGL)
	{
		(int, int, int) tuple = CPKAHKFBOGP(IPOPMAMCKGL);
		int item = tuple.Item1;
		int item2 = tuple.Item2;
		int item3 = tuple.Item3;
		DateTime dateTime = NJLJGIPKOMP.PACNCHCJCGJ(item, item2, item3);
		long oNMNBCGFDLA = FAFLIAPEIBC(MAIOLGIMJMO(IPOPMAMCKGL))?.ACFFDNHHDGH ?? 0;
		return (dateTime - DKPKAKAEJLO.ODOGCFLNIEM(oNMNBCGFDLA)).Days + 1;
	}

	public uint AJOGFGIEFFP(uint ALILHFIFOGH)
	{
		uint num = EGEGKPAEANK()?.IHCHOJFOAAJ ?? 0;
		if (num == 0)
		{
			return 0u;
		}
		GGCJNLGIJMO dataById = LKPKEOCIFAI.MPGNODMMEAI.GetDataById(num);
		if ((dataById != null && dataById.BJIPADJCAAE == 3) || (dataById != null && dataById.BJIPADJCAAE == 5))
		{
			num--;
		}
		List<uint> list = CBPBEEFDCLM(num).Where((uint n) =>
		{
			if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}).ToList();
		for (int num2 = 1; num2 <= list.Count; num2++)
		{
			if (list.get_Item(num2 - 1) == ALILHFIFOGH)
			{
				return (uint)num2;
			}
		}
		return 0u;
	}

	public GCBPHKHPKBE LKOPDMJNOOD(uint CABMHIFLLGP, uint JJDBINEHHEK)
	{
		uint num = DKIJOHJBPKM(CABMHIFLLGP, JJDBINEHHEK);
		if (num != 0)
		{
			BGEEAGJOFJG dataById = LKPKEOCIFAI.DAEENJKOEEM.GetDataById(num);
			if (dataById != null)
			{
				return LKPKEOCIFAI.MJNHMBHKGIB.GetDataById(dataById.KLIKBGJAFLB);
			}
		}
		return null;
	}

	public List<uint> BMCABMJLOBH(uint BEJNKJAGECK)
	{
		GBODIIGNLIF dataById = LKPKEOCIFAI.APCLPCFHIMM.GetDataById(BEJNKJAGECK);
		if (dataById == null)
		{
			return new List<uint>();
		}
		uint num = dataById.NLNIODAMACF;
		if (num == 0)
		{
			return new List<uint>();
		}
		if (!MAFHACLEILP.TryGetValue(num, out var value))
		{
			value = new List<uint>();
			LKPKEOCIFAI.APCLPCFHIMM.ForcePreLoadAll();
			for (int i = 0; i < LKPKEOCIFAI.APCLPCFHIMM.Count; i++)
			{
				GBODIIGNLIF dataByIndex = LKPKEOCIFAI.APCLPCFHIMM.GetDataByIndex(i);
				if (dataByIndex.NLNIODAMACF == num)
				{
					value.Add(dataByIndex.IHCHOJFOAAJ);
				}
			}
			MAFHACLEILP.set_Item(num, value);
		}
		return value;
	}

	public bool HICIGNEDFME()
	{
		uint gMHMHHBFNOP = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		uint dPKPBBLKPHN = PGCDLFJOLEL.IEHPKLPNECJ("GuildWar_EveryDay_WorldJudge", string.Empty).KBPCOLMMOPB();
		return DLFOJKDNJNL(dPKPBBLKPHN, gMHMHHBFNOP);
	}

	public bool OHIHBOAOKAO(uint GLMHFKJLMDP)
	{
		List<uint> list = Singleton<JPNCPBHPNLA>.Instance.IGDDKNFGGNP(GLMHFKJLMDP);
		for (int i = 0; i < PCDMDCIAPAO.Count; i++)
		{
			if (list.Contains(PCDMDCIAPAO[i]))
			{
				return true;
			}
		}
		return false;
	}

	private void HHNLDFDMIJF(KKGPGMIOEAA IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK.LMCKFHOGJDO != NPNLLFBIADA())
		{
			return;
		}
		if (IHIJNGMLPPK.MJCJGJMKAGE == 1)
		{
			PNNLADICLEM dataById = LKPKEOCIFAI.NHNOFHMEPIK.GetDataById(IHIJNGMLPPK.BJJDGJBHGNC);
			if (dataById != null)
			{
				PAPACIDHEFD[dataById.GEGHENLENEF] = IHIJNGMLPPK.FNBBNBMIJLN;
			}
		}
		else if (IHIJNGMLPPK.MJCJGJMKAGE == 5)
		{
			PNNLADICLEM dataById2 = LKPKEOCIFAI.NHNOFHMEPIK.GetDataById(IHIJNGMLPPK.BJJDGJBHGNC);
			if (dataById2 != null)
			{
				GJHNLCKPHMP.Add(dataById2.GEGHENLENEF);
			}
		}
		else if (IHIJNGMLPPK.MJCJGJMKAGE == 6)
		{
			PBPEDCOJOOP.PFJOPNHAJGA = IHIJNGMLPPK.FNBBNBMIJLN;
		}
		else if (IHIJNGMLPPK.MJCJGJMKAGE == 7)
		{
			PBPEDCOJOOP.LMLMGBIGBDM = IHIJNGMLPPK.FNBBNBMIJLN;
		}
		Dictionary<uint, HashSet<uint>> dictionary = null;
		switch (IHIJNGMLPPK.MJCJGJMKAGE)
		{
		case 3u:
			dictionary = CFEFKDKCMKB;
			break;
		case 4u:
			ADOJCOBBJFH = true;
			break;
		}
		if (dictionary != null)
		{
			if (!dictionary.TryGetValue(IHIJNGMLPPK.BJJDGJBHGNC, out var value))
			{
				LoggerHelper.Info($"[GuildWar-WorldQuest] 没有找到奖励缓存: type[{IHIJNGMLPPK.MJCJGJMKAGE}], questId[{IHIJNGMLPPK.BJJDGJBHGNC}]");
				value = new HashSet<uint>();
				dictionary.set_Item(IHIJNGMLPPK.BJJDGJBHGNC, value);
			}
			DNIIMHDBHCG(IHIJNGMLPPK.FNBBNBMIJLN, value);
			Singleton<EDKIFPKEJCF>.Instance.CHBLHFDLFMF("Main/Activity/Activity_GuildWar/Root/WorldQuest");
			Singleton<EDKIFPKEJCF>.Instance.CHBLHFDLFMF("Main/Activity/Activity_GuildWar/Root/GuildQuest");
			Singleton<EDKIFPKEJCF>.Instance.CHBLHFDLFMF("Main/Activity/Activity_GuildWar/Root/BossRushReward");
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(HEODNAMEOGK.OnRewardFetched, this, null);
	}

	public bool CGJIMELAKFI(uint JIIPEPEMJPO, uint JJDBINEHHEK)
	{
		if (!DFGOCEMENEE.TryGetValue(JIIPEPEMJPO, out var value))
		{
			return false;
		}
		return value.Contains(JJDBINEHHEK);
	}

	public bool OIJDDFGDHDK(uint PCBGAALPLEI)
	{
		KFKOHHDIAKG dataById = LKPKEOCIFAI.BKEBIMINHNF.GetDataById(PCBGAALPLEI);
		if (dataById == null)
		{
			return false;
		}
		return DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= dataById.AONOBFFFPFK;
	}

	private void ANBCCJIELNF()
	{
		string text = PGCDLFJOLEL.IEHPKLPNECJ(AAIHIOKPOJC(), "");
		if (MFOJJCADFLK.FNGCCMMKDEK(text))
		{
			return;
		}
		string[] array = text.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			if (uint.TryParse(array[i], out var result))
			{
				GJHGNHCEPLH.Add(result);
			}
		}
	}

	private int PAAJEECJNFO(MFIGHDBBMCJ CBJNHMPKKCN = null)
	{
		if (!IOLCMMJJNBC())
		{
			return 0;
		}
		foreach (uint item in OAPOALMCGGM())
		{
			uint aLILHFIFOGH = MGNFANHMHDK(item);
			if (HOBAOCDBFCL(aLILHFIFOGH, item).Count > 0)
			{
				return 1;
			}
			if (MFANCJEHAIP(item))
			{
				return 1;
			}
		}
		return 0;
	}

	public List<EOICOPLMKAL> NBFDICJILDC(List<EOICOPLMKAL> HPGJEDJCMNM)
	{
		HACFLICJODJ = NCLIIFJBPNP.FightingCapacity;
		HPGJEDJCMNM = HPGJEDJCMNM.OrderByDescending((EOICOPLMKAL o) => o.IHEAEIAIEAK).ThenByDescending((Func<EOICOPLMKAL, int>)((EOICOPLMKAL o) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xFF*/;
		})).ThenByDescending((EOICOPLMKAL o) => o.JJDBINEHHEK)
			.ThenByDescending((Func<EOICOPLMKAL, long>)((EOICOPLMKAL o) =>
			{
				//IL_0004: Expected Obj, but got I4
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0003: Read out of bounds.*/;
			}))
			.ToList();
		return HPGJEDJCMNM;
	}

	public bool IHBBLDEIPBE(uint BEJNKJAGECK)
	{
		return (LKPKEOCIFAI.APCLPCFHIMM.GetDataById(BEJNKJAGECK)?.JCECOLIPJCB ?? 0) == 1;
	}

	public bool KBPCPALIILB(uint JIIPEPEMJPO)
	{
		return true;
	}

	public bool PHMGHFPBBOE(uint IPOPMAMCKGL)
	{
		LJKBBEJFMPI dataById = LKPKEOCIFAI.MDKIHBNFKCG.GetDataById(IPOPMAMCKGL);
		if (dataById == null)
		{
			return false;
		}
		if (dataById.NKPOOCKHIDF == 0)
		{
			return true;
		}
		uint num = 0u;
		foreach (KeyValuePair<uint, OGINJDPJKKG.KPPENPGDPDN.GAJHIJGCLKE> item in FIOJJJKAFON)
		{
			uint key = item.Key;
			ALKDEBFOGJD dataById2 = LKPKEOCIFAI.KOIDGBKCHDA.GetDataById(key);
			if (dataById2 == null)
			{
				continue;
			}
			CBKAPIIHNKG dataById3 = LKPKEOCIFAI.GMAHKDHHPPO.GetDataById(dataById2.OEHOAGIEBKF);
			if (dataById3 == null)
			{
				continue;
			}
			bool flag = false;
			uint num2 = 0u;
			foreach (uint item2 in dataById3.BJHIGAPDGBP)
			{
				GGCJNLGIJMO dataById4 = LKPKEOCIFAI.MPGNODMMEAI.GetDataById(item2);
				if (dataById4 == null)
				{
					continue;
				}
				item.Value.NEJLHJBCNNK.TryGetValue(item2, out var value);
				if (value != 0)
				{
					num2 = value;
				}
				if (dataById.ACFFDNHHDGH >= dataById4.ACFFDNHHDGH && dataById.ACFFDNHHDGH <= dataById4.GINCOJIAGKC)
				{
					flag = true;
					if (value != 0)
					{
						num = value;
						break;
					}
				}
			}
			if (flag)
			{
				if (num == 0 && num2 != 0)
				{
					num = num2;
				}
				break;
			}
		}
		return dataById.NKPOOCKHIDF == num;
	}

	public bool BJAGBLKHAEM(uint IPOPMAMCKGL)
	{
		if (GJHGNHCEPLH.Count == 0)
		{
			ANBCCJIELNF();
		}
		return GJHGNHCEPLH.Contains(IPOPMAMCKGL);
	}

	private void JFALPPBEEDB(List<(uint, CEIFHFJPLJE)> OMIMAPFNPAL)
	{
		HashSet<uint> hashSet = new HashSet<uint>();
		foreach (var item in OMIMAPFNPAL)
		{
			hashSet.Add(item.Item1);
		}
		ALKDEBFOGJD aLKDEBFOGJD = FNPFEPLPGJC();
		if (aLKDEBFOGJD == null)
		{
			return;
		}
		KGBCADOKHHC dataById = LKPKEOCIFAI.BFGHJJKKNJN.GetDataById(aLKDEBFOGJD.MLHOFAHHECA);
		if (dataById == null)
		{
			return;
		}
		foreach (uint item2 in dataById.BJHIGAPDGBP)
		{
			KCLHJMIBIGJ dataById2 = LKPKEOCIFAI.NCJNKAMDEOH.GetDataById(item2);
			if (!hashSet.Contains(dataById2.IHCHOJFOAAJ))
			{
				GEPCGLPOAPD(OMIMAPFNPAL, (dataById2.IHCHOJFOAAJ, new CEIFHFJPLJE
				{
					IJKEAFKNBND = 0u,
					MCGICLOLOFP = 0L
				}));
			}
		}
	}

	public string JPFIHIEEFAA(uint ALILHFIFOGH, uint AMBEGJFIDFJ)
	{
		float num = MJIELEJMFKF(ALILHFIFOGH, AMBEGJFIDFJ);
		if (num == 1f)
		{
			return "100%";
		}
		return $"{num * 100f:0.00}%";
	}

	public bool GCNFOGKOIFE(uint IPOPMAMCKGL, bool ECPOKAPOICN)
	{
		if (!PHMGHFPBBOE(IPOPMAMCKGL))
		{
			return false;
		}
		if (KDOMFABEJCI(IPOPMAMCKGL))
		{
			return true;
		}
		if (ECPOKAPOICN || NNGLFCNPEBM(IPOPMAMCKGL))
		{
			return true;
		}
		return false;
	}

	public bool PGOOONNMCLK()
	{
		if (!IOLCMMJJNBC())
		{
			return false;
		}
		return EGEGKPAEANK().BJIPADJCAAE == 2;
	}

	public override bool EAHDCDDPDIF(uint BBADBPKMNDA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public int MNAOBKKPLKL(uint NHGLLMAGEMD)
	{
		EKABPNKABPJ dataById = LKPKEOCIFAI.FKENOILPBEE.GetDataById(NHGLLMAGEMD);
		if (dataById == null)
		{
			return 1;
		}
		HGGMMFFGIFF dataById2 = LKPKEOCIFAI.NNLJPMMNFHJ.GetDataById(dataById.NLNIODAMACF);
		if (dataById2 == null)
		{
			return 1;
		}
		for (int i = 0; i < dataById2.BJHIGAPDGBP.Count; i++)
		{
			if (NHGLLMAGEMD == dataById2.BJHIGAPDGBP[i])
			{
				return i + 1;
			}
		}
		return 1;
	}

	public string BOLADACCCPE(uint CMIJCFHPPEM, bool PIICEPJKBHJ = false)
	{
		IPJEBGDPLAL iPJEBGDPLAL = BHKGEMNOOKI();
		string aHNGDJFGGCL = ((!PIICEPJKBHJ) ? FKMFKJHEBJL.EFNLGEADBIC(CMIJCFHPPEM, PIICEPJKBHJ: false, 0u, null, StageSide.Player1, HDOJJLEPBFK: false, (int)iPJEBGDPLAL) : LKPKEOCIFAI.LIHJCAMGELB.GetDataById(CMIJCFHPPEM).BNILPHEBHJE(new HOOKCBGHHLC.EFINDNGGCDC((int)iPJEBGDPLAL, 0)).EFBNCCHMFCE);
		return EOICOPLMKAL.JGDNDCLHBNO(CMIJCFHPPEM, aHNGDJFGGCL, null, 0u, (int)iPJEBGDPLAL);
	}

	private void NOHHNCCAEEP(OEMJIDMHNFN IALCNEAMIKK)
	{
		for (int i = 0; i < IALCNEAMIKK.CADEJJNJJIP.Count; i++)
		{
			if (ICLCLMHMEBD.Count > IALCNEAMIKK.CADEJJNJJIP[i].IILPPJKCLIO - 1)
			{
				ICLCLMHMEBD[(int)(IALCNEAMIKK.CADEJJNJJIP[i].IILPPJKCLIO - 1)] = IALCNEAMIKK.CADEJJNJJIP[i];
			}
			else
			{
				ICLCLMHMEBD.Add(IALCNEAMIKK.CADEJJNJJIP[i]);
			}
		}
		ICLCLMHMEBD.Sort((FDILLEHIEAH rankInfoA, FDILLEHIEAH rankInfoB) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0003: Not a type handle*/;
		});
		KGFNFFCCAPE = IALCNEAMIKK.CLFGPLADPCI;
	}

	public ALKDEBFOGJD FNPFEPLPGJC()
	{
		uint num = NPNLLFBIADA();
		if (num == 0)
		{
			return null;
		}
		return LKPKEOCIFAI.KOIDGBKCHDA.GetDataById(num);
	}

	public List<uint> MNANDMHMCNN()
	{
		LKPKEOCIFAI.KOIDGBKCHDA.ForcePreLoadAll();
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		List<uint> list = new List<uint>();
		for (int i = 0; i < LKPKEOCIFAI.KOIDGBKCHDA.Count; i++)
		{
			ALKDEBFOGJD dataByIndex = LKPKEOCIFAI.KOIDGBKCHDA.GetDataByIndex(i);
			if (dataByIndex.GINCOJIAGKC < num && HKADLFNIFGF(dataByIndex.IHCHOJFOAAJ))
			{
				list.Add(dataByIndex.IHCHOJFOAAJ);
			}
		}
		return list.OrderBy((uint o) => LKPKEOCIFAI.KOIDGBKCHDA.GetDataById(o).ACFFDNHHDGH).ToList();
	}

	private void EPGJJHFKGOJ()
	{
		GCMCHBAAIPK = 0u;
		BENHDCINFNA();
	}

	public bool CPACPMDJMJD(uint PDFAFCMDPPF)
	{
		HashSet<uint> hashSet = Singleton<DJPFBGFCPHG>.Instance.FIDLLFLDOLM(PDFAFCMDPPF);
		AGGEMAPOHCO dataById = LKPKEOCIFAI.OJCNIEEJMPM.GetDataById(PDFAFCMDPPF);
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.BPJELIONLHO.GetDataById(dataById.NNOIDBNBAEH)?.BJHIGAPDGBP;
		if (repeatedField != null)
		{
			if (hashSet != null)
			{
				return hashSet.Count >= repeatedField.Count;
			}
			return false;
		}
		return false;
	}

	public List<(uint, int)> EIDMHKIDEOH(string JHGJNBBKHOA)
	{
		List<(uint, int)> list = new List<(uint, int)>();
		string[] array = JHGJNBBKHOA.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(':');
			if (array2.Length < 2)
			{
				LoggerHelper.Error("请检查奖励配置: [" + JHGJNBBKHOA + "]");
				continue;
			}
			uint.TryParse(array2[0], out var result);
			int.TryParse(array2[1], out var result2);
			list.Add((result, result2));
		}
		return list;
	}

	public Dictionary<EILEBCMJJEJ, List<BFDOCKHJAJG>> AFOBMMFFKDG()
	{
		Dictionary<EILEBCMJJEJ, List<BFDOCKHJAJG>> dictionary = new Dictionary<EILEBCMJJEJ, List<BFDOCKHJAJG>>();
		List<BIHDMNOFBBL> list = Singleton<EJNANJKMKOA>.Instance.KJOPJOIFAJB();
		for (int i = 0; i < list.Count; i++)
		{
			MJMIEDOKJHC.BDMDDAMHBJC(list.get_Item(i).GIJACPNFDLI, (uint)list.get_Item(i).JENGONLLMDN.AHJPDMPGKDO, (float)list.get_Item(i).JENGONLLMDN.DNKINNAGKKE, dictionary);
		}
		return dictionary;
	}

	public uint BOIEDFDBJGM(uint PCBGAALPLEI)
	{
		if (!LPJGJFPCJOM.TryGetValue(PCBGAALPLEI, out var value))
		{
			return 0u;
		}
		return value.JJPKBHEEIOK;
	}

	public void MPMFKKFPMKP(KEEEEJCFIDH IHIJNGMLPPK)
	{
		EINIAHKENKF = IHIJNGMLPPK.LMCKFHOGJDO;
		MAHOCGJIBAE = IHIJNGMLPPK.AICJDAFFBNB;
		FPHFDAOIECL = IHIJNGMLPPK.FKIOOCKKJKG;
		JFKBNAJGFMN = IHIJNGMLPPK.FENBEKGPODJ;
		JFEPKJJNBMO = IHIJNGMLPPK.KFCEBCGFPNH;
		BMIIHMFMMMA = IHIJNGMLPPK.PBOAIIHLMIN;
		BJAMLOIFLBD = IHIJNGMLPPK.LNACJKKBFCK;
		CDEGEMGMABC = IHIJNGMLPPK.FHCLECDCNFG;
		PDCPMLDAHLM = IHIJNGMLPPK.AFCENJIMHOP;
		CAPDKMPMLEC = (((PDCPMLDAHLM?.Count ?? 0) > 0) ? PDCPMLDAHLM[0] : null);
		DBLAJHHIEOM = IHIJNGMLPPK.HOIDABPGLNH;
		EHKHMHCBPHP = IHIJNGMLPPK.LNBDLEPMCEK;
		ADOJCOBBJFH = IHIJNGMLPPK.OPHCEJEOMDP;
		Singleton<MessageSystemEx>.Instance.SendMessage(HEODNAMEOGK.OnChooseInfoReturn, this, null);
		EJDCHDAEJJO();
		PFBJLAJGKKN();
		Singleton<EDKIFPKEJCF>.Instance.CHBLHFDLFMF("Main/Activity/Activity_GuildWar/Root/OutsideMission");
	}

	public bool OOAGMDKHAIN(out List<uint> PLDNADKNAIA)
	{
		bool flag = false;
		PLDNADKNAIA = new List<uint>();
		ALKDEBFOGJD aLKDEBFOGJD = FNPFEPLPGJC();
		if (aLKDEBFOGJD == null)
		{
			return flag;
		}
		DKMAGOGOAMK dataById = LKPKEOCIFAI.FDNEFCHFOGD.GetDataById(aLKDEBFOGJD.ECEBHMECOGM);
		if (dataById == null)
		{
			return flag;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("[GuildWar-Story] 获取最新动态数据:");
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			stringBuilder.AppendLine($"检查纪事节点{item}:");
			if (!KDOMFABEJCI(item))
			{
				stringBuilder.AppendLine($"|--[x]纪事节点{item}：未解锁");
				continue;
			}
			LJKBBEJFMPI dataById2 = LKPKEOCIFAI.MDKIHBNFKCG.GetDataById(item);
			if (dataById2 == null)
			{
				stringBuilder.AppendLine($"|--[x]纪事节点{item}：未找到配置");
				continue;
			}
			if (!PHMGHFPBBOE(item))
			{
				stringBuilder.AppendLine($"|--[x]纪事节点{item}：势力不匹配");
				continue;
			}
			if (dataById2.PAPJDGEPNMB != 5 && dataById2.PAPJDGEPNMB != 4)
			{
				if (BJAGBLKHAEM(item))
				{
					stringBuilder.AppendLine($"|--[-]纪事节点{item}：本地已阅，检查段落");
					bool flag2 = false;
					foreach (uint item2 in dataById2.NBLHJDLOIOB)
					{
						if (!FOFHINNBJCC(item2))
						{
							stringBuilder.AppendLine($"|--|--[x]段落{item2}：势力不匹配");
							continue;
						}
						if (KBPCLJEIBPM(item2))
						{
							stringBuilder.AppendLine($"|--|--[x]段落{item2}：远端已阅");
							continue;
						}
						if (!IOCNINNDEBH(item2))
						{
							stringBuilder.AppendLine($"|--|--[x]段落{item2}：未解锁");
							continue;
						}
						if (IDHAIIMLNOE(item2))
						{
							stringBuilder.AppendLine($"|--|--[x]段落{item2}：本地已阅");
							continue;
						}
						stringBuilder.AppendLine($"|--|--[O]段落{item2} 已解锁但未阅读, BINGO.");
						flag2 = true;
						break;
					}
					if (!flag2)
					{
						continue;
					}
				}
			}
			else if (BAKDPAAGHGI(item))
			{
				stringBuilder.AppendLine($"|--[-]纪事节点{item}：AVG类型，已弹出过");
				continue;
			}
			stringBuilder.AppendLine($"|--[O]纪事节点{item} add to new list !!");
			PLDNADKNAIA.Add(item);
			if (dataById2.PAPJDGEPNMB == 6)
			{
				flag = true;
			}
		}
		if (!flag && !HICIGNEDFME())
		{
			GGCJNLGIJMO gGCJNLGIJMO = EGEGKPAEANK();
			if (gGCJNLGIJMO != null && gGCJNLGIJMO.BJIPADJCAAE != 1)
			{
				uint num = GDINLDAMLEA();
				if (num != 0)
				{
					PLDNADKNAIA.Add(num);
					flag = true;
				}
			}
		}
		stringBuilder.AppendLine($"动态数据个数: {PLDNADKNAIA.Count}");
		LoggerHelper.Info(stringBuilder.ToString());
		return flag;
	}

	public uint IOANCMCDCJG()
	{
		if (!IKEFAGEKPMH())
		{
			return FPHFDAOIECL;
		}
		return JFKBNAJGFMN;
	}

	public string NECEHCIIHDC(LIKPMHEOGHO PAPJDGEPNMB)
	{
		return PAPJDGEPNMB switch
		{
			LIKPMHEOGHO.Monster => HOMJKCMHFCE.OEFJKLGKDEC(399155), 
			LIKPMHEOGHO.Collect => HOMJKCMHFCE.OEFJKLGKDEC(399156), 
			LIKPMHEOGHO.Exploration => HOMJKCMHFCE.OEFJKLGKDEC(399157), 
			LIKPMHEOGHO.Mapping => HOMJKCMHFCE.OEFJKLGKDEC(399158), 
			_ => "", 
		};
	}

	public void GCOCFPNIAMH(IFOPNJJLHJD IHIJNGMLPPK)
	{
		foreach (uint item in IHIJNGMLPPK.CONMKNPOAPA)
		{
			HILAABBFJJK[item] = true;
		}
		foreach (uint item2 in IHIJNGMLPPK.JOBBNHLDMJI)
		{
			HMKCKIJHNCI[item2] = true;
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(HEODNAMEOGK.OnStoryChecked, this, null);
		Singleton<EDKIFPKEJCF>.Instance.CHBLHFDLFMF("Main/Activity/Activity_GuildWar/Root/StoryInformation/Story");
	}

	public void BMBNGKEAKCP(uint PCBGAALPLEI)
	{
		uint num = Singleton<AGGGDPHMFMI>.Instance.KENOIEPMJFP(NKBNNLJBDCN.EventGuildWar);
		if (num != 0)
		{
			Singleton<AGGGDPHMFMI>.Instance.LCEFPAPGPII(num, PCBGAALPLEI);
			Singleton<EDKIFPKEJCF>.Instance.CHBLHFDLFMF("Main/Activity/Activity_GuildWar/Root/OutsideMission");
		}
	}

	public bool IDMJNGLGMMN(uint BEJNKJAGECK)
	{
		if (!IOCNINNDEBH(BEJNKJAGECK))
		{
			return false;
		}
		if (!FOFHINNBJCC(BEJNKJAGECK))
		{
			return false;
		}
		return true;
	}

	private string IKPPAKDAGPI(uint NHGLLMAGEMD)
	{
		return $"GuildWar_{EINIAHKENKF}_Information_Checked_{NHGLLMAGEMD}";
	}

	public List<uint> CBPBEEFDCLM(uint AMBEGJFIDFJ)
	{
		EJJEGLHFFMP CS_0024_003C_003E8__locals4 = new EJJEGLHFFMP();
		CS_0024_003C_003E8__locals4.phaseId = AMBEGJFIDFJ;
		List<uint> list = GPEEILBNGFE(CS_0024_003C_003E8__locals4.phaseId);
		list.Sort((uint a, uint b) =>
		{
			CEIFHFJPLJE cEIFHFJPLJE = Singleton<DJPFBGFCPHG>.Instance.NHNFIGFOCKK(a, CS_0024_003C_003E8__locals4.phaseId);
			CEIFHFJPLJE cEIFHFJPLJE2 = Singleton<DJPFBGFCPHG>.Instance.NHNFIGFOCKK(b, CS_0024_003C_003E8__locals4.phaseId);
			if (cEIFHFJPLJE.IJKEAFKNBND != cEIFHFJPLJE2.IJKEAFKNBND)
			{
				if (cEIFHFJPLJE.IJKEAFKNBND <= cEIFHFJPLJE2.IJKEAFKNBND)
				{
					return 1;
				}
				return -1;
			}
			return (cEIFHFJPLJE.MCGICLOLOFP != cEIFHFJPLJE2.MCGICLOLOFP) ? ((cEIFHFJPLJE.MCGICLOLOFP >= cEIFHFJPLJE2.MCGICLOLOFP) ? 1 : (-1)) : a.CompareTo(b);
		});
		return list;
	}

	public void FECKGNGJMKA(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		DOIGABFFGON(NPNLLFBIADA(), JJKNCOLEFOO);
	}

	public void DOIGABFFGON(uint OAENJCJJELG, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		IGEPMECPFJK iGEPMECPFJK = new IGEPMECPFJK();
		iGEPMECPFJK.LMCKFHOGJDO = OAENJCJJELG;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(iGEPMECPFJK, JJKNCOLEFOO);
	}

	public void OMHFPJIJKCI(PHOMDGCENGE IHIJNGMLPPK)
	{
		IGCFLMEGHLB = IHIJNGMLPPK.JGOPABKBGML;
		CLNLEADAPPM = IHIJNGMLPPK.IFAGJBMDIEC;
		PCDMDCIAPAO = IHIJNGMLPPK.PCDMDCIAPAO;
		CFEFKDKCMKB.Clear();
		foreach (KeyValuePair<uint, uint> item in IHIJNGMLPPK.HEGCDOHBGGG)
		{
			CFEFKDKCMKB.set_Item(item.Key, new HashSet<uint>());
			DNIIMHDBHCG(item.Value, CFEFKDKCMKB.get_Item(item.Key));
		}
		Singleton<EDKIFPKEJCF>.Instance.CHBLHFDLFMF("Main/Activity/Activity_GuildWar/Root/BossRushReward");
	}

	private int EAAJDNDJNGJ(MFIGHDBBMCJ CBJNHMPKKCN = null)
	{
		if (!IOLCMMJJNBC())
		{
			return 0;
		}
		GGCJNLGIJMO gGCJNLGIJMO = EGEGKPAEANK();
		if (gGCJNLGIJMO == null || gGCJNLGIJMO.BJIPADJCAAE != 2)
		{
			return 0;
		}
		ALKDEBFOGJD aLKDEBFOGJD = FNPFEPLPGJC();
		if (aLKDEBFOGJD == null)
		{
			return 0;
		}
		EPOBIJJHJGA dataById = LKPKEOCIFAI.LALKPAKODID.GetDataById(aLKDEBFOGJD.DPKKCDLPKLA);
		if (dataById == null || dataById.BJHIGAPDGBP.Count == 0)
		{
			return 0;
		}
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			DJEEPJNHIDF dataById2 = LKPKEOCIFAI.DHDIKLKOLNG.GetDataById(item);
			if (dataById2?.FHPEIBHNCNJ == null)
			{
				continue;
			}
			foreach (uint item2 in dataById2.FHPEIBHNCNJ)
			{
				if (OIJDDFGDHDK(item2) && !GGDPNAECCJH(item2) && !DEKKOKFDKBC(item2))
				{
					return 1;
				}
			}
		}
		return 0;
	}

	public uint JPPMBPFKNNH(uint PLBJLNMMDCI, uint NLNIODAMACF)
	{
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.BPJELIONLHO.GetDataById(NLNIODAMACF)?.BJHIGAPDGBP;
		if (repeatedField != null)
		{
			List<uint> list = repeatedField.OrderBy((uint o) => LKPKEOCIFAI.KJICDPDCKND.GetDataById(o).JJDBINEHHEK).ToList();
			for (int num = 0; num < list.Count - 1; num++)
			{
				INCHONNIDCI dataById = LKPKEOCIFAI.KJICDPDCKND.GetDataById(list.get_Item(num));
				if (PLBJLNMMDCI <= dataById.PLBJLNMMDCI)
				{
					return dataById.BJHIGAPDGBP;
				}
			}
			return list.get_Item(list.Count - 1);
		}
		return 0u;
	}

	public Dictionary<LIKPMHEOGHO, uint> DINNEJNLALO(uint PCBGAALPLEI)
	{
		Dictionary<LIKPMHEOGHO, uint> dictionary = new Dictionary<LIKPMHEOGHO, uint>();
		foreach (var item in NBACECCCDIN())
		{
			LoggerHelper.Info($"[LD] <need area:{PCBGAALPLEI}> buff info: <buff id:{item.Item1.MCECGOJNAPA}> <areaId:{item.Item1.IFAGJBMDIEC}> <effect:{item.Item2.OEHBJHOIKDN}> <para:{item.Item2.AAIHONDHEGA}>");
			if (!BOFGCNOJHKK(item.Item2.OEHBJHOIKDN) || item.Item1.IFAGJBMDIEC != PCBGAALPLEI)
			{
				continue;
			}
			GGPGJNPBINC gGPGJNPBINC = (GGPGJNPBINC)item.Item2.OEHBJHOIKDN;
			uint key = 0u;
			uint num = 0u;
			switch (gGPGJNPBINC)
			{
			case GGPGJNPBINC.AreaResourceUp:
			{
				List<uint> list2 = EBKMBJDNKKC(item.Item2.AAIHONDHEGA);
				if (list2.Count >= 2)
				{
					key = list2.get_Item(0);
					num = list2.get_Item(1);
				}
				else
				{
					LoggerHelper.Error("[GuildWar] 参数格式错误");
				}
				break;
			}
			case GGPGJNPBINC.AreaResourceUpByCollection:
			{
				List<uint> list = EBKMBJDNKKC(item.Item2.AAIHONDHEGA);
				if (list.Count >= 3)
				{
					key = list.get_Item(1);
					num = list.get_Item(2);
				}
				else
				{
					LoggerHelper.Error("[GuildWar] 参数格式错误");
				}
				break;
			}
			}
			if (!dictionary.ContainsKey((LIKPMHEOGHO)key))
			{
				dictionary.set_Item((LIKPMHEOGHO)key, num);
			}
			else
			{
				dictionary.get_Item((LIKPMHEOGHO)key) += num;
			}
		}
		if (BMIIHMFMMMA != null)
		{
			foreach (KeyValuePair<uint, NDPEGOMGDOJ> item2 in BMIIHMFMMMA)
			{
				uint key2 = item2.Key;
				NDPEGOMGDOJ value = item2.Value;
				FEJHIIBMOMM dataById = LKPKEOCIFAI.MJKMPFOLMJK.GetDataById(key2);
				if (dataById == null)
				{
					continue;
				}
				GGPGJNPBINC gGPGJNPBINC2;
				string[] array;
				if (value.DLNMMODBIIJ >= 1)
				{
					gGPGJNPBINC2 = (GGPGJNPBINC)dataById.AOILIMPLLND;
					if (gGPGJNPBINC2 == GGPGJNPBINC.AreaResourceUpByCollection)
					{
						array = dataById.INHLPHAONLI.Split(',');
						for (int i = 0; i < array.Length; i++)
						{
							string[] array2 = array[i].Split(':');
							if (array2.Length != 3)
							{
								LoggerHelper.Info($"[GuildWar] 参数错误: id:{key2} param:[{dataById.INHLPHAONLI}]");
								continue;
							}
							int.TryParse(array2[0], out var result);
							if (result == PCBGAALPLEI)
							{
								int.TryParse(array2[1], out var result2);
								uint.TryParse(array2[2], out var result3);
								if (!dictionary.ContainsKey((LIKPMHEOGHO)result2))
								{
									dictionary.set_Item((LIKPMHEOGHO)result2, result3);
								}
								else
								{
									dictionary.get_Item((LIKPMHEOGHO)result2) += result3;
								}
							}
						}
					}
				}
				if (value.DLNMMODBIIJ <= 1)
				{
					continue;
				}
				uint num2 = value.DLNMMODBIIJ - 1;
				gGPGJNPBINC2 = (GGPGJNPBINC)dataById.FDMPMFOFMDN;
				if (gGPGJNPBINC2 != GGPGJNPBINC.AreaResourceUpByCollection)
				{
					continue;
				}
				array = dataById.MGJMAGEPKHG.Split(',');
				for (int i = 0; i < array.Length; i++)
				{
					string[] array3 = array[i].Split(':');
					if (array3.Length != 3)
					{
						LoggerHelper.Info($"[GuildWar] 参数错误: id:{key2} param:[{dataById.MGJMAGEPKHG}]");
						continue;
					}
					int.TryParse(array3[0], out var result4);
					if (result4 == PCBGAALPLEI)
					{
						int.TryParse(array3[1], out var result5);
						uint.TryParse(array3[2], out var result6);
						if (!dictionary.ContainsKey((LIKPMHEOGHO)result5))
						{
							dictionary.set_Item((LIKPMHEOGHO)result5, result6 * num2);
						}
						else
						{
							dictionary.get_Item((LIKPMHEOGHO)result5) += result6 * num2;
						}
					}
				}
			}
		}
		return dictionary;
	}

	public override void NNMHNLKPCHP()
	{
		CLLDOMLEMPP();
		CHIDBNIAJKJ();
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<GEAEHGAMAFG>(AFKDMDMGOAJ.MsgScGuildWarIndividualRewards, OCFGOCOEPMP);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<AHIEDNENPGF>(AFKDMDMGOAJ.MsgScGuildWarIndividualRewardsV2, BFEFAONCDEJ);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<EPKCGCIPJCE>(AFKDMDMGOAJ.MsgScGuildWarGetIndividualRewardsV2, COEKHINENHB);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<OEMJIDMHNFN>(AFKDMDMGOAJ.MsgScGetGuildWarPointRankV2, NOHHNCCAEEP);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<OGINJDPJKKG>(AFKDMDMGOAJ.MsgScGuildWarBaseListV2, FFHIJNEMJBF);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<ABPJJBOJNAI>(AFKDMDMGOAJ.MsgScGuildWarWorldQuestV2, ACHHFDAGJDF);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<KKGPGMIOEAA>(AFKDMDMGOAJ.MsgScGuildWarGetQuestRewardsV2, HHNLDFDMIJF);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<JLKCBMFBLAO>(AFKDMDMGOAJ.MsgScGuildWarPhaseUpdateV2, NFDJMAHOLLJ);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<DODENIEKHKH>(AFKDMDMGOAJ.MsgScGetGuildWarExploreRecordV2, IBEAAKBJNBM);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<PHOMDGCENGE>(AFKDMDMGOAJ.MsgScGuildWarExploreInfoV2, OMHFPJIJKCI);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<NNMDHBIAGCB>(AFKDMDMGOAJ.MsgScGuildWarExploreStartV2, DMBJPNOJPLA);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<OBJOLGFCDLG>(AFKDMDMGOAJ.MsgScGuildWarExploreSettleV2, BFNEEDHFOJG);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<FHPKBMIIEAH>(AFKDMDMGOAJ.MsgScGuildWarStoryV2, FBABICIIFAD);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<IFOPNJJLHJD>(AFKDMDMGOAJ.MsgScGuildWarReadStoryV2, GCOCFPNIAMH);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<NPGJAHDHLAI>(AFKDMDMGOAJ.MsgScGuildWarInformationV2, NLCIJFHFEOF);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<KEEEEJCFIDH>(AFKDMDMGOAJ.MsgScGuildWarChooseInfoV2, MPMFKKFPMKP);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<BOEPFPHLCOG>(AFKDMDMGOAJ.MsgScGuildWarChooseUpdateV2, CLJDHMCLGIG);
	}

	public override void AFKBACPDFDO()
	{
		IEBIMENGKEF();
		OBLBAIACCLN();
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GEAEHGAMAFG>(AFKDMDMGOAJ.MsgScGuildWarIndividualRewards, OCFGOCOEPMP);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CBLJIFLILJP>(AFKDMDMGOAJ.MsgScGuildWarGetIndividualRewards, KACBCMIKNFA);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<IPOCBANFAEP>(AFKDMDMGOAJ.MsgScGetGuildWarPointRank, OCOGHJNIADO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PHCLFOOEHFF>(AFKDMDMGOAJ.MsgScGetGuildWarBossrushRecord, PKJCNICLMID);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<AHIEDNENPGF>(AFKDMDMGOAJ.MsgScGuildWarIndividualRewardsV2, BFEFAONCDEJ);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<EPKCGCIPJCE>(AFKDMDMGOAJ.MsgScGuildWarGetIndividualRewardsV2, COEKHINENHB);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OEMJIDMHNFN>(AFKDMDMGOAJ.MsgScGetGuildWarPointRankV2, NOHHNCCAEEP);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OGINJDPJKKG>(AFKDMDMGOAJ.MsgScGuildWarBaseListV2, FFHIJNEMJBF);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ABPJJBOJNAI>(AFKDMDMGOAJ.MsgScGuildWarWorldQuestV2, ACHHFDAGJDF);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KKGPGMIOEAA>(AFKDMDMGOAJ.MsgScGuildWarGetQuestRewardsV2, HHNLDFDMIJF);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JLKCBMFBLAO>(AFKDMDMGOAJ.MsgScGuildWarPhaseUpdateV2, NFDJMAHOLLJ);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DODENIEKHKH>(AFKDMDMGOAJ.MsgScGetGuildWarExploreRecordV2, IBEAAKBJNBM);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PHOMDGCENGE>(AFKDMDMGOAJ.MsgScGuildWarExploreInfoV2, OMHFPJIJKCI);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NNMDHBIAGCB>(AFKDMDMGOAJ.MsgScGuildWarExploreStartV2, DMBJPNOJPLA);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OBJOLGFCDLG>(AFKDMDMGOAJ.MsgScGuildWarExploreSettleV2, BFNEEDHFOJG);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<FHPKBMIIEAH>(AFKDMDMGOAJ.MsgScGuildWarStoryV2, FBABICIIFAD);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<IFOPNJJLHJD>(AFKDMDMGOAJ.MsgScGuildWarReadStoryV2, GCOCFPNIAMH);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NPGJAHDHLAI>(AFKDMDMGOAJ.MsgScGuildWarInformationV2, NLCIJFHFEOF);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KEEEEJCFIDH>(AFKDMDMGOAJ.MsgScGuildWarChooseInfoV2, MPMFKKFPMKP);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<BOEPFPHLCOG>(AFKDMDMGOAJ.MsgScGuildWarChooseUpdateV2, CLJDHMCLGIG);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ONHOLGHGOHM>(AFKDMDMGOAJ.MsgScGetGuildWarBossrushRecordV2, AOIKKDDJOJN);
	}

	public bool BAKDPAAGHGI(uint IPOPMAMCKGL)
	{
		bool value;
		return HILAABBFJJK.TryGetValue(IPOPMAMCKGL, out value) & value;
	}

	public void OPLCAHFGOPJ()
	{
		for (int i = 0; i < 3; i++)
		{
			Singleton<EDKIFPKEJCF>.Instance.CHBLHFDLFMF("Main/Activity/Activity_GuildWar/Root/SurveyPoint" + i);
		}
		Singleton<EDKIFPKEJCF>.Instance.CHBLHFDLFMF("Main/Activity/Activity_GuildWar/Root/SurveyPoint");
	}

	public bool GGDPNAECCJH(uint PCBGAALPLEI)
	{
		KFKOHHDIAKG dataById = LKPKEOCIFAI.BKEBIMINHNF.GetDataById(PCBGAALPLEI);
		if (dataById == null)
		{
			return false;
		}
		if (dataById.PAPJDGEPNMB == 2)
		{
			foreach (NBCLEJGIAPP item in KIMCNAMBACH)
			{
				if (item.CFAGEAGKLIM.IFAGJBMDIEC == PCBGAALPLEI)
				{
					return true;
				}
			}
			return false;
		}
		uint num = BOIEDFDBJGM(PCBGAALPLEI);
		if (num == 0)
		{
			return false;
		}
		int num2 = dataById.CMNOIIABILJ(num);
		for (int num3 = dataById.BNODLDNNBII(); num3 >= 1; num3--)
		{
			List<MPCAEBJJGFD> list = dataById.PGGOENGCKPM(num3);
			if (list != null && list.Count > 0)
			{
				return num2 >= num3;
			}
		}
		return true;
	}

	public int CFFLEJOFACF(uint DONIJOKCEHD)
	{
		HGGMMFFGIFF dataById = LKPKEOCIFAI.NNLJPMMNFHJ.GetDataById(DONIJOKCEHD);
		if (dataById == null)
		{
			return 0;
		}
		int num = 0;
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			if (LKPKEOCIFAI.FKENOILPBEE.GetDataById(item).NLNIODAMACF == DONIJOKCEHD)
			{
				num++;
			}
		}
		return num;
	}

	private void CLLDOMLEMPP()
	{
		for (int i = 0; i < 3; i++)
		{
			Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ("Main/Activity/Activity_GuildWar/Root/SurveyPoint" + i);
		}
		Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ("Main/Activity/Activity_GuildWar/Root/SurveyPoint");
	}

	public uint OHDDEBPMJCB(uint EEIHBPMCIGP)
	{
		ALKDEBFOGJD aLKDEBFOGJD = FNPFEPLPGJC();
		if (aLKDEBFOGJD == null)
		{
			return 0u;
		}
		MGJFKCGNEBJ dataById = LKPKEOCIFAI.NONLAAPKMGM.GetDataById(EEIHBPMCIGP);
		if (dataById == null)
		{
			return 0u;
		}
		CBKAPIIHNKG dataById2 = LKPKEOCIFAI.GMAHKDHHPPO.GetDataById(aLKDEBFOGJD.OEHOAGIEBKF);
		if (dataById2 == null)
		{
			return 0u;
		}
		foreach (uint item in dataById2.BJHIGAPDGBP)
		{
			GGCJNLGIJMO dataById3 = LKPKEOCIFAI.MPGNODMMEAI.GetDataById(item);
			if (dataById3 != null && dataById.ACFFDNHHDGH >= dataById3.ACFFDNHHDGH && dataById.GINCOJIAGKC <= dataById3.GINCOJIAGKC)
			{
				return dataById3.IHCHOJFOAAJ;
			}
		}
		return 0u;
	}

	private int PPNNKFDPGGB((uint, CEIFHFJPLJE) ACCGGGPIHAM, (uint, CEIFHFJPLJE) FMDHHEJLPML)
	{
		int num = FMDHHEJLPML.Item2.IJKEAFKNBND.CompareTo(ACCGGGPIHAM.Item2.IJKEAFKNBND);
		if (num != 0)
		{
			return num;
		}
		int num2 = ACCGGGPIHAM.Item2.MCGICLOLOFP.CompareTo(FMDHHEJLPML.Item2.MCGICLOLOFP);
		if (num2 != 0)
		{
			return num2;
		}
		return ACCGGGPIHAM.Item1.CompareTo(FMDHHEJLPML.Item1);
	}

	public void KILPLCHBOGP(uint INLLLLLKLDA, uint INBEPFFJIJG, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (INLLLLLKLDA < GMDHDIBKINA.MIDAGIDGFDI)
		{
			if (INLLLLLKLDA + INBEPFFJIJG >= GMDHDIBKINA.MIDAGIDGFDI)
			{
				INBEPFFJIJG = (uint)GMDHDIBKINA.MIDAGIDGFDI - INLLLLLKLDA;
			}
			if (INBEPFFJIJG != 0)
			{
				GLGKGEFLDCP gLGKGEFLDCP = new GLGKGEFLDCP();
				gLGKGEFLDCP.LMCKFHOGJDO = NPNLLFBIADA();
				gLGKGEFLDCP.GKAJGGPDEPI = INLLLLLKLDA;
				gLGKGEFLDCP.DLNMMODBIIJ = INBEPFFJIJG;
				GCMCHBAAIPK = Math.Max(INLLLLLKLDA + INBEPFFJIJG + 1, GCMCHBAAIPK);
				Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(gLGKGEFLDCP, JJKNCOLEFOO);
			}
		}
	}

	public HashSet<uint> FIDLLFLDOLM(uint PDFAFCMDPPF)
	{
		CFEFKDKCMKB.TryGetValue(PDFAFCMDPPF, out var value);
		return value;
	}

	public uint LGDJIOLOCEO(uint GOLBJICPKEE, uint NLNIODAMACF)
	{
		KCLHJMIBIGJ dataById = LKPKEOCIFAI.NCJNKAMDEOH.GetDataById(NLNIODAMACF);
		if (dataById == null)
		{
			return 1u;
		}
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.EDGGLLGJMLH.GetDataById(dataById.IFPHLBGDADC)?.BJHIGAPDGBP;
		if (repeatedField != null)
		{
			uint num = 0u;
			for (int i = 0; i < repeatedField.Count; i++)
			{
				EKGHIEDEMBA dataById2 = LKPKEOCIFAI.GDLHHABMMDM.GetDataById(repeatedField[i]);
				if (!dataById2.OPPEMAANBJG)
				{
					if (GOLBJICPKEE >= num && GOLBJICPKEE < num + dataById2.GOLBJICPKEE)
					{
						return dataById2.JJDBINEHHEK;
					}
					num += dataById2.GOLBJICPKEE;
					continue;
				}
				uint num2 = dataById2.JJDBINEHHEK;
				for (; GOLBJICPKEE >= num; num += dataById2.GOLBJICPKEE)
				{
					num2++;
				}
				return num2 - 1;
			}
		}
		return 1u;
	}

	public (uint, int) BEAGCHHHPAM(int LLHOLOLDGHL)
	{
		if (LLHOLOLDGHL > LBLPNEIHEIL.Count)
		{
			LoggerHelper.Info($"[GuildWar-WorldQuest] 目标排名超过数据数量:rank[{LLHOLOLDGHL}] | Count[{LBLPNEIHEIL.Count}]");
			return (0u, 0);
		}
		(uint, int) tuple = LBLPNEIHEIL.get_Item(LLHOLOLDGHL - 1);
		return (tuple.Item1, tuple.Item2);
	}

	public bool BOFGCNOJHKK(uint NDJODELPCEN)
	{
		if (NDJODELPCEN != 43)
		{
			return NDJODELPCEN == 44;
		}
		return true;
	}

	private int FALIOOJNAKE(MFIGHDBBMCJ CHLOOJCBMLD)
	{
		if (!IOLCMMJJNBC())
		{
			return 0;
		}
		GGCJNLGIJMO gGCJNLGIJMO = EGEGKPAEANK();
		if (gGCJNLGIJMO == null || gGCJNLGIJMO.BJIPADJCAAE == 3)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < 3; i++)
		{
			num += DNAIAKKPPFF(i);
		}
		return num;
	}

	private void OCOGHJNIADO(IPOCBANFAEP IALCNEAMIKK)
	{
		for (int i = 0; i < IALCNEAMIKK.CADEJJNJJIP.Count; i++)
		{
			if (ICLCLMHMEBD.Count > IALCNEAMIKK.CADEJJNJJIP[i].IILPPJKCLIO - 1)
			{
				ICLCLMHMEBD[(int)(IALCNEAMIKK.CADEJJNJJIP[i].IILPPJKCLIO - 1)] = IALCNEAMIKK.CADEJJNJJIP[i];
			}
			else
			{
				ICLCLMHMEBD.Add(IALCNEAMIKK.CADEJJNJJIP[i]);
			}
		}
		ICLCLMHMEBD.Sort((FDILLEHIEAH rankInfoA, FDILLEHIEAH rankInfoB) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0003: Not a type handle*/;
		});
		KGFNFFCCAPE = IALCNEAMIKK.CLFGPLADPCI;
	}

	public (uint, uint) OJLOKIJNHKL(int LLHOLOLDGHL)
	{
		if (LLHOLOLDGHL > PDEAOLADFFP.Count)
		{
			LoggerHelper.Info($"[GuildWar-WorldQuest] 目标排名超过数据数量:rank[{LLHOLOLDGHL}] | Count[{PDEAOLADFFP.Count}]");
			return (0u, 0u);
		}
		return (PDEAOLADFFP.get_Item(LLHOLOLDGHL - 1).Item1, PDEAOLADFFP.get_Item(LLHOLOLDGHL - 1).Item2.IJKEAFKNBND);
	}

	public override void HIEEPMPIBJD()
	{
		GKEOINEPPEB();
		BFIJHPPPFIJ();
		CCLKNKIEJLJ();
		MEBBPEPODGP();
		EPGJJHFKGOJ();
		CBLHNAADKHA.NIJCKENBIHJ();
	}

	public List<float> KMMKLBJNNOD(uint ALILHFIFOGH, uint AMBEGJFIDFJ)
	{
		List<float> list = new List<float>();
		PNNLADICLEM pNNLADICLEM = HOOINNPIBLL(ALILHFIFOGH, AMBEGJFIDFJ);
		list.Add((float)pNNLADICLEM.DGGAMPLJNPD / (float)pNNLADICLEM.BBPJBHIFJMJ);
		list.Add((float)pNNLADICLEM.BCGIFDMLMHD / (float)pNNLADICLEM.BBPJBHIFJMJ);
		list.Add((float)pNNLADICLEM.PJMBNHJDAJN / (float)pNNLADICLEM.BBPJBHIFJMJ);
		list.Add((float)pNNLADICLEM.JBPAPOGIEDA / (float)pNNLADICLEM.BBPJBHIFJMJ);
		list.Add(1f);
		return list;
	}

	public bool BICKGLIAIHA(uint NHGLLMAGEMD)
	{
		EKABPNKABPJ dataById = LKPKEOCIFAI.FKENOILPBEE.GetDataById(NHGLLMAGEMD);
		if (LKPKEOCIFAI.HIDKGKDLDKL.GetDataById(dataById.NLNIODAMACF).PAPJDGEPNMB == 5)
		{
			return HPMAKLFBBBB.ContainsKey(dataById.OLHOLPKHIEI);
		}
		return NGDMJJHGCMB.Contains(NHGLLMAGEMD);
	}

	public uint NDPMIDIMJLH()
	{
		uint num = 0u;
		foreach (uint value in ELOLHFKDDAK.Values)
		{
			num += value;
		}
		return num;
	}

	public List<uint> BOGGEOJNCDD()
	{
		ALKDEBFOGJD aLKDEBFOGJD = FNPFEPLPGJC();
		if (aLKDEBFOGJD == null)
		{
			return new List<uint>();
		}
		ANMFMFEAPFL dataById = LKPKEOCIFAI.DNJKNNLAEAC.GetDataById(aLKDEBFOGJD.ONIBNFMODDG);
		if (dataById == null)
		{
			return new List<uint>();
		}
		return dataById.BJHIGAPDGBP.ToList();
	}

	public GLFENGBPAEA AJBJKDJKELC(EILEBCMJJEJ ICFEHNCEDPC, uint AAPCABNCGEA = 0u)
	{
		PFBJLAJGKKN();
		GLFENGBPAEA gLFENGBPAEA = new GLFENGBPAEA();
		if (JPJDDMMECMI.TryGetValue(ICFEHNCEDPC, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				if (value.get_Item(i).FAFOCFANPHH)
				{
					gLFENGBPAEA.KOHENAGFNJB += value.get_Item(i).KOHENAGFNJB;
					gLFENGBPAEA.DPGBJOENADJ += value.get_Item(i).DPGBJOENADJ;
				}
				else if (AAPCABNCGEA != 0 && value.get_Item(i).OINLJGAIAHL == AAPCABNCGEA)
				{
					gLFENGBPAEA.KOHENAGFNJB += value.get_Item(i).KOHENAGFNJB;
					gLFENGBPAEA.DPGBJOENADJ += value.get_Item(i).DPGBJOENADJ;
				}
			}
		}
		return gLFENGBPAEA;
	}

	public void KDNEJHKHEMF(uint NHGLLMAGEMD)
	{
		PGCDLFJOLEL.JLMFMPLFJFL(IKPPAKDAGPI(NHGLLMAGEMD), 1);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Activity_GuildWar_Information");
	}

	public bool IKCNKGCEEBC()
	{
		return HACFLICJODJ == NCLIIFJBPNP.FightingCapacity;
	}

	public void FBABICIIFAD(FHPKBMIIEAH IHIJNGMLPPK)
	{
		HILAABBFJJK = IHIJNGMLPPK.CONMKNPOAPA;
		HMKCKIJHNCI = IHIJNGMLPPK.JOBBNHLDMJI;
		Singleton<EDKIFPKEJCF>.Instance.CHBLHFDLFMF("Main/Activity/Activity_GuildWar/Root/StoryInformation/Story");
	}

	public bool FOFHINNBJCC(uint ACOGBFCMBAL)
	{
		GBODIIGNLIF dataById = LKPKEOCIFAI.APCLPCFHIMM.GetDataById(ACOGBFCMBAL);
		if (dataById == null)
		{
			return false;
		}
		if (dataById.PAENOOMJPAJ == 0)
		{
			return true;
		}
		uint num = 0u;
		foreach (KeyValuePair<uint, OGINJDPJKKG.KPPENPGDPDN.GAJHIJGCLKE> item in FIOJJJKAFON)
		{
			uint key = item.Key;
			ALKDEBFOGJD dataById2 = LKPKEOCIFAI.KOIDGBKCHDA.GetDataById(key);
			if (dataById2 == null)
			{
				continue;
			}
			CBKAPIIHNKG dataById3 = LKPKEOCIFAI.GMAHKDHHPPO.GetDataById(dataById2.OEHOAGIEBKF);
			if (dataById3 == null)
			{
				continue;
			}
			bool flag = false;
			uint num2 = 0u;
			foreach (uint item2 in dataById3.BJHIGAPDGBP)
			{
				GGCJNLGIJMO dataById4 = LKPKEOCIFAI.MPGNODMMEAI.GetDataById(item2);
				if (dataById4 == null)
				{
					continue;
				}
				item.Value.NEJLHJBCNNK.TryGetValue(item2, out var value);
				if (value != 0)
				{
					num2 = value;
				}
				if (dataById.LMPKNNDBFFF >= dataById4.ACFFDNHHDGH && dataById.LMPKNNDBFFF <= dataById4.GINCOJIAGKC)
				{
					flag = true;
					if (value != 0)
					{
						num = value;
						break;
					}
				}
			}
			if (flag)
			{
				if (num == 0 && num2 != 0)
				{
					num = num2;
				}
				break;
			}
		}
		return dataById.PAENOOMJPAJ == num;
	}

	public uint KIHGAMPGKPI(uint JIIPEPEMJPO)
	{
		if (!MJJKGFGGKMA.TryGetValue(JIIPEPEMJPO, out var value))
		{
			return 0u;
		}
		return value;
	}

	public bool CMMIFKMIIJO(uint EEIHBPMCIGP)
	{
		uint num = IOANCMCDCJG();
		List<uint> list = new List<uint>();
		GEHFOOKPGAI dataById = LKPKEOCIFAI.IGCHHLPGDFJ.GetDataById(EEIHBPMCIGP);
		if (dataById != null)
		{
			if (num == dataById.CFCAMLPFFJL)
			{
				list.AddRange(dataById.OEDOCMAMKFP);
			}
			else if (num == dataById.AOGDNDDDPNH)
			{
				list.AddRange(dataById.MGBFPHFKDCM);
			}
			else if (num == dataById.BFLHKFNMEIK)
			{
				list.AddRange(dataById.PBGBGOLGEPL);
			}
		}
		foreach (uint item in list)
		{
			if (BJDMBGBFMMI(EEIHBPMCIGP, item) == HCLIOCKFDBN.CanReceive)
			{
				return true;
			}
		}
		return false;
	}

	public bool GAGLMPKEELC(uint OAENJCJJELG, uint IPOPMAMCKGL, bool ECPOKAPOICN, out PKHHCCFIGGL BKNGGIOBONM, out PKHHCCFIGGL NKLPKGJHPEL)
	{
		POGKADBJJBB CS_0024_003C_003E8__locals4 = new POGKADBJJBB();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.isPast = ECPOKAPOICN;
		BKNGGIOBONM = (NKLPKGJHPEL = null);
		if (!KDOMFABEJCI(IPOPMAMCKGL) && !CS_0024_003C_003E8__locals4.isPast && !NNGLFCNPEBM(IPOPMAMCKGL))
		{
			return false;
		}
		if (!OEHDJHKAMFC(OAENJCJJELG, CS_0024_003C_003E8__locals4.isPast).CONMKNPOAPA.TryGetValue(IPOPMAMCKGL, out var value))
		{
			return false;
		}
		if (value.CLCALKEHBOP.Count <= 0 || value.ADKHGECBJEB.Count <= 0)
		{
			return false;
		}
		BKNGGIOBONM = value.CLCALKEHBOP.FirstOrDefault((PKHHCCFIGGL iNode) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			throw /*Error near IL_0003: Stack underflow*/;
		});
		NKLPKGJHPEL = value.ADKHGECBJEB.FirstOrDefault((PKHHCCFIGGL oNode) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			throw /*Error near IL_0003: Stack underflow*/;
		});
		if (BKNGGIOBONM != null)
		{
			return NKLPKGJHPEL != null;
		}
		return false;
	}

	public Dictionary<uint, GLFENGBPAEA> AJBJKDJKELC(uint DHIALHLNLFH)
	{
		Dictionary<uint, GLFENGBPAEA> dictionary = new Dictionary<uint, GLFENGBPAEA>();
		KFKOHHDIAKG dataById = LKPKEOCIFAI.BKEBIMINHNF.GetDataById(DHIALHLNLFH);
		for (int i = 0; i < dataById.OCHPJOOGPJG.Count; i++)
		{
			ANADPOOBMNK dataById2 = LKPKEOCIFAI.GLALCDMKPFL.GetDataById(dataById.OCHPJOOGPJG[i]);
			if (dataById2.OEHBJHOIKDN != 32 && dataById2.OEHBJHOIKDN != 33)
			{
				continue;
			}
			LOPNCPGKCHG dataById3 = LKPKEOCIFAI.CBKMMEIAFHD.GetDataById(dataById2.OEHBJHOIKDN);
			string[] array = dataById2.AAIHONDHEGA.Split(':');
			if (array.Length < 2)
			{
				continue;
			}
			uint key = Convert.ToUInt32(array[0]);
			if (float.TryParse(array[1], out var result))
			{
				if (!dictionary.TryGetValue(key, out var value))
				{
					value = new GLFENGBPAEA();
					dictionary.set_Item(key, value);
				}
				if (dataById3.HAPOABPNMJO == 0)
				{
					value.KOHENAGFNJB += result;
				}
				else if (dataById3.HAPOABPNMJO == 2)
				{
					value.DPGBJOENADJ += result;
				}
			}
		}
		return dictionary;
	}

	public override void FCJANODCMOJ()
	{
	}

	public GGCJNLGIJMO EGEGKPAEANK()
	{
		GGCJNLGIJMO dataById = LKPKEOCIFAI.MPGNODMMEAI.GetDataById(MAHOCGJIBAE, ignoreEmpty: true);
		if (dataById != null && dataById.BJIPADJCAAE == 5 && DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= dataById.GINCOJIAGKC)
		{
			return null;
		}
		return dataById;
	}

	public float MJIELEJMFKF(uint ALILHFIFOGH, uint AMBEGJFIDFJ)
	{
		CEIFHFJPLJE cEIFHFJPLJE = NHNFIGFOCKK(ALILHFIFOGH, AMBEGJFIDFJ);
		PNNLADICLEM pNNLADICLEM = HOOINNPIBLL(ALILHFIFOGH, AMBEGJFIDFJ);
		if (pNNLADICLEM == null)
		{
			return 0f;
		}
		float num = (float)cEIFHFJPLJE.IJKEAFKNBND / (float)pNNLADICLEM.BBPJBHIFJMJ;
		if (num > 1f)
		{
			num = 1f;
		}
		return num;
	}

	public uint MHJFJHHOHNJ(AFOCEKCODKG AONFJDBDAHB)
	{
		ALKDEBFOGJD aLKDEBFOGJD = FNPFEPLPGJC();
		CBKAPIIHNKG dataById = LKPKEOCIFAI.GMAHKDHHPPO.GetDataById(aLKDEBFOGJD?.OEHOAGIEBKF ?? 0);
		if (dataById == null || dataById.BJHIGAPDGBP.Count == 0)
		{
			return 0u;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			if (LKPKEOCIFAI.MPGNODMMEAI.GetDataById(dataById.BJHIGAPDGBP[i], ignoreEmpty: true).BJIPADJCAAE == (uint)AONFJDBDAHB)
			{
				return dataById.BJHIGAPDGBP[i];
			}
		}
		return 0u;
	}

	public uint DKIJOHJBPKM(uint CABMHIFLLGP, uint JJDBINEHHEK)
	{
		JGBCBIELGPC dataById = LKPKEOCIFAI.BOABFBBLJKB.GetDataById(CABMHIFLLGP);
		if (dataById == null)
		{
			return 0u;
		}
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.FGBNGJIAPDI.GetDataById(dataById.AALAACBPIGA)?.BJHIGAPDGBP;
		if (repeatedField != null)
		{
			for (int i = 0; i < repeatedField.Count; i++)
			{
				if (LKPKEOCIFAI.DAEENJKOEEM.GetDataById(repeatedField[i]).GMKDHNNCNDB == JJDBINEHHEK)
				{
					return repeatedField[i];
				}
			}
		}
		return 0u;
	}

	public RepeatedField<uint> DOHAABGHFML(uint AMBEGJFIDFJ)
	{
		if (!GDMODBHNBAP.TryGetValue(AMBEGJFIDFJ, out var value))
		{
			value = new RepeatedField<uint>();
			GDMODBHNBAP.Add(AMBEGJFIDFJ, value);
		}
		return value;
	}

	public MGJFKCGNEBJ HIPJHAGJOJN(uint JIIPEPEMJPO)
	{
		ALKDEBFOGJD aLKDEBFOGJD = FNPFEPLPGJC();
		DBOPPKPNFNJ dataById = LKPKEOCIFAI.APACJAODIBE.GetDataById(aLKDEBFOGJD?.AFFOCNDMEEG ?? 0);
		if (dataById == null)
		{
			return null;
		}
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			MGJFKCGNEBJ dataById2 = LKPKEOCIFAI.NONLAAPKMGM.GetDataById(item);
			if (dataById2?.NCJHKNKJBHM?.Contains(JIIPEPEMJPO) ?? false)
			{
				return dataById2;
			}
			if (dataById2?.BANHFBBHMNO?.Contains(JIIPEPEMJPO) ?? false)
			{
				return dataById2;
			}
			if (dataById2?.GHOBLLJJPPA?.Contains(JIIPEPEMJPO) ?? false)
			{
				return dataById2;
			}
		}
		return null;
	}

	public override bool KKEACBCCELD(uint BBADBPKMNDA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public override uint FIHBBJAHPIM(uint BBADBPKMNDA)
	{
		if (PAAJEECJNFO() > 0)
		{
			return 1u;
		}
		if (DGHHKNCBOOI() > 0)
		{
			return 1u;
		}
		if (LOGEBPADFMH() > 0)
		{
			return 1u;
		}
		if (FALIOOJNAKE(null) > 0)
		{
			return 1u;
		}
		if (KCIJIOHKBFK() > 0)
		{
			return 1u;
		}
		if (EAAJDNDJNGJ() > 0)
		{
			return 1u;
		}
		return 0u;
	}

	public bool EBCAPKAFACO()
	{
		return PGCDLFJOLEL.OOCOIBFDPPE(OLLNKPHFGLI(), 0) == 1;
	}

	public List<uint> BCGGHIEEFMK()
	{
		if (MBCGOKFGMII.Count <= 0)
		{
			ALKDEBFOGJD aLKDEBFOGJD = FNPFEPLPGJC();
			KGBCADOKHHC dataById = LKPKEOCIFAI.BFGHJJKKNJN.GetDataById(aLKDEBFOGJD.MLHOFAHHECA);
			if (dataById != null)
			{
				foreach (uint item in dataById.BJHIGAPDGBP)
				{
					MBCGOKFGMII.Add(item);
				}
			}
		}
		List<uint> list = MBCGOKFGMII.ToList();
		list.Sort();
		return list;
	}

	private string AAIHIOKPOJC()
	{
		return $"GuildWar_{NPNLLFBIADA()}_New_Story_Popped_Mark";
	}

	public List<uint> NPGHOFPJJEH(MapField<uint, NDPEGOMGDOJ> PFFIEDGMOBL)
	{
		List<uint> list = new List<uint>();
		foreach (KeyValuePair<uint, NDPEGOMGDOJ> item in PFFIEDGMOBL)
		{
			list.Add(item.Key);
		}
		return list = list.OrderBy((uint o) => o).ToList();
	}

	public int KIEIJBJEPEM(uint ALILHFIFOGH)
	{
		if (DBLAJHHIEOM == null)
		{
			return 0;
		}
		if (!DBLAJHHIEOM.TryGetValue(ALILHFIFOGH, out var value))
		{
			return 0;
		}
		return (int)value;
	}

	public string MOABHGIONJM(NDPEGOMGDOJ OLHOLPKHIEI)
	{
		string text = DateTimeOffset.FromUnixTimeSeconds(OLHOLPKHIEI.BFAHKDOHBHA).DateTime.ToString("yyyy.MM.dd");
		KFJCEKBMONE kFJCEKBMONE = Singleton<BGOLELMCJCK>.Instance.PGPKHKBJJCN(OLHOLPKHIEI.EEKPIJAHOFK);
		string text2 = OLHOLPKHIEI.MOLMKCBPIAH;
		if (kFJCEKBMONE != null)
		{
			FAKAOGGEFPN fAKAOGGEFPN = AccountNetCmdHandler.MBOFIKPHPBM(kFJCEKBMONE.JBGLLFEKJMH);
			if (fAKAOGGEFPN != null)
			{
				text2 = fAKAOGGEFPN.MOLMKCBPIAH;
			}
		}
		return text2 + " " + text;
	}

	public bool IOCNINNDEBH(uint BEJNKJAGECK)
	{
		return HMKCKIJHNCI.ContainsKey(BEJNKJAGECK);
	}

	public bool JMMBGCMNGMC(uint AMBEGJFIDFJ)
	{
		return PGCDLFJOLEL.OOCOIBFDPPE($"{OIJFLAJCFAN}_{AMBEGJFIDFJ}", 0) == 1;
	}

	public bool IKEFAGEKPMH()
	{
		return Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL() != 0;
	}

	private void PMFJCAOAGDO(object LCHDHKPOFMB)
	{
		KCBGOKIPAJF = null;
		if (BMDNMBGINNA)
		{
			uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			MFFBDCGLDKD(out var CHELPAKEKJD, out var FAANHOOCANF);
			long num2 = DKPKAKAEJLO.EIJPPNMLCKK((int)num, CHELPAKEKJD, FAANHOOCANF) - num;
			PDOCNHDPILG.GNNHPOKPKFD(HOMJKCMHFCE.OEFJKLGKDEC(399498, Mathf.Max((int)num2 / 60, 1)));
		}
		EJDCHDAEJJO();
	}

	public void CLJDHMCLGIG(BOEPFPHLCOG IHIJNGMLPPK)
	{
		EINIAHKENKF = IHIJNGMLPPK.LMCKFHOGJDO;
		MAHOCGJIBAE = IHIJNGMLPPK.AICJDAFFBNB;
		FPHFDAOIECL = IHIJNGMLPPK.FKIOOCKKJKG;
		JFKBNAJGFMN = IHIJNGMLPPK.FENBEKGPODJ;
		DBLAJHHIEOM = IHIJNGMLPPK.HOIDABPGLNH;
		Singleton<MessageSystemEx>.Instance.SendMessage(HEODNAMEOGK.OnChooseUpdate, this, null);
		EJDCHDAEJJO();
	}

	public void HHEDAPAEJHP(uint OAENJCJJELG, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		BADJFMNKMPK bADJFMNKMPK = new BADJFMNKMPK();
		bADJFMNKMPK.LMCKFHOGJDO = OAENJCJJELG;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(bADJFMNKMPK, JJKNCOLEFOO);
	}

	public uint LPGBDALHFJJ(List<(uint, string)> PECHCGIGDGI)
	{
		uint num = 1u;
		foreach (var item in PECHCGIGDGI)
		{
			if (item.Item1 == 40)
			{
				num = math.max(num, item.Item2.KBPCOLMMOPB());
			}
		}
		return num;
	}

	public long CAMEKMNNJPL(uint JIIPEPEMJPO, uint ALILHFIFOGH)
	{
		if (OEDMNJJIJDP == null || !OEDMNJJIJDP.TryGetValue(JIIPEPEMJPO, out var value))
		{
			return 0L;
		}
		if (value?.BHIIBCPEPKG == null || !value.BHIIBCPEPKG.TryGetValue(ALILHFIFOGH, out var value2))
		{
			return 0L;
		}
		return value2.IJKEAFKNBND;
	}

	public override string JCMFDADMGFG()
	{
		return "Main/Activity/Activity_GuildWar";
	}

	public bool KBPCLJEIBPM(uint ACOGBFCMBAL)
	{
		bool value;
		return HMKCKIJHNCI.TryGetValue(ACOGBFCMBAL, out value) & value;
	}

	public bool POPHFOBBINK(uint EEIHBPMCIGP)
	{
		if (!IOLCMMJJNBC())
		{
			return false;
		}
		foreach (uint item in EBPADDEMICJ(EEIHBPMCIGP))
		{
			if (DLGMBEDOAKK(item).Count > 0)
			{
				return true;
			}
		}
		return false;
	}

	public bool ADBIIOIKDNO()
	{
		ALKDEBFOGJD aLKDEBFOGJD = FNPFEPLPGJC();
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.GMAHKDHHPPO.GetDataById(aLKDEBFOGJD.OEHOAGIEBKF)?.BJHIGAPDGBP;
		if (repeatedField != null)
		{
			uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			for (int i = 0; i < repeatedField.Count; i++)
			{
				GGCJNLGIJMO dataById = LKPKEOCIFAI.MPGNODMMEAI.GetDataById(repeatedField[i]);
				if (dataById.BJIPADJCAAE == 4 && num >= dataById.ACFFDNHHDGH && num <= dataById.GINCOJIAGKC)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool CEFOBMFBKGB(uint BEJNKJAGECK)
	{
		foreach (uint item in BMCABMJLOBH(BEJNKJAGECK))
		{
			if (IOCNINNDEBH(item))
			{
				return true;
			}
		}
		return false;
	}

	public void BJNFEFGACDJ(Func<bool> IOJCGOLHKMO = null)
	{
		COEKJCAENHA CS_0024_003C_003E8__locals5 = new COEKJCAENHA();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.onBeforeOpen = IOJCGOLHKMO;
		CDBIDOCEJLI(NKGGHPAMPLD: true, 0u, (int err1) =>
		{
			if (err1 == -1000001)
			{
				if (Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL() != 0)
				{
					CS_0024_003C_003E8__locals5._003C_003E4__this.CDBIDOCEJLI(NKGGHPAMPLD: false, 0u, (int num) =>
					{
						if (num == -1000001)
						{
							Func<bool> func2 = CS_0024_003C_003E8__locals5.onBeforeOpen;
							if (func2 == null || func2())
							{
								Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarReportPanel);
							}
							else
							{
								LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
							}
						}
					});
				}
				else
				{
					Func<bool> func = CS_0024_003C_003E8__locals5.onBeforeOpen;
					if (func == null || func())
					{
						Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarReportPanel);
					}
					else
					{
						LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
					}
				}
			}
		});
	}

	public PNNLADICLEM LCKFIFJKEGD()
	{
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		ALKDEBFOGJD aLKDEBFOGJD = FNPFEPLPGJC();
		if (aLKDEBFOGJD == null)
		{
			return null;
		}
		ANMFMFEAPFL dataById = LKPKEOCIFAI.DNJKNNLAEAC.GetDataById(aLKDEBFOGJD.ONIBNFMODDG);
		if (dataById == null)
		{
			return null;
		}
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			PNNLADICLEM dataById2 = LKPKEOCIFAI.NHNOFHMEPIK.GetDataById(item);
			if (dataById2.ACFFDNHHDGH <= num && num <= dataById2.GINCOJIAGKC)
			{
				return dataById2;
			}
		}
		return null;
	}

	public override void PDMONGPIPCG()
	{
		CBLHNAADKHA.EFBHLHBPBPG();
		Singleton<MessageSystemEx>.Instance.SendMessage(HEODNAMEOGK.OnGuildWarDayRefresh, this, null);
	}

	public int JOGLPMKOBID(uint DONIJOKCEHD)
	{
		HGGMMFFGIFF dataById = LKPKEOCIFAI.NNLJPMMNFHJ.GetDataById(DONIJOKCEHD);
		if (dataById == null)
		{
			return 0;
		}
		int num = 0;
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			if (BICKGLIAIHA(item))
			{
				num++;
			}
		}
		return num;
	}

	public uint PMOKFBDIAFG(uint CFPDINLKEEA, List<uint> JMPAMAHIFAE)
	{
		for (int i = 0; i < JMPAMAHIFAE.Count; i++)
		{
			JHGHDCBOGME dataById = LKPKEOCIFAI.DBDEMPBCFAM.GetDataById(JMPAMAHIFAE.get_Item(i));
			if (CFPDINLKEEA < dataById.CFPDINLKEEA)
			{
				return dataById.IHCHOJFOAAJ;
			}
		}
		return JMPAMAHIFAE.get_Item(JMPAMAHIFAE.Count - 1);
	}

	public bool MOJAIEEDIFL()
	{
		GGCJNLGIJMO gGCJNLGIJMO = EGEGKPAEANK();
		if (gGCJNLGIJMO == null || gGCJNLGIJMO.BJIPADJCAAE != 2)
		{
			return false;
		}
		return IGCFLMEGHLB;
	}

	private void CHIDBNIAJKJ()
	{
		Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ("Main/Activity/Activity_GuildWar/Root/WorldQuest");
		Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ("Main/Activity/Activity_GuildWar/Root/GuildQuest");
		Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ("Main/Activity/Activity_GuildWar/Root/StoryInformation/Story");
		Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ("Activity_GuildWar_Information");
		Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ("Main/Activity/Activity_GuildWar/Root/BossRushReward");
		Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ("Main/Activity/Activity_GuildWar/Root/OutsideMission");
	}

	private void NFDJMAHOLLJ(JLKCBMFBLAO IHIJNGMLPPK)
	{
		EINIAHKENKF = IHIJNGMLPPK.LMCKFHOGJDO;
		MAHOCGJIBAE = IHIJNGMLPPK.AICJDAFFBNB;
		Singleton<MessageSystemEx>.Instance.SendMessage(HEODNAMEOGK.OnPhaseChanged, this, null);
		OPLCAHFGOPJ();
		Singleton<EDKIFPKEJCF>.Instance.CHBLHFDLFMF("Main/Activity/Activity_GuildWar/Root/GuildQuest");
		Singleton<EDKIFPKEJCF>.Instance.CHBLHFDLFMF("Main/Activity/Activity_GuildWar/Root/OutsideMission");
		EJDCHDAEJJO();
	}

	public List<uint> EBKMBJDNKKC(string BLBAOLKJKLI)
	{
		List<uint> list = new List<uint>();
		string[] array = BLBAOLKJKLI.Split(':');
		for (int i = 0; i < array.Length; i++)
		{
			if (!uint.TryParse(array[i], out var result))
			{
				LoggerHelper.Error("[GuildWar] 解析失败，参数类型错误. Param:<" + BLBAOLKJKLI + ">");
				break;
			}
			list.Add(result);
		}
		return list;
	}

	public uint BJDJEFAPCME(GGPGJNPBINC FIGAFDOFJNN, string EBMJIECJNJH)
	{
		List<uint> list = EBKMBJDNKKC(EBMJIECJNJH);
		switch (FIGAFDOFJNN)
		{
		case GGPGJNPBINC.AreaResourceUp:
			if (list.Count > 1)
			{
				return list.get_Item(0);
			}
			break;
		case GGPGJNPBINC.AreaResourceUpByCollection:
			if (list.Count > 2)
			{
				return list.get_Item(1);
			}
			break;
		}
		return 0u;
	}

	public uint JAGNOGLHCBK(uint ALILHFIFOGH)
	{
		return LKPKEOCIFAI.NCJNKAMDEOH.GetDataById(ALILHFIFOGH)?.JPACBOKNIGJ ?? 0;
	}

	public bool DEKKOKFDKBC(uint PCBGAALPLEI)
	{
		uint num = Singleton<AGGGDPHMFMI>.Instance.KENOIEPMJFP(NKBNNLJBDCN.EventGuildWar);
		if (num != 0)
		{
			return Singleton<AGGGDPHMFMI>.Instance.JPLPHIABJOC(num, PCBGAALPLEI);
		}
		return false;
	}

	public void FIIGIEFGBNA(List<uint> CJNGNFKPNBF, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		OPIBDFEBALH oPIBDFEBALH = new OPIBDFEBALH();
		oPIBDFEBALH.LMCKFHOGJDO = NPNLLFBIADA();
		oPIBDFEBALH.FNBBNBMIJLN.AddRange(CJNGNFKPNBF);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(oPIBDFEBALH, JJKNCOLEFOO);
	}

	public GGCJNLGIJMO FAFLIAPEIBC(uint OAENJCJJELG)
	{
		ALKDEBFOGJD dataById = LKPKEOCIFAI.KOIDGBKCHDA.GetDataById(OAENJCJJELG);
		if (dataById == null)
		{
			return null;
		}
		CBKAPIIHNKG dataById2 = LKPKEOCIFAI.GMAHKDHHPPO.GetDataById(dataById?.OEHOAGIEBKF ?? 0);
		if (dataById2 == null || dataById2.BJHIGAPDGBP.Count == 0)
		{
			return null;
		}
		return LKPKEOCIFAI.MPGNODMMEAI.GetDataById(dataById2.BJHIGAPDGBP[0]);
	}

	public List<(uint, string)> KKEHPNCAJLE(uint ALILHFIFOGH)
	{
		List<(uint, string)> list = new List<(uint, string)>();
		KNENEGNKHEB(ALILHFIFOGH, list);
		return list;
	}

	public IHPBLDMPKBK JAKKFBNGEGD(uint IPOPMAMCKGL)
	{
		if (!HILAABBFJJK.TryGetValue(IPOPMAMCKGL, out var value))
		{
			return IHPBLDMPKBK.None;
		}
		if (!value)
		{
			return IHPBLDMPKBK.Tip;
		}
		LJKBBEJFMPI dataById = LKPKEOCIFAI.MDKIHBNFKCG.GetDataById(IPOPMAMCKGL);
		if (dataById == null)
		{
			return IHPBLDMPKBK.None;
		}
		if (dataById.PAPJDGEPNMB == 1 || dataById.PAPJDGEPNMB == 2 || dataById.PAPJDGEPNMB == 3)
		{
			foreach (uint item in dataById.NBLHJDLOIOB)
			{
				if (FOFHINNBJCC(item))
				{
					if (!HMKCKIJHNCI.TryGetValue(item, out var value2))
					{
						return IHPBLDMPKBK.OnGoing;
					}
					if (!value2)
					{
						return IHPBLDMPKBK.Tip;
					}
				}
			}
		}
		return IHPBLDMPKBK.Completed;
	}

	public void GOCJPKHLCFO(List<uint> BJKAJDOMHMB, bool PDAOGDGJANG = false)
	{
		if (GJHGNHCEPLH.Count == 0)
		{
			ANBCCJIELNF();
		}
		GJHGNHCEPLH.AddRange(BJKAJDOMHMB);
		List<uint> list = new List<uint>();
		foreach (uint item in BJKAJDOMHMB)
		{
			LJKBBEJFMPI dataById = LKPKEOCIFAI.MDKIHBNFKCG.GetDataById(item);
			if (dataById == null)
			{
				continue;
			}
			foreach (uint item2 in dataById.NBLHJDLOIOB)
			{
				if (IDMJNGLGMMN(item2))
				{
					list.Add(item2);
				}
			}
		}
		GFDJMJIKCGN(list);
		if (PDAOGDGJANG)
		{
			OFHELNAMKMA();
		}
	}

	public int BMBMOFINJCL(uint IPOPMAMCKGL)
	{
		LJKBBEJFMPI dataById = LKPKEOCIFAI.MDKIHBNFKCG.GetDataById(IPOPMAMCKGL);
		if (dataById == null)
		{
			return 0;
		}
		string key = NJLJGIPKOMP.HPGLFOCLBGB((uint)dataById.ACFFDNHHDGH);
		if (AOHECEPMHFB.TryGetValue(key, out var value))
		{
			return value.IndexOf(IPOPMAMCKGL) + 1;
		}
		foreach (uint item in LKPKEOCIFAI.FDNEFCHFOGD.GetDataById(dataById.NLNIODAMACF).BJHIGAPDGBP)
		{
			string key2 = NJLJGIPKOMP.HPGLFOCLBGB((uint)LKPKEOCIFAI.MDKIHBNFKCG.GetDataById(item).ACFFDNHHDGH);
			if (!AOHECEPMHFB.TryGetValue(key2, out var value2))
			{
				value2 = new List<uint>();
				AOHECEPMHFB.set_Item(key2, value2);
			}
			value2.Add(item);
		}
		foreach (List<uint> value3 in AOHECEPMHFB.Values)
		{
			value3.Sort();
		}
		return AOHECEPMHFB.get_Item(key).IndexOf(IPOPMAMCKGL) + 1;
	}

	public bool IOLCMMJJNBC()
	{
		GGCJNLGIJMO gGCJNLGIJMO = EGEGKPAEANK();
		if (gGCJNLGIJMO != null)
		{
			return DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() < gGCJNLGIJMO.GINCOJIAGKC;
		}
		return false;
	}

	public void OCCAFOCPOKN()
	{
		GJHGNHCEPLH.Clear();
		IFMEAAIHADB.Clear();
		PGCDLFJOLEL.IAJOODHADFC(AAIHIOKPOJC(), "");
		PGCDLFJOLEL.IAJOODHADFC(JOKGPCBOHOC(), "");
		ANBCCJIELNF();
		PFHDFBCBEDJ();
	}

	public bool FMBMMHNBCKC(uint JIIPEPEMJPO, uint JJDBINEHHEK)
	{
		PNNLADICLEM dataById = LKPKEOCIFAI.NHNOFHMEPIK.GetDataById(JIIPEPEMJPO);
		if (dataById == null)
		{
			return false;
		}
		long num = LIHHAAMAFFP(JIIPEPEMJPO);
		uint num2 = 0u;
		switch (JJDBINEHHEK)
		{
		case 1u:
			num2 = dataById.DGGAMPLJNPD;
			break;
		case 2u:
			num2 = dataById.BCGIFDMLMHD;
			break;
		case 3u:
			num2 = dataById.PJMBNHJDAJN;
			break;
		default:
			return false;
		}
		return num >= num2;
	}

	public uint HKEIGCDHIGB(uint IPOPMAMCKGL)
	{
		LJKBBEJFMPI dataById = LKPKEOCIFAI.MDKIHBNFKCG.GetDataById(IPOPMAMCKGL);
		if (dataById == null)
		{
			return 0u;
		}
		long num = dataById.ACFFDNHHDGH;
		LKPKEOCIFAI.MPGNODMMEAI.ForcePreLoadAll();
		for (int i = 0; i < LKPKEOCIFAI.MPGNODMMEAI.Count; i++)
		{
			GGCJNLGIJMO dataByIndex = LKPKEOCIFAI.MPGNODMMEAI.GetDataByIndex(i);
			if (dataByIndex.ACFFDNHHDGH <= num && num <= dataByIndex.GINCOJIAGKC)
			{
				return dataByIndex.IHCHOJFOAAJ;
			}
		}
		return 0u;
	}

	private void AOIKKDDJOJN(ONHOLGHGOHM BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ.COLCLFFJDDI)
		{
			GAKLDEGMJIJ = BPNAMLNEDMJ.AKPBPMDOOCA;
			GAKLDEGMJIJ.Sort((JMPDKMGJHGP a, JMPDKMGJHGP b) =>
			{
				//IL_0004: Invalid comparison between I4 and Unknown
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (checked((byte)/*Error near IL_0003: Stack underflow*/) != (int)/*Error near IL_0003: ldloc 1 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_0007: Stack underflow*// /*Error near IL_0007: Stack underflow*/;
				/*Error near IL_0007: ldloc 0 (out-of-bounds)*/;
				/*Error near IL_0008: Unknown opcode: 0xB2*/;
			});
			return;
		}
		PFNNHMHAEMI = BPNAMLNEDMJ.AKPBPMDOOCA;
		PFNNHMHAEMI.Sort((JMPDKMGJHGP a, JMPDKMGJHGP b) =>
		{
			//IL_0004: Invalid comparison between I4 and Unknown
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (checked((byte)/*Error near IL_0003: Stack underflow*/) != (int)/*Error near IL_0003: ldloc 1 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_0007: Stack underflow*// /*Error near IL_0007: Stack underflow*/;
			/*Error near IL_0007: ldloc 0 (out-of-bounds)*/;
			/*Error near IL_0008: Unknown opcode: 0xB2*/;
		});
	}

	public List<EOICOPLMKAL> OFLFEDHHMJO(List<EOICOPLMKAL> HPGJEDJCMNM)
	{
		HACFLICJODJ = NCLIIFJBPNP.Level;
		HPGJEDJCMNM = (from o in HPGJEDJCMNM
			orderby o.JJDBINEHHEK descending, o.IHEAEIAIEAK descending
			select o).ThenByDescending((Func<EOICOPLMKAL, int>)((EOICOPLMKAL o) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xFF*/;
		})).ThenByDescending((Func<EOICOPLMKAL, long>)((EOICOPLMKAL o) =>
		{
			//IL_0004: Expected Obj, but got I4
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0003: Read out of bounds.*/;
		})).ToList();
		return HPGJEDJCMNM;
	}

	public long GKJGNGPLENI(uint ALILHFIFOGH)
	{
		if (HBDOINPGDIF == null || !HBDOINPGDIF.TryGetValue(ALILHFIFOGH, out var value))
		{
			return 0L;
		}
		return value.IJKEAFKNBND;
	}

	public string FLNKCJCIMMO(uint JDALNHMGLMJ)
	{
		AGGEMAPOHCO dataById = LKPKEOCIFAI.OJCNIEEJMPM.GetDataById(JDALNHMGLMJ);
		HNOIJIAPLAD dataById2 = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(dataById.AKLDKDNDKIP);
		int num = (int)HOMJKCMHFCE.NOILIBKKKNN(LKPKEOCIFAI.EKAILJAPOFG.GetDataById(dataById2.DABMILPHGHA).CJMNKOPNMGO)[0];
		KIGIFPPMDJM kIGIFPPMDJM = HOMJKCMHFCE.BCAMEMFLENF(num, FHJLLIHHFIA: true);
		if (kIGIFPPMDJM != null)
		{
			return kIGIFPPMDJM.LOFOELMBDBM.EFBNCCHMFCE;
		}
		MODJOHAABAE dataById3 = LKPKEOCIFAI.LMLIPPNFPAE.GetDataById(num);
		if (dataById3 != null)
		{
			return dataById3.LOFOELMBDBM.EFBNCCHMFCE;
		}
		return string.Empty;
	}

	public void GFDJMJIKCGN(List<uint> BNENPDMBOHH)
	{
		if (IFMEAAIHADB.Count == 0)
		{
			ANBCCJIELNF();
		}
		IFMEAAIHADB.AddRange(BNENPDMBOHH);
	}

	public bool NGMNBEFJDHC()
	{
		if (!MOJAIEEDIFL())
		{
			return false;
		}
		if (EFBEMALADAI.JJHHJGMNHOG(CLNLEADAPPM))
		{
			return false;
		}
		return true;
	}

	private void COEKHINENHB(EPKCGCIPJCE BPNAMLNEDMJ)
	{
		for (int i = 0; i < BPNAMLNEDMJ.FNBBNBMIJLN.Count; i++)
		{
			JHGHDCBOGME dataById = LKPKEOCIFAI.DBDEMPBCFAM.GetDataById(BPNAMLNEDMJ.FNBBNBMIJLN[i]);
			if (dataById != null)
			{
				DOHAABGHFML(dataById.GEGHENLENEF).Add(BPNAMLNEDMJ.FNBBNBMIJLN[i]);
			}
		}
		OPLCAHFGOPJ();
	}

	private void PFHDFBCBEDJ()
	{
		string text = PGCDLFJOLEL.IEHPKLPNECJ(JOKGPCBOHOC(), "");
		if (MFOJJCADFLK.FNGCCMMKDEK(text))
		{
			return;
		}
		string[] array = text.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			if (uint.TryParse(array[i], out var result))
			{
				IFMEAAIHADB.Add(result);
			}
		}
	}

	public void CDBIDOCEJLI(bool NKGGHPAMPLD, uint HCHMNKLCKFH = 0u, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		PPLBEOEFMMG pPLBEOEFMMG = new PPLBEOEFMMG();
		pPLBEOEFMMG.LMCKFHOGJDO = NPNLLFBIADA();
		pPLBEOEFMMG.COLCLFFJDDI = NKGGHPAMPLD;
		pPLBEOEFMMG.IFAGJBMDIEC = HCHMNKLCKFH;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(pPLBEOEFMMG, JJKNCOLEFOO);
	}

	public uint KOILCBCCHLF(uint NLNIODAMACF)
	{
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.BPJELIONLHO.GetDataById(NLNIODAMACF)?.BJHIGAPDGBP;
		uint val = 0u;
		if (repeatedField != null)
		{
			for (int i = 0; i < repeatedField.Count; i++)
			{
				INCHONNIDCI dataById = LKPKEOCIFAI.KJICDPDCKND.GetDataById(repeatedField[i]);
				val = Math.Max(val, dataById.PLBJLNMMDCI);
			}
		}
		return 0u;
	}

	private void OFHELNAMKMA()
	{
		if (GJHGNHCEPLH.Count > 0)
		{
			List<uint> list = GJHGNHCEPLH.ToList();
			list.Sort();
			PGCDLFJOLEL.IAJOODHADFC(AAIHIOKPOJC(), string.Join(",", list));
		}
		if (IFMEAAIHADB.Count > 0)
		{
			List<uint> list2 = IFMEAAIHADB.ToList();
			list2.Sort();
			PGCDLFJOLEL.IAJOODHADFC(JOKGPCBOHOC(), string.Join(",", list2));
		}
	}

	public List<uint> EBPADDEMICJ(uint EEIHBPMCIGP, uint ALILHFIFOGH = 0u)
	{
		if (ALILHFIFOGH == 0)
		{
			ALILHFIFOGH = IOANCMCDCJG();
		}
		MGJFKCGNEBJ dataById = LKPKEOCIFAI.NONLAAPKMGM.GetDataById(EEIHBPMCIGP);
		if (dataById == null)
		{
			return new List<uint>();
		}
		try
		{
			if (dataById.CFCAMLPFFJL == ALILHFIFOGH)
			{
				return dataById.NCJHKNKJBHM.ToList();
			}
			if (dataById.AOGDNDDDPNH == ALILHFIFOGH)
			{
				return dataById.BANHFBBHMNO.ToList();
			}
			if (dataById.BFLHKFNMEIK == ALILHFIFOGH)
			{
				return dataById.GHOBLLJJPPA.ToList();
			}
		}
		catch (Exception message)
		{
			LoggerHelper.Error(message);
		}
		return new List<uint>();
	}

	private void ACHHFDAGJDF(ABPJJBOJNAI IHIJNGMLPPK)
	{
		CKHFCFBCHKF = IHIJNGMLPPK.LBBACHGDOPE;
		PAPACIDHEFD = IHIJNGMLPPK.FNBBNBMIJLN;
		PBPEDCOJOOP = IHIJNGMLPPK.BDLEMAPGPGG ?? new GJKGCALKGAH();
		GJHNLCKPHMP = IHIJNGMLPPK.OFBCHIDLLEI;
		Singleton<EDKIFPKEJCF>.Instance.CHBLHFDLFMF("Main/Activity/Activity_GuildWar/Root/WorldQuest");
		Singleton<EDKIFPKEJCF>.Instance.CHBLHFDLFMF("Main/Activity/Activity_GuildWar/Root/GuildQuest");
	}

	public uint NPNLLFBIADA()
	{
		return EINIAHKENKF;
	}

	public uint ANMCFEBLHHD(uint EEIHBPMCIGP)
	{
		uint key = OHDDEBPMJCB(EEIHBPMCIGP);
		JMJGGOLOMNP.TryGetValue(key, out var value);
		return value;
	}

	public uint KNENEGNKHEB(uint ALILHFIFOGH, List<(uint, string)> PECHCGIGDGI = null)
	{
		uint gOLBJICPKEE = MPCJLPPIEDK(ALILHFIFOGH);
		KCLHJMIBIGJ dataById = LKPKEOCIFAI.NCJNKAMDEOH.GetDataById(ALILHFIFOGH);
		if (dataById == null)
		{
			return 0u;
		}
		return NHJNLNNLINM(gOLBJICPKEE, dataById.IFPHLBGDADC, PECHCGIGDGI);
	}

	private void DNIIMHDBHCG(uint GHLLJMMKGED, HashSet<uint> JMPAMAHIFAE)
	{
		JMPAMAHIFAE.Clear();
		uint num = 1u;
		uint num2 = GHLLJMMKGED;
		while (num2 != 0)
		{
			if ((num2 & 1) != 0)
			{
				JMPAMAHIFAE.Add(num);
			}
			num2 >>= 1;
			num++;
		}
	}

	public void JBJENNKJEJB(List<uint> CJNGNFKPNBF, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		MJALGIAPKFF mJALGIAPKFF = new MJALGIAPKFF();
		mJALGIAPKFF.LMCKFHOGJDO = NPNLLFBIADA();
		mJALGIAPKFF.FNBBNBMIJLN.AddRange(CJNGNFKPNBF);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(mJALGIAPKFF, JJKNCOLEFOO);
	}

	public void FFHIJNEMJBF(OGINJDPJKKG IHIJNGMLPPK)
	{
		FIOJJJKAFON = IHIJNGMLPPK.PHNLLEAGIDP;
	}

	public void BENHDCINFNA()
	{
		DNAPCAPOKOM.Clear();
		KIMCNAMBACH.Clear();
		NMPGPBLOCMJ.Clear();
	}

	public List<uint> OAPOALMCGGM()
	{
		List<uint> list = new List<uint>();
		ALKDEBFOGJD aLKDEBFOGJD = Singleton<DJPFBGFCPHG>.Instance.FNPFEPLPGJC();
		CBKAPIIHNKG dataById = LKPKEOCIFAI.GMAHKDHHPPO.GetDataById(aLKDEBFOGJD.OEHOAGIEBKF);
		if (dataById != null)
		{
			foreach (uint item in dataById.BJHIGAPDGBP)
			{
				GGCJNLGIJMO dataById2 = LKPKEOCIFAI.MPGNODMMEAI.GetDataById(item);
				if ((dataById2.BJIPADJCAAE == 2 || dataById2.BJIPADJCAAE == 4) && DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= dataById2.ACFFDNHHDGH)
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	public override void COOBIHKCEOJ(uint BBADBPKMNDA)
	{
		base.COOBIHKCEOJ(BBADBPKMNDA);
		CBLHNAADKHA.EFBHLHBPBPG(BBADBPKMNDA);
	}

	public List<uint> HONPMFFAFMD()
	{
		List<uint> list = new List<uint>();
		foreach (uint item in NELMELHODHJ())
		{
			list.AddRange(EBPADDEMICJ(item));
		}
		return list;
	}

	public void LGDLOAJHIKB(uint EBCPIOGLCMP, uint JIIPEPEMJPO, RepeatedField<uint> JMPAMAHIFAE, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		MIONEMGJKME mIONEMGJKME = new MIONEMGJKME();
		mIONEMGJKME.LMCKFHOGJDO = NPNLLFBIADA();
		mIONEMGJKME.MJCJGJMKAGE = EBCPIOGLCMP;
		mIONEMGJKME.BJJDGJBHGNC = JIIPEPEMJPO;
		mIONEMGJKME.FNBBNBMIJLN.AddRange(JMPAMAHIFAE);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(mIONEMGJKME, JJKNCOLEFOO);
	}

	public uint NOOCNNCFMMA(uint JJDBINEHHEK, uint NLNIODAMACF)
	{
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.BPJELIONLHO.GetDataById(NLNIODAMACF)?.BJHIGAPDGBP;
		if (repeatedField != null)
		{
			for (int i = 0; i < repeatedField.Count; i++)
			{
				INCHONNIDCI dataById = LKPKEOCIFAI.KJICDPDCKND.GetDataById(repeatedField[i]);
				if (dataById.JJDBINEHHEK == JJDBINEHHEK)
				{
					return dataById.BJHIGAPDGBP;
				}
			}
		}
		return 0u;
	}

	public List<uint> GPEEILBNGFE(uint AMBEGJFIDFJ)
	{
		List<uint> list = new List<uint> { MGNFANHMHDK(AMBEGJFIDFJ) };
		ALKDEBFOGJD aLKDEBFOGJD = Singleton<DJPFBGFCPHG>.Instance.FNPFEPLPGJC();
		KGBCADOKHHC dataById = LKPKEOCIFAI.BFGHJJKKNJN.GetDataById(aLKDEBFOGJD.MLHOFAHHECA);
		if (dataById != null)
		{
			foreach (uint item in dataById.BJHIGAPDGBP)
			{
				if (item != MGNFANHMHDK(AMBEGJFIDFJ))
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	public bool DHEOFIEDJGI(uint IAGMODFENEJ)
	{
		return LKPKEOCIFAI.DHDIKLKOLNG.GetDataById(IAGMODFENEJ)?.FHPEIBHNCNJ.Any(AAKLBEOLMJD) ?? false;
	}

	public void NFDKIPJMNHB(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		PAMHDAADKMJ pAMHDAADKMJ = new PAMHDAADKMJ();
		pAMHDAADKMJ.LMCKFHOGJDO = NPNLLFBIADA();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(pAMHDAADKMJ, JJKNCOLEFOO);
	}

	public void GIGOEOHEBNK(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		IBABDPDPAOK iBABDPDPAOK = new IBABDPDPAOK();
		iBABDPDPAOK.LMCKFHOGJDO = NPNLLFBIADA();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(iBABDPDPAOK, JJKNCOLEFOO);
	}

	public bool KDOMFABEJCI(uint IPOPMAMCKGL)
	{
		LJKBBEJFMPI dataById = LKPKEOCIFAI.MDKIHBNFKCG.GetDataById(IPOPMAMCKGL);
		if (dataById == null)
		{
			return false;
		}
		if (!HILAABBFJJK.ContainsKey(IPOPMAMCKGL))
		{
			return false;
		}
		if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() < dataById.ACFFDNHHDGH)
		{
			return false;
		}
		if (dataById.PAPJDGEPNMB != 5 && dataById.PAPJDGEPNMB != 4)
		{
			bool flag = false;
			foreach (uint item in dataById.NBLHJDLOIOB)
			{
				if (IDMJNGLGMMN(item))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return false;
			}
		}
		return true;
	}

	private string JOKGPCBOHOC()
	{
		return AAIHIOKPOJC() + "_Parts";
	}

	public List<LIKPMHEOGHO> DPEEOILNLNK(uint PCBGAALPLEI)
	{
		return DINNEJNLALO(PCBGAALPLEI).Where((KeyValuePair<LIKPMHEOGHO, uint> kvp) =>
		{
			KeyValuePair<LIKPMHEOGHO, uint> keyValuePair = kvp;
			return keyValuePair.Value != 0;
		}).Select((KeyValuePair<LIKPMHEOGHO, uint> kvp) =>
		{
			KeyValuePair<LIKPMHEOGHO, uint> keyValuePair = kvp;
			return keyValuePair.Key;
		}).ToList();
	}

	public HCLIOCKFDBN BJDMBGBFMMI(uint EEIHBPMCIGP, uint JIIPEPEMJPO)
	{
		uint num = IOANCMCDCJG();
		List<uint> list = new List<uint>();
		GEHFOOKPGAI dataById = LKPKEOCIFAI.IGCHHLPGDFJ.GetDataById(EEIHBPMCIGP);
		if (dataById != null)
		{
			if (num == dataById.CFCAMLPFFJL)
			{
				list.AddRange(dataById.OEDOCMAMKFP);
			}
			else if (num == dataById.AOGDNDDDPNH)
			{
				list.AddRange(dataById.MGBFPHFKDCM);
			}
			else if (num == dataById.BFLHKFNMEIK)
			{
				list.AddRange(dataById.PBGBGOLGEPL);
			}
		}
		int num2 = list.IndexOf(JIIPEPEMJPO);
		if (num2 >= 0 && ((PBPEDCOJOOP.LMLMGBIGBDM >> num2) & 1) != 0)
		{
			return HCLIOCKFDBN.Finished;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) != JIIPEPEMJPO && ((PBPEDCOJOOP.LMLMGBIGBDM >> i) & 1) != 0)
			{
				return HCLIOCKFDBN.Expired;
			}
		}
		JJPOIMFEJPD dataById2 = LKPKEOCIFAI.CIMBCMFDEHI.GetDataById(JIIPEPEMJPO);
		if (PBPEDCOJOOP.CJBLFEMMNPC.TryGetValue(JIIPEPEMJPO, out var value) && value >= dataById2.IEELGIJIDAL)
		{
			return HCLIOCKFDBN.CanReceive;
		}
		return HCLIOCKFDBN.CanNotReceive;
	}

	private void BFEFAONCDEJ(AHIEDNENPGF IALCNEAMIKK)
	{
		ELOLHFKDDAK.Clear();
		foreach (KeyValuePair<uint, JHDIIKMDBDH> item in IALCNEAMIKK.AJLDGBIEKIH)
		{
			KFKOHHDIAKG dataById = LKPKEOCIFAI.BKEBIMINHNF.GetDataById(item.Key);
			if (dataById != null)
			{
				if (!ELOLHFKDDAK.TryGetValue(dataById.GEGHENLENEF, out var _))
				{
					ELOLHFKDDAK.Add(dataById.GEGHENLENEF, 0u);
				}
				ELOLHFKDDAK.get_Item(dataById.GEGHENLENEF) += item.Value.JJPKBHEEIOK;
			}
		}
		uint num = MHJFJHHOHNJ(AFOCEKCODKG.BossRush);
		if (num != 0)
		{
			ELOLHFKDDAK.set_Item(num, 0u);
			foreach (KeyValuePair<uint, uint> item2 in IALCNEAMIKK.EIDGGLBKLJP)
			{
				ELOLHFKDDAK.get_Item(num) += item2.Value;
			}
		}
		GDMODBHNBAP.Clear();
		for (int i = 0; i < IALCNEAMIKK.FNBBNBMIJLN.Count; i++)
		{
			JHGHDCBOGME dataById2 = LKPKEOCIFAI.DBDEMPBCFAM.GetDataById(IALCNEAMIKK.FNBBNBMIJLN[i]);
			if (dataById2 != null)
			{
				DOHAABGHFML(dataById2.GEGHENLENEF).Add(IALCNEAMIKK.FNBBNBMIJLN[i]);
			}
		}
		OPLCAHFGOPJ();
		LPJGJFPCJOM = IALCNEAMIKK.AJLDGBIEKIH;
	}

	public bool BIJHFFNHIKL(JMECHAHFEJB HMBHIELCLDN, uint JJDBINEHHEK)
	{
		switch (JJDBINEHHEK)
		{
		case 1u:
			if (HMBHIELCLDN.DGGAMPLJNPD == 0)
			{
				return MFOJJCADFLK.FNGCCMMKDEK(HMBHIELCLDN.FDOIOMELPJK);
			}
			return false;
		case 2u:
			if (HMBHIELCLDN.BCGIFDMLMHD == 0)
			{
				return MFOJJCADFLK.FNGCCMMKDEK(HMBHIELCLDN.KNAPPOIOCJC);
			}
			return false;
		case 3u:
			if (HMBHIELCLDN.PJMBNHJDAJN == 0)
			{
				return MFOJJCADFLK.FNGCCMMKDEK(HMBHIELCLDN.BEHIDLJNABC);
			}
			return false;
		case 4u:
			if (HMBHIELCLDN.JBPAPOGIEDA == 0)
			{
				return MFOJJCADFLK.FNGCCMMKDEK(HMBHIELCLDN.EKOOGNGGEKK);
			}
			return false;
		default:
			return true;
		}
	}

	public MGJFKCGNEBJ IOKCCFIKACG()
	{
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		ALKDEBFOGJD aLKDEBFOGJD = FNPFEPLPGJC();
		if (aLKDEBFOGJD == null)
		{
			return null;
		}
		DBOPPKPNFNJ dataById = LKPKEOCIFAI.APACJAODIBE.GetDataById(aLKDEBFOGJD.AFFOCNDMEEG);
		if (dataById == null)
		{
			return null;
		}
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			MGJFKCGNEBJ dataById2 = LKPKEOCIFAI.NONLAAPKMGM.GetDataById(item);
			if (dataById2.ACFFDNHHDGH <= num && num <= dataById2.GINCOJIAGKC)
			{
				return dataById2;
			}
		}
		return null;
	}

	public List<EOICOPLMKAL> FBNBLKOOGPJ(List<EOICOPLMKAL> HPGJEDJCMNM)
	{
		HACFLICJODJ = NCLIIFJBPNP.Rank;
		HPGJEDJCMNM = ((IEnumerable<EOICOPLMKAL>)HPGJEDJCMNM).OrderByDescending((Func<EOICOPLMKAL, int>)((EOICOPLMKAL o) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xFF*/;
		})).ThenByDescending((EOICOPLMKAL o) => o.IHEAEIAIEAK).ThenByDescending((EOICOPLMKAL o) => o.JJDBINEHHEK)
			.ThenByDescending((Func<EOICOPLMKAL, long>)((EOICOPLMKAL o) =>
			{
				//IL_0004: Expected Obj, but got I4
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0003: Read out of bounds.*/;
			}))
			.ToList();
		return HPGJEDJCMNM;
	}

	public void OCFOOFILLPJ()
	{
		PGCDLFJOLEL.JLMFMPLFJFL(OLLNKPHFGLI(), 1);
	}

	public void PMJLFALIJAJ(List<uint> PDDJJPFGMJO = null, List<uint> EKMJMNDJLJF = null, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if ((PDDJJPFGMJO == null || PDDJJPFGMJO.Count == 0) && (EKMJMNDJLJF == null || EKMJMNDJLJF.Count == 0))
		{
			LoggerHelper.Info("[GuildWar] 没有要发送的消息");
			return;
		}
		AJKNBDAGJCJ aJKNBDAGJCJ = new AJKNBDAGJCJ();
		aJKNBDAGJCJ.LMCKFHOGJDO = NPNLLFBIADA();
		if (PDDJJPFGMJO != null)
		{
			foreach (uint item in PDDJJPFGMJO)
			{
				aJKNBDAGJCJ.CONMKNPOAPA.Add(item);
			}
		}
		if (EKMJMNDJLJF != null)
		{
			foreach (uint item2 in EKMJMNDJLJF)
			{
				aJKNBDAGJCJ.JOBBNHLDMJI.Add(item2);
			}
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aJKNBDAGJCJ, JJKNCOLEFOO);
	}

	[CompilerGenerated]
	internal static void JILBBFEHALN(uint IHNEBHMGIBG, ref LHLAMIBAMHH P_1, ref EHLHHOCDAFD P_2)
	{
		LJKBBEJFMPI dataById = LKPKEOCIFAI.MDKIHBNFKCG.GetDataById(IHNEBHMGIBG);
		if (dataById == null)
		{
			return;
		}
		if (dataById.PAPJDGEPNMB == 6)
		{
			foreach (uint item in dataById.OKGKBFHAJIE)
			{
				JILBBFEHALN(item, ref P_1, ref P_2);
			}
			return;
		}
		P_1.graph.NNOGEEDJIGN(IHNEBHMGIBG, P_2.id);
	}

	public uint HFJPOOOHBLK()
	{
		return CLNLEADAPPM;
	}

	public uint MPCJLPPIEDK(uint ALILHFIFOGH)
	{
		if (!JFEPKJJNBMO.TryGetValue(ALILHFIFOGH, out var value))
		{
			return 0u;
		}
		return value;
	}

	public bool CEIHJCPINOI(uint DONIJOKCEHD)
	{
		if (LKPKEOCIFAI.HIDKGKDLDKL.GetDataById(DONIJOKCEHD) == null)
		{
			return false;
		}
		HGGMMFFGIFF dataById = LKPKEOCIFAI.NNLJPMMNFHJ.GetDataById(DONIJOKCEHD);
		if (dataById == null)
		{
			return false;
		}
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			if (BICKGLIAIHA(item) && !INCEDHNOBDP(item))
			{
				return true;
			}
		}
		return false;
	}

	public void BPMNIONDNHL(uint INLLLLLKLDA, uint INBEPFFJIJG, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		if (INLLLLLKLDA < GMDHDIBKINA.MIDAGIDGFDI)
		{
			if (INLLLLLKLDA + INBEPFFJIJG >= GMDHDIBKINA.MIDAGIDGFDI)
			{
				INBEPFFJIJG = (uint)GMDHDIBKINA.MIDAGIDGFDI - INLLLLLKLDA;
			}
			if (INBEPFFJIJG != 0)
			{
				NJJDMCAKCIL nJJDMCAKCIL = new NJJDMCAKCIL();
				nJJDMCAKCIL.LMCKFHOGJDO = NPNLLFBIADA();
				nJJDMCAKCIL.GKAJGGPDEPI = INLLLLLKLDA;
				nJJDMCAKCIL.DLNMMODBIIJ = INBEPFFJIJG;
				GCMCHBAAIPK = Math.Max(INLLLLLKLDA + INBEPFFJIJG + 1, GCMCHBAAIPK);
				Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(nJJDMCAKCIL, JJKNCOLEFOO);
			}
		}
	}

	public List<uint> FLFOJJHDGPO(uint EEIHBPMCIGP)
	{
		List<uint> list = new List<uint>();
		uint num = IOANCMCDCJG();
		List<uint> list2 = new List<uint>();
		GEHFOOKPGAI dataById = LKPKEOCIFAI.IGCHHLPGDFJ.GetDataById(EEIHBPMCIGP);
		if (dataById != null)
		{
			if (num == dataById.CFCAMLPFFJL)
			{
				list2.AddRange(dataById.NCJHKNKJBHM);
			}
			else if (num == dataById.AOGDNDDDPNH)
			{
				list2.AddRange(dataById.BANHFBBHMNO);
			}
			else if (num == dataById.BFLHKFNMEIK)
			{
				list2.AddRange(dataById.GHOBLLJJPPA);
			}
		}
		foreach (uint item in list2)
		{
			if (KPHHKHIKADK(EEIHBPMCIGP, item) == HCLIOCKFDBN.CanReceive)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private void EJDCHDAEJJO()
	{
		GGCJNLGIJMO gGCJNLGIJMO = Singleton<DJPFBGFCPHG>.Instance.EGEGKPAEANK();
		if (gGCJNLGIJMO == null)
		{
			IDIENAMHODL();
			return;
		}
		if (gGCJNLGIJMO.BJIPADJCAAE != 2)
		{
			IDIENAMHODL();
			return;
		}
		IDIENAMHODL();
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		MFFBDCGLDKD(out var CHELPAKEKJD, out var FAANHOOCANF);
		int num2 = DKPKAKAEJLO.EIJPPNMLCKK((int)num, CHELPAKEKJD, FAANHOOCANF);
		long num3 = num2 - num;
		if (num3 >= 0)
		{
			long num4 = num3 / 60;
			if (num4 >= 1)
			{
				long num5 = ((num4 < 10) ? num4 : 10) * 60;
				long oNBMNFLPJHG = num2 - num5;
				KCBGOKIPAJF = Singleton<GIFAMAJJIJH>.Instance.JFAHMKEFADA(oNBMNFLPJHG, PMFJCAOAGDO);
			}
		}
	}

	public bool DMKKLACAHMA()
	{
		return GameSettingConfig.GetInt("GuildWarReverseGunKey") != 0;
	}

	public (int, int, int) CPKAHKFBOGP(uint IPOPMAMCKGL)
	{
		LJKBBEJFMPI dataById = LKPKEOCIFAI.MDKIHBNFKCG.GetDataById(IPOPMAMCKGL);
		if (dataById == null)
		{
			return (0, 0, 0);
		}
		DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(dataById.ACFFDNHHDGH);
		return (dateTime.Year, dateTime.Month, dateTime.Day);
	}

	public void PPFJMCLKGNA(uint AMBEGJFIDFJ)
	{
		PGCDLFJOLEL.JLMFMPLFJFL($"{OIJFLAJCFAN}_{AMBEGJFIDFJ}", 1);
	}

	public void FEEOIALMCND(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		BOEFMDGPBFH bOEFMDGPBFH = new BOEFMDGPBFH();
		bOEFMDGPBFH.LMCKFHOGJDO = NPNLLFBIADA();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(bOEFMDGPBFH, JJKNCOLEFOO);
	}

	public void ADNOGFEMIJE(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		ENIDHFIGIPH eNIDHFIGIPH = new ENIDHFIGIPH();
		eNIDHFIGIPH.LMCKFHOGJDO = NPNLLFBIADA();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(eNIDHFIGIPH, JJKNCOLEFOO);
	}

	public uint JDJOOIFCMLP(List<(uint, string)> PECHCGIGDGI)
	{
		uint num = 0u;
		foreach (var item in PECHCGIGDGI)
		{
			if (item.Item1 == 41)
			{
				num += item.Item2.KBPCOLMMOPB();
			}
		}
		return num;
	}

	public uint BHLFLHBLJFM(uint JJDBINEHHEK, uint NLNIODAMACF)
	{
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.BPJELIONLHO.GetDataById(NLNIODAMACF)?.BJHIGAPDGBP;
		if (repeatedField != null)
		{
			for (int i = 0; i < repeatedField.Count; i++)
			{
				INCHONNIDCI dataById = LKPKEOCIFAI.KJICDPDCKND.GetDataById(repeatedField[i]);
				if (dataById.JJDBINEHHEK == JJDBINEHHEK + 1)
				{
					return dataById.BJHIGAPDGBP;
				}
			}
		}
		return 0u;
	}

	public bool JFDEFIEHNFO(uint PCBGAALPLEI)
	{
		MGJFKCGNEBJ mGJFKCGNEBJ = IOKCCFIKACG();
		if (mGJFKCGNEBJ != null)
		{
			foreach (uint item in EBPADDEMICJ(mGJFKCGNEBJ.IHCHOJFOAAJ))
			{
				JMECHAHFEJB dataById = LKPKEOCIFAI.PBHHAHIGFKH.GetDataById(item);
				if (dataById == null)
				{
					continue;
				}
				string[] array = dataById.AMCINFDGPOO.Split(',');
				List<uint> list = new List<uint>();
				string[] array2 = array;
				for (int i = 0; i < array2.Length; i++)
				{
					uint.TryParse(array2[i], out var result);
					if (result != 0)
					{
						list.Add(result);
					}
				}
				if (list.Contains(PCBGAALPLEI))
				{
					return true;
				}
			}
		}
		PNNLADICLEM pNNLADICLEM = LCKFIFJKEGD();
		if (pNNLADICLEM != null && pNNLADICLEM.PAPJDGEPNMB == 1 && pNNLADICLEM.AMCINFDGPOO.Contains(PCBGAALPLEI))
		{
			return true;
		}
		KFKOHHDIAKG dataById2 = LKPKEOCIFAI.BKEBIMINHNF.GetDataById(PCBGAALPLEI);
		bool flag = dataById2 != null && dataById2.PAPJDGEPNMB == 8;
		if (DMLILHMBKIH() & flag)
		{
			return true;
		}
		return false;
	}

	private void KACBCMIKNFA(CBLJIFLILJP BPNAMLNEDMJ)
	{
		for (int i = 0; i < BPNAMLNEDMJ.FNBBNBMIJLN.Count; i++)
		{
			JHGHDCBOGME dataById = LKPKEOCIFAI.DBDEMPBCFAM.GetDataById(BPNAMLNEDMJ.FNBBNBMIJLN[i]);
			if (dataById != null)
			{
				DOHAABGHFML(dataById.GEGHENLENEF).Add(BPNAMLNEDMJ.FNBBNBMIJLN[i]);
			}
		}
		OPLCAHFGOPJ();
	}

	public string KFAINGNGEIN(MHPDHOEOGKF EPCAPMFKLCA)
	{
		return EPCAPMFKLCA switch
		{
			MHPDHOEOGKF.Force => HOMJKCMHFCE.OEFJKLGKDEC(399347), 
			MHPDHOEOGKF.Character => HOMJKCMHFCE.OEFJKLGKDEC(399348), 
			MHPDHOEOGKF.SupportTeam => HOMJKCMHFCE.OEFJKLGKDEC(399431), 
			MHPDHOEOGKF.Geography => HOMJKCMHFCE.OEFJKLGKDEC(399349), 
			MHPDHOEOGKF.Collection => HOMJKCMHFCE.OEFJKLGKDEC(399350), 
			_ => "", 
		};
	}

	public string JGELNMPEDIB(LIKPMHEOGHO PAPJDGEPNMB)
	{
		return PAPJDGEPNMB switch
		{
			LIKPMHEOGHO.Monster => LKPKEOCIFAI.KBFJJEPNPOD.CAKLLLKJCFK, 
			LIKPMHEOGHO.Collect => LKPKEOCIFAI.KBFJJEPNPOD.FDDIILMBKNK, 
			LIKPMHEOGHO.Exploration => LKPKEOCIFAI.KBFJJEPNPOD.PCBHNBCPOOI, 
			LIKPMHEOGHO.Mapping => LKPKEOCIFAI.KBFJJEPNPOD.LDJNKBJFNAL, 
			_ => "", 
		};
	}

	private void IBEAAKBJNBM(DODENIEKHKH BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ.COLCLFFJDDI)
		{
			GMFHKBFHMOM = BPNAMLNEDMJ.AKPBPMDOOCA;
			GMFHKBFHMOM.Sort((HHMIHELLKCN a, HHMIHELLKCN b) =>
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: starg 69 (out-of-bounds)*/;
				if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_0007: Stack underflow*// /*Error near IL_0007: Stack underflow*/;
				/*Error near IL_0008: Unknown opcode: 0xB2*/;
			});
			KIMCNAMBACH = BPNAMLNEDMJ.MJFDPNPHDCJ;
			KIMCNAMBACH.Sort((NBCLEJGIAPP a, NBCLEJGIAPP b) => a.CFAGEAGKLIM.KBHCBAHHAOO.CompareTo(b.CFAGEAGKLIM.KBHCBAHHAOO));
			return;
		}
		LLINDKNFABI = BPNAMLNEDMJ.AKPBPMDOOCA;
		LLINDKNFABI.Sort((HHMIHELLKCN a, HHMIHELLKCN b) =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: starg 69 (out-of-bounds)*/;
			if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_0007: Stack underflow*// /*Error near IL_0007: Stack underflow*/;
			/*Error near IL_0008: Unknown opcode: 0xB2*/;
		});
		NMPGPBLOCMJ = BPNAMLNEDMJ.MJFDPNPHDCJ;
		NMPGPBLOCMJ.Sort((NBCLEJGIAPP a, NBCLEJGIAPP b) => a.CFAGEAGKLIM.KBHCBAHHAOO.CompareTo(b.CFAGEAGKLIM.KBHCBAHHAOO));
	}

	public List<uint> DLGMBEDOAKK(uint JIIPEPEMJPO)
	{
		List<uint> list = new List<uint>();
		JMECHAHFEJB dataById = LKPKEOCIFAI.PBHHAHIGFKH.GetDataById(JIIPEPEMJPO);
		if (dataById == null)
		{
			return list;
		}
		for (uint num = 1u; num <= 4; num++)
		{
			if (!BIJHFFNHIKL(dataById, num) && !MONPLHCLHEE(JIIPEPEMJPO, num) && GJLBIHJEJAK(JIIPEPEMJPO, num) && KBPCPALIILB(JIIPEPEMJPO))
			{
				list.Add(num);
			}
		}
		return list;
	}

	public string OLLNKPHFGLI()
	{
		return $"Force_Enter_Tip_Popped_Mark_{NPNLLFBIADA()}";
	}

	public void AJNGLCJGFEL(bool NKGGHPAMPLD, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		DNCGONODDMN dNCGONODDMN = new DNCGONODDMN();
		dNCGONODDMN.LMCKFHOGJDO = NPNLLFBIADA();
		dNCGONODDMN.COLCLFFJDDI = NKGGHPAMPLD;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dNCGONODDMN, JJKNCOLEFOO);
	}

	public uint OOEBCAOKHLM(uint MGGLMBMIOLE, uint NLNIODAMACF)
	{
		KCLHJMIBIGJ dataById = LKPKEOCIFAI.NCJNKAMDEOH.GetDataById(NLNIODAMACF);
		if (dataById == null)
		{
			return 0u;
		}
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.EDGGLLGJMLH.GetDataById(dataById.IFPHLBGDADC)?.BJHIGAPDGBP;
		if (repeatedField != null)
		{
			List<uint> list = ((IEnumerable<uint>)repeatedField).OrderBy((Func<uint, uint>)((uint o) =>
			{
				_ = 5;
				/*Error near IL_0001: Not a type handle*/;
			})).ToList();
			uint num = 0u;
			for (int num2 = 0; num2 < list.Count; num2++)
			{
				EKGHIEDEMBA dataById2 = LKPKEOCIFAI.GDLHHABMMDM.GetDataById(list.get_Item(num2));
				if (!dataById2.OPPEMAANBJG)
				{
					if (dataById2.JJDBINEHHEK < MGGLMBMIOLE)
					{
						num += dataById2.GOLBJICPKEE;
					}
				}
				else
				{
					for (uint num3 = dataById2.JJDBINEHHEK; num3 < MGGLMBMIOLE; num3++)
					{
						num += dataById2.GOLBJICPKEE;
					}
				}
			}
			return num;
		}
		return 0u;
	}

	public bool NKJAMLPNIJL(uint JIIPEPEMJPO)
	{
		PNNLADICLEM dataById = LKPKEOCIFAI.NHNOFHMEPIK.GetDataById(JIIPEPEMJPO);
		if (dataById == null)
		{
			return false;
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		return dataById.ACFFDNHHDGH <= num;
	}

	public NDPEGOMGDOJ PIOFPBFGDNH(uint OEFOFOENJAE)
	{
		if (HPMAKLFBBBB.TryGetValue(OEFOFOENJAE, out var value))
		{
			return value;
		}
		return null;
	}

	public bool HKADLFNIFGF(uint OAENJCJJELG)
	{
		if (FIOJJJKAFON.TryGetValue(OAENJCJJELG, out var value))
		{
			return value.NEJLHJBCNNK.Count > 0;
		}
		return false;
	}

	public void HNJNHIHNENH(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		HHEDAPAEJHP(NPNLLFBIADA(), JJKNCOLEFOO);
	}

	private int KNGHBGBDHCF(MFIGHDBBMCJ CBJNHMPKKCN = null)
	{
		if (!IOLCMMJJNBC())
		{
			return 0;
		}
		GGCJNLGIJMO gGCJNLGIJMO = EGEGKPAEANK();
		if (gGCJNLGIJMO == null || gGCJNLGIJMO.BJIPADJCAAE == 1)
		{
			return 0;
		}
		if (!IKEFAGEKPMH())
		{
			return 0;
		}
		ALKDEBFOGJD aLKDEBFOGJD = FNPFEPLPGJC();
		if (aLKDEBFOGJD == null)
		{
			return 0;
		}
		PBADHGPIJBE dataById = LKPKEOCIFAI.IJGNJIGFOIB.GetDataById(aLKDEBFOGJD.ABMCOOHGEAA);
		if (dataById == null)
		{
			return 0;
		}
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			HGGMMFFGIFF dataById2 = LKPKEOCIFAI.NNLJPMMNFHJ.GetDataById(item);
			if (dataById2 == null)
			{
				continue;
			}
			foreach (uint item2 in dataById2.BJHIGAPDGBP)
			{
				if (BICKGLIAIHA(item2) && !INCEDHNOBDP(item2))
				{
					return 1;
				}
			}
		}
		return 0;
	}

	public List<uint> NELMELHODHJ()
	{
		List<uint> list = new List<uint>();
		ALKDEBFOGJD aLKDEBFOGJD = FNPFEPLPGJC();
		if (aLKDEBFOGJD == null)
		{
			return list;
		}
		DBOPPKPNFNJ dataById = LKPKEOCIFAI.APACJAODIBE.GetDataById(aLKDEBFOGJD.AFFOCNDMEEG);
		if (dataById == null || dataById.BJHIGAPDGBP.Count == 0)
		{
			return list;
		}
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			if (JBOFPACNNKH(item))
			{
				list.Add(item);
			}
		}
		list.Sort();
		return list;
	}

	public void HBEGHIGDLHN(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		AHCNNDHHFOL dKMPBDOFJNA = new AHCNNDHHFOL();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public uint POLLIOIBDEG(uint PDFAFCMDPPF)
	{
		if (EHKHMHCBPHP.TryGetValue(PDFAFCMDPPF, out var value))
		{
			return value;
		}
		return 0u;
	}

	public void DMBJPNOJPLA(NNMDHBIAGCB IHIJNGMLPPK)
	{
		IGCFLMEGHLB = true;
		CLNLEADAPPM = IHIJNGMLPPK.CKLBPDAHMPO?.GNFCOGGNDKE?.IFAGJBMDIEC ?? 0;
	}

	public uint GDINLDAMLEA()
	{
		ALKDEBFOGJD aLKDEBFOGJD = FNPFEPLPGJC();
		if (aLKDEBFOGJD == null)
		{
			return 0u;
		}
		DKMAGOGOAMK dataById = LKPKEOCIFAI.FDNEFCHFOGD.GetDataById(aLKDEBFOGJD.ECEBHMECOGM);
		if (dataById == null)
		{
			return 0u;
		}
		GGCJNLGIJMO gGCJNLGIJMO = EGEGKPAEANK();
		if (gGCJNLGIJMO == null)
		{
			return 0u;
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		uint num2 = 0u;
		uint num3 = 0u;
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			LJKBBEJFMPI dataById2 = LKPKEOCIFAI.MDKIHBNFKCG.GetDataById(item);
			if (dataById2.PAPJDGEPNMB == 6)
			{
				if (HKEIGCDHIGB(dataById2.IHCHOJFOAAJ) == gGCJNLGIJMO.IHCHOJFOAAJ)
				{
					return item;
				}
				if (num >= dataById2.ACFFDNHHDGH)
				{
					num2 = Math.Max(num2, item);
				}
				if (num3 == 0 || num3 > item)
				{
					num3 = item;
				}
			}
		}
		if (num2 != 0)
		{
			return num2;
		}
		return num3;
	}

	public bool HGKOPOOBHOK(uint NDJODELPCEN)
	{
		return NDJODELPCEN == 2;
	}

	public bool DLFOJKDNJNL(uint DPKPBBLKPHN, uint GMHMHHBFNOP)
	{
		string text = DKPKAKAEJLO.ODOGCFLNIEM(DPKPBBLKPHN).ToString("yyyy/MM/dd");
		string value = DKPKAKAEJLO.ODOGCFLNIEM(GMHMHHBFNOP).ToString("yyyy/MM/dd");
		return text.Equals(value);
	}

	public HCLIOCKFDBN NPOIBMJBAJG(uint ALILHFIFOGH, uint AMBEGJFIDFJ, int DAPLHMPBLLP)
	{
		if (PAPACIDHEFD.TryGetValue(AMBEGJFIDFJ, out var value))
		{
			value >>= DAPLHMPBLLP;
			if ((value & 1) != 0)
			{
				return HCLIOCKFDBN.Finished;
			}
		}
		PNNLADICLEM pNNLADICLEM = HOOINNPIBLL(ALILHFIFOGH, AMBEGJFIDFJ);
		CEIFHFJPLJE cEIFHFJPLJE = NHNFIGFOCKK(ALILHFIFOGH, AMBEGJFIDFJ);
		if (pNNLADICLEM != null && cEIFHFJPLJE != null)
		{
			switch (DAPLHMPBLLP)
			{
			case 0:
				if (cEIFHFJPLJE.IJKEAFKNBND >= pNNLADICLEM.DGGAMPLJNPD)
				{
					return HCLIOCKFDBN.CanReceive;
				}
				break;
			case 1:
				if (cEIFHFJPLJE.IJKEAFKNBND >= pNNLADICLEM.BCGIFDMLMHD)
				{
					return HCLIOCKFDBN.CanReceive;
				}
				break;
			case 2:
				if (cEIFHFJPLJE.IJKEAFKNBND >= pNNLADICLEM.PJMBNHJDAJN)
				{
					return HCLIOCKFDBN.CanReceive;
				}
				break;
			case 3:
				if (cEIFHFJPLJE.IJKEAFKNBND >= pNNLADICLEM.JBPAPOGIEDA)
				{
					return HCLIOCKFDBN.CanReceive;
				}
				break;
			case 4:
				if (cEIFHFJPLJE.IJKEAFKNBND >= pNNLADICLEM.BBPJBHIFJMJ)
				{
					return HCLIOCKFDBN.CanReceive;
				}
				break;
			}
		}
		return HCLIOCKFDBN.CanNotReceive;
	}

	private void PFBJLAJGKKN()
	{
		JPJDDMMECMI.Clear();
		foreach (KeyValuePair<uint, NDPEGOMGDOJ> item in BMIIHMFMMMA)
		{
			FEJHIIBMOMM dataById = LKPKEOCIFAI.MJKMPFOLMJK.GetDataById(item.Key);
			if (dataById != null)
			{
				MJMIEDOKJHC.BDMDDAMHBJC(dataById.AOILIMPLLND, dataById.INHLPHAONLI, JPJDDMMECMI);
				for (int i = 0; i < (int)(item.Value.DLNMMODBIIJ - 1); i++)
				{
					MJMIEDOKJHC.BDMDDAMHBJC(dataById.FDMPMFOFMDN, dataById.MGJMAGEPKHG, JPJDDMMECMI);
				}
			}
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		for (int j = 0; j < BJAMLOIFLBD.Count; j++)
		{
			if (BJAMLOIFLBD[j].JJPKPKAPMCI >= num)
			{
				ANADPOOBMNK dataById2 = LKPKEOCIFAI.GLALCDMKPFL.GetDataById(BJAMLOIFLBD[j].MCECGOJNAPA);
				if (dataById2 != null)
				{
					MJMIEDOKJHC.BDMDDAMHBJC(dataById2.OEHBJHOIKDN, dataById2.AAIHONDHEGA, JPJDDMMECMI);
				}
			}
		}
		KCLHJMIBIGJ dataById3 = LKPKEOCIFAI.NCJNKAMDEOH.GetDataById(MGHAHEAOMCA);
		if (dataById3 == null)
		{
			return;
		}
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.EDGGLLGJMLH.GetDataById(dataById3.IFPHLBGDADC)?.BJHIGAPDGBP;
		if (repeatedField == null)
		{
			return;
		}
		List<uint> list = ((IEnumerable<uint>)repeatedField).OrderBy((Func<uint, uint>)((uint o) =>
		{
			_ = 5;
			/*Error near IL_0001: Not a type handle*/;
		})).ToList();
		uint num2 = EDJOGLDMKIF;
		for (int num3 = 0; num3 < list.Count; num3++)
		{
			EKGHIEDEMBA dataById4 = LKPKEOCIFAI.GDLHHABMMDM.GetDataById(list.get_Item(num3));
			if (dataById4 != null && dataById4.JJDBINEHHEK <= num2)
			{
				MJMIEDOKJHC.BDMDDAMHBJC(dataById4.OEHBJHOIKDN, dataById4.OHONBAIHFMB, JPJDDMMECMI);
			}
		}
		if (num2 <= list.Count)
		{
			return;
		}
		EKGHIEDEMBA dataById5 = LKPKEOCIFAI.GDLHHABMMDM.GetDataById(list.get_Item(list.Count - 1));
		if (dataById5 != null)
		{
			for (int num4 = 0; num4 < num2 - list.Count; num4++)
			{
				MJMIEDOKJHC.BDMDDAMHBJC(dataById5.OEHBJHOIKDN, dataById5.OHONBAIHFMB, JPJDDMMECMI);
			}
		}
	}

	public GEHFOOKPGAI LFLJDDMIPHP()
	{
		ALKDEBFOGJD aLKDEBFOGJD = FNPFEPLPGJC();
		DJAAONLEBBN dataById = LKPKEOCIFAI.IJAMNBNGDPO.GetDataById(aLKDEBFOGJD.CACCFECKLMD);
		if (dataById != null)
		{
			uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			foreach (uint item in dataById.BJHIGAPDGBP)
			{
				GEHFOOKPGAI dataById2 = LKPKEOCIFAI.IGCHHLPGDFJ.GetDataById(item);
				if (num > dataById2.ACFFDNHHDGH && num < dataById2.GINCOJIAGKC)
				{
					return dataById2;
				}
			}
		}
		return null;
	}

	public int OGGPADKHGID(uint PCBGAALPLEI)
	{
		int num = 0;
		foreach (NBCLEJGIAPP item in MJFDPNPHDCJ)
		{
			if (item.CFAGEAGKLIM.IFAGJBMDIEC == PCBGAALPLEI && item.CFAGEAGKLIM.FHPOAECCNLK)
			{
				num++;
			}
		}
		return num;
	}

	public IPJEBGDPLAL BHKGEMNOOKI()
	{
		if ((EGEGKPAEANK()?.BJIPADJCAAE ?? 0) != 2)
		{
			return IPJEBGDPLAL.GuildwarBossrushStage;
		}
		return IPJEBGDPLAL.GuildwarSearchStage;
	}

	public GLFENGBPAEA MHKCBBMCFLA(EILEBCMJJEJ ICFEHNCEDPC, uint GLMHFKJLMDP, bool FHHABALNDJD = false)
	{
		Dictionary<EILEBCMJJEJ, List<BFDOCKHJAJG>> dictionary = AFOBMMFFKDG();
		GLFENGBPAEA gLFENGBPAEA = new GLFENGBPAEA();
		if (dictionary.TryGetValue(ICFEHNCEDPC, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				if (value.get_Item(i).FAFOCFANPHH)
				{
					gLFENGBPAEA.KOHENAGFNJB += value.get_Item(i).KOHENAGFNJB;
					gLFENGBPAEA.DPGBJOENADJ += value.get_Item(i).DPGBJOENADJ;
					continue;
				}
				PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP);
				if (value.get_Item(i).JOEHCBDOCIB == FHHABALNDJD && (value.get_Item(i).BIMCAKCFJMN == dataById.FEEFMPNHIOM || value.get_Item(i).FINHGMBAMBJ == dataById.NLICOIEBJDC))
				{
					gLFENGBPAEA.KOHENAGFNJB += value.get_Item(i).KOHENAGFNJB;
					gLFENGBPAEA.DPGBJOENADJ += value.get_Item(i).DPGBJOENADJ;
				}
			}
		}
		return gLFENGBPAEA;
	}

	public uint MGNFANHMHDK(uint AMBEGJFIDFJ)
	{
		if (FIOJJJKAFON != null && FIOJJJKAFON.TryGetValue(NPNLLFBIADA(), out var value) && value != null && value.NEJLHJBCNNK.TryGetValue(AMBEGJFIDFJ, out var value2) && value2 != 0)
		{
			return value2;
		}
		if (!IKEFAGEKPMH())
		{
			return FPHFDAOIECL;
		}
		return JFKBNAJGFMN;
	}

	public bool JEMKAAANCJC(uint DDHMLAPKBMJ)
	{
		if (DDHMLAPKBMJ != 1 && DDHMLAPKBMJ != 2 && DDHMLAPKBMJ != 5)
		{
			return DDHMLAPKBMJ == 4;
		}
		return true;
	}

	public bool EBLDMJEJDJE(uint JIIPEPEMJPO)
	{
		return true;
	}

	public uint OFJPHPJPFCF()
	{
		return FNPFEPLPGJC()?.CGPCNEJMHPD ?? 0;
	}

	public void CCLKNKIEJLJ()
	{
		EINIAHKENKF = 0u;
		MAHOCGJIBAE = 0u;
		FPHFDAOIECL = 0u;
		JFKBNAJGFMN = 0u;
		JFEPKJJNBMO = null;
		BMIIHMFMMMA = null;
		DBLAJHHIEOM = null;
		IDIENAMHODL();
		BMDNMBGINNA = false;
	}
}
