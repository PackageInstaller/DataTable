using CommonFrameWork;
using UnityEngine;

public class LMKBKKJGADD : Singleton<LMKBKKJGADD>
{
	private Transform CMPKMJFCKJD;

	public Transform KJJLCHAONHG;

	public float NODCBLPLCPH = 1.5f;

	public LayerMask DNMDGHJFAMB = -1;

	public int BMEAHKHMPPF;

	public ShaderLightSetting HOBPLMMIHBN;

	public float NJNJAOOHACN = 1f;

	public Transform KABOOAPMLON
	{
		get
		{
			return CMPKMJFCKJD;
		}
		set
		{
			CMPKMJFCKJD = value;
			NKNEIOMHCII();
		}
	}

	private void NKNEIOMHCII()
	{
		if (HOBPLMMIHBN == null)
		{
			PMIPHDPHMPE();
		}
	}

	public void PMIPHDPHMPE()
	{
		HOBPLMMIHBN = Object.FindObjectOfType<ShaderLightSetting>();
		if (HOBPLMMIHBN != null)
		{
			KJJLCHAONHG = HOBPLMMIHBN.transform.Find("MCharLight");
		}
	}

	public void OCHEEHEMFOP(bool IMBDBDFDNLH)
	{
		GFDLAMFINLM gFDLAMFINLM = GFDLAMFINLM.IMEHFOJFKKB;
		if (gFDLAMFINLM != null)
		{
			gFDLAMFINLM.HNPJIALBMIN = IMBDBDFDNLH;
		}
	}
}
