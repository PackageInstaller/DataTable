using System;
using System.Collections.Generic;

public class ComScreenItemV2Decompose : ComScreenItemV2
{
	private List<PACDLCIAFCK> MHFAMHJOIEO;

	private List<PACDLCIAFCK> DABCNBANMPF;

	private List<BNGPNOOAIPO> DDBAJHNHHDC;

	public override void AKHPANHMLIF()
	{
		if (DDBAJHNHHDC.Count > 0)
		{
			SortId = DDBAJHNHHDC.get_Item(0).BJHIGAPDGBP;
			OIBPFMIJDFM(DDBAJHNHHDC.get_Item(0));
			base.AKHPANHMLIF();
		}
	}

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		base.ELJBEGGFCNM(JPFCMHEDDEJ);
		MHFAMHJOIEO = (List<PACDLCIAFCK>)JPFCMHEDDEJ;
		DABCNBANMPF = MHFAMHJOIEO;
		LGCNDICBEGJ();
	}

	public override object FNOOFEDENDP()
	{
		return DABCNBANMPF;
	}

	public ComScreenItemV2Decompose()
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

	public uint IFMCPHBPCIE()
	{
		return ((KGGOIFNGAFL)SortId) switch
		{
			KGGOIFNGAFL.Rank3 => 3u, 
			KGGOIFNGAFL.Rank4 => 4u, 
			KGGOIFNGAFL.Rank5 => 5u, 
			_ => 0u, 
		};
	}

	public override void MPCNKJNKGOL()
	{
		mBtn_TypeScreen.gameObject.SetActive(value: false);
		OCILDFPDHKJ.gameObject.SetActive(value: false);
		DDBAJHNHHDC = new List<BNGPNOOAIPO>();
		foreach (KGGOIFNGAFL value in Enum.GetValues(typeof(KGGOIFNGAFL)))
		{
			DDBAJHNHHDC.Add(new BNGPNOOAIPO
			{
				DDEIKODOIEO = value,
				MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC((int)value)
			});
		}
		SortId = DDBAJHNHHDC.get_Item(0).BJHIGAPDGBP;
	}

	public override void LGCNDICBEGJ()
	{
		base.LGCNDICBEGJ();
	}

	public override void AIKOOBOIANL()
	{
		base.AIKOOBOIANL();
		foreach (BNGPNOOAIPO item in DDBAJHNHHDC)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN((int)item.DDEIKODOIEO);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == (int)item.DDEIKODOIEO);
		}
	}
}
