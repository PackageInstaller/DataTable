using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

public class GMNLKILCLCG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class BNPMHEAEDJF
	{
		public uint id;

		public BNPMHEAEDJF()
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

		internal bool PFICMDBFKLC(EnvBuffOption o)
		{
			return o.optionId == id;
		}
	}

	private BattleSimPanel DPMGMGHFJNB;

	private HNOIJIAPLAD LKMLFKCBOPF;

	private HHJMIOFNAOC KKOPLAMDPIG;

	private const int BCHHIENOFDK = 50;

	private const int NMGPIGICMIC = 10;

	private const uint GACKEPILEHM = 1005u;

	private bool JCBIPAEKPFJ;

	private List<HashSet<uint>> EGBIJPLIGNB = new List<HashSet<uint>>();

	private HashSet<uint> EMNGCFEFNAF = new HashSet<uint>();

	private static readonly EGLFEHPMGPN[] BGAPNGMLMGP = new EGLFEHPMGPN[5]
	{
		EGLFEHPMGPN.NonGimmickMob,
		EGLFEHPMGPN.AllMob,
		EGLFEHPMGPN.AllElite,
		EGLFEHPMGPN.NonBoss,
		EGLFEHPMGPN.AllBoss
	};

	private static readonly StageSide[] ICIPIEALGLM = new StageSide[2]
	{
		StageSide.Player1,
		StageSide.Player2
	};

	private static readonly string FCEPIIHPAGK = "SendItem@" + 1005u + "@1";

	private bool PPIIPOELCBP;

	private List<EnvBuffOption> ANOKKOMHACJ = new List<EnvBuffOption>();

	private EnvBuffSelection HJNIOJEFMNN = new EnvBuffSelection();

	private readonly System.Random PKBBGJLNAPH = new System.Random();

	private readonly HashSet<StageSide> AKCFPNMMAHE = new HashSet<StageSide>();

	private Dictionary<EGLFEHPMGPN, List<uint>> GHHOENDDJAA;

	private List<uint> DIPNDJPDAKF;

	private void OPPCMAPMLID()
	{
		List<EnvBuffOption> list = new List<EnvBuffOption>();
		foreach (HAGNNMGHIFE item in LKPKEOCIFAI.LHKJKJDPEDE.GetList())
		{
			if (item != null)
			{
				list.Add(new EnvBuffOption
				{
					optionId = item.BJHIGAPDGBP,
					displayName = item.JKHLOJHBMDD
				});
			}
		}
		ANOKKOMHACJ = list;
		HJNIOJEFMNN.selectedOptionIds.RemoveAll((uint IHCHOJFOAAJ) =>
		{
			BNPMHEAEDJF CS_0024_003C_003E8__locals2 = new BNPMHEAEDJF();
			CS_0024_003C_003E8__locals2.id = IHCHOJFOAAJ;
			return !ANOKKOMHACJ.Exists((EnvBuffOption o) => o.optionId == CS_0024_003C_003E8__locals2.id);
		});
	}

	private void KDFGFENABHG(bool MDGMOALONOI)
	{
		JCBIPAEKPFJ = MDGMOALONOI;
		if (MDGMOALONOI)
		{
			HNEDCOAMAEF(StageSide.Player1).PEKHMKGBOJN(0);
			NFBEPMCPAHM();
		}
		else
		{
			HNEDCOAMAEF(StageSide.Player1).NLOIIKICOOB(0);
			HNEDCOAMAEF(StageSide.Player1).EIMMINNLDOG(0);
		}
	}

	private List<uint> EBPOCIHKCEO()
	{
		if (DIPNDJPDAKF != null)
		{
			return DIPNDJPDAKF;
		}
		List<uint> list = new List<uint>();
		HashSet<uint> hashSet = new HashSet<uint>();
		List<EOICOPLMKAL> list2 = Singleton<JPNCPBHPNLA>.Instance.AIHNOHMJAKL;
		if (list2 != null)
		{
			foreach (EOICOPLMKAL item in list2)
			{
				if (item != null && hashSet.Add(item.OMPKIALFHKL))
				{
					list.Add(item.OMPKIALFHKL);
				}
			}
		}
		DIPNDJPDAKF = list;
		return list;
	}

	private void AOLNIGHHABE()
	{
		List<MJBGHMDEELD> list = new List<MJBGHMDEELD>();
		List<uint> list2 = new List<uint>();
		int num = 0;
		MDEBMKNCIIA.MHPINICHNFC(KKOPLAMDPIG, EDJAKPLCBOF.EnemyBirth, list2);
		foreach (uint item in list2)
		{
			IBNMKMMAJFP dataById = LKPKEOCIFAI.PIOKPAOAMHC.GetDataById(item);
			string[] array = dataById.GGIOPDLJFKP.PHOPMMCMJCI;
			for (int i = 0; i < array.Length; i++)
			{
				int num2 = int.Parse(array[i]);
				foreach (uint item2 in LKPKEOCIFAI.HCHDPELNDEK.GetDataById(num2).CJMNKOPNMGO)
				{
					ELCJBMGILCA dataById2 = LKPKEOCIFAI.JAONADGBNCC.GetDataById(item2);
					list.Add(new MJBGHMDEELD
					{
						EGMMPPMFOHG = dataById.IHCHOJFOAAJ,
						JGHOMMNALCB = num,
						NIGNAOPNOIE = num2,
						NGLFLNBPMOE = dataById2.JDGAIIGCKAL[0],
						JMMBCAFFMFE = item2,
						JCKLKPMBLED = true,
						KAAFGNGLFGL = PABHHEEENIF.Enemy,
						HOLICCINOFK = 0u,
						PBFPGAOEONK = EGLFEHPMGPN.None,
						HGANLHNOHML = 0,
						DNCPPMDLCPE = 0
					});
				}
				num++;
			}
		}
		DPMGMGHFJNB.HNEDCOAMAEF(StageSide.Player2).LCDPGLOIAGK(PABHHEEENIF.Enemy, list);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		DPMGMGHFJNB = MLLNNPOCEDM.transform.GetComponent<BattleSimPanel>();
		LKMLFKCBOPF = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById((uint)MMCIMBBDCPD.CEGOMBCLFEM);
		KKOPLAMDPIG = LKPKEOCIFAI.EKAILJAPOFG.GetDataById(LKMLFKCBOPF.DABMILPHGHA);
		EMNGCFEFNAF = new HashSet<uint>(LKPKEOCIFAI.CJBBBNEDPJE.GFMMBMCKAJB);
		LPGHBBNLIFA();
	}

	private void NFBEPMCPAHM()
	{
		if (JCBIPAEKPFJ)
		{
			JPHPIMLNCKH(1005u);
			HNEDCOAMAEF(StageSide.Player1).MAJDNJPJBDN(0, PABHHEEENIF.Gun, 1005u, EGLFEHPMGPN.None);
		}
	}

	private bool OGMPFHCCAGB(TeamRowController MBGNAOPMGKG)
	{
		foreach (IKJFANAPMMB item in MBGNAOPMGKG.LDLNLDKLPCA)
		{
			if (!item.JCKLKPMBLED && item.KAAFGNGLFGL == PABHHEEENIF.Enemy)
			{
				KIGIFPPMDJM kIGIFPPMDJM = LGCGNBNGMAL(item.HOLICCINOFK);
				if (kIGIFPPMDJM != null && kIGIFPPMDJM.IILPPJKCLIO == 3)
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool MIMPOHFGLJJ(StageSide JHFANBOIACB, PABHHEEENIF KAAFGNGLFGL, uint HOLICCINOFK)
	{
		foreach (IKJFANAPMMB item in HNEDCOAMAEF(JHFANBOIACB).LDLNLDKLPCA)
		{
			if (!item.JCKLKPMBLED && item.KAAFGNGLFGL == KAAFGNGLFGL && item.HOLICCINOFK == HOLICCINOFK)
			{
				return true;
			}
		}
		return false;
	}

	private List<int> INKNBKJNDBG(int KJINGCOFNIN, uint CCFNJIAIHMB)
	{
		List<int> list = new List<int>(KJINGCOFNIN);
		for (int i = 0; i < KJINGCOFNIN; i++)
		{
			list.Add(i);
		}
		for (int j = 0; j < CCFNJIAIHMB; j++)
		{
			int num = PKBBGJLNAPH.Next(j, KJINGCOFNIN);
			int index = j;
			List<int> list2 = list;
			int index2 = num;
			int num2 = list.get_Item(num);
			int num3 = list.get_Item(j);
			int num4;
			list.set_Item(index, num4 = num2);
			list2.set_Item(index2, num4 = num3);
		}
		List<int> list3 = new List<int>((int)CCFNJIAIHMB);
		for (int k = 0; k < CCFNJIAIHMB; k++)
		{
			list3.Add(list.get_Item(k));
		}
		list3.Sort();
		return list3;
	}

	private bool MFJKGCBMCFB(StageSide JHFANBOIACB, uint HOLICCINOFK, out string MOCNOCHBIGD)
	{
		MOCNOCHBIGD = null;
		KIGIFPPMDJM kIGIFPPMDJM = LGCGNBNGMAL(HOLICCINOFK);
		if (kIGIFPPMDJM == null)
		{
			MOCNOCHBIGD = "怪物ID输入错误";
			return false;
		}
		if (EMNGCFEFNAF.Contains(HOLICCINOFK))
		{
			MOCNOCHBIGD = "随机的单位为垃圾数据，忽略！";
			return false;
		}
		if (FBKFHGCMIFL(JHFANBOIACB, HOLICCINOFK))
		{
			MOCNOCHBIGD = "此怪物为限制怪物，同一阵营只能放置一个";
			return false;
		}
		if (kIGIFPPMDJM.IILPPJKCLIO == 3 && GDBPLGPIECI())
		{
			MOCNOCHBIGD = "此战斗已存在一个首领级怪物";
			return false;
		}
		return true;
	}

	private void HDIPJNBEEKN()
	{
		LMCGCNEBIEH[] mCFANOOPINK = KKOPLAMDPIG.MCFANOOPINK;
		float num = Mathf.Clamp(KKOPLAMDPIG.IHALPGJFIBF, 0f, mCFANOOPINK.Length);
		List<int> list = INKNBKJNDBG(mCFANOOPINK.Length, (uint)num);
		List<KBIKIHHBGNG> list2 = new List<KBIKIHHBGNG>();
		for (int i = 0; i < list.Count; i++)
		{
			LMCGCNEBIEH fMGBEOFMIDM = mCFANOOPINK[list.get_Item(i)];
			list2.Add(new KBIKIHHBGNG
			{
				NGLFLNBPMOE = (uint)fMGBEOFMIDM.OGCDMPENHOI,
				FMGBEOFMIDM = fMGBEOFMIDM,
				JCKLKPMBLED = true,
				KAAFGNGLFGL = PABHHEEENIF.Gun,
				HOLICCINOFK = 0u,
				PBFPGAOEONK = EGLFEHPMGPN.None,
				HGANLHNOHML = 0,
				DNCPPMDLCPE = 0
			});
		}
		TeamRowController teamRowController = DPMGMGHFJNB.HNEDCOAMAEF(StageSide.Player1);
		teamRowController.LCDPGLOIAGK(PABHHEEENIF.Gun, list2);
		if (JCBIPAEKPFJ)
		{
			teamRowController.PEKHMKGBOJN(0);
			NFBEPMCPAHM();
		}
	}

	private static PCODPEIDJAH MNHBKDOJOKM(uint IHCHOJFOAAJ)
	{
		return HOMJKCMHFCE.JCJLGIDCOMG(IHCHOJFOAAJ, GCKPICGHAPN: true);
	}

	private List<uint> NKKAEACPOKF(EGLFEHPMGPN NCPGFJGDFKI)
	{
		if (NCPGFJGDFKI != EGLFEHPMGPN.RandomGunit)
		{
			return PIFAEFPEKJG(NCPGFJGDFKI);
		}
		return EBPOCIHKCEO();
	}

	private static KIGIFPPMDJM LGCGNBNGMAL(uint IHCHOJFOAAJ)
	{
		return HOMJKCMHFCE.BCAMEMFLENF(IHCHOJFOAAJ, FHJLLIHHFIA: true);
	}

	private Sprite EBKIPLLGEAG(IKJFANAPMMB ILCDDLDDHCM)
	{
		if (ILCDDLDDHCM == null || ILCDDLDDHCM.JCKLKPMBLED)
		{
			return null;
		}
		if (ILCDDLDDHCM.KAAFGNGLFGL == PABHHEEENIF.Gun)
		{
			PCODPEIDJAH pCODPEIDJAH = MNHBKDOJOKM(ILCDDLDDHCM.HOLICCINOFK);
			if (pCODPEIDJAH == null)
			{
				return null;
			}
			return APCFNMEIDEM.MGDHICNJGFG(pCODPEIDJAH.CLPIBAHMDDP);
		}
		KIGIFPPMDJM kIGIFPPMDJM = LGCGNBNGMAL(ILCDDLDDHCM.HOLICCINOFK);
		if (kIGIFPPMDJM == null)
		{
			return null;
		}
		return APCFNMEIDEM.HNDNEMKGFFC(kIGIFPPMDJM.CGEOGFPAOOP(), kIGIFPPMDJM.OMBMBNHHFID());
	}

	private static IKJFANAPMMB EMPFMJLHAJP(IKJFANAPMMB ILNNHDBMNMF)
	{
		return new IKJFANAPMMB
		{
			NGLFLNBPMOE = ILNNHDBMNMF.NGLFLNBPMOE,
			JCKLKPMBLED = ILNNHDBMNMF.JCKLKPMBLED,
			KAAFGNGLFGL = ILNNHDBMNMF.KAAFGNGLFGL,
			HOLICCINOFK = ILNNHDBMNMF.HOLICCINOFK,
			HGANLHNOHML = ILNNHDBMNMF.HGANLHNOHML,
			DNCPPMDLCPE = ILNNHDBMNMF.DNCPPMDLCPE,
			PBFPGAOEONK = ILNNHDBMNMF.PBFPGAOEONK
		};
	}

	private void NBOAGONOCIB()
	{
		DPMGMGHFJNB.ICJHBDFJLPO(ANOKKOMHACJ, HJNIOJEFMNN, (EnvBuffSelection DPGOLINEFNJ) =>
		{
			HJNIOJEFMNN = DPGOLINEFNJ;
		});
	}

	private void MCJGFPMLNIM()
	{
		bool flag = HNEDCOAMAEF(StageSide.Player1).LIABNBIOCLB();
		if (PPIIPOELCBP)
		{
			flag = flag && HNEDCOAMAEF(StageSide.Player2).LIABNBIOCLB();
		}
		DPMGMGHFJNB.MGJPKJLHIHL(flag);
	}

	private bool GDBPLGPIECI()
	{
		if (!OGMPFHCCAGB(HNEDCOAMAEF(StageSide.Player1)))
		{
			return OGMPFHCCAGB(HNEDCOAMAEF(StageSide.Player2));
		}
		return true;
	}

	private List<uint> PIFAEFPEKJG(EGLFEHPMGPN NCPGFJGDFKI)
	{
		if (GHHOENDDJAA == null)
		{
			GHHOENDDJAA = new Dictionary<EGLFEHPMGPN, List<uint>>();
		}
		if (GHHOENDDJAA.TryGetValue(NCPGFJGDFKI, out var value))
		{
			return value;
		}
		List<uint> list = new List<uint>();
		foreach (KIGIFPPMDJM item in LKPKEOCIFAI.BFMCMPGPCLP.GetListOnDebug())
		{
			if (item != null && EDCEPIIOECF(item, NCPGFJGDFKI))
			{
				list.Add(item.BJHIGAPDGBP);
			}
		}
		GHHOENDDJAA.set_Item(NCPGFJGDFKI, list);
		return list;
	}

	private string EMHNHAHPLGK(EGLFEHPMGPN NCPGFJGDFKI)
	{
		return NCPGFJGDFKI switch
		{
			EGLFEHPMGPN.RandomGunit => "随机人型", 
			EGLFEHPMGPN.NonGimmickMob => "非机关小怪随机", 
			EGLFEHPMGPN.AllMob => "全小怪随机", 
			EGLFEHPMGPN.AllElite => "全精英随机", 
			EGLFEHPMGPN.NonBoss => "非首领随机", 
			EGLFEHPMGPN.AllBoss => "全BOSS随机", 
			_ => NCPGFJGDFKI.ToString(), 
		};
	}

	private string PAJCOGMGFAF(StageSide JHFANBOIACB)
	{
		if (JHFANBOIACB != StageSide.Player1)
		{
			return "player2";
		}
		return "player1";
	}

	private bool BCNPBBFBPMB(StageSide JHFANBOIACB, PABHHEEENIF KAAFGNGLFGL, uint HOLICCINOFK, out string MOCNOCHBIGD)
	{
		MOCNOCHBIGD = null;
		if (KAAFGNGLFGL == PABHHEEENIF.Gun)
		{
			if (MIMPOHFGLJJ(JHFANBOIACB, PABHHEEENIF.Gun, HOLICCINOFK))
			{
				MOCNOCHBIGD = "已有同ID人型在此阵营";
				return false;
			}
			if (JCBIPAEKPFJ && JHFANBOIACB == StageSide.Player1 && HOLICCINOFK == 1005)
			{
				MOCNOCHBIGD = "此人型为Player1固定单位，已预留至1号位";
				return false;
			}
			return true;
		}
		return MFJKGCBMCFB(JHFANBOIACB, HOLICCINOFK, out MOCNOCHBIGD);
	}

	private void KIPEMGFKIKN(GFLKEGMPCBF OHOBGIGFMNL)
	{
		Singleton<FBMILMFLJFI>.Instance.ANOGCMLCEMN(LKMLFKCBOPF, GOLHHIBEAII: false, MELHJAGDAJC: true, null, OHOBGIGFMNL);
	}

	public GMNLKILCLCG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	private void JIEKJGNMANP()
	{
		BNINDLMOHME();
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.CustomSimCombatPanel, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UILevelSelectPanel, KOOODOBOGBA.OFPKOLFGBEM.SystemLoadScene);
	}

	private EGLFEHPMGPN PNADCIABBPI()
	{
		if (PKBBGJLNAPH.Next(2) == 0)
		{
			return EGLFEHPMGPN.RandomGunit;
		}
		return BGAPNGMLMGP[PKBBGJLNAPH.Next(BGAPNGMLMGP.Length)];
	}

	private bool HOEACCCDOFP(StageSide JHFANBOIACB, int JFDBEBMJNEE, PABHHEEENIF KAAFGNGLFGL, uint HOLICCINOFK)
	{
		if (!OJFEGDPIINL(JHFANBOIACB, KAAFGNGLFGL, HOLICCINOFK, out var MOCNOCHBIGD))
		{
			AIBANLGPMHI(MOCNOCHBIGD);
			return false;
		}
		HNEDCOAMAEF(JHFANBOIACB).MAJDNJPJBDN(JFDBEBMJNEE, KAAFGNGLFGL, HOLICCINOFK, EGLFEHPMGPN.None);
		if (KAAFGNGLFGL == PABHHEEENIF.Gun)
		{
			AKCFPNMMAHE.Remove(JHFANBOIACB);
		}
		return true;
	}

	private bool ANBIFGPGNPF(StageSide JHFANBOIACB, int JFDBEBMJNEE, EGLFEHPMGPN NCPGFJGDFKI, bool OGJLBKCEELP)
	{
		PABHHEEENIF pABHHEEENIF = ((NCPGFJGDFKI != EGLFEHPMGPN.RandomGunit) ? PABHHEEENIF.Enemy : PABHHEEENIF.Gun);
		if (NCPGFJGDFKI == EGLFEHPMGPN.AllBoss && GDBPLGPIECI())
		{
			if (OGJLBKCEELP)
			{
				AIBANLGPMHI("此战斗已存在一个首领级怪物");
			}
			return false;
		}
		List<uint> list = NKKAEACPOKF(NCPGFJGDFKI);
		if (list == null || list.Count == 0)
		{
			if (NCPGFJGDFKI == EGLFEHPMGPN.RandomGunit)
			{
				AKCFPNMMAHE.Add(JHFANBOIACB);
			}
			if (OGJLBKCEELP)
			{
				AIBANLGPMHI("随机失败：[" + EMHNHAHPLGK(NCPGFJGDFKI) + "] 候选池为空");
			}
			return false;
		}
		for (int i = 0; i < 50; i++)
		{
			uint hOLICCINOFK = list.get_Item(PKBBGJLNAPH.Next(list.Count));
			if (BCNPBBFBPMB(JHFANBOIACB, pABHHEEENIF, hOLICCINOFK, out var _))
			{
				HNEDCOAMAEF(JHFANBOIACB).MAJDNJPJBDN(JFDBEBMJNEE, pABHHEEENIF, hOLICCINOFK, NCPGFJGDFKI);
				if (pABHHEEENIF == PABHHEEENIF.Gun)
				{
					AKCFPNMMAHE.Remove(JHFANBOIACB);
				}
				return true;
			}
		}
		if (NCPGFJGDFKI == EGLFEHPMGPN.RandomGunit)
		{
			AKCFPNMMAHE.Add(JHFANBOIACB);
		}
		if (OGJLBKCEELP)
		{
			AIBANLGPMHI($"位置{JFDBEBMJNEE + 1}随机失败：{50}次内无满足限制的候选，已置空");
		}
		return false;
	}

	[CompilerGenerated]
	private bool IBPHAKLIFNL(uint IHCHOJFOAAJ)
	{
		BNPMHEAEDJF CS_0024_003C_003E8__locals2 = new BNPMHEAEDJF();
		CS_0024_003C_003E8__locals2.id = IHCHOJFOAAJ;
		return !ANOKKOMHACJ.Exists((EnvBuffOption o) => o.optionId == CS_0024_003C_003E8__locals2.id);
	}

	private static bool EDCEPIIOECF(KIGIFPPMDJM ILCDDLDDHCM, EGLFEHPMGPN NCPGFJGDFKI)
	{
		switch (NCPGFJGDFKI)
		{
		case EGLFEHPMGPN.NonGimmickMob:
			if (ILCDDLDDHCM.IILPPJKCLIO == 1)
			{
				return !ILCDDLDDHCM.LMBLGKEEBBH;
			}
			return false;
		case EGLFEHPMGPN.AllMob:
			return ILCDDLDDHCM.IILPPJKCLIO == 1;
		case EGLFEHPMGPN.AllElite:
			return ILCDDLDDHCM.IILPPJKCLIO == 2;
		case EGLFEHPMGPN.NonBoss:
			if (ILCDDLDDHCM.IILPPJKCLIO != 1)
			{
				return ILCDDLDDHCM.IILPPJKCLIO == 2;
			}
			return true;
		case EGLFEHPMGPN.AllBoss:
			return ILCDDLDDHCM.IILPPJKCLIO == 3;
		default:
			return false;
		}
	}

	private GFLKEGMPCBF EPCMJFBOBCP(int EFNFLMGMEAK)
	{
		GFLKEGMPCBF gFLKEGMPCBF = new GFLKEGMPCBF
		{
			PHFOFABHLKD = DPMGMGHFJNB.MBCKLCCKGBD,
			LKPENLGIKCI = EFNFLMGMEAK
		};
		foreach (uint selectedOptionId in HJNIOJEFMNN.selectedOptionIds)
		{
			gFLKEGMPCBF.OIKLLKMBKCM.Add(selectedOptionId);
		}
		IAGCAMFNFPJ(gFLKEGMPCBF, StageSide.Player1, HNEDCOAMAEF(StageSide.Player1).LDLNLDKLPCA);
		IAGCAMFNFPJ(gFLKEGMPCBF, StageSide.Player2, HNEDCOAMAEF(StageSide.Player2).LDLNLDKLPCA);
		int num = 0;
		foreach (IDHMBBMGJOM item in gFLKEGMPCBF.NPEPJGCDKBA)
		{
			item.LNDCAKNNGLP = num++;
		}
		foreach (IDHMBBMGJOM item2 in gFLKEGMPCBF.GAOBGLGFFDG)
		{
			item2.LNDCAKNNGLP = num++;
		}
		return gFLKEGMPCBF;
	}

	private void MJFCDJIKHEL()
	{
		DPMGMGHFJNB.KDFNIFMOLFL += KDFGFENABHG;
		DPMGMGHFJNB.FAONKLCMBEB += JIEKJGNMANP;
		DPMGMGHFJNB.KDJGHNDLLHI += LCMPKIPFPFM;
		DPMGMGHFJNB.FDAKBHGGODI += DFFGJGECAGO;
		DPMGMGHFJNB.BGAENFIBLCG += OCOLOAPDCIE;
		DPMGMGHFJNB.HLOPEIBOCFO += NBOAGONOCIB;
		DPMGMGHFJNB.COGGEFPBJAI += MCJGFPMLNIM;
		DPMGMGHFJNB.FAIMFLDDOKJ += FNLIHLAGIPG;
		DPMGMGHFJNB.EGAOLPJHGPP += GPGEECFEPKB;
		DPMGMGHFJNB.KCGMMONDBLL += LIMJDDMBMPN;
		DPMGMGHFJNB.LBPGFJLBGBN += AIBANLGPMHI;
		DPMGMGHFJNB.HFJAJFPKEMK += MCJGFPMLNIM;
	}

	private void AIBANLGPMHI(string IHIJNGMLPPK)
	{
		LoggerHelper.Info("[BattleSim] " + IHIJNGMLPPK);
	}

	private void LPGHBBNLIFA()
	{
		EHBPJHOJJKI();
		DPMGMGHFJNB.Lock1StButton.isOn = false;
		MJFCDJIKHEL();
		DPMGMGHFJNB.JMDPMBLKDGI(EBKIPLLGEAG);
		HDIPJNBEEKN();
		AOLNIGHHABE();
		OPPCMAPMLID();
		DPMGMGHFJNB.MBCKLCCKGBD = false;
		DPMGMGHFJNB.CHKGEEHMLGD = "7";
		PPIIPOELCBP = false;
		MCJGFPMLNIM();
	}

	private EOICOPLMKAL JPHPIMLNCKH(uint KLJHMGFHEJD)
	{
		List<EOICOPLMKAL> list = Singleton<JPNCPBHPNLA>.Instance.AIHNOHMJAKL;
		if (list == null)
		{
			return null;
		}
		foreach (EOICOPLMKAL item in list)
		{
			if (item != null && item.OMPKIALFHKL == KLJHMGFHEJD)
			{
				return item;
			}
		}
		return null;
	}

	private void NJICPAIAICD(List<IKJFANAPMMB> FCFAKIFJDEG, List<IKJFANAPMMB> IMNPKHKBINL, int LMOJOLOLOCJ)
	{
		IKJFANAPMMB iKFIGPANENK = EMPFMJLHAJP(FCFAKIFJDEG.get_Item(LMOJOLOLOCJ));
		HNEDCOAMAEF(StageSide.Player1).OPLOEFJAOFF(LMOJOLOLOCJ, IMNPKHKBINL.get_Item(LMOJOLOLOCJ));
		HNEDCOAMAEF(StageSide.Player2).OPLOEFJAOFF(LMOJOLOLOCJ, iKFIGPANENK);
	}

	private void FNLIHLAGIPG(StageSide JHFANBOIACB, int JFDBEBMJNEE, IMKDEHOBAJP HJPLCHPCNGH)
	{
		if (HJPLCHPCNGH.OMLNPAOMJBO)
		{
			HOEACCCDOFP(JHFANBOIACB, JFDBEBMJNEE, HJPLCHPCNGH.KAAFGNGLFGL, HJPLCHPCNGH.HOLICCINOFK);
		}
		else
		{
			ANBIFGPGNPF(JHFANBOIACB, JFDBEBMJNEE, HJPLCHPCNGH.DHCCAJIOBCG, OGJLBKCEELP: true);
		}
	}

	[CompilerGenerated]
	private void PJBDDMOCLLH(EnvBuffSelection DPGOLINEFNJ)
	{
		HJNIOJEFMNN = DPGOLINEFNJ;
	}

	private void GPGEECFEPKB(StageSide JHFANBOIACB, int JFDBEBMJNEE)
	{
		HNEDCOAMAEF(JHFANBOIACB).NLOIIKICOOB(JFDBEBMJNEE);
	}

	private void OCOLOAPDCIE()
	{
		List<IKJFANAPMMB> list = HNEDCOAMAEF(StageSide.Player1).LDLNLDKLPCA;
		List<IKJFANAPMMB> list2 = HNEDCOAMAEF(StageSide.Player2).LDLNLDKLPCA;
		if (list.Count != list2.Count)
		{
			AIBANLGPMHI("两队数量不一致，无法交换");
			return;
		}
		for (int i = (JCBIPAEKPFJ ? 1 : 0); i < list.Count; i++)
		{
			NJICPAIAICD(list, list2, i);
		}
		if (JCBIPAEKPFJ)
		{
			ANBIFGPGNPF(StageSide.Player2, 0, PNADCIABBPI(), OGJLBKCEELP: false);
		}
		NFBEPMCPAHM();
		MCJGFPMLNIM();
		AIBANLGPMHI("已互换队伍");
	}

	private void LCMPKIPFPFM()
	{
		int eFNFLMGMEAK = 7;
		if (int.TryParse(DPMGMGHFJNB.CHKGEEHMLGD, out var result) && result > 0)
		{
			eFNFLMGMEAK = result;
		}
		foreach (StageSide item in AKCFPNMMAHE)
		{
			AIBANLGPMHI(PAJCOGMGFAF(item) + "全人型随机结果为空");
		}
		GFLKEGMPCBF oHOBGIGFMNL = EPCMJFBOBCP(eFNFLMGMEAK);
		KIPEMGFKIKN(oHOBGIGFMNL);
		JIEKJGNMANP();
	}

	private bool FBKFHGCMIFL(StageSide JHFANBOIACB, uint HOLICCINOFK)
	{
		foreach (HashSet<uint> item in EGBIJPLIGNB)
		{
			if (!item.Contains(HOLICCINOFK))
			{
				continue;
			}
			foreach (uint item2 in item)
			{
				if (MIMPOHFGLJJ(JHFANBOIACB, PABHHEEENIF.Enemy, item2))
				{
					return true;
				}
			}
		}
		return false;
	}

	private void DFFGJGECAGO()
	{
		HNEDCOAMAEF(StageSide.Player1).KGMHJINBNED();
		HNEDCOAMAEF(StageSide.Player2).KGMHJINBNED();
		AKCFPNMMAHE.Clear();
		int num = 0;
		StageSide[] iCIPIEALGLM = ICIPIEALGLM;
		foreach (StageSide stageSide in iCIPIEALGLM)
		{
			TeamRowController teamRowController = HNEDCOAMAEF(stageSide);
			for (int j = ((stageSide == StageSide.Player1 && JCBIPAEKPFJ) ? 1 : 0); j < teamRowController.LDLNLDKLPCA.Count; j++)
			{
				if (!ANBIFGPGNPF(stageSide, j, PNADCIABBPI(), OGJLBKCEELP: false))
				{
					num++;
				}
			}
		}
		for (int k = 0; k < 10; k++)
		{
			if (num <= 0)
			{
				break;
			}
			num = 0;
			iCIPIEALGLM = ICIPIEALGLM;
			foreach (StageSide stageSide2 in iCIPIEALGLM)
			{
				TeamRowController teamRowController2 = HNEDCOAMAEF(stageSide2);
				for (int l = ((stageSide2 == StageSide.Player1 && JCBIPAEKPFJ) ? 1 : 0); l < teamRowController2.LDLNLDKLPCA.Count; l++)
				{
					if (teamRowController2.LDLNLDKLPCA.get_Item(l).JCKLKPMBLED && !ANBIFGPGNPF(stageSide2, l, PNADCIABBPI(), OGJLBKCEELP: false))
					{
						num++;
					}
				}
			}
		}
		NFBEPMCPAHM();
		if (num > 0)
		{
			AIBANLGPMHI($"全随机完成，{num}个位置无可用候选已置空");
		}
		else
		{
			AIBANLGPMHI("全随机完成");
		}
	}

	private bool OJFEGDPIINL(StageSide JHFANBOIACB, PABHHEEENIF KAAFGNGLFGL, uint HOLICCINOFK, out string MOCNOCHBIGD)
	{
		MOCNOCHBIGD = null;
		if (KAAFGNGLFGL == PABHHEEENIF.Gun)
		{
			if (MNHBKDOJOKM(HOLICCINOFK) == null)
			{
				MOCNOCHBIGD = "人型ID输入错误";
				return false;
			}
			if (JPHPIMLNCKH(HOLICCINOFK) == null)
			{
				MOCNOCHBIGD = "此账号无此人型";
				return false;
			}
			if (MIMPOHFGLJJ(JHFANBOIACB, PABHHEEENIF.Gun, HOLICCINOFK))
			{
				MOCNOCHBIGD = "已有同ID人型在此阵营";
				return false;
			}
			return true;
		}
		return MFJKGCBMCFB(JHFANBOIACB, HOLICCINOFK, out MOCNOCHBIGD);
	}

	private void BNINDLMOHME()
	{
		HNEDCOAMAEF(StageSide.Player1).KGMHJINBNED();
		HNEDCOAMAEF(StageSide.Player2).KGMHJINBNED();
		JCBIPAEKPFJ = false;
		DPMGMGHFJNB.Lock1StButton.isOn = false;
		AKCFPNMMAHE.Clear();
		HJNIOJEFMNN.selectedOptionIds.Clear();
		ANOKKOMHACJ.Clear();
		if (GHHOENDDJAA != null)
		{
			GHHOENDDJAA.Clear();
		}
		DIPNDJPDAKF = null;
		DPMGMGHFJNB.MBCKLCCKGBD = false;
		DPMGMGHFJNB.CHKGEEHMLGD = "7";
		MCJGFPMLNIM();
	}

	private void EHBPJHOJJKI()
	{
		EGBIJPLIGNB = new List<HashSet<uint>>();
		string text = LKPKEOCIFAI.CJBBBNEDPJE.NDMIFBNMLIN;
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		string[] array = text.Split(';');
		foreach (string text2 in array)
		{
			if (string.IsNullOrEmpty(text2))
			{
				continue;
			}
			HashSet<uint> hashSet = new HashSet<uint>();
			string[] array2 = text2.Split(',');
			for (int j = 0; j < array2.Length; j++)
			{
				if (uint.TryParse(array2[j].Trim(), out var result) && result != 0)
				{
					hashSet.Add(result);
				}
			}
			if (hashSet.Count > 0)
			{
				EGBIJPLIGNB.Add(hashSet);
			}
		}
	}

	private TeamRowController HNEDCOAMAEF(StageSide JHFANBOIACB)
	{
		return DPMGMGHFJNB.HNEDCOAMAEF(JHFANBOIACB);
	}

	private static void IAGCAMFNFPJ(GFLKEGMPCBF OHOBGIGFMNL, StageSide JHFANBOIACB, List<IKJFANAPMMB> IINEHHIDJBB)
	{
		bool flag = JHFANBOIACB == StageSide.Player1;
		List<IDHMBBMGJOM> list = (flag ? OHOBGIGFMNL.NPEPJGCDKBA : OHOBGIGFMNL.GAOBGLGFFDG);
		foreach (IKJFANAPMMB item2 in IINEHHIDJBB)
		{
			if (item2.JCKLKPMBLED)
			{
				if (!flag)
				{
					list.Add(new IDHMBBMGJOM
					{
						BHHDFGNPJGE = item2.NGLFLNBPMOE,
						MELKHMMELEL = 0u,
						ABJMHMEFHOE = JHFANBOIACB,
						KMKLNPFKCGJ = 2,
						MNAENJAFEDG = false,
						HALMGHJFEBC = -1
					});
				}
			}
			else
			{
				bool flag2 = item2.KAAFGNGLFGL == PABHHEEENIF.Gun;
				bool flag3 = (JHFANBOIACB == StageSide.Player1 && !flag2) || ((JHFANBOIACB == StageSide.Player2) & flag2);
				IDHMBBMGJOM item = new IDHMBBMGJOM
				{
					BHHDFGNPJGE = item2.NGLFLNBPMOE,
					MELKHMMELEL = item2.HOLICCINOFK,
					ABJMHMEFHOE = JHFANBOIACB,
					KMKLNPFKCGJ = (flag2 ? 1 : 2),
					MNAENJAFEDG = flag3,
					HALMGHJFEBC = (flag3 ? list.Count : (-1))
				};
				list.Add(item);
			}
		}
	}

	private void LIMJDDMBMPN(StageSide JHFANBOIACB, int JFDBEBMJNEE)
	{
		IKJFANAPMMB iKJFANAPMMB = HNEDCOAMAEF(JHFANBOIACB).LDLNLDKLPCA.get_Item(JFDBEBMJNEE);
		if (!iKJFANAPMMB.JCKLKPMBLED && iKJFANAPMMB.KAAFGNGLFGL == PABHHEEENIF.Gun)
		{
			MGBILBPFPJF.KCNCPFDINGA(Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(iKJFANAPMMB.HOLICCINOFK));
		}
	}
}
