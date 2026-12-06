using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class ComScreenItemV2Souvenir : ComScreenItemV2
{
	private int EINAHBABDDE;

	private List<OIJFLKHENML> MOGOADEGKJF;

	private List<OIJFLKHENML> NMKIBPJBFKB;

	private List<MDPFDEGJHBC> JFLAAMHCPNE;

	public int DCPIPPLDOFG
	{
		get
		{
			return EINAHBABDDE;
		}
		set
		{
			EINAHBABDDE = value;
		}
	}

	public override void LGCNDICBEGJ()
	{
		base.LGCNDICBEGJ();
		NMKIBPJBFKB.Sort((OIJFLKHENML HPHMMJPIBKN, OIJFLKHENML DGPIJONEEHK) =>
		{
			BIKLLKBILDH sortId = (BIKLLKBILDH)SortId;
			if (sortId == BIKLLKBILDH.Rank)
			{
				return DGPIJONEEHK.LLHOLOLDGHL.CompareTo(DGPIJONEEHK.LLHOLOLDGHL);
			}
			throw new ArgumentOutOfRangeException();
		});
	}

	public override void AKHPANHMLIF()
	{
		OIBPFMIJDFM(JFLAAMHCPNE.get_Item(0));
		base.AKHPANHMLIF();
	}

	public ComScreenItemV2Souvenir()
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

	public override void LBBJGGFKIDJ()
	{
		base.LBBJGGFKIDJ();
	}

	public override void AIKOOBOIANL()
	{
		base.AIKOOBOIANL();
		foreach (MDPFDEGJHBC item in JFLAAMHCPNE)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN((int)item.BIKLLKBILDH);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == (int)item.BIKLLKBILDH);
		}
	}

	public override object FNOOFEDENDP()
	{
		return NMKIBPJBFKB;
	}

	public override void HJGEEPHJFBJ()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0003: Stack underflow*/ % /*Error near IL_0003: Stack underflow*/< 8)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private int DDDPLNHENDJ(OIJFLKHENML HPHMMJPIBKN, OIJFLKHENML DGPIJONEEHK)
	{
		BIKLLKBILDH sortId = (BIKLLKBILDH)SortId;
		if (sortId == BIKLLKBILDH.Rank)
		{
			return DGPIJONEEHK.LLHOLOLDGHL.CompareTo(DGPIJONEEHK.LLHOLOLDGHL);
		}
		throw new ArgumentOutOfRangeException();
	}

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		base.ELJBEGGFCNM(JPFCMHEDDEJ);
		MOGOADEGKJF = (List<OIJFLKHENML>)JPFCMHEDDEJ;
		MOGOADEGKJF.Sort((OIJFLKHENML dataA, OIJFLKHENML dataB) => dataB.LLHOLOLDGHL.CompareTo(dataA.LLHOLOLDGHL));
		NMKIBPJBFKB = MOGOADEGKJF;
	}

	public override void FHOBNHJEANN()
	{
		NMKIBPJBFKB.Reverse();
		base.FHOBNHJEANN();
	}

	public override void MPCNKJNKGOL()
	{
		mBtn_TypeScreen.gameObject.SetActive(value: false);
		JFLAAMHCPNE = new List<MDPFDEGJHBC>();
		foreach (BIKLLKBILDH value in Enum.GetValues(typeof(BIKLLKBILDH)))
		{
			JFLAAMHCPNE.Add(new MDPFDEGJHBC
			{
				BIKLLKBILDH = value,
				MOLMKCBPIAH = LKPKEOCIFAI.FJHELPGOLFH((int)value).EIMFKKINHMG.EFBNCCHMFCE
			});
		}
		SortId = JFLAAMHCPNE.get_Item(0).BJHIGAPDGBP;
	}
}
