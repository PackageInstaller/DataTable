using UnityEngine;

public class OGCELHEDEOL
{
	public uint BPKJNBJDJPP;

	public CanvasGroup OCJJGAOBAFC;

	public MHOBOHLHCGA CIKOMNEDFOD;

	public KJGJNJCAAPF KLPDPLLEKCN;

	public virtual void LCLBPPALKCI()
	{
	}

	public virtual void OOBMAFNFHCM()
	{
	}

	public virtual void PMPBHIOBFJA(params object[] IIMDABNHAKL)
	{
	}

	public virtual void FJCKNDEFDKB()
	{
		if (OCJJGAOBAFC != null)
		{
			OCJJGAOBAFC.alpha = 1f;
			OCJJGAOBAFC.blocksRaycasts = true;
		}
		bool flag = false;
		flag = KLPDPLLEKCN != null && KLPDPLLEKCN.DGHCCLHKGGA != 0;
		CIKOMNEDFOD.GGOEBFCCNDI(flag);
	}

	public virtual void ENGADFKMDHK()
	{
		if (OCJJGAOBAFC != null)
		{
			OCJJGAOBAFC.alpha = 0f;
			OCJJGAOBAFC.blocksRaycasts = false;
		}
	}

	public OGCELHEDEOL(MHOBOHLHCGA NMMILDIJDLE, uint ONMOPBIIKHF, CanvasGroup IIHMKDNGOAA)
	{
		CIKOMNEDFOD = NMMILDIJDLE;
		BPKJNBJDJPP = ONMOPBIIKHF;
		OCJJGAOBAFC = IIHMKDNGOAA;
		KLPDPLLEKCN = LKPKEOCIFAI.NKKBHFIHHPH.GetDataById(BPKJNBJDJPP);
	}

	public virtual void MHEEICBDOEE()
	{
		CIKOMNEDFOD = null;
		OCJJGAOBAFC = null;
	}
}
