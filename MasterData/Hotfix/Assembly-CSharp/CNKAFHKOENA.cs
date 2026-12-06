using UnityEngine;

public static class CNKAFHKOENA
{
	public static bool MGILDDAIHHH(Vector3 ACMIPPJGMKE, Vector3 KJHBGFCCFCE, float IOLLKAJPBIL)
	{
		return Vector3.Dot(ACMIPPJGMKE, KJHBGFCCFCE) <= IOLLKAJPBIL;
	}

	public static bool KBMOFBJNMAB(Vector3 FPCBBCBABEO, Vector3 HHDJEAOPHGP, Vector3 MAFGBGEHLBJ, Vector3? HMDJMDILIDH, out Vector3 JCECOLIPJCB)
	{
		JCECOLIPJCB = FPCBBCBABEO;
		if (!HMDJMDILIDH.HasValue || !LAAJGIMJFAC.KHJMECKLPGG(FPCBBCBABEO) || !LAAJGIMJFAC.KHJMECKLPGG(HHDJEAOPHGP) || !LAAJGIMJFAC.KHJMECKLPGG(HMDJMDILIDH.Value) || !LAAJGIMJFAC.HCDJGOPBEKF(MAFGBGEHLBJ))
		{
			return false;
		}
		Vector3 normalized = MAFGBGEHLBJ.normalized;
		float num = Vector3.Dot(HHDJEAOPHGP - FPCBBCBABEO, normalized);
		float num2 = Vector3.Dot(HMDJMDILIDH.Value - FPCBBCBABEO, normalized);
		if (num <= 0.0001f || num2 < 0f || num2 >= num)
		{
			return false;
		}
		JCECOLIPJCB = FPCBBCBABEO + normalized * num;
		return true;
	}

	public static void GCPCIAPJCKA(Vector3 KPAKGABJJEG, Vector3 FKGLDGBKODC, Quaternion LLKOLAIIBDB, out Vector3 OPADFCOKLIM, out Vector3 LFLDHLFLAIE, out Vector3 LINAKEGEDEP)
	{
		OPADFCOKLIM = (KPAKGABJJEG + FKGLDGBKODC) * 0.5f;
		Quaternion quaternion = Quaternion.Inverse(LLKOLAIIBDB);
		LFLDHLFLAIE = quaternion * (KPAKGABJJEG - OPADFCOKLIM);
		LINAKEGEDEP = quaternion * (FKGLDGBKODC - OPADFCOKLIM);
	}

	public static void HJHOKGMGKIA(Vector3 MPGCHOFMNKH, Vector3 KJHBGFCCFCE, ref float OGJJKMLCCKJ, ref Vector3 IAKJMINEKEN)
	{
		float num = Vector3.Dot(MPGCHOFMNKH, KJHBGFCCFCE);
		if (num < OGJJKMLCCKJ)
		{
			OGJJKMLCCKJ = num;
			IAKJMINEKEN = MPGCHOFMNKH;
		}
	}
}
