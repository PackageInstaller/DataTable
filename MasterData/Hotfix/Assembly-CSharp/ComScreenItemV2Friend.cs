using System;
using System.Collections.Generic;
using System.Linq;

public class ComScreenItemV2Friend : ComScreenItemV2
{
	private List<RolePublicCmdData> EHLDPDICAAE;

	private List<RolePublicCmdData> ELNMIGGCFEL;

	private List<LEFIAOGFJNH> LNMPMMDELNL;

	public override string APPKJGCOPBM => "FriendSortType";

	protected override object EJJBANCKJDH => LNMPMMDELNL;

	public override void LGCNDICBEGJ()
	{
		base.LGCNDICBEGJ();
		if (SortId != 0)
		{
			switch ((FINCJDKEKIE)SortId)
			{
			case FINCJDKEKIE.Level:
				ELNMIGGCFEL = LJMLBKFLCLP(ELNMIGGCFEL);
				break;
			case FINCJDKEKIE.Time:
				ELNMIGGCFEL = NODHHIAPOBI(ELNMIGGCFEL);
				break;
			}
		}
		if (IsReverse)
		{
			ELNMIGGCFEL.Reverse();
		}
	}

	public override void MPCNKJNKGOL()
	{
		base.MPCNKJNKGOL();
		LNMPMMDELNL = new List<LEFIAOGFJNH>();
		foreach (FINCJDKEKIE value in Enum.GetValues(typeof(FINCJDKEKIE)))
		{
			LNMPMMDELNL.Add(new LEFIAOGFJNH
			{
				FINCJDKEKIE = value,
				MOLMKCBPIAH = LKPKEOCIFAI.FJHELPGOLFH((int)value).EIMFKKINHMG.EFBNCCHMFCE
			});
		}
		mBtn_TypeScreen.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		OBIBHNGNHKN();
	}

	public override void FHOBNHJEANN()
	{
		ELNMIGGCFEL.Reverse();
		base.FHOBNHJEANN();
	}

	public override void AMKMDIKFMGE(object LCHDHKPOFMB)
	{
		base.AMKMDIKFMGE(LCHDHKPOFMB);
		MPCNKJNKGOL();
		AIKOOBOIANL();
	}

	public override object FNOOFEDENDP()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (ushort)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xBD*/;
	}

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		base.ELJBEGGFCNM(JPFCMHEDDEJ);
		EHLDPDICAAE = (List<RolePublicCmdData>)JPFCMHEDDEJ;
		ELNMIGGCFEL = EHLDPDICAAE;
		LGCNDICBEGJ();
	}

	public override void AIKOOBOIANL()
	{
		base.AIKOOBOIANL();
		BFODLAFCLJK();
		foreach (LEFIAOGFJNH item in LNMPMMDELNL)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN((int)item.FINCJDKEKIE);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == (int)item.FINCJDKEKIE);
		}
	}

	public List<RolePublicCmdData> DABAMHNAPLF()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (ushort)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xBD*/;
	}

	public override void AKHPANHMLIF()
	{
		LEFIAOGFJNH oIAPNLFMIFI = LNMPMMDELNL.get_Item(0);
		foreach (LEFIAOGFJNH item in LNMPMMDELNL)
		{
			if (item.BJHIGAPDGBP == SortId)
			{
				oIAPNLFMIFI = item;
				break;
			}
		}
		OIBPFMIJDFM(oIAPNLFMIFI);
		if (LNMPMMDELNL != null && ELNMIGGCFEL != null)
		{
			LGCNDICBEGJ();
		}
		base.AKHPANHMLIF();
	}

	public override void CJEKKEPDMHJ()
	{
		SortId = 391010;
		LEFIAOGFJNH oIAPNLFMIFI = LNMPMMDELNL.get_Item(LNMPMMDELNL.Count - 1);
		OIBPFMIJDFM(oIAPNLFMIFI);
		LGCNDICBEGJ();
	}

	private unsafe List<RolePublicCmdData> LJMLBKFLCLP(List<RolePublicCmdData> EHLDPDICAAE)
	{
		return EHLDPDICAAE.OrderByDescending((RolePublicCmdData d) => d.GDNMDEGNDEK).ThenByDescending((Func<RolePublicCmdData, uint>)((RolePublicCmdData d) =>
		{
			//IL_0004: Invalid comparison between Unknown and F8
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((double)/*Error near IL_0006: Stack underflow*/ >= *(double*)(sbyte)/*Error near IL_0003: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		})).ThenByDescending((Func<RolePublicCmdData, bool>)((RolePublicCmdData d) =>
		{
			//IL_0004: Invalid comparison between Unknown and F8
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((double)/*Error near IL_0006: Stack underflow*/ >= *(double*)((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}))
			.ThenByDescending((Func<RolePublicCmdData, long>)((RolePublicCmdData d) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xAA*/;
			}))
			.ThenBy((RolePublicCmdData d) => d.FMMHLGLPKKM)
			.ToList();
	}

	private unsafe List<RolePublicCmdData> NODHHIAPOBI(List<RolePublicCmdData> EHLDPDICAAE)
	{
		return EHLDPDICAAE.OrderByDescending((RolePublicCmdData d) => d.GDNMDEGNDEK).ThenByDescending((Func<RolePublicCmdData, bool>)((RolePublicCmdData d) =>
		{
			//IL_0004: Invalid comparison between Unknown and F8
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((double)/*Error near IL_0006: Stack underflow*/ >= *(double*)((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		})).ThenByDescending((Func<RolePublicCmdData, long>)((RolePublicCmdData d) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAA*/;
		}))
			.ThenByDescending((Func<RolePublicCmdData, uint>)((RolePublicCmdData d) =>
			{
				//IL_0004: Invalid comparison between Unknown and F8
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((double)/*Error near IL_0006: Stack underflow*/ >= *(double*)(sbyte)/*Error near IL_0003: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}))
			.ThenBy((RolePublicCmdData d) => d.FMMHLGLPKKM)
			.ToList();
	}

	public ComScreenItemV2Friend()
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

	public override void OBIBHNGNHKN()
	{
		SortId = GameSettingConfig.GetInt(APPKJGCOPBM, 391010);
	}
}
