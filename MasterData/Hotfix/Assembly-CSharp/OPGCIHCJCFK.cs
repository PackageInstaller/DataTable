using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;

public class OPGCIHCJCFK : Singleton<OPGCIHCJCFK>
{
	[CompilerGenerated]
	private sealed class MKMDJMKHLFN
	{
		public MKMCNLGKGJO battlePlan;

		public OPGCIHCJCFK _003C_003E4__this;

		internal void DFJEAJCHHKO(int errorCodeNo)
		{
			if (errorCodeNo == -1000001)
			{
				battlePlan = Singleton<KILGDGPEMBF>.Instance.AHJKCLKLJCJ(EAOCDGOHLLM.PlanFunctionBattlepass1);
				if (battlePlan != null)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(41915u, _003C_003E4__this);
				}
			}
		}

		public MKMDJMKHLFN()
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

	private EIMLCDNCGCF AHFJFIGMGNN;

	public string KHGGJJIGLBB = "BPTask";

	public const string HBAGDKOOKBN = "BPRefreshTime";

	public List<ulong> JEAEPKGOJNP = new List<ulong>();

	public bool FKDCICCNLKE;

	public bool OCAFLBFPDHJ;

	private long ELMDJJHBADK;

	private List<HAJINIBNOLG> ANGGDABIGGP = new List<HAJINIBNOLG>();

	private List<HAJINIBNOLG> JILDNOILHKC = new List<HAJINIBNOLG>();

	private List<HAJINIBNOLG> ICPINGFBEKD = new List<HAJINIBNOLG>();

	private uint JCLNMKAKLOJ;

	private int HDKBBGMMAJJ;

	private int GKIPKGFALJP;

	private List<ulong> EIDLFBEODFP = new List<ulong>();

	public RepeatedField<uint> FLBAIDNNLKK;

	public MapField<uint, bool> MKFOHBBDMIH;

	public RepeatedField<uint> PJNENGCPIBO = new RepeatedField<uint>();

	public RepeatedField<uint> CEOPIDMFMIP = new RepeatedField<uint>();

	public RepeatedField<uint> KDIGABLBJDN = new RepeatedField<uint>();

	public RepeatedField<uint> JHPFIMANMGI = new RepeatedField<uint>();

	public RepeatedField<uint> NPHCNJALDOI = new RepeatedField<uint>();

	public RepeatedField<PLAHKNKKOLD> EIHMJOHGBEC = new RepeatedField<PLAHKNKKOLD>();

	public RepeatedField<GBFLNFOBJED> MAPJBBHDHKL = new RepeatedField<GBFLNFOBJED>();

	public int JEFDJCFGLPM = -1;

	public int NGCPGDBBLPG = -1;

	private bool BFJBINFICPJ;

	public uint BNAJPBCBOFP;

	public int DFDEBEMANIM;

	public long PKMGFHIGOMJ => ELMDJJHBADK;

	public bool CPFDFBDLDFF => AHFJFIGMGNN != null;

	public uint KLKFILKBPDC
	{
		get
		{
			if (AHFJFIGMGNN == null)
			{
				return 0u;
			}
			return AHFJFIGMGNN.LPMEMDJCHND;
		}
	}

	public int IKPADEMPFIM => MAPJBBHDHKL.Length;

	public uint BBMHAJNMJMA => AHFJFIGMGNN.LDGIGHCJCIM;

	public uint NAOHOCOFNIP
	{
		get
		{
			if (JEFDJCFGLPM == -1)
			{
				return AHFJFIGMGNN.LDGIGHCJCIM;
			}
			return (uint)JEFDJCFGLPM;
		}
		set
		{
			JEFDJCFGLPM = (int)value;
		}
	}

	public int LLFCBMABAKH
	{
		get
		{
			if (NGCPGDBBLPG == -1)
			{
				return IAJPMJFHICB;
			}
			return NGCPGDBBLPG;
		}
		set
		{
			NGCPGDBBLPG = value;
		}
	}

	public INCOCGJCMFI OCJNIGJJBJF
	{
		get
		{
			if (AHFJFIGMGNN == null)
			{
				return INCOCGJCMFI.None;
			}
			return AHFJFIGMGNN.OFCHBADIANN;
		}
		set
		{
			if (AHFJFIGMGNN != null)
			{
				AHFJFIGMGNN.OFCHBADIANN = value;
			}
		}
	}

	public MapField<uint, uint> NLDIEBOKMDP => AHFJFIGMGNN.NLDIEBOKMDP;

	public int IAJPMJFHICB => AHFJFIGMGNN.NLDIEBOKMDP.Count;

	public bool NOIDDLAGKFM
	{
		get
		{
			if (MBIOLPEPLBM == null)
			{
				return false;
			}
			return Singleton<OPGCIHCJCFK>.Instance.IEEBNAPNGMO(BPLAIKECKJD: false, MBIOLPEPLBM.BNMOFKOHMOO);
		}
		set
		{
			BFJBINFICPJ = value;
		}
	}

	public int FELMJGBFOOG => PJNENGCPIBO.Count;

	public int JMDCIBDKCCJ => CEOPIDMFMIP.Count + KBDGIJGFNHL;

	public int KBDGIJGFNHL => EIHMJOHGBEC.Count;

	public int ODMDBDIBCJH => MAPJBBHDHKL.Count;

	public int PCFJKCFCCKO
	{
		get
		{
			return HDKBBGMMAJJ;
		}
		set
		{
			HDKBBGMMAJJ = value;
		}
	}

	public int NFLKEFIOIKA
	{
		get
		{
			return GKIPKGFALJP;
		}
		set
		{
			GKIPKGFALJP = value;
		}
	}

	public bool CEACAKHIHKN
	{
		get
		{
			if (BNAJPBCBOFP == 0)
			{
				if (MBIOLPEPLBM != null && IAJPMJFHICB >= MBIOLPEPLBM.BNMOFKOHMOO)
				{
					return BBMHAJNMJMA / MBIOLPEPLBM.PGKGOLIALCN >= 1;
				}
				return false;
			}
			return true;
		}
	}

	public AMONOMMLEJI MBIOLPEPLBM
	{
		get
		{
			if (KLKFILKBPDC == 0)
			{
				return null;
			}
			return LKPKEOCIFAI.GNFDBMFHKGC.GetDataById(KLKFILKBPDC);
		}
	}

	public void HIONFFBFJFE(HAJINIBNOLG CALAGKJPPDG)
	{
		ANGGDABIGGP.Remove(CALAGKJPPDG);
		foreach (GBFLNFOBJED item in MAPJBBHDHKL)
		{
			if (item.OAMJEAIBFKL.NCJEBBJBGDG == CALAGKJPPDG.NCJEBBJBGDG)
			{
				MAPJBBHDHKL.Remove(item);
				break;
			}
		}
	}

	public int JBHBOBPKLGJ()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public float MFFAEPKEHON(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP PAPJDGEPNMB, uint HDBFGMFFHOE)
	{
		//IL_0002: Expected I8, but got I4
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		((long[])/*Error near IL_0002: Stack underflow*/)[/*Error near IL_0002: Stack underflow*/] = 5L;
		if (/*Error near IL_0007: Stack underflow*/ == /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0008: Stack underflow*/* /*Error near IL_0008: Stack underflow*/;
		/*Error near IL_0008: Invalid calli metadata token*/;
	}

	public KOBCEEDIILF JPMCGOIBOKE()
	{
		if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Read out of bounds.*/;
	}

	public void OIAAFJGKNEH(GGOAHOIEKCA FJIJPJEHALB)
	{
		OCJNIGJJBJF = INCOCGJCMFI.Base;
	}

	private int KJBFENDINNK(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		return PPEEMJBINLP();
	}

	public void LPGHBBNLIFA()
	{
		AHFJFIGMGNN = new EIMLCDNCGCF();
		AHFJFIGMGNN.OFCHBADIANN = INCOCGJCMFI.None;
		AHFJFIGMGNN.LPMEMDJCHND = 0u;
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MPLFHNKFOIA>(AFKDMDMGOAJ.MsgScGetBattlepassInfoTimeLimit, CMIMNPCHBNE);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<IKFPOGMCGGD>(AFKDMDMGOAJ.MsgScBattlepassTimeLimitAcquire, PJGKMGABHBB);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GGOAHOIEKCA>(AFKDMDMGOAJ.MsgScBattlepassFirstInTimeLimit, OIAAFJGKNEH);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ALENLCKMIHK>(AFKDMDMGOAJ.MsgScGetBattlepassRewardTimeLimit, CBAMDBEKOBH);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MBDLJKAPGJP>(AFKDMDMGOAJ.MsgScBattlepassLvUpTimeLimit, JEIIHFLNHEM);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NGDOJEJLBKE>(AFKDMDMGOAJ.MsgScBattlepassGetExtraRewardTimeLimit, GOODEMGPHNB);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PGCDCGPLPDG>(AFKDMDMGOAJ.MsgScBattlepassStatusChangeTimeLimit, JCDHNCOEIGL);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PIENDEPKFBM>(AFKDMDMGOAJ.MsgScBattlepassWeeklyTaskRefreshTimeLimit, BNDMKKKHHLD);
		Singleton<MessageSystemEx>.Instance.AddListener(6001u, AFNFGDEDMIL);
		Singleton<MessageSystemEx>.Instance.AddListener(6004u, AGAJLEOLIGO);
		Singleton<MessageSystemEx>.Instance.AddListener(6003u, GPGPEGBEEJH);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/Activity/BattlePass", OFJJFCKCHGJ);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/Activity/BattlePassMain", COFHJFHNKIP);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/Activity/BattlePassTask", KJBFENDINNK);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/Activity/BattlePassCollection", LFIDGKENDHA);
	}

	public int CFBHFCBJDHA()
	{
		int num = 0;
		if (ICPINGFBEKD != null)
		{
			for (int i = 0; i < ICPINGFBEKD.Count; i++)
			{
				if (ICPINGFBEKD.get_Item(i).PNPKGJGDIMB && !ICPINGFBEKD.get_Item(i).CEBFNMDHFAA)
				{
					num++;
				}
			}
		}
		return num;
	}

	public unsafe string GJGICODNEGL()
	{
		//IL_0001: Invalid comparison between Unknown and I4
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_004e: Unsupported input type for neg.
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Invalid comparison between Unknown and I4
		//IL_00d2: Invalid comparison between Unknown and Obj
		//IL_00da: Invalid comparison between Unknown and I4
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected F4, but got Unknown
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Invalid comparison between Unknown and F4
		//IL_009e->IL00dd: Incompatible stack heights: 0 vs 1
		if ((int)/*Error near IL_0006: Stack underflow*/ < 3)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ == /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0010: Stack underflow*/ == /*Error near IL_0010: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0013: Stack underflow*/ <= -1)
		{
			_ = *(IntPtr*)(nint)/*Error near IL_0014: Stack underflow*/;
			/*Error near IL_0014: stloc 62 (out-of-bounds)*/;
			if (/*Error near IL_0018: Stack underflow*/ >= /*Error near IL_0018: Stack underflow*/)
			{
				_ = /*Error near IL_0019: Stack underflow*/% /*Error near IL_0019: Stack underflow*/;
				/*Error near IL_0019: Unknown opcode: 0xEE*/;
			}
			if (/*Error near IL_0057: Stack underflow*/ == /*Error near IL_0057: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0091: Stack underflow*/ < 7)
			{
				_003F val;
				if (/*Error near IL_0093: Stack underflow*/ == /*Error near IL_0093: Stack underflow*/)
				{
					if ((int)/*Error near IL_0098: Stack underflow*/ == 0)
					{
						/*Error: Invalid branch target*/;
					}
					int num = (int)/*Error near IL_0099: Stack underflow*/;
					if ((nuint)8u <= (nuint)unchecked((nint)null))
					{
						if (!((float)/*Error near IL_00a5: Stack underflow*/ <= 1.6021564E-19f))
						{
							goto IL_00a5;
						}
						goto IL_00bf;
					}
				}
				else
				{
					object obj = ((object[])2.310455181863431E-52)[5];
					if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_00d4: Stack underflow*/) > Unsafe.As<object, UIntPtr>(ref obj))
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_00d9: Stack underflow*/ < /*Error near IL_00d9: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((int)/*Error near IL_00dc: Stack underflow*/ < (int)(ushort)/*Error near IL_00da: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					val = /*Error near IL_00dd: Stack underflow*/% /*Error near IL_00dd: Stack underflow*/;
				}
				((float[])/*Error near IL_00de: Stack underflow*/)[/*Error near IL_00de: Stack underflow*/] = (float)val;
				if (/*Error near IL_00e1: Stack underflow*/ <= checked(/*Error near IL_00df: Stack underflow*/ - /*Error near IL_00df: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_00e6: Stack underflow*/ > /*Error near IL_00e6: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*OpCode not supported: DebugBreak*/;
				if ((int)/*Error near IL_00e9: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_00ee: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				((short[])/*Error near IL_00ef: Stack underflow*/)[/*Error near IL_00ef: Stack underflow*/] = (short)/*Error near IL_00ef: Stack underflow*/;
				if (/*Error near IL_00f1: Stack underflow*/ >= /*Error near IL_00f1: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_00f1: Read out of bounds.*/;
			}
			if (/*Error near IL_00a5: Stack underflow*/ > /*Error near IL_00a5: Stack underflow*/)
			{
				goto IL_00a5;
			}
			goto IL_00bf;
		}
		_ = 0 - /*Error near IL_004f: Stack underflow*/;
		/*Error near IL_004f: Metadata token must be either a methoddef, memberref or methodspec*/;
		IL_00a5:
		/*Error near IL_00a5: Metadata token must be either a methoddef, memberref or methodspec*/;
		IL_00bf:
		if (/*Error near IL_00c1: Stack underflow*/ > /*Error near IL_00c1: Stack underflow*/)
		{
			/*Error near IL_00c1: Unknown opcode: 0xA8*/;
		}
		/*OpCode not supported: DebugBreak*/;
		if ((int)/*Error near IL_00e9: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_00ee: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_00ef: Stack underflow*/)[/*Error near IL_00ef: Stack underflow*/] = (short)/*Error near IL_00ef: Stack underflow*/;
		if (/*Error near IL_00f1: Stack underflow*/ >= /*Error near IL_00f1: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_00f1: Read out of bounds.*/;
	}

	private void CMIMNPCHBNE(MPLFHNKFOIA FJIJPJEHALB)
	{
		AHFJFIGMGNN = FJIJPJEHALB.MMCNOFGHDEP;
		MKMCNLGKGJO mKMCNLGKGJO = Singleton<KILGDGPEMBF>.Instance.AHJKCLKLJCJ(EAOCDGOHLLM.PlanFunctionBattlepass1);
		if (mKMCNLGKGJO == null)
		{
			return;
		}
		_ = AHFJFIGMGNN;
		if (AHFJFIGMGNN != null && AHFJFIGMGNN.LPMEMDJCHND != 0)
		{
			if (mKMCNLGKGJO.BJHIGAPDGBP != AHFJFIGMGNN.LPMEMDJCHND)
			{
				EBBHFEOAHFE(LKDOPCMKDKB: false);
			}
			BNAJPBCBOFP = FJIJPJEHALB.MMCNOFGHDEP.JOGOJKHFGPD;
		}
		else
		{
			uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			if (mKMCNLGKGJO.ONICPOLHFEP > num && mKMCNLGKGJO.INGKKACELNO < num)
			{
				EBBHFEOAHFE(LKDOPCMKDKB: true);
			}
		}
		ELMDJJHBADK = FJIJPJEHALB.PKMGFHIGOMJ;
		IKCEGGBGECA();
		Singleton<MessageSystemEx>.Instance.SendMessage(41902u, null, null);
	}

	public int PAADBPIMBJK()
	{
		if (!CEACAKHIHKN)
		{
			return 0;
		}
		return 1;
	}

	private void AGAJLEOLIGO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA == null)
		{
			return;
		}
		JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP eCDGNHPHMDP = (JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP)DKMPBDOFJNA.PGLIFEADPLM.OEBLPCEKBCC(0u);
		if (eCDGNHPHMDP == JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.BattlepassDailyTimeLimit || eCDGNHPHMDP == JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.BattlepassShare || eCDGNHPHMDP == JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.BattlepassAccept || eCDGNHPHMDP == JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.BattlepassWeeklyTimeLimit || eCDGNHPHMDP == JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.BattlepassSeasonTimeLimit)
		{
			DFDEBEMANIM--;
			if (DFDEBEMANIM <= 0 && FKDCICCNLKE)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(41903u, this, LLFCBMABAKH);
				LLFCBMABAKH = IAJPMJFHICB;
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(41906u, null, null);
		}
	}

	public Dictionary<JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP, List<HAJINIBNOLG>> FJOGCONCJJI()
	{
		Dictionary<JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP, List<HAJINIBNOLG>> dictionary = new Dictionary<JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP, List<HAJINIBNOLG>>();
		for (int i = 0; i < POPBKJOCPNH.PDLHKCHCCJC.Count; i++)
		{
			if (POPBKJOCPNH.PDLHKCHCCJC.get_Item(i) == GFBBFMPFIAP.TaskDaily || POPBKJOCPNH.PDLHKCHCCJC.get_Item(i) == GFBBFMPFIAP.TaskNew || POPBKJOCPNH.PDLHKCHCCJC.get_Item(i) == GFBBFMPFIAP.TaskCooperation)
			{
				HFMGGFMIALG(dictionary);
			}
			else if (POPBKJOCPNH.PDLHKCHCCJC.get_Item(i) == GFBBFMPFIAP.TaskSeason)
			{
				ONAIGKKGBDD(dictionary);
			}
			else
			{
				JIFGDHKKPED(dictionary);
			}
		}
		return dictionary;
	}

	private int COFHJFHNKIP(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		return PAADBPIMBJK();
	}

	public void IEFFJBFOMHA()
	{
		DFDEBEMANIM = 0;
		foreach (KeyValuePair<JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP, List<HAJINIBNOLG>> item in FJOGCONCJJI())
		{
			List<HAJINIBNOLG> list = item.Value.Distinct().ToList();
			uint[] array = new uint[list.Count];
			for (int i = 0; i < list.Count; i++)
			{
				array[i] = list.get_Item(i).BJHIGAPDGBP;
				DFDEBEMANIM++;
			}
			KHDBCLJDKGA(item.Key, array);
		}
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
	}

	public bool ILHHHFJDEOA(HAJINIBNOLG DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL.EPOFLGPKPBM)
		{
			return Singleton<JIOGEJPBIEP>.Instance.MFFAEPKEHON(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.BattlepassAccept, DMLAAAJAFLL.HPBMEAHPKOB) >= DMLAAAJAFLL.JFGFCAEPGNK;
		}
		if (DMLAAAJAFLL.POFBLAEFCND || DMLAAAJAFLL.MGEGOFEHKFH || DMLAAAJAFLL.BJHIGAPDGBP == 0)
		{
			return false;
		}
		return Singleton<JIOGEJPBIEP>.Instance.PJJEOBAKIAN(DMLAAAJAFLL.NKBCJCNDMPF, DMLAAAJAFLL.BJHIGAPDGBP);
	}

	public void ODMLCFMFOKJ(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		KJHNNBAJIOI dKMPBDOFJNA = new KJHNNBAJIOI();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	private int LFIDGKENDHA(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		return JBHBOBPKLGJ();
	}

	public int CCBMGALAJEO()
	{
		int num = 0;
		if (ANGGDABIGGP != null)
		{
			for (int i = 0; i < ANGGDABIGGP.Count; i++)
			{
				if (ANGGDABIGGP.get_Item(i).EPOFLGPKPBM || ANGGDABIGGP.get_Item(i).LCBKLHMIHLP)
				{
					if (ANGGDABIGGP.get_Item(i).EPOFLGPKPBM && ANGGDABIGGP.get_Item(i).PNPKGJGDIMB && !ANGGDABIGGP.get_Item(i).CEBFNMDHFAA)
					{
						num++;
					}
					else if (ANGGDABIGGP.get_Item(i).LCBKLHMIHLP && ANGGDABIGGP.get_Item(i).IGBDEHGIBJE.BFNMHCFDELN == 1)
					{
						num++;
					}
					else if (ANGGDABIGGP.get_Item(i).DHHGHKBONAK)
					{
						num++;
					}
				}
				else if (ANGGDABIGGP.get_Item(i).PNPKGJGDIMB && !ANGGDABIGGP.get_Item(i).CEBFNMDHFAA && !ANGGDABIGGP.get_Item(i).AJOAACDBOFH)
				{
					num++;
				}
				else if (ANGGDABIGGP.get_Item(i).DHHGHKBONAK)
				{
					num++;
				}
			}
		}
		return num;
	}

	public bool IEEBNAPNGMO(bool BPLAIKECKJD, uint JJDBINEHHEK)
	{
		uint num = (BPLAIKECKJD ? 1u : 2u);
		if (NLDIEBOKMDP.TryGetValue(JJDBINEHHEK, out var value))
		{
			return (value &= num) != 0;
		}
		return false;
	}

	public void MOLDMDJLGOC(uint INBEPFFJIJG, bool IJHECKOLGMO, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		int num = LKPKEOCIFAI.NFHGNKKDPII.EFFMNDANKMO;
		if (!IJHECKOLGMO)
		{
			num = LKPKEOCIFAI.NFHGNKKDPII.KJOAIMGEJJK;
		}
		KHLHEMECDPM dataById = LKPKEOCIFAI.GFPDNAOJING.GetDataById(num);
		if (dataById != null)
		{
			Singleton<OILGONAIODM>.Instance.NGPKPCOMKJK((uint)num, dataById.IAFBGHFNOMM, INBEPFFJIJG, null, JJKNCOLEFOO);
		}
	}

	public void HIEEPMPIBJD()
	{
		BNAJPBCBOFP = 0u;
	}

	public void FOBIBJIIIBH(INCOCGJCMFI PAPJDGEPNMB, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		int num = ((PAPJDGEPNMB == INCOCGJCMFI.AdvanceOne) ? LKPKEOCIFAI.NFHGNKKDPII.FGDGPHODPKH : LKPKEOCIFAI.NFHGNKKDPII.OKDPHAJAAMC);
		if (OCJNIGJJBJF == INCOCGJCMFI.AdvanceOne)
		{
			num = LKPKEOCIFAI.NFHGNKKDPII.NMNMKCANGEN;
		}
		if (LKPKEOCIFAI.GFPDNAOJING.GetDataById(num) != null)
		{
			Singleton<OILGONAIODM>.Instance.ADCMFCCAMJK((uint)num, JJKNCOLEFOO);
		}
	}

	public void OOOFIFJDEME(INCOCGJCMFI PAPJDGEPNMB, uint EDNOKBOKMFC, HBDLCJFLECG AKBHANODDHK, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		LFEHKFKHGNN lFEHKFKHGNN = new LFEHKFKHGNN();
		lFEHKFKHGNN.NLCEOGLCJCH = PAPJDGEPNMB;
		lFEHKFKHGNN.BPFEPODOAGF = EDNOKBOKMFC;
		lFEHKFKHGNN.MJCJGJMKAGE = AKBHANODDHK;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(lFEHKFKHGNN, JJKNCOLEFOO);
	}

	public LFEHKFKHGNN ALKLAIBJAFB()
	{
		return new LFEHKFKHGNN();
	}

	private void IKCEGGBGECA(bool DBAFOIJIEJH = true)
	{
		if (ANGGDABIGGP != null)
		{
			ANGGDABIGGP.Clear();
		}
		else
		{
			PCFJKCFCCKO = 0;
			ANGGDABIGGP = new List<HAJINIBNOLG>();
		}
		if (JILDNOILHKC != null)
		{
			JILDNOILHKC.Clear();
		}
		else
		{
			NFLKEFIOIKA = 0;
			JILDNOILHKC = new List<HAJINIBNOLG>();
		}
		if (ICPINGFBEKD != null)
		{
			ICPINGFBEKD.Clear();
		}
		else
		{
			ICPINGFBEKD = new List<HAJINIBNOLG>();
		}
		if (DBAFOIJIEJH)
		{
			EOOKNJLJFJG();
		}
		for (int i = 0; i < KDIGABLBJDN.Count; i++)
		{
			if (KDIGABLBJDN[i] != 0)
			{
				ANGGDABIGGP.Add(new HAJINIBNOLG(LKPKEOCIFAI.HBIBCIAIHHO.GetDataById(KDIGABLBJDN[i]), i));
			}
		}
		for (int j = 0; j < JHPFIMANMGI.Count; j++)
		{
			if (JHPFIMANMGI[j] != 0)
			{
				JILDNOILHKC.Add(new HAJINIBNOLG(LKPKEOCIFAI.HBIBCIAIHHO.GetDataById(JHPFIMANMGI[j]), j));
				HAJINIBNOLG hAJINIBNOLG = JILDNOILHKC.get_Item(JILDNOILHKC.Count - 1);
				if (JEAEPKGOJNP.Contains(hAJINIBNOLG.BJHIGAPDGBP))
				{
					hAJINIBNOLG.APLJBEBEKEL = true;
				}
			}
		}
		for (int k = 0; k < NPHCNJALDOI.Count; k++)
		{
			if (NPHCNJALDOI[k] != 0)
			{
				ICPINGFBEKD.Add(new HAJINIBNOLG(LKPKEOCIFAI.HBIBCIAIHHO.GetDataById(NPHCNJALDOI[k]), k));
				HAJINIBNOLG hAJINIBNOLG2 = ICPINGFBEKD.get_Item(ICPINGFBEKD.Count - 1);
				if (JEAEPKGOJNP.Contains(hAJINIBNOLG2.BJHIGAPDGBP))
				{
					hAJINIBNOLG2.APLJBEBEKEL = true;
				}
			}
		}
		for (int l = 0; l < PJNENGCPIBO.Count; l++)
		{
			if (PJNENGCPIBO[l] != 0)
			{
				ANGGDABIGGP.Add(new HAJINIBNOLG(LKPKEOCIFAI.HBIBCIAIHHO.GetDataById(PJNENGCPIBO[l]), l));
				HAJINIBNOLG hAJINIBNOLG3 = ANGGDABIGGP.get_Item(ANGGDABIGGP.Count - 1);
				if (JEAEPKGOJNP.Contains(hAJINIBNOLG3.BJHIGAPDGBP))
				{
					hAJINIBNOLG3.APLJBEBEKEL = true;
				}
			}
		}
		for (int m = 0; m < CEOPIDMFMIP.Count; m++)
		{
			ANGGDABIGGP.Add(new HAJINIBNOLG(LKPKEOCIFAI.HBIBCIAIHHO.GetDataById(CEOPIDMFMIP[m]), m));
			if (PlayerPrefs.HasKey(Singleton<AccountNetCmdHandler>.Instance.GetUID() + KHGGJJIGLBB + CEOPIDMFMIP[m].ToString()))
			{
				ANGGDABIGGP.get_Item(ANGGDABIGGP.Count - 1).DHHGHKBONAK = true;
			}
			HAJINIBNOLG hAJINIBNOLG4 = ANGGDABIGGP.get_Item(ANGGDABIGGP.Count - 1);
			if (JEAEPKGOJNP.Contains(hAJINIBNOLG4.BJHIGAPDGBP))
			{
				hAJINIBNOLG4.APLJBEBEKEL = true;
			}
		}
		for (int n = 0; n < EIHMJOHGBEC.Count; n++)
		{
			HAJINIBNOLG hAJINIBNOLG5 = new HAJINIBNOLG(LKPKEOCIFAI.HBIBCIAIHHO.GetDataById(EIHMJOHGBEC[n].MCGAGLHLLPG), -1);
			hAJINIBNOLG5.IGBDEHGIBJE = EIHMJOHGBEC[n];
			ANGGDABIGGP.Add(hAJINIBNOLG5);
		}
		for (int num = 0; num < MAPJBBHDHKL.Count; num++)
		{
			HAJINIBNOLG hAJINIBNOLG6 = new HAJINIBNOLG(LKPKEOCIFAI.HBIBCIAIHHO.GetDataById(MAPJBBHDHKL[num].OAMJEAIBFKL.MCGAGLHLLPG), -1);
			if (PlayerPrefs.HasKey(Singleton<AccountNetCmdHandler>.Instance.GetUID() + KHGGJJIGLBB + MAPJBBHDHKL[num].OAMJEAIBFKL.MCGAGLHLLPG.ToString()))
			{
				hAJINIBNOLG6.DHHGHKBONAK = true;
			}
			if (JEAEPKGOJNP.Contains(MAPJBBHDHKL[num].OAMJEAIBFKL.NCJEBBJBGDG))
			{
				hAJINIBNOLG6.APLJBEBEKEL = true;
			}
			hAJINIBNOLG6.MGAHONGEDDF = MAPJBBHDHKL[num];
			DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(hAJINIBNOLG6.MGAHONGEDDF.OAMJEAIBFKL.OLHCEDOOEKK);
			if (DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD()) <= dateTime || hAJINIBNOLG6.PNPKGJGDIMB)
			{
				ANGGDABIGGP.Add(hAJINIBNOLG6);
			}
		}
		_ = LKPKEOCIFAI.HJEOEEHIBHG.MKIHMJBKKPH;
	}

	public void JEIIHFLNHEM(MBDLJKAPGJP FJIJPJEHALB)
	{
		if (NGCPGDBBLPG == -1)
		{
			LLFCBMABAKH = IAJPMJFHICB;
		}
		BNAJPBCBOFP = FJIJPJEHALB.JOGOJKHFGPD;
		foreach (uint item in FJIJPJEHALB.FFKCGDEGCHJ)
		{
			AHFJFIGMGNN.NLDIEBOKMDP[item] = 0u;
		}
		if (LLFCBMABAKH != IAJPMJFHICB && IAJPMJFHICB != 1)
		{
			FKDCICCNLKE = true;
			if (DFDEBEMANIM <= 0)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(41903u, this);
			}
		}
		NAOHOCOFNIP = AHFJFIGMGNN.LDGIGHCJCIM;
		AHFJFIGMGNN.LDGIGHCJCIM = FJIJPJEHALB.LDGIGHCJCIM;
		Singleton<MessageSystemEx>.Instance.SendMessage(41904u, null, null);
	}

	public bool NCAKLDJNFDC(uint IHCHOJFOAAJ)
	{
		foreach (uint item in FLBAIDNNLKK)
		{
			if (item == IHCHOJFOAAJ)
			{
				return true;
			}
		}
		return false;
	}

	public void GOODEMGPHNB(NGDOJEJLBKE FJIJPJEHALB)
	{
		NAOHOCOFNIP = AHFJFIGMGNN.LDGIGHCJCIM;
		AHFJFIGMGNN.LDGIGHCJCIM = FJIJPJEHALB.LDGIGHCJCIM;
		Singleton<MessageSystemEx>.Instance.SendMessage(41904u, null, null);
	}

	public bool BACDOINBNCC()
	{
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0009: Stack underflow*/ == 51)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000e: Stack underflow*/ == /*Error near IL_000e: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0013: Stack underflow*/ < /*Error near IL_0013: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0015: Stack underflow*/ >= /*Error near IL_0015: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0016: Stack underflow*/% /*Error near IL_0016: Stack underflow*/;
		/*Error near IL_0016: Not a type handle*/;
	}

	public void JJFNGIMNJJM()
	{
		for (int i = 0; i < CEOPIDMFMIP.Count; i++)
		{
			string key = Singleton<AccountNetCmdHandler>.Instance.GetUID() + KHGGJJIGLBB + CEOPIDMFMIP[i].ToString();
			if (PlayerPrefs.HasKey(key))
			{
				PlayerPrefs.DeleteKey(key);
			}
		}
		for (int j = 0; j < MAPJBBHDHKL.Count; j++)
		{
			string key2 = Singleton<AccountNetCmdHandler>.Instance.GetUID() + KHGGJJIGLBB + MAPJBBHDHKL[j].OAMJEAIBFKL.MCGAGLHLLPG.ToString();
			if (PlayerPrefs.HasKey(key2))
			{
				PlayerPrefs.DeleteKey(key2);
			}
		}
	}

	private void BNDMKKKHHLD(PIENDEPKFBM IHIJNGMLPPK)
	{
		JHPFIMANMGI.Clear();
		JEAEPKGOJNP.Clear();
		for (int i = 0; i < IHIJNGMLPPK.OOFADGICAED.Count; i++)
		{
			if (!JHPFIMANMGI.Contains(IHIJNGMLPPK.OOFADGICAED[i]) && !JEAEPKGOJNP.Contains(IHIJNGMLPPK.OOFADGICAED[i]))
			{
				JHPFIMANMGI.Add(IHIJNGMLPPK.OOFADGICAED[i]);
				JEAEPKGOJNP.Add(IHIJNGMLPPK.OOFADGICAED[i]);
			}
		}
		IKCEGGBGECA(DBAFOIJIEJH: false);
		Singleton<MessageSystemEx>.Instance.SendMessage(41905u, null, null);
	}

	public void GHEEJDOKFJH()
	{
		if (PlayerPrefs.GetInt(POPBKJOCPNH.JLPMLPHJHHO + Singleton<OPGCIHCJCFK>.Instance.KLKFILKBPDC + Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK, 0) == 1)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIBattlePassAcPanel);
			return;
		}
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIBattlePassAcPromotionPanel, new NHADJBMNOEC
		{
			LHDBHFGNLEJ = GNCFEIJPFME.FirstTime
		});
	}

	public DateTime GMOJLPKNMAG()
	{
		string[] array = LKPKEOCIFAI.NMFNAFAPICH.GetDataById(15L, ignoreEmpty: true).JAEAJPOPOIN.Split(FOLNGIKNDAM.JCPGMGCIBNJ);
		DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		int.Parse(array[0]);
		int.Parse(array[1]);
		DateTime result;
		if (dateTime.Hour < int.Parse(array[0]) || (dateTime.Hour == int.Parse(array[0]) && dateTime.Minute < int.Parse(array[1])) || (dateTime.Hour == int.Parse(array[0]) && dateTime.Minute == int.Parse(array[1]) && dateTime.Second < 0))
		{
			result = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, int.Parse(array[0]), int.Parse(array[1]), 0);
		}
		else
		{
			DateTime dateTime2 = dateTime.AddDays(1.0);
			result = new DateTime(dateTime2.Year, dateTime2.Month, dateTime2.Day, int.Parse(array[0]), int.Parse(array[1]), 0);
		}
		return result;
	}

	private void JIFGDHKKPED(Dictionary<JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP, List<HAJINIBNOLG>> DMLAAAJAFLL)
	{
		if (JILDNOILHKC == null)
		{
			return;
		}
		for (int i = 0; i < JILDNOILHKC.Count; i++)
		{
			if (JILDNOILHKC.get_Item(i).PNPKGJGDIMB && !JILDNOILHKC.get_Item(i).CEBFNMDHFAA)
			{
				if (!DMLAAAJAFLL.TryGetValue(JILDNOILHKC.get_Item(i).NKBCJCNDMPF, out var value))
				{
					value = new List<HAJINIBNOLG>();
					DMLAAAJAFLL.Add(JILDNOILHKC.get_Item(i).NKBCJCNDMPF, value);
				}
				value.Add(JILDNOILHKC.get_Item(i));
			}
		}
	}

	public int PPEEMJBINLP()
	{
		return OKFDMBDEFGI() + CCBMGALAJEO() + CFBHFCBJDHA();
	}

	public void JCDHNCOEIGL(PGCDCGPLPDG FJIJPJEHALB)
	{
		OCJNIGJJBJF = FJIJPJEHALB.OFCHBADIANN;
		BNAJPBCBOFP = FJIJPJEHALB.JOGOJKHFGPD;
	}

	public unsafe void CCHEEELPFOM(uint FGBALLEPPIP, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		((sbyte[])/*Error near IL_0002: Stack underflow*/)[/*Error near IL_0002: Stack underflow*/] = 4;
		if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ > /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_000a: Stack underflow*/ = /*Error near IL_000a: Stack underflow*/;
		if (/*Error near IL_000e: Stack underflow*/ <= /*Error near IL_000a: ldloc 17 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 7;
		/*Error: End of method reached without returning.*/;
	}

	public void JHNLMAPOJPH(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		NMECKNACIEA dKMPBDOFJNA = new NMECKNACIEA();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public int OKFDMBDEFGI()
	{
		int num = 0;
		if (JILDNOILHKC != null)
		{
			for (int i = 0; i < JILDNOILHKC.Count; i++)
			{
				if (JILDNOILHKC.get_Item(i).PNPKGJGDIMB && !JILDNOILHKC.get_Item(i).CEBFNMDHFAA)
				{
					num++;
				}
			}
		}
		return num;
	}

	public bool LKGHDPDFPGJ()
	{
		MKMDJMKHLFN CS_0024_003C_003E8__locals11 = new MKMDJMKHLFN();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		CS_0024_003C_003E8__locals11.battlePlan = Singleton<KILGDGPEMBF>.Instance.AHJKCLKLJCJ(EAOCDGOHLLM.PlanFunctionBattlepass1);
		if (CS_0024_003C_003E8__locals11.battlePlan == null)
		{
			Singleton<KILGDGPEMBF>.Instance.HFFDIMCMJFJ(93u, (int errorCodeNo) =>
			{
				if (errorCodeNo == -1000001)
				{
					CS_0024_003C_003E8__locals11.battlePlan = Singleton<KILGDGPEMBF>.Instance.AHJKCLKLJCJ(EAOCDGOHLLM.PlanFunctionBattlepass1);
					if (CS_0024_003C_003E8__locals11.battlePlan != null)
					{
						Singleton<MessageSystemEx>.Instance.SendMessage(41915u, CS_0024_003C_003E8__locals11._003C_003E4__this);
					}
				}
			});
			return false;
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (CS_0024_003C_003E8__locals11.battlePlan.ONICPOLHFEP > num && CS_0024_003C_003E8__locals11.battlePlan.INGKKACELNO < num)
		{
			return true;
		}
		if (CS_0024_003C_003E8__locals11.battlePlan.INGKKACELNO > num)
		{
			if (AHFJFIGMGNN != null && CS_0024_003C_003E8__locals11.battlePlan.BJHIGAPDGBP != AHFJFIGMGNN.LPMEMDJCHND && AHFJFIGMGNN.LPMEMDJCHND != 0)
			{
				EBBHFEOAHFE(LKDOPCMKDKB: false);
				AHFJFIGMGNN.LPMEMDJCHND = 0u;
			}
		}
		else if (CS_0024_003C_003E8__locals11.battlePlan.ONICPOLHFEP < num)
		{
			Singleton<KILGDGPEMBF>.Instance.HFFDIMCMJFJ(93u);
		}
		return false;
	}

	public void BCFPBHNMAOC()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<MPLFHNKFOIA>(AFKDMDMGOAJ.MsgScGetBattlepassInfoTimeLimit, CMIMNPCHBNE);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<IKFPOGMCGGD>(AFKDMDMGOAJ.MsgScBattlepassTimeLimitAcquire, PJGKMGABHBB);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<GGOAHOIEKCA>(AFKDMDMGOAJ.MsgScBattlepassFirstInTimeLimit, OIAAFJGKNEH);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<ALENLCKMIHK>(AFKDMDMGOAJ.MsgScGetBattlepassRewardTimeLimit, CBAMDBEKOBH);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<MBDLJKAPGJP>(AFKDMDMGOAJ.MsgScBattlepassLvUpTimeLimit, JEIIHFLNHEM);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<NGDOJEJLBKE>(AFKDMDMGOAJ.MsgScBattlepassGetExtraRewardTimeLimit, GOODEMGPHNB);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<PGCDCGPLPDG>(AFKDMDMGOAJ.MsgScBattlepassStatusChangeTimeLimit, JCDHNCOEIGL);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<PIENDEPKFBM>(AFKDMDMGOAJ.MsgScBattlepassWeeklyTaskRefreshTimeLimit, BNDMKKKHHLD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6001u, AFNFGDEDMIL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6004u, AGAJLEOLIGO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6003u, GPGPEGBEEJH);
	}

	public uint BFLCOJIICLO()
	{
		MKMCNLGKGJO mKMCNLGKGJO = Singleton<KILGDGPEMBF>.Instance.AHJKCLKLJCJ(EAOCDGOHLLM.PlanFunctionBattlepass1);
		if (mKMCNLGKGJO == null)
		{
			return 0u;
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (mKMCNLGKGJO.INGKKACELNO < num)
		{
			return mKMCNLGKGJO.BJHIGAPDGBP;
		}
		return 0u;
	}

	private void EOOKNJLJFJG()
	{
		KDIGABLBJDN.Clear();
		JHPFIMANMGI.Clear();
		NPHCNJALDOI.Clear();
		PJNENGCPIBO.Clear();
		CEOPIDMFMIP.Clear();
		MAPJBBHDHKL.Clear();
		EIHMJOHGBEC.Clear();
		if (AHFJFIGMGNN == null)
		{
			return;
		}
		for (int i = 0; i < AHFJFIGMGNN.KBEEOGBPCDB.Count; i++)
		{
			KDIGABLBJDN.Add(AHFJFIGMGNN.KBEEOGBPCDB[i]);
		}
		for (int j = 0; j < AHFJFIGMGNN.OOFADGICAED.Count; j++)
		{
			JHPFIMANMGI.Add(AHFJFIGMGNN.OOFADGICAED[j]);
		}
		for (int k = 0; k < AHFJFIGMGNN.DHONJPKPHJC.Count; k++)
		{
			NPHCNJALDOI.Add(AHFJFIGMGNN.DHONJPKPHJC[k]);
		}
		POPBKJOCPNH.MGEDNPPIFKA(KDIGABLBJDN.Count > 0, JHPFIMANMGI.Count > 0, NPHCNJALDOI.Count > 0);
		for (int l = 0; l < AHFJFIGMGNN.CBFPHLDAGHD.Count; l++)
		{
			PJNENGCPIBO.Add(AHFJFIGMGNN.CBFPHLDAGHD[l]);
		}
		for (int m = 0; m < AHFJFIGMGNN.IIKMFLDAPEN.Count; m++)
		{
			EIHMJOHGBEC.Add(AHFJFIGMGNN.IIKMFLDAPEN[m]);
		}
		for (int n = 0; n < AHFJFIGMGNN.LOIFBEHKCKP.Count; n++)
		{
			MAPJBBHDHKL.Add(AHFJFIGMGNN.LOIFBEHKCKP[n]);
		}
		for (int num = 0; num < AHFJFIGMGNN.MIAJNINONNH.Count; num++)
		{
			bool flag = false;
			bool flag2 = false;
			for (int num2 = 0; num2 < EIHMJOHGBEC.Count; num2++)
			{
				if (EIHMJOHGBEC[num2].MCGAGLHLLPG == AHFJFIGMGNN.MIAJNINONNH[num])
				{
					flag2 = true;
					break;
				}
			}
			if (!flag && !flag2)
			{
				CEOPIDMFMIP.Add(AHFJFIGMGNN.MIAJNINONNH[num]);
			}
		}
		PCFJKCFCCKO = (int)(AHFJFIGMGNN.IAOOMKHPKAL & (uint)(Math.Pow(2.0, 4.0) - 1.0));
		NFLKEFIOIKA = (int)AHFJFIGMGNN.IAOOMKHPKAL >> 4;
	}

	private void ONAIGKKGBDD(Dictionary<JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP, List<HAJINIBNOLG>> DMLAAAJAFLL)
	{
		if (ICPINGFBEKD == null)
		{
			return;
		}
		for (int i = 0; i < ICPINGFBEKD.Count; i++)
		{
			if (ICPINGFBEKD.get_Item(i).PNPKGJGDIMB && !ICPINGFBEKD.get_Item(i).CEBFNMDHFAA)
			{
				if (!DMLAAAJAFLL.TryGetValue(ICPINGFBEKD.get_Item(i).NKBCJCNDMPF, out var value))
				{
					value = new List<HAJINIBNOLG>();
					DMLAAAJAFLL.Add(ICPINGFBEKD.get_Item(i).NKBCJCNDMPF, value);
				}
				value.Add(ICPINGFBEKD.get_Item(i));
			}
		}
	}

	public void EBBHFEOAHFE(bool LKDOPCMKDKB, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
	}

	private int OFJJFCKCHGJ(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		return FIPOEBEAPNJ();
	}

	private void AFNFGDEDMIL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (Singleton<PAHMPADHKFO>.Instance.BACDOINBNCC)
		{
			JJFNGIMNJJM();
		}
	}

	public void GFHEIICKMBM(LFEHKFKHGNN FJIJPJEHALB, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(FJIJPJEHALB, JJKNCOLEFOO);
	}

	public void KHDBCLJDKGA(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP PAPJDGEPNMB, uint[] JBCIIOFOBAC, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		((short[])/*Error near IL_0002: Stack underflow*/)[/*Error near IL_0002: Stack underflow*/] = 4;
		if (/*Error near IL_0007: Stack underflow*/ == /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ != /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0009: Invalid branch target*/;
	}

	public void OGKDINCOPNM(ulong HNPMAKOFEGO, ulong FJLPDJOIEAI)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			_ = -103;
			/*Error near IL_0004: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	public void PJGKMGABHBB(IKFPOGMCGGD FJIJPJEHALB)
	{
		if (FJIJPJEHALB.MMCNOFGHDEP != null)
		{
			AHFJFIGMGNN = FJIJPJEHALB.MMCNOFGHDEP;
			BNAJPBCBOFP = FJIJPJEHALB.MMCNOFGHDEP.JOGOJKHFGPD;
		}
		IKCEGGBGECA();
	}

	public bool CFGBLENOMJM()
	{
		MKMCNLGKGJO mKMCNLGKGJO = Singleton<KILGDGPEMBF>.Instance.AHJKCLKLJCJ(EAOCDGOHLLM.PlanFunctionBattlepass1);
		if (mKMCNLGKGJO == null)
		{
			return false;
		}
		if (AHFJFIGMGNN == null)
		{
			return false;
		}
		if (mKMCNLGKGJO.BJHIGAPDGBP != AHFJFIGMGNN.LPMEMDJCHND)
		{
			return false;
		}
		if (AHFJFIGMGNN.OFCHBADIANN == INCOCGJCMFI.None)
		{
			return false;
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (mKMCNLGKGJO.ONICPOLHFEP > num && mKMCNLGKGJO.INGKKACELNO < num)
		{
			return true;
		}
		return false;
	}

	public void CBAMDBEKOBH(ALENLCKMIHK FJIJPJEHALB)
	{
		uint num = ((FJIJPJEHALB.NLCEOGLCJCH == INCOCGJCMFI.Base) ? 1u : 2u);
		if (FJIJPJEHALB.MJCJGJMKAGE == HBDLCJFLECG.GetTypeNone)
		{
			NLDIEBOKMDP[FJIJPJEHALB.BPFEPODOAGF] |= num;
		}
		else if (FJIJPJEHALB.MJCJGJMKAGE == HBDLCJFLECG.GetTypeAll)
		{
			for (uint num2 = 1u; num2 <= FJIJPJEHALB.BPFEPODOAGF; num2++)
			{
				NLDIEBOKMDP[num2] |= 1u;
				if (OCJNIGJJBJF != INCOCGJCMFI.Base)
				{
					NLDIEBOKMDP[num2] |= 2u;
				}
			}
		}
		BNAJPBCBOFP = FJIJPJEHALB.JOGOJKHFGPD;
	}

	public bool MBEMLIKEBBB(uint IHCHOJFOAAJ)
	{
		for (int i = 0; i < EIHMJOHGBEC.Count; i++)
		{
			if (IHCHOJFOAAJ == EIHMJOHGBEC[i].MCGAGLHLLPG)
			{
				return false;
			}
		}
		return true;
	}

	public List<HAJINIBNOLG> GGNKEKKJFPH(GFBBFMPFIAP BNJIKNCBJFD)
	{
		List<HAJINIBNOLG> list = new List<HAJINIBNOLG>();
		switch (BNJIKNCBJFD)
		{
		case GFBBFMPFIAP.TaskDaily:
			list = ANGGDABIGGP;
			break;
		case GFBBFMPFIAP.TaskWeekly:
			list = JILDNOILHKC;
			break;
		case GFBBFMPFIAP.TaskSeason:
			list = ICPINGFBEKD;
			break;
		}
		list.Sort((HAJINIBNOLG left, HAJINIBNOLG right) =>
		{
			if (left.JJJALFFELEN() > right.JJJALFFELEN())
			{
				return 1;
			}
			if (left.JJJALFFELEN() == right.JJJALFFELEN())
			{
				if (left.AJOAACDBOFH && !right.AJOAACDBOFH)
				{
					return -1;
				}
				if (!left.AJOAACDBOFH && right.AJOAACDBOFH)
				{
					return 1;
				}
				if (left.EPOFLGPKPBM && right.LCBKLHMIHLP)
				{
					return 1;
				}
				if (left.LCBKLHMIHLP && right.EPOFLGPKPBM)
				{
					return -1;
				}
				if (left.MOLNONHGCHJ && !right.MOLNONHGCHJ)
				{
					return -1;
				}
				if (!left.MOLNONHGCHJ && right.MOLNONHGCHJ)
				{
					return 1;
				}
				if (left.OGDJMLEPNMA > right.OGDJMLEPNMA)
				{
					return -1;
				}
				if (left.OGDJMLEPNMA < right.OGDJMLEPNMA)
				{
					return 1;
				}
				return 0;
			}
			return -1;
		});
		return list;
	}

	public bool EIFJHKHAKLF(uint PAPJDGEPNMB)
	{
		switch (PAPJDGEPNMB)
		{
		case 1u:
		case 3u:
		case 4u:
			return CCBMGALAJEO() > 0;
		case 2u:
			return OKFDMBDEFGI() > 0;
		case 5u:
			return CFBHFCBJDHA() > 0;
		default:
			return false;
		}
	}

	public bool LGFOFLHBBGN(HAJINIBNOLG DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL.EPOFLGPKPBM)
		{
			return Singleton<JIOGEJPBIEP>.Instance.PFFEHNLGLAG(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.BattlepassAccept, DMLAAAJAFLL.HPBMEAHPKOB);
		}
		if (DMLAAAJAFLL.LCBKLHMIHLP)
		{
			return DMLAAAJAFLL.IGBDEHGIBJE.BFNMHCFDELN == 2;
		}
		if (DMLAAAJAFLL.POFBLAEFCND || DMLAAAJAFLL.MGEGOFEHKFH || DMLAAAJAFLL.BJHIGAPDGBP == 0)
		{
			return false;
		}
		return Singleton<JIOGEJPBIEP>.Instance.PFFEHNLGLAG(DMLAAAJAFLL.NKBCJCNDMPF, DMLAAAJAFLL.BJHIGAPDGBP);
	}

	public string KEFIPOBKKBI()
	{
		COLCDHCDNKK dataById = LKPKEOCIFAI.NMFNAFAPICH.GetDataById(16L, ignoreEmpty: true);
		string[] array = dataById.JAEAJPOPOIN.Split(FOLNGIKNDAM.JCPGMGCIBNJ);
		DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		int num = int.Parse(dataById.MIPEEHACPHH);
		int num2 = 0;
		int dayOfWeek = (int)dateTime.DayOfWeek;
		if (dayOfWeek > num)
		{
			num2 = 7 - dayOfWeek + num;
		}
		else
		{
			num2 = ((dayOfWeek < num) ? (num - dayOfWeek) : ((dateTime.Hour >= int.Parse(array[0]) && (dateTime.Hour != int.Parse(array[0]) || dateTime.Minute >= int.Parse(array[1])) && (dateTime.Hour != int.Parse(array[0]) || dateTime.Minute != int.Parse(array[1]) || dateTime.Second >= 0)) ? 7 : 0));
		}
		DateTime dateTime2 = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, int.Parse(array[0]), int.Parse(array[1]), 0).AddDays(num2);
		TimeSpan timeSpan = dateTime2 - dateTime;
		MKMCNLGKGJO mKMCNLGKGJO = Singleton<KILGDGPEMBF>.Instance.AHJKCLKLJCJ(EAOCDGOHLLM.PlanFunctionBattlepass1);
		if (mKMCNLGKGJO != null)
		{
			if (DKPKAKAEJLO.ODOGCFLNIEM(mKMCNLGKGJO.ONICPOLHFEP) - dateTime < timeSpan)
			{
				return JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(192174L).EIMFKKINHMG);
			}
			return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(192054), NJLJGIPKOMP.DPNHHMCGAOC((long)((double)DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() + timeSpan.TotalSeconds)));
		}
		return string.Empty;
	}

	public bool HHOBLMLCIGE(ulong HNPMAKOFEGO, ulong FJLPDJOIEAI)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			_ = -103;
			/*Error near IL_0004: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	private void HFMGGFMIALG(Dictionary<JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP, List<HAJINIBNOLG>> DMLAAAJAFLL)
	{
		if (ANGGDABIGGP == null)
		{
			return;
		}
		for (int i = 0; i < ANGGDABIGGP.Count; i++)
		{
			if (ANGGDABIGGP.get_Item(i).EPOFLGPKPBM || ANGGDABIGGP.get_Item(i).LCBKLHMIHLP)
			{
				if (ANGGDABIGGP.get_Item(i).EPOFLGPKPBM && ANGGDABIGGP.get_Item(i).PNPKGJGDIMB && !ANGGDABIGGP.get_Item(i).CEBFNMDHFAA)
				{
					if (!DMLAAAJAFLL.TryGetValue(ANGGDABIGGP.get_Item(i).NKBCJCNDMPF, out var value))
					{
						value = new List<HAJINIBNOLG>();
						DMLAAAJAFLL.Add(ANGGDABIGGP.get_Item(i).NKBCJCNDMPF, value);
					}
					value.Add(ANGGDABIGGP.get_Item(i));
				}
				else if (ANGGDABIGGP.get_Item(i).LCBKLHMIHLP && ANGGDABIGGP.get_Item(i).IGBDEHGIBJE.BFNMHCFDELN == 1)
				{
					if (!DMLAAAJAFLL.TryGetValue(ANGGDABIGGP.get_Item(i).NKBCJCNDMPF, out var value2))
					{
						value2 = new List<HAJINIBNOLG>();
						DMLAAAJAFLL.Add(ANGGDABIGGP.get_Item(i).NKBCJCNDMPF, value2);
					}
					value2.Add(ANGGDABIGGP.get_Item(i));
				}
				else if (!ANGGDABIGGP.get_Item(i).DHHGHKBONAK)
				{
				}
			}
			else if (ANGGDABIGGP.get_Item(i).PNPKGJGDIMB && !ANGGDABIGGP.get_Item(i).CEBFNMDHFAA && !ANGGDABIGGP.get_Item(i).AJOAACDBOFH)
			{
				if (!DMLAAAJAFLL.TryGetValue(ANGGDABIGGP.get_Item(i).NKBCJCNDMPF, out var value3))
				{
					value3 = new List<HAJINIBNOLG>();
					DMLAAAJAFLL.Add(ANGGDABIGGP.get_Item(i).NKBCJCNDMPF, value3);
				}
				value3.Add(ANGGDABIGGP.get_Item(i));
			}
			else
			{
				_ = ANGGDABIGGP.get_Item(i).DHHGHKBONAK;
			}
		}
	}

	private void GPGPEGBEEJH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA != null && DKMPBDOFJNA.PGLIFEADPLM != null)
		{
			uint num = DKMPBDOFJNA.PGLIFEADPLM.OEBLPCEKBCC(0u);
			if (num == 61 || num == 62 || num == 63)
			{
				Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/BattlePassTask");
			}
		}
	}

	public uint DAPAANOBLBO(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP PAPJDGEPNMB, uint JIIPEPEMJPO)
	{
		((IntPtr[])/*Error near IL_0002: Stack underflow*/)[/*Error near IL_0002: Stack underflow*/] = (IntPtr)4;
		/*Error near IL_0002: Invalid branch target*/;
	}

	public int FIPOEBEAPNJ()
	{
		if (AHFJFIGMGNN == null || !Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Battlepass))
		{
			return 0;
		}
		if (!LKGHDPDFPGJ())
		{
			return 0;
		}
		if (AHFJFIGMGNN.LPMEMDJCHND == 0)
		{
			return 0;
		}
		int num = 0;
		if (OCJNIGJJBJF == INCOCGJCMFI.None)
		{
			num = 1;
		}
		num += PAADBPIMBJK();
		num += JBHBOBPKLGJ();
		num += JBHBOBPKLGJ();
		return num + PPEEMJBINLP();
	}
}
