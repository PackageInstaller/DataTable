using System.Runtime.CompilerServices;
using CommonFrameWork;

public class DJOBLEFIAKB : JICNGKIMNMN
{
	private HNOMKLAOJLL LHBDICNDKPM;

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

	public bool GBJAKENCAAA()
	{
		if (LHBDICNDKPM != null)
		{
			return LHBDICNDKPM.EJDNGDNKGOK();
		}
		return false;
	}

	public override void FANBMNGPLKC()
	{
		base.FANBMNGPLKC();
		LHBDICNDKPM?.FANBMNGPLKC();
	}

	public override void ENGADFKMDHK()
	{
		LHBDICNDKPM?.FLKHFKCODLD();
		NJKOELJKOJL.ENGADFKMDHK();
	}

	public override long MPMLPIAHFLJ()
	{
		if (LHBDICNDKPM == null)
		{
			return 0L;
		}
		return LHBDICNDKPM.PBHJOKJHEIF();
	}

	public override void IDJNHAKHMFE()
	{
		LHBDICNDKPM?.FLKHFKCODLD();
		NJKOELJKOJL.FLKHFKCODLD();
		NJKOELJKOJL.EBKCLCBFKAL();
	}

	public override void Start()
	{
		base.Start();
		CCLNFHBHAFC = false;
		LHBDICNDKPM = new HNOMKLAOJLL(NJKOELJKOJL);
		LHBDICNDKPM.Start();
		(NJKOELJKOJL as FIILMHHNJKP).OMEDGANCCKM();
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDownLoadDialog, this);
	}

	public override void EKELMLFAEFL()
	{
		base.EKELMLFAEFL();
		LHBDICNDKPM?.EKELMLFAEFL();
	}

	public override bool EJDNGDNKGOK()
	{
		return GBJAKENCAAA();
	}

	public override float BGHKDKCMNKO()
	{
		return Singleton<ILGCDGNEIGJ>.Instance.BLNIDDBNDBF;
	}

	public override void GCOIBHGFMOC()
	{
		base.GCOIBHGFMOC();
		CCLNFHBHAFC = true;
		LHBDICNDKPM?.GCOIBHGFMOC();
	}

	public override long EKLEGKFHHJK()
	{
		if (LHBDICNDKPM == null)
		{
			return 0L;
		}
		return LHBDICNDKPM.EKLEGKFHHJK();
	}

	public override void Update()
	{
		base.Update();
		LHBDICNDKPM?.Update();
	}

	public DJOBLEFIAKB(ANMBJPNCFOB IIHMKDNGOAA)
	{
		NJKOELJKOJL = IIHMKDNGOAA;
	}
}
