using System;
using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;

public class ComScreenItemV2PublicSkill : ComScreenItemV2
{
	private int EINAHBABDDE;

	private List<PBABGDFGAPJ> JPHHPBHOIHP;

	private List<PBABGDFGAPJ> OBFDNLOIKCE;

	private List<DIGPHKCDIAI> AEFOLOCFBKL;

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

	public override void FHOBNHJEANN()
	{
		OBFDNLOIKCE.Reverse();
		base.FHOBNHJEANN();
	}

	public override void LBBJGGFKIDJ()
	{
		base.LBBJGGFKIDJ();
	}

	public override void AIKOOBOIANL()
	{
		base.AIKOOBOIANL();
		foreach (DIGPHKCDIAI item in AEFOLOCFBKL)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN((int)item.HNDJGNHCDJK);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == (int)item.HNDJGNHCDJK);
		}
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

	public override object FNOOFEDENDP()
	{
		return OBFDNLOIKCE;
	}

	public override void MPCNKJNKGOL()
	{
		mBtn_TypeScreen.gameObject.SetActive(value: false);
		AEFOLOCFBKL = new List<DIGPHKCDIAI>();
		foreach (HNDJGNHCDJK value in Enum.GetValues(typeof(HNDJGNHCDJK)))
		{
			AEFOLOCFBKL.Add(new DIGPHKCDIAI
			{
				HNDJGNHCDJK = value,
				MOLMKCBPIAH = LKPKEOCIFAI.FJHELPGOLFH((int)value).EIMFKKINHMG.EFBNCCHMFCE
			});
		}
		SortId = AEFOLOCFBKL.get_Item(0).BJHIGAPDGBP;
	}

	public override void LGCNDICBEGJ()
	{
		base.LGCNDICBEGJ();
		if (IsReverse)
		{
			OBFDNLOIKCE = (from d in OBFDNLOIKCE
				orderby LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(d.KOKKEMABOMA).LLHOLOLDGHL, Singleton<IPOOJMGOLIE>.Instance.CMPOPIGGAIL(d.HMGLJLNFOOC), d.KOKKEMABOMA
				select d).ThenBy((Func<PBABGDFGAPJ, bool>)((PBABGDFGAPJ d) =>
			{
				_ = 4;
				/*Error near IL_0001: Unknown opcode: 0xA9*/;
			})).ThenBy((PBABGDFGAPJ d) => d.HMGLJLNFOOC).ToList();
		}
		else
		{
			OBFDNLOIKCE = (from d in OBFDNLOIKCE
				orderby LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(d.KOKKEMABOMA).LLHOLOLDGHL descending, Singleton<IPOOJMGOLIE>.Instance.CMPOPIGGAIL(d.HMGLJLNFOOC) descending, d.KOKKEMABOMA descending
				select d).ThenByDescending((Func<PBABGDFGAPJ, bool>)((PBABGDFGAPJ d) =>
			{
				_ = 4;
				/*Error near IL_0001: Unknown opcode: 0xA9*/;
			})).ThenByDescending((PBABGDFGAPJ d) => d.HMGLJLNFOOC).ToList();
		}
	}

	public ComScreenItemV2PublicSkill()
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

	public override void AKHPANHMLIF()
	{
		OIBPFMIJDFM(AEFOLOCFBKL.get_Item(0));
		base.AKHPANHMLIF();
	}

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		base.ELJBEGGFCNM(JPFCMHEDDEJ);
		JPHHPBHOIHP = (List<PBABGDFGAPJ>)JPFCMHEDDEJ;
		if (IsReverse)
		{
			JPHHPBHOIHP = (from d in JPHHPBHOIHP
				orderby LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(d.KOKKEMABOMA).LLHOLOLDGHL, Singleton<IPOOJMGOLIE>.Instance.CMPOPIGGAIL(d.HMGLJLNFOOC), d.KOKKEMABOMA
				select d).ThenByDescending((Func<PBABGDFGAPJ, bool>)((PBABGDFGAPJ d) =>
			{
				_ = 4;
				/*Error near IL_0001: Unknown opcode: 0xA9*/;
			})).ThenBy((PBABGDFGAPJ d) => d.HMGLJLNFOOC).ToList();
		}
		else
		{
			JPHHPBHOIHP = (from d in JPHHPBHOIHP
				orderby LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(d.KOKKEMABOMA).LLHOLOLDGHL descending, Singleton<IPOOJMGOLIE>.Instance.CMPOPIGGAIL(d.HMGLJLNFOOC) descending, d.KOKKEMABOMA descending
				select d).ThenBy((Func<PBABGDFGAPJ, bool>)((PBABGDFGAPJ d) =>
			{
				_ = 4;
				/*Error near IL_0001: Unknown opcode: 0xA9*/;
			})).ThenByDescending((PBABGDFGAPJ d) => d.HMGLJLNFOOC).ToList();
		}
		OBFDNLOIKCE = JPHHPBHOIHP;
	}
}
