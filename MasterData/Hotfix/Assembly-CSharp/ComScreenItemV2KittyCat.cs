using System;
using System.Collections.Generic;
using UnityEngine;

public class ComScreenItemV2KittyCat : ComScreenItemV2
{
	private List<uint> DIPCGMLIOGJ;

	private List<uint> PODCCCMALDK;

	private List<DJEACOPAIKP> MLOADDGPCLI;

	public override void LGCNDICBEGJ()
	{
		base.LGCNDICBEGJ();
		IEHIOEDNFAH();
	}

	public ComScreenItemV2KittyCat()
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

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		base.ELJBEGGFCNM(JPFCMHEDDEJ);
		DIPCGMLIOGJ = (List<uint>)JPFCMHEDDEJ;
		IEHIOEDNFAH();
	}

	public override void AIKOOBOIANL()
	{
		base.AIKOOBOIANL();
		foreach (DJEACOPAIKP item in MLOADDGPCLI)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN((int)item.JJNCFCDCNOE);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == (int)item.JJNCFCDCNOE);
		}
	}

	public override void AKHPANHMLIF()
	{
		SortId = 0;
		OIBPFMIJDFM(MLOADDGPCLI.get_Item(0));
		base.AKHPANHMLIF();
	}

	public override object FNOOFEDENDP()
	{
		return PODCCCMALDK;
	}

	public override void MPCNKJNKGOL()
	{
		OCILDFPDHKJ.gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
		MLOADDGPCLI = new List<DJEACOPAIKP>();
		foreach (LMAIIFAKIDH.CAIGMFBNPEB value in Enum.GetValues(typeof(LMAIIFAKIDH.CAIGMFBNPEB)))
		{
			MLOADDGPCLI.Add(new DJEACOPAIKP
			{
				JJNCFCDCNOE = value,
				MOLMKCBPIAH = JIJPKODOOEP.ENLOBLFMNKM(value)
			});
		}
		SortId = MLOADDGPCLI.get_Item(0).BJHIGAPDGBP;
	}

	private void IEHIOEDNFAH()
	{
		LMAIIFAKIDH.CAIGMFBNPEB sortId = (LMAIIFAKIDH.CAIGMFBNPEB)SortId;
		if (PODCCCMALDK == null)
		{
			PODCCCMALDK = new List<uint>();
		}
		PODCCCMALDK.Clear();
		for (int i = 0; i < DIPCGMLIOGJ.Count; i++)
		{
			FNMBMMLEPIP dataById = LKPKEOCIFAI.IBOCFMLNHCO.GetDataById(DIPCGMLIOGJ.get_Item(i));
			if (sortId == LMAIIFAKIDH.CAIGMFBNPEB.None || sortId == (LMAIIFAKIDH.CAIGMFBNPEB)dataById.HAKLEJAHAPC)
			{
				PODCCCMALDK.Add(DIPCGMLIOGJ.get_Item(i));
			}
		}
		PODCCCMALDK.Sort((uint dataA, uint dataB) => dataA.CompareTo(dataB));
	}

	public override void KHFJBPIMFIN()
	{
		ComScreenItemState = NNGNPFEBGIL.Sort;
		GFMEDFCPMEL();
		KKKNKOEODOO();
	}

	protected override PDHNMMKJDLN PFCCDJHECIC(GameObject IIHMKDNGOAA)
	{
		return new FLBJNGCFCHB(IIHMKDNGOAA);
	}
}
