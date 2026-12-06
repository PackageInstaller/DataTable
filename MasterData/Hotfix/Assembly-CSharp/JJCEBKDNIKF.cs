using CommonFrameWork;

public class JJCEBKDNIKF : JICNGKIMNMN
{
	private KHHEGAKJEFP LHBDICNDKPM;

	private ANMBJPNCFOB NJKOELJKOJL;

	public override float BGHKDKCMNKO()
	{
		return Singleton<ILGCDGNEIGJ>.Instance.BLNIDDBNDBF;
	}

	public override void EKELMLFAEFL()
	{
		base.EKELMLFAEFL();
		LHBDICNDKPM?.EKELMLFAEFL();
	}

	public bool GBJAKENCAAA()
	{
		if (LHBDICNDKPM != null)
		{
			return LHBDICNDKPM.EJDNGDNKGOK();
		}
		return false;
	}

	public override bool EJDNGDNKGOK()
	{
		return GBJAKENCAAA();
	}

	public override long MPMLPIAHFLJ()
	{
		if (LHBDICNDKPM == null)
		{
			return 0L;
		}
		return LHBDICNDKPM.PBHJOKJHEIF;
	}

	public override void Update()
	{
		base.Update();
		LHBDICNDKPM?.Update();
	}

	public override void FANBMNGPLKC()
	{
		base.FANBMNGPLKC();
		LHBDICNDKPM?.FANBMNGPLKC();
	}

	public override void GCOIBHGFMOC()
	{
		base.GCOIBHGFMOC();
		CCLNFHBHAFC = true;
		LHBDICNDKPM?.GCOIBHGFMOC();
	}

	public override void ENGADFKMDHK()
	{
		LHBDICNDKPM?.FLKHFKCODLD();
		NJKOELJKOJL.ENGADFKMDHK();
	}

	public JJCEBKDNIKF(ANMBJPNCFOB IIHMKDNGOAA)
	{
		NJKOELJKOJL = IIHMKDNGOAA;
	}

	public override long EKLEGKFHHJK()
	{
		if (LHBDICNDKPM == null)
		{
			return 0L;
		}
		return LHBDICNDKPM.MHJCBJMOKAC;
	}

	public override void Start()
	{
		base.Start();
		CCLNFHBHAFC = false;
		LHBDICNDKPM = new KHHEGAKJEFP(NJKOELJKOJL);
		LHBDICNDKPM.Start();
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDownLoadDialog, this);
	}

	public override void IDJNHAKHMFE()
	{
		LHBDICNDKPM?.FLKHFKCODLD();
		NJKOELJKOJL.FLKHFKCODLD();
		NJKOELJKOJL.EBKCLCBFKAL();
	}
}
