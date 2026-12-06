using System;
using System.Runtime.CompilerServices;

public struct OBOJLHAINBO
{
	public struct COPIBFDNLLC : IEquatable<COPIBFDNLLC>
	{
		public string BPOBEPCMNIC;

		public string GOKPNPOEGEA;

		public string DHJJFJMHEAJ;

		public string AEBLALNFAHP;

		public long EPFEHJOOPNG;

		public bool Equals(COPIBFDNLLC FAGMGGJEEDO)
		{
			if (BPOBEPCMNIC == FAGMGGJEEDO.BPOBEPCMNIC && GOKPNPOEGEA == FAGMGGJEEDO.GOKPNPOEGEA && DHJJFJMHEAJ == FAGMGGJEEDO.DHJJFJMHEAJ && AEBLALNFAHP == FAGMGGJEEDO.AEBLALNFAHP)
			{
				return EPFEHJOOPNG == FAGMGGJEEDO.EPFEHJOOPNG;
			}
			return false;
		}

		public override int GetHashCode()
		{
			return (((((((((BPOBEPCMNIC != null) ? BPOBEPCMNIC.GetHashCode() : 0) * 397) ^ ((GOKPNPOEGEA != null) ? GOKPNPOEGEA.GetHashCode() : 0)) * 397) ^ ((DHJJFJMHEAJ != null) ? DHJJFJMHEAJ.GetHashCode() : 0)) * 397) ^ ((AEBLALNFAHP != null) ? AEBLALNFAHP.GetHashCode() : 0)) * 397) ^ EPFEHJOOPNG.GetHashCode();
		}

		public override bool Equals(object BPNAMLNEDMJ)
		{
			if (BPNAMLNEDMJ is COPIBFDNLLC fAGMGGJEEDO)
			{
				return Equals(fAGMGGJEEDO);
			}
			return false;
		}

		[SpecialName]
		public static bool IBNIKKECHNI(COPIBFDNLLC MDANKFBCFDK, COPIBFDNLLC KOKKONFAHHP)
		{
			return !MDANKFBCFDK.Equals(KOKKONFAHHP);
		}

		[SpecialName]
		public static bool DPCKPIFHMEG(COPIBFDNLLC MDANKFBCFDK, COPIBFDNLLC KOKKONFAHHP)
		{
			return MDANKFBCFDK.Equals(KOKKONFAHHP);
		}
	}

	public string BPOBEPCMNIC;

	public string ILGALCAHIDL;

	public string DHJJFJMHEAJ;

	public string HDFJHJGLEGA;

	public long LAFMMFKCGPP;

	public string ABABDMGCIJF;

	public COPIBFDNLLC NEIDNKFENOL;

	public string GOKPNPOEGEA
	{
		get
		{
			if (EGENFPPNOPC)
			{
				return NEIDNKFENOL.GOKPNPOEGEA;
			}
			return ILGALCAHIDL;
		}
	}

	public string AEBLALNFAHP
	{
		get
		{
			if (EGENFPPNOPC)
			{
				return NEIDNKFENOL.AEBLALNFAHP;
			}
			return HDFJHJGLEGA;
		}
	}

	public long EPFEHJOOPNG
	{
		get
		{
			if (EGENFPPNOPC)
			{
				return NEIDNKFENOL.EPFEHJOOPNG;
			}
			return LAFMMFKCGPP;
		}
	}

	public bool EGENFPPNOPC => COPIBFDNLLC.IBNIKKECHNI(NEIDNKFENOL, default);
}
