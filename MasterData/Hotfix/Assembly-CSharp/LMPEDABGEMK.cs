using CommonFrameWork;

public static class LMPEDABGEMK
{
	public static bool AMMPLFAJLPB
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public static bool KHBDPPNHLMH(string AJMIBANPAAJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		OLOPEGPBALI oLOPEGPBALI = Singleton<OLOPEGPBALI>.Instance;
		if (oLOPEGPBALI == null)
		{
			return false;
		}
		HGLGKEONNKK dKMPBDOFJNA = new HGLGKEONNKK
		{
			BJCJGFONDCH = AJMIBANPAAJ
		};
		return oLOPEGPBALI.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO) != 0;
	}

	public static bool CBAAJNBHAEL(string AJMIBANPAAJ)
	{
		AJMIBANPAAJ = ((AJMIBANPAAJ == null) ? string.Empty : AJMIBANPAAJ.Trim());
		if (!FDOLLMJIFDA.JOPPJJBJILA(AJMIBANPAAJ))
		{
			return false;
		}
		ICGIBJMKKJL.JDBICMFCDPD("[DarKovGm] client instruction intercepted: " + AJMIBANPAAJ);
		DGFCIHCNDKP(AJMIBANPAAJ, out var DKMPBDOFJNA);
		if (!string.IsNullOrEmpty(DKMPBDOFJNA))
		{
			PDOCNHDPILG.DLPJCGHFIBL(DKMPBDOFJNA);
		}
		return true;
	}

	public static bool DGFCIHCNDKP(string AJMIBANPAAJ, out string DKMPBDOFJNA, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		AJMIBANPAAJ = ((AJMIBANPAAJ == null) ? string.Empty : AJMIBANPAAJ.Trim());
		if (string.IsNullOrEmpty(AJMIBANPAAJ))
		{
			DKMPBDOFJNA = "GM命令不能为空！";
			return false;
		}
		if (FDOLLMJIFDA.JOPPJJBJILA(AJMIBANPAAJ))
		{
			if (!AMMPLFAJLPB)
			{
				DKMPBDOFJNA = "当前包型不支持GM命令";
				return false;
			}
			return FDOLLMJIFDA.IBFNLPOKECA(AJMIBANPAAJ, out DKMPBDOFJNA);
		}
		bool flag = Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is JDLIKLIDHNC;
		if (!(flag ? EFGJEDPMABF(AJMIBANPAAJ, JJKNCOLEFOO) : KHBDPPNHLMH(AJMIBANPAAJ, JJKNCOLEFOO)))
		{
			DKMPBDOFJNA = (flag ? "新暗区网络未连接，GM命令发送失败！" : "主服务器未连接，GM命令发送失败！");
			return false;
		}
		DKMPBDOFJNA = null;
		return true;
	}

	public static bool EFGJEDPMABF(string AJMIBANPAAJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		OLOPEGPBALI oLOPEGPBALI = Singleton<OLOPEGPBALI>.Instance;
		if (oLOPEGPBALI == null)
		{
			return false;
		}
		EGAONPKPNEH dKMPBDOFJNA = new EGAONPKPNEH
		{
			BJCJGFONDCH = AJMIBANPAAJ
		};
		return oLOPEGPBALI.KOBCNEKLFNO(dKMPBDOFJNA, JJKNCOLEFOO) != 0;
	}
}
