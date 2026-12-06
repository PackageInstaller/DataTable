using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class LCGEBHBODNI
{
	[CompilerGenerated]
	private sealed class LBEHBAABGDJ
	{
		public LCGEBHBODNI _003C_003E4__this;

		public uint roomId;

		public PJOLOJOBHBJ placement;

		public LBEHBAABGDJ()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal bool EDLHPHDBOFI(uint occupantId)
		{
			if (_003C_003E4__this.NMGCEOBLEML.MIJJBCDJAMC(roomId, occupantId, out var FGBBNAOCOJJ))
			{
				return _003C_003E4__this.BLFOEJILJML.AHIKBHGHAMB(FGBBNAOCOJJ, placement);
			}
			return false;
		}

		internal bool NOGPCPMOENK(PJOLOJOBHBJ p)
		{
			return p.FGCKOBMEKBH == placement.MDCJADGDMAD;
		}
	}

	private readonly OEOHBJGGFKH KBGJBHJKHDM;

	private readonly MDMFKPKEGDA BLFOEJILJML;

	private readonly JDMKLIPEKKE NMGCEOBLEML;

	private bool JJNGFOLEBBA(PJOLOJOBHBJ IIFNEBFEMAN, PJOLOJOBHBJ NMMILDIJDLE, List<Vector2Int> HEMKLIACNEK, string EKIIHHPDCDG = null)
	{
		HashSet<Vector2Int> hashSet = new HashSet<Vector2Int>(NMGCEOBLEML.DBENNGEMGGM(KBGJBHJKHDM, NMMILDIJDLE.FCPGFIFHLFO, NMMILDIJDLE.NMKNAJPAIIM, NMMILDIJDLE.GPMJNEKMNGG, EKIIHHPDCDG, IIFNEBFEMAN.NMKNAJPAIIM.y));
		foreach (Vector2Int item in HEMKLIACNEK)
		{
			if (!hashSet.Contains(item))
			{
				return false;
			}
		}
		return true;
	}

	public int JALFBFGIGMI(uint LCFFDOIJLOM)
	{
		if (BLFOEJILJML.LAMPAGCCGMK.TryGetValue(LCFFDOIJLOM, out var value))
		{
			return value;
		}
		return 0;
	}

	public LCGEBHBODNI(OEOHBJGGFKH EALHLNCLHFO, JDMKLIPEKKE BCLHOEEIHEF, MDMFKPKEGDA OHOBGIGFMNL)
	{
		KBGJBHJKHDM = EALHLNCLHFO;
		BLFOEJILJML = OHOBGIGFMNL;
		NMGCEOBLEML = BCLHOEEIHEF;
	}

	public bool CKKAJFLFFAP(uint LCFFDOIJLOM, int GPBFNMIBNGM)
	{
		if (BLFOEJILJML.LAMPAGCCGMK.TryGetValue(LCFFDOIJLOM, out var value))
		{
			if (value <= 0)
			{
				return true;
			}
			return GPBFNMIBNGM < value;
		}
		return true;
	}

	public bool NLIJKJNPNLF(uint FGGOFDJBDKM, PJOLOJOBHBJ FGBBNAOCOJJ, List<Vector2Int> CGNLLOMBNLC, List<PJOLOJOBHBJ> IDLLCPMEBCG, HashSet<uint> HMNKCGEMEOP = null, string EKIIHHPDCDG = null, Dictionary<Vector2Int, HashSet<uint>> AEHJFIKHCDK = null)
	{
		LBEHBAABGDJ CS_0024_003C_003E8__locals13 = new LBEHBAABGDJ();
		CS_0024_003C_003E8__locals13._003C_003E4__this = this;
		CS_0024_003C_003E8__locals13.roomId = FGGOFDJBDKM;
		CS_0024_003C_003E8__locals13.placement = FGBBNAOCOJJ;
		if (!KBGJBHJKHDM.DLHGLOECPMF(CGNLLOMBNLC))
		{
			return false;
		}
		List<Vector2Int> list = new List<Vector2Int>();
		foreach (Vector2Int item in CGNLLOMBNLC)
		{
			if (KBGJBHJKHDM.GPINJKGCFKN(item))
			{
				list.Add(item);
			}
		}
		if (list.Count > 0)
		{
			return false;
		}
		Func<uint, bool> cLFHAKLGMDM = (uint occupantId) => CS_0024_003C_003E8__locals13._003C_003E4__this.NMGCEOBLEML.MIJJBCDJAMC(CS_0024_003C_003E8__locals13.roomId, occupantId, out var FGBBNAOCOJJ2) && CS_0024_003C_003E8__locals13._003C_003E4__this.BLFOEJILJML.AHIKBHGHAMB(FGBBNAOCOJJ2, CS_0024_003C_003E8__locals13.placement);
		if (KBGJBHJKHDM.KEBEACIBPEA(CGNLLOMBNLC, CS_0024_003C_003E8__locals13.placement.FGCKOBMEKBH, CS_0024_003C_003E8__locals13.placement.MDCJADGDMAD, HMNKCGEMEOP, AEHJFIKHCDK, cLFHAKLGMDM).Count > 0)
		{
			return false;
		}
		if (CS_0024_003C_003E8__locals13.placement.MDCJADGDMAD != 0)
		{
			PJOLOJOBHBJ pJOLOJOBHBJ = IDLLCPMEBCG.Find((PJOLOJOBHBJ p) => p.FGCKOBMEKBH == CS_0024_003C_003E8__locals13.placement.MDCJADGDMAD);
			if (pJOLOJOBHBJ == null)
			{
				return false;
			}
			if (!BLFOEJILJML.AHIKBHGHAMB(pJOLOJOBHBJ, CS_0024_003C_003E8__locals13.placement))
			{
				return false;
			}
			if (!JJNGFOLEBBA(CS_0024_003C_003E8__locals13.placement, pJOLOJOBHBJ, CGNLLOMBNLC, EKIIHHPDCDG))
			{
				return false;
			}
		}
		return true;
	}
}
