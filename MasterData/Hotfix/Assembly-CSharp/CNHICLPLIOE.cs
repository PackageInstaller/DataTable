using System;

public class CNHICLPLIOE<T> : HCIHKMHLCNI where T : new()
{
	public Action<T> EKCJKBOBMJC;

	public CNHICLPLIOE(Action<T> PPOHPBNCOJC)
	{
		EKCJKBOBMJC = PPOHPBNCOJC;
	}

	public object LGAKHOFBHKD()
	{
		return new global::BJFOHJBJDFL<T>(EKCJKBOBMJC);
	}
}
