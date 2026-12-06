using UnityEngine;

public class NFNODCKDKAH : KNENPGBDCJE
{
	private float MAMHEBJEOJH;

	private Vector3 PHKPCLCBDEL;

	private MDOOOEFIHNC GDLEOKDBOJD;

	private bool JPEELJMMJPG;

	public float KCNHNBFBJMG => (IIHMKDNGOAA.position - PHKPCLCBDEL).magnitude;

	public void BOCLKFPEKMF(float GMLNMKJCLGK)
	{
		float num = HFDJAMHIMAA<CEPLGABIMLC>()?.JOKJKBCBJAG(OAHBCEPFCAL.Bullet_Speed) ?? 0f;
		MAMHEBJEOJH = GMLNMKJCLGK / 100f * 1.0392001f * (1f + num);
	}

	public override void EPAEMFLAKDN()
	{
		MAMHEBJEOJH = 0f;
		PHKPCLCBDEL = Vector3.zero;
		JPEELJMMJPG = false;
	}

	public void GHLECOCMHFL()
	{
		JPEELJMMJPG = false;
	}

	public void MLCBIPNBJLE(MDOOOEFIHNC IEELGIJIDAL)
	{
		GDLEOKDBOJD = IEELGIJIDAL;
	}

	public override void ODMOPHHJKIN(float PHLIBECGKMO)
	{
		if (!JPEELJMMJPG)
		{
			return;
		}
		if (GDLEOKDBOJD != null)
		{
			float num = PHLIBECGKMO * MAMHEBJEOJH;
			Vector3 vector = ((!(GDLEOKDBOJD is AKJAHNFLLBL aKJAHNFLLBL)) ? (GDLEOKDBOJD.HFDJAMHIMAA<HPKFHINNGDB>()?.GNGLOGNENCG("1")?.position ?? Vector3.zero) : aKJAHNFLLBL.IIHMKDNGOAA.position);
			if (vector != Vector3.zero)
			{
				if ((vector - IIHMKDNGOAA.position).sqrMagnitude <= num * num)
				{
					IIHMKDNGOAA.position = vector;
				}
				else
				{
					IIHMKDNGOAA.position += IIHMKDNGOAA.forward * (PHLIBECGKMO * MAMHEBJEOJH);
				}
			}
			else
			{
				IIHMKDNGOAA.position += IIHMKDNGOAA.forward * (PHLIBECGKMO * MAMHEBJEOJH);
			}
		}
		else
		{
			IIHMKDNGOAA.position += IIHMKDNGOAA.forward * (PHLIBECGKMO * MAMHEBJEOJH);
		}
	}

	public override void PPDFDNHBAIB()
	{
	}

	public void OKHMBFFPJKC()
	{
		PHKPCLCBDEL = IIHMKDNGOAA.position;
		JPEELJMMJPG = true;
	}

	public override void FAGHHFMMNLH()
	{
		JPEELJMMJPG = false;
		MAMHEBJEOJH = 0f;
	}
}
