using CommonFrameWork;
using GF2.Message;

public class IKHDIICKHLD : global::GHFAAMMIEKH<BDMDKCGDKJN>
{
	public IKHDIICKHLD(MLGCBFDMNPA LBAGFFMFJLC)
		: base(LBAGFFMFJLC)
	{
	}

	protected override void HPEMFOAJBLD()
	{
		IBNMKMMAJFP dataById = LKPKEOCIFAI.PIOKPAOAMHC.GetDataById(FDGBMNHFJAL);
		DNJBEJGCEKM message = new DNJBEJGCEKM(101196u, dataById.GKIANJKOPNB.JNFINIOCLBP, dataById.GKIANJKOPNB.FPAJHBHOGNN);
		Singleton<MessageSystemEx>.Instance.SendMessage(message);
		KIKIGOOBEJP();
	}
}
