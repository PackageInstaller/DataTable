using UnityEngine;

internal static class DMAOAHJAFDP
{
	public static bool LJOPGANNILO(string JNNIIDNFONJ, string OIKBLLFCODF, out Vector3 HIBJHKBGELE, out Vector3 NHLPKFFGLCK)
	{
		HIBJHKBGELE = Vector3.zero;
		NHLPKFFGLCK = Vector3.zero;
		if (string.IsNullOrEmpty(JNNIIDNFONJ))
		{
			return false;
		}
		MADPHEKFNMM mADPHEKFNMM = MADPHEKFNMM.IMEHFOJFKKB;
		if (mADPHEKFNMM == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[Cutscene] anchor resolve failed anchor=" + JNNIIDNFONJ + " at=" + OIKBLLFCODF + " err=cutscene system missing");
			return false;
		}
		if (mADPHEKFNMM.GBAFDLKBEDP.LJOPGANNILO(JNNIIDNFONJ, out HIBJHKBGELE, out NHLPKFFGLCK, out var PGJKIKKCAPJ))
		{
			return true;
		}
		ICGIBJMKKJL.HCACLDKOOCC("[Cutscene] anchor resolve failed anchor=" + JNNIIDNFONJ + " at=" + OIKBLLFCODF + " err=" + PGJKIKKCAPJ);
		return false;
	}
}
