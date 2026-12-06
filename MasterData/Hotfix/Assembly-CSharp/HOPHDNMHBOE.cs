using System;
using UnityEngine;

public abstract class HOPHDNMHBOE<T> : global::IEHFMHJIOKH<T>
{
	private Action<global::HOPHDNMHBOE<T>> DALNIJFAHFB;

	public void KFEHMMKEJLO(Action<global::HOPHDNMHBOE<T>> JJKNCOLEFOO)
	{
		DALNIJFAHFB = JJKNCOLEFOO;
	}

	protected virtual void KGOPIKBEOAM()
	{
		DALNIJFAHFB?.Invoke(this);
	}

	protected override void IBFLLHDMMKE()
	{
		DALNIJFAHFB = null;
		base.IBFLLHDMMKE();
	}

	protected HOPHDNMHBOE(RectTransform IIHMKDNGOAA)
		: base(IIHMKDNGOAA)
	{
	}
}
