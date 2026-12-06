using System;
using System.Collections.Generic;

public sealed class HBFIIKAOBKH
{
	private int CDMNCIKAMDB = 100;

	private Queue<FPFDELFLLNI> OGGEIDIAMBD = new Queue<FPFDELFLLNI>();

	public int PLOJGEPEHHL => OGGEIDIAMBD.Count;

	public void NIJCKENBIHJ()
	{
		OGGEIDIAMBD.Clear();
	}

	public void GCKELGPBNCK(FPFDELFLLNI JABEBJILAHI)
	{
		if (OGGEIDIAMBD.Count >= CDMNCIKAMDB)
		{
			JABEBJILAHI = null;
			return;
		}
		JABEBJILAHI.GGMBBFPLMHH();
		OGGEIDIAMBD.Enqueue(JABEBJILAHI);
	}

	public T JCOAMEFCCJG<T>() where T : class, FPFDELFLLNI, new()
	{
		if (OGGEIDIAMBD.Count > 0)
		{
			return OGGEIDIAMBD.Dequeue() as T;
		}
		return new T();
	}

	public FPFDELFLLNI JCOAMEFCCJG(Type PAPJDGEPNMB)
	{
		if (OGGEIDIAMBD.Count > 0)
		{
			return OGGEIDIAMBD.Dequeue();
		}
		return Activator.CreateInstance(PAPJDGEPNMB) as FPFDELFLLNI;
	}

	public HBFIIKAOBKH(int ADMFKLMEHJJ)
	{
		CDMNCIKAMDB = ADMFKLMEHJJ;
	}
}
