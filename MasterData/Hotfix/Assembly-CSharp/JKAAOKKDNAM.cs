using System.Runtime.CompilerServices;

public class JKAAOKKDNAM : APIAHJFDKDN
{
	[CompilerGenerated]
	private uint NDBJAGFJBBP__BackingField;

	[CompilerGenerated]
	private uint OGDMAPJCLOG__BackingField;

	[CompilerGenerated]
	private readonly global::OCKAAAOJGID<GLMNOCAOGNG> DKNDMIJPKPP__BackingField = new global::OCKAAAOJGID<GLMNOCAOGNG>();

	public uint JPMADBNFNEF
	{
		[CompilerGenerated]
		get
		{
			return NDBJAGFJBBP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NDBJAGFJBBP__BackingField = value;
		}
	}

	public uint GEAAHJFFIMG
	{
		[CompilerGenerated]
		get
		{
			return OGDMAPJCLOG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OGDMAPJCLOG__BackingField = value;
		}
	}

	public global::OCKAAAOJGID<GLMNOCAOGNG> NGHMHHLCKCF
	{
		[CompilerGenerated]
		get
		{
			return DKNDMIJPKPP__BackingField;
		}
	}

	public uint LCKKOAMANJN(uint COFDEACNPKF)
	{
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public bool AMLCEPNAIFD(uint AFGIIBLMMGI)
	{
		if (AFGIIBLMMGI == 0 || JPMADBNFNEF == AFGIIBLMMGI)
		{
			return false;
		}
		JPMADBNFNEF = AFGIIBLMMGI;
		GEAAHJFFIMG = 0u;
		NGHMHHLCKCF.KPOBJBNKLJP(GLMNOCAOGNG.Switch);
		return true;
	}

	public bool OBOHAPIECNH(uint CCFNJIAIHMB)
	{
		if (CCFNJIAIHMB == 0)
		{
			return true;
		}
		if (GEAAHJFFIMG < CCFNJIAIHMB)
		{
			return false;
		}
		GEAAHJFFIMG -= CCFNJIAIHMB;
		NGHMHHLCKCF.KPOBJBNKLJP(GLMNOCAOGNG.Fire);
		return true;
	}

	public void IIJJPCODFOF(uint AFGIIBLMMGI, uint CCFNJIAIHMB)
	{
		bool num = JPMADBNFNEF != AFGIIBLMMGI || GEAAHJFFIMG != CCFNJIAIHMB;
		JPMADBNFNEF = AFGIIBLMMGI;
		GEAAHJFFIMG = CCFNJIAIHMB;
		if (num)
		{
			NGHMHHLCKCF.KPOBJBNKLJP(GLMNOCAOGNG.ServerSync);
		}
	}

	public uint JNHIGGEGKON(uint BDOHMKMIAJL, uint LDBHHOJGMIC, uint FKDGPJPAIAP = 0u)
	{
		if (BDOHMKMIAJL == 0)
		{
			return 0u;
		}
		uint num = ((GEAAHJFFIMG != 0) ? LDBHHOJGMIC : 0u);
		long num2 = (long)BDOHMKMIAJL - (long)GEAAHJFFIMG + num;
		if (num2 <= 0)
		{
			return 0u;
		}
		uint num3 = (uint)num2;
		GEAAHJFFIMG += num3;
		NGHMHHLCKCF.KPOBJBNKLJP(GLMNOCAOGNG.Reload);
		return num3;
	}
}
