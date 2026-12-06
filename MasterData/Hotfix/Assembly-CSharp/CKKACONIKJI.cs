using UnityEngine;

public class CKKACONIKJI : ALGKEBNCLDD
{
	private readonly Vector3 EGOIEJMOLJG;

	private readonly float LAKCJNIEBAK;

	private readonly float LNLDHLDAEFO;

	private float APMIMDDJENN;

	protected override float LMGNDLDFLLK => LNLDHLDAEFO + 0.5f;

	public CKKACONIKJI(Vector3 AFEANGCIHIP, float HDLMMEDLNCD = 0.1f, float INPHPHODBMF = 8f)
	{
		EGOIEJMOLJG = AFEANGCIHIP;
		LAKCJNIEBAK = HDLMMEDLNCD;
		LNLDHLDAEFO = INPHPHODBMF;
	}

	protected override void PGOBNPCMNHA()
	{
		GIHKAGKCKEL?.JCOLNIOJDID?.LMLJCKHHONP<GEBJIEOECGK>(default);
	}

	protected override void LKMIJANHBGE()
	{
		APMIMDDJENN = 0f;
	}

	protected override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		IJPNLIHCGII iJPNLIHCGII = GIHKAGKCKEL?.JCOLNIOJDID;
		if (iJPNLIHCGII == null)
		{
			HJHNNCMCBGH();
			return;
		}
		APMIMDDJENN += PHLIBECGKMO;
		Vector3 vector = EGOIEJMOLJG - GIHKAGKCKEL.FGFGFDDKLPC;
		vector.y = 0f;
		if (vector.magnitude <= LAKCJNIEBAK || APMIMDDJENN >= LNLDHLDAEFO)
		{
			iJPNLIHCGII.LMLJCKHHONP<GEBJIEOECGK>(default);
			HJHNNCMCBGH();
		}
		else
		{
			Vector3 normalized = vector.normalized;
			GIHKAGKCKEL.OONPPDDLLNL?.LAJJFAHLDBI(normalized, BEDJEKGHIAN.MoveHeading);
			iJPNLIHCGII.LMLJCKHHONP(new IAAJCMKPMCF(new Vector2(normalized.x, normalized.z)));
		}
	}
}
