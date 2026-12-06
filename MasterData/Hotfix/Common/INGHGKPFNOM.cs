using System;
using System.Threading;

[AKKEFECJKHH]
internal class INGHGKPFNOM : MLFDMFHLKCJ
{
	private Semaphore EDFFFLBCGID = new Semaphore(0, 1);

	private Action<IABCJINPGJE> GFKBKBMMPCO;

	public virtual void LPGHBBNLIFA(Action<IABCJINPGJE> EKKHGACDHMG)
	{
		GFKBKBMMPCO = EKKHGACDHMG;
	}

	public void DGFCIHCNDKP(IABCJINPGJE HBDENOOILBE)
	{
		GFKBKBMMPCO?.Invoke(HBDENOOILBE);
		GFKBKBMMPCO = null;
		EDFFFLBCGID.Release();
	}

	public void HOHNDBJMNGB()
	{
		EDFFFLBCGID.Release();
	}

	public void KOKDAPHLDLA()
	{
		EDFFFLBCGID.WaitOne();
	}
}
