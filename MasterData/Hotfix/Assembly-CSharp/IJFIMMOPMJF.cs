using UnityEngine;

public class IJFIMMOPMJF : global::GHFAAMMIEKH<FFCFLBDMHEJ>
{
	private float HANPKNHMLMP;

	private KGKGCEPHPHG DKBPNKNGMPK;

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		HANPKNHMLMP -= Time.deltaTime;
		if (HANPKNHMLMP <= 0f)
		{
			KIKIGOOBEJP();
		}
	}

	public IJFIMMOPMJF(MLGCBFDMNPA LBAGFFMFJLC)
		: base(LBAGFFMFJLC)
	{
		DKBPNKNGMPK = PEIMNEINELE.NKGFNBPBCGI<KGKGCEPHPHG>();
	}

	protected override void HPEMFOAJBLD()
	{
		GKFEIGOBAHE dataById = LKPKEOCIFAI.DCPACGGEMAE.GetDataById(IAMNDCLKDIB.MGECCGHDCHA);
		float num = float.MaxValue;
		float num2 = float.MinValue;
		float num3 = num;
		float num4 = num2;
		PJMCJFAEDFP pJMCJFAEDFP = null;
		foreach (uint item in dataById.MGGAMAAKFEI)
		{
			if (pJMCJFAEDFP == null)
			{
				pJMCJFAEDFP = PEIMNEINELE.JINMJKMEGOE.ICELANLPIMM(item);
			}
			Vector3 vector = pJMCJFAEDFP.EFNOKNLJFLE(item).DNDDFBCEICN;
			if (vector.x < num)
			{
				num = vector.x;
			}
			if (vector.z < num3)
			{
				num3 = vector.z;
			}
			if (vector.x > num2)
			{
				num2 = vector.x;
			}
			if (vector.z > num4)
			{
				num4 = vector.z;
			}
		}
		Vector3 vector2 = new Vector3((num + num2) * 0.5f, 0f, (num3 + num4) * 0.5f);
		if (pJMCJFAEDFP == null)
		{
			pJMCJFAEDFP = PEIMNEINELE.JINMJKMEGOE.HEKPCLACADD(vector2);
		}
		NCNLJOAEJGK nCNLJOAEJGK = pJMCJFAEDFP.HENIFNGPLIL(vector2);
		vector2.y = nCNLJOAEJGK.KLCPEBDGJAM.AEGDKGKFIEC();
		DKBPNKNGMPK.SendMessage(544u, vector2);
		HANPKNHMLMP = (float)LKPKEOCIFAI.NFHGNKKDPII.KBKMDOPFHFO / 60f;
	}
}
