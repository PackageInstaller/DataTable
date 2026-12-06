using System.Collections.Generic;
using System.Runtime.CompilerServices;

public sealed class FPICFBDDLLD
{
	private readonly List<uint> LDACIIGPNJL;

	[CompilerGenerated]
	private readonly PHOLGLFPJLJ GKDMMKGKKDG__BackingField;

	[CompilerGenerated]
	private readonly bool KCGFNIBJOCG__BackingField;

	public PHOLGLFPJLJ BHHGAOODPKH
	{
		[CompilerGenerated]
		get
		{
			return GKDMMKGKKDG__BackingField;
		}
	}

	public IReadOnlyList<uint> FLIDBOPDCLF => LDACIIGPNJL;

	public bool IAIOGMANCFD
	{
		[CompilerGenerated]
		get
		{
			return KCGFNIBJOCG__BackingField;
		}
	}

	public FPICFBDDLLD(PHOLGLFPJLJ EKKHGACDHMG, IEnumerable<uint> HMCKGIABEOB, bool DHECAFCMFKM)
	{
		GKDMMKGKKDG__BackingField = EKKHGACDHMG;
		LDACIIGPNJL = ((HMCKGIABEOB == null) ? new List<uint>() : new List<uint>(HMCKGIABEOB));
		KCGFNIBJOCG__BackingField = DHECAFCMFKM;
	}
}
