using System;
using Google.Protobuf;

public class OBNJGJPHOBA<T> : FLEAJOOGLBG where T : IMessage
{
	private T ANNFJEKLBOB;

	private Action<T> PGNNJJGJLAH;

	public OBNJGJPHOBA(T DKMPBDOFJNA, Action<T> BKAAJALFCPE)
	{
		ANNFJEKLBOB = DKMPBDOFJNA;
		PGNNJJGJLAH = BKAAJALFCPE;
	}

	public void BCAPDAOGDPO()
	{
		PGNNJJGJLAH?.Invoke(ANNFJEKLBOB);
	}
}
