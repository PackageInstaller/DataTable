using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using LitJson;

public sealed class PHEEPCOGGGB
{
	private sealed class LEDGEDJDIBF : IServiceProvider
	{
		private readonly IServiceProvider NAKAJGEGJLN;

		private readonly PHKIDNIIPKM PHONDGJHHKF;

		public LEDGEDJDIBF(IServiceProvider LNGFPOLKLOJ, PHKIDNIIPKM EGGMLHAMKEM)
		{
			NAKAJGEGJLN = LNGFPOLKLOJ;
			PHONDGJHHKF = EGGMLHAMKEM ?? FKDKHAPECOI.IMEHFOJFKKB;
		}

		public object GetService(Type DMNIDNJNJEF)
		{
			object obj = NAKAJGEGJLN?.GetService(DMNIDNJNJEF);
			if (obj == null && DMNIDNJNJEF == typeof(PHKIDNIIPKM))
			{
				return PHONDGJHHKF;
			}
			return obj;
		}
	}

	private readonly object IIEDBKJCKGO = new object();

	private readonly Dictionary<string, GKDENDBBCFE> COMKIEPMBOB = new Dictionary<string, GKDENDBBCFE>(StringComparer.Ordinal);

	private readonly Dictionary<string, CBMJPGFPLMM> KNJFKLAAHCB = new Dictionary<string, CBMJPGFPLMM>(StringComparer.Ordinal);

	private readonly Dictionary<string, DDPOKCJKIIF> OFFCJMMDNGN = new Dictionary<string, DDPOKCJKIIF>(StringComparer.Ordinal);

	[CompilerGenerated]
	private PHKIDNIIPKM GEFCEGEFDBM__BackingField = FKDKHAPECOI.IMEHFOJFKKB;

	public const int IGNHJDNHOAG = 0;

	public const int GKOOEPPCLAN = -1;

	public const int HKGNIDLEPIK = -2;

	public const int OHGABAAPFOO = -3;

	public const int OGGIPFOAPOD = -4;

	public const int BIJNBJEJPGB = -5;

	public const int ANPGGJHMLHG = -6;

	public const int DCLDFIGILGB = -7;

	public PHKIDNIIPKM NEFHLLBFFFJ
	{
		[CompilerGenerated]
		get
		{
			return GEFCEGEFDBM__BackingField;
		}
		[CompilerGenerated]
		set
		{
			GEFCEGEFDBM__BackingField = value;
		}
	}

	public int JGHEDGEEGGI(IServiceProvider HPAFDLBKJEA, string LOFOELMBDBM, JsonData EANBKMBGOBJ, out MLDEKKGCFHG HMPGACADKNP, PHKIDNIIPKM EGGMLHAMKEM = null)
	{
		EGGMLHAMKEM = EGGMLHAMKEM ?? FKDKHAPECOI.IMEHFOJFKKB;
		HMPGACADKNP = null;
		DDPOKCJKIIF value;
		lock (IIEDBKJCKGO)
		{
			if (!OFFCJMMDNGN.TryGetValue(LOFOELMBDBM, out value))
			{
				return -5;
			}
		}
		try
		{
			HMPGACADKNP = value.CPHAJOBJLKL(EOKGDCKADGC(HPAFDLBKJEA, EGGMLHAMKEM), EANBKMBGOBJ);
			if (HMPGACADKNP == null)
			{
				EGGMLHAMKEM.CMHFCBLMKEL(AAILEJPJKEC.Error, "[Registry] CreateUtilityScorer factory returned null. name=" + LOFOELMBDBM);
				return -7;
			}
			return 0;
		}
		catch (Exception arg)
		{
			EGGMLHAMKEM.CMHFCBLMKEL(AAILEJPJKEC.Error, $"[Registry] CreateUtilityScorer factory exception. name={LOFOELMBDBM}, ex={arg}");
			return -6;
		}
	}

	public int DMIFLEEGBLH(IServiceProvider HPAFDLBKJEA, string LOFOELMBDBM, JsonData EANBKMBGOBJ, out BPIGECPAGPF NBFLHGBNAPM, PHKIDNIIPKM EGGMLHAMKEM = null)
	{
		EGGMLHAMKEM = EGGMLHAMKEM ?? FKDKHAPECOI.IMEHFOJFKKB;
		NBFLHGBNAPM = null;
		CBMJPGFPLMM value;
		lock (IIEDBKJCKGO)
		{
			if (!KNJFKLAAHCB.TryGetValue(LOFOELMBDBM, out value))
			{
				return -5;
			}
		}
		try
		{
			NBFLHGBNAPM = value.CPHAJOBJLKL(EOKGDCKADGC(HPAFDLBKJEA, EGGMLHAMKEM), EANBKMBGOBJ);
			if (NBFLHGBNAPM == null)
			{
				EGGMLHAMKEM.CMHFCBLMKEL(AAILEJPJKEC.Error, "[Registry] CreateCondition factory returned null. name=" + LOFOELMBDBM);
				return -7;
			}
			return 0;
		}
		catch (Exception arg)
		{
			EGGMLHAMKEM.CMHFCBLMKEL(AAILEJPJKEC.Error, $"[Registry] CreateCondition factory exception. name={LOFOELMBDBM}, ex={arg}");
			return -6;
		}
	}

	private static int HBADCEFODGB<TFactory>(object GHKBODMCNCP, Dictionary<string, TFactory> PGBOJOIBNEE, string LOFOELMBDBM, TFactory BKBECJGLENL, PHKIDNIIPKM EGGMLHAMKEM, string KAAFGNGLFGL) where TFactory : class
	{
		EGGMLHAMKEM = EGGMLHAMKEM ?? FKDKHAPECOI.IMEHFOJFKKB;
		if (string.IsNullOrWhiteSpace(LOFOELMBDBM))
		{
			EGGMLHAMKEM.CMHFCBLMKEL(AAILEJPJKEC.Error, "[Registry] Register" + KAAFGNGLFGL + " 失败：名称为空，已跳过。");
			return -1;
		}
		if (BKBECJGLENL == null)
		{
			EGGMLHAMKEM.CMHFCBLMKEL(AAILEJPJKEC.Error, "[Registry] Register" + KAAFGNGLFGL + " 失败：factory 为空，已跳过。name=" + LOFOELMBDBM);
			return -2;
		}
		lock (GHKBODMCNCP)
		{
			if (PGBOJOIBNEE.ContainsKey(LOFOELMBDBM))
			{
				EGGMLHAMKEM.CMHFCBLMKEL(AAILEJPJKEC.Error, "[Registry] Register" + KAAFGNGLFGL + " 失败：名称重复，已跳过。name=" + LOFOELMBDBM);
				return -3;
			}
			PGBOJOIBNEE.set_Item(LOFOELMBDBM, BKBECJGLENL);
			return 0;
		}
	}

	public int MLGBPJDKCCH(string LOFOELMBDBM, GKDENDBBCFE BKBECJGLENL)
	{
		return HBADCEFODGB(IIEDBKJCKGO, COMKIEPMBOB, LOFOELMBDBM, BKBECJGLENL, NEFHLLBFFFJ, "Action");
	}

	public int ODMBGDJNCFO(string LOFOELMBDBM, DDPOKCJKIIF BKBECJGLENL)
	{
		return HBADCEFODGB(IIEDBKJCKGO, OFFCJMMDNGN, LOFOELMBDBM, BKBECJGLENL, NEFHLLBFFFJ, "UtilityScorer");
	}

	public int KJDKBIFNCLI(IServiceProvider HPAFDLBKJEA, string LOFOELMBDBM, JsonData EANBKMBGOBJ, out KJACHEJHFFE EKKHGACDHMG, PHKIDNIIPKM EGGMLHAMKEM = null)
	{
		EGGMLHAMKEM = EGGMLHAMKEM ?? FKDKHAPECOI.IMEHFOJFKKB;
		EKKHGACDHMG = null;
		GKDENDBBCFE value;
		lock (IIEDBKJCKGO)
		{
			if (!COMKIEPMBOB.TryGetValue(LOFOELMBDBM, out value))
			{
				return -5;
			}
		}
		try
		{
			EKKHGACDHMG = value.CPHAJOBJLKL(EOKGDCKADGC(HPAFDLBKJEA, EGGMLHAMKEM), EANBKMBGOBJ);
			if (EKKHGACDHMG == null)
			{
				EGGMLHAMKEM.CMHFCBLMKEL(AAILEJPJKEC.Error, "[Registry] CreateAction factory returned null. name=" + LOFOELMBDBM);
				return -7;
			}
			return 0;
		}
		catch (Exception arg)
		{
			EGGMLHAMKEM.CMHFCBLMKEL(AAILEJPJKEC.Error, $"[Registry] CreateAction factory exception. name={LOFOELMBDBM}, ex={arg}");
			return -6;
		}
	}

	public int IIHDKEOFGGI(string LOFOELMBDBM, CBMJPGFPLMM BKBECJGLENL)
	{
		return HBADCEFODGB(IIEDBKJCKGO, KNJFKLAAHCB, LOFOELMBDBM, BKBECJGLENL, NEFHLLBFFFJ, "Condition");
	}

	private static IServiceProvider EOKGDCKADGC(IServiceProvider HPAFDLBKJEA, PHKIDNIIPKM EGGMLHAMKEM)
	{
		return new LEDGEDJDIBF(HPAFDLBKJEA, EGGMLHAMKEM);
	}
}
