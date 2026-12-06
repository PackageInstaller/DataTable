using System.Runtime.CompilerServices;
using CommonFrameWork;

public class AIPCHHJIKJA : JICNGKIMNMN
{
	private HNOMKLAOJLL LBABCICLJDC;

	private KHHEGAKJEFP LHBDICNDKPM;

	private ANMBJPNCFOB NJKOELJKOJL;

	[CompilerGenerated]
	private bool HLDDJFKJDGO__BackingField;

	public new bool CCLNFHBHAFC
	{
		[CompilerGenerated]
		get
		{
			return HLDDJFKJDGO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HLDDJFKJDGO__BackingField = value;
		}
	}

	public override long MPMLPIAHFLJ()
	{
		if (LBABCICLJDC == null || LHBDICNDKPM == null)
		{
			return 0L;
		}
		return LBABCICLJDC.PBHJOKJHEIF() + LHBDICNDKPM.PBHJOKJHEIF;
	}

	public override void GCOIBHGFMOC()
	{
		base.GCOIBHGFMOC();
		CCLNFHBHAFC = true;
		LBABCICLJDC?.GCOIBHGFMOC();
		LHBDICNDKPM?.GCOIBHGFMOC();
	}

	public override void IDJNHAKHMFE()
	{
		if (LBABCICLJDC != null && !LBABCICLJDC.EJDNGDNKGOK())
		{
			LBABCICLJDC?.FLKHFKCODLD();
		}
		else if (LHBDICNDKPM != null && !LHBDICNDKPM.EJDNGDNKGOK())
		{
			LHBDICNDKPM?.FLKHFKCODLD();
		}
		NJKOELJKOJL.FLKHFKCODLD();
		NJKOELJKOJL.EBKCLCBFKAL();
	}

	public override void ENGADFKMDHK()
	{
		if (LBABCICLJDC != null && !LBABCICLJDC.EJDNGDNKGOK())
		{
			LBABCICLJDC?.FLKHFKCODLD();
		}
		else if (LHBDICNDKPM != null && !LHBDICNDKPM.EJDNGDNKGOK())
		{
			LHBDICNDKPM?.FLKHFKCODLD();
		}
		NJKOELJKOJL.ENGADFKMDHK();
	}

	public override void EKELMLFAEFL()
	{
		base.EKELMLFAEFL();
		if (LBABCICLJDC != null && !LBABCICLJDC.EJDNGDNKGOK())
		{
			LBABCICLJDC.EKELMLFAEFL();
		}
		else if (LHBDICNDKPM != null && !LHBDICNDKPM.EJDNGDNKGOK())
		{
			LHBDICNDKPM.EKELMLFAEFL();
		}
	}

	public override float BGHKDKCMNKO()
	{
		return Singleton<ILGCDGNEIGJ>.Instance.BLNIDDBNDBF;
	}

	public override bool EJDNGDNKGOK()
	{
		return GBJAKENCAAA();
	}

	public override void FANBMNGPLKC()
	{
		base.FANBMNGPLKC();
		if (LBABCICLJDC != null && !LBABCICLJDC.EJDNGDNKGOK())
		{
			LBABCICLJDC.FANBMNGPLKC();
		}
		else if (LHBDICNDKPM != null && !LHBDICNDKPM.EJDNGDNKGOK())
		{
			LHBDICNDKPM.FANBMNGPLKC();
		}
	}

	public override long EKLEGKFHHJK()
	{
		if (LBABCICLJDC == null || LHBDICNDKPM == null)
		{
			return 0L;
		}
		return LBABCICLJDC.EKLEGKFHHJK() + LHBDICNDKPM.MHJCBJMOKAC;
	}

	public AIPCHHJIKJA(ANMBJPNCFOB IIHMKDNGOAA)
	{
		NJKOELJKOJL = IIHMKDNGOAA;
	}

	public override void Start()
	{
		base.Start();
		CCLNFHBHAFC = false;
		LBABCICLJDC = new HNOMKLAOJLL(NJKOELJKOJL);
		LBABCICLJDC.Start();
		ResUtils.LDFLAPFAGKJ((NJKOELJKOJL as KGDDHPAALHE).BBHNAIEALAD, ResUtils.KMEPOBHIEGG.Downloading);
		LHBDICNDKPM = new KHHEGAKJEFP(NJKOELJKOJL);
		LHBDICNDKPM.Start();
		LHBDICNDKPM.PHGNFJJBOFH();
		LHBDICNDKPM.FANBMNGPLKC();
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDownLoadDialog, this);
	}

	public bool GBJAKENCAAA()
	{
		if (LBABCICLJDC != null && LHBDICNDKPM != null)
		{
			if (LBABCICLJDC.EJDNGDNKGOK())
			{
				return LHBDICNDKPM.EJDNGDNKGOK();
			}
			return false;
		}
		return false;
	}

	public override void Update()
	{
		base.Update();
		if (LBABCICLJDC != null && !LBABCICLJDC.EJDNGDNKGOK())
		{
			LBABCICLJDC.Update();
			if (LBABCICLJDC.EJDNGDNKGOK())
			{
				ResUtils.LDFLAPFAGKJ((NJKOELJKOJL as KGDDHPAALHE).BBHNAIEALAD, ResUtils.KMEPOBHIEGG.Finish);
				LHBDICNDKPM?.EKELMLFAEFL();
			}
		}
		LHBDICNDKPM?.Update();
	}
}
