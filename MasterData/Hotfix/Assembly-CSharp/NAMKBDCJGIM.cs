using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

public class NAMKBDCJGIM
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct KJHANBOJPAB
	{
		public Vector3 p0;

		public Vector3 delta;

		public float halfHeight;

		public float radiusSqr;

		public bool hasHit;

		public float bestT;

		public Vector3 bestPoint;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct GKLFDGLBOMK
	{
		public Matrix4x4 w2l_c;

		public Vector3 offset_c;

		public Vector3 size_c;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct BBGFPCCGODI
	{
		public float halfAngle;

		public float sectorRadius;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct NBOIPPIDDOP
	{
		public NAMKBDCJGIM _003C_003E4__this;

		public Matrix4x4 w2l_c;

		public Vector3 offset_c;

		public Vector3 size_c;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct IPEOBIPICNJ
	{
		public Vector3 p0;

		public Vector3 delta;

		public float halfHeight;

		public float radiusSqr;

		public bool hasHit;

		public float bestT;

		public Vector3 bestPoint;
	}

	private const float BHLKFAOFBKK = 1E-05f;

	private Vector3[] OGLGHCEFPKL = new Vector3[8];

	private Vector2[] NHCJLEBDEOP = new Vector2[3];

	private Vector2[] PEAOOPCAHIF = new Vector2[3];

	private Vector3[] AGEFFNLIMBA = new Vector3[2];

	private Vector3[] HBMIEFKJJGP = new Vector3[3];

	public bool NPDJJPAKGEG(Vector3 HIBJHKBGELE, float KKLLNAOJDIL, Matrix4x4 EPJNBAHKKHA, Matrix4x4 IKNPFPLGLKG, Vector3 PPHDILGPPFD, Vector3 JFONODCBAGC, ref Vector3 CDDENBGIPKG)
	{
		Vector3 vector = IKNPFPLGLKG.MultiplyPoint(HIBJHKBGELE) - PPHDILGPPFD;
		float x = JFONODCBAGC.x;
		float num = JFONODCBAGC.y * 0.5f;
		float num2 = Mathf.Sqrt(vector.x * vector.x + vector.z * vector.z);
		float num3 = Mathf.Max(0f, num2 - x);
		float num4 = Mathf.Max(0f, Mathf.Abs(vector.y) - num);
		if (num3 * num3 + num4 * num4 > KKLLNAOJDIL * KKLLNAOJDIL + 1E-05f)
		{
			return false;
		}
		Vector3 vector2 = vector;
		vector2.y = Mathf.Clamp(vector.y, 0f - num, num);
		if (num2 > x)
		{
			float num5 = x / num2;
			vector2.x *= num5;
			vector2.z *= num5;
		}
		CDDENBGIPKG = EPJNBAHKKHA.MultiplyPoint(vector2 + PPHDILGPPFD);
		return true;
	}

	public bool NPDJJPAKGEG(Vector3 HIBJHKBGELE, float KKLLNAOJDIL, Matrix4x4 EPJNBAHKKHA, Matrix4x4 IKNPFPLGLKG, Vector3 PPHDILGPPFD, Vector3 JFONODCBAGC)
	{
		Vector3 vector = IKNPFPLGLKG.MultiplyPoint(HIBJHKBGELE) - PPHDILGPPFD;
		float x = JFONODCBAGC.x;
		float num = JFONODCBAGC.y * 0.5f;
		float num2 = Mathf.Sqrt(vector.x * vector.x + vector.z * vector.z);
		float num3 = Mathf.Max(0f, num2 - x);
		float num4 = Mathf.Max(0f, Mathf.Abs(vector.y) - num);
		return num3 * num3 + num4 * num4 <= KKLLNAOJDIL * KKLLNAOJDIL + 1E-05f;
	}

	public bool MMJEICBNJKF(Matrix4x4 OBFNEJPDNLD, Matrix4x4 GHBCDANPMDI, Vector3 FNIGPHEPFJP, float HFDPEPLOOGA, float GNOCJFGCECL, float DMDHHKAKIGL, Vector3 HIBJHKBGELE, float KKLLNAOJDIL, ref Vector3 CDDENBGIPKG)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public bool NLCFINFOPLC(Matrix4x4 OBFNEJPDNLD, Matrix4x4 GHBCDANPMDI, Vector3 FNIGPHEPFJP, Vector3 FGJCBEHNEDM, Matrix4x4 BJAPDDLGEFO, Vector3 MOCMDKFFJOA, Vector3 KLHNHHCBEDN, ref Vector3 PLBJLNMMDCI)
	{
		if (!NLCFINFOPLC(OBFNEJPDNLD, GHBCDANPMDI, FNIGPHEPFJP, FGJCBEHNEDM, BJAPDDLGEFO, MOCMDKFFJOA, KLHNHHCBEDN))
		{
			return false;
		}
		PDOJLHLLMNI(OBFNEJPDNLD, GHBCDANPMDI, FNIGPHEPFJP, FGJCBEHNEDM, BJAPDDLGEFO, MOCMDKFFJOA, out var EDMLKCMJGCP, out var LDIAGNFNACK);
		float num = Mathf.Sqrt(EDMLKCMJGCP.x * EDMLKCMJGCP.x + EDMLKCMJGCP.z * EDMLKCMJGCP.z);
		float num2 = ((num > 0f) ? (Mathf.Abs(KLHNHHCBEDN.x) / num) : 0f);
		Vector3 vector = new Vector3(EDMLKCMJGCP.x * num2, Mathf.Sign(EDMLKCMJGCP.y) * Mathf.Abs(KLHNHHCBEDN.y) * 0.5f, EDMLKCMJGCP.z * num2);
		float num3 = Vector3.Dot(EDMLKCMJGCP, vector);
		Vector3 point = ((num3 > 0f) ? (MOCMDKFFJOA - vector * (LDIAGNFNACK / num3)) : MOCMDKFFJOA);
		PLBJLNMMDCI = BJAPDDLGEFO.MultiplyPoint3x4(point);
		return true;
	}

	public bool OGPLFGFCIEN(Vector3 KDBNEJJLEJH, Vector3 GLHAHEGCOED, Vector3[] CFGCMFJLFID, ref Vector3 CDDENBGIPKG)
	{
		Vector3 vector = GLHAHEGCOED - KDBNEJJLEJH;
		vector.Normalize();
		Vector3 rhs = CFGCMFJLFID[1] - CFGCMFJLFID[0];
		Vector3 rhs2 = CFGCMFJLFID[2] - CFGCMFJLFID[0];
		Vector3 lhs = Vector3.Cross(vector, rhs2);
		float num = Vector3.Dot(lhs, rhs);
		if ((double)Mathf.Abs(num) < 1E-06)
		{
			return false;
		}
		Vector3 vector2 = KDBNEJJLEJH - CFGCMFJLFID[0];
		float num2 = Vector3.Dot(lhs, vector2) / num;
		if (num2 < 0f || num2 > 1f)
		{
			return false;
		}
		Vector3 lhs2 = Vector3.Cross(vector2, rhs);
		float num3 = Vector3.Dot(lhs2, vector) / num;
		if (num3 < 0f || num2 + num3 > 1f)
		{
			return false;
		}
		float num4 = Vector3.Dot(lhs2, rhs2) / num;
		if (num4 < 0f || num4 > Vector3.Distance(KDBNEJJLEJH, GLHAHEGCOED))
		{
			return false;
		}
		CDDENBGIPKG = KDBNEJJLEJH + num4 * vector;
		return true;
	}

	private float NDKLGKLCHIB(float DHGMFPJDFNG)
	{
		float num = Mathf.Abs(DHGMFPJDFNG) * 0.5f;
		if (num > 180f)
		{
			num = 180f;
		}
		return num;
	}

	public bool IFOBPNLDECA(Matrix4x4 OBFNEJPDNLD, Matrix4x4 GHBCDANPMDI, Vector3 FNIGPHEPFJP, Vector3 FGJCBEHNEDM, Matrix4x4 BJAPDDLGEFO, Vector3 MOCMDKFFJOA, float ALLMPLOFCJF)
	{
		if (!PDOJLHLLMNI(OBFNEJPDNLD, GHBCDANPMDI, FNIGPHEPFJP, FGJCBEHNEDM, BJAPDDLGEFO, MOCMDKFFJOA, out var EDMLKCMJGCP, out var LDIAGNFNACK))
		{
			return false;
		}
		return LDIAGNFNACK * LDIAGNFNACK <= ALLMPLOFCJF * ALLMPLOFCJF * EDMLKCMJGCP.sqrMagnitude;
	}

	public bool IIIDKLDAFGI(Vector3[] ODKPJDPIGOE, Vector3[] CFGCMFJLFID, int[] BFBNFOLEOFE, ref Vector3 CDDENBGIPKG)
	{
		int num = BFBNFOLEOFE.Length / 3;
		for (int i = 0; i < num; i++)
		{
			HBMIEFKJJGP[0] = CFGCMFJLFID[BFBNFOLEOFE[i * 3]];
			HBMIEFKJJGP[1] = CFGCMFJLFID[BFBNFOLEOFE[i * 3 + 1]];
			HBMIEFKJJGP[2] = CFGCMFJLFID[BFBNFOLEOFE[i * 3 + 2]];
			if (OGPLFGFCIEN(ODKPJDPIGOE, HBMIEFKJJGP, ref CDDENBGIPKG))
			{
				return true;
			}
		}
		return false;
	}

	private bool AGOBNDBNIOD(float IMBDBDFDNLH)
	{
		if (IMBDBDFDNLH >= -1f)
		{
			return IMBDBDFDNLH <= 1f;
		}
		return false;
	}

	public bool PJCAIABHBJL(Vector3[] ODKPJDPIGOE, Vector3 HIBJHKBGELE, float KKLLNAOJDIL, ref Vector3 CDDENBGIPKG)
	{
		float num = KKLLNAOJDIL * KKLLNAOJDIL;
		if ((ODKPJDPIGOE[0] - HIBJHKBGELE).sqrMagnitude <= num + 1E-05f)
		{
			CDDENBGIPKG = ODKPJDPIGOE[0];
			return true;
		}
		Vector3 vector = NOCOJCHDIFK.OFIJEOGLOIF(HIBJHKBGELE, ODKPJDPIGOE);
		float sqrMagnitude = (vector - HIBJHKBGELE).sqrMagnitude;
		if (sqrMagnitude > num)
		{
			return false;
		}
		if (!NOCOJCHDIFK.ECICLIFCOEK(vector, ODKPJDPIGOE))
		{
			return false;
		}
		float num2 = Mathf.Sqrt(num - sqrMagnitude);
		Vector3 vector2 = vector - ODKPJDPIGOE[0];
		if (vector2.sqrMagnitude <= 1E-05f)
		{
			CDDENBGIPKG = vector;
			return true;
		}
		CDDENBGIPKG = ODKPJDPIGOE[0] + vector2 * num2 / vector2.sqrMagnitude;
		return true;
	}

	public bool LOAJHHOHDJA(Matrix4x4 OBFNEJPDNLD, Matrix4x4 GHBCDANPMDI, Vector3 FNIGPHEPFJP, Vector3 FGJCBEHNEDM, Matrix4x4 BJAPDDLGEFO, Vector3 MOCMDKFFJOA, Vector3 KLHNHHCBEDN)
	{
		if (!PDOJLHLLMNI(OBFNEJPDNLD, GHBCDANPMDI, FNIGPHEPFJP, FGJCBEHNEDM, BJAPDDLGEFO, MOCMDKFFJOA, out var EDMLKCMJGCP, out var LDIAGNFNACK))
		{
			return false;
		}
		float num = (Mathf.Abs(EDMLKCMJGCP.x * KLHNHHCBEDN.x) + Mathf.Abs(EDMLKCMJGCP.y * KLHNHHCBEDN.y) + Mathf.Abs(EDMLKCMJGCP.z * KLHNHHCBEDN.z)) * 0.5f;
		return Mathf.Abs(LDIAGNFNACK) <= num;
	}

	[CompilerGenerated]
	internal static float FMIIHCFECGB(Vector2 PDHMIFOADMN, Vector2 ACCGGGPIHAM, Vector2 FMDHHEJLPML)
	{
		Vector2 vector = FMDHHEJLPML - ACCGGGPIHAM;
		float num = Vector2.Dot(vector, vector);
		if (num <= 1E-05f)
		{
			return (PDHMIFOADMN - ACCGGGPIHAM).sqrMagnitude;
		}
		float num2 = Mathf.Clamp01(Vector2.Dot(PDHMIFOADMN - ACCGGGPIHAM, vector) / num);
		Vector2 vector2 = ACCGGGPIHAM + vector * num2;
		return (PDHMIFOADMN - vector2).sqrMagnitude;
	}

	private bool DMGCIJKCLOL(float IMBDBDFDNLH)
	{
		if (IMBDBDFDNLH >= 0f)
		{
			return IMBDBDFDNLH <= 1f;
		}
		return false;
	}

	public bool JHMBPAIINNE(Vector3 PIIODOLLFIC, float JGBDNMOHBFG, Vector3 JNHGJDOBLEF, float PONFKOICOMN)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = -85;
		/*Error near IL_0004: Invalid branch target*/;
	}

	public bool JONHPBEAAAE(Matrix4x4 BJAPDDLGEFO, Matrix4x4 KEEMIEJGNKH, Vector3 MOCMDKFFJOA, Vector3 KLHNHHCBEDN, Matrix4x4 GKCDDKNDHGO, Matrix4x4 PIODOLBJJIL, Vector3 DBAKFANPBFJ, Vector3 IBPCEJNFKNO, ref Vector3 CDDENBGIPKG)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private void LJLJGLJCMNI(Matrix4x4 EPJNBAHKKHA, Vector3 PPHDILGPPFD, Vector3 JFONODCBAGC, Matrix4x4 CEHPBCKIKHN, Vector3 IGHEDGPJFEO, Vector3 GBDEHHIKEAP, ref Vector3[] NPKKJJKBMFD, ref Vector2[] LENMHIKHNNI, ref Vector2[] NNDDLPPDIIN)
	{
		NOCOJCHDIFK.LGJNLKDAPHA(EPJNBAHKKHA, PPHDILGPPFD, JFONODCBAGC, ref NPKKJJKBMFD);
		NOCOJCHDIFK.AOAJFMEFIHF(CEHPBCKIKHN, IGHEDGPJFEO, NPKKJJKBMFD, ref LENMHIKHNNI);
		NOCOJCHDIFK.JDDJEGOADBI(PPHDILGPPFD, GBDEHHIKEAP, ref NPKKJJKBMFD);
		NOCOJCHDIFK.KACHBIGGHJG(NPKKJJKBMFD, ref NNDDLPPDIIN);
	}

	public bool DNNAFAGLMKF(Matrix4x4 HLMJLCHEIMC, Matrix4x4 JLGFFLBPGCO, JJHIGFGHGMP JCOCGGNCDFE, Vector3 JHBEPLFLICD, Vector3 IBJHMMBGAPO, Matrix4x4 CPMPHHNCADI, Matrix4x4 PJMFIMJLEDF, JJHIGFGHGMP AJMPIOBCCGM, Vector3 MICKOKAPBNL, Vector3 BNNIGBIKMFI)
	{
		switch (JCOCGGNCDFE)
		{
		case JJHIGFGHGMP.Cube:
			switch (AJMPIOBCCGM)
			{
			case JJHIGFGHGMP.Plane:
				return LOAJHHOHDJA(CPMPHHNCADI, PJMFIMJLEDF, MICKOKAPBNL, BNNIGBIKMFI, HLMJLCHEIMC, JHBEPLFLICD, IBJHMMBGAPO);
			case JJHIGFGHGMP.Cube:
				return DIGFCGFIGAD(HLMJLCHEIMC, JLGFFLBPGCO, JHBEPLFLICD, IBJHMMBGAPO, CPMPHHNCADI, PJMFIMJLEDF, MICKOKAPBNL, BNNIGBIKMFI);
			case JJHIGFGHGMP.Sphere:
				return JLAAFDIDBKJ(CPMPHHNCADI.MultiplyPoint(Vector3.zero), BNNIGBIKMFI.x, JLGFFLBPGCO, JHBEPLFLICD, IBJHMMBGAPO);
			case JJHIGFGHGMP.Cylinder:
				return DMNKEHLFKPL(CPMPHHNCADI, PJMFIMJLEDF, MICKOKAPBNL, BNNIGBIKMFI, HLMJLCHEIMC, JLGFFLBPGCO, JHBEPLFLICD, IBJHMMBGAPO);
			case JJHIGFGHGMP.Pyramid:
				return GCFMEEIDCDO(CPMPHHNCADI, PJMFIMJLEDF, MICKOKAPBNL, BNNIGBIKMFI.x, BNNIGBIKMFI.y, BNNIGBIKMFI.z, HLMJLCHEIMC, JLGFFLBPGCO, JHBEPLFLICD, IBJHMMBGAPO);
			case JJHIGFGHGMP.Sector:
				return JONHPBEAAAE(CPMPHHNCADI, PJMFIMJLEDF, MICKOKAPBNL, BNNIGBIKMFI, HLMJLCHEIMC, JLGFFLBPGCO, JHBEPLFLICD, IBJHMMBGAPO);
			case JJHIGFGHGMP.Line:
				AGEFFNLIMBA[0] = CPMPHHNCADI.MultiplyPoint(MICKOKAPBNL);
				AGEFFNLIMBA[1] = CPMPHHNCADI.MultiplyPoint(BNNIGBIKMFI);
				return AOMHBJMBCFA(AGEFFNLIMBA, JLGFFLBPGCO, JHBEPLFLICD, IBJHMMBGAPO);
			}
			break;
		case JJHIGFGHGMP.Sphere:
			switch (AJMPIOBCCGM)
			{
			case JJHIGFGHGMP.Plane:
				return IFOBPNLDECA(CPMPHHNCADI, PJMFIMJLEDF, MICKOKAPBNL, BNNIGBIKMFI, HLMJLCHEIMC, JHBEPLFLICD, IBJHMMBGAPO.x);
			case JJHIGFGHGMP.Cube:
				return JLAAFDIDBKJ(HLMJLCHEIMC.MultiplyPoint(Vector3.zero), IBJHMMBGAPO.x, PJMFIMJLEDF, MICKOKAPBNL, BNNIGBIKMFI);
			case JJHIGFGHGMP.Cylinder:
				return NPDJJPAKGEG(HLMJLCHEIMC.MultiplyPoint(JHBEPLFLICD), IBJHMMBGAPO.x, CPMPHHNCADI, PJMFIMJLEDF, MICKOKAPBNL, BNNIGBIKMFI);
			}
			break;
		case JJHIGFGHGMP.Cylinder:
			switch (AJMPIOBCCGM)
			{
			case JJHIGFGHGMP.Plane:
				return NLCFINFOPLC(CPMPHHNCADI, PJMFIMJLEDF, MICKOKAPBNL, BNNIGBIKMFI, HLMJLCHEIMC, JHBEPLFLICD, IBJHMMBGAPO);
			case JJHIGFGHGMP.Cube:
				return DMNKEHLFKPL(HLMJLCHEIMC, JLGFFLBPGCO, JHBEPLFLICD, IBJHMMBGAPO, CPMPHHNCADI, PJMFIMJLEDF, MICKOKAPBNL, BNNIGBIKMFI);
			case JJHIGFGHGMP.Sphere:
				return NPDJJPAKGEG(CPMPHHNCADI.MultiplyPoint(MICKOKAPBNL), BNNIGBIKMFI.x, HLMJLCHEIMC, JLGFFLBPGCO, JHBEPLFLICD, IBJHMMBGAPO);
			case JJHIGFGHGMP.Sector:
				return OOCPNIKEHEN(CPMPHHNCADI, PJMFIMJLEDF, MICKOKAPBNL, BNNIGBIKMFI, HLMJLCHEIMC, JLGFFLBPGCO, JHBEPLFLICD, IBJHMMBGAPO);
			case JJHIGFGHGMP.Cylinder:
				return JMHDCFLLHAB(HLMJLCHEIMC, JLGFFLBPGCO, JHBEPLFLICD, IBJHMMBGAPO, CPMPHHNCADI, PJMFIMJLEDF, MICKOKAPBNL, BNNIGBIKMFI);
			}
			break;
		case JJHIGFGHGMP.Pyramid:
			switch (AJMPIOBCCGM)
			{
			case JJHIGFGHGMP.Cube:
				return GCFMEEIDCDO(HLMJLCHEIMC, JLGFFLBPGCO, JHBEPLFLICD, IBJHMMBGAPO.x, IBJHMMBGAPO.y, IBJHMMBGAPO.z, CPMPHHNCADI, PJMFIMJLEDF, MICKOKAPBNL, BNNIGBIKMFI);
			case JJHIGFGHGMP.Sphere:
				return MMJEICBNJKF(HLMJLCHEIMC, JLGFFLBPGCO, JHBEPLFLICD, IBJHMMBGAPO.x, IBJHMMBGAPO.y, IBJHMMBGAPO.z, CPMPHHNCADI.MultiplyPoint(Vector3.zero), BNNIGBIKMFI.x);
			}
			break;
		case JJHIGFGHGMP.Sector:
			switch (AJMPIOBCCGM)
			{
			case JJHIGFGHGMP.Cube:
				return JONHPBEAAAE(HLMJLCHEIMC, JLGFFLBPGCO, JHBEPLFLICD, IBJHMMBGAPO, CPMPHHNCADI, PJMFIMJLEDF, MICKOKAPBNL, BNNIGBIKMFI);
			case JJHIGFGHGMP.Sphere:
				return MODHKOFDFDH(HLMJLCHEIMC, JLGFFLBPGCO, JHBEPLFLICD, IBJHMMBGAPO, CPMPHHNCADI.MultiplyPoint(MICKOKAPBNL), BNNIGBIKMFI.x);
			case JJHIGFGHGMP.Cylinder:
				return OOCPNIKEHEN(HLMJLCHEIMC, JLGFFLBPGCO, JHBEPLFLICD, IBJHMMBGAPO, CPMPHHNCADI, PJMFIMJLEDF, MICKOKAPBNL, BNNIGBIKMFI);
			}
			break;
		case JJHIGFGHGMP.Line:
			if (AJMPIOBCCGM == JJHIGFGHGMP.Plane)
			{
				return IMHNAPAGIIN(CPMPHHNCADI, PJMFIMJLEDF, MICKOKAPBNL, BNNIGBIKMFI, HLMJLCHEIMC, JHBEPLFLICD, IBJHMMBGAPO);
			}
			AGEFFNLIMBA[0] = HLMJLCHEIMC.MultiplyPoint(JHBEPLFLICD);
			AGEFFNLIMBA[1] = HLMJLCHEIMC.MultiplyPoint(IBJHMMBGAPO);
			switch (AJMPIOBCCGM)
			{
			case JJHIGFGHGMP.Cube:
				return AOMHBJMBCFA(AGEFFNLIMBA, PJMFIMJLEDF, MICKOKAPBNL, BNNIGBIKMFI);
			case JJHIGFGHGMP.Sphere:
				return PJCAIABHBJL(AGEFFNLIMBA, CPMPHHNCADI.MultiplyPoint(Vector3.zero), BNNIGBIKMFI.x);
			case JJHIGFGHGMP.Cylinder:
				return FPIPGNFJIBE(AGEFFNLIMBA, PJMFIMJLEDF, MICKOKAPBNL, BNNIGBIKMFI);
			}
			break;
		case JJHIGFGHGMP.Plane:
			switch (AJMPIOBCCGM)
			{
			case JJHIGFGHGMP.Cube:
				return LOAJHHOHDJA(HLMJLCHEIMC, JLGFFLBPGCO, JHBEPLFLICD, IBJHMMBGAPO, CPMPHHNCADI, MICKOKAPBNL, BNNIGBIKMFI);
			case JJHIGFGHGMP.Sphere:
				return IFOBPNLDECA(HLMJLCHEIMC, JLGFFLBPGCO, JHBEPLFLICD, IBJHMMBGAPO, CPMPHHNCADI, MICKOKAPBNL, BNNIGBIKMFI.x);
			case JJHIGFGHGMP.Cylinder:
				return NLCFINFOPLC(HLMJLCHEIMC, JLGFFLBPGCO, JHBEPLFLICD, IBJHMMBGAPO, CPMPHHNCADI, MICKOKAPBNL, BNNIGBIKMFI);
			case JJHIGFGHGMP.Line:
				return IMHNAPAGIIN(HLMJLCHEIMC, JLGFFLBPGCO, JHBEPLFLICD, IBJHMMBGAPO, CPMPHHNCADI, MICKOKAPBNL, BNNIGBIKMFI);
			}
			break;
		}
		return false;
	}

	public bool JHMBPAIINNE(Vector3 PIIODOLLFIC, float JGBDNMOHBFG, Vector3 JNHGJDOBLEF, float PONFKOICOMN, ref Vector3 CDDENBGIPKG)
	{
		float num = JGBDNMOHBFG + PONFKOICOMN;
		if ((JNHGJDOBLEF - PIIODOLLFIC).sqrMagnitude > num * num)
		{
			return false;
		}
		CDDENBGIPKG = ((num > 0f) ? Vector3.Lerp(PIIODOLLFIC, JNHGJDOBLEF, JGBDNMOHBFG / num) : PIIODOLLFIC);
		return true;
	}

	public bool DNNAFAGLMKF(Matrix4x4 HLMJLCHEIMC, Matrix4x4 JLGFFLBPGCO, JJHIGFGHGMP JCOCGGNCDFE, Vector3 JHBEPLFLICD, Vector3 IBJHMMBGAPO, Matrix4x4 CPMPHHNCADI, Matrix4x4 PJMFIMJLEDF, JJHIGFGHGMP AJMPIOBCCGM, Vector3 MICKOKAPBNL, Vector3 BNNIGBIKMFI, ref Vector3 PLBJLNMMDCI)
	{
		switch (JCOCGGNCDFE)
		{
		case JJHIGFGHGMP.Cube:
			switch (AJMPIOBCCGM)
			{
			case JJHIGFGHGMP.Plane:
				return LOAJHHOHDJA(CPMPHHNCADI, PJMFIMJLEDF, MICKOKAPBNL, BNNIGBIKMFI, HLMJLCHEIMC, JHBEPLFLICD, IBJHMMBGAPO, ref PLBJLNMMDCI);
			case JJHIGFGHGMP.Cube:
				return DIGFCGFIGAD(HLMJLCHEIMC, JLGFFLBPGCO, JHBEPLFLICD, IBJHMMBGAPO, CPMPHHNCADI, PJMFIMJLEDF, MICKOKAPBNL, BNNIGBIKMFI, ref PLBJLNMMDCI);
			case JJHIGFGHGMP.Sphere:
				return JLAAFDIDBKJ(CPMPHHNCADI.MultiplyPoint(MICKOKAPBNL), BNNIGBIKMFI.x, HLMJLCHEIMC, JLGFFLBPGCO, JHBEPLFLICD, IBJHMMBGAPO, ref PLBJLNMMDCI);
			case JJHIGFGHGMP.Sector:
				return JONHPBEAAAE(CPMPHHNCADI, PJMFIMJLEDF, MICKOKAPBNL, BNNIGBIKMFI, HLMJLCHEIMC, JLGFFLBPGCO, JHBEPLFLICD, IBJHMMBGAPO, ref PLBJLNMMDCI);
			}
			break;
		case JJHIGFGHGMP.Sphere:
			switch (AJMPIOBCCGM)
			{
			case JJHIGFGHGMP.Plane:
				return IFOBPNLDECA(CPMPHHNCADI, PJMFIMJLEDF, MICKOKAPBNL, BNNIGBIKMFI, HLMJLCHEIMC, JHBEPLFLICD, IBJHMMBGAPO.x, ref PLBJLNMMDCI);
			case JJHIGFGHGMP.Cube:
				return JLAAFDIDBKJ(HLMJLCHEIMC.MultiplyPoint(JHBEPLFLICD), IBJHMMBGAPO.x, CPMPHHNCADI, PJMFIMJLEDF, MICKOKAPBNL, BNNIGBIKMFI, ref PLBJLNMMDCI);
			case JJHIGFGHGMP.Sphere:
				return JHMBPAIINNE(HLMJLCHEIMC.MultiplyPoint(JHBEPLFLICD), IBJHMMBGAPO.x, CPMPHHNCADI.MultiplyPoint(MICKOKAPBNL), BNNIGBIKMFI.x, ref PLBJLNMMDCI);
			case JJHIGFGHGMP.Cylinder:
				return NPDJJPAKGEG(HLMJLCHEIMC.MultiplyPoint(JHBEPLFLICD), IBJHMMBGAPO.x, CPMPHHNCADI, PJMFIMJLEDF, MICKOKAPBNL, BNNIGBIKMFI, ref PLBJLNMMDCI);
			}
			break;
		case JJHIGFGHGMP.Cylinder:
			switch (AJMPIOBCCGM)
			{
			case JJHIGFGHGMP.Plane:
				return NLCFINFOPLC(CPMPHHNCADI, PJMFIMJLEDF, MICKOKAPBNL, BNNIGBIKMFI, HLMJLCHEIMC, JHBEPLFLICD, IBJHMMBGAPO, ref PLBJLNMMDCI);
			case JJHIGFGHGMP.Sphere:
				return NPDJJPAKGEG(CPMPHHNCADI.MultiplyPoint(MICKOKAPBNL), BNNIGBIKMFI.x, HLMJLCHEIMC, JLGFFLBPGCO, JHBEPLFLICD, IBJHMMBGAPO, ref PLBJLNMMDCI);
			}
			break;
		case JJHIGFGHGMP.Sector:
			if (AJMPIOBCCGM == JJHIGFGHGMP.Cube)
			{
				return JONHPBEAAAE(HLMJLCHEIMC, JLGFFLBPGCO, JHBEPLFLICD, IBJHMMBGAPO, CPMPHHNCADI, PJMFIMJLEDF, MICKOKAPBNL, BNNIGBIKMFI, ref PLBJLNMMDCI);
			}
			break;
		case JJHIGFGHGMP.Line:
			if (AJMPIOBCCGM == JJHIGFGHGMP.Plane)
			{
				return IMHNAPAGIIN(CPMPHHNCADI, PJMFIMJLEDF, MICKOKAPBNL, BNNIGBIKMFI, HLMJLCHEIMC, JHBEPLFLICD, IBJHMMBGAPO, ref PLBJLNMMDCI);
			}
			AGEFFNLIMBA[0] = HLMJLCHEIMC.MultiplyPoint(JHBEPLFLICD);
			AGEFFNLIMBA[1] = HLMJLCHEIMC.MultiplyPoint(IBJHMMBGAPO);
			switch (AJMPIOBCCGM)
			{
			case JJHIGFGHGMP.Cube:
				if (AOMHBJMBCFA(AGEFFNLIMBA, CPMPHHNCADI, PJMFIMJLEDF, MICKOKAPBNL, BNNIGBIKMFI, ref PLBJLNMMDCI))
				{
					return true;
				}
				break;
			case JJHIGFGHGMP.Sphere:
			{
				Vector3 hIBJHKBGELE = CPMPHHNCADI.MultiplyPoint(MICKOKAPBNL);
				if (PJCAIABHBJL(AGEFFNLIMBA, hIBJHKBGELE, BNNIGBIKMFI.x, ref PLBJLNMMDCI))
				{
					return true;
				}
				break;
			}
			case JJHIGFGHGMP.Cylinder:
				if (FPIPGNFJIBE(AGEFFNLIMBA, CPMPHHNCADI, PJMFIMJLEDF, MICKOKAPBNL, BNNIGBIKMFI, ref PLBJLNMMDCI))
				{
					return true;
				}
				break;
			}
			break;
		case JJHIGFGHGMP.Plane:
			switch (AJMPIOBCCGM)
			{
			case JJHIGFGHGMP.Cube:
				return LOAJHHOHDJA(HLMJLCHEIMC, JLGFFLBPGCO, JHBEPLFLICD, IBJHMMBGAPO, CPMPHHNCADI, MICKOKAPBNL, BNNIGBIKMFI, ref PLBJLNMMDCI);
			case JJHIGFGHGMP.Sphere:
				return IFOBPNLDECA(HLMJLCHEIMC, JLGFFLBPGCO, JHBEPLFLICD, IBJHMMBGAPO, CPMPHHNCADI, MICKOKAPBNL, BNNIGBIKMFI.x, ref PLBJLNMMDCI);
			case JJHIGFGHGMP.Cylinder:
				return NLCFINFOPLC(HLMJLCHEIMC, JLGFFLBPGCO, JHBEPLFLICD, IBJHMMBGAPO, CPMPHHNCADI, MICKOKAPBNL, BNNIGBIKMFI, ref PLBJLNMMDCI);
			case JJHIGFGHGMP.Line:
				return IMHNAPAGIIN(HLMJLCHEIMC, JLGFFLBPGCO, JHBEPLFLICD, IBJHMMBGAPO, CPMPHHNCADI, MICKOKAPBNL, BNNIGBIKMFI, ref PLBJLNMMDCI);
			}
			break;
		}
		return false;
	}

	public unsafe bool JLAAFDIDBKJ(Vector3 HIBJHKBGELE, float KKLLNAOJDIL, Matrix4x4 PIODOLBJJIL, Vector3 DBAKFANPBFJ, Vector3 IBPCEJNFKNO)
	{
		//IL_0027: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
			{
				if (/*Error near IL_0024: Stack underflow*/ < /*Error near IL_0024: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0026: Stack underflow*/ >= /*Error near IL_0026: Stack underflow*/)
				{
					if ((long)/*Error near IL_0029: Stack underflow*/ >= checked((long)/*Error near IL_0027: Stack underflow*/))
					{
						if ((int)/*Error near IL_002e: Stack underflow*/ == 0)
						{
							/*Error: Invalid branch target*/;
						}
						_ = *(long*)(nint)/*Error near IL_002f: Stack underflow*/;
						/*Error near IL_002f: Unknown opcode: 0xFC*/;
					}
					/*Error near IL_005e: Not a type handle*/;
				}
				/*Error near IL_0037: Not a type handle*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
				{
					if ((int)/*Error near IL_000d: Stack underflow*/ == 0)
					{
						/*Error: Invalid branch target*/;
					}
					if ((int)/*Error near IL_0012: Stack underflow*/ == 0)
					{
						/*Error: Invalid branch target*/;
					}
					_ = *(int*)(nint)/*Error near IL_0013: Stack underflow*/;
					/*Error near IL_0013: Not a type handle*/;
				}
				if (/*Error near IL_003d: Stack underflow*/ > /*Error near IL_003d: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_003d: Unknown opcode: 0xF3*/;
			}
		}
		if (/*Error near IL_0041: Stack underflow*/ <= /*Error near IL_0041: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (ushort)5;
		/*Error near IL_0043: Invalid branch target*/;
	}

	private bool OLDAHIEFPKC(Vector3 HLGOMBEFJGN, Matrix4x4 AHLMNAPDHKP, Vector3 MKEMAJFGGCH, float KKLLNAOJDIL, float DIOIPNCNBGM)
	{
		Vector3 vector = AHLMNAPDHKP.MultiplyPoint(HLGOMBEFJGN) - MKEMAJFGGCH;
		if (Mathf.Abs(vector.y) > DIOIPNCNBGM + 1E-05f)
		{
			return false;
		}
		return vector.x * vector.x + vector.z * vector.z <= KKLLNAOJDIL * KKLLNAOJDIL + 1E-05f;
	}

	public bool JLAAFDIDBKJ(Vector3 HIBJHKBGELE, float KKLLNAOJDIL, Matrix4x4 GKCDDKNDHGO, Matrix4x4 PIODOLBJJIL, Vector3 DBAKFANPBFJ, Vector3 IBPCEJNFKNO, ref Vector3 CDDENBGIPKG)
	{
		Vector3 vector = PIODOLBJJIL.MultiplyPoint(HIBJHKBGELE) - DBAKFANPBFJ;
		Vector3 vector2 = IBPCEJNFKNO * 0.5f;
		Vector3 vector3 = new Vector3(Mathf.Clamp(vector.x, 0f - vector2.x, vector2.x), Mathf.Clamp(vector.y, 0f - vector2.y, vector2.y), Mathf.Clamp(vector.z, 0f - vector2.z, vector2.z));
		if ((vector - vector3).sqrMagnitude > KKLLNAOJDIL * KKLLNAOJDIL + 1E-05f)
		{
			return false;
		}
		CDDENBGIPKG = GKCDDKNDHGO.MultiplyPoint(vector3 + DBAKFANPBFJ);
		return true;
	}

	public void FKBEHNIDJED()
	{
		NHCJLEBDEOP = null;
		PEAOOPCAHIF = null;
		OGLGHCEFPKL = null;
		AGEFFNLIMBA = null;
		HBMIEFKJJGP = null;
	}

	public bool LOAJHHOHDJA(Matrix4x4 OBFNEJPDNLD, Matrix4x4 GHBCDANPMDI, Vector3 FNIGPHEPFJP, Vector3 FGJCBEHNEDM, Matrix4x4 BJAPDDLGEFO, Vector3 MOCMDKFFJOA, Vector3 KLHNHHCBEDN, ref Vector3 PLBJLNMMDCI)
	{
		if (!LOAJHHOHDJA(OBFNEJPDNLD, GHBCDANPMDI, FNIGPHEPFJP, FGJCBEHNEDM, BJAPDDLGEFO, MOCMDKFFJOA, KLHNHHCBEDN))
		{
			return false;
		}
		PDOJLHLLMNI(OBFNEJPDNLD, GHBCDANPMDI, FNIGPHEPFJP, FGJCBEHNEDM, BJAPDDLGEFO, MOCMDKFFJOA, out var EDMLKCMJGCP, out var LDIAGNFNACK);
		Vector3 vector = new Vector3(Mathf.Sign(EDMLKCMJGCP.x) * Mathf.Abs(KLHNHHCBEDN.x), Mathf.Sign(EDMLKCMJGCP.y) * Mathf.Abs(KLHNHHCBEDN.y), Mathf.Sign(EDMLKCMJGCP.z) * Mathf.Abs(KLHNHHCBEDN.z)) * 0.5f;
		float num = Vector3.Dot(EDMLKCMJGCP, vector);
		Vector3 point = ((num > 0f) ? (MOCMDKFFJOA - vector * (LDIAGNFNACK / num)) : MOCMDKFFJOA);
		PLBJLNMMDCI = BJAPDDLGEFO.MultiplyPoint3x4(point);
		return true;
	}

	[CompilerGenerated]
	private bool PBPADKFBBIH(Vector3 ACCGGGPIHAM, Vector3 FMDHHEJLPML, ref NBOIPPIDDOP P_2)
	{
		AGEFFNLIMBA[0] = ACCGGGPIHAM;
		AGEFFNLIMBA[1] = FMDHHEJLPML;
		return FPIPGNFJIBE(AGEFFNLIMBA, P_2.w2l_c, P_2.offset_c, P_2.size_c, DFKJDLMOJEB: true);
	}

	[CompilerGenerated]
	internal static void NEEGLHELGPF(float GIANBBJADPH, bool OKJMOGDFJGA, bool CMMCACFOKBC, ref IPEOBIPICNJ P_3)
	{
		if (GIANBBJADPH < -1E-05f || GIANBBJADPH > 1.00001f)
		{
			return;
		}
		Vector3 vector = P_3.p0 + P_3.delta * GIANBBJADPH;
		if ((!OKJMOGDFJGA || !(Mathf.Abs(vector.y) > P_3.halfHeight + 1E-05f)) && (!CMMCACFOKBC || !(vector.x * vector.x + vector.z * vector.z > P_3.radiusSqr + 1E-05f)))
		{
			float num = Mathf.Clamp01(GIANBBJADPH);
			if (!P_3.hasHit || num < P_3.bestT)
			{
				P_3.hasHit = true;
				P_3.bestT = num;
				P_3.bestPoint = P_3.p0 + P_3.delta * num;
			}
		}
	}

	public bool IMHNAPAGIIN(Matrix4x4 OBFNEJPDNLD, Matrix4x4 GHBCDANPMDI, Vector3 FNIGPHEPFJP, Vector3 FGJCBEHNEDM, Matrix4x4 BJAPDDLGEFO, Vector3 MOCMDKFFJOA, Vector3 OPFOBIKEAOO)
	{
		if (!PDOJLHLLMNI(OBFNEJPDNLD, GHBCDANPMDI, FNIGPHEPFJP, FGJCBEHNEDM, BJAPDDLGEFO, MOCMDKFFJOA, out var EDMLKCMJGCP, out var LDIAGNFNACK))
		{
			return false;
		}
		float num = LDIAGNFNACK + Vector3.Dot(EDMLKCMJGCP, OPFOBIKEAOO - MOCMDKFFJOA);
		if (!(LDIAGNFNACK <= 0f) || !(num >= 0f))
		{
			if (LDIAGNFNACK >= 0f)
			{
				return num <= 0f;
			}
			return false;
		}
		return true;
	}

	public bool OOCPNIKEHEN(Matrix4x4 BJAPDDLGEFO, Matrix4x4 KEEMIEJGNKH, Vector3 MOCMDKFFJOA, Vector3 KLHNHHCBEDN, Matrix4x4 GKCDDKNDHGO, Matrix4x4 PIODOLBJJIL, Vector3 DBAKFANPBFJ, Vector3 IBPCEJNFKNO, ref Vector3 CDDENBGIPKG)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public bool FPIPGNFJIBE(Vector3[] ODKPJDPIGOE, Matrix4x4 GKCDDKNDHGO, Matrix4x4 PIODOLBJJIL, Vector3 DBAKFANPBFJ, Vector3 IBPCEJNFKNO, ref Vector3 CDDENBGIPKG, bool DFKJDLMOJEB = false)
	{
		float x = IBPCEJNFKNO.x;
		KJHANBOJPAB kJHANBOJPAB = default;
		kJHANBOJPAB.halfHeight = IBPCEJNFKNO.y / 2f;
		kJHANBOJPAB.radiusSqr = x * x;
		Vector3 vector = ODKPJDPIGOE[0];
		AGEFFNLIMBA[0] = PIODOLBJJIL.MultiplyPoint(ODKPJDPIGOE[0]) - DBAKFANPBFJ;
		AGEFFNLIMBA[1] = PIODOLBJJIL.MultiplyPoint(ODKPJDPIGOE[1]) - DBAKFANPBFJ;
		kJHANBOJPAB.p0 = AGEFFNLIMBA[0];
		Vector3 vector2 = AGEFFNLIMBA[1];
		kJHANBOJPAB.delta = vector2 - kJHANBOJPAB.p0;
		if (kJHANBOJPAB.delta.sqrMagnitude <= 1E-05f)
		{
			return false;
		}
		if (Mathf.Abs(kJHANBOJPAB.p0.y) <= kJHANBOJPAB.halfHeight + 1E-05f && kJHANBOJPAB.p0.x * kJHANBOJPAB.p0.x + kJHANBOJPAB.p0.z * kJHANBOJPAB.p0.z <= kJHANBOJPAB.radiusSqr + 1E-05f)
		{
			CDDENBGIPKG = vector;
			return true;
		}
		kJHANBOJPAB.hasHit = false;
		kJHANBOJPAB.bestT = float.MaxValue;
		kJHANBOJPAB.bestPoint = Vector3.zero;
		float num = kJHANBOJPAB.delta.x * kJHANBOJPAB.delta.x + kJHANBOJPAB.delta.z * kJHANBOJPAB.delta.z;
		if (num > 1E-05f)
		{
			float num2 = 2f * (kJHANBOJPAB.p0.x * kJHANBOJPAB.delta.x + kJHANBOJPAB.p0.z * kJHANBOJPAB.delta.z);
			float num3 = kJHANBOJPAB.p0.x * kJHANBOJPAB.p0.x + kJHANBOJPAB.p0.z * kJHANBOJPAB.p0.z - kJHANBOJPAB.radiusSqr;
			float num4 = num2 * num2 - 4f * num * num3;
			if (num4 >= -1E-05f)
			{
				num4 = Mathf.Max(0f, num4);
				float num5 = Mathf.Sqrt(num4);
				float num6 = 1f / (2f * num);
				LONKIGOHNAC((0f - num2 - num5) * num6, true, false, ref kJHANBOJPAB);
				LONKIGOHNAC((0f - num2 + num5) * num6, true, false, ref kJHANBOJPAB);
			}
		}
		if (Mathf.Abs(kJHANBOJPAB.delta.y) > 1E-05f)
		{
			LONKIGOHNAC((kJHANBOJPAB.halfHeight - kJHANBOJPAB.p0.y) / kJHANBOJPAB.delta.y, false, true, ref kJHANBOJPAB);
			LONKIGOHNAC((0f - kJHANBOJPAB.halfHeight - kJHANBOJPAB.p0.y) / kJHANBOJPAB.delta.y, false, true, ref kJHANBOJPAB);
		}
		if (!kJHANBOJPAB.hasHit)
		{
			return false;
		}
		CDDENBGIPKG = GKCDDKNDHGO.MultiplyPoint(kJHANBOJPAB.bestPoint + DBAKFANPBFJ);
		return true;
	}

	public bool AOMHBJMBCFA(Vector3[] ODKPJDPIGOE, Matrix4x4 GKCDDKNDHGO, Matrix4x4 PIODOLBJJIL, Vector3 DBAKFANPBFJ, Vector3 IBPCEJNFKNO, ref Vector3 CDDENBGIPKG)
	{
		Vector3 mICLJJNHJEA = new Vector3(IBPCEJNFKNO.x, IBPCEJNFKNO.y, IBPCEJNFKNO.z);
		NOCOJCHDIFK.AOAJFMEFIHF(PIODOLBJJIL, DBAKFANPBFJ, ODKPJDPIGOE, ref NHCJLEBDEOP);
		PEAOOPCAHIF[0] = new Vector2((0f - IBPCEJNFKNO.x) / 2f, IBPCEJNFKNO.x / 2f);
		PEAOOPCAHIF[1] = new Vector2((0f - IBPCEJNFKNO.y) / 2f, IBPCEJNFKNO.y / 2f);
		PEAOOPCAHIF[2] = new Vector2((0f - IBPCEJNFKNO.z) / 2f, IBPCEJNFKNO.z / 2f);
		Vector3 vector = ODKPJDPIGOE[0];
		AGEFFNLIMBA[0] = PIODOLBJJIL.MultiplyPoint(ODKPJDPIGOE[0]) - DBAKFANPBFJ;
		AGEFFNLIMBA[1] = PIODOLBJJIL.MultiplyPoint(ODKPJDPIGOE[1]) - DBAKFANPBFJ;
		if (Mathf.Abs(AGEFFNLIMBA[0].x) <= PEAOOPCAHIF[0].y + 1E-05f && Mathf.Abs(AGEFFNLIMBA[0].y) <= PEAOOPCAHIF[1].y + 1E-05f && Mathf.Abs(AGEFFNLIMBA[0].z) <= PEAOOPCAHIF[2].y + 1E-05f)
		{
			CDDENBGIPKG = vector;
			return true;
		}
		Vector3 CDDENBGIPKG2 = Vector3.zero;
		float num = float.MaxValue;
		bool result = false;
		for (int i = 0; i < 3; i++)
		{
			if (NHCJLEBDEOP[i].x > PEAOOPCAHIF[i].y)
			{
				return false;
			}
			if (NHCJLEBDEOP[i].y < PEAOOPCAHIF[i].x)
			{
				return false;
			}
			if (NHCJLEBDEOP[i].x < PEAOOPCAHIF[i].x && NHCJLEBDEOP[i].y > PEAOOPCAHIF[i].x && NOCOJCHDIFK.PDHJHPJAFHD(AGEFFNLIMBA, (DPJMFOBNDKD)i, PEAOOPCAHIF[i].x, mICLJJNHJEA, ref CDDENBGIPKG2))
			{
				result = true;
				float sqrMagnitude = (CDDENBGIPKG2 - AGEFFNLIMBA[0]).sqrMagnitude;
				if (sqrMagnitude <= num)
				{
					num = sqrMagnitude;
					CDDENBGIPKG = CDDENBGIPKG2;
				}
			}
			if (NHCJLEBDEOP[i].x < PEAOOPCAHIF[i].y && NHCJLEBDEOP[i].y > PEAOOPCAHIF[i].y && NOCOJCHDIFK.PDHJHPJAFHD(AGEFFNLIMBA, (DPJMFOBNDKD)i, PEAOOPCAHIF[i].y, mICLJJNHJEA, ref CDDENBGIPKG2))
			{
				result = true;
				float sqrMagnitude2 = (CDDENBGIPKG2 - AGEFFNLIMBA[0]).sqrMagnitude;
				if (sqrMagnitude2 <= num)
				{
					num = sqrMagnitude2;
					CDDENBGIPKG = CDDENBGIPKG2;
				}
			}
		}
		CDDENBGIPKG = GKCDDKNDHGO.MultiplyPoint(CDDENBGIPKG + DBAKFANPBFJ);
		return result;
	}

	[CompilerGenerated]
	internal static float FEJLCHNDDON(Vector2 PDHMIFOADMN, ref BBGFPCCGODI P_1)
	{
		float magnitude = PDHMIFOADMN.magnitude;
		if (P_1.halfAngle >= 179.99998f)
		{
			float num = Mathf.Max(0f, magnitude - P_1.sectorRadius);
			return num * num;
		}
		float target = Mathf.Atan2(PDHMIFOADMN.x, PDHMIFOADMN.y) * 57.29578f;
		if (Mathf.Abs(Mathf.DeltaAngle(0f, target)) <= P_1.halfAngle + 0.001f)
		{
			float num2 = Mathf.Max(0f, magnitude - P_1.sectorRadius);
			return num2 * num2;
		}
		Vector2 zero = Vector2.zero;
		Vector2 vector = new Vector2(Mathf.Sin((0f - P_1.halfAngle) * ((float)Math.PI / 180f)), Mathf.Cos((0f - P_1.halfAngle) * ((float)Math.PI / 180f)));
		Vector2 vector2 = new Vector2(Mathf.Sin(P_1.halfAngle * ((float)Math.PI / 180f)), Mathf.Cos(P_1.halfAngle * ((float)Math.PI / 180f)));
		Vector2 fMDHHEJLPML = vector * P_1.sectorRadius;
		Vector2 fMDHHEJLPML2 = vector2 * P_1.sectorRadius;
		float a = FMIIHCFECGB(PDHMIFOADMN, zero, fMDHHEJLPML);
		float b = FMIIHCFECGB(PDHMIFOADMN, zero, fMDHHEJLPML2);
		return Mathf.Min(a, b);
	}

	public bool PJCAIABHBJL(Vector3[] ODKPJDPIGOE, Vector3 HIBJHKBGELE, float KKLLNAOJDIL)
	{
		Vector3 vector = NOCOJCHDIFK.OFIJEOGLOIF(HIBJHKBGELE, ODKPJDPIGOE);
		if ((vector - HIBJHKBGELE).sqrMagnitude > KKLLNAOJDIL * KKLLNAOJDIL)
		{
			return false;
		}
		if (!NOCOJCHDIFK.ECICLIFCOEK(vector, ODKPJDPIGOE))
		{
			return false;
		}
		return true;
	}

	private bool PDOJLHLLMNI(Matrix4x4 OBFNEJPDNLD, Matrix4x4 GHBCDANPMDI, Vector3 FNIGPHEPFJP, Vector3 FGJCBEHNEDM, Matrix4x4 BJAPDDLGEFO, Vector3 MOCMDKFFJOA, out Vector3 EDMLKCMJGCP, out float LDIAGNFNACK)
	{
		Vector3 vector = GHBCDANPMDI.transpose.MultiplyVector(FGJCBEHNEDM);
		EDMLKCMJGCP = BJAPDDLGEFO.transpose.MultiplyVector(vector);
		Vector3 vector2 = OBFNEJPDNLD.MultiplyPoint3x4(FNIGPHEPFJP);
		Vector3 vector3 = BJAPDDLGEFO.MultiplyPoint3x4(MOCMDKFFJOA);
		LDIAGNFNACK = Vector3.Dot(vector, vector3 - vector2);
		float sqrMagnitude = EDMLKCMJGCP.sqrMagnitude;
		if (sqrMagnitude > 0f && !float.IsInfinity(sqrMagnitude) && !float.IsNaN(LDIAGNFNACK))
		{
			return !float.IsInfinity(LDIAGNFNACK);
		}
		return false;
	}

	public bool IFOBPNLDECA(Matrix4x4 OBFNEJPDNLD, Matrix4x4 GHBCDANPMDI, Vector3 FNIGPHEPFJP, Vector3 FGJCBEHNEDM, Matrix4x4 BJAPDDLGEFO, Vector3 MOCMDKFFJOA, float ALLMPLOFCJF, ref Vector3 PLBJLNMMDCI)
	{
		if (!IFOBPNLDECA(OBFNEJPDNLD, GHBCDANPMDI, FNIGPHEPFJP, FGJCBEHNEDM, BJAPDDLGEFO, MOCMDKFFJOA, ALLMPLOFCJF))
		{
			return false;
		}
		PDOJLHLLMNI(OBFNEJPDNLD, GHBCDANPMDI, FNIGPHEPFJP, FGJCBEHNEDM, BJAPDDLGEFO, MOCMDKFFJOA, out var EDMLKCMJGCP, out var LDIAGNFNACK);
		Vector3 point = MOCMDKFFJOA - EDMLKCMJGCP * (LDIAGNFNACK / EDMLKCMJGCP.sqrMagnitude);
		PLBJLNMMDCI = BJAPDDLGEFO.MultiplyPoint3x4(point);
		return true;
	}

	public bool FPIPGNFJIBE(Vector3[] ODKPJDPIGOE, Matrix4x4 PIODOLBJJIL, Vector3 DBAKFANPBFJ, Vector3 IBPCEJNFKNO, bool DFKJDLMOJEB = false)
	{
		float x = IBPCEJNFKNO.x;
		IPEOBIPICNJ iPEOBIPICNJ = default;
		iPEOBIPICNJ.halfHeight = IBPCEJNFKNO.y / 2f;
		iPEOBIPICNJ.radiusSqr = x * x;
		AGEFFNLIMBA[0] = PIODOLBJJIL.MultiplyPoint(ODKPJDPIGOE[0]) - DBAKFANPBFJ;
		AGEFFNLIMBA[1] = PIODOLBJJIL.MultiplyPoint(ODKPJDPIGOE[1]) - DBAKFANPBFJ;
		iPEOBIPICNJ.p0 = AGEFFNLIMBA[0];
		Vector3 vector = AGEFFNLIMBA[1];
		iPEOBIPICNJ.delta = vector - iPEOBIPICNJ.p0;
		if (iPEOBIPICNJ.delta.sqrMagnitude <= 1E-05f)
		{
			return false;
		}
		if (Mathf.Abs(iPEOBIPICNJ.p0.y) <= iPEOBIPICNJ.halfHeight + 1E-05f && iPEOBIPICNJ.p0.x * iPEOBIPICNJ.p0.x + iPEOBIPICNJ.p0.z * iPEOBIPICNJ.p0.z <= iPEOBIPICNJ.radiusSqr + 1E-05f && !DFKJDLMOJEB)
		{
			return false;
		}
		iPEOBIPICNJ.hasHit = false;
		iPEOBIPICNJ.bestT = float.MaxValue;
		iPEOBIPICNJ.bestPoint = Vector3.zero;
		float num = iPEOBIPICNJ.delta.x * iPEOBIPICNJ.delta.x + iPEOBIPICNJ.delta.z * iPEOBIPICNJ.delta.z;
		if (num > 1E-05f)
		{
			float num2 = 2f * (iPEOBIPICNJ.p0.x * iPEOBIPICNJ.delta.x + iPEOBIPICNJ.p0.z * iPEOBIPICNJ.delta.z);
			float num3 = iPEOBIPICNJ.p0.x * iPEOBIPICNJ.p0.x + iPEOBIPICNJ.p0.z * iPEOBIPICNJ.p0.z - iPEOBIPICNJ.radiusSqr;
			float num4 = num2 * num2 - 4f * num * num3;
			if (num4 >= -1E-05f)
			{
				num4 = Mathf.Max(0f, num4);
				float num5 = Mathf.Sqrt(num4);
				float num6 = 1f / (2f * num);
				NEEGLHELGPF((0f - num2 - num5) * num6, true, false, ref iPEOBIPICNJ);
				NEEGLHELGPF((0f - num2 + num5) * num6, true, false, ref iPEOBIPICNJ);
			}
		}
		if (Mathf.Abs(iPEOBIPICNJ.delta.y) > 1E-05f)
		{
			NEEGLHELGPF((iPEOBIPICNJ.halfHeight - iPEOBIPICNJ.p0.y) / iPEOBIPICNJ.delta.y, false, true, ref iPEOBIPICNJ);
			NEEGLHELGPF((0f - iPEOBIPICNJ.halfHeight - iPEOBIPICNJ.p0.y) / iPEOBIPICNJ.delta.y, false, true, ref iPEOBIPICNJ);
		}
		if (!iPEOBIPICNJ.hasHit)
		{
			return false;
		}
		return true;
	}

	public bool NLCFINFOPLC(Matrix4x4 OBFNEJPDNLD, Matrix4x4 GHBCDANPMDI, Vector3 FNIGPHEPFJP, Vector3 FGJCBEHNEDM, Matrix4x4 BJAPDDLGEFO, Vector3 MOCMDKFFJOA, Vector3 KLHNHHCBEDN)
	{
		if (!PDOJLHLLMNI(OBFNEJPDNLD, GHBCDANPMDI, FNIGPHEPFJP, FGJCBEHNEDM, BJAPDDLGEFO, MOCMDKFFJOA, out var EDMLKCMJGCP, out var LDIAGNFNACK))
		{
			return false;
		}
		float num = Mathf.Abs(LDIAGNFNACK) - Mathf.Abs(EDMLKCMJGCP.y * KLHNHHCBEDN.y) * 0.5f;
		if (!(num <= 0f))
		{
			return num * num <= KLHNHHCBEDN.x * KLHNHHCBEDN.x * (EDMLKCMJGCP.x * EDMLKCMJGCP.x + EDMLKCMJGCP.z * EDMLKCMJGCP.z);
		}
		return true;
	}

	public bool GCFMEEIDCDO(Matrix4x4 OBFNEJPDNLD, Matrix4x4 GHBCDANPMDI, Vector3 FNIGPHEPFJP, float HFDPEPLOOGA, float GNOCJFGCECL, float DMDHHKAKIGL, Matrix4x4 GKCDDKNDHGO, Matrix4x4 PIODOLBJJIL, Vector3 DBAKFANPBFJ, Vector3 IBPCEJNFKNO)
	{
		NOCOJCHDIFK.DAEKIIKLCLC(OBFNEJPDNLD, FNIGPHEPFJP, HFDPEPLOOGA, GNOCJFGCECL, DMDHHKAKIGL, ref OGLGHCEFPKL);
		NOCOJCHDIFK.AOAJFMEFIHF(PIODOLBJJIL, DBAKFANPBFJ, OGLGHCEFPKL, ref NHCJLEBDEOP);
		NOCOJCHDIFK.JDDJEGOADBI(DBAKFANPBFJ, IBPCEJNFKNO, ref OGLGHCEFPKL);
		NOCOJCHDIFK.KACHBIGGHJG(OGLGHCEFPKL, ref PEAOOPCAHIF);
		for (int i = 0; i < 3; i++)
		{
			if (NHCJLEBDEOP[i].x > PEAOOPCAHIF[i].y)
			{
				return false;
			}
			if (NHCJLEBDEOP[i].y < PEAOOPCAHIF[i].x)
			{
				return false;
			}
		}
		NOCOJCHDIFK.LGJNLKDAPHA(GKCDDKNDHGO, DBAKFANPBFJ, IBPCEJNFKNO, ref OGLGHCEFPKL);
		NOCOJCHDIFK.AOAJFMEFIHF(GHBCDANPMDI, FNIGPHEPFJP, OGLGHCEFPKL, ref NHCJLEBDEOP);
		NOCOJCHDIFK.BJGIMEKDPIF(FNIGPHEPFJP, HFDPEPLOOGA, GNOCJFGCECL, DMDHHKAKIGL, ref OGLGHCEFPKL);
		NOCOJCHDIFK.KACHBIGGHJG(OGLGHCEFPKL, ref PEAOOPCAHIF);
		for (int j = 0; j < 3; j++)
		{
			if (NHCJLEBDEOP[j].x > PEAOOPCAHIF[j].y)
			{
				return false;
			}
			if (NHCJLEBDEOP[j].y < PEAOOPCAHIF[j].x)
			{
				return false;
			}
		}
		return true;
	}

	private bool IDHLFIPJOLK(Vector3 IFGJNIKONIP, float DIOIPNCNBGM, float PMJGJCJLLPK, float OPOAIOBAAPI)
	{
		if (Mathf.Abs(IFGJNIKONIP.y) > DIOIPNCNBGM + 1E-05f)
		{
			return false;
		}
		if (IFGJNIKONIP.x * IFGJNIKONIP.x + IFGJNIKONIP.z * IFGJNIKONIP.z > PMJGJCJLLPK + 1E-05f)
		{
			return false;
		}
		if (OPOAIOBAAPI >= 179.99998f)
		{
			return true;
		}
		float target = Mathf.Atan2(IFGJNIKONIP.x, IFGJNIKONIP.z) * 57.29578f;
		return Mathf.Abs(Mathf.DeltaAngle(0f, target)) <= OPOAIOBAAPI + 0.001f;
	}

	public bool JMHDCFLLHAB(Matrix4x4 EPJNBAHKKHA, Matrix4x4 IKNPFPLGLKG, Vector3 PPHDILGPPFD, Vector3 JFONODCBAGC, Matrix4x4 ENODILJPFBD, Matrix4x4 CEHPBCKIKHN, Vector3 IGHEDGPJFEO, Vector3 GBDEHHIKEAP)
	{
		float x = JFONODCBAGC.x;
		float x2 = GBDEHHIKEAP.x;
		float num = JFONODCBAGC.y * 0.5f;
		float num2 = GBDEHHIKEAP.y * 0.5f;
		float num3 = x + x2;
		float num4 = num3 * num3;
		Vector3 vector = EPJNBAHKKHA.MultiplyPoint(PPHDILGPPFD);
		Vector3 vector2 = ENODILJPFBD.MultiplyPoint(IGHEDGPJFEO);
		Vector3 normalized = EPJNBAHKKHA.MultiplyVector(Vector3.up).normalized;
		Vector3 normalized2 = ENODILJPFBD.MultiplyVector(Vector3.up).normalized;
		Vector3 vector3 = vector + normalized * num;
		Vector3 vector4 = vector - normalized * num;
		Vector3 vector5 = vector2 + normalized2 * num2;
		Vector3 vector6 = vector2 - normalized2 * num2;
		if (OLDAHIEFPKC(vector3, CEHPBCKIKHN, IGHEDGPJFEO, x2, num2) || OLDAHIEFPKC(vector4, CEHPBCKIKHN, IGHEDGPJFEO, x2, num2) || OLDAHIEFPKC(vector5, IKNPFPLGLKG, PPHDILGPPFD, x, num) || OLDAHIEFPKC(vector6, IKNPFPLGLKG, PPHDILGPPFD, x, num))
		{
			return true;
		}
		Vector3 vector7 = vector4 - vector3;
		Vector3 vector8 = vector6 - vector5;
		Vector3 rhs = vector3 - vector5;
		float num5 = Vector3.Dot(vector7, vector7);
		float num6 = Vector3.Dot(vector7, vector8);
		float num7 = Vector3.Dot(vector8, vector8);
		float num8 = Vector3.Dot(vector7, rhs);
		float num9 = Vector3.Dot(vector8, rhs);
		float num10;
		float num11;
		float num12;
		float num13;
		if ((num10 = (num11 = num5 * num7 - num6 * num6)) < 1E-05f)
		{
			num12 = 0f;
			num11 = 1f;
			num13 = num9;
			num10 = num7;
		}
		else
		{
			num12 = num6 * num9 - num7 * num8;
			num13 = num5 * num9 - num6 * num8;
			if (num12 < 0f)
			{
				num12 = 0f;
				num13 = num9;
				num10 = num7;
			}
			else if (num12 > num11)
			{
				num12 = num11;
				num13 = num9 + num6;
				num10 = num7;
			}
		}
		if (num13 < 0f)
		{
			num13 = 0f;
			if (0f - num8 < 0f)
			{
				num12 = 0f;
			}
			else if (0f - num8 > num5)
			{
				num12 = num11;
			}
			else
			{
				num12 = 0f - num8;
				num11 = num5;
			}
		}
		else if (num13 > num10)
		{
			num13 = num10;
			if (0f - num8 + num6 < 0f)
			{
				num12 = 0f;
			}
			else if (0f - num8 + num6 > num5)
			{
				num12 = num11;
			}
			else
			{
				num12 = 0f - num8 + num6;
				num11 = num5;
			}
		}
		float num14 = ((Mathf.Abs(num12) < 1E-05f) ? 0f : (num12 / num11));
		float num15 = ((Mathf.Abs(num13) < 1E-05f) ? 0f : (num13 / num10));
		Vector3 vector9 = vector3 + vector7 * num14;
		Vector3 vector10 = vector5 + vector8 * num15;
		return (vector9 - vector10).sqrMagnitude <= num4 + 1E-05f;
	}

	public bool DIGFCGFIGAD(Matrix4x4 EPJNBAHKKHA, Matrix4x4 IKNPFPLGLKG, Vector3 PPHDILGPPFD, Vector3 JFONODCBAGC, Matrix4x4 ENODILJPFBD, Matrix4x4 CEHPBCKIKHN, Vector3 IGHEDGPJFEO, Vector3 GBDEHHIKEAP)
	{
		LJLJGLJCMNI(EPJNBAHKKHA, PPHDILGPPFD, JFONODCBAGC, CEHPBCKIKHN, IGHEDGPJFEO, GBDEHHIKEAP, ref OGLGHCEFPKL, ref NHCJLEBDEOP, ref PEAOOPCAHIF);
		for (int i = 0; i < 3; i++)
		{
			if (NHCJLEBDEOP[i].x > PEAOOPCAHIF[i].y)
			{
				return false;
			}
			if (NHCJLEBDEOP[i].y < PEAOOPCAHIF[i].x)
			{
				return false;
			}
		}
		LJLJGLJCMNI(ENODILJPFBD, IGHEDGPJFEO, GBDEHHIKEAP, IKNPFPLGLKG, PPHDILGPPFD, JFONODCBAGC, ref OGLGHCEFPKL, ref NHCJLEBDEOP, ref PEAOOPCAHIF);
		for (int j = 0; j < 3; j++)
		{
			if (NHCJLEBDEOP[j].x > PEAOOPCAHIF[j].y)
			{
				return false;
			}
			if (NHCJLEBDEOP[j].y < PEAOOPCAHIF[j].x)
			{
				return false;
			}
		}
		return true;
	}

	public bool OGPLFGFCIEN(Vector3[] ODKPJDPIGOE, Vector3[] CFGCMFJLFID, ref Vector3 CDDENBGIPKG)
	{
		return OGPLFGFCIEN(ODKPJDPIGOE[0], ODKPJDPIGOE[1], CFGCMFJLFID, ref CDDENBGIPKG);
	}

	public bool OOCPNIKEHEN(Matrix4x4 BJAPDDLGEFO, Matrix4x4 KEEMIEJGNKH, Vector3 MOCMDKFFJOA, Vector3 KLHNHHCBEDN, Matrix4x4 GKCDDKNDHGO, Matrix4x4 PIODOLBJJIL, Vector3 DBAKFANPBFJ, Vector3 IBPCEJNFKNO)
	{
		NBOIPPIDDOP nBOIPPIDDOP = default;
		nBOIPPIDDOP._003C_003E4__this = this;
		nBOIPPIDDOP.w2l_c = PIODOLBJJIL;
		nBOIPPIDDOP.offset_c = DBAKFANPBFJ;
		nBOIPPIDDOP.size_c = IBPCEJNFKNO;
		float x = KLHNHHCBEDN.x;
		float y = KLHNHHCBEDN.y;
		float num = y * 0.5f;
		float num2 = NDKLGKLCHIB(KLHNHHCBEDN.z);
		float pMJGJCJLLPK = x * x;
		float x2 = nBOIPPIDDOP.size_c.x;
		float num3 = nBOIPPIDDOP.size_c.y * 0.5f;
		if (!JMHDCFLLHAB(JFONODCBAGC: new Vector3(x, y, 0f), EPJNBAHKKHA: BJAPDDLGEFO, IKNPFPLGLKG: KEEMIEJGNKH, PPHDILGPPFD: MOCMDKFFJOA, ENODILJPFBD: GKCDDKNDHGO, CEHPBCKIKHN: nBOIPPIDDOP.w2l_c, IGHEDGPJFEO: nBOIPPIDDOP.offset_c, GBDEHHIKEAP: nBOIPPIDDOP.size_c))
		{
			return false;
		}
		Vector3 vector = GKCDDKNDHGO.MultiplyPoint(nBOIPPIDDOP.offset_c);
		Vector3 normalized = GKCDDKNDHGO.MultiplyVector(Vector3.up).normalized;
		Vector3 point = vector + normalized * num3;
		Vector3 point2 = vector - normalized * num3;
		if (IDHLFIPJOLK(KEEMIEJGNKH.MultiplyPoint(vector) - MOCMDKFFJOA, num, pMJGJCJLLPK, num2) || IDHLFIPJOLK(KEEMIEJGNKH.MultiplyPoint(point) - MOCMDKFFJOA, num, pMJGJCJLLPK, num2) || IDHLFIPJOLK(KEEMIEJGNKH.MultiplyPoint(point2) - MOCMDKFFJOA, num, pMJGJCJLLPK, num2))
		{
			return true;
		}
		for (int i = 0; i < 12; i++)
		{
			float f = (float)Math.PI * 2f * (float)i / 12f;
			Vector3 vector2 = new Vector3(Mathf.Cos(f) * x2, 0f, Mathf.Sin(f) * x2);
			Vector3 point3 = GKCDDKNDHGO.MultiplyPoint(nBOIPPIDDOP.offset_c + vector2);
			Vector3 point4 = GKCDDKNDHGO.MultiplyPoint(nBOIPPIDDOP.offset_c + vector2 + Vector3.up * num3);
			Vector3 point5 = GKCDDKNDHGO.MultiplyPoint(nBOIPPIDDOP.offset_c + vector2 + Vector3.down * num3);
			if (IDHLFIPJOLK(KEEMIEJGNKH.MultiplyPoint(point3) - MOCMDKFFJOA, num, pMJGJCJLLPK, num2) || IDHLFIPJOLK(KEEMIEJGNKH.MultiplyPoint(point4) - MOCMDKFFJOA, num, pMJGJCJLLPK, num2) || IDHLFIPJOLK(KEEMIEJGNKH.MultiplyPoint(point5) - MOCMDKFFJOA, num, pMJGJCJLLPK, num2))
			{
				return true;
			}
			if (GGJFDAMFPCM(KEEMIEJGNKH.MultiplyPoint(point4) - MOCMDKFFJOA, KEEMIEJGNKH.MultiplyPoint(point5) - MOCMDKFFJOA, num, x, pMJGJCJLLPK, num2))
			{
				return true;
			}
		}
		Vector3 vector3 = Quaternion.AngleAxis(0f - num2, Vector3.up) * Vector3.forward;
		Vector3 vector4 = Quaternion.AngleAxis(num2, Vector3.up) * Vector3.forward;
		Vector3 forward = Vector3.forward;
		Vector3[] array = new Vector3[3] { vector3, forward, vector4 };
		float[] array2 = new float[3]
		{
			0f - num,
			0f,
			num
		};
		for (int j = 0; j < array2.Length; j++)
		{
			Vector3 hLGOMBEFJGN = BJAPDDLGEFO.MultiplyPoint(MOCMDKFFJOA + Vector3.up * array2[j]);
			if (OLDAHIEFPKC(hLGOMBEFJGN, nBOIPPIDDOP.w2l_c, nBOIPPIDDOP.offset_c, x2, num3))
			{
				return true;
			}
		}
		for (int k = 0; k < array.Length; k++)
		{
			for (int l = 0; l < array2.Length; l++)
			{
				Vector3 hLGOMBEFJGN2 = BJAPDDLGEFO.MultiplyPoint(MOCMDKFFJOA + array[k] * x + Vector3.up * array2[l]);
				if (OLDAHIEFPKC(hLGOMBEFJGN2, nBOIPPIDDOP.w2l_c, nBOIPPIDDOP.offset_c, x2, num3))
				{
					return true;
				}
			}
		}
		Vector3 aCCGGGPIHAM = BJAPDDLGEFO.MultiplyPoint(MOCMDKFFJOA + Vector3.up * num);
		Vector3 vector5 = BJAPDDLGEFO.MultiplyPoint(MOCMDKFFJOA + Vector3.down * num);
		Vector3 vector6 = BJAPDDLGEFO.MultiplyPoint(MOCMDKFFJOA + vector3 * x + Vector3.up * num);
		Vector3 fMDHHEJLPML = BJAPDDLGEFO.MultiplyPoint(MOCMDKFFJOA + vector3 * x + Vector3.down * num);
		Vector3 vector7 = BJAPDDLGEFO.MultiplyPoint(MOCMDKFFJOA + vector4 * x + Vector3.up * num);
		Vector3 fMDHHEJLPML2 = BJAPDDLGEFO.MultiplyPoint(MOCMDKFFJOA + vector4 * x + Vector3.down * num);
		if (PBPADKFBBIH(aCCGGGPIHAM, vector5, ref nBOIPPIDDOP) || PBPADKFBBIH(aCCGGGPIHAM, vector6, ref nBOIPPIDDOP) || PBPADKFBBIH(aCCGGGPIHAM, vector7, ref nBOIPPIDDOP) || PBPADKFBBIH(vector5, fMDHHEJLPML, ref nBOIPPIDDOP) || PBPADKFBBIH(vector5, fMDHHEJLPML2, ref nBOIPPIDDOP) || PBPADKFBBIH(vector6, fMDHHEJLPML, ref nBOIPPIDDOP) || PBPADKFBBIH(vector7, fMDHHEJLPML2, ref nBOIPPIDDOP))
		{
			return true;
		}
		int num4 = Mathf.Max(4, 6);
		Vector3 aCCGGGPIHAM2 = Vector3.zero;
		Vector3 aCCGGGPIHAM3 = Vector3.zero;
		for (int m = 0; m <= num4; m++)
		{
			float t = (float)m / (float)num4;
			Vector3 vector8 = Quaternion.AngleAxis(Mathf.Lerp(0f - num2, num2, t), Vector3.up) * Vector3.forward;
			Vector3 vector9 = BJAPDDLGEFO.MultiplyPoint(MOCMDKFFJOA + vector8 * x + Vector3.up * num);
			Vector3 vector10 = BJAPDDLGEFO.MultiplyPoint(MOCMDKFFJOA + vector8 * x + Vector3.down * num);
			if (OLDAHIEFPKC(vector9, nBOIPPIDDOP.w2l_c, nBOIPPIDDOP.offset_c, x2, num3) || OLDAHIEFPKC(vector10, nBOIPPIDDOP.w2l_c, nBOIPPIDDOP.offset_c, x2, num3))
			{
				return true;
			}
			if (m > 0 && (PBPADKFBBIH(aCCGGGPIHAM2, vector9, ref nBOIPPIDDOP) || PBPADKFBBIH(aCCGGGPIHAM3, vector10, ref nBOIPPIDDOP) || PBPADKFBBIH(vector9, vector10, ref nBOIPPIDDOP)))
			{
				return true;
			}
			aCCGGGPIHAM2 = vector9;
			aCCGGGPIHAM3 = vector10;
		}
		if (GGJFDAMFPCM(KEEMIEJGNKH.MultiplyPoint(point) - MOCMDKFFJOA, KEEMIEJGNKH.MultiplyPoint(point2) - MOCMDKFFJOA, num, x, pMJGJCJLLPK, num2))
		{
			return true;
		}
		return false;
	}

	public bool IMHNAPAGIIN(Matrix4x4 OBFNEJPDNLD, Matrix4x4 GHBCDANPMDI, Vector3 FNIGPHEPFJP, Vector3 FGJCBEHNEDM, Matrix4x4 BJAPDDLGEFO, Vector3 MOCMDKFFJOA, Vector3 OPFOBIKEAOO, ref Vector3 PLBJLNMMDCI)
	{
		if (!IMHNAPAGIIN(OBFNEJPDNLD, GHBCDANPMDI, FNIGPHEPFJP, FGJCBEHNEDM, BJAPDDLGEFO, MOCMDKFFJOA, OPFOBIKEAOO))
		{
			return false;
		}
		PDOJLHLLMNI(OBFNEJPDNLD, GHBCDANPMDI, FNIGPHEPFJP, FGJCBEHNEDM, BJAPDDLGEFO, MOCMDKFFJOA, out var EDMLKCMJGCP, out var LDIAGNFNACK);
		float num = LDIAGNFNACK + Vector3.Dot(EDMLKCMJGCP, OPFOBIKEAOO - MOCMDKFFJOA);
		Vector3 point = ((LDIAGNFNACK == num) ? MOCMDKFFJOA : (MOCMDKFFJOA + (OPFOBIKEAOO - MOCMDKFFJOA) * (LDIAGNFNACK / (LDIAGNFNACK - num))));
		PLBJLNMMDCI = BJAPDDLGEFO.MultiplyPoint3x4(point);
		return true;
	}

	[CompilerGenerated]
	internal static void LONKIGOHNAC(float GIANBBJADPH, bool OKJMOGDFJGA, bool CMMCACFOKBC, ref KJHANBOJPAB P_3)
	{
		if (GIANBBJADPH < -1E-05f || GIANBBJADPH > 1.00001f)
		{
			return;
		}
		Vector3 vector = P_3.p0 + P_3.delta * GIANBBJADPH;
		if ((!OKJMOGDFJGA || !(Mathf.Abs(vector.y) > P_3.halfHeight + 1E-05f)) && (!CMMCACFOKBC || !(vector.x * vector.x + vector.z * vector.z > P_3.radiusSqr + 1E-05f)))
		{
			float num = Mathf.Clamp01(GIANBBJADPH);
			if (!P_3.hasHit || num < P_3.bestT)
			{
				P_3.hasHit = true;
				P_3.bestT = num;
				P_3.bestPoint = P_3.p0 + P_3.delta * num;
			}
		}
	}

	public bool JONHPBEAAAE(Matrix4x4 BJAPDDLGEFO, Matrix4x4 KEEMIEJGNKH, Vector3 MOCMDKFFJOA, Vector3 KLHNHHCBEDN, Matrix4x4 GKCDDKNDHGO, Matrix4x4 PIODOLBJJIL, Vector3 DBAKFANPBFJ, Vector3 IBPCEJNFKNO)
	{
		GKLFDGLBOMK gKLFDGLBOMK = default;
		gKLFDGLBOMK.w2l_c = PIODOLBJJIL;
		gKLFDGLBOMK.offset_c = DBAKFANPBFJ;
		gKLFDGLBOMK.size_c = IBPCEJNFKNO;
		float y = KLHNHHCBEDN.y;
		float z = KLHNHHCBEDN.z;
		float num = y * 0.5f;
		float x = KLHNHHCBEDN.x;
		float pMJGJCJLLPK = x * x;
		float num2 = NDKLGKLCHIB(z);
		NOCOJCHDIFK.LGJNLKDAPHA(GKCDDKNDHGO, gKLFDGLBOMK.offset_c, gKLFDGLBOMK.size_c, ref OGLGHCEFPKL);
		for (int i = 0; i < OGLGHCEFPKL.Length; i++)
		{
			Vector3 iFGJNIKONIP = KEEMIEJGNKH.MultiplyPoint(OGLGHCEFPKL[i]) - MOCMDKFFJOA;
			if (IDHLFIPJOLK(iFGJNIKONIP, num, pMJGJCJLLPK, num2))
			{
				return true;
			}
		}
		if (OJDIHHOIDMB(BJAPDDLGEFO.MultiplyPoint(MOCMDKFFJOA), ref gKLFDGLBOMK))
		{
			return true;
		}
		if (OJDIHHOIDMB(BJAPDDLGEFO.MultiplyPoint(MOCMDKFFJOA + Vector3.up * num), ref gKLFDGLBOMK))
		{
			return true;
		}
		if (OJDIHHOIDMB(BJAPDDLGEFO.MultiplyPoint(MOCMDKFFJOA + Vector3.down * num), ref gKLFDGLBOMK))
		{
			return true;
		}
		Vector3 vector = Quaternion.AngleAxis(0f - num2, Vector3.up) * Vector3.forward;
		Vector3 vector2 = Quaternion.AngleAxis(num2, Vector3.up) * Vector3.forward;
		if (OJDIHHOIDMB(BJAPDDLGEFO.MultiplyPoint(MOCMDKFFJOA + vector * x), ref gKLFDGLBOMK))
		{
			return true;
		}
		if (OJDIHHOIDMB(BJAPDDLGEFO.MultiplyPoint(MOCMDKFFJOA + vector2 * x), ref gKLFDGLBOMK))
		{
			return true;
		}
		int[] array = new int[24]
		{
			0, 1, 1, 2, 2, 3, 3, 0, 4, 5,
			5, 6, 6, 7, 7, 4, 0, 4, 1, 5,
			2, 6, 3, 7
		};
		for (int j = 0; j < array.Length; j += 2)
		{
			Vector3 iDFFHLDMBCL = KEEMIEJGNKH.MultiplyPoint(OGLGHCEFPKL[array[j]]) - MOCMDKFFJOA;
			Vector3 dHJCDCCAMOA = KEEMIEJGNKH.MultiplyPoint(OGLGHCEFPKL[array[j + 1]]) - MOCMDKFFJOA;
			if (GGJFDAMFPCM(iDFFHLDMBCL, dHJCDCCAMOA, num, x, pMJGJCJLLPK, num2))
			{
				return true;
			}
		}
		return false;
	}

	private bool GGJFDAMFPCM(Vector3 IDFFHLDMBCL, Vector3 DHJCDCCAMOA, float DIOIPNCNBGM, float KKLLNAOJDIL, float PMJGJCJLLPK, float OPOAIOBAAPI)
	{
		if (IDHLFIPJOLK(IDFFHLDMBCL, DIOIPNCNBGM, PMJGJCJLLPK, OPOAIOBAAPI) || IDHLFIPJOLK(DHJCDCCAMOA, DIOIPNCNBGM, PMJGJCJLLPK, OPOAIOBAAPI))
		{
			return true;
		}
		Vector3 vector = DHJCDCCAMOA - IDFFHLDMBCL;
		if (Mathf.Abs(vector.y) > 1E-05f)
		{
			float num = (DIOIPNCNBGM - IDFFHLDMBCL.y) / vector.y;
			if (DMGCIJKCLOL(num))
			{
				Vector3 iFGJNIKONIP = IDFFHLDMBCL + vector * num;
				if (iFGJNIKONIP.x * iFGJNIKONIP.x + iFGJNIKONIP.z * iFGJNIKONIP.z <= PMJGJCJLLPK + 1E-05f && IDHLFIPJOLK(iFGJNIKONIP, DIOIPNCNBGM, PMJGJCJLLPK, OPOAIOBAAPI))
				{
					return true;
				}
			}
			float num2 = (0f - DIOIPNCNBGM - IDFFHLDMBCL.y) / vector.y;
			if (DMGCIJKCLOL(num2))
			{
				Vector3 iFGJNIKONIP2 = IDFFHLDMBCL + vector * num2;
				if (iFGJNIKONIP2.x * iFGJNIKONIP2.x + iFGJNIKONIP2.z * iFGJNIKONIP2.z <= PMJGJCJLLPK + 1E-05f && IDHLFIPJOLK(iFGJNIKONIP2, DIOIPNCNBGM, PMJGJCJLLPK, OPOAIOBAAPI))
				{
					return true;
				}
			}
		}
		float num3 = vector.x * vector.x + vector.z * vector.z;
		if (num3 > 1E-05f)
		{
			float num4 = 2f * (IDFFHLDMBCL.x * vector.x + IDFFHLDMBCL.z * vector.z);
			float num5 = IDFFHLDMBCL.x * IDFFHLDMBCL.x + IDFFHLDMBCL.z * IDFFHLDMBCL.z - PMJGJCJLLPK;
			float num6 = num4 * num4 - 4f * num3 * num5;
			if (num6 >= -1E-05f)
			{
				float num7 = Mathf.Sqrt(Mathf.Max(0f, num6));
				float num8 = 1f / (2f * num3);
				float num9 = (0f - num4 - num7) * num8;
				if (DMGCIJKCLOL(num9))
				{
					Vector3 iFGJNIKONIP3 = IDFFHLDMBCL + vector * num9;
					if (Mathf.Abs(iFGJNIKONIP3.y) <= DIOIPNCNBGM + 1E-05f && IDHLFIPJOLK(iFGJNIKONIP3, DIOIPNCNBGM, PMJGJCJLLPK, OPOAIOBAAPI))
					{
						return true;
					}
				}
				float num10 = (0f - num4 + num7) * num8;
				if (DMGCIJKCLOL(num10))
				{
					Vector3 iFGJNIKONIP4 = IDFFHLDMBCL + vector * num10;
					if (Mathf.Abs(iFGJNIKONIP4.y) <= DIOIPNCNBGM + 1E-05f && IDHLFIPJOLK(iFGJNIKONIP4, DIOIPNCNBGM, PMJGJCJLLPK, OPOAIOBAAPI))
					{
						return true;
					}
				}
			}
		}
		Vector3 vector2 = Quaternion.AngleAxis(0f - OPOAIOBAAPI, Vector3.up) * Vector3.forward;
		Vector3 vector3 = Quaternion.AngleAxis(OPOAIOBAAPI, Vector3.up) * Vector3.forward;
		Vector3[] array = new Vector3[2] { vector2, vector3 };
		for (int i = 0; i < array.Length; i++)
		{
			Vector3 lhs = Vector3.Cross(Vector3.up, array[i]);
			float num11 = Vector3.Dot(lhs, vector);
			if (Mathf.Abs(num11) <= 1E-05f)
			{
				continue;
			}
			float num12 = (0f - Vector3.Dot(lhs, IDFFHLDMBCL)) / num11;
			if (!DMGCIJKCLOL(num12))
			{
				continue;
			}
			Vector3 vector4 = IDFFHLDMBCL + vector * num12;
			if (Mathf.Abs(vector4.y) > DIOIPNCNBGM + 1E-05f)
			{
				continue;
			}
			Vector2 lhs2 = new Vector2(vector4.x, vector4.z);
			if (!(lhs2.magnitude > KKLLNAOJDIL + 1E-05f) && !(Vector2.Dot(rhs: new Vector2(array[i].x, array[i].z), lhs: lhs2) < -1E-05f))
			{
				if (OPOAIOBAAPI >= 179.99998f)
				{
					return true;
				}
				float current = Mathf.Atan2(vector4.x, vector4.z) * 57.29578f;
				float target = Mathf.Atan2(array[i].x, array[i].z) * 57.29578f;
				if (Mathf.Abs(Mathf.DeltaAngle(current, target)) <= 0.25f)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool DIGFCGFIGAD(Matrix4x4 EPJNBAHKKHA, Matrix4x4 IKNPFPLGLKG, Vector3 PPHDILGPPFD, Vector3 JFONODCBAGC, Matrix4x4 ENODILJPFBD, Matrix4x4 CEHPBCKIKHN, Vector3 IGHEDGPJFEO, Vector3 GBDEHHIKEAP, ref Vector3 CDDENBGIPKG)
	{
		CDDENBGIPKG = Vector3.zero;
		LJLJGLJCMNI(EPJNBAHKKHA, PPHDILGPPFD, JFONODCBAGC, CEHPBCKIKHN, IGHEDGPJFEO, GBDEHHIKEAP, ref OGLGHCEFPKL, ref NHCJLEBDEOP, ref PEAOOPCAHIF);
		for (int i = 0; i < 3; i++)
		{
			if (NHCJLEBDEOP[i].x > PEAOOPCAHIF[i].y)
			{
				return false;
			}
			if (NHCJLEBDEOP[i].y < PEAOOPCAHIF[i].x)
			{
				return false;
			}
		}
		Vector3 vector = ENODILJPFBD.MultiplyPoint(new Vector3(NHCJLEBDEOP[0].x + NHCJLEBDEOP[0].y, NHCJLEBDEOP[1].x + NHCJLEBDEOP[1].y, NHCJLEBDEOP[2].x + NHCJLEBDEOP[2].y) / 2f);
		LJLJGLJCMNI(ENODILJPFBD, IGHEDGPJFEO, GBDEHHIKEAP, IKNPFPLGLKG, PPHDILGPPFD, JFONODCBAGC, ref OGLGHCEFPKL, ref NHCJLEBDEOP, ref PEAOOPCAHIF);
		for (int j = 0; j < 3; j++)
		{
			if (NHCJLEBDEOP[j].x > PEAOOPCAHIF[j].y)
			{
				return false;
			}
			if (NHCJLEBDEOP[j].y < PEAOOPCAHIF[j].x)
			{
				return false;
			}
		}
		Vector3 vector2 = EPJNBAHKKHA.MultiplyPoint(new Vector3(NHCJLEBDEOP[0].x + NHCJLEBDEOP[0].y, NHCJLEBDEOP[1].x + NHCJLEBDEOP[1].y, NHCJLEBDEOP[2].x + NHCJLEBDEOP[2].y) / 2f);
		CDDENBGIPKG = (vector + vector2) / 2f;
		return true;
	}

	public bool GCFMEEIDCDO(Matrix4x4 OBFNEJPDNLD, Matrix4x4 GHBCDANPMDI, Vector3 FNIGPHEPFJP, float DMDHHKAKIGL, float HFDPEPLOOGA, float GNOCJFGCECL, Matrix4x4 GKCDDKNDHGO, Matrix4x4 PIODOLBJJIL, Vector3 IBPCEJNFKNO, ref Vector3 CDDENBGIPKG)
	{
		return true;
	}

	public bool MMJEICBNJKF(Matrix4x4 OBFNEJPDNLD, Matrix4x4 GHBCDANPMDI, Vector3 FNIGPHEPFJP, float HFDPEPLOOGA, float GNOCJFGCECL, float DMDHHKAKIGL, Vector3 HIBJHKBGELE, float KKLLNAOJDIL)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public bool DMNKEHLFKPL(Matrix4x4 EPJNBAHKKHA, Matrix4x4 IKNPFPLGLKG, Vector3 PPHDILGPPFD, Vector3 JFONODCBAGC, Matrix4x4 ENODILJPFBD, Matrix4x4 CEHPBCKIKHN, Vector3 IGHEDGPJFEO, Vector3 GBDEHHIKEAP)
	{
		float x = JFONODCBAGC.x;
		float num = JFONODCBAGC.y / 2f;
		float num2 = GBDEHHIKEAP.x / 2f;
		float num3 = GBDEHHIKEAP.y / 2f;
		float num4 = GBDEHHIKEAP.z / 2f;
		NOCOJCHDIFK.LGJNLKDAPHA(ENODILJPFBD, IGHEDGPJFEO, GBDEHHIKEAP, ref OGLGHCEFPKL);
		for (int i = 0; i < OGLGHCEFPKL.Length; i++)
		{
			Vector3 vector = IKNPFPLGLKG.MultiplyPoint(OGLGHCEFPKL[i]) - PPHDILGPPFD;
			if (Mathf.Abs(vector.y) <= num && vector.x * vector.x + vector.z * vector.z <= x * x)
			{
				return true;
			}
		}
		Vector3[] array = new Vector3[3]
		{
			EPJNBAHKKHA.MultiplyPoint(PPHDILGPPFD),
			EPJNBAHKKHA.MultiplyPoint(PPHDILGPPFD + Vector3.up * num),
			EPJNBAHKKHA.MultiplyPoint(PPHDILGPPFD + Vector3.down * num)
		};
		for (int j = 0; j < array.Length; j++)
		{
			Vector3 vector2 = CEHPBCKIKHN.MultiplyPoint(array[j]) - IGHEDGPJFEO;
			if (Mathf.Abs(vector2.x) <= num2 && Mathf.Abs(vector2.y) <= num3 && Mathf.Abs(vector2.z) <= num4)
			{
				return true;
			}
		}
		AGEFFNLIMBA[0] = array[1];
		AGEFFNLIMBA[1] = array[2];
		if (AOMHBJMBCFA(AGEFFNLIMBA, CEHPBCKIKHN, IGHEDGPJFEO, GBDEHHIKEAP))
		{
			return true;
		}
		int[] array2 = new int[24]
		{
			0, 1, 1, 2, 2, 3, 3, 0, 4, 5,
			5, 6, 6, 7, 7, 4, 0, 4, 1, 5,
			2, 6, 3, 7
		};
		Vector3 CDDENBGIPKG = Vector3.zero;
		for (int k = 0; k < array2.Length; k += 2)
		{
			AGEFFNLIMBA[0] = OGLGHCEFPKL[array2[k]];
			AGEFFNLIMBA[1] = OGLGHCEFPKL[array2[k + 1]];
			if (FPIPGNFJIBE(AGEFFNLIMBA, EPJNBAHKKHA, IKNPFPLGLKG, PPHDILGPPFD, JFONODCBAGC, ref CDDENBGIPKG, DFKJDLMOJEB: true))
			{
				return true;
			}
		}
		return false;
	}

	public bool MODHKOFDFDH(Matrix4x4 BJAPDDLGEFO, Matrix4x4 KEEMIEJGNKH, Vector3 MOCMDKFFJOA, Vector3 KLHNHHCBEDN, Vector3 HIBJHKBGELE, float KKLLNAOJDIL)
	{
		BBGFPCCGODI bBGFPCCGODI = default;
		bBGFPCCGODI.sectorRadius = KLHNHHCBEDN.x;
		float num = KLHNHHCBEDN.y * 0.5f;
		bBGFPCCGODI.halfAngle = NDKLGKLCHIB(KLHNHHCBEDN.z);
		Vector3 vector = KEEMIEJGNKH.MultiplyPoint(HIBJHKBGELE) - MOCMDKFFJOA;
		Vector2 pDHMIFOADMN = new Vector2(vector.x, vector.z);
		float num2 = Mathf.Max(0f, Mathf.Abs(vector.y) - num);
		return FEJLCHNDDON(pDHMIFOADMN, ref bBGFPCCGODI) + num2 * num2 <= KKLLNAOJDIL * KKLLNAOJDIL + 1E-05f;
	}

	public bool MODHKOFDFDH(Matrix4x4 BJAPDDLGEFO, Matrix4x4 KEEMIEJGNKH, Vector3 MOCMDKFFJOA, Vector3 KLHNHHCBEDN, Vector3 HIBJHKBGELE, float KKLLNAOJDIL, ref Vector3 CDDENBGIPKG)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public bool AOMHBJMBCFA(Vector3[] ODKPJDPIGOE, Matrix4x4 PIODOLBJJIL, Vector3 DBAKFANPBFJ, Vector3 IBPCEJNFKNO)
	{
		Vector3 mICLJJNHJEA = new Vector3(IBPCEJNFKNO.x, IBPCEJNFKNO.y, IBPCEJNFKNO.z);
		NOCOJCHDIFK.AOAJFMEFIHF(PIODOLBJJIL, DBAKFANPBFJ, ODKPJDPIGOE, ref NHCJLEBDEOP);
		PEAOOPCAHIF[0] = new Vector2((0f - IBPCEJNFKNO.x) / 2f, IBPCEJNFKNO.x / 2f);
		PEAOOPCAHIF[1] = new Vector2((0f - IBPCEJNFKNO.y) / 2f, IBPCEJNFKNO.y / 2f);
		PEAOOPCAHIF[2] = new Vector2((0f - IBPCEJNFKNO.z) / 2f, IBPCEJNFKNO.z / 2f);
		AGEFFNLIMBA[0] = PIODOLBJJIL.MultiplyPoint(ODKPJDPIGOE[0]) - DBAKFANPBFJ;
		AGEFFNLIMBA[1] = PIODOLBJJIL.MultiplyPoint(ODKPJDPIGOE[1]) - DBAKFANPBFJ;
		for (int i = 0; i < 3; i++)
		{
			if (NHCJLEBDEOP[i].x > PEAOOPCAHIF[i].y)
			{
				return false;
			}
			if (NHCJLEBDEOP[i].y < PEAOOPCAHIF[i].x)
			{
				return false;
			}
			if (NHCJLEBDEOP[i].x < PEAOOPCAHIF[i].x && NHCJLEBDEOP[i].y > PEAOOPCAHIF[i].x && NOCOJCHDIFK.PDHJHPJAFHD(AGEFFNLIMBA, (DPJMFOBNDKD)i, PEAOOPCAHIF[i].x, mICLJJNHJEA))
			{
				return true;
			}
			if (NHCJLEBDEOP[i].x < PEAOOPCAHIF[i].y && NHCJLEBDEOP[i].y > PEAOOPCAHIF[i].y && NOCOJCHDIFK.PDHJHPJAFHD(AGEFFNLIMBA, (DPJMFOBNDKD)i, PEAOOPCAHIF[i].y, mICLJJNHJEA))
			{
				return true;
			}
		}
		return false;
	}

	[CompilerGenerated]
	internal static bool OJDIHHOIDMB(Vector3 HLGOMBEFJGN, ref GKLFDGLBOMK P_1)
	{
		Vector3 vector = P_1.w2l_c.MultiplyPoint(HLGOMBEFJGN) - P_1.offset_c;
		if (Mathf.Abs(vector.x) <= P_1.size_c.x * 0.5f + 1E-05f && Mathf.Abs(vector.y) <= P_1.size_c.y * 0.5f + 1E-05f)
		{
			return Mathf.Abs(vector.z) <= P_1.size_c.z * 0.5f + 1E-05f;
		}
		return false;
	}
}
