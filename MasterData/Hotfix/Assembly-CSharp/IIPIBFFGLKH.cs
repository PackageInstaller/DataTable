using System;
using CommonFrameWork;

public class IIPIBFFGLKH : Singleton<IIPIBFFGLKH>
{
	public int OBABGIKACIM;

	public bool BABAMACGMOD;

	public int OCJJBDEFECM;

	public void HIEEPMPIBJD()
	{
		OBABGIKACIM = 0;
		BABAMACGMOD = false;
		OCJJBDEFECM = 0;
	}

	public void BCFPBHNMAOC()
	{
	}

	public string NFFHEBFHABD(int MKLGCENPBKL)
	{
		TimeSpan timeSpan = new TimeSpan(0, 0, MKLGCENPBKL);
		string result = "";
		if (timeSpan.Hours == 0 && timeSpan.Minutes > 0)
		{
			result = $"{timeSpan.Minutes:00}" + ":" + $"{timeSpan.Seconds:00}";
		}
		if (timeSpan.Hours == 0 && timeSpan.Minutes == 0)
		{
			result = "00:" + $"{timeSpan.Seconds:00}";
		}
		return result;
	}

	public void LPGHBBNLIFA()
	{
	}
}
