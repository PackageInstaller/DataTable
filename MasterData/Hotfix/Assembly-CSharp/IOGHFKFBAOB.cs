using System.Runtime.CompilerServices;

internal class IOGHFKFBAOB
{
	[CompilerGenerated]
	private IOGHFKFBAOB MDNNKIFKMOO__BackingField;

	[CompilerGenerated]
	private bool IBOGIBDLANH__BackingField;

	[CompilerGenerated]
	private bool GEDKDBDKCJC__BackingField;

	public IOGHFKFBAOB MJKGBIBNEHC
	{
		[CompilerGenerated]
		get
		{
			return MDNNKIFKMOO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MDNNKIFKMOO__BackingField = value;
		}
	}

	public bool OFHODKOPCBH
	{
		[CompilerGenerated]
		get
		{
			return IBOGIBDLANH__BackingField;
		}
		[CompilerGenerated]
		set
		{
			IBOGIBDLANH__BackingField = value;
		}
	}

	public bool HLMMCJGOFMC
	{
		get
		{
			if (MJKGBIBNEHC != null)
			{
				if (!MJKGBIBNEHC.OFHODKOPCBH)
				{
					return MJKGBIBNEHC.HLMMCJGOFMC;
				}
				return true;
			}
			return false;
		}
	}

	public bool ONOAOOLPJJH
	{
		[CompilerGenerated]
		get
		{
			return GEDKDBDKCJC__BackingField;
		}
		[CompilerGenerated]
		set
		{
			GEDKDBDKCJC__BackingField = value;
		}
	}

	internal IOGHFKFBAOB(IOGHFKFBAOB NMMILDIJDLE)
	{
		MJKGBIBNEHC = NMMILDIJDLE;
	}

	internal void AEHNBLPGBFJ()
	{
		OFHODKOPCBH = false;
	}

	internal void MFIKEJMGCJM(NFFFEMMBPKK BLBAOLKJKLI, DPNANFLDBLE GOLBJICPKEE)
	{
		ONOAOOLPJJH = BLBAOLKJKLI.OMLFMNLNOCD(GOLBJICPKEE);
		OFHODKOPCBH = !ONOAOOLPJJH;
	}

	internal void MHMIAJHOPLM()
	{
		if (!ONOAOOLPJJH)
		{
			ONOAOOLPJJH = true;
			OFHODKOPCBH = false;
		}
		else
		{
			OFHODKOPCBH = true;
		}
	}

	internal void PJEHMIGLIHI(NFFFEMMBPKK BLBAOLKJKLI, DPNANFLDBLE GOLBJICPKEE)
	{
		if (!ONOAOOLPJJH)
		{
			ONOAOOLPJJH = BLBAOLKJKLI.OMLFMNLNOCD(GOLBJICPKEE);
			OFHODKOPCBH = !ONOAOOLPJJH;
		}
		else
		{
			OFHODKOPCBH = true;
		}
	}
}
