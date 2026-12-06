using CommonFrameWork;
using GF2.Message;

public class KDIGPPGIGGG : Singleton<KDIGPPGIGGG>
{
	public bool LJFAKILHIGN;

	public void DHANMJGGAFN()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(35012u, DBALFBBCPMC);
	}

	public void LPGHBBNLIFA()
	{
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/Recreationdeck", MDFOKIIBOHL);
		Singleton<MessageSystemEx>.Instance.AddListener(35012u, DBALFBBCPMC);
	}

	public int MDFOKIIBOHL(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		int num = 0;
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Recreationdeck))
		{
			return 0;
		}
		if (Singleton<CBKFICBBIIB>.Instance.BEBJNAPLKGO())
		{
			num++;
		}
		if (Singleton<MAIACLPCDLN>.Instance.GGLIODGANBO())
		{
			num++;
		}
		if (Singleton<OCOKBDONLOK>.Instance.NJDMPAIDLJC())
		{
			num++;
		}
		return num;
	}

	private void DBALFBBCPMC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LJFAKILHIGN = false;
	}
}
