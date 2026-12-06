using System;
using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;

public class ComScreenItemV2LobbyFurniture : ComScreenItemV2
{
	private List<uint> BAEJGIJFPIC;

	private List<uint> MPAMFDPBGNG;

	private List<HODKPGDMCFB> GAPANFEFLAK;

	public override string APPKJGCOPBM => "LobbyFurnitureSortType";

	protected override object EJJBANCKJDH => GAPANFEFLAK;

	public override void MPCNKJNKGOL()
	{
		mBtn_TypeScreen.KJKHOEOBEPE(JLDANEKNAAH: false);
		IsDown = false;
		GAPANFEFLAK = new List<HODKPGDMCFB>();
		foreach (FJAJBIAPKMK value in Enum.GetValues(typeof(FJAJBIAPKMK)))
		{
			GAPANFEFLAK.Add(new HODKPGDMCFB
			{
				FBANBNKBKLF = value,
				MOLMKCBPIAH = LKPKEOCIFAI.FJHELPGOLFH((int)value).EIMFKKINHMG.EFBNCCHMFCE
			});
		}
		OBIBHNGNHKN();
	}

	public override object FNOOFEDENDP()
	{
		List<uint> list = new List<uint>();
		foreach (uint item in MPAMFDPBGNG)
		{
			list.Add(item);
		}
		return list;
	}

	public override void AMKMDIKFMGE(object LCHDHKPOFMB)
	{
		base.AMKMDIKFMGE(LCHDHKPOFMB);
		MPCNKJNKGOL();
		AIKOOBOIANL();
	}

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		base.ELJBEGGFCNM(JPFCMHEDDEJ);
		List<uint> list = (List<uint>)JPFCMHEDDEJ;
		if (BAEJGIJFPIC == null || !BAEJGIJFPIC.SequenceEqual(list))
		{
			BAEJGIJFPIC = list.ToList();
		}
		OBIBHNGNHKN();
		MPAMFDPBGNG = BAEJGIJFPIC;
		LGCNDICBEGJ();
	}

	public unsafe override void FHOBNHJEANN()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xF4*/;
	}

	public ComScreenItemV2LobbyFurniture()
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
		FJAJBIAPKMK sortId = (FJAJBIAPKMK)SortId;
		if (sortId == FJAJBIAPKMK.Rank)
		{
			MPAMFDPBGNG = MPAMFDPBGNG.OrderByDescending((uint data) =>
			{
				LEHLFIHMDPK dataById = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(data);
				return Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById.CICBJAGANKJ, 0L) > 0;
			}).ThenByDescending((uint data) => Singleton<ELCLECKEIGP>.Instance.LJHHGGIOGCN(data)).ThenByDescending((uint data) =>
			{
				LEHLFIHMDPK dataById = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(data);
				return LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(dataById.CICBJAGANKJ).LLHOLOLDGHL;
			})
				.ThenBy((uint data) => data)
				.ToList();
		}
		if (IsReverse)
		{
			MPAMFDPBGNG.Reverse();
		}
	}

	public override void AKHPANHMLIF()
	{
		HODKPGDMCFB oIAPNLFMIFI = GAPANFEFLAK.get_Item(0);
		foreach (HODKPGDMCFB item in GAPANFEFLAK)
		{
			if (item.BJHIGAPDGBP == SortId)
			{
				oIAPNLFMIFI = item;
				break;
			}
		}
		OIBPFMIJDFM(oIAPNLFMIFI);
		base.AKHPANHMLIF();
	}

	public override void OBIBHNGNHKN()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0003: Stack underflow*/* /*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xBE*/;
	}

	public override void AIKOOBOIANL()
	{
		base.AIKOOBOIANL();
		BFODLAFCLJK();
		foreach (HODKPGDMCFB item in GAPANFEFLAK)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN((int)item.FBANBNKBKLF);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == (int)item.FBANBNKBKLF);
		}
	}
}
