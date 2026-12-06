using System;
using System.Collections.Generic;
using UnityEngine;

public class ComScreenItemV2KittyGuest : ComScreenItemV2
{
	private List<uint> EFCHNEHIJIB;

	private List<uint> OAMKBINBGHG;

	private List<NEPLDPACFOE> MLOADDGPCLI;

	public override void AKHPANHMLIF()
	{
		SortId = 0;
		OIBPFMIJDFM(MLOADDGPCLI.get_Item(0));
		base.AKHPANHMLIF();
	}

	public override void MPCNKJNKGOL()
	{
		OCILDFPDHKJ.gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
		MLOADDGPCLI = new List<NEPLDPACFOE>();
		foreach (LMAIIFAKIDH.MIPDBMGAGNP value in Enum.GetValues(typeof(LMAIIFAKIDH.MIPDBMGAGNP)))
		{
			MLOADDGPCLI.Add(new NEPLDPACFOE
			{
				NKBLCPIBLNA = value,
				MOLMKCBPIAH = JIJPKODOOEP.LOLKLHFDEBE(value)
			});
		}
		SortId = MLOADDGPCLI.get_Item(0).BJHIGAPDGBP;
	}

	public override void KHFJBPIMFIN()
	{
		ComScreenItemState = NNGNPFEBGIL.Sort;
		GFMEDFCPMEL();
		KKKNKOEODOO();
	}

	public override void LGCNDICBEGJ()
	{
		base.LGCNDICBEGJ();
		IEHIOEDNFAH();
	}

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		base.ELJBEGGFCNM(JPFCMHEDDEJ);
		EFCHNEHIJIB = (List<uint>)JPFCMHEDDEJ;
		IEHIOEDNFAH();
	}

	private void IEHIOEDNFAH()
	{
		LMAIIFAKIDH.MIPDBMGAGNP sortId = (LMAIIFAKIDH.MIPDBMGAGNP)SortId;
		if (OAMKBINBGHG == null)
		{
			OAMKBINBGHG = new List<uint>();
		}
		OAMKBINBGHG.Clear();
		for (int i = 0; i < EFCHNEHIJIB.Count; i++)
		{
			FNMBMMLEPIP dataById = LKPKEOCIFAI.IBOCFMLNHCO.GetDataById(EFCHNEHIJIB.get_Item(i));
			if (sortId == LMAIIFAKIDH.MIPDBMGAGNP.None || sortId == (LMAIIFAKIDH.MIPDBMGAGNP)dataById.LPJIPKBBGEL)
			{
				OAMKBINBGHG.Add(EFCHNEHIJIB.get_Item(i));
			}
		}
		OAMKBINBGHG.Sort((uint dataA, uint dataB) => dataA.CompareTo(dataB));
	}

	public ComScreenItemV2KittyGuest()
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

	protected override PDHNMMKJDLN PFCCDJHECIC(GameObject IIHMKDNGOAA)
	{
		return new FLBJNGCFCHB(IIHMKDNGOAA);
	}

	public override void AIKOOBOIANL()
	{
		base.AIKOOBOIANL();
		foreach (NEPLDPACFOE item in MLOADDGPCLI)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN((int)item.NKBLCPIBLNA);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == (int)item.NKBLCPIBLNA);
		}
	}

	public override object FNOOFEDENDP()
	{
		return OAMKBINBGHG;
	}
}
