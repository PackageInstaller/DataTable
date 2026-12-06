using System;
using System.Collections.Generic;

[AKKEFECJKHH]
public abstract class LKIEDBJHDOG<T> where T : class
{
	protected readonly Dictionary<int, global::MKDDICDOMJM<T>> DJIAGNJADAL;

	protected void OBOONDNMPED(global::HNKLHDJFJJL<T> FFFGAJGEOLP, Type EPNADLJEHFK)
	{
		if (EPNADLJEHFK == null)
		{
			throw new Exception("State type is invalid.");
		}
		if (!typeof(global::LKIEDBJHDOG<T>).IsAssignableFrom(EPNADLJEHFK))
		{
			throw new Exception($"State type '{EPNADLJEHFK.FullName}' is invalid.");
		}
		FFFGAJGEOLP.OBOONDNMPED(EPNADLJEHFK);
	}

	public virtual void FAHBAIGEDHJ(global::HNKLHDJFJJL<T> FFFGAJGEOLP, global::LKIEDBJHDOG<T> PPDCFMMNJGJ)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	protected void POKNMPLHGLK<E>(E FJLCJIEGCKC, global::MKDDICDOMJM<T> HDHFMFLADDJ) where E : Enum
	{
		POKNMPLHGLK(FJLCJIEGCKC.GetHashCode(), HDHFMFLADDJ);
	}

	public virtual void LKOLLIOIEBI(global::HNKLHDJFJJL<T> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	protected void HGJBCKELKPO(int EBIKBKEKOHI, global::MKDDICDOMJM<T> HDHFMFLADDJ)
	{
		if (HDHFMFLADDJ == null)
		{
			throw new Exception("Event handler is invalid.");
		}
		if (DJIAGNJADAL.ContainsKey(EBIKBKEKOHI))
		{
			Dictionary<int, global::MKDDICDOMJM<T>> dJIAGNJADAL = DJIAGNJADAL;
			dJIAGNJADAL.set_Item(EBIKBKEKOHI, (global::MKDDICDOMJM<T>)Delegate.Remove(dJIAGNJADAL.get_Item(EBIKBKEKOHI), HDHFMFLADDJ));
		}
	}

	public bool GADGPIKLDGC(global::HNKLHDJFJJL<T> FFFGAJGEOLP, object KLEKEKBHFIK, int EBIKBKEKOHI, object LCHDHKPOFMB)
	{
		global::MKDDICDOMJM<T> value = null;
		if (DJIAGNJADAL.TryGetValue(EBIKBKEKOHI, out value) && value != null)
		{
			return value(FFFGAJGEOLP, KLEKEKBHFIK, LCHDHKPOFMB);
		}
		return false;
	}

	protected void OBOONDNMPED<TState>(global::HNKLHDJFJJL<T> FFFGAJGEOLP) where TState : global::LKIEDBJHDOG<T>
	{
		FFFGAJGEOLP.OBOONDNMPED<TState>();
	}

	public LKIEDBJHDOG()
	{
		DJIAGNJADAL = new Dictionary<int, global::MKDDICDOMJM<T>>();
	}

	public virtual void GDFIIIIBNKO(global::HNKLHDJFJJL<T> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public virtual void OONPKLNIDAK(global::HNKLHDJFJJL<T> FFFGAJGEOLP)
	{
		DJIAGNJADAL.Clear();
	}

	protected void POKNMPLHGLK(int EBIKBKEKOHI, global::MKDDICDOMJM<T> HDHFMFLADDJ)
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
		Dictionary<int, global::MKDDICDOMJM<T>> dJIAGNJADAL = DJIAGNJADAL;
		dJIAGNJADAL.set_Item(EBIKBKEKOHI, (global::MKDDICDOMJM<T>)Delegate.Combine(dJIAGNJADAL.get_Item(EBIKBKEKOHI), HDHFMFLADDJ));
	}

	public virtual void FAGHHFMMNLH(global::HNKLHDJFJJL<T> FFFGAJGEOLP)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}
}
