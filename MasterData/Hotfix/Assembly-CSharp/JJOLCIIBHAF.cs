using CommonFrameWork;

public static class JJOLCIIBHAF
{
	private static bool KJHAJLDLNFN(BLPPDLJEBHA OHOBGIGFMNL)
	{
		switch ((LFAOPANNJCI)OHOBGIGFMNL.IHCHOJFOAAJ)
		{
		case LFAOPANNJCI.NormalSystemOpen:
			return Singleton<AccountNetCmdHandler>.Instance.ICBDHEBJOFE();
		case LFAOPANNJCI.AmoTescoOpen:
			return AJKKMMHPADB.HHENLFHBAOA();
		case LFAOPANNJCI.AmoTescoClose:
			if (Singleton<KILCFJOMFKF>.Instance.CPFDFBDLDFF())
			{
				return Singleton<KILCFJOMFKF>.Instance.NNELCJOCLNN() <= LKPKEOCIFAI.POPKBLDKFOI.KDNPILBEJEG;
			}
			return false;
		case LFAOPANNJCI.FestivalBirthday:
			if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyWelcome))
			{
				return Singleton<ELCLECKEIGP>.Instance.COMPJAGKDKN;
			}
			return false;
		default:
			return false;
		}
	}

	public static bool HBFGNBDOMEE(out string FCMKJABEDAA)
	{
		LKPKEOCIFAI.KHKEDPLCHHE.ForcePreLoadAll();
		BLPPDLJEBHA bLPPDLJEBHA = null;
		long count = LKPKEOCIFAI.KHKEDPLCHHE.Count;
		for (int i = 0; i < count; i++)
		{
			BLPPDLJEBHA dataByIndex = LKPKEOCIFAI.KHKEDPLCHHE.GetDataByIndex(i);
			if ((bLPPDLJEBHA == null || bLPPDLJEBHA.OBGCPFEDHGN < dataByIndex.OBGCPFEDHGN) && KJHAJLDLNFN(dataByIndex))
			{
				bLPPDLJEBHA = dataByIndex;
			}
		}
		if (bLPPDLJEBHA != null)
		{
			FCMKJABEDAA = bLPPDLJEBHA.ABLMLBODJHA.EFBNCCHMFCE;
			return true;
		}
		FCMKJABEDAA = null;
		return false;
	}
}
