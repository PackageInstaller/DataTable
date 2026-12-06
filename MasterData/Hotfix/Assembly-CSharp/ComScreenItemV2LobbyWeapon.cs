using System;
using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;

public class ComScreenItemV2LobbyWeapon : ComScreenItemV2
{
	private bool JLGFMMNCDCM = true;

	private int EINAHBABDDE;

	private List<LJPHMKHDDBJ> BMIBHFFLMHA;

	private List<LJPHMKHDDBJ> BDCFADAHGNA;

	private List<CELIGHEOLLK> EGBBGAFIHKM;

	private List<FBEBNAGEKFF> CFNKPFLCKAF;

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

	public override string APPKJGCOPBM => "LobbyWeaponSortType";

	protected override object EJJBANCKJDH => CFNKPFLCKAF;

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		base.ELJBEGGFCNM(JPFCMHEDDEJ);
		List<LJPHMKHDDBJ> list = (List<LJPHMKHDDBJ>)JPFCMHEDDEJ;
		if (BMIBHFFLMHA == null || !BMIBHFFLMHA.SequenceEqual(list))
		{
			BMIBHFFLMHA = list.ToList();
		}
		OBIBHNGNHKN();
		BDCFADAHGNA = BMIBHFFLMHA;
		LGCNDICBEGJ();
	}

	public override void LGCNDICBEGJ()
	{
		base.LGCNDICBEGJ();
		switch ((PCJMKJHGDKN)SortId)
		{
		case PCJMKJHGDKN.Rank:
			BDCFADAHGNA = ((IEnumerable<LJPHMKHDDBJ>)BDCFADAHGNA).OrderByDescending((Func<LJPHMKHDDBJ, bool>)((LJPHMKHDDBJ data) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Stack underflow*/;
				/*Error near IL_0003: Read out of bounds.*/;
			})).ThenByDescending((Func<LJPHMKHDDBJ, bool>)((LJPHMKHDDBJ data) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Stack underflow*/;
				/*Error near IL_0003: Invalid metadata token*/;
			})).ThenByDescending((LJPHMKHDDBJ data) => data.CCLIEPEBJPB.IILPPJKCLIO)
				.ThenByDescending((LJPHMKHDDBJ data) => data.CCLIEPEBJPB.CBLHHMLLKCE)
				.ThenByDescending((Func<LJPHMKHDDBJ, uint>)((LJPHMKHDDBJ data) =>
				{
					//IL_0004: Invalid comparison between Unknown and F8
					//IL_0006: Unknown result type (might be due to invalid IL or missing references)
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((double)/*Error near IL_0006: Stack underflow*/ >= (double)/*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					checked
					{
						_ = (ulong)unchecked(/*Error near IL_0007: Stack underflow*/ / /*Error near IL_0007: Stack underflow*/);
						/*Error near IL_0008: Read out of bounds.*/;
					}
				}))
				.ThenBy((Func<LJPHMKHDDBJ, uint>)((LJPHMKHDDBJ data) =>
				{
					//IL_0004: Invalid comparison between Unknown and F8
					//IL_0006: Unknown result type (might be due to invalid IL or missing references)
					//IL_0008: Expected Obj, but got Unknown
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((double)/*Error near IL_0006: Stack underflow*/ >= (double)/*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					((object[])/*Error near IL_0008: Stack underflow*/)[/*Error near IL_0008: Stack underflow*/] = /*Error near IL_0007: Stack underflow*// /*Error near IL_0007: Stack underflow*/;
					/*Error near IL_0008: Read out of bounds.*/;
				}))
				.ThenBy((Func<LJPHMKHDDBJ, ulong>)((LJPHMKHDDBJ data) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Invalid field token*/;
				}))
				.ToList();
			break;
		case PCJMKJHGDKN.Level:
			BDCFADAHGNA = ((IEnumerable<LJPHMKHDDBJ>)BDCFADAHGNA).OrderByDescending((Func<LJPHMKHDDBJ, bool>)((LJPHMKHDDBJ data) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Stack underflow*/;
				/*Error near IL_0003: Read out of bounds.*/;
			})).ThenByDescending((Func<LJPHMKHDDBJ, bool>)((LJPHMKHDDBJ data) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Stack underflow*/;
				/*Error near IL_0003: Invalid metadata token*/;
			})).ThenByDescending((LJPHMKHDDBJ data) => data.CCLIEPEBJPB.IILPPJKCLIO)
				.ThenByDescending((LJPHMKHDDBJ data) => data.CCLIEPEBJPB.IILPPJKCLIO)
				.ThenByDescending((Func<LJPHMKHDDBJ, uint>)((LJPHMKHDDBJ data) =>
				{
					//IL_0004: Invalid comparison between Unknown and F8
					//IL_0006: Unknown result type (might be due to invalid IL or missing references)
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((double)/*Error near IL_0006: Stack underflow*/ >= (double)/*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					checked
					{
						_ = (ulong)unchecked(/*Error near IL_0007: Stack underflow*/ / /*Error near IL_0007: Stack underflow*/);
						/*Error near IL_0008: Read out of bounds.*/;
					}
				}))
				.ThenBy((Func<LJPHMKHDDBJ, uint>)((LJPHMKHDDBJ data) =>
				{
					//IL_0004: Invalid comparison between Unknown and F8
					//IL_0006: Unknown result type (might be due to invalid IL or missing references)
					//IL_0008: Expected Obj, but got Unknown
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((double)/*Error near IL_0006: Stack underflow*/ >= (double)/*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					((object[])/*Error near IL_0008: Stack underflow*/)[/*Error near IL_0008: Stack underflow*/] = /*Error near IL_0007: Stack underflow*// /*Error near IL_0007: Stack underflow*/;
					/*Error near IL_0008: Read out of bounds.*/;
				}))
				.ThenBy((Func<LJPHMKHDDBJ, ulong>)((LJPHMKHDDBJ data) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Invalid field token*/;
				}))
				.ToList();
			break;
		case PCJMKJHGDKN.BreakTimes:
			BDCFADAHGNA = ((IEnumerable<LJPHMKHDDBJ>)BDCFADAHGNA).OrderByDescending((Func<LJPHMKHDDBJ, bool>)((LJPHMKHDDBJ data) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Stack underflow*/;
				/*Error near IL_0003: Read out of bounds.*/;
			})).ThenByDescending((Func<LJPHMKHDDBJ, bool>)((LJPHMKHDDBJ data) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Stack underflow*/;
				/*Error near IL_0003: Invalid metadata token*/;
			})).ThenByDescending((Func<LJPHMKHDDBJ, uint>)((LJPHMKHDDBJ data) =>
			{
				//IL_0004: Invalid comparison between Unknown and F8
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((double)/*Error near IL_0006: Stack underflow*/ >= (double)/*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				checked
				{
					_ = (ulong)unchecked(/*Error near IL_0007: Stack underflow*/ / /*Error near IL_0007: Stack underflow*/);
					/*Error near IL_0008: Read out of bounds.*/;
				}
			}))
				.ThenByDescending((LJPHMKHDDBJ data) => data.CCLIEPEBJPB.IILPPJKCLIO)
				.ThenByDescending((LJPHMKHDDBJ data) => data.CCLIEPEBJPB.CBLHHMLLKCE)
				.ThenBy((Func<LJPHMKHDDBJ, uint>)((LJPHMKHDDBJ data) =>
				{
					//IL_0004: Invalid comparison between Unknown and F8
					//IL_0006: Unknown result type (might be due to invalid IL or missing references)
					//IL_0008: Expected Obj, but got Unknown
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((double)/*Error near IL_0006: Stack underflow*/ >= (double)/*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					((object[])/*Error near IL_0008: Stack underflow*/)[/*Error near IL_0008: Stack underflow*/] = /*Error near IL_0007: Stack underflow*// /*Error near IL_0007: Stack underflow*/;
					/*Error near IL_0008: Read out of bounds.*/;
				}))
				.ThenBy((Func<LJPHMKHDDBJ, ulong>)((LJPHMKHDDBJ data) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Invalid field token*/;
				}))
				.ToList();
			break;
		default:
			BDCFADAHGNA = ((IEnumerable<LJPHMKHDDBJ>)BDCFADAHGNA).OrderByDescending((Func<LJPHMKHDDBJ, bool>)((LJPHMKHDDBJ data) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Stack underflow*/;
				/*Error near IL_0003: Read out of bounds.*/;
			})).ThenByDescending((Func<LJPHMKHDDBJ, bool>)((LJPHMKHDDBJ data) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Stack underflow*/;
				/*Error near IL_0003: Invalid metadata token*/;
			})).ThenByDescending((LJPHMKHDDBJ data) => data.CCLIEPEBJPB.IILPPJKCLIO)
				.ThenByDescending((Func<LJPHMKHDDBJ, uint>)((LJPHMKHDDBJ data) =>
				{
					//IL_0004: Invalid comparison between Unknown and F8
					//IL_0006: Unknown result type (might be due to invalid IL or missing references)
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((double)/*Error near IL_0006: Stack underflow*/ >= (double)/*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					checked
					{
						_ = (ulong)unchecked(/*Error near IL_0007: Stack underflow*/ / /*Error near IL_0007: Stack underflow*/);
						/*Error near IL_0008: Read out of bounds.*/;
					}
				}))
				.ThenByDescending((LJPHMKHDDBJ data) => data.CCLIEPEBJPB.CBLHHMLLKCE)
				.ThenBy((Func<LJPHMKHDDBJ, uint>)((LJPHMKHDDBJ data) =>
				{
					//IL_0004: Invalid comparison between Unknown and F8
					//IL_0006: Unknown result type (might be due to invalid IL or missing references)
					//IL_0008: Expected Obj, but got Unknown
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((double)/*Error near IL_0006: Stack underflow*/ >= (double)/*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					((object[])/*Error near IL_0008: Stack underflow*/)[/*Error near IL_0008: Stack underflow*/] = /*Error near IL_0007: Stack underflow*// /*Error near IL_0007: Stack underflow*/;
					/*Error near IL_0008: Read out of bounds.*/;
				}))
				.ThenBy((Func<LJPHMKHDDBJ, ulong>)((LJPHMKHDDBJ data) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Invalid field token*/;
				}))
				.ToList();
			break;
		}
		if (IsReverse)
		{
			BDCFADAHGNA.Reverse();
		}
	}

	public override void AIKOOBOIANL()
	{
		base.AIKOOBOIANL();
		BFODLAFCLJK();
		foreach (FBEBNAGEKFF item in CFNKPFLCKAF)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN((int)item.KIGPHGIBIAK);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == (int)item.KIGPHGIBIAK);
		}
	}

	public override void LBBJGGFKIDJ()
	{
		base.LBBJGGFKIDJ();
		BFODLAFCLJK();
		foreach (CELIGHEOLLK item in EGBBGAFIHKM)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN(item.BJHIGAPDGBP);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.NKKEJDKGIKJ(FilterId == item.BJHIGAPDGBP);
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

	public override void MPCNKJNKGOL()
	{
		IsDown = false;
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
		CFNKPFLCKAF = new List<FBEBNAGEKFF>();
		foreach (PCJMKJHGDKN value in Enum.GetValues(typeof(PCJMKJHGDKN)))
		{
			if (JLGFMMNCDCM || value == PCJMKJHGDKN.Rank)
			{
				CFNKPFLCKAF.Add(new FBEBNAGEKFF
				{
					KIGPHGIBIAK = value,
					MOLMKCBPIAH = LKPKEOCIFAI.FJHELPGOLFH((int)value).EIMFKKINHMG.EFBNCCHMFCE
				});
			}
		}
		OBIBHNGNHKN();
	}

	public override void HJGEEPHJFBJ()
	{
		base.HJGEEPHJFBJ();
		List<LJPHMKHDDBJ> list = new List<LJPHMKHDDBJ>();
		if (FilterId.Equals(0))
		{
			BDCFADAHGNA = BMIBHFFLMHA;
		}
		else
		{
			foreach (LJPHMKHDDBJ item in BMIBHFFLMHA)
			{
				if (item.CCLIEPEBJPB.NLCEOGLCJCH == FilterId)
				{
					list.Add(item);
				}
			}
			BDCFADAHGNA = list;
		}
		LGCNDICBEGJ();
	}

	public override object FNOOFEDENDP()
	{
		List<LJPHMKHDDBJ> list = new List<LJPHMKHDDBJ>();
		foreach (LJPHMKHDDBJ item in BDCFADAHGNA)
		{
			if ((JLGFMMNCDCM && Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(item.HOHEFNPLCLH) != null) || !JLGFMMNCDCM)
			{
				list.Add(item);
			}
		}
		return list;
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

	public override void AKHPANHMLIF()
	{
		FBEBNAGEKFF oIAPNLFMIFI = CFNKPFLCKAF.get_Item(0);
		foreach (FBEBNAGEKFF item in CFNKPFLCKAF)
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

	public unsafe override void FHOBNHJEANN()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xF4*/;
	}
}
