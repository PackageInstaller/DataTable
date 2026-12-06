using CommonFrameWork;

public class ELGHPJBKAHK : BGFFHGHANBG
{
	public LGKMAACCKOO LDDHHGFEBBI => LGKMAACCKOO.LobbyCommanderClothes;

	public void BKDPAKFIPOM()
	{
		if (!HOMJKCMHFCE.LCKCNCHCODK(0u, HOMJKCMHFCE.AMIMOHLAOML.LobbyCommanderClothes))
		{
			return;
		}
		LKPKEOCIFAI.MINKPNHIEAA.ForcePreLoadAll();
		foreach (AFLDDPJFLJD item in LKPKEOCIFAI.MINKPNHIEAA.GetList())
		{
			Singleton<NHMFHBPOCJF>.Instance.BKDPAKFIPOM((uint)LDDHHGFEBBI, item.CICBJAGANKJ);
		}
		Singleton<NHMFHBPOCJF>.Instance.HIIALLINILM();
		Singleton<EDKIFPKEJCF>.Instance.NIHOFCBKNGI("Main/OutfitCollectionNew");
	}

	public ELGHPJBKAHK()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public int CJNNEMJJOFE()
	{
		if (!HOMJKCMHFCE.LCKCNCHCODK(0u, HOMJKCMHFCE.AMIMOHLAOML.LobbyCommanderClothes))
		{
			return 0;
		}
		int num = 0;
		LKPKEOCIFAI.MINKPNHIEAA.ForcePreLoadAll();
		foreach (AFLDDPJFLJD item in LKPKEOCIFAI.MINKPNHIEAA.GetList())
		{
			if (!item.KOFHBELEBAE && HOMJKCMHFCE.LCKCNCHCODK(item.NFNNCOGKONI, HOMJKCMHFCE.AMIMOHLAOML.LobbyCommanderClothesId) && Singleton<NHMFHBPOCJF>.Instance.IEMBEHPHOOG((uint)LDDHHGFEBBI, item.CICBJAGANKJ))
			{
				num++;
			}
		}
		return num;
	}

	public void BKDPAKFIPOM(uint BCIMOPDJDME)
	{
		if (BCIMOPDJDME == 503)
		{
			Singleton<NHMFHBPOCJF>.Instance.HIIALLINILM();
			Singleton<EDKIFPKEJCF>.Instance.NIHOFCBKNGI("Main/OutfitCollectionNew");
			BKDPAKFIPOM();
		}
	}

	public bool AMHBNNOJAAP()
	{
		if (!HOMJKCMHFCE.LCKCNCHCODK(0u, HOMJKCMHFCE.AMIMOHLAOML.LobbyCommanderClothes))
		{
			return false;
		}
		if (Singleton<NHMFHBPOCJF>.Instance.HOOOGGNFOKM())
		{
			return true;
		}
		LKPKEOCIFAI.MINKPNHIEAA.ForcePreLoadAll();
		foreach (AFLDDPJFLJD item in LKPKEOCIFAI.MINKPNHIEAA.GetList())
		{
			if (!item.KOFHBELEBAE && HOMJKCMHFCE.LCKCNCHCODK(item.NFNNCOGKONI, HOMJKCMHFCE.AMIMOHLAOML.LobbyCommanderClothesId) && Singleton<NHMFHBPOCJF>.Instance.KKPMDNNJIFE((uint)LDDHHGFEBBI, item.CICBJAGANKJ))
			{
				return true;
			}
		}
		return false;
	}

	public bool AMHBNNOJAAP(uint BCIMOPDJDME)
	{
		if (BCIMOPDJDME == 503)
		{
			return AMHBNNOJAAP();
		}
		return false;
	}
}
