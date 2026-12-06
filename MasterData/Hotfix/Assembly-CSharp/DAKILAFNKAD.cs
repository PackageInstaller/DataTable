using UnityEngine;

public class DAKILAFNKAD : OEKIFGPLMFM
{
	public readonly float IOGPPMLPBDE;

	public Vector3 FMGBEOFMIDM;

	public Vector2 NLNIOFKGBOH;

	public DAKILAFNKAD(float FMDDONDECMJ)
	{
		IOGPPMLPBDE = FMDDONDECMJ;
	}

	public bool IFFPPDILBLP(NOIBENINIII DKCCIKDMMLJ)
	{
		Vector3 mAFGBGEHLBJ = DKCCIKDMMLJ.COAJIAIFHLN.NNIKPDKALCI - FMGBEOFMIDM;
		float num = mAFGBGEHLBJ.x * mAFGBGEHLBJ.x + mAFGBGEHLBJ.z * mAFGBGEHLBJ.z;
		if (num > IOGPPMLPBDE * IOGPPMLPBDE)
		{
			return false;
		}
		float num2 = DKCCIKDMMLJ.NIDNEAJCGIG?.EAEOCKOMKAO ?? 0f;
		if (num2 == 0f)
		{
			return Mathf.Approximately(mAFGBGEHLBJ.BEEPFIMPCAO(), NLNIOFKGBOH.OAADGECJBEC());
		}
		float num3 = Mathf.Atan2(num2, Mathf.Sqrt(num));
		if (Mathf.Abs(mAFGBGEHLBJ.JOBDPCLGLHF() - NLNIOFKGBOH.KPNKLEPKPLF()) <= num3)
		{
			return true;
		}
		return false;
	}
}
