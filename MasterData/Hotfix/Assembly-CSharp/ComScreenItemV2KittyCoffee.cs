using System;
using System.Collections.Generic;
using UnityEngine;

public class ComScreenItemV2KittyCoffee : ComScreenItemV2
{
	private List<uint> DEOHIEEJIAC;

	private List<uint> JAACIDCPIBD;

	private List<KHNCMBKNNPD> MLOADDGPCLI;

	private void IEHIOEDNFAH()
	{
		LMAIIFAKIDH.CAIGMFBNPEB sortId = (LMAIIFAKIDH.CAIGMFBNPEB)SortId;
		if (JAACIDCPIBD == null)
		{
			JAACIDCPIBD = new List<uint>();
		}
		JAACIDCPIBD.Clear();
		for (int i = 0; i < DEOHIEEJIAC.Count; i++)
		{
			MMNMOENLJMI dataById = LKPKEOCIFAI.EIKMPICLICC.GetDataById(DEOHIEEJIAC.get_Item(i));
			if (sortId == LMAIIFAKIDH.CAIGMFBNPEB.None || sortId == (LMAIIFAKIDH.CAIGMFBNPEB)dataById.PGBFEGBCDJK)
			{
				JAACIDCPIBD.Add(DEOHIEEJIAC.get_Item(i));
			}
		}
		JAACIDCPIBD.Sort((uint dataA, uint dataB) =>
		{
			if (dataA == 0)
			{
				return -1;
			}
			if (dataB == 0)
			{
				return 1;
			}
			if (dataA == dataB)
			{
				return 1;
			}
			MMNMOENLJMI dataById2 = LKPKEOCIFAI.EIKMPICLICC.GetDataById(dataA);
			MMNMOENLJMI dataById3 = LKPKEOCIFAI.EIKMPICLICC.GetDataById(dataB);
			if (dataById2 == null)
			{
				return -1;
			}
			if (dataById3 == null)
			{
				return 1;
			}
			return (dataById2.PGBFEGBCDJK != dataById3.PGBFEGBCDJK) ? dataById3.PGBFEGBCDJK.CompareTo(dataById2.PGBFEGBCDJK) : dataA.CompareTo(dataB);
		});
	}

	public override void AIKOOBOIANL()
	{
		base.AIKOOBOIANL();
		foreach (KHNCMBKNNPD item in MLOADDGPCLI)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN((int)item.FNMOEPEJCGD);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == (int)item.FNMOEPEJCGD);
		}
	}

	public override void AKHPANHMLIF()
	{
		SortId = 0;
		OIBPFMIJDFM(MLOADDGPCLI.get_Item(0));
		base.AKHPANHMLIF();
	}

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		base.ELJBEGGFCNM(JPFCMHEDDEJ);
		DEOHIEEJIAC = (List<uint>)JPFCMHEDDEJ;
		IEHIOEDNFAH();
	}

	public override void MPCNKJNKGOL()
	{
		OCILDFPDHKJ.gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
		MLOADDGPCLI = new List<KHNCMBKNNPD>();
		foreach (LMAIIFAKIDH.CAIGMFBNPEB value in Enum.GetValues(typeof(LMAIIFAKIDH.CAIGMFBNPEB)))
		{
			MLOADDGPCLI.Add(new KHNCMBKNNPD
			{
				FNMOEPEJCGD = value,
				MOLMKCBPIAH = JIJPKODOOEP.ENLOBLFMNKM(value)
			});
		}
		SortId = MLOADDGPCLI.get_Item(0).BJHIGAPDGBP;
	}

	protected override PDHNMMKJDLN PFCCDJHECIC(GameObject IIHMKDNGOAA)
	{
		return new FLBJNGCFCHB(IIHMKDNGOAA);
	}

	public override void KHFJBPIMFIN()
	{
		ComScreenItemState = NNGNPFEBGIL.Sort;
		GFMEDFCPMEL();
		KKKNKOEODOO();
	}

	public ComScreenItemV2KittyCoffee()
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
		IEHIOEDNFAH();
	}

	public override object FNOOFEDENDP()
	{
		return JAACIDCPIBD;
	}
}
