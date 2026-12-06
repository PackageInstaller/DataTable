using System;
using System.Runtime.CompilerServices;

public struct IHPFJLJLMBD : IEquatable<IHPFJLJLMBD>
{
	public static readonly IHPFJLJLMBD GBAGCEGMLIF = new IHPFJLJLMBD(0L, 0u, 0L);

	[CompilerGenerated]
	private readonly long PODCBBBFBJM__BackingField;

	[CompilerGenerated]
	private readonly uint BFDAMIEGIOD__BackingField;

	[CompilerGenerated]
	private readonly long KOGBBBOOAGI__BackingField;

	public long EEKPIJAHOFK
	{
		[CompilerGenerated]
		get
		{
			return PODCBBBFBJM__BackingField;
		}
	}

	public uint EEIHHPDOLBF
	{
		[CompilerGenerated]
		get
		{
			return BFDAMIEGIOD__BackingField;
		}
	}

	public long LOJJJJDGOKB
	{
		[CompilerGenerated]
		get
		{
			return KOGBBBOOAGI__BackingField;
		}
	}

	public bool ACICCCDGLIF
	{
		get
		{
			if (EEKPIJAHOFK <= 0)
			{
				return EEIHHPDOLBF == 0;
			}
			return false;
		}
	}

	public IHPFJLJLMBD(long FJLPDJOIEAI, uint IMMJDDPMPDO, long CGPDPNMJNGG)
	{
		PODCBBBFBJM__BackingField = FJLPDJOIEAI;
		BFDAMIEGIOD__BackingField = IMMJDDPMPDO;
		KOGBBBOOAGI__BackingField = CGPDPNMJNGG;
	}

	public bool EFCMENNDHPI(CMJBPEFDOOH OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI == null || !OIAPNLFMIFI.EOJFIBDOMOI)
		{
			return false;
		}
		if (EEKPIJAHOFK > 0 && OIAPNLFMIFI.EEKPIJAHOFK != EEKPIJAHOFK)
		{
			return false;
		}
		if (EEIHHPDOLBF != 0)
		{
			return OIAPNLFMIFI.EEIHHPDOLBF == EEIHHPDOLBF;
		}
		return true;
	}

	public override int GetHashCode()
	{
		return (int)(((uint)(EEKPIJAHOFK.GetHashCode() * 397) ^ EEIHHPDOLBF) * 397) ^ LOJJJJDGOKB.GetHashCode();
	}

	public bool Equals(IHPFJLJLMBD FAGMGGJEEDO)
	{
		if (EEKPIJAHOFK == FAGMGGJEEDO.EEKPIJAHOFK && EEIHHPDOLBF == FAGMGGJEEDO.EEIHHPDOLBF)
		{
			return LOJJJJDGOKB == FAGMGGJEEDO.LOJJJJDGOKB;
		}
		return false;
	}

	public override bool Equals(object BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ is IHPFJLJLMBD fAGMGGJEEDO)
		{
			return Equals(fAGMGGJEEDO);
		}
		return false;
	}
}
