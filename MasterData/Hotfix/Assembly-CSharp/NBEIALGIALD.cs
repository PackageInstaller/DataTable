using System.Runtime.CompilerServices;
using UnityEngine;

public sealed class NBEIALGIALD
{
	[CompilerGenerated]
	private readonly ulong PJLGBBBEBEC__BackingField;

	[CompilerGenerated]
	private readonly uint BNIOLDMCNPP__BackingField;

	[CompilerGenerated]
	private readonly Vector3 GGGEKILGPAK__BackingField;

	[CompilerGenerated]
	private readonly float FNPLOIPDGHI__BackingField;

	[CompilerGenerated]
	private readonly uint EFMGLCMOFKC__BackingField;

	[CompilerGenerated]
	private readonly uint NPABLEKKHCE__BackingField;

	[CompilerGenerated]
	private readonly long MBMOJNFIKJE__BackingField;

	[CompilerGenerated]
	private readonly long HNCJIFAIPIB__BackingField;

	[CompilerGenerated]
	private readonly bool EJDALGJDDNN__BackingField;

	public ulong LBOBLPEGFIJ
	{
		[CompilerGenerated]
		get
		{
			return PJLGBBBEBEC__BackingField;
		}
	}

	public uint EGMMPPMFOHG
	{
		[CompilerGenerated]
		get
		{
			return BNIOLDMCNPP__BackingField;
		}
	}

	public Vector3 PKGABAEELAA
	{
		[CompilerGenerated]
		get
		{
			return GGGEKILGPAK__BackingField;
		}
	}

	public float CMGEDHLBNLI
	{
		[CompilerGenerated]
		get
		{
			return FNPLOIPDGHI__BackingField;
		}
	}

	public uint HDCOOJCBMDD
	{
		[CompilerGenerated]
		get
		{
			return EFMGLCMOFKC__BackingField;
		}
	}

	public uint MINALEJLDHM
	{
		[CompilerGenerated]
		get
		{
			return NPABLEKKHCE__BackingField;
		}
	}

	public long AEBPPLKJFOO
	{
		[CompilerGenerated]
		get
		{
			return MBMOJNFIKJE__BackingField;
		}
	}

	public long JGAAMPAAIDD
	{
		[CompilerGenerated]
		get
		{
			return HNCJIFAIPIB__BackingField;
		}
	}

	public bool MIFAJJGMOME
	{
		[CompilerGenerated]
		get
		{
			return EJDALGJDDNN__BackingField;
		}
	}

	public bool COICNIOPOCG(uint OHIEAEDCIGB)
	{
		if (MINALEJLDHM != 0)
		{
			return ACICDLHOIDK.NKPPALFJDKH(OHIEAEDCIGB, MINALEJLDHM);
		}
		return false;
	}

	public NBEIALGIALD(ulong COGHMMDJFOF, uint EBIKBKEKOHI, Vector3 NMKNAJPAIIM, float EBHHIOPELPO, long PGCHIDHDOHF, long LMKKMOCDHDL, uint PJAFKALODCF, uint PHPINDCGFFK, bool DIDOOFIMPHJ = false)
	{
		PJLGBBBEBEC__BackingField = COGHMMDJFOF;
		BNIOLDMCNPP__BackingField = EBIKBKEKOHI;
		GGGEKILGPAK__BackingField = NMKNAJPAIIM;
		FNPLOIPDGHI__BackingField = Mathf.Max(0f, EBHHIOPELPO);
		MBMOJNFIKJE__BackingField = PGCHIDHDOHF;
		HNCJIFAIPIB__BackingField = LMKKMOCDHDL;
		EFMGLCMOFKC__BackingField = PJAFKALODCF;
		NPABLEKKHCE__BackingField = PHPINDCGFFK;
		EJDALGJDDNN__BackingField = DIDOOFIMPHJ;
	}

	public bool COICNIOPOCG(long JKLLLBIGAEJ)
	{
		return COICNIOPOCG(ACICDLHOIDK.IDLNIOJGKJA(JKLLLBIGAEJ));
	}

	public NBEIALGIALD(ulong COGHMMDJFOF, uint EBIKBKEKOHI, Vector3 NMKNAJPAIIM, float EBHHIOPELPO, long PGCHIDHDOHF, long LMKKMOCDHDL, bool DIDOOFIMPHJ = false)
		: this(COGHMMDJFOF, EBIKBKEKOHI, NMKNAJPAIIM, EBHHIOPELPO, PGCHIDHDOHF, LMKKMOCDHDL, ACICDLHOIDK.IDLNIOJGKJA(PGCHIDHDOHF), ACICDLHOIDK.IDLNIOJGKJA(LMKKMOCDHDL), DIDOOFIMPHJ)
	{
	}
}
