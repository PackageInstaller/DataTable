using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;

public sealed class CEJFFOIOEOF : ODIIHJFHOJD
{
	[CompilerGenerated]
	private HMDCIHOCKPM EIJPCJIILFC__BackingField;

	[CompilerGenerated]
	private MKJJGBIFPPL PBHNCBPFOBB__BackingField;

	[CompilerGenerated]
	private AMINIABJBLC PBAHPMAOHBB__BackingField;

	private readonly bool NCDKNMOCJPO;

	public static long HOLINPNMPGD = 30000L;

	[Obsolete("已改为按墙钟时间节流，请改用 PerfLogIntervalMs；本字段不再生效。")]
	public static int JKDMGHFACFC = 30;

	public static Action<string> FGGGGDBLECM;

	private static long PMMLFPOGFNI;

	private static long BFGFECPAEGG;

	private static long ACOLLCCDCKP;

	private static long LMEJMFACBIO;

	private static long PHAKDJBOFPN;

	private static long AEIEDACDFFC;

	[CompilerGenerated]
	private readonly PHKIDNIIPKM GEFCEGEFDBM__BackingField;

	internal HMDCIHOCKPM MEEDMDMIPFM
	{
		[CompilerGenerated]
		get
		{
			return EIJPCJIILFC__BackingField;
		}
		[CompilerGenerated]
		set
		{
			EIJPCJIILFC__BackingField = value;
		}
	}

	internal MKJJGBIFPPL HPDKHEDKEFP
	{
		[CompilerGenerated]
		get
		{
			return PBHNCBPFOBB__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PBHNCBPFOBB__BackingField = value;
		}
	}

	internal AMINIABJBLC KFFDPKCLPJH
	{
		[CompilerGenerated]
		get
		{
			return PBAHPMAOHBB__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PBAHPMAOHBB__BackingField = value;
		}
	}

	public bool HCFEIIEPDDO => NCDKNMOCJPO;

	public PHKIDNIIPKM NEFHLLBFFFJ
	{
		[CompilerGenerated]
		get
		{
			return GEFCEGEFDBM__BackingField;
		}
	}

	internal void FAJBJNMDMIC(KJACHEJHFFE EKKHGACDHMG)
	{
		if (EKKHGACDHMG == null)
		{
			return;
		}
		if (NCDKNMOCJPO)
		{
			try
			{
				EKKHGACDHMG.PGOBNPCMNHA();
				return;
			}
			catch
			{
				return;
			}
		}
		EKKHGACDHMG.PGOBNPCMNHA();
	}

	internal KJDPLLNIBGE HIELMAKKNNG(KJACHEJHFFE EKKHGACDHMG, ENDHLKKDEPG JDNMKPCKAOB)
	{
		if (EKKHGACDHMG == null)
		{
			return KJDPLLNIBGE.FAIL;
		}
		if (NCDKNMOCJPO)
		{
			try
			{
				return EKKHGACDHMG.LNKGGAMBIDN(JDNMKPCKAOB);
			}
			catch
			{
				return KJDPLLNIBGE.FAIL;
			}
		}
		return EKKHGACDHMG.LNKGGAMBIDN(JDNMKPCKAOB);
	}

	public ENDHLKKDEPG GOFOFPIGLJI()
	{
		return new ENDHLKKDEPG
		{
			HPDKHEDKEFP = HPDKHEDKEFP,
			KFFDPKCLPJH = KFFDPKCLPJH
		};
	}

	private static void LFIJEBENBJM(long LNGLKIGCHGM, long NPCCFMGCDCI)
	{
		PMMLFPOGFNI += LNGLKIGCHGM;
		BFGFECPAEGG++;
		LMEJMFACBIO += LNGLKIGCHGM;
		AEIEDACDFFC++;
		if (LNGLKIGCHGM > PHAKDJBOFPN)
		{
			PHAKDJBOFPN = LNGLKIGCHGM;
		}
		Action<string> fGGGGDBLECM = FGGGGDBLECM;
		if (fGGGGDBLECM == null)
		{
			ACOLLCCDCKP = 0L;
			return;
		}
		if (ACOLLCCDCKP == 0L)
		{
			ACOLLCCDCKP = NPCCFMGCDCI;
			LMEJMFACBIO = 0L;
			PHAKDJBOFPN = 0L;
			AEIEDACDFFC = 0L;
			return;
		}
		long frequency = Stopwatch.Frequency;
		long num = (NPCCFMGCDCI - ACOLLCCDCKP) * 1000 / frequency;
		long num2 = ((HOLINPNMPGD > 0) ? HOLINPNMPGD : 30000);
		if (num >= num2)
		{
			double num3 = (double)LMEJMFACBIO * 1000.0 / (double)frequency;
			double num4 = ((num > 0) ? (num3 / (double)num * 100.0) : 0.0);
			double num5 = (double)PHAKDJBOFPN * 1000.0 / (double)frequency;
			double num6 = ((AEIEDACDFFC > 0) ? (num3 / (double)AEIEDACDFFC) : 0.0);
			double num7 = (double)PMMLFPOGFNI * 1000.0 / (double)frequency;
			fGGGGDBLECM($"[Perf] window={num}ms execs={AEIEDACDFFC} ai={num3:F1}ms ratio={num4:F2}% maxExec={num5:F2}ms avgExec={num6:F3}ms | total execs={BFGFECPAEGG} ai={num7:F1}ms");
			ACOLLCCDCKP = NPCCFMGCDCI;
			LMEJMFACBIO = 0L;
			PHAKDJBOFPN = 0L;
			AEIEDACDFFC = 0L;
		}
	}

	internal long DEAHEEIOFKI(MLDEKKGCFHG EKKHGACDHMG, ENDHLKKDEPG JDNMKPCKAOB)
	{
		if (EKKHGACDHMG == null)
		{
			return 0L;
		}
		if (NCDKNMOCJPO)
		{
			try
			{
				return EKKHGACDHMG.OOPCDMFNNIE(JDNMKPCKAOB);
			}
			catch
			{
				return 0L;
			}
		}
		return EKKHGACDHMG.OOPCDMFNNIE(JDNMKPCKAOB);
	}

	public static void OJADKFDGFAI()
	{
		PMMLFPOGFNI = 0L;
		BFGFECPAEGG = 0L;
		ACOLLCCDCKP = 0L;
		LMEJMFACBIO = 0L;
		PHAKDJBOFPN = 0L;
		AEIEDACDFFC = 0L;
	}

	public int EDHOHDPAJDD(int OHGNCLJIIIE)
	{
		if (HPDKHEDKEFP == null || OHGNCLJIIIE <= 0)
		{
			return 0;
		}
		return HPDKHEDKEFP.HNEGHFKKBBJ(OHGNCLJIIIE);
	}

	internal CEJFFOIOEOF(MKJJGBIFPPL BELBFACBIAH, AMINIABJBLC FCCOCILHOGN, bool NNNCHNJHNAF, PHKIDNIIPKM EGGMLHAMKEM)
	{
		HPDKHEDKEFP = BELBFACBIAH;
		KFFDPKCLPJH = FCCOCILHOGN;
		NCDKNMOCJPO = NNNCHNJHNAF;
		GEFCEGEFDBM__BackingField = EGGMLHAMKEM ?? FKDKHAPECOI.IMEHFOJFKKB;
	}

	public static CEJFFOIOEOF EPBGECLOGCC(bool NNNCHNJHNAF)
	{
		return CPHAJOBJLKL(null, null, NNNCHNJHNAF);
	}

	internal KJDPLLNIBGE NKJKPDHHBMD(BPIGECPAGPF NBFLHGBNAPM, ENDHLKKDEPG JDNMKPCKAOB)
	{
		if (NBFLHGBNAPM == null)
		{
			return KJDPLLNIBGE.FAIL;
		}
		KJDPLLNIBGE kJDPLLNIBGE;
		if (NCDKNMOCJPO)
		{
			try
			{
				kJDPLLNIBGE = NBFLHGBNAPM.AMAINBNGKAK(JDNMKPCKAOB);
			}
			catch
			{
				return KJDPLLNIBGE.FAIL;
			}
		}
		else
		{
			kJDPLLNIBGE = NBFLHGBNAPM.AMAINBNGKAK(JDNMKPCKAOB);
		}
		if (kJDPLLNIBGE == KJDPLLNIBGE.RUNNING)
		{
			throw new InvalidOperationException("Condition '" + NBFLHGBNAPM.GetType().Name + "' returned RUNNING, which is not allowed.");
		}
		return kJDPLLNIBGE;
	}

	public static CEJFFOIOEOF CPHAJOBJLKL(MKJJGBIFPPL BELBFACBIAH, AMINIABJBLC FCCOCILHOGN, bool NNNCHNJHNAF, PHKIDNIIPKM EGGMLHAMKEM = null)
	{
		return new CEJFFOIOEOF(BELBFACBIAH ?? new ENDHLKKDEPG.OOJMLHLOLMA(), FCCOCILHOGN ?? new ENDHLKKDEPG.MFNMGGBMFMP(), NNNCHNJHNAF, EGGMLHAMKEM ?? FKDKHAPECOI.IMEHFOJFKKB);
	}

	public KJDPLLNIBGE LNKGGAMBIDN(ENDHLKKDEPG JDNMKPCKAOB)
	{
		if (JDNMKPCKAOB == null)
		{
			JDNMKPCKAOB = GOFOFPIGLJI();
		}
		if (MEEDMDMIPFM == null)
		{
			return KJDPLLNIBGE.FAIL;
		}
		long timestamp = Stopwatch.GetTimestamp();
		KJDPLLNIBGE kJDPLLNIBGE = MEEDMDMIPFM.AEPFHCIDOCF(JDNMKPCKAOB);
		long timestamp2 = Stopwatch.GetTimestamp();
		LFIJEBENBJM(timestamp2 - timestamp, timestamp2);
		if (PCLKIPPKHDH.BMHOJFOBCCH(JLFPDEGDKBI.Tick))
		{
			PCLKIPPKHDH.CMHFCBLMKEL(this, JLFPDEGDKBI.Tick, "root", "ai_bt", $"tick result={kJDPLLNIBGE}");
		}
		return kJDPLLNIBGE;
	}
}
