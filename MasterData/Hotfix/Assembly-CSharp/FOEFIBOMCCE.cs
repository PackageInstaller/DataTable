using System;
using UnityEngine;

public sealed class FOEFIBOMCCE
{
	public readonly Matrix4x4 ICLJLLHGNND;

	public readonly Matrix4x4 LNHLJICFCFI;

	public readonly Rect IPAELACGHJE;

	public readonly Vector3 BMPKMJAHGJB;

	public readonly Quaternion MBBACMGANGM;

	public readonly float CKIFCCNBANF;

	public readonly float HDIDMJEGDBL;

	public readonly float HPDFBFCABEP;

	public uint FELJPPCKCLO;

	public Transform[] GLBBIANBAJM;

	public static FOEFIBOMCCE MCOEGPHFNJO(Matrix4x4 FMJIBNDGDCI, Rect DFADCJIPDON, float MEEPBPJJGMN, float NKOLPKECDIB, float JJMIKFBGCBC, float ONMMNMCEFKA = 15f)
	{
		if (!KHJMECKLPGG(MEEPBPJJGMN) || Mathf.Abs(MEEPBPJJGMN) < 0.01f || !KHJMECKLPGG(FMJIBNDGDCI.determinant) || Mathf.Abs(FMJIBNDGDCI.determinant) < 1E-06f)
		{
			throw new ArgumentException("Custom wall camera requires a valid wall frame and nonzero distance.");
		}
		Vector3 normalized = FMJIBNDGDCI.MultiplyVector(Vector3.forward).normalized;
		Vector3 vector = FMJIBNDGDCI.MultiplyPoint3x4(new Vector3(DFADCJIPDON.center.x, DFADCJIPDON.center.y, 0f));
		Quaternion lLKOLAIIBDB = Quaternion.LookRotation((MEEPBPJJGMN > 0f) ? (-normalized) : normalized, FMJIBNDGDCI.MultiplyVector(Vector3.up).normalized);
		return OJACCAHGIGM(FMJIBNDGDCI, DFADCJIPDON, vector + normalized * MEEPBPJJGMN, lLKOLAIIBDB, NKOLPKECDIB, JJMIKFBGCBC, ONMMNMCEFKA);
	}

	public static FOEFIBOMCCE OJACCAHGIGM(Matrix4x4 FMJIBNDGDCI, Rect DFADCJIPDON, Vector3 OPADFCOKLIM, Quaternion LLKOLAIIBDB, float NKOLPKECDIB, float JJMIKFBGCBC, float ONMMNMCEFKA = 15f)
	{
		return new FOEFIBOMCCE(FMJIBNDGDCI, DFADCJIPDON, OPADFCOKLIM, LLKOLAIIBDB, NKOLPKECDIB, JJMIKFBGCBC, ONMMNMCEFKA);
	}

	private static bool KHJMECKLPGG(float IMBDBDFDNLH)
	{
		if (!float.IsNaN(IMBDBDFDNLH))
		{
			return !float.IsInfinity(IMBDBDFDNLH);
		}
		return false;
	}

	internal Vector2 HKKDDLFKKFP(Vector2 OEKBDIEELED)
	{
		return new Vector2(Mathf.Clamp(OEKBDIEELED.x, IPAELACGHJE.xMin, IPAELACGHJE.xMax), Mathf.Clamp(OEKBDIEELED.y, IPAELACGHJE.yMin, IPAELACGHJE.yMax));
	}

	private FOEFIBOMCCE(Matrix4x4 FMJIBNDGDCI, Rect DFADCJIPDON, Vector3 OPADFCOKLIM, Quaternion LLKOLAIIBDB, float NKOLPKECDIB, float JJMIKFBGCBC, float ONMMNMCEFKA)
	{
		if (!KHJMECKLPGG(DFADCJIPDON.x) || !KHJMECKLPGG(DFADCJIPDON.y) || !KHJMECKLPGG(DFADCJIPDON.width) || !KHJMECKLPGG(DFADCJIPDON.height) || DFADCJIPDON.width <= 0f || DFADCJIPDON.height <= 0f || !KHJMECKLPGG(FMJIBNDGDCI.determinant) || Mathf.Abs(FMJIBNDGDCI.determinant) < 1E-06f || !KHJMECKLPGG(OPADFCOKLIM.x) || !KHJMECKLPGG(OPADFCOKLIM.y) || !KHJMECKLPGG(OPADFCOKLIM.z) || !KHJMECKLPGG(LLKOLAIIBDB.x) || !KHJMECKLPGG(LLKOLAIIBDB.y) || !KHJMECKLPGG(LLKOLAIIBDB.z) || !KHJMECKLPGG(LLKOLAIIBDB.w) || LLKOLAIIBDB.x * LLKOLAIIBDB.x + LLKOLAIIBDB.y * LLKOLAIIBDB.y + LLKOLAIIBDB.z * LLKOLAIIBDB.z + LLKOLAIIBDB.w * LLKOLAIIBDB.w < 1E-06f || !KHJMECKLPGG(NKOLPKECDIB) || !KHJMECKLPGG(ONMMNMCEFKA) || !KHJMECKLPGG(JJMIKFBGCBC) || ONMMNMCEFKA <= 0f || JJMIKFBGCBC >= 180f || ONMMNMCEFKA > NKOLPKECDIB || NKOLPKECDIB > JJMIKFBGCBC)
		{
			throw new ArgumentException("Invalid custom wall camera settings.");
		}
		ICLJLLHGNND = FMJIBNDGDCI;
		LNHLJICFCFI = FMJIBNDGDCI.inverse;
		IPAELACGHJE = DFADCJIPDON;
		BMPKMJAHGJB = OPADFCOKLIM;
		MBBACMGANGM = LLKOLAIIBDB;
		CKIFCCNBANF = NKOLPKECDIB;
		HDIDMJEGDBL = ONMMNMCEFKA;
		HPDFBFCABEP = JJMIKFBGCBC;
	}
}
