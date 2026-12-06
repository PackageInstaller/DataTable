using System.IO;
using CommonFrameWork;

public class BAKEAJEDBCN : EFFONEHGDLG
{
	private int PFMIPNCCCPN = -1;

	protected override bool CAOJHKDDDIB()
	{
		return ResUtils.FAGCAHAMJMP();
	}

	protected override void AGAPOKPAKLB(object KLEKEKBHFIK, ADFCBOHJHDB ILCDDLDDHCM)
	{
		if (PFMIPNCCCPN == ILCDDLDDHCM.ADKKCCMNPCJ)
		{
			HKOEOANHMCI = 0uL;
			EGBKEAOKEKP();
		}
	}

	protected override void PBJDKGBCKDB(object KLEKEKBHFIK, CMJHCBNFFAF ILCDDLDDHCM)
	{
		if (PFMIPNCCCPN == ILCDDLDDHCM.ADKKCCMNPCJ)
		{
			HKOEOANHMCI = ILCDDLDDHCM.EEMEEELJBMN;
			Singleton<ILGCDGNEIGJ>.Instance.DAFGLBMLMBJ(PFMIPNCCCPN);
			PFMIPNCCCPN = -1;
			EGBKEAOKEKP();
		}
	}

	private void EGBKEAOKEKP()
	{
		NJGKICPJIHN = true;
	}

	protected override void MMIDJPDOJFF()
	{
		string text = ClientConfig.BinaryVersion.Binary;
		if (text.Contains("_"))
		{
			text = text.Split('_')[0];
		}
		string text2 = "BT.zip";
		string bACMMHGFDBC = string.Concat(ClientConfig.RootResUrl + "/BinFile/" + text, "/", text2);
		string text3 = Path.Combine(ACMECEIEBJF(), text2);
		if (File.Exists(text3))
		{
			File.Delete(text3);
		}
		PFMIPNCCCPN = Singleton<ILGCDGNEIGJ>.Instance.JNPPBAGDHKA(text3, bACMMHGFDBC);
	}
}
