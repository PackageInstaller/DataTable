using System.Collections.Generic;

public class FMPHKGBBPGG
{
	public string IELMFHBLJPM;

	public string HOFCDIINLMJ;

	public List<MNBPLMIIKNL> FDGBEOLCCOH = new List<MNBPLMIIKNL>();

	public int KLDBLKOODBI => FDGBEOLCCOH.Count;

	public MNBPLMIIKNL JBJILGPFMHJ(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= FDGBEOLCCOH.Count)
		{
			return null;
		}
		return FDGBEOLCCOH.get_Item(JFDBEBMJNEE);
	}

	public void LNILLCFJMOJ(MNBPLMIIKNL DMLAAAJAFLL)
	{
		FDGBEOLCCOH.Add(DMLAAAJAFLL);
	}
}
