using System;
using System.Collections.Generic;

public class OEKGBMGBGED<T>
{
	private Stack<T> JEKBCECGHJP = new Stack<T>();

	private Func<T> NJNNEHDPCGC;

	private Action<T> BODLHHKFKAN;

	private Action<T> PKFABJBBMBB;

	public Dictionary<T, bool> BDOIMJIIIEI = new Dictionary<T, bool>();

	public void BCBFIPBDBGO(T BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ != null)
		{
			PKFABJBBMBB?.Invoke(BPNAMLNEDMJ);
			JEKBCECGHJP.Push(BPNAMLNEDMJ);
			BDOIMJIIIEI.set_Item(BPNAMLNEDMJ, false);
		}
	}

	public OEKGBMGBGED(Func<T> NJNNEHDPCGC, Action<T> BODLHHKFKAN = null, Action<T> PKFABJBBMBB = null)
	{
		this.NJNNEHDPCGC = NJNNEHDPCGC;
		this.BODLHHKFKAN = BODLHHKFKAN;
		this.PKFABJBBMBB = PKFABJBBMBB;
	}

	public T FFIDBACBGBP()
	{
		T val;
		if (JEKBCECGHJP.Count > 0)
		{
			val = JEKBCECGHJP.Pop();
			BODLHHKFKAN?.Invoke(val);
		}
		else
		{
			val = NJNNEHDPCGC();
			BODLHHKFKAN?.Invoke(val);
		}
		BDOIMJIIIEI.set_Item(val, true);
		return val;
	}
}
