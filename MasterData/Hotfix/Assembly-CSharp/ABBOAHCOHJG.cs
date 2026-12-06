using System.Collections.Generic;
using UnityEngine;

public abstract class ABBOAHCOHJG<T> : DOHGAMKEFKG where T : NHEGBAKNBNO
{
	private HashSet<string> IPACPAFCPMK = new HashSet<string>();

	protected List<MGNMFJGEPLJ> NOPGINICJME = new List<MGNMFJGEPLJ>(10);

	private float MGDKBABICII;

	private MCEHLBKNEFF NMMILDIJDLE;

	public void DGIHJOCHHPA()
	{
		FAHBAIGEDHJ();
	}

	protected virtual void LKOLLIOIEBI(float PHLIBECGKMO)
	{
	}

	public bool PKIBAFKGECJ(string LJOKKHADJFE)
	{
		return IPACPAFCPMK.Add(LJOKKHADJFE);
	}

	protected virtual void FAHBAIGEDHJ()
	{
	}

	public bool OFBLFFOFAOJ(MGNMFJGEPLJ JEKBCECGHJP)
	{
		if (!IPACPAFCPMK.Contains(JEKBCECGHJP.BELCOBHJFPH) && !DOIAAKIFOEE.GNCOLGJOLCJ())
		{
			return false;
		}
		NOPGINICJME.Add(JEKBCECGHJP);
		return true;
	}

	public void OALDFGABMCP()
	{
		GDFIIIIBNKO();
		MGDKBABICII = Time.realtimeSinceStartup;
	}

	protected virtual void IPMIHJNPBLE(MGNMFJGEPLJ JEKBCECGHJP, T NOEILHGEAMF)
	{
	}

	protected abstract float GFFNELHJOKI();

	public void Update(float PHLIBECGKMO)
	{
		LKOLLIOIEBI(PHLIBECGKMO);
		if (NOPGINICJME == null || NOPGINICJME.Count <= 0)
		{
			return;
		}
		float num = GFFNELHJOKI();
		if (!(Time.realtimeSinceStartup - MGDKBABICII < num))
		{
			MGDKBABICII = Time.realtimeSinceStartup;
			for (int num2 = NOPGINICJME.Count - 1; num2 >= 0; num2--)
			{
				MGNMFJGEPLJ mGNMFJGEPLJ = NOPGINICJME.get_Item(num2);
				T nOEILHGEAMF = NMMILDIJDLE.JMJGDAGECHD<T>(mGNMFJGEPLJ.BELCOBHJFPH);
				IPMIHJNPBLE(mGNMFJGEPLJ, nOEILHGEAMF);
			}
		}
	}

	protected virtual void GDFIIIIBNKO()
	{
	}

	public void CDGBJPIFIIN(MCEHLBKNEFF NJLELAOLJLP)
	{
		NMMILDIJDLE = NJLELAOLJLP;
	}
}
