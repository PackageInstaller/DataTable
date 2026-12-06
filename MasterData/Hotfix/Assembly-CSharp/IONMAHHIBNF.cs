using System;
using System.Collections.Generic;

public class IONMAHHIBNF<T, T1, TAll> : GADHPMCLBEG where T1 : class where TAll : class
{
	public delegate void DOKBLHJCGFC(T1 CCEDPPPHDFI);

	public delegate void LKGKJMPCIAE(TAll CCEDPPPHDFI);

	protected bool HBLNEOIIEKK;

	protected bool LANLPCMKMGD;

	public Dictionary<int, DOKBLHJCGFC> PIECKNGEKFK;

	protected LKGKJMPCIAE IKDPNPHKBOH;

	public void NIJCKENBIHJ()
	{
		BOOANDLFHCI();
		PIECKNGEKFK?.Clear();
		PIECKNGEKFK = null;
	}

	public virtual void DGKMANKOHKI(bool NOKDELEGNHK = false)
	{
		if (NOKDELEGNHK)
		{
			LANLPCMKMGD = true;
		}
		HBLNEOIIEKK = true;
	}

	protected virtual void BOOANDLFHCI()
	{
	}

	public void CCMIHKDCKPG(LKGKJMPCIAE OODGMECPKJO)
	{
		IKDPNPHKBOH = OODGMECPKJO;
	}

	public IONMAHHIBNF()
	{
		PIECKNGEKFK = new Dictionary<int, DOKBLHJCGFC>();
		IKDPNPHKBOH = null;
		HBLNEOIIEKK = false;
		LANLPCMKMGD = false;
	}

	public void BGEOHDGJPOC()
	{
	}

	public void OBCKABFMBDE<TCall>(TCall CCEDPPPHDFI)
	{
		IKDPNPHKBOH?.Invoke(CCEDPPPHDFI as TAll);
		ACDFHMLBLJA();
	}

	public bool MDNACCOCGPD()
	{
		if (!HBLNEOIIEKK)
		{
			return LANLPCMKMGD;
		}
		return true;
	}

	public void FMKIEECNOOE(LKGKJMPCIAE OODGMECPKJO)
	{
		IKDPNPHKBOH = null;
	}

	public void HCLOOCDIAPE<TType, TCall>(TType PAPJDGEPNMB, TCall CCEDPPPHDFI)
	{
		int key = Convert.ToInt32(PAPJDGEPNMB);
		if (PIECKNGEKFK.TryGetValue(key, out var value))
		{
			value(CCEDPPPHDFI as T1);
		}
		ACDFHMLBLJA();
	}

	public void BPPPLLEIOLJ(T PAPJDGEPNMB, DOKBLHJCGFC CIOCCGHBGOK)
	{
		if (PIECKNGEKFK != null && PIECKNGEKFK.TryGetValue(Convert.ToInt32(PAPJDGEPNMB), out var value))
		{
			value = (DOKBLHJCGFC)Delegate.Remove(value, CIOCCGHBGOK);
		}
	}

	public void HBADCEFODGB(T PAPJDGEPNMB, DOKBLHJCGFC CIOCCGHBGOK)
	{
		if (PIECKNGEKFK.TryGetValue(Convert.ToInt32(PAPJDGEPNMB), out var value))
		{
			value = (DOKBLHJCGFC)Delegate.Combine(value, CIOCCGHBGOK);
		}
		else
		{
			PIECKNGEKFK.set_Item(Convert.ToInt32(PAPJDGEPNMB), CIOCCGHBGOK);
		}
	}

	public virtual void ACDFHMLBLJA()
	{
		HBLNEOIIEKK = false;
	}
}
