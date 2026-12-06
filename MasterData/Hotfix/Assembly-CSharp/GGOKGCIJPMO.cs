using UnityEngine;

public sealed class GGOKGCIJPMO : NEMCPAEPGGE
{
	private Animator IOLNINABNNA;

	public override void KIEMPIFANIN(int DBCJOJGIAGB, float IMBDBDFDNLH)
	{
		IOLNINABNNA.SetLayerWeight(DBCJOJGIAGB, IMBDBDFDNLH);
	}

	public override void NABEDBMGPJL(string LEPFEOJODJI, int DBCJOJGIAGB)
	{
		IOLNINABNNA.Play(LEPFEOJODJI, DBCJOJGIAGB);
	}

	public override void LHCOHJCEEJJ(int DBCJOJGIAGB, float IMBDBDFDNLH, float IKALFBEIPAJ)
	{
	}

	public override void OLJGFBHAAMP(string LOFOELMBDBM, float IMBDBDFDNLH)
	{
		IOLNINABNNA.SetFloat(LOFOELMBDBM, IMBDBDFDNLH);
	}

	public override void BELHMFKCNDA(string LOFOELMBDBM, bool IMBDBDFDNLH)
	{
		IOLNINABNNA.SetBool(LOFOELMBDBM, IMBDBDFDNLH);
	}

	public override void IKNPIAKLFMJ(string LOFOELMBDBM, int IMBDBDFDNLH)
	{
		IOLNINABNNA.SetInteger(LOFOELMBDBM, IMBDBDFDNLH);
	}

	public override void CECKFACCHPL()
	{
		IOLNINABNNA?.ApplyBuiltinRootMotion();
	}

	public override Vector3 IBKIFNCOMPP()
	{
		return IOLNINABNNA.velocity;
	}

	public override void BMJFGEPHPBG(string ADFAFGDMBLM)
	{
		IOLNINABNNA.SetTrigger(ADFAFGDMBLM);
	}

	public override void NPDMGKJOMDO(PFGHDBEGFPM NMMOCLDOLIG)
	{
		IOLNINABNNA = NMMOCLDOLIG.HFDJAMHIMAA<Animator>(GFAMPEJGMOO: true);
		GHLGOHAFBLD = IOLNINABNNA != null;
	}

	public override void EHMDJBPDNHP(string LOFOELMBDBM)
	{
		IOLNINABNNA.ResetTrigger(LOFOELMBDBM);
	}

	public override float BNGCFAFKDNI()
	{
		return IOLNINABNNA.speed;
	}
}
