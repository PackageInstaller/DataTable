using UnityEngine;

public class DKMECHGPJBH : HMGFHOAMKGI
{
	protected float OPDHANEGFIC = -1f;

	protected bool NLLFEHJJEIJ;

	protected float JFNDIKHEIML = 0.05f;

	protected float NCAKKBGLALN = 1f;

	public void HLBHLKBCGIJ(DAAJIIMIKPN COMMNCBHHCL, float PHLIBECGKMO)
	{
		if (OPDHANEGFIC == -1f)
		{
			OPDHANEGFIC = Time.realtimeSinceStartup;
			return;
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		float num = realtimeSinceStartup - OPDHANEGFIC;
		if (num <= JFNDIKHEIML)
		{
			return;
		}
		JFNDIKHEIML = 0.05f;
		num = JFNDIKHEIML;
		OPDHANEGFIC = realtimeSinceStartup;
		if (NLLFEHJJEIJ)
		{
			NCAKKBGLALN += num;
			if (NCAKKBGLALN > 1f)
			{
				NCAKKBGLALN = 1f;
				NLLFEHJJEIJ = false;
				JFNDIKHEIML = 0.5f;
			}
		}
		else
		{
			NCAKKBGLALN -= num;
			if (NCAKKBGLALN < 0f)
			{
				NCAKKBGLALN = 0f - NCAKKBGLALN;
				NLLFEHJJEIJ = true;
			}
		}
		COMMNCBHHCL.JEOODHBBIFA.SetAlpha(NCAKKBGLALN);
	}

	public void GCOIBHGFMOC()
	{
		OPDHANEGFIC = -1f;
		NLLFEHJJEIJ = false;
		JFNDIKHEIML = 0.05f;
		NCAKKBGLALN = 1f;
	}
}
