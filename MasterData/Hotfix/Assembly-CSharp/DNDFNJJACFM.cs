using UnityEngine;

public class DNDFNJJACFM : JEMOHMDKCNI
{
	private BALGKLDJEIK IPPCNADFGNN;

	protected override GameObject EHNKLLOKPBM(OHMJJOBIMHE KJLDMPIDMEC, KLFLCLAAAAC PAPJDGEPNMB)
	{
		GameObject gameObject = base.EHNKLLOKPBM(KJLDMPIDMEC, PAPJDGEPNMB);
		Animator component = gameObject.GetComponent<Animator>();
		if (component != null)
		{
			CODPONIKPAG(component, KJLDMPIDMEC);
		}
		return gameObject;
	}

	public DNDFNJJACFM(FOLIEOFGDCF AJCECMHHPDG)
		: base(AJCECMHHPDG)
	{
		if (AJCECMHHPDG is BALGKLDJEIK iPPCNADFGNN)
		{
			IPPCNADFGNN = iPPCNADFGNN;
		}
	}
}
