using System.Collections.Generic;

public class HNOMKLAOJLL : JCOLJOKIMOK
{
	private DJIPPEDBKPN FNJAOKHGLBB;

	private ANMBJPNCFOB NJKOELJKOJL;

	public override void EKELMLFAEFL()
	{
		base.EKELMLFAEFL();
		if (FNJAOKHGLBB != null)
		{
			FNJAOKHGLBB.EKELMLFAEFL();
		}
	}

	public override void Update()
	{
		base.Update();
		if (!LCDCJGGPKIN && FNJAOKHGLBB != null)
		{
			FNJAOKHGLBB.Update();
			if (FNJAOKHGLBB.EJDNGDNKGOK())
			{
				NJGKICPJIHN = true;
			}
			else if (FNJAOKHGLBB.PMJDMEGEPDK())
			{
				NJKOELJKOJL?.FLKHFKCODLD();
			}
		}
	}

	public override void GCOIBHGFMOC()
	{
		base.GCOIBHGFMOC();
		if (FNJAOKHGLBB != null)
		{
			FNJAOKHGLBB.GCOIBHGFMOC();
		}
	}

	public long PBHJOKJHEIF()
	{
		if (FNJAOKHGLBB != null)
		{
			return FNJAOKHGLBB.PBHJOKJHEIF;
		}
		return 0L;
	}

	public HNOMKLAOJLL(ANMBJPNCFOB IIHMKDNGOAA)
	{
		NJKOELJKOJL = IIHMKDNGOAA;
	}

	public override void FANBMNGPLKC()
	{
		base.FANBMNGPLKC();
		if (FNJAOKHGLBB != null)
		{
			FNJAOKHGLBB.FANBMNGPLKC();
		}
	}

	public override void Start()
	{
		base.Start();
		if (NJKOELJKOJL is KGDDHPAALHE)
		{
			List<OBOJLHAINBO> bCPEIMDHLLO = new List<OBOJLHAINBO>((NJKOELJKOJL as KGDDHPAALHE).APHNLJJLBHN);
			FNJAOKHGLBB = new DJIPPEDBKPN();
			FNJAOKHGLBB.Start(bCPEIMDHLLO);
		}
		else
		{
			List<OBOJLHAINBO> bCPEIMDHLLO2 = new List<OBOJLHAINBO>(NJKOELJKOJL.KMHMLNKJACO);
			FNJAOKHGLBB = new DJIPPEDBKPN();
			FNJAOKHGLBB.Start(bCPEIMDHLLO2);
		}
	}

	public long EKLEGKFHHJK()
	{
		if (FNJAOKHGLBB != null)
		{
			return FNJAOKHGLBB.MHJCBJMOKAC;
		}
		return 0L;
	}
}
