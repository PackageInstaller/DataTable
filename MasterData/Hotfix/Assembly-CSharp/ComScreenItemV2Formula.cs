using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class ComScreenItemV2Formula : ComScreenItemV2
{
	private List<FHFPPGNFNOP.FONAHEOKDGL> FCBFKKHIAJC;

	private List<FHFPPGNFNOP.FONAHEOKDGL> OHHLNEPBBLL;

	private List<PFEDOOAAJJC> EAJDOLBDEIG;

	public override void MPCNKJNKGOL()
	{
		mBtn_TypeScreen.gameObject.SetActive(value: false);
		OCILDFPDHKJ.gameObject.SetActive(value: false);
		EAJDOLBDEIG = new List<PFEDOOAAJJC>();
		EAJDOLBDEIG.Add(new PFEDOOAAJJC
		{
			DDEIKODOIEO = 0u,
			MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(903144)
		});
		for (int i = 0; i < LKPKEOCIFAI.ENDHFHJCKOB.Count; i++)
		{
			KCDPLCECJLL dataByIndex = LKPKEOCIFAI.ENDHFHJCKOB.GetDataByIndex(i);
			bool flag = false;
			foreach (PFEDOOAAJJC item in EAJDOLBDEIG)
			{
				if (item.DDEIKODOIEO == dataByIndex.GIFEJAGKPIB)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				EAJDOLBDEIG.Add(new PFEDOOAAJJC
				{
					DDEIKODOIEO = dataByIndex.GIFEJAGKPIB,
					MOLMKCBPIAH = dataByIndex.HBACKMCGNDL.EFBNCCHMFCE
				});
			}
		}
		SortId = EAJDOLBDEIG.get_Item(0).BJHIGAPDGBP;
	}

	public override object FNOOFEDENDP()
	{
		return OHHLNEPBBLL;
	}

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		base.ELJBEGGFCNM(JPFCMHEDDEJ);
		FCBFKKHIAJC = (List<FHFPPGNFNOP.FONAHEOKDGL>)JPFCMHEDDEJ;
		OHHLNEPBBLL = FCBFKKHIAJC;
	}

	public override void AIKOOBOIANL()
	{
		base.AIKOOBOIANL();
		foreach (PFEDOOAAJJC item in EAJDOLBDEIG)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN((int)item.DDEIKODOIEO);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == (int)item.DDEIKODOIEO);
		}
	}

	public override void AKHPANHMLIF()
	{
		if (EAJDOLBDEIG.Count > 0)
		{
			SortId = 0;
			OIBPFMIJDFM(EAJDOLBDEIG.get_Item(0));
			base.AKHPANHMLIF();
		}
	}

	public ComScreenItemV2Formula()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (double)/*Error near IL_0003: Stack underflow*/;
		if ((int)/*Error near IL_0006: Stack underflow*/ < 8)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public override void LGCNDICBEGJ()
	{
		base.LGCNDICBEGJ();
		OHHLNEPBBLL = FCBFKKHIAJC.FindAll((FHFPPGNFNOP.FONAHEOKDGL MDLJCPCEJCM) => MDLJCPCEJCM.MDOEPDEILIN.GIFEJAGKPIB == SortId || SortId == 0);
	}

	[CompilerGenerated]
	private bool IBMGCLDALCE(FHFPPGNFNOP.FONAHEOKDGL MDLJCPCEJCM)
	{
		if (MDLJCPCEJCM.MDOEPDEILIN.GIFEJAGKPIB != SortId)
		{
			return SortId == 0;
		}
		return true;
	}
}
