using System;

public struct OHMJJOBIMHE(HGDAPNHKOBM LJMIIGNOPLL, uint MFEDIPDEJIO, HGMCBKNLAEM EGPCDADEGAM, bool EMNDLLPGMCB = false) : IEquatable<OHMJJOBIMHE>
{
	public readonly HGDAPNHKOBM CIENNEBFEHB = LJMIIGNOPLL;

	public readonly uint GEHDGIPELJC = MFEDIPDEJIO;

	public readonly HGMCBKNLAEM KAALBFPOOKC = EGPCDADEGAM;

	public readonly bool DILOAJEMLCP = EMNDLLPGMCB;

	public string OIHEGFCFBPG
	{
		get
		{
			bool mAJCNGOOKII = CIENNEBFEHB.OEFBBEPHALG;
			return JKNBFPNKIAE.DDMGLHHCJAB(CIENNEBFEHB.IHOPFHFDILB(GEHDGIPELJC), KAIDMPGEKFL: false, mAJCNGOOKII);
		}
	}

	public override bool Equals(object BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ is OHMJJOBIMHE fAGMGGJEEDO)
		{
			return Equals(fAGMGGJEEDO);
		}
		return false;
	}

	public bool Equals(OHMJJOBIMHE FAGMGGJEEDO)
	{
		if (object.Equals(CIENNEBFEHB, FAGMGGJEEDO.CIENNEBFEHB) && GEHDGIPELJC == FAGMGGJEEDO.GEHDGIPELJC && object.Equals(KAALBFPOOKC, FAGMGGJEEDO.KAALBFPOOKC))
		{
			return DILOAJEMLCP == FAGMGGJEEDO.DILOAJEMLCP;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (((((CIENNEBFEHB != null) ? CIENNEBFEHB.GetHashCode() : 0) * 397) ^ ((KAALBFPOOKC != null) ? KAALBFPOOKC.GetHashCode() : 0)) + (int)(GEHDGIPELJC * 397)) ^ (DILOAJEMLCP ? 1 : 0);
	}
}
