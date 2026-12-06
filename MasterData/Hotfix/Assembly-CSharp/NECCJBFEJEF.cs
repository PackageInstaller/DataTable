using System;
using System.Runtime.CompilerServices;

public sealed class NECCJBFEJEF
{
	[CompilerGenerated]
	private readonly uint AGBFGIDFHBL__BackingField;

	[CompilerGenerated]
	private readonly uint MHMKNKEHHPN__BackingField;

	[CompilerGenerated]
	private readonly int CNDOBNCAPCH__BackingField;

	[CompilerGenerated]
	private readonly string KBKPAGDPJJB__BackingField;

	public uint DDJBFOIOGCC
	{
		[CompilerGenerated]
		get
		{
			return AGBFGIDFHBL__BackingField;
		}
	}

	public uint HFECNFHCGGM
	{
		[CompilerGenerated]
		get
		{
			return MHMKNKEHHPN__BackingField;
		}
	}

	public int DMPHBCMIKDG
	{
		[CompilerGenerated]
		get
		{
			return CNDOBNCAPCH__BackingField;
		}
	}

	public string FEICOPKBHHI
	{
		[CompilerGenerated]
		get
		{
			return KBKPAGDPJJB__BackingField;
		}
	}

	public NECCJBFEJEF(uint PNFFHACFCAO, uint KOKKEMABOMA, int MFKPKHGPOCK, string FHNLOEPCEPJ)
	{
		if (PNFFHACFCAO == 0)
		{
			throw new ArgumentOutOfRangeException("lootId");
		}
		if (KOKKEMABOMA == 0)
		{
			throw new ArgumentOutOfRangeException("itemId");
		}
		if (string.IsNullOrWhiteSpace(FHNLOEPCEPJ))
		{
			throw new ArgumentException("Loot model node is empty.", "modelResource");
		}
		AGBFGIDFHBL__BackingField = PNFFHACFCAO;
		MHMKNKEHHPN__BackingField = KOKKEMABOMA;
		CNDOBNCAPCH__BackingField = MFKPKHGPOCK;
		KBKPAGDPJJB__BackingField = FHNLOEPCEPJ;
	}
}
