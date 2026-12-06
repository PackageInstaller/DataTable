using System;
using System.Runtime.CompilerServices;

public readonly struct ALBKEPNGEFN : IEquatable<ALBKEPNGEFN>
{
	[CompilerGenerated]
	private readonly ulong MGLCFOEIJIP__BackingField;

	[CompilerGenerated]
	private readonly PKCCHEMPLAH GGIBMDEDJKI__BackingField;

	public ulong JHOFKPPGHHH
	{
		[CompilerGenerated]
		get
		{
			return MGLCFOEIJIP__BackingField;
		}
	}

	public PKCCHEMPLAH NLCEOGLCJCH
	{
		[CompilerGenerated]
		get
		{
			return GGIBMDEDJKI__BackingField;
		}
	}

	public bool AFFJPPPMDLD => JHOFKPPGHHH != 0;

	public bool Equals(ALBKEPNGEFN FAGMGGJEEDO)
	{
		if (JHOFKPPGHHH == FAGMGGJEEDO.JHOFKPPGHHH)
		{
			return NLCEOGLCJCH == FAGMGGJEEDO.NLCEOGLCJCH;
		}
		return false;
	}

	public override bool Equals(object BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ is ALBKEPNGEFN fAGMGGJEEDO)
		{
			return Equals(fAGMGGJEEDO);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return ((int)JHOFKPPGHHH * 397) ^ (int)NLCEOGLCJCH;
	}

	public ALBKEPNGEFN(ulong ICKCKMBDHJO, PKCCHEMPLAH PAPJDGEPNMB)
	{
		MGLCFOEIJIP__BackingField = ICKCKMBDHJO;
		GGIBMDEDJKI__BackingField = PAPJDGEPNMB;
	}
}
