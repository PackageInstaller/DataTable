using System;
using System.Runtime.CompilerServices;
using GF2.FixedMath;

public class CBEFMOADBJF : LBMGEGBDLAJ
{
	private const int IIDDKIPAGHL = 1000;

	public const int CDANAHHNLPH = 300;

	[CompilerGenerated]
	private int GMNKMDPDPPB__BackingField;

	[CompilerGenerated]
	private int BKEHKPLGOPK__BackingField;

	[CompilerGenerated]
	private int FPOKKBLIIBK__BackingField;

	[CompilerGenerated]
	private int ONCBAJBIIID__BackingField;

	[CompilerGenerated]
	private PFOKKIECJCM DAPPCIHNMPB__BackingField;

	public int BFOOLIADKKB
	{
		[CompilerGenerated]
		get
		{
			return GMNKMDPDPPB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GMNKMDPDPPB__BackingField = value;
		}
	}

	public int DJOJMPAKNLC
	{
		[CompilerGenerated]
		get
		{
			return BKEHKPLGOPK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BKEHKPLGOPK__BackingField = value;
		}
	}

	public int FPHIJNDINMM
	{
		[CompilerGenerated]
		get
		{
			return FPOKKBLIIBK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FPOKKBLIIBK__BackingField = value;
		}
	}

	public int MIJMPKFNCIF
	{
		[CompilerGenerated]
		get
		{
			return ONCBAJBIIID__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ONCBAJBIIID__BackingField = value;
		}
	}

	public PFOKKIECJCM JOKDBOIDAEF
	{
		[CompilerGenerated]
		get
		{
			return DAPPCIHNMPB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DAPPCIHNMPB__BackingField = value;
		}
	}

	public int PNNOHKDJCJO(int CJNEODFGAGP, int HNAIFPFIFON)
	{
		if (CJNEODFGAGP <= 0)
		{
			return HNAIFPFIFON;
		}
		return Math.Max(MIJMPKFNCIF, HNAIFPFIFON - CJNEODFGAGP * FPHIJNDINMM);
	}

	public fix64 PHEJKLDDDHC(fix64 JKCMMPAILDD, int CJNEODFGAGP)
	{
		if (CJNEODFGAGP <= 0)
		{
			return JKCMMPAILDD;
		}
		return fix64.ECFJNJHLJDG(fix64.MEKONCAOKFG(DJOJMPAKNLC), fix64.LIPKFHHPDOF(JKCMMPAILDD, fix64.MEKONCAOKFG(CJNEODFGAGP * BFOOLIADKKB)));
	}

	private static int GBMHPMKPFPH(string FCMKJABEDAA, int ILCDJPJKMIA)
	{
		if (!int.TryParse(FCMKJABEDAA, out var result))
		{
			NKPCJIMOOLG.HCACLDKOOCC($"[弹射] SpecilScript参数解析失败:{FCMKJABEDAA}, 使用默认值:{ILCDJPJKMIA}");
			return ILCDJPJKMIA;
		}
		return result;
	}

	public void LPGHBBNLIFA(HOOKCBGHHLC LKALAAJENMF)
	{
		BFOOLIADKKB = 0;
		DJOJMPAKNLC = 1000;
		FPHIJNDINMM = 0;
		MIJMPKFNCIF = 0;
		JOKDBOIDAEF = new PFOKKIECJCM
		{
			DNKINNAGKKE = 300
		};
		if (!string.IsNullOrEmpty(LKALAAJENMF.MEJOFNCHJJB))
		{
			JOKDBOIDAEF = new PFOKKIECJCM(LKALAAJENMF.MEJOFNCHJJB);
		}
		if (!string.IsNullOrEmpty(LKALAAJENMF.FDCGGBBONOA))
		{
			string[] array = LKALAAJENMF.FDCGGBBONOA.Split(FOLNGIKNDAM.DLOCGCPIOLD);
			if (array.Length != 0)
			{
				BFOOLIADKKB = GBMHPMKPFPH(array[0], 0);
			}
			if (array.Length > 1)
			{
				DJOJMPAKNLC = GBMHPMKPFPH(array[1], 1000);
			}
			if (array.Length > 2)
			{
				FPHIJNDINMM = GBMHPMKPFPH(array[2], 0);
			}
			if (array.Length > 3)
			{
				MIJMPKFNCIF = GBMHPMKPFPH(array[3], 0);
			}
		}
	}
}
