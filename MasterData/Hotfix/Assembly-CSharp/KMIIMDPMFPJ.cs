using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

internal sealed class KMIIMDPMFPJ
{
	[CompilerGenerated]
	private readonly uint JEMIGFLHAIB__BackingField;

	[CompilerGenerated]
	private readonly int CFHMIKABAEG__BackingField;

	[CompilerGenerated]
	private readonly IReadOnlyList<LEANIKHENJN> JEILFHHEKIE__BackingField;

	[CompilerGenerated]
	private readonly IReadOnlyList<GDFLOOPKHLF> CMJNPCADGAL__BackingField;

	[CompilerGenerated]
	private readonly IReadOnlyList<GHFJBDFJMEM> EHMJEHDFPHA__BackingField;

	[CompilerGenerated]
	private readonly IReadOnlyList<GHFJBDFJMEM> JFPKHGOGDNG__BackingField;

	[CompilerGenerated]
	private readonly string KJLGGOBJBKG__BackingField;

	public uint NDHLCOMJLGA
	{
		[CompilerGenerated]
		get
		{
			return JEMIGFLHAIB__BackingField;
		}
	}

	public int CMAPDLIOADJ
	{
		[CompilerGenerated]
		get
		{
			return CFHMIKABAEG__BackingField;
		}
	}

	public IReadOnlyList<LEANIKHENJN> CGEIPFNNNGC
	{
		[CompilerGenerated]
		get
		{
			return JEILFHHEKIE__BackingField;
		}
	}

	public IReadOnlyList<GDFLOOPKHLF> PGGNNAMKGGK
	{
		[CompilerGenerated]
		get
		{
			return CMJNPCADGAL__BackingField;
		}
	}

	public IReadOnlyList<GHFJBDFJMEM> FEBIEAJEHGO
	{
		[CompilerGenerated]
		get
		{
			return EHMJEHDFPHA__BackingField;
		}
	}

	public IReadOnlyList<GHFJBDFJMEM> AFDBELMGMEP
	{
		[CompilerGenerated]
		get
		{
			return JFPKHGOGDNG__BackingField;
		}
	}

	public string BJCNDODJFKK
	{
		[CompilerGenerated]
		get
		{
			return KJLGGOBJBKG__BackingField;
		}
	}

	public int KGEOEMIDCDI
	{
		get
		{
			int num = 0;
			for (int i = 0; i < CGEIPFNNNGC.Count; i++)
			{
				if (CGEIPFNNNGC.get_Item(i).ABIBHIOHHEL != 0)
				{
					num++;
				}
			}
			return num;
		}
	}

	public KMIIMDPMFPJ(uint INJCHNFONDA, int BGDOLMNJGOA, IReadOnlyList<LEANIKHENJN> NFKHNKCGMMP, IReadOnlyList<GDFLOOPKHLF> DCIAPEFGHDL, IReadOnlyList<GHFJBDFJMEM> IHKLCPCAIMD, IReadOnlyList<GHFJBDFJMEM> GKCNLBNDMIJ, string AFMHMCDHALO)
	{
		JEMIGFLHAIB__BackingField = INJCHNFONDA;
		CFHMIKABAEG__BackingField = BGDOLMNJGOA;
		JEILFHHEKIE__BackingField = NFKHNKCGMMP ?? Array.Empty<LEANIKHENJN>();
		CMJNPCADGAL__BackingField = DCIAPEFGHDL ?? Array.Empty<GDFLOOPKHLF>();
		EHMJEHDFPHA__BackingField = IHKLCPCAIMD ?? Array.Empty<GHFJBDFJMEM>();
		JFPKHGOGDNG__BackingField = GKCNLBNDMIJ ?? Array.Empty<GHFJBDFJMEM>();
		KJLGGOBJBKG__BackingField = AFMHMCDHALO ?? string.Empty;
	}
}
