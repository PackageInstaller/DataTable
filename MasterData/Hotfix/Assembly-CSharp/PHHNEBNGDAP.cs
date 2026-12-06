using GF.DarKov.VolumeTrigger;
using UnityEngine;

internal static class PHHNEBNGDAP
{
	private static float JCODNFPGBFK(float GPFLGKJMKHI)
	{
		return Mathf.Min(0.3f, GPFLGKJMKHI * 0.5f);
	}

	internal static void LCDPGLOIAGK(ref DarKovVolumeTriggerExportData IKFIGPANENK, out CNDHCHGCEMA DMBANKANKKK)
	{
		DMBANKANKKK = default;
		DMBANKANKKK.NKADKGAMLLJ = IKFIGPANENK.triggerId;
		DMBANKANKKK.NIGNAOPNOIE = IKFIGPANENK.groupId;
		DMBANKANKKK.KGONGBHABDO = (GBAJFMGECMA)IKFIGPANENK.business;
		DMBANKANKKK.BBMEMCDLKCO = IKFIGPANENK.cutsceneId;
		DMBANKANKKK.HFMEINEPBBE = (byte)IKFIGPANENK.shape;
		DMBANKANKKK.BFPDEPBEOAK = (GHJBANOJLLM)IKFIGPANENK.mode;
		DMBANKANKKK.APDEAGJFCDI = (MBAAFEHFPMH)IKFIGPANENK.phase;
		DMBANKANKKK.JEKKLONAJKK = IKFIGPANENK.initiallyActive != 0;
		DMBANKANKKK.LLNFIDOBHCG = IKFIGPANENK.Center;
		Quaternion rotation = IKFIGPANENK.Rotation;
		DMBANKANKKK.JDGPGEOIDOF = Quaternion.Inverse(rotation);
		Vector3 size = IKFIGPANENK.Size;
		Vector3 vector;
		if (DMBANKANKKK.HFMEINEPBBE == 1)
		{
			DMBANKANKKK.CNCNCFAAJPN = size.x * 0.5f;
			DMBANKANKKK.CNADDGGDFKA = size.y * 0.5f;
			float num = JCODNFPGBFK(DMBANKANKKK.CNCNCFAAJPN);
			float num2 = JCODNFPGBFK(DMBANKANKKK.CNADDGGDFKA);
			DMBANKANKKK.OKBCHEGKHOK = DMBANKANKKK.CNCNCFAAJPN + num;
			DMBANKANKKK.DJEEIMMAMOG = DMBANKANKKK.CNADDGGDFKA + num2;
			vector = new Vector3(num, num2, num);
		}
		else
		{
			DMBANKANKKK.EDDKPDOBKPD = new Vector3(size.x * 0.5f, size.y * 0.5f, size.z * 0.5f);
			Vector3 vector2 = new Vector3(JCODNFPGBFK(DMBANKANKKK.EDDKPDOBKPD.x), JCODNFPGBFK(DMBANKANKKK.EDDKPDOBKPD.y), JCODNFPGBFK(DMBANKANKKK.EDDKPDOBKPD.z));
			DMBANKANKKK.LBEBICOIIMI = DMBANKANKKK.EDDKPDOBKPD + vector2;
			vector = IHOABJOJFAI(rotation, vector2);
		}
		Vector3 aabbMin = IKFIGPANENK.AabbMin;
		Vector3 aabbMax = IKFIGPANENK.AabbMax;
		DMBANKANKKK.CHCOPJPEKPG = new Vector3(aabbMin.x - vector.x, aabbMin.y - vector.y, aabbMin.z - vector.z);
		DMBANKANKKK.JHAKBOCGJAN = new Vector3(aabbMax.x + vector.x, aabbMax.y + vector.y, aabbMax.z + vector.z);
	}

	internal static bool DAONJGCADCK(ref CNDHCHGCEMA GIANBBJADPH, Vector3 EPHLMOAEEOJ, float FLBCAPNGPGH, float ANJBPELAHBG)
	{
		if (EPHLMOAEEOJ.y + ANJBPELAHBG < GIANBBJADPH.CHCOPJPEKPG.y || EPHLMOAEEOJ.y > GIANBBJADPH.JHAKBOCGJAN.y)
		{
			return false;
		}
		if (EPHLMOAEEOJ.x + FLBCAPNGPGH < GIANBBJADPH.CHCOPJPEKPG.x || EPHLMOAEEOJ.x - FLBCAPNGPGH > GIANBBJADPH.JHAKBOCGJAN.x)
		{
			return false;
		}
		if (EPHLMOAEEOJ.z + FLBCAPNGPGH < GIANBBJADPH.CHCOPJPEKPG.z || EPHLMOAEEOJ.z - FLBCAPNGPGH > GIANBBJADPH.JHAKBOCGJAN.z)
		{
			return false;
		}
		return true;
	}

	internal static bool OGMJGDCLEOA(ref CNDHCHGCEMA GIANBBJADPH, Vector3 EPHLMOAEEOJ, bool BMJNBDJJLMO, float FLBCAPNGPGH, float ANJBPELAHBG)
	{
		Vector3 vector = EPHLMOAEEOJ - GIANBBJADPH.LLNFIDOBHCG;
		if (GIANBBJADPH.HFMEINEPBBE == 1)
		{
			float num = (BMJNBDJJLMO ? GIANBBJADPH.DJEEIMMAMOG : GIANBBJADPH.CNADDGGDFKA);
			if (vector.y > num || vector.y + ANJBPELAHBG < 0f - num)
			{
				return false;
			}
			float num2 = (BMJNBDJJLMO ? GIANBBJADPH.OKBCHEGKHOK : GIANBBJADPH.CNCNCFAAJPN) + FLBCAPNGPGH;
			return vector.x * vector.x + vector.z * vector.z <= num2 * num2;
		}
		Vector3 vector2 = GIANBBJADPH.JDGPGEOIDOF * vector;
		Vector3 vector3 = (BMJNBDJJLMO ? GIANBBJADPH.LBEBICOIIMI : GIANBBJADPH.EDDKPDOBKPD);
		if (vector2.x < 0f - vector3.x - FLBCAPNGPGH || vector2.x > vector3.x + FLBCAPNGPGH)
		{
			return false;
		}
		if (vector2.z < 0f - vector3.z - FLBCAPNGPGH || vector2.z > vector3.z + FLBCAPNGPGH)
		{
			return false;
		}
		if (vector2.y > vector3.y || vector2.y + ANJBPELAHBG < 0f - vector3.y)
		{
			return false;
		}
		return true;
	}

	private static Vector3 IHOABJOJFAI(Quaternion IEJOGHOKIIB, Vector3 NECKPKCEBJM)
	{
		Vector3 vector = IEJOGHOKIIB * Vector3.right;
		Vector3 vector2 = IEJOGHOKIIB * Vector3.up;
		Vector3 vector3 = IEJOGHOKIIB * Vector3.forward;
		return new Vector3(Mathf.Abs(vector.x) * NECKPKCEBJM.x + Mathf.Abs(vector2.x) * NECKPKCEBJM.y + Mathf.Abs(vector3.x) * NECKPKCEBJM.z, Mathf.Abs(vector.y) * NECKPKCEBJM.x + Mathf.Abs(vector2.y) * NECKPKCEBJM.y + Mathf.Abs(vector3.y) * NECKPKCEBJM.z, Mathf.Abs(vector.z) * NECKPKCEBJM.x + Mathf.Abs(vector2.z) * NECKPKCEBJM.y + Mathf.Abs(vector3.z) * NECKPKCEBJM.z);
	}
}
