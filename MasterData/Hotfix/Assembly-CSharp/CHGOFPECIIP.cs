using System;

public struct CHGOFPECIIP(HGDAPNHKOBM LJMIIGNOPLL, uint MFEDIPDEJIO, HGMCBKNLAEM EGPCDADEGAM) : IEquatable<CHGOFPECIIP>
{
	public readonly HGDAPNHKOBM LAMOCODCMGK = LJMIIGNOPLL;

	public readonly HGMCBKNLAEM ADJMMMLNCDK = EGPCDADEGAM;

	public readonly uint GEHDGIPELJC = MFEDIPDEJIO;

	public bool Equals(CHGOFPECIIP FAGMGGJEEDO)
	{
		if (object.Equals(LAMOCODCMGK, FAGMGGJEEDO.LAMOCODCMGK) && object.Equals(ADJMMMLNCDK, FAGMGGJEEDO.ADJMMMLNCDK))
		{
			return object.Equals(GEHDGIPELJC, FAGMGGJEEDO.GEHDGIPELJC);
		}
		return false;
	}

	public override bool Equals(object BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ is CHGOFPECIIP fAGMGGJEEDO)
		{
			return Equals(fAGMGGJEEDO);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return ((((LAMOCODCMGK != null) ? LAMOCODCMGK.GetHashCode() : 0) * 397) ^ ((ADJMMMLNCDK != null) ? ADJMMMLNCDK.GetHashCode() : 0)) + (int)GEHDGIPELJC;
	}
}
