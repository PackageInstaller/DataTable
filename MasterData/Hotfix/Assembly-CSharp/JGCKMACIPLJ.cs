using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

internal sealed class JGCKMACIPLJ
{
	[CompilerGenerated]
	private readonly uint MHMKNKEHHPN__BackingField;

	[CompilerGenerated]
	private readonly uint ENIMJOFJHDP__BackingField;

	[CompilerGenerated]
	private readonly IReadOnlyList<GDFLOOPKHLF> CMJNPCADGAL__BackingField;

	[CompilerGenerated]
	private readonly IReadOnlyList<GDFLOOPKHLF> JNODKKPHJAD__BackingField;

	[CompilerGenerated]
	private readonly IReadOnlyList<GHFJBDFJMEM> DPHKPIHBAJJ__BackingField;

	public uint HFECNFHCGGM
	{
		[CompilerGenerated]
		get
		{
			return MHMKNKEHHPN__BackingField;
		}
	}

	public uint HOGEDBMMJEP
	{
		[CompilerGenerated]
		get
		{
			return ENIMJOFJHDP__BackingField;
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

	public IReadOnlyList<GDFLOOPKHLF> IFCLAAOHMKG
	{
		[CompilerGenerated]
		get
		{
			return JNODKKPHJAD__BackingField;
		}
	}

	public IReadOnlyList<GHFJBDFJMEM> JEPNCEMPIPJ
	{
		[CompilerGenerated]
		get
		{
			return DPHKPIHBAJJ__BackingField;
		}
	}

	public bool MOEIMBCDOIG
	{
		get
		{
			if (HOGEDBMMJEP == 1)
			{
				return JEPNCEMPIPJ.Count > 0;
			}
			return false;
		}
	}

	public string BHMKCLNBGIJ
	{
		get
		{
			if (!MOEIMBCDOIG)
			{
				return string.Empty;
			}
			return JEPNCEMPIPJ.get_Item(0).MOLMKCBPIAH;
		}
	}

	public JGCKMACIPLJ(uint KOKKEMABOMA, uint NADDHCAIPHF, IReadOnlyList<GDFLOOPKHLF> DCIAPEFGHDL, IReadOnlyList<GDFLOOPKHLF> LMDKPKMBONP, IReadOnlyList<GHFJBDFJMEM> PECHCGIGDGI)
	{
		MHMKNKEHHPN__BackingField = KOKKEMABOMA;
		ENIMJOFJHDP__BackingField = NADDHCAIPHF;
		CMJNPCADGAL__BackingField = DCIAPEFGHDL ?? Array.Empty<GDFLOOPKHLF>();
		JNODKKPHJAD__BackingField = LMDKPKMBONP ?? Array.Empty<GDFLOOPKHLF>();
		DPHKPIHBAJJ__BackingField = PECHCGIGDGI ?? Array.Empty<GHFJBDFJMEM>();
	}
}
