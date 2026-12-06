using UnityEngine;

public class FLBJNGCFCHB : PDHNMMKJDLN
{
	private static int ENIBLCALHPI = Animator.StringToHash("Sel");

	private Animator EOBHELMIIEL;

	public FLBJNGCFCHB(GameObject IIHMKDNGOAA)
		: base(IIHMKDNGOAA)
	{
		EOBHELMIIEL = IIHMKDNGOAA.GetComponent<Animator>();
	}

	public override void NKKEJDKGIKJ(bool JGOFOKFGDKI)
	{
		LNHBGBEAHIP = JGOFOKFGDKI;
		EOBHELMIIEL.SetBool(ENIBLCALHPI, JGOFOKFGDKI);
	}
}
