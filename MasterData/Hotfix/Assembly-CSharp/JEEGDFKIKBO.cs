using UnityEngine;

public class JEEGDFKIKBO : KHGDGOBIDBF
{
	private readonly float DFOMONJEJOA;

	private readonly float PEJDDJNMKEJ;

	private readonly float LNLDHLDAEFO;

	private float APMIMDDJENN;

	protected override void LKMIJANHBGE()
	{
		APMIMDDJENN = 0f;
	}

	protected override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		if (GIHKAGKCKEL == null)
		{
			HJHNNCMCBGH();
			return;
		}
		APMIMDDJENN += PHLIBECGKMO;
		Vector3 vector = GIHKAGKCKEL.FGFGFDDKLPC;
		vector.y = Mathf.MoveTowards(vector.y, DFOMONJEJOA, PEJDDJNMKEJ * PHLIBECGKMO);
		PJCPPCJMKCM(vector);
		if (Mathf.Abs(vector.y - DFOMONJEJOA) <= 0.001f || APMIMDDJENN >= LNLDHLDAEFO)
		{
			GIHKAGKCKEL.DIMLPEDMIBI.KCIBLBOIOAI?.HCJLOIEOMLM(vector);
			GIHKAGKCKEL.DIMLPEDMIBI.KCIBLBOIOAI?.MFOBBBPJCLH();
			HJHNNCMCBGH();
		}
	}

	public JEEGDFKIKBO(float DFMNOEMKJHK, float AAHNICBBFEL = 4f, float INPHPHODBMF = 5f)
	{
		DFOMONJEJOA = DFMNOEMKJHK;
		PEJDDJNMKEJ = Mathf.Max(0.01f, AAHNICBBFEL);
		LNLDHLDAEFO = INPHPHODBMF;
	}
}
