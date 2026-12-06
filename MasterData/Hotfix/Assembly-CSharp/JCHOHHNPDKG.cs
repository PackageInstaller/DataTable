using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public abstract class JCHOHHNPDKG
{
	protected readonly Dictionary<int, DIPJEBEBLMB> DJIAGNJADAL;

	[CompilerGenerated]
	private uint DFNMJOMMJLO__BackingField;

	[CompilerGenerated]
	private readonly bool LEMHGKABBLF__BackingField;

	public uint DCNCKLOKFJM
	{
		[CompilerGenerated]
		get
		{
			return DFNMJOMMJLO__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DFNMJOMMJLO__BackingField = value;
		}
	}

	public virtual bool DGPIEJLHJAB
	{
		[CompilerGenerated]
		get
		{
			return LEMHGKABBLF__BackingField;
		}
	}

	protected void POKNMPLHGLK(int EBIKBKEKOHI, DIPJEBEBLMB HDHFMFLADDJ)
	{
		if (HDHFMFLADDJ == null)
		{
			throw new Exception("Event handler is invalid.");
		}
		if (!DJIAGNJADAL.ContainsKey(EBIKBKEKOHI))
		{
			DJIAGNJADAL.set_Item(EBIKBKEKOHI, HDHFMFLADDJ);
			return;
		}
		Dictionary<int, DIPJEBEBLMB> dJIAGNJADAL = DJIAGNJADAL;
		dJIAGNJADAL.set_Item(EBIKBKEKOHI, (DIPJEBEBLMB)Delegate.Combine(dJIAGNJADAL.get_Item(EBIKBKEKOHI), HDHFMFLADDJ));
	}

	public bool GADGPIKLDGC(PMHLCLKODFC FFFGAJGEOLP, object KLEKEKBHFIK, int EBIKBKEKOHI, object LCHDHKPOFMB)
	{
		DIPJEBEBLMB value = null;
		if (DJIAGNJADAL.TryGetValue(EBIKBKEKOHI, out value) && value != null)
		{
			return value(FFFGAJGEOLP, KLEKEKBHFIK, LCHDHKPOFMB);
		}
		return false;
	}

	public virtual void GDFIIIIBNKO(PMHLCLKODFC FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
	}

	public virtual void FAHBAIGEDHJ(PMHLCLKODFC FFFGAJGEOLP, JCHOHHNPDKG PPDCFMMNJGJ)
	{
	}

	public virtual void FAGHHFMMNLH(PMHLCLKODFC FFFGAJGEOLP)
	{
	}

	protected void HGJBCKELKPO(int EBIKBKEKOHI, DIPJEBEBLMB HDHFMFLADDJ)
	{
		if (HDHFMFLADDJ == null)
		{
			throw new Exception("Event handler is invalid.");
		}
		if (DJIAGNJADAL.ContainsKey(EBIKBKEKOHI))
		{
			Dictionary<int, DIPJEBEBLMB> dJIAGNJADAL = DJIAGNJADAL;
			dJIAGNJADAL.set_Item(EBIKBKEKOHI, (DIPJEBEBLMB)Delegate.Remove(dJIAGNJADAL.get_Item(EBIKBKEKOHI), HDHFMFLADDJ));
		}
	}

	public virtual void OONPKLNIDAK(PMHLCLKODFC FFFGAJGEOLP)
	{
		DJIAGNJADAL.Clear();
	}

	public virtual void LKOLLIOIEBI(PMHLCLKODFC FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
	{
	}

	protected void OBOONDNMPED(PMHLCLKODFC FFFGAJGEOLP, Type EPNADLJEHFK)
	{
		if (EPNADLJEHFK == null)
		{
			throw new Exception("State type is invalid.");
		}
		if (!typeof(JCHOHHNPDKG).IsAssignableFrom(EPNADLJEHFK))
		{
			throw new Exception($"State type '{EPNADLJEHFK.FullName}' is invalid.");
		}
		FFFGAJGEOLP.OBOONDNMPED(EPNADLJEHFK);
	}

	protected void OBOONDNMPED<TState>(PMHLCLKODFC FFFGAJGEOLP) where TState : JCHOHHNPDKG
	{
		FFFGAJGEOLP.OBOONDNMPED<TState>();
	}

	public virtual void DNGDPHAKNPH(PMHLCLKODFC FFFGAJGEOLP)
	{
	}

	protected void POKNMPLHGLK<E>(E FJLCJIEGCKC, DIPJEBEBLMB HDHFMFLADDJ) where E : Enum
	{
		POKNMPLHGLK(FJLCJIEGCKC.GetHashCode(), HDHFMFLADDJ);
	}

	public JCHOHHNPDKG()
	{
		DJIAGNJADAL = new Dictionary<int, DIPJEBEBLMB>();
	}
}
