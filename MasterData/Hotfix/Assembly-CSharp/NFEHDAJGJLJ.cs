using StaticTable;

public class NFEHDAJGJLJ : JCOLJOKIMOK
{
	private JAFMCNODKNP FFDMEFFLEDF;

	private CDBNACFAIOK NJKOELJKOJL;

	private bool GEKOMDGIIAJ = true;

	public override bool EJDNGDNKGOK()
	{
		return NJGKICPJIHN;
	}

	public override void FANBMNGPLKC()
	{
	}

	public NFEHDAJGJLJ(CDBNACFAIOK IIHMKDNGOAA, bool HOCFLLMOHIJ = true)
	{
		NJKOELJKOJL = IIHMKDNGOAA;
		GEKOMDGIIAJ = HOCFLLMOHIJ;
	}

	private void NEOEKKCDJBE(object BLBAOLKJKLI)
	{
		NJKOELJKOJL?.FLKHFKCODLD();
	}

	private void HGFDEGLCFPL(object BLBAOLKJKLI)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid calli metadata token*/;
	}

	public override void GCOIBHGFMOC()
	{
		if (FFDMEFFLEDF != null)
		{
			FFDMEFFLEDF.GCOIBHGFMOC();
		}
	}

	public override void Update()
	{
		if (FFDMEFFLEDF != null)
		{
			if (FFDMEFFLEDF.BEHJPHMPDJJ())
			{
				FFDMEFFLEDF.GCOIBHGFMOC();
				AHGECBGBPGK();
			}
			if (FFDMEFFLEDF.EJDNGDNKGOK())
			{
				GMCLLBHDDGA();
			}
		}
	}

	private void GMCLLBHDDGA()
	{
		if (NJKOELJKOJL is FIILMHHNJKP)
		{
			(NJKOELJKOJL as FIILMHHNJKP).BBHNAIEALAD = FFDMEFFLEDF.BBHNAIEALAD;
		}
		else if (NJKOELJKOJL is KGDDHPAALHE)
		{
			(NJKOELJKOJL as KGDDHPAALHE).BBHNAIEALAD = FFDMEFFLEDF.BBHNAIEALAD;
		}
		FFDMEFFLEDF.GCOIBHGFMOC();
		FFDMEFFLEDF = null;
		NJGKICPJIHN = true;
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

	public override void Start()
	{
		if (FFDMEFFLEDF == null)
		{
			FFDMEFFLEDF = new JAFMCNODKNP();
		}
		FFDMEFFLEDF.Start();
	}

	public override void EKELMLFAEFL()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid calli metadata token*/;
	}
}
