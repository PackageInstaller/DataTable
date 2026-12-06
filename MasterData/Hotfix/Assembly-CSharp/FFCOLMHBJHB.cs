using UnityEngine;

public static class FFCOLMHBJHB
{
	private readonly struct NIGLACDHNFO(int OHMOPGFMDLD, float IJANCPEJPBA, float KAPFPJGADNO, float OLIMBPEFBFO, float KCLCACCBGJH)
	{
		public const float IMMFOEPONEE = 0.001f;

		public const float NKJJKFKJPHA = 1.0000001E-06f;

		public const int LHMBMPHAPNJ = 2;

		public readonly int JDEJPKJAMLE = OHMOPGFMDLD;

		public readonly float CCBDKPBHMFK = IJANCPEJPBA;

		public readonly float FKAFODDFOEL = KAPFPJGADNO;

		public readonly float PHJPKDECOHA = OLIMBPEFBFO;

		public readonly float CACNCJCLNGL = KCLCACCBGJH;

		public float EPAELNJDOFK => CCBDKPBHMFK / 2f;
	}

	private static readonly NIGLACDHNFO HLGCIMCMCNO = new NIGLACDHNFO(1, 0.01f, 0.5f, 0.5f, 0.1f);

	internal static bool MLOGFJGFFEA(BCPEHIMIDCE MKEOJELDMHD, Vector3 CONEILLICCH, Vector3 GEFAECMLEPM, out Vector3 NMNCCBMLBHG)
	{
		NMNCCBMLBHG = Vector3.zero;
		if (MKEOJELDMHD == null || !MKEOJELDMHD.CJMIODAMPAK || !MJEPONAECEG(CONEILLICCH) || !MJEPONAECEG(GEFAECMLEPM))
		{
			return false;
		}
		Vector3 vector = new Vector3(GEFAECMLEPM.x, 0f, GEFAECMLEPM.z);
		if (vector.sqrMagnitude <= 1.0000001E-06f)
		{
			return false;
		}
		NIGLACDHNFO hLGCIMCMCNO = HLGCIMCMCNO;
		if (!JNOKBJCLFHF(MKEOJELDMHD, CONEILLICCH, hLGCIMCMCNO, out var GHOPEGKKGML) || FLPEPDAKLLN(GHOPEGKKGML, CONEILLICCH) > hLGCIMCMCNO.CCBDKPBHMFK * hLGCIMCMCNO.CCBDKPBHMFK)
		{
			return false;
		}
		Vector3 normalized = vector.normalized;
		if (!MKEOJELDMHD.IMHBIDPMKNF(GHOPEGKKGML, GHOPEGKKGML + normalized * hLGCIMCMCNO.CACNCJCLNGL, hLGCIMCMCNO.JDEJPKJAMLE, out var KDOGBLGEPFJ, out var AOAIDJBOEHA) || !MJEPONAECEG(KDOGBLGEPFJ) || !MJEPONAECEG(AOAIDJBOEHA))
		{
			return false;
		}
		Vector3 lhs = KDOGBLGEPFJ - GHOPEGKKGML;
		lhs.y = 0f;
		AOAIDJBOEHA.y = 0f;
		if (lhs.magnitude > hLGCIMCMCNO.CACNCJCLNGL + hLGCIMCMCNO.CCBDKPBHMFK || Vector3.Dot(lhs, normalized) < -0.001f || AOAIDJBOEHA.sqrMagnitude <= 1.0000001E-06f)
		{
			return false;
		}
		Vector3 vector2 = Vector3.Cross(Vector3.up, AOAIDJBOEHA).normalized;
		Vector3 rhs = Vector3.Cross(Vector3.up, normalized);
		if (Vector3.Dot(vector2, rhs) < 0f)
		{
			vector2 = -vector2;
		}
		float num = Mathf.Min(vector.magnitude, hLGCIMCMCNO.CACNCJCLNGL);
		float num2 = float.NegativeInfinity;
		bool flag = false;
		Vector3 vector3 = AOAIDJBOEHA.normalized;
		if (Vector3.Dot(vector3, normalized) > 0f)
		{
			vector3 = -vector3;
		}
		for (int i = 0; i < 5 && !((i == 2) & flag); i++)
		{
			Vector3 vector4;
			if (i >= 2)
			{
				vector4 = i switch
				{
					3 => (vector3 - vector2).normalized, 
					2 => (vector3 + vector2).normalized, 
					_ => vector3, 
				};
			}
			else
			{
				vector4 = ((i == 0) ? vector2 : (-vector2));
			}
			float num3 = Vector3.Dot(vector4, normalized);
			if ((!flag || !(num3 <= num2 + 1.0000001E-06f)) && HECNKCCBJOP(MKEOJELDMHD, GHOPEGKKGML, GHOPEGKKGML + vector4 * hLGCIMCMCNO.CACNCJCLNGL, hLGCIMCMCNO, out var GHOPEGKKGML2) && HECNKCCBJOP(MKEOJELDMHD, GHOPEGKKGML2, GHOPEGKKGML2 + normalized * hLGCIMCMCNO.CACNCJCLNGL, hLGCIMCMCNO, out var GHOPEGKKGML3) && (i < 2 || !(Vector3.Dot(GHOPEGKKGML3 - GHOPEGKKGML, normalized) <= 0.001f)) && HECNKCCBJOP(MKEOJELDMHD, GHOPEGKKGML, GHOPEGKKGML + vector4 * num, hLGCIMCMCNO, out var GHOPEGKKGML4))
			{
				Vector3 vector5 = GHOPEGKKGML4 - CONEILLICCH;
				if (DBHCADJJEMC(vector4 * num, vector5))
				{
					NMNCCBMLBHG = vector5;
					num2 = num3;
					flag = true;
				}
			}
		}
		return flag;
	}

	private static bool HECNKCCBJOP(BCPEHIMIDCE MKEOJELDMHD, Vector3 CONEILLICCH, Vector3 IEELGIJIDAL, NIGLACDHNFO JLGHAFBMMJN, out Vector3 GHOPEGKKGML)
	{
		if (!JNOKBJCLFHF(MKEOJELDMHD, IEELGIJIDAL, JLGHAFBMMJN, out GHOPEGKKGML))
		{
			return false;
		}
		if (!(FLPEPDAKLLN(IEELGIJIDAL, GHOPEGKKGML) <= JLGHAFBMMJN.CCBDKPBHMFK * JLGHAFBMMJN.CCBDKPBHMFK))
		{
			return false;
		}
		Vector3 KDOGBLGEPFJ;
		Vector3 AOAIDJBOEHA;
		return !MKEOJELDMHD.IMHBIDPMKNF(CONEILLICCH, GHOPEGKKGML, JLGHAFBMMJN.JDEJPKJAMLE, out KDOGBLGEPFJ, out AOAIDJBOEHA);
	}

	private static bool MHAONHPDDCP(BCPEHIMIDCE MKEOJELDMHD, Vector3 CONEILLICCH, Vector3 IEELGIJIDAL, int KEJKDFLOHNN, out Vector3 PNNDJLHJMIO)
	{
		PNNDJLHJMIO = CONEILLICCH;
		if (!MJEPONAECEG(CONEILLICCH) || !MJEPONAECEG(IEELGIJIDAL))
		{
			return false;
		}
		if ((IEELGIJIDAL - CONEILLICCH).sqrMagnitude <= 1.0000001E-06f)
		{
			return false;
		}
		NIGLACDHNFO hLGCIMCMCNO = HLGCIMCMCNO;
		if (!JNOKBJCLFHF(MKEOJELDMHD, CONEILLICCH, hLGCIMCMCNO, out var GHOPEGKKGML))
		{
			return false;
		}
		Vector3 rhs = IEELGIJIDAL - GHOPEGKKGML;
		if (!MKEOJELDMHD.IMHBIDPMKNF(GHOPEGKKGML, IEELGIJIDAL, hLGCIMCMCNO.JDEJPKJAMLE, out var KDOGBLGEPFJ, out var AOAIDJBOEHA))
		{
			PNNDJLHJMIO = IEELGIJIDAL;
			return true;
		}
		if (!MJEPONAECEG(KDOGBLGEPFJ))
		{
			return false;
		}
		Vector3 vector = KDOGBLGEPFJ - GHOPEGKKGML;
		float magnitude = vector.magnitude;
		if (magnitude > rhs.magnitude + hLGCIMCMCNO.FKAFODDFOEL || (magnitude > 0.001f && Vector3.Dot(vector, rhs) <= 0f))
		{
			return false;
		}
		if (magnitude - hLGCIMCMCNO.CCBDKPBHMFK <= 0.001f)
		{
			if (!CEMKBIJPIEM(MKEOJELDMHD, GHOPEGKKGML, IEELGIJIDAL, AOAIDJBOEHA, hLGCIMCMCNO, KEJKDFLOHNN, out var PNNDJLHJMIO2))
			{
				return false;
			}
			PNNDJLHJMIO = PNNDJLHJMIO2;
			return true;
		}
		Vector3 vector2 = vector / magnitude;
		Vector3 oPADFCOKLIM = KDOGBLGEPFJ - vector2 * hLGCIMCMCNO.CCBDKPBHMFK;
		if (!JNOKBJCLFHF(MKEOJELDMHD, oPADFCOKLIM, hLGCIMCMCNO, out var GHOPEGKKGML2))
		{
			return false;
		}
		float num = Vector3.Dot(GHOPEGKKGML2 - GHOPEGKKGML, vector2);
		if (num <= 0.001f || num > magnitude - hLGCIMCMCNO.EPAELNJDOFK)
		{
			return false;
		}
		if (MKEOJELDMHD.IMHBIDPMKNF(GHOPEGKKGML, GHOPEGKKGML2, hLGCIMCMCNO.JDEJPKJAMLE, out var _, out var _))
		{
			return false;
		}
		PNNDJLHJMIO = GHOPEGKKGML2;
		if (CEMKBIJPIEM(MKEOJELDMHD, GHOPEGKKGML2, IEELGIJIDAL, AOAIDJBOEHA, hLGCIMCMCNO, KEJKDFLOHNN, out var PNNDJLHJMIO3))
		{
			PNNDJLHJMIO = PNNDJLHJMIO3;
		}
		return true;
	}

	internal static bool OLOMPIPJEIM(Vector3 CONEILLICCH, Vector3 JCECOLIPJCB)
	{
		return FLPEPDAKLLN(CONEILLICCH, JCECOLIPJCB) <= 1.0000001E-06f;
	}

	private static bool CEMKBIJPIEM(BCPEHIMIDCE MKEOJELDMHD, Vector3 CONEILLICCH, Vector3 IEELGIJIDAL, Vector3 EDMLKCMJGCP, NIGLACDHNFO JLGHAFBMMJN, int KEJKDFLOHNN, out Vector3 PNNDJLHJMIO)
	{
		PNNDJLHJMIO = CONEILLICCH;
		if (KEJKDFLOHNN <= 0 || !MJEPONAECEG(EDMLKCMJGCP))
		{
			return false;
		}
		EDMLKCMJGCP.y = 0f;
		if (EDMLKCMJGCP.sqrMagnitude <= 1.0000001E-06f)
		{
			return false;
		}
		EDMLKCMJGCP.Normalize();
		Vector3 vector = IEELGIJIDAL - CONEILLICCH;
		Vector3 vector2 = vector - EDMLKCMJGCP * Vector3.Dot(vector, EDMLKCMJGCP);
		Vector3 rhs = new Vector3(vector2.x, 0f, vector2.z);
		if (rhs.sqrMagnitude <= 1.0000001E-06f)
		{
			return false;
		}
		if (!JNOKBJCLFHF(MKEOJELDMHD, CONEILLICCH + vector2, JLGHAFBMMJN, out var GHOPEGKKGML))
		{
			return false;
		}
		Vector3 vector3 = GHOPEGKKGML - CONEILLICCH;
		Vector3 lhs = new Vector3(vector3.x, 0f, vector3.z);
		float num = rhs.magnitude + 0.001f;
		if (Mathf.Abs(Vector3.Dot(lhs, EDMLKCMJGCP)) > JLGHAFBMMJN.EPAELNJDOFK || Vector3.Dot(lhs, rhs) <= 0f || lhs.sqrMagnitude > num * num)
		{
			return false;
		}
		return MHAONHPDDCP(MKEOJELDMHD, CONEILLICCH, GHOPEGKKGML, KEJKDFLOHNN - 1, out PNNDJLHJMIO);
	}

	internal static bool DBHCADJJEMC(Vector3 OCBEAFCDHJO, Vector3 MMKLPJMBNDM)
	{
		if (!MJEPONAECEG(OCBEAFCDHJO) || !MJEPONAECEG(MMKLPJMBNDM) || Mathf.Abs(MMKLPJMBNDM.y - OCBEAFCDHJO.y) > HLGCIMCMCNO.PHJPKDECOHA)
		{
			return false;
		}
		OCBEAFCDHJO.y = 0f;
		MMKLPJMBNDM.y = 0f;
		if (MMKLPJMBNDM.sqrMagnitude > 1.0000001E-06f && Vector3.Dot(OCBEAFCDHJO, MMKLPJMBNDM) > 0f)
		{
			return (MMKLPJMBNDM - OCBEAFCDHJO).sqrMagnitude <= 1.0000001E-06f;
		}
		return false;
	}

	private static float FLPEPDAKLLN(Vector3 NEBKGLLPBPC, Vector3 DKHAJKOJBHF)
	{
		Vector3 vector = NEBKGLLPBPC - DKHAJKOJBHF;
		return vector.x * vector.x + vector.z * vector.z;
	}

	public static bool MHAONHPDDCP(BCPEHIMIDCE MKEOJELDMHD, Vector3 CONEILLICCH, Vector3 IEELGIJIDAL, out Vector3 PNNDJLHJMIO)
	{
		return MHAONHPDDCP(MKEOJELDMHD, CONEILLICCH, IEELGIJIDAL, 2, out PNNDJLHJMIO);
	}

	private static bool JNOKBJCLFHF(BCPEHIMIDCE MKEOJELDMHD, Vector3 OPADFCOKLIM, NIGLACDHNFO JLGHAFBMMJN, out Vector3 GHOPEGKKGML)
	{
		float fLFFOBIOCPG = Mathf.Sqrt(JLGHAFBMMJN.FKAFODDFOEL * JLGHAFBMMJN.FKAFODDFOEL + JLGHAFBMMJN.PHJPKDECOHA * JLGHAFBMMJN.PHJPKDECOHA);
		if (!MKEOJELDMHD.OFBICPGPCLK(OPADFCOKLIM, fLFFOBIOCPG, JLGHAFBMMJN.JDEJPKJAMLE, out GHOPEGKKGML) || !MJEPONAECEG(GHOPEGKKGML))
		{
			return false;
		}
		Vector3 vector = GHOPEGKKGML - OPADFCOKLIM;
		if (vector.x * vector.x + vector.z * vector.z <= JLGHAFBMMJN.FKAFODDFOEL * JLGHAFBMMJN.FKAFODDFOEL)
		{
			return Mathf.Abs(vector.y) <= JLGHAFBMMJN.PHJPKDECOHA;
		}
		return false;
	}

	internal static bool MJEPONAECEG(Vector3 OPADFCOKLIM)
	{
		if (!float.IsNaN(OPADFCOKLIM.x) && !float.IsInfinity(OPADFCOKLIM.x) && !float.IsNaN(OPADFCOKLIM.y) && !float.IsInfinity(OPADFCOKLIM.y) && !float.IsNaN(OPADFCOKLIM.z))
		{
			return !float.IsInfinity(OPADFCOKLIM.z);
		}
		return false;
	}
}
