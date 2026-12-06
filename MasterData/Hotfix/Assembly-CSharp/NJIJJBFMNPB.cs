using System.IO;
using CommonFrameWork;

public class NJIJJBFMNPB : EFFONEHGDLG
{
	private enum JGBGIADPKOC
	{
		Start,
		Finish,
		Error
	}

	private int KIEKDBPGFMD;

	private int CNOGILFCHDJ;

	private JGBGIADPKOC LIIMAGKAOMM;

	private JGBGIADPKOC GPGGECALCBH;

	private ulong PFJMNCAHACO;

	private ulong KGIKAJOKFAK;

	protected override void PBJDKGBCKDB(object KLEKEKBHFIK, CMJHCBNFFAF ILCDDLDDHCM)
	{
		if (KIEKDBPGFMD == ILCDDLDDHCM.ADKKCCMNPCJ)
		{
			KGIKAJOKFAK = ILCDDLDDHCM.EEMEEELJBMN;
			LIIMAGKAOMM = JGBGIADPKOC.Finish;
			Singleton<ILGCDGNEIGJ>.Instance.DAFGLBMLMBJ(KIEKDBPGFMD);
			KIEKDBPGFMD = -1;
			EGBKEAOKEKP();
		}
		if (CNOGILFCHDJ == ILCDDLDDHCM.ADKKCCMNPCJ)
		{
			PFJMNCAHACO = ILCDDLDDHCM.EEMEEELJBMN;
			GPGGECALCBH = JGBGIADPKOC.Finish;
			Singleton<ILGCDGNEIGJ>.Instance.DAFGLBMLMBJ(CNOGILFCHDJ);
			CNOGILFCHDJ = -1;
			EGBKEAOKEKP();
		}
	}

	private void EGBKEAOKEKP()
	{
		if (LIIMAGKAOMM != JGBGIADPKOC.Start && GPGGECALCBH != JGBGIADPKOC.Start)
		{
			HKOEOANHMCI = PFJMNCAHACO + KGIKAJOKFAK;
			NJGKICPJIHN = true;
		}
	}

	protected override void MMIDJPDOJFF()
	{
		string text = ClientConfig.ResVersion.Code.ToString();
		string text2 = FFHMEDHDOCG.LEMACKALFEK() + FFHMEDHDOCG.EGOJKKECPAL + text;
		string text3 = "Codes.zip";
		string text4 = CIFOAHCMNPI.GPPADECFEFH("LuaScripts") + ".zip";
		string bACMMHGFDBC = text2 + "/" + text3;
		string bACMMHGFDBC2 = text2 + "/" + text4;
		string path = ACMECEIEBJF();
		string text5 = Path.Combine(path, text3);
		if (File.Exists(text5))
		{
			File.Delete(text5);
		}
		string text6 = Path.Combine(path, text4);
		if (File.Exists(text6))
		{
			File.Delete(text6);
		}
		KIEKDBPGFMD = Singleton<ILGCDGNEIGJ>.Instance.JNPPBAGDHKA(text5, bACMMHGFDBC);
		CNOGILFCHDJ = Singleton<ILGCDGNEIGJ>.Instance.JNPPBAGDHKA(text6, bACMMHGFDBC2);
		GPGGECALCBH = JGBGIADPKOC.Start;
		LIIMAGKAOMM = JGBGIADPKOC.Start;
	}

	protected override bool CAOJHKDDDIB()
	{
		return ResUtils.BIJMABGGMLO();
	}

	protected override void AGAPOKPAKLB(object KLEKEKBHFIK, ADFCBOHJHDB ILCDDLDDHCM)
	{
		if (KIEKDBPGFMD == ILCDDLDDHCM.ADKKCCMNPCJ)
		{
			LIIMAGKAOMM = JGBGIADPKOC.Error;
			EGBKEAOKEKP();
		}
		if (CNOGILFCHDJ == ILCDDLDDHCM.ADKKCCMNPCJ)
		{
			GPGGECALCBH = JGBGIADPKOC.Error;
			EGBKEAOKEKP();
		}
	}
}
