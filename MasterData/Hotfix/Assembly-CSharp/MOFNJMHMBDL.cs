using CommonFrameWork;

public static class MOFNJMHMBDL
{
	public enum FEOPNALCPEM
	{
		CanReceive,
		Incomplete,
		Received
	}

	public static FEOPNALCPEM LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP PAPJDGEPNMB, uint JIIPEPEMJPO)
	{
		bool flag = Singleton<JIOGEJPBIEP>.Instance.PJJEOBAKIAN(PAPJDGEPNMB, JIIPEPEMJPO);
		if (Singleton<JIOGEJPBIEP>.Instance.PFFEHNLGLAG(PAPJDGEPNMB, JIIPEPEMJPO))
		{
			return FEOPNALCPEM.Received;
		}
		if (flag)
		{
			return FEOPNALCPEM.CanReceive;
		}
		return FEOPNALCPEM.Incomplete;
	}
}
