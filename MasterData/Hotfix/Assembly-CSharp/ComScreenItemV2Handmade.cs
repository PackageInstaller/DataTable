using System;
using System.Collections.Generic;
using System.Linq;

public class ComScreenItemV2Handmade : ComScreenItemV2
{
	private List<EHHOIKPPCHM> GPJONGNKHIM;

	private List<EHHOIKPPCHM> GAFKDJBKOPF;

	private List<CELIGHEOLLK> BMLCEABLOML;

	private List<GCBAPAJEKPF> HCOCGOIINMC;

	public override string APPKJGCOPBM => "HandmadeSortType";

	protected override object EJJBANCKJDH => HCOCGOIINMC;

	public override object FNOOFEDENDP()
	{
		List<EHHOIKPPCHM> list = new List<EHHOIKPPCHM>();
		foreach (EHHOIKPPCHM item in GAFKDJBKOPF)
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
		List<EHHOIKPPCHM> list = (List<EHHOIKPPCHM>)JPFCMHEDDEJ;
		if (GPJONGNKHIM == null || !GPJONGNKHIM.SequenceEqual(list))
		{
			GPJONGNKHIM = list.ToList();
		}
		OBIBHNGNHKN();
		GAFKDJBKOPF = GPJONGNKHIM;
		LGCNDICBEGJ();
	}

	public override void AIKOOBOIANL()
	{
		base.AIKOOBOIANL();
		BFODLAFCLJK();
		foreach (GCBAPAJEKPF item in HCOCGOIINMC)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN((int)item.HFDBCDIPCGL);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == (int)item.HFDBCDIPCGL);
		}
	}

	public ComScreenItemV2Handmade()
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
		SortId = GameSettingConfig.GetInt(APPKJGCOPBM, 220068);
	}

	public override void MPCNKJNKGOL()
	{
		BMLCEABLOML = new List<CELIGHEOLLK>();
		BMLCEABLOML.Add(new CELIGHEOLLK
		{
			BJHIGAPDGBP = 0,
			MOLMKCBPIAH = LKPKEOCIFAI.FJHELPGOLFH(102211).EIMFKKINHMG.EFBNCCHMFCE
		});
		for (int i = 0; i < LKPKEOCIFAI.DDJCIOEBNLP.Count; i++)
		{
			EPNHOJCKGEP ePNHOJCKGEP = LKPKEOCIFAI.DDJCIOEBNLP[i];
			BMLCEABLOML.Add(new CELIGHEOLLK
			{
				BJHIGAPDGBP = (int)ePNHOJCKGEP.LKKDKMMMOKM,
				MOLMKCBPIAH = ePNHOJCKGEP.MOLMKCBPIAH.EFBNCCHMFCE
			});
		}
		HCOCGOIINMC = new List<GCBAPAJEKPF>();
		foreach (HFDBCDIPCGL value in Enum.GetValues(typeof(HFDBCDIPCGL)))
		{
			HCOCGOIINMC.Add(new GCBAPAJEKPF
			{
				HFDBCDIPCGL = value,
				MOLMKCBPIAH = LKPKEOCIFAI.FJHELPGOLFH((int)value).EIMFKKINHMG.EFBNCCHMFCE
			});
		}
		OBIBHNGNHKN();
	}

	public override void LBBJGGFKIDJ()
	{
		base.LBBJGGFKIDJ();
		BFODLAFCLJK();
		foreach (CELIGHEOLLK item in BMLCEABLOML)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN(item.BJHIGAPDGBP);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.NKKEJDKGIKJ(FilterId == item.BJHIGAPDGBP);
		}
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

	public override void LGCNDICBEGJ()
	{
		base.LGCNDICBEGJ();
		HFDBCDIPCGL sortId = (HFDBCDIPCGL)SortId;
		if (sortId == HFDBCDIPCGL.Rank)
		{
			GAFKDJBKOPF = ((IEnumerable<EHHOIKPPCHM>)GAFKDJBKOPF).OrderBy((Func<EHHOIKPPCHM, uint>)((EHHOIKPPCHM data) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xB1*/;
			})).ToList();
		}
		if (IsReverse)
		{
			GAFKDJBKOPF.Reverse();
		}
	}

	public override void AKHPANHMLIF()
	{
		GCBAPAJEKPF oIAPNLFMIFI = HCOCGOIINMC.get_Item(0);
		foreach (GCBAPAJEKPF item in HCOCGOIINMC)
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

	public override void HJGEEPHJFBJ()
	{
		base.HJGEEPHJFBJ();
		List<EHHOIKPPCHM> list = new List<EHHOIKPPCHM>();
		if (FilterId.Equals(0))
		{
			GAFKDJBKOPF = GPJONGNKHIM;
		}
		else
		{
			foreach (EHHOIKPPCHM item in GPJONGNKHIM)
			{
				if (item.NLCEOGLCJCH == FilterId)
				{
					list.Add(item);
				}
			}
			GAFKDJBKOPF = list;
		}
		LGCNDICBEGJ();
	}
}
