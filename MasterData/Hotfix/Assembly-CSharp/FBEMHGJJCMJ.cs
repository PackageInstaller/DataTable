using System.Collections.Generic;
using System.IO;
using CommonFrameWork;

public class FBEMHGJJCMJ : EFFONEHGDLG
{
	private enum KBANNCIIIJK
	{
		Download,
		Collect,
		Finish
	}

	private int PFMIPNCCCPN = -1;

	private int MDFDDMOLEAG = -1;

	private LMEIIECFIIF IDOBPOOEANO;

	private string FNCPBHNJOGO;

	private string LKAOIMCJFBB;

	private KBANNCIIIJK AMDENPJBNDF;

	protected override void AGAPOKPAKLB(object KLEKEKBHFIK, ADFCBOHJHDB ILCDDLDDHCM)
	{
		base.AGAPOKPAKLB(KLEKEKBHFIK, ILCDDLDDHCM);
		if (PFMIPNCCCPN == ILCDDLDDHCM.ADKKCCMNPCJ)
		{
			GMCLLBHDDGA();
		}
		if (MDFDDMOLEAG == ILCDDLDDHCM.ADKKCCMNPCJ)
		{
			MDFDDMOLEAG = -1;
			GCDOGFJCLLJ();
		}
	}

	private void FENOJMGBPFE()
	{
		if (IDOBPOOEANO != null)
		{
			IDOBPOOEANO.FLKHFKCODLD();
		}
		IDOBPOOEANO = new LMEIIECFIIF();
		IDOBPOOEANO.LPGHBBNLIFA();
		IDOBPOOEANO.Start();
		AMDENPJBNDF = KBANNCIIIJK.Collect;
	}

	protected override bool CAOJHKDDDIB()
	{
		return ResUtils.OGPNCKGPGKO();
	}

	protected override void MMIDJPDOJFF()
	{
		PFMIPNCCCPN = -1;
		MDFDDMOLEAG = -1;
		string text = $"{FFHMEDHDOCG.BHGBKIDALJL()}{FFHMEDHDOCG.MKPLGHLIBOA}{ClientConfig.ResVersion.Res}";
		string text2 = "Version.txt";
		string bACMMHGFDBC = text + "/" + text2;
		string text3 = Path.Combine(FFHMEDHDOCG.AFCJHBHEIOE(), "Version_D.txt");
		PFMIPNCCCPN = Singleton<ILGCDGNEIGJ>.Instance.JNPPBAGDHKA(text3, bACMMHGFDBC);
		AMDENPJBNDF = KBANNCIIIJK.Download;
		FNCPBHNJOGO = text3;
		if (GFVersion.TryParse(GameSettingConfig.GetString("CacheResVersion"), out var result))
		{
			LKAOIMCJFBB = Path.Combine(FFHMEDHDOCG.AFCJHBHEIOE(), "Version_D1.txt");
			string bACMMHGFDBC2 = $"{text}/{result.Res}/{text2}";
			MDFDDMOLEAG = Singleton<ILGCDGNEIGJ>.Instance.JNPPBAGDHKA(LKAOIMCJFBB, bACMMHGFDBC2);
		}
	}

	private void HHPPJOKGOLA()
	{
		Queue<OBOJLHAINBO> queue = IDOBPOOEANO.DONEGLCKHFN();
		Queue<OBOJLHAINBO> queue2 = IDOBPOOEANO.BABDOFJJGGE();
		long num = 0L;
		foreach (OBOJLHAINBO item in queue)
		{
			num += item.EPFEHJOOPNG;
		}
		foreach (OBOJLHAINBO item2 in queue2)
		{
			num += item2.EPFEHJOOPNG;
		}
		HKOEOANHMCI = (ulong)num;
		AMDENPJBNDF = KBANNCIIIJK.Finish;
	}

	public override void Update()
	{
		if (AMDENPJBNDF == KBANNCIIIJK.Collect && IDOBPOOEANO != null && IDOBPOOEANO.EJDNGDNKGOK())
		{
			HHPPJOKGOLA();
			GMCLLBHDDGA();
		}
	}

	private void GMCLLBHDDGA()
	{
		NJGKICPJIHN = true;
		if (File.Exists(FNCPBHNJOGO))
		{
			File.Delete(FNCPBHNJOGO);
		}
		if (File.Exists(LKAOIMCJFBB))
		{
			File.Delete(LKAOIMCJFBB);
		}
		if (IDOBPOOEANO != null)
		{
			IDOBPOOEANO.GCOIBHGFMOC();
			IDOBPOOEANO = null;
		}
	}

	protected override void PBHBHIMOGBP(object KLEKEKBHFIK, KKLHGHOHIFL ILCDDLDDHCM)
	{
		base.PBHBHIMOGBP(KLEKEKBHFIK, ILCDDLDDHCM);
		if (PFMIPNCCCPN == ILCDDLDDHCM.ADKKCCMNPCJ)
		{
			PFMIPNCCCPN = -1;
			GCDOGFJCLLJ();
		}
		if (MDFDDMOLEAG == ILCDDLDDHCM.ADKKCCMNPCJ)
		{
			MDFDDMOLEAG = -1;
			GCDOGFJCLLJ();
		}
	}

	private void GCDOGFJCLLJ()
	{
		if (PFMIPNCCCPN == -1 && MDFDDMOLEAG == -1)
		{
			FENOJMGBPFE();
		}
	}
}
