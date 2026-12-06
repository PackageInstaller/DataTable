using UnityEngine;

internal abstract class AJNFIGOJILM
{
	protected readonly JHDENNOBIJM CELFBOAIHEI;

	public bool DEFOCPCFFAA(Vector2 HOCCILHDMBC, out Vector2 MAFGBGEHLBJ)
	{
		MAFGBGEHLBJ = Vector2.zero;
		if (!CELFBOAIHEI.HMAKBNFHHHK(HOCCILHDMBC))
		{
			return false;
		}
		MAFGBGEHLBJ = (HOCCILHDMBC - BNDDFJECJMH()).normalized;
		return true;
	}

	public virtual void DPKIFEBIKEK(Vector2 HOCCILHDMBC)
	{
		CELFBOAIHEI.FJCKNDEFDKB();
	}

	protected AJNFIGOJILM(JHDENNOBIJM LABLEGMFPDM)
	{
		CELFBOAIHEI = LABLEGMFPDM;
	}

	public virtual bool JENLCKAKJMI(Vector2 HOCCILHDMBC, Camera PKONBMECNDM)
	{
		return true;
	}

	public abstract void GGMBBFPLMHH();

	protected abstract Vector2 BNDDFJECJMH();
}
