using System;
using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;

public class ComScreenItemV2Weapon : ComScreenItemV2
{
	private new HIDInputBindPage JJGLLFPJOEI;

	private bool JLGFMMNCDCM = true;

	private int EINAHBABDDE;

	private List<CCLIEPEBJPB> BMIBHFFLMHA;

	private List<CCLIEPEBJPB> BDCFADAHGNA;

	private List<CELIGHEOLLK> EGBBGAFIHKM;

	private List<PMBHAMNIPIB> CFNKPFLCKAF;

	private PDHNMMKJDLN JOAOPHOBHPD;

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

	public override string APPKJGCOPBM => "WeaponSortType";

	protected override object EJJBANCKJDH => CFNKPFLCKAF;

	public unsafe override void FHOBNHJEANN()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xF4*/;
	}

	public override void HJGEEPHJFBJ()
	{
		base.HJGEEPHJFBJ();
		List<CCLIEPEBJPB> list = new List<CCLIEPEBJPB>();
		if (FilterId.Equals(0))
		{
			BDCFADAHGNA = BMIBHFFLMHA;
		}
		else
		{
			foreach (CCLIEPEBJPB item in BMIBHFFLMHA)
			{
				if (item.NLCEOGLCJCH == FilterId)
				{
					list.Add(item);
				}
			}
			BDCFADAHGNA = list;
		}
		LGCNDICBEGJ();
	}

	public override void AIKOOBOIANL()
	{
		base.AIKOOBOIANL();
		BFODLAFCLJK();
		JOAOPHOBHPD = null;
		foreach (PMBHAMNIPIB item in CFNKPFLCKAF)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN((int)item.KIGPHGIBIAK);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == (int)item.KIGPHGIBIAK);
			if (SortId == (int)item.KIGPHGIBIAK)
			{
				JOAOPHOBHPD = pDHNMMKJDLN;
			}
		}
	}

	public override void AMKMDIKFMGE(object LCHDHKPOFMB)
	{
		base.AMKMDIKFMGE(LCHDHKPOFMB);
		bool flag = (bool)LCHDHKPOFMB;
		if (!JLGFMMNCDCM.Equals(flag))
		{
			JLGFMMNCDCM = flag;
			MPCNKJNKGOL();
			AIKOOBOIANL();
		}
	}

	public override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
	}

	public override void MPCNKJNKGOL()
	{
		EGBBGAFIHKM = new List<CELIGHEOLLK>();
		EGBBGAFIHKM.Add(new CELIGHEOLLK
		{
			BJHIGAPDGBP = 0,
			MOLMKCBPIAH = LKPKEOCIFAI.FJHELPGOLFH(102211).EIMFKKINHMG.EFBNCCHMFCE
		});
		for (int i = 0; i < LKPKEOCIFAI.DDJCIOEBNLP.Count; i++)
		{
			EPNHOJCKGEP ePNHOJCKGEP = LKPKEOCIFAI.DDJCIOEBNLP[i];
			EGBBGAFIHKM.Add(new CELIGHEOLLK
			{
				BJHIGAPDGBP = (int)ePNHOJCKGEP.LKKDKMMMOKM,
				MOLMKCBPIAH = ePNHOJCKGEP.MOLMKCBPIAH.EFBNCCHMFCE
			});
		}
		CFNKPFLCKAF = new List<PMBHAMNIPIB>();
		foreach (KHOMJNOCOED value in Enum.GetValues(typeof(KHOMJNOCOED)))
		{
			if (JLGFMMNCDCM || value == KHOMJNOCOED.Rank)
			{
				CFNKPFLCKAF.Add(new PMBHAMNIPIB
				{
					KIGPHGIBIAK = value,
					MOLMKCBPIAH = LKPKEOCIFAI.FJHELPGOLFH((int)value).EIMFKKINHMG.EFBNCCHMFCE
				});
			}
		}
		OBIBHNGNHKN();
	}

	public override object FNOOFEDENDP()
	{
		List<CCLIEPEBJPB> list = new List<CCLIEPEBJPB>();
		foreach (CCLIEPEBJPB item in BDCFADAHGNA)
		{
			if ((JLGFMMNCDCM && Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(item.IHCHOJFOAAJ) != null) || !JLGFMMNCDCM)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public override void LBBJGGFKIDJ()
	{
		base.LBBJGGFKIDJ();
		BFODLAFCLJK();
		JOAOPHOBHPD = null;
		foreach (CELIGHEOLLK item in EGBBGAFIHKM)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN(item.BJHIGAPDGBP);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.NKKEJDKGIKJ(FilterId == item.BJHIGAPDGBP);
			if (FilterId == item.BJHIGAPDGBP)
			{
				JOAOPHOBHPD = pDHNMMKJDLN;
			}
		}
	}

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		base.ELJBEGGFCNM(JPFCMHEDDEJ);
		List<CCLIEPEBJPB> list = (List<CCLIEPEBJPB>)JPFCMHEDDEJ;
		if (BMIBHFFLMHA == null || !BMIBHFFLMHA.SequenceEqual(list))
		{
			BMIBHFFLMHA = list.ToList();
		}
		OBIBHNGNHKN();
		BDCFADAHGNA = BMIBHFFLMHA;
		LGCNDICBEGJ();
	}

	public override void OBIBHNGNHKN()
	{
		SortId = GameSettingConfig.GetInt(APPKJGCOPBM, 220068);
	}

	public override void AKHPANHMLIF()
	{
		PMBHAMNIPIB oIAPNLFMIFI = CFNKPFLCKAF.get_Item(0);
		foreach (PMBHAMNIPIB item in CFNKPFLCKAF)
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

	protected override PDHNMMKJDLN HFAGKGFLKFJ()
	{
		if (EGBBGAFIHKM == null)
		{
			return null;
		}
		return JOAOPHOBHPD;
	}

	public override void LGCNDICBEGJ()
	{
		base.LGCNDICBEGJ();
		checked
		{
			switch (unchecked((KHOMJNOCOED)SortId))
			{
			case KHOMJNOCOED.Rank:
				BDCFADAHGNA = BDCFADAHGNA.OrderByDescending((CCLIEPEBJPB data) => data.IILPPJKCLIO).ThenByDescending((Func<CCLIEPEBJPB, uint>)((CCLIEPEBJPB data) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = (long)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Read out of bounds.*/;
				})).ThenByDescending((Func<CCLIEPEBJPB, uint>)((CCLIEPEBJPB data) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0007: Stack underflow*/ == /*Error near IL_0007: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error: End of method reached without returning.*/;
				}))
					.ThenBy((Func<CCLIEPEBJPB, uint>)((CCLIEPEBJPB data) =>
					{
						if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (double)/*Error near IL_0003: Stack underflow*/;
						/*Error near IL_0003: Read out of bounds.*/;
					}))
					.ThenBy((Func<CCLIEPEBJPB, uint>)((CCLIEPEBJPB data) =>
					{
						if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error near IL_0002: Invalid branch target*/;
					}))
					.ToList();
				break;
			case KHOMJNOCOED.Level:
				BDCFADAHGNA = ((IEnumerable<CCLIEPEBJPB>)BDCFADAHGNA).OrderByDescending((Func<CCLIEPEBJPB, uint>)((CCLIEPEBJPB data) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0007: Stack underflow*/ == /*Error near IL_0007: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error: End of method reached without returning.*/;
				})).ThenByDescending((CCLIEPEBJPB data) => data.IILPPJKCLIO).ThenByDescending((Func<CCLIEPEBJPB, uint>)((CCLIEPEBJPB data) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = (long)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Read out of bounds.*/;
				}))
					.ThenBy((Func<CCLIEPEBJPB, uint>)((CCLIEPEBJPB data) =>
					{
						if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (double)/*Error near IL_0003: Stack underflow*/;
						/*Error near IL_0003: Read out of bounds.*/;
					}))
					.ThenBy((Func<CCLIEPEBJPB, uint>)((CCLIEPEBJPB data) =>
					{
						if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error near IL_0002: Invalid branch target*/;
					}))
					.ToList();
				break;
			case KHOMJNOCOED.BreakTimes:
				BDCFADAHGNA = ((IEnumerable<CCLIEPEBJPB>)BDCFADAHGNA).OrderByDescending((Func<CCLIEPEBJPB, uint>)((CCLIEPEBJPB data) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = (long)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Read out of bounds.*/;
				})).ThenByDescending((CCLIEPEBJPB data) => data.IILPPJKCLIO).ThenByDescending((Func<CCLIEPEBJPB, uint>)((CCLIEPEBJPB data) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0007: Stack underflow*/ == /*Error near IL_0007: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error: End of method reached without returning.*/;
				}))
					.ThenBy((Func<CCLIEPEBJPB, uint>)((CCLIEPEBJPB data) =>
					{
						if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (double)/*Error near IL_0003: Stack underflow*/;
						/*Error near IL_0003: Read out of bounds.*/;
					}))
					.ThenBy((Func<CCLIEPEBJPB, uint>)((CCLIEPEBJPB data) =>
					{
						if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error near IL_0002: Invalid branch target*/;
					}))
					.ToList();
				break;
			default:
				BDCFADAHGNA = BDCFADAHGNA.OrderByDescending((CCLIEPEBJPB data) => data.IILPPJKCLIO).ThenByDescending((Func<CCLIEPEBJPB, uint>)((CCLIEPEBJPB data) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = (long)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Read out of bounds.*/;
				})).ThenByDescending((Func<CCLIEPEBJPB, uint>)((CCLIEPEBJPB data) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0007: Stack underflow*/ == /*Error near IL_0007: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error: End of method reached without returning.*/;
				}))
					.ThenBy((Func<CCLIEPEBJPB, uint>)((CCLIEPEBJPB data) =>
					{
						if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (double)/*Error near IL_0003: Stack underflow*/;
						/*Error near IL_0003: Read out of bounds.*/;
					}))
					.ThenBy((Func<CCLIEPEBJPB, uint>)((CCLIEPEBJPB data) =>
					{
						if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error near IL_0002: Invalid branch target*/;
					}))
					.ToList();
				break;
			}
			if (IsReverse)
			{
				BDCFADAHGNA.Reverse();
			}
		}
	}
}
