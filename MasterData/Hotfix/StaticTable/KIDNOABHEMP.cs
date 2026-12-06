using System;
using System.Threading;

internal static class KIDNOABHEMP
{
	private static byte[] BALOEJAFIKN = new byte[0];

	private static Semaphore LOFKDAIOHKJ = new Semaphore(1, 1);

	public static void HLEAPPGNLJL()
	{
		LOFKDAIOHKJ.Release();
	}

	public static byte[] GIMLDILFAEN(int MICLJJNHJEA)
	{
		LOFKDAIOHKJ.WaitOne();
		if (BALOEJAFIKN.Length < MICLJJNHJEA)
		{
			BALOEJAFIKN = new byte[MICLJJNHJEA];
		}
		Array.Clear(BALOEJAFIKN, 0, BALOEJAFIKN.Length);
		return BALOEJAFIKN;
	}
}
