using System.IO;
using CommonFrameWork;
using LogEngine;
using StaticTable;

public class GGDLPHDOJLF : JCOLJOKIMOK
{
	private string OKEKBCHPKAL;

	private int HJAAICPGJMN = -1;

	private int MJFOPPMHDNG = -1;

	private bool GAGLFICEBDL;

	private bool MMAFPKPDHJL;

	private CDBNACFAIOK NJKOELJKOJL;

	private bool GEKOMDGIIAJ = true;

	private void BEKBCLNFBML()
	{
		GAGLFICEBDL = false;
		MMAFPKPDHJL = false;
		int res = ClientConfig.ResVersion.Res;
		string text = $"{FFHMEDHDOCG.BHGBKIDALJL()}{FFHMEDHDOCG.MKPLGHLIBOA}{res}";
		string bACMMHGFDBC = text + "/Version.txt";
		string path = Path.Combine(FFHMEDHDOCG.AFCJHBHEIOE(), FFHMEDHDOCG.MKPLGHLIBOA).TrimEnd('/');
		OKEKBCHPKAL = Path.Combine(path, "Version_CustomDownload.txt");
		HJAAICPGJMN = Singleton<ILGCDGNEIGJ>.Instance.JNPPBAGDHKA(OKEKBCHPKAL, bACMMHGFDBC);
		string bACMMHGFDBC2 = text + "/Version_Ex1.bin";
		OKEKBCHPKAL = Path.Combine(path, "Version_Ex1.bin");
		MJFOPPMHDNG = Singleton<ILGCDGNEIGJ>.Instance.JNPPBAGDHKA(OKEKBCHPKAL, bACMMHGFDBC2);
	}

	private void FMKOMPIHILK(object KLEKEKBHFIK, ADFCBOHJHDB ILCDDLDDHCM)
	{
		LoggerHelper.Info(" DownloadVersion Failed " + ILCDDLDDHCM.HLJNMHALGDL);
		if (ILCDDLDDHCM.ADKKCCMNPCJ == HJAAICPGJMN)
		{
			AHGECBGBPGK();
		}
		else if (ILCDDLDDHCM.ADKKCCMNPCJ == MJFOPPMHDNG)
		{
			GAMBMDHFMCG();
		}
	}

	private void GAMBMDHFMCG()
	{
		MMAFPKPDHJL = true;
	}

	public GGDLPHDOJLF(CDBNACFAIOK IIHMKDNGOAA, bool HOCFLLMOHIJ = true)
	{
		NJKOELJKOJL = IIHMKDNGOAA;
		GEKOMDGIIAJ = HOCFLLMOHIJ;
	}

	private void AKDKGKBFKDK()
	{
		Singleton<ILGCDGNEIGJ>.Instance.NNJJDFBCCEI -= NGEHDDFHPIM;
		Singleton<ILGCDGNEIGJ>.Instance.CNIJGMKKHJH -= FMKOMPIHILK;
	}

	private void EEHFGCGKNOF()
	{
		GAGLFICEBDL = true;
	}

	public override void EKELMLFAEFL()
	{
	}

	public override void GCOIBHGFMOC()
	{
		AKDKGKBFKDK();
	}

	public override void Start()
	{
		BBKAFKBNBFL();
		BEKBCLNFBML();
	}

	private void HGFDEGLCFPL(object BLBAOLKJKLI)
	{
		BEKBCLNFBML();
	}

	public override void FANBMNGPLKC()
	{
	}

	private void BBKAFKBNBFL()
	{
		Singleton<ILGCDGNEIGJ>.Instance.NNJJDFBCCEI += NGEHDDFHPIM;
		Singleton<ILGCDGNEIGJ>.Instance.CNIJGMKKHJH += FMKOMPIHILK;
	}

	private void AHGECBGBPGK()
	{
		if (!GEKOMDGIIAJ)
		{
			NJKOELJKOJL?.FLKHFKCODLD();
			return;
		}
		string languageStringContent = LanguageDataManager.Instance.GetLanguageStringContent(107L);
		MessageBox.ShowTopMessageBox(LanguageDataManager.Instance.GetLanguageStringContent(112L), languageStringContent, null, HGFDEGLCFPL, NEOEKKCDJBE);
	}

	private void NGEHDDFHPIM(object KLEKEKBHFIK, KKLHGHOHIFL ILCDDLDDHCM)
	{
		if (ILCDDLDDHCM.ADKKCCMNPCJ == HJAAICPGJMN)
		{
			EEHFGCGKNOF();
		}
		else if (ILCDDLDDHCM.ADKKCCMNPCJ == MJFOPPMHDNG)
		{
			GAMBMDHFMCG();
		}
	}

	public override bool EJDNGDNKGOK()
	{
		if (GAGLFICEBDL)
		{
			return MMAFPKPDHJL;
		}
		return false;
	}

	private void NEOEKKCDJBE(object BLBAOLKJKLI)
	{
		NJKOELJKOJL?.FLKHFKCODLD();
	}
}
