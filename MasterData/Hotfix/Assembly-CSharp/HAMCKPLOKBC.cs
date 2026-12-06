public static class HAMCKPLOKBC
{
	private const int EGIFPFIAFEH = 0;

	private const int PGMNNDHKINA = 1;

	private const int NOPAIFEEDJL = 2;

	public static bool LJOPGANNILO(JHLAFBDHAIA JJHIEGJDPCP, out ALMPEHALBOG CBJNHMPKKCN)
	{
		CBJNHMPKKCN = null;
		string empty = string.Empty;
		string empty2 = string.Empty;
		switch (JJHIEGJDPCP.NLCEOGLCJCH)
		{
		case 0:
		{
			JJBPLKFAJEL dataById3 = LKPKEOCIFAI.OHHKJNKPPLD.GetDataById(JJHIEGJDPCP.BJHIGAPDGBP);
			if (dataById3 != null)
			{
				empty = dataById3.LOFOELMBDBM?.EFBNCCHMFCE;
				empty2 = dataById3.BFMLOLHOLPC?.EFBNCCHMFCE;
				break;
			}
			return false;
		}
		case 1:
		{
			HEOKCNMKBJH dataById2 = LKPKEOCIFAI.JOADBBHMNJO.GetDataById(JJHIEGJDPCP.BJHIGAPDGBP);
			if (dataById2 != null)
			{
				empty = dataById2.NALBOGJHKLA?.EFBNCCHMFCE;
				empty2 = dataById2.CKDEHPPKOEB?.EFBNCCHMFCE;
				break;
			}
			return false;
		}
		case 2:
		{
			AHJIMGAIABH dataById = LKPKEOCIFAI.BJBDPEHLHCN.GetDataById(JJHIEGJDPCP.BJHIGAPDGBP);
			if (dataById != null)
			{
				empty = dataById.LOFOELMBDBM?.EFBNCCHMFCE;
				empty2 = dataById.JNKJGPLPKNN?.EFBNCCHMFCE;
				break;
			}
			return false;
		}
		default:
			return false;
		}
		CBJNHMPKKCN = new ALMPEHALBOG(JJHIEGJDPCP, empty, empty2);
		return true;
	}
}
