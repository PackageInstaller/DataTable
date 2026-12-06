using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BehaviorDesigner.Runtime;
using GF2.Battle.Meta;
using GF2.Data;
using GF2.FixedMath;

[AKKEFECJKHH]
public static class LNPADGHKLEF
{
	[CompilerGenerated]
	private sealed class NMEBMEBGPEG
	{
		public Action<string> onComplete;

		public NMEBMEBGPEG()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAA*/;
		}

		internal void BFMPFPEBOEI(IABCJINPGJE core)
		{
			try
			{
				core.NCHAOPMPIGE()?.LPLMPNFJLMA(core);
				onComplete?.Invoke(null);
			}
			catch (Exception ex)
			{
				onComplete?.Invoke(ex.Message);
			}
		}
	}

	[CompilerGenerated]
	private sealed class LLKLHMJJJLH
	{
		public int battleFieldIndex;

		public StageSide stageSide;

		public FCLLMKKDFJD.ALMJDIMLMKA.EKIHNDPNNNP stageRole;

		public bool requireBattleObject;

		public string spawnName;

		public Action<long, string> onComplete;

		public LLKLHMJJJLH()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAA*/;
		}

		internal void PKMKICGDDJC(IABCJINPGJE core)
		{
			try
			{
				if (!(core is LAEBHMIKPNN lAEBHMIKPNN))
				{
					throw new InvalidOperationException("战斗逻辑 Core 尚未就绪");
				}
				KPMGCBPIFBH kPMGCBPIFBH = (lAEBHMIKPNN.NGLLJECHJBJ(battleFieldIndex) ?? throw new InvalidOperationException($"战场索引不存在：{battleFieldIndex}")).IDHPIPJFOED.EOOILKAEPBE(stageSide, stageRole);
				if (requireBattleObject && kPMGCBPIFBH == null)
				{
					throw new InvalidOperationException(spawnName + " 未创建战斗单位");
				}
				lAEBHMIKPNN.IJMGEPACICN();
				lAEBHMIKPNN.NCHAOPMPIGE()?.LPLMPNFJLMA(lAEBHMIKPNN);
				onComplete?.Invoke(kPMGCBPIFBH?.GPNEDNDNELJ ?? 0, null);
			}
			catch (Exception ex)
			{
				onComplete?.Invoke(0L, ex.Message);
			}
		}
	}

	[CompilerGenerated]
	private sealed class GNKECJBHJAC
	{
		public StageSide side;

		public int buffId;

		public int tier;

		internal void AEHHFKJHHAI(IABCJINPGJE core)
		{
			if (!(core is LAEBHMIKPNN lAEBHMIKPNN))
			{
				return;
			}
			foreach (JHIPCCLDIPC item in lAEBHMIKPNN.DIJNEGNMDGF)
			{
				item.MEIBOCOIAKB.GCCFPBKCMOI(side, buffId, tier);
			}
		}

		public GNKECJBHJAC()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAA*/;
		}
	}

	private static LAEBHMIKPNN ICMHLHAMOJC;

	public static int BABDDJBLGDI(long EMNFNNCADOE, DevelopProperty ADDHGEFIMJO, bool HGDLOJLGKDF)
	{
		if (!Unique.HKCCDPJNJKL(EMNFNNCADOE, out var FJLPDJOIEAI))
		{
			return 0;
		}
		if (!CIDMEPDFGNC<GPCIGLFGLEC>(FJLPDJOIEAI, out var AAKDAINNPBB))
		{
			return 0;
		}
		return AAKDAINNPBB.JOKJKBCBJAG(ADDHGEFIMJO, HGDLOJLGKDF);
	}

	private static void OIFNNFKBLDD(ref APHHBDIIIAD IDMNIAMDCLK, KPMGCBPIFBH EKPJEDFPBNJ)
	{
		IDMNIAMDCLK.MHPCAECLFDH = new List<NIHGCJBANFN>();
		if (!EKPJEDFPBNJ.CIDMEPDFGNC(out PAHBFDAMEIH AAKDAINNPBB))
		{
			return;
		}
		foreach (EGIAOLOPOLM item2 in AAKDAINNPBB.DIKIAIPKKEG)
		{
			NIHGCJBANFN item = new NIHGCJBANFN
			{
				MCECGOJNAPA = item2.MCECGOJNAPA,
				NJJJDBMOLJG = item2.NGPABPFGPOL,
				MMBJPNLJEAN = item2.ECPHDCOPOIK,
				OLGAMPAGFCE = item2.OLGAMPAGFCE,
				MJAALALNBOG = item2.MJAALALNBOG,
				LADOMFNPHAO = item2.LADOMFNPHAO
			};
			IDMNIAMDCLK.MHPCAECLFDH.Add(item);
		}
	}

	public static AFOHHCJFKHG NBLLEIFPDGP(int GCGCLDPOLFI)
	{
		AFOHHCJFKHG aFOHHCJFKHG = new AFOHHCJFKHG();
		if (ICMHLHAMOJC == null || ICMHLHAMOJC.DIJNEGNMDGF == null)
		{
			return null;
		}
		foreach (JHIPCCLDIPC item in ICMHLHAMOJC.DIJNEGNMDGF)
		{
			if (item.IGANCIMPHNK != GCGCLDPOLFI)
			{
				continue;
			}
			foreach (IFLNFHNDECO item2 in item.IIDJNMIKFKM.IIPGJDLMJCO)
			{
				if (item2.GPNEDNDNELJ > 0 && !aFOHHCJFKHG.OAKHMPLIKOA.ContainsKey(item2.GPNEDNDNELJ))
				{
					aFOHHCJFKHG.OAKHMPLIKOA.Add(item2.GPNEDNDNELJ, (item2.CIBBNOEGKFJ, item2.IMKDJEACHCK?.DGCFBCBINGI));
				}
			}
			foreach (JKKMMFCFLNL item3 in item.IIDJNMIKFKM.JKKMMFCFLNL)
			{
				if (item3.GPNEDNDNELJ > 0 && !aFOHHCJFKHG.LFGLHDPCCCP.ContainsKey((int)item3.GPNEDNDNELJ))
				{
					aFOHHCJFKHG.LFGLHDPCCCP.Add((int)item3.GPNEDNDNELJ, item3.IGGCGCNCHBD);
				}
			}
		}
		return aFOHHCJFKHG;
	}

	internal static void IABDKMCFIMO(KPMGCBPIFBH EKPJEDFPBNJ, List<NCNLJOAEJGK> PLDNADKNAIA)
	{
		if (PLDNADKNAIA == null)
		{
			return;
		}
		PLDNADKNAIA.Clear();
		if (EKPJEDFPBNJ.GHJAMLFPGLG())
		{
			PHDNKNBCDJM HIKFOFOOKDP = new PHDNKNBCDJM
			{
				HPMLIOLJFFH = EKPJEDFPBNJ.HPMLIOLJFFH,
				OGCNGGFPIIO = EKPJEDFPBNJ.BHHDFGNPJGE,
				PEOKNHPKIKC = fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(EKPJEDFPBNJ.LBGONFHHELL), fix64.EN2),
				AENAHKGIEBP = EKPJEDFPBNJ.AENAHKGIEBP,
				GGCNAAFDMME = EKPJEDFPBNJ.GPNEDNDNELJ,
				JJFJOECBHPM = EKPJEDFPBNJ.JJFJOECBHPM,
				MJKKDIJGFNA = EKPJEDFPBNJ.MJKKDIJGFNA,
				HOEKEBDLMBA = EKPJEDFPBNJ.LEJFMDCIFMI(16384)
			};
			EKPJEDFPBNJ.BANEFAKDKFB(ref HIKFOFOOKDP);
			JHIPCCLDIPC jHIPCCLDIPC = EKPJEDFPBNJ.EDAKGPGPHHA;
			NLFNBAOCONH nLFNBAOCONH = jHIPCCLDIPC.BMEPLLHOOAJ;
			HCEJBJJELAC iODBNOAGLBD = jHIPCCLDIPC.GPOKKJPMEGB.BONJLMMGMMJ;
			PCPPKIFLAPO pCPPKIFLAPO = new PCPPKIFLAPO(jHIPCCLDIPC.IDHPIPJFOED, nLFNBAOCONH, iODBNOAGLBD, jHIPCCLDIPC.GCHKIALMBPP, jHIPCCLDIPC.GCHKIALMBPP, EKPJEDFPBNJ);
			pCPPKIFLAPO.POAJLPBEHEC.KAADKPBLKAM(HIKFOFOOKDP);
			LOFFNBDMICK LAMKPHALNFA = new LOFFNBDMICK();
			foreach (KeyValuePair<uint, HHGJMHKEKEK> item in pCPPKIFLAPO.POAJLPBEHEC.BELNNNLCFCL)
			{
				if (pCPPKIFLAPO.NJHGAEGMDOC(item.Key, ref LAMKPHALNFA))
				{
					PLDNADKNAIA.Add(nLFNBAOCONH.EFNOKNLJFLE(item.Key));
				}
			}
		}
		PLDNADKNAIA.Add(EKPJEDFPBNJ.BHHDFGNPJGE);
	}

	public static List<GIKNDMOJLAH> EEABDLONLCC(long EMNFNNCADOE)
	{
		if (!CIDMEPDFGNC<PAHBFDAMEIH>(EMNFNNCADOE, out var AAKDAINNPBB))
		{
			return null;
		}
		List<GIKNDMOJLAH> list = new List<GIKNDMOJLAH>();
		foreach (EGIAOLOPOLM item2 in AAKDAINNPBB.DIKIAIPKKEG)
		{
			GIKNDMOJLAH item = new GIKNDMOJLAH
			{
				MCECGOJNAPA = item2.MCECGOJNAPA,
				NJJJDBMOLJG = item2.NGPABPFGPOL,
				ECPHDCOPOIK = item2.ECPHDCOPOIK,
				PHLCGOHMEBK = item2.BOEJKPDMCBH,
				CHOJAILHNIJ = item2.CHOJAILHNIJ.LHDLJFHBFHA,
				IFJDEOPLDOM = item2.MJAALALNBOG,
				PNLNNEAOHFK = item2.AHAEDOHAKAD,
				KMHNECFDNGD = default
			};
			list.Add(item);
		}
		return list;
	}

	public static byte[] BOOOPJDOKFL()
	{
		foreach (CNOKNEDDLAM item in ICMHLHAMOJC.IOPMDMKCJOD.IDHPIPJFOED.DEOEEOELGGA<CNOKNEDDLAM>())
		{
			if (item.NFLNAENJKDC != null)
			{
				return item.NFLNAENJKDC;
			}
		}
		return null;
	}

	internal static bool CIDMEPDFGNC<T>(Unique DOGCJFDKLOB, out T AAKDAINNPBB) where T : NDNCLKONPHL
	{
		KPMGCBPIFBH kPMGCBPIFBH = ICMHLHAMOJC.DIJNEGNMDGF.get_Item((int)DOGCJFDKLOB.Area)?.IDHPIPJFOED.DNBBMBFIJIP(DOGCJFDKLOB);
		if (kPMGCBPIFBH == null)
		{
			AAKDAINNPBB = null;
			return false;
		}
		return kPMGCBPIFBH.CIDMEPDFGNC(out AAKDAINNPBB);
	}

	private static void AKMNOJIINDC(ref APHHBDIIIAD IDMNIAMDCLK, KPMGCBPIFBH EKPJEDFPBNJ)
	{
		IDMNIAMDCLK.CFDBDOCJBAB = new Dictionary<DevelopProperty, int>(256);
		if (EKPJEDFPBNJ.CIDMEPDFGNC(out GPCIGLFGLEC AAKDAINNPBB))
		{
			DevelopProperty[] array = NALGPDJGEOG.OPFBNANPLAJ;
			foreach (DevelopProperty developProperty in array)
			{
				AAKDAINNPBB.NLMFJAOFKBL(developProperty, out var IMBDBDFDNLH);
				IDMNIAMDCLK.CFDBDOCJBAB.Add(developProperty, IMBDBDFDNLH);
			}
		}
	}

	public static bool FEBBDBGFPJJ(IABCJINPGJE HBDENOOILBE, StageSide ECPLMNIMDGH, HFMDMMDOOMO EIIFEPIOOIN, int BDNDMBGGHFC, Action<long, string> NBMEINEPCOJ = null)
	{
		if (EIIFEPIOOIN == null || EIIFEPIOOIN.BJHIGAPDGBP == 0)
		{
			return false;
		}
		FCLLMKKDFJD.ALMJDIMLMKA.EKIHNDPNNNP jJKDBCIMADP = new FCLLMKKDFJD.ALMJDIMLMKA.EKIHNDPNNNP
		{
			DMDLFEDPPDD = EIIFEPIOOIN.Clone()
		};
		return IMMIDHPDFAJ(HBDENOOILBE, ECPLMNIMDGH, jJKDBCIMADP, "SpawnEnemy", BDNDMBGGHFC, LPNDMMFCAKG: true, NBMEINEPCOJ);
	}

	public static BehaviorTree EEOOMJDMGAA(long MGCHOMNCHKJ)
	{
		Unique unique = new Unique(MGCHOMNCHKJ);
		KPMGCBPIFBH kPMGCBPIFBH = ICMHLHAMOJC.DIJNEGNMDGF.get_Item((int)unique.Area)?.IDHPIPJFOED.DNBBMBFIJIP(Unique.MEKONCAOKFG(MGCHOMNCHKJ));
		if (kPMGCBPIFBH == null || !kPMGCBPIFBH.CIDMEPDFGNC(out MACPFNOHLDH AAKDAINNPBB))
		{
			return null;
		}
		return AAKDAINNPBB.EBADAIHNGBL;
	}

	public static void GCCFPBKCMOI(StageSide JHFANBOIACB, int JDIOPLGDMBD, int FCILLNLJEMA)
	{
		GNKECJBHJAC CS_0024_003C_003E8__locals6 = new GNKECJBHJAC();
		CS_0024_003C_003E8__locals6.side = JHFANBOIACB;
		CS_0024_003C_003E8__locals6.buffId = JDIOPLGDMBD;
		CS_0024_003C_003E8__locals6.tier = FCILLNLJEMA;
		if (ICMHLHAMOJC == null)
		{
			return;
		}
		ICMHLHAMOJC.OIDGFPIENGH((IABCJINPGJE core) =>
		{
			if (!(core is LAEBHMIKPNN lAEBHMIKPNN))
			{
				return;
			}
			foreach (JHIPCCLDIPC item in lAEBHMIKPNN.DIJNEGNMDGF)
			{
				item.MEIBOCOIAKB.GCCFPBKCMOI(CS_0024_003C_003E8__locals6.side, CS_0024_003C_003E8__locals6.buffId, CS_0024_003C_003E8__locals6.tier);
			}
		});
	}

	private static bool IMMIDHPDFAJ(IABCJINPGJE HBDENOOILBE, StageSide ECPLMNIMDGH, FCLLMKKDFJD.ALMJDIMLMKA.EKIHNDPNNNP JJKDBCIMADP, string LOHGJNFFKCE, int BDNDMBGGHFC, bool LPNDMMFCAKG, Action<long, string> NBMEINEPCOJ)
	{
		LLKLHMJJJLH CS_0024_003C_003E8__locals14 = new LLKLHMJJJLH();
		CS_0024_003C_003E8__locals14.battleFieldIndex = BDNDMBGGHFC;
		CS_0024_003C_003E8__locals14.stageSide = ECPLMNIMDGH;
		CS_0024_003C_003E8__locals14.stageRole = JJKDBCIMADP;
		CS_0024_003C_003E8__locals14.requireBattleObject = LPNDMMFCAKG;
		CS_0024_003C_003E8__locals14.spawnName = LOHGJNFFKCE;
		CS_0024_003C_003E8__locals14.onComplete = NBMEINEPCOJ;
		if (!(HBDENOOILBE is LAEBHMIKPNN) || HBDENOOILBE.EDJONGGPIBN != LAGDGBCOLJP.Battle)
		{
			return false;
		}
		HBDENOOILBE.OIDGFPIENGH((IABCJINPGJE core) =>
		{
			try
			{
				if (!(core is LAEBHMIKPNN lAEBHMIKPNN))
				{
					throw new InvalidOperationException("战斗逻辑 Core 尚未就绪");
				}
				KPMGCBPIFBH kPMGCBPIFBH = (lAEBHMIKPNN.NGLLJECHJBJ(CS_0024_003C_003E8__locals14.battleFieldIndex) ?? throw new InvalidOperationException($"战场索引不存在：{CS_0024_003C_003E8__locals14.battleFieldIndex}")).IDHPIPJFOED.EOOILKAEPBE(CS_0024_003C_003E8__locals14.stageSide, CS_0024_003C_003E8__locals14.stageRole);
				if (CS_0024_003C_003E8__locals14.requireBattleObject && kPMGCBPIFBH == null)
				{
					throw new InvalidOperationException(CS_0024_003C_003E8__locals14.spawnName + " 未创建战斗单位");
				}
				lAEBHMIKPNN.IJMGEPACICN();
				lAEBHMIKPNN.NCHAOPMPIGE()?.LPLMPNFJLMA(lAEBHMIKPNN);
				CS_0024_003C_003E8__locals14.onComplete?.Invoke(kPMGCBPIFBH?.GPNEDNDNELJ ?? 0, null);
			}
			catch (Exception ex)
			{
				CS_0024_003C_003E8__locals14.onComplete?.Invoke(0L, ex.Message);
			}
		});
		return true;
	}

	public static bool FCNICIDPCON(IABCJINPGJE HBDENOOILBE, Action<string> NBMEINEPCOJ = null)
	{
		NMEBMEBGPEG CS_0024_003C_003E8__locals3 = new NMEBMEBGPEG();
		CS_0024_003C_003E8__locals3.onComplete = NBMEINEPCOJ;
		if (!(HBDENOOILBE is LAEBHMIKPNN) || HBDENOOILBE.EDJONGGPIBN != LAGDGBCOLJP.Battle)
		{
			return false;
		}
		HBDENOOILBE.OIDGFPIENGH((IABCJINPGJE core) =>
		{
			try
			{
				core.NCHAOPMPIGE()?.LPLMPNFJLMA(core);
				CS_0024_003C_003E8__locals3.onComplete?.Invoke(null);
			}
			catch (Exception ex)
			{
				CS_0024_003C_003E8__locals3.onComplete?.Invoke(ex.Message);
			}
		});
		return true;
	}

	internal static bool CIDMEPDFGNC<T>(long EMNFNNCADOE, out T AAKDAINNPBB) where T : NDNCLKONPHL
	{
		if (!Unique.HKCCDPJNJKL(EMNFNNCADOE, out var FJLPDJOIEAI))
		{
			AAKDAINNPBB = null;
			return false;
		}
		return CIDMEPDFGNC<T>(FJLPDJOIEAI, out AAKDAINNPBB);
	}

	public static void PBMNBNNCFEF(long EMNFNNCADOE, List<GIKNDMOJLAH> GFEJEFPLLLB)
	{
		if (GFEJEFPLLLB == null || ICMHLHAMOJC == null)
		{
			return;
		}
		foreach (GIKNDMOJLAH item in GFEJEFPLLLB)
		{
			GIKNDMOJLAH LMEPMFFCJEA = item;
			foreach (JHIPCCLDIPC item2 in ICMHLHAMOJC.DIJNEGNMDGF)
			{
				item2.MEIBOCOIAKB.MGENFCLAJHM(in LMEPMFFCJEA);
			}
		}
	}

	public static APHHBDIIIAD EMHHMHFPLLI(long LAPHKKDGLKP)
	{
		if (!Unique.HKCCDPJNJKL(LAPHKKDGLKP, out var FJLPDJOIEAI))
		{
			return null;
		}
		Unique unique = new Unique(LAPHKKDGLKP);
		KPMGCBPIFBH kPMGCBPIFBH = ICMHLHAMOJC.DIJNEGNMDGF.get_Item((int)unique.Area)?.IDHPIPJFOED.DNBBMBFIJIP(FJLPDJOIEAI);
		if (kPMGCBPIFBH == null)
		{
			return null;
		}
		APHHBDIIIAD IDMNIAMDCLK = new APHHBDIIIAD();
		IDMNIAMDCLK.LHDLJFHBFHA = kPMGCBPIFBH.LHDLJFHBFHA;
		IDMNIAMDCLK.BMIIGAFHLBN = kPMGCBPIFBH.BMIIGAFHLBN;
		IDMNIAMDCLK.IMMLAELBCLA = (uint)kPMGCBPIFBH.MCGAGLHLLPG;
		IDMNIAMDCLK.DJOHIDAACAN = kPMGCBPIFBH.MOLMKCBPIAH;
		if (IDMNIAMDCLK.IMMLAELBCLA == 0)
		{
			switch (kPMGCBPIFBH.NLCEOGLCJCH)
			{
			case FEEBKCEFLHH.eMultiPartRole:
			{
				if (kPMGCBPIFBH.CIDMEPDFGNC(out KLKCECHCDCL AAKDAINNPBB2))
				{
					IDMNIAMDCLK.IMMLAELBCLA = AAKDAINNPBB2.IEGMEFADGHA;
				}
				break;
			}
			case FEEBKCEFLHH.eBodyPart:
			{
				if (kPMGCBPIFBH.CIDMEPDFGNC(out EFCPCOHNMBL AAKDAINNPBB))
				{
					IDMNIAMDCLK.IMMLAELBCLA = (uint)AAKDAINNPBB.BNGOFCCMLFP;
				}
				break;
			}
			}
		}
		IDMNIAMDCLK.LADOMFNPHAO = kPMGCBPIFBH.LADOMFNPHAO;
		AKMNOJIINDC(ref IDMNIAMDCLK, kPMGCBPIFBH);
		KBDOFLECFAA(ref IDMNIAMDCLK, kPMGCBPIFBH);
		OIFNNFKBLDD(ref IDMNIAMDCLK, kPMGCBPIFBH);
		return IDMNIAMDCLK;
	}

	public static bool LONNLABCGLP(IABCJINPGJE HBDENOOILBE, StageSide ECPLMNIMDGH, PEGMCKGFJHN GHFCEHFMNMO, Action<long, string> NBMEINEPCOJ = null)
	{
		if (GHFCEHFMNMO == null || !GHFCEHFMNMO.HBIMIOOGKMF.Any((BMGAHDAOKGN team) => team.BJHIGAPDGBP != 0))
		{
			return false;
		}
		FCLLMKKDFJD.ALMJDIMLMKA.EKIHNDPNNNP jJKDBCIMADP = new FCLLMKKDFJD.ALMJDIMLMKA.EKIHNDPNNNP
		{
			NPEBCGMOLHB = GHFCEHFMNMO.Clone()
		};
		return IMMIDHPDFAJ(HBDENOOILBE, ECPLMNIMDGH, jJKDBCIMADP, "SpawnSupport", 0, LPNDMMFCAKG: false, NBMEINEPCOJ);
	}

	public static void BCFHDEBAFEN(long EMNFNNCADOE)
	{
		if (!Unique.HKCCDPJNJKL(EMNFNNCADOE, out var FJLPDJOIEAI) || !CIDMEPDFGNC<PAHBFDAMEIH>(FJLPDJOIEAI, out var AAKDAINNPBB) || ICMHLHAMOJC == null)
		{
			return;
		}
		foreach (EGIAOLOPOLM item in AAKDAINNPBB.DIKIAIPKKEG)
		{
			foreach (JHIPCCLDIPC item2 in ICMHLHAMOJC.DIJNEGNMDGF)
			{
				item2.MEIBOCOIAKB.DCGJMGFKEPG(FJLPDJOIEAI, item.MCECGOJNAPA);
			}
		}
	}

	internal static void JPEFFCOGFLC(LAEBHMIKPNN EDLHCDFGJPN)
	{
		if (EDLHCDFGJPN == null)
		{
			ICMHLHAMOJC = null;
		}
		else if (EDLHCDFGJPN.EDJONGGPIBN == LAGDGBCOLJP.Battle)
		{
			ICMHLHAMOJC = EDLHCDFGJPN;
		}
	}

	public static void HABMCHPHLKJ(long EMNFNNCADOE, DevelopProperty ADDHGEFIMJO, int ININKAHFCEO, bool HGDLOJLGKDF)
	{
		if (Unique.HKCCDPJNJKL(EMNFNNCADOE, out var FJLPDJOIEAI) && CIDMEPDFGNC<GPCIGLFGLEC>(FJLPDJOIEAI, out var AAKDAINNPBB))
		{
			if (HGDLOJLGKDF)
			{
				AAKDAINNPBB.HABMCHPHLKJ(ADDHGEFIMJO, ININKAHFCEO, DJEIJMOADKC: true);
				return;
			}
			Unique unique = new Unique(EMNFNNCADOE);
			AEGAEGCFJAM aEGAEGCFJAM = ICMHLHAMOJC.DIJNEGNMDGF.get_Item((int)unique.Area).EBOOLDNBCKM;
			JBFOBBNJNJJ iJCDICKIPBJ = new JBFOBBNJNJJ
			{
				HDNOFLPMLOE = default,
				KKGEHCPMFDC = FJLPDJOIEAI,
				MOLMKCBPIAH = ADDHGEFIMJO,
				PNLGLJCACPE = ININKAHFCEO,
				AOLNEMEDBHL = default
			};
			aEGAEGCFJAM.HABMCHPHLKJ(iJCDICKIPBJ);
		}
	}

	public static bool BKFPNPHMEHG(IABCJINPGJE HBDENOOILBE, StageSide ECPLMNIMDGH, LLFAEHDEFDG KFHNHONLCKJ, Action<long, string> NBMEINEPCOJ = null)
	{
		if (KFHNHONLCKJ?.JKOHLEAJKCF == null)
		{
			return false;
		}
		FCLLMKKDFJD.ALMJDIMLMKA.EKIHNDPNNNP jJKDBCIMADP = new FCLLMKKDFJD.ALMJDIMLMKA.EKIHNDPNNNP
		{
			AFALBEJNOGK = KFHNHONLCKJ.Clone()
		};
		return IMMIDHPDFAJ(HBDENOOILBE, ECPLMNIMDGH, jJKDBCIMADP, "SpawnStageGun", 0, LPNDMMFCAKG: true, NBMEINEPCOJ);
	}

	public static void GGOEJNFGCND(long EMNFNNCADOE, DevelopProperty ADDHGEFIMJO, bool OLNJLCGMCGL)
	{
		if (CIDMEPDFGNC<GPCIGLFGLEC>(EMNFNNCADOE, out var AAKDAINNPBB))
		{
			if (OLNJLCGMCGL)
			{
				AAKDAINNPBB.GAKJKGJOCLO(ADDHGEFIMJO);
				AAKDAINNPBB.PDIEHAMOPCM(ADDHGEFIMJO);
			}
			else
			{
				AAKDAINNPBB.MLCIINKPKHM(ADDHGEFIMJO);
				AAKDAINNPBB.IGNAPHEDDAN(ADDHGEFIMJO);
			}
		}
	}

	public static bool FEBBDBGFPJJ(IABCJINPGJE HBDENOOILBE, StageSide ECPLMNIMDGH, HFMDMMDOOMO EIIFEPIOOIN, Action<long, string> NBMEINEPCOJ = null)
	{
		return FEBBDBGFPJJ(HBDENOOILBE, ECPLMNIMDGH, EIIFEPIOOIN, 0, NBMEINEPCOJ);
	}

	private static void KBDOFLECFAA(ref APHHBDIIIAD IDMNIAMDCLK, KPMGCBPIFBH EKPJEDFPBNJ)
	{
		IDMNIAMDCLK.HPEFJACMKGC = new List<LHLFLJJOHJM>();
		if (EKPJEDFPBNJ.CIDMEPDFGNC(out IKEHNJBMBPO AAKDAINNPBB))
		{
			for (int i = 0; i < AAKDAINNPBB.EPBFGENJKFI.Count; i++)
			{
				CGDNCFOLPIG cGDNCFOLPIG = AAKDAINNPBB.EPBFGENJKFI.get_Item(i);
				LHLFLJJOHJM item = new LHLFLJJOHJM
				{
					IMMLAELBCLA = cGDNCFOLPIG.IMMLAELBCLA,
					MOLMKCBPIAH = JPKBLHJDOAI.MEKONCAOKFG(cGDNCFOLPIG.OHJJNCNJCCN.MOLMKCBPIAH),
					JBIKOJNGKIP = cGDNCFOLPIG.OHJJNCNJCCN.JBIKOJNGKIP,
					JMPIFFCAGBG = cGDNCFOLPIG.OHJJNCNJCCN.JMPIFFCAGBG,
					EFIHLEPGFCE = (int)cGDNCFOLPIG.GJONFKHDAMJ.DNKINNAGKKE,
					EFBHPJFJBMC = cGDNCFOLPIG.OHJJNCNJCCN.EFBHPJFJBMC,
					OBMPCABEPHF = cGDNCFOLPIG.OHJJNCNJCCN.LCHEENAAGGA
				};
				IDMNIAMDCLK.HPEFJACMKGC.Add(item);
			}
		}
	}

	public static void IFNIFGDIAGK(bool NMBFAHLNFFF)
	{
		ICMHLHAMOJC.MJDAEMLDAOM.EDFGEAHLHIH = NMBFAHLNFFF;
	}
}
