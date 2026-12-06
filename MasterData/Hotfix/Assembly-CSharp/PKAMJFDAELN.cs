using System.Runtime.CompilerServices;

public struct PKAMJFDAELN
{
	[CompilerGenerated]
	private uint NOLPFDJFOIJ__BackingField;

	[CompilerGenerated]
	private uint HFPLFECKPFK__BackingField;

	[CompilerGenerated]
	private uint BMHGGMGPPCI__BackingField;

	[CompilerGenerated]
	private uint AIMOEOJKLJJ__BackingField;

	public uint GLMHFKJLMDP
	{
		[CompilerGenerated]
		get
		{
			return NOLPFDJFOIJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NOLPFDJFOIJ__BackingField = value;
		}
	}

	public uint HIHOPLBLHGM
	{
		[CompilerGenerated]
		get
		{
			return HFPLFECKPFK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HFPLFECKPFK__BackingField = value;
		}
	}

	public uint MFEDIPDEJIO
	{
		[CompilerGenerated]
		get
		{
			return BMHGGMGPPCI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BMHGGMGPPCI__BackingField = value;
		}
	}

	public uint NLCJHAFHLMG
	{
		[CompilerGenerated]
		get
		{
			return AIMOEOJKLJJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AIMOEOJKLJJ__BackingField = value;
		}
	}

	public static PKAMJFDAELN HJCMFABMKJP(uint HIHOPLBLHGM)
	{
		PKAMJFDAELN result = new PKAMJFDAELN
		{
			HIHOPLBLHGM = HIHOPLBLHGM
		};
		HAGAKAADOFL dataById = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(HIHOPLBLHGM);
		result.GLMHFKJLMDP = dataById.PLGPDIPMBIF;
		return result;
	}

	public static PKAMJFDAELN GFOMOLJDICA(FBGCLIOMHED MIMDOCKJIND, uint HIHOPLBLHGM)
	{
		return new PKAMJFDAELN
		{
			HIHOPLBLHGM = HIHOPLBLHGM,
			GLMHFKJLMDP = MIMDOCKJIND.OMPKIALFHKL,
			MFEDIPDEJIO = MIMDOCKJIND.FFILLFGDAOE,
			NLCJHAFHLMG = MIMDOCKJIND.OKKOOLHAJIJ
		};
	}

	public bool BDFCKFKNCJN()
	{
		return HIHOPLBLHGM != 0;
	}
}
