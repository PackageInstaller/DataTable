using CommonFrameWork;

public static class FLFBPBIGEGK
{
	public static string JHIGOKHAKBG(this GIMEHLNLOIK DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL.IGEOHDDMPBF == 0)
		{
			return DMLAAAJAFLL.EFAOABPGIJN.EFBNCCHMFCE;
		}
		FDLCONFKGAI dataById = LKPKEOCIFAI.LCAAOBEGCIJ.GetDataById(DMLAAAJAFLL.IGEOHDDMPBF);
		if (dataById == null)
		{
			return DMLAAAJAFLL.EFAOABPGIJN.EFBNCCHMFCE;
		}
		if (Singleton<AccountNetCmdHandler>.Instance.INKHHLBJPNH() == CKAPHICAFCE.Male)
		{
			return dataById.DDKBBJHLEMK.EFBNCCHMFCE;
		}
		return dataById.JDNNCFFEILB.EFBNCCHMFCE;
	}
}
