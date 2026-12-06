public static class JKMBECCFDJK
{
	public enum EDADDPEFNPC
	{
		NoLock,
		Cover,
		Invisible,
		CoverAndEffect,
		ShowEffect,
		ActivatedCover,
		OnlyOrnament,
		UnlockCover
	}

	public static PFKKGPEDNLA CJJJCBGEKEF(KOALNCOOKKG DMLAAAJAFLL)
	{
		return ((EDADDPEFNPC)DMLAAAJAFLL.OEGPPIBHOMI.HBAPDNOAEOI) switch
		{
			EDADDPEFNPC.NoLock => (PFKKGPEDNLA)new EFIBDAMDOMA(DMLAAAJAFLL), 
			EDADDPEFNPC.Cover => new CDIIPFDMICM(DMLAAAJAFLL), 
			EDADDPEFNPC.Invisible => new LBGDCPLHBHM(DMLAAAJAFLL), 
			EDADDPEFNPC.CoverAndEffect => new CDBCOHAPHGN(DMLAAAJAFLL), 
			EDADDPEFNPC.ShowEffect => new JOKKDMPEIPJ(DMLAAAJAFLL), 
			EDADDPEFNPC.ActivatedCover => new MLLMGBIJJAO(DMLAAAJAFLL), 
			EDADDPEFNPC.OnlyOrnament => new LPOJMHDEPPB(DMLAAAJAFLL), 
			EDADDPEFNPC.UnlockCover => new EEMAKNILKMD(DMLAAAJAFLL), 
			_ => new EFIBDAMDOMA(DMLAAAJAFLL), 
		};
	}

	public static bool CDHEEBAMEAN(EDADDPEFNPC LADNIKGINBO)
	{
		return LADNIKGINBO switch
		{
			EDADDPEFNPC.NoLock => false, 
			EDADDPEFNPC.Cover => true, 
			EDADDPEFNPC.Invisible => false, 
			EDADDPEFNPC.CoverAndEffect => true, 
			EDADDPEFNPC.ShowEffect => false, 
			EDADDPEFNPC.ActivatedCover => true, 
			EDADDPEFNPC.OnlyOrnament => false, 
			EDADDPEFNPC.UnlockCover => true, 
			_ => false, 
		};
	}

	public static bool CDHEEBAMEAN(uint LADNIKGINBO)
	{
		return CDHEEBAMEAN((EDADDPEFNPC)LADNIKGINBO);
	}
}
