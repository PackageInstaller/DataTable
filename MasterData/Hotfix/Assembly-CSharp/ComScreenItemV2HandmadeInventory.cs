using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CommonFrameWork;
using GF2.Message;

public class ComScreenItemV2HandmadeInventory : ComScreenItemV2
{
	private List<CNMMKFNGAMN> HJDNNFENKEO;

	private List<CNMMKFNGAMN> MFODPBEJEBD;

	private List<CELIGHEOLLK> BMLCEABLOML;

	private List<CELIGHEOLLK> HCOCGOIINMC;

	private const int GKALGIIDBME = 80044;

	private const int FCGJHCMPIIH = 0;

	private const int PGPOILAHOEB = 1;

	public static List<int> RankFilterIds;

	public static List<int> SizeFilterIds;

	private HashSet<int> IDNGMMOIAKB = new HashSet<int>();

	private HashSet<int> KMMOJFPENHL = new HashSet<int>();

	private int PGEDEBJAKGP = 1;

	private int HGPPPOMEIPE;

	private int LPNGGGNLCNF;

	private List<DMCIOPEEOME> BOMKOOIKIEL;

	private List<DMCIOPEEOME> GEANPHNKOGD;

	public Action notifyOuterNeedReselectAction;

	public override string APPKJGCOPBM => "HandmadeInventorySortType";

	protected override object EJJBANCKJDH => HCOCGOIINMC;

	public override void EAIBEJKLNHH()
	{
		LKPKEOCIFAI.AKBPJDNDBLC.ForcePreLoadAll();
		MENJEOIAHBA();
		OEFFAEDMLNH();
		KKFIIJDFAEF();
		DGENCFLDHOF();
	}

	public override void CJEKKEPDMHJ()
	{
		CELIGHEOLLK cELIGHEOLLK = HCOCGOIINMC.get_Item(0);
		SortId = cELIGHEOLLK.BJHIGAPDGBP;
		OIBPFMIJDFM(cELIGHEOLLK);
		LGCNDICBEGJ();
	}

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		base.ELJBEGGFCNM(JPFCMHEDDEJ);
		HJDNNFENKEO = (List<CNMMKFNGAMN>)JPFCMHEDDEJ;
		MFODPBEJEBD = HJDNNFENKEO;
		LGCNDICBEGJ();
	}

	private void OEFFAEDMLNH()
	{
		RankFilterIds = new List<int>();
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		for (int i = 0; i < LKPKEOCIFAI.DNEAOOPFCCN.Count; i++)
		{
			IMJMMDHCCAC dataByIndex = LKPKEOCIFAI.DNEAOOPFCCN.GetDataByIndex(i);
			if (dataByIndex.PAPJDGEPNMB == (uint)PGEDEBJAKGP)
			{
				int num = (int)dataByIndex.LLHOLOLDGHL;
				RankFilterIds.Add(num);
				dictionary.set_Item(num, JPKBLHJDOAI.MEKONCAOKFG(dataByIndex.LOFOELMBDBM));
			}
		}
		RankFilterIds.Sort();
		string fGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(630045);
		BOMKOOIKIEL = new List<DMCIOPEEOME>();
		int num2 = 0;
		string bKEKLECCHAF = HOMJKCMHFCE.OEFJKLGKDEC(80044);
		BOMKOOIKIEL.Add(new DMCIOPEEOME(num2++, bKEKLECCHAF, 0));
		foreach (int rankFilterId in RankFilterIds)
		{
			BOMKOOIKIEL.Add(new DMCIOPEEOME(num2++, dictionary.get_Item(rankFilterId), rankFilterId));
		}
		CEONKPCCCBO.KJMNDLGGJFB(0, BOMKOOIKIEL, fGEANDDHBBM);
		CEONKPCCCBO.AFEFMOJEIME(0, 0);
	}

	public override void FHOBNHJEANN()
	{
		MFODPBEJEBD.Reverse();
		base.FHOBNHJEANN();
	}

	public void DGENCFLDHOF()
	{
		CEONKPCCCBO.BLCJOCNHFDJ(0, IDNGMMOIAKB.ToList());
		CEONKPCCCBO.BLCJOCNHFDJ(1, KMMOJFPENHL.ToList());
	}

	public override void AKHPANHMLIF()
	{
		CELIGHEOLLK oIAPNLFMIFI = HCOCGOIINMC.get_Item(0);
		foreach (CELIGHEOLLK item in HCOCGOIINMC)
		{
			if (item.BJHIGAPDGBP == SortId)
			{
				oIAPNLFMIFI = item;
				break;
			}
		}
		OIBPFMIJDFM(oIAPNLFMIFI);
		LGCNDICBEGJ();
		base.AKHPANHMLIF();
	}

	public bool ODEMMFNMCNG()
	{
		return CEONKPCCCBO.NEIGHNDNDKE(0) > 0;
	}

	public bool PGIDADJEEGG()
	{
		return SortId == 630047;
	}

	public override void LGCNDICBEGJ()
	{
		base.LGCNDICBEGJ();
		if (SortId == 0 || MFODPBEJEBD == null)
		{
			return;
		}
		if (IsReverse)
		{
			switch ((MAGCFCKBADL)SortId)
			{
			case MAGCFCKBADL.Rank:
				MFODPBEJEBD = ((IEnumerable<CNMMKFNGAMN>)MFODPBEJEBD).OrderByDescending((Func<CNMMKFNGAMN, bool>)((CNMMKFNGAMN d) =>
				{
					_ = 4;
					/*Error near IL_0001: Unknown opcode: 0xE6*/;
				})).ThenBy((Func<CNMMKFNGAMN, int?>)((CNMMKFNGAMN d) =>
				{
					//IL_0002: Invalid comparison between Unknown and I4
					//IL_0010: Invalid comparison between Unknown and F8
					//IL_0022: Invalid comparison between Unknown and F8
					if ((int)/*Error near IL_0007: Stack underflow*/ < 5)
					{
						/*Error: Invalid branch target*/;
					}
					if ((double)/*Error near IL_0012: Stack underflow*/ <= 1.7830870606248567E-51)
					{
						/*Error: Invalid branch target*/;
					}
					if (unchecked((nint)null) >= -1)
					{
						/*Error: Invalid branch target*/;
					}
					if ((double)/*Error near IL_0024: Stack underflow*/ < -4.13867262333828E-255)
					{
						/*Error: Invalid branch target*/;
					}
					if ((int)/*Error near IL_0029: Stack underflow*/ == 0)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_002a: Stack underflow*/ > /*Error near IL_002a: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 5;
					/*Error: End of method reached without returning.*/;
				})).ThenByDescending((Func<CNMMKFNGAMN, uint>)((CNMMKFNGAMN d) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Invalid field token*/;
				}))
					.ToList();
				break;
			case MAGCFCKBADL.Size:
				MFODPBEJEBD = ((IEnumerable<CNMMKFNGAMN>)MFODPBEJEBD).OrderByDescending((Func<CNMMKFNGAMN, bool>)((CNMMKFNGAMN d) =>
				{
					_ = 4;
					/*Error near IL_0001: Unknown opcode: 0xE6*/;
				})).ThenBy((Func<CNMMKFNGAMN, uint>)((CNMMKFNGAMN d) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Not a type handle*/;
				})).ThenBy((Func<CNMMKFNGAMN, int?>)((CNMMKFNGAMN d) =>
				{
					//IL_0002: Invalid comparison between Unknown and I4
					//IL_0010: Invalid comparison between Unknown and F8
					//IL_0022: Invalid comparison between Unknown and F8
					if ((int)/*Error near IL_0007: Stack underflow*/ < 5)
					{
						/*Error: Invalid branch target*/;
					}
					if ((double)/*Error near IL_0012: Stack underflow*/ <= 1.7830870606248567E-51)
					{
						/*Error: Invalid branch target*/;
					}
					if (unchecked((nint)null) >= -1)
					{
						/*Error: Invalid branch target*/;
					}
					if ((double)/*Error near IL_0024: Stack underflow*/ < -4.13867262333828E-255)
					{
						/*Error: Invalid branch target*/;
					}
					if ((int)/*Error near IL_0029: Stack underflow*/ == 0)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_002a: Stack underflow*/ > /*Error near IL_002a: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 5;
					/*Error: End of method reached without returning.*/;
				}))
					.ThenByDescending((Func<CNMMKFNGAMN, uint>)((CNMMKFNGAMN d) =>
					{
						if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error near IL_0002: Invalid field token*/;
					}))
					.ToList();
				break;
			case MAGCFCKBADL.Category:
				MFODPBEJEBD = ((IEnumerable<CNMMKFNGAMN>)MFODPBEJEBD).OrderByDescending((Func<CNMMKFNGAMN, bool>)((CNMMKFNGAMN d) =>
				{
					_ = 4;
					/*Error near IL_0001: Unknown opcode: 0xE6*/;
				})).ThenBy((Func<CNMMKFNGAMN, uint>)((CNMMKFNGAMN d) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xA6*/;
				})).ThenBy((Func<CNMMKFNGAMN, int?>)((CNMMKFNGAMN d) =>
				{
					//IL_0002: Invalid comparison between Unknown and I4
					//IL_0010: Invalid comparison between Unknown and F8
					//IL_0022: Invalid comparison between Unknown and F8
					if ((int)/*Error near IL_0007: Stack underflow*/ < 5)
					{
						/*Error: Invalid branch target*/;
					}
					if ((double)/*Error near IL_0012: Stack underflow*/ <= 1.7830870606248567E-51)
					{
						/*Error: Invalid branch target*/;
					}
					if (unchecked((nint)null) >= -1)
					{
						/*Error: Invalid branch target*/;
					}
					if ((double)/*Error near IL_0024: Stack underflow*/ < -4.13867262333828E-255)
					{
						/*Error: Invalid branch target*/;
					}
					if ((int)/*Error near IL_0029: Stack underflow*/ == 0)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_002a: Stack underflow*/ > /*Error near IL_002a: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 5;
					/*Error: End of method reached without returning.*/;
				}))
					.ThenByDescending((Func<CNMMKFNGAMN, uint>)((CNMMKFNGAMN d) =>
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
			return;
		}
		switch ((MAGCFCKBADL)SortId)
		{
		case MAGCFCKBADL.Rank:
			MFODPBEJEBD = ((IEnumerable<CNMMKFNGAMN>)MFODPBEJEBD).OrderByDescending((Func<CNMMKFNGAMN, bool>)((CNMMKFNGAMN d) =>
			{
				_ = 4;
				/*Error near IL_0001: Unknown opcode: 0xE6*/;
			})).ThenByDescending((Func<CNMMKFNGAMN, int?>)((CNMMKFNGAMN d) =>
			{
				//IL_0002: Invalid comparison between Unknown and I4
				//IL_0010: Invalid comparison between Unknown and F8
				//IL_0022: Invalid comparison between Unknown and F8
				if ((int)/*Error near IL_0007: Stack underflow*/ < 5)
				{
					/*Error: Invalid branch target*/;
				}
				if ((double)/*Error near IL_0012: Stack underflow*/ <= 1.7830870606248567E-51)
				{
					/*Error: Invalid branch target*/;
				}
				if (unchecked((nint)null) >= -1)
				{
					/*Error: Invalid branch target*/;
				}
				if ((double)/*Error near IL_0024: Stack underflow*/ < -4.13867262333828E-255)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0029: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_002a: Stack underflow*/ > /*Error near IL_002a: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 5;
				/*Error: End of method reached without returning.*/;
			})).ThenBy((Func<CNMMKFNGAMN, uint>)((CNMMKFNGAMN d) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Invalid field token*/;
			}))
				.ToList();
			break;
		case MAGCFCKBADL.Size:
			MFODPBEJEBD = ((IEnumerable<CNMMKFNGAMN>)MFODPBEJEBD).OrderByDescending((Func<CNMMKFNGAMN, bool>)((CNMMKFNGAMN d) =>
			{
				_ = 4;
				/*Error near IL_0001: Unknown opcode: 0xE6*/;
			})).ThenByDescending((Func<CNMMKFNGAMN, uint>)((CNMMKFNGAMN d) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Not a type handle*/;
			})).ThenByDescending((Func<CNMMKFNGAMN, int?>)((CNMMKFNGAMN d) =>
			{
				//IL_0002: Invalid comparison between Unknown and I4
				//IL_0010: Invalid comparison between Unknown and F8
				//IL_0022: Invalid comparison between Unknown and F8
				if ((int)/*Error near IL_0007: Stack underflow*/ < 5)
				{
					/*Error: Invalid branch target*/;
				}
				if ((double)/*Error near IL_0012: Stack underflow*/ <= 1.7830870606248567E-51)
				{
					/*Error: Invalid branch target*/;
				}
				if (unchecked((nint)null) >= -1)
				{
					/*Error: Invalid branch target*/;
				}
				if ((double)/*Error near IL_0024: Stack underflow*/ < -4.13867262333828E-255)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0029: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_002a: Stack underflow*/ > /*Error near IL_002a: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 5;
				/*Error: End of method reached without returning.*/;
			}))
				.ThenBy((Func<CNMMKFNGAMN, uint>)((CNMMKFNGAMN d) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Invalid field token*/;
				}))
				.ToList();
			break;
		case MAGCFCKBADL.Category:
			MFODPBEJEBD = ((IEnumerable<CNMMKFNGAMN>)MFODPBEJEBD).OrderByDescending((Func<CNMMKFNGAMN, bool>)((CNMMKFNGAMN d) =>
			{
				_ = 4;
				/*Error near IL_0001: Unknown opcode: 0xE6*/;
			})).ThenByDescending((Func<CNMMKFNGAMN, uint>)((CNMMKFNGAMN d) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xA6*/;
			})).ThenByDescending((Func<CNMMKFNGAMN, int?>)((CNMMKFNGAMN d) =>
			{
				//IL_0002: Invalid comparison between Unknown and I4
				//IL_0010: Invalid comparison between Unknown and F8
				//IL_0022: Invalid comparison between Unknown and F8
				if ((int)/*Error near IL_0007: Stack underflow*/ < 5)
				{
					/*Error: Invalid branch target*/;
				}
				if ((double)/*Error near IL_0012: Stack underflow*/ <= 1.7830870606248567E-51)
				{
					/*Error: Invalid branch target*/;
				}
				if (unchecked((nint)null) >= -1)
				{
					/*Error: Invalid branch target*/;
				}
				if ((double)/*Error near IL_0024: Stack underflow*/ < -4.13867262333828E-255)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0029: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_002a: Stack underflow*/ > /*Error near IL_002a: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 5;
				/*Error: End of method reached without returning.*/;
			}))
				.ThenBy((Func<CNMMKFNGAMN, uint>)((CNMMKFNGAMN d) =>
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
	}

	public bool AKIEGPJOAOL(CNMMKFNGAMN GFOFAFBDNJA)
	{
		if (GFOFAFBDNJA == null)
		{
			return false;
		}
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(GFOFAFBDNJA.OIAPNLFMIFI);
		if (dataById == null)
		{
			return false;
		}
		return CEONKPCCCBO.ENAIADAGBCM(0, dataById.LLHOLOLDGHL);
	}

	public override void HDEPLPCJLMC()
	{
		base.HDEPLPCJLMC();
		CEONKPCCCBO.AFEFMOJEIME(0, HGPPPOMEIPE);
		CEONKPCCCBO.AFEFMOJEIME(1, LPNGGGNLCNF);
	}

	public override void AIKOOBOIANL()
	{
		base.AIKOOBOIANL();
		BFODLAFCLJK();
		foreach (CELIGHEOLLK item in HCOCGOIINMC)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN(item.BJHIGAPDGBP);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == item.BJHIGAPDGBP);
		}
	}

	public bool PGMHGMAJDFF()
	{
		return SortId == 630045;
	}

	public override void MAPDNMHOMOA()
	{
		base.MAPDNMHOMOA();
		Singleton<MessageSystemEx>.Instance.SendMessage(211004u, null);
		MFODPBEJEBD = HJDNNFENKEO;
	}

	public override void HJGEEPHJFBJ()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0003: Stack underflow*/ % /*Error near IL_0003: Stack underflow*/> 5)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xF2*/;
	}

	private void KKFIIJDFAEF()
	{
		SizeFilterIds = new List<int> { 1, 2, 3 };
		string fGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(630046);
		GEANPHNKOGD = new List<DMCIOPEEOME>();
		int num = 0;
		string bKEKLECCHAF = HOMJKCMHFCE.OEFJKLGKDEC(80044);
		GEANPHNKOGD.Add(new DMCIOPEEOME(num++, bKEKLECCHAF, 0));
		foreach (int sizeFilterId in SizeFilterIds)
		{
			GEANPHNKOGD.Add(new DMCIOPEEOME(num++, Singleton<OCOKBDONLOK>.Instance.AFCGNLGOJCA((uint)sizeFilterId), sizeFilterId));
		}
		CEONKPCCCBO.KJMNDLGGJFB(1, GEANPHNKOGD, fGEANDDHBBM);
		CEONKPCCCBO.AFEFMOJEIME(1, 0);
	}

	public override void HEFKDEGEPCJ()
	{
		HGPPPOMEIPE = CEONKPCCCBO.NEIGHNDNDKE(0);
		LPNGGGNLCNF = CEONKPCCCBO.NEIGHNDNDKE(1);
		StringBuilder stringBuilder = new StringBuilder();
		foreach (CNMMKFNGAMN item in MFODPBEJEBD)
		{
			stringBuilder.AppendLine(item.IHCHOJFOAAJ.ToString());
		}
		bool flag = (HGPPPOMEIPE | LPNGGGNLCNF) == 0;
		if (flag)
		{
			MFODPBEJEBD = HJDNNFENKEO;
		}
		else
		{
			List<CNMMKFNGAMN> list = new List<CNMMKFNGAMN>();
			foreach (CNMMKFNGAMN item2 in HJDNNFENKEO)
			{
				if (AKIEGPJOAOL(item2) && KMHDKDNCBOG(item2))
				{
					list.Add(item2);
				}
			}
			MFODPBEJEBD = list;
		}
		bool dOPNDNCHIAB = !flag;
		FilterId = ((!flag) ? 1 : 0);
		IJHGKFFMLLP(dOPNDNCHIAB, "", DEBDEHJEODA: false);
		LGCNDICBEGJ();
		FIJIBCGDPBJ();
		notifyOuterNeedReselectAction?.Invoke();
	}

	public override void AMKMDIKFMGE(object LCHDHKPOFMB)
	{
		base.AMKMDIKFMGE(LCHDHKPOFMB);
		MPCNKJNKGOL();
		AIKOOBOIANL();
	}

	public bool NKBMOIBGOKF()
	{
		return SortId == 630046;
	}

	public override void OBIBHNGNHKN()
	{
		SortId = GameSettingConfig.GetInt(APPKJGCOPBM, 630045);
	}

	public void ODKDJGILLCB(int PAPJDGEPNMB)
	{
		PGEDEBJAKGP = PAPJDGEPNMB;
	}

	public void APJAJHLOOPA()
	{
		RankFilterIds = new List<int>();
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		for (int i = 0; i < LKPKEOCIFAI.DNEAOOPFCCN.Count; i++)
		{
			IMJMMDHCCAC dataByIndex = LKPKEOCIFAI.DNEAOOPFCCN.GetDataByIndex(i);
			if (dataByIndex.PAPJDGEPNMB == (uint)PGEDEBJAKGP)
			{
				int num = (int)dataByIndex.LLHOLOLDGHL;
				RankFilterIds.Add(num);
				dictionary.set_Item(num, JPKBLHJDOAI.MEKONCAOKFG(dataByIndex.LOFOELMBDBM));
			}
		}
		RankFilterIds.Sort();
		BOMKOOIKIEL = new List<DMCIOPEEOME>();
		int num2 = 0;
		string bKEKLECCHAF = HOMJKCMHFCE.OEFJKLGKDEC(80044);
		BOMKOOIKIEL.Add(new DMCIOPEEOME(num2++, bKEKLECCHAF, 0));
		foreach (int rankFilterId in RankFilterIds)
		{
			BOMKOOIKIEL.Add(new DMCIOPEEOME(num2++, dictionary.get_Item(rankFilterId), rankFilterId));
		}
		CEONKPCCCBO.FONNLIJLBFE(0, BOMKOOIKIEL);
	}

	public bool KMHDKDNCBOG(CNMMKFNGAMN GFOFAFBDNJA)
	{
		if (GFOFAFBDNJA == null)
		{
			return false;
		}
		return CEONKPCCCBO.ENAIADAGBCM(1, (int)GFOFAFBDNJA.MICLJJNHJEA);
	}

	public void MENJEOIAHBA()
	{
		IDNGMMOIAKB.Clear();
		for (int i = 0; i < LKPKEOCIFAI.AKBPJDNDBLC.Count; i++)
		{
			CNMMKFNGAMN dataByIndex = LKPKEOCIFAI.AKBPJDNDBLC.GetDataByIndex(i);
			if (dataByIndex.PAPJDGEPNMB == (uint)PGEDEBJAKGP)
			{
				OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(dataByIndex.OIAPNLFMIFI);
				IDNGMMOIAKB.Add(dataById.LLHOLOLDGHL);
			}
		}
		KMMOJFPENHL.Clear();
		for (int j = 0; j < LKPKEOCIFAI.AKBPJDNDBLC.Count; j++)
		{
			CNMMKFNGAMN dataByIndex2 = LKPKEOCIFAI.AKBPJDNDBLC.GetDataByIndex(j);
			if (dataByIndex2.PAPJDGEPNMB == (uint)PGEDEBJAKGP)
			{
				KMMOJFPENHL.Add((int)dataByIndex2.MICLJJNHJEA);
			}
		}
	}

	public override void MPCNKJNKGOL()
	{
		base.MPCNKJNKGOL();
		HCOCGOIINMC = new List<CELIGHEOLLK>();
		foreach (MAGCFCKBADL value in Enum.GetValues(typeof(MAGCFCKBADL)))
		{
			HCOCGOIINMC.Add(new CELIGHEOLLK
			{
				BJHIGAPDGBP = (int)value,
				MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC((int)value)
			});
		}
		OBIBHNGNHKN();
		AENOHOOAJKC();
	}

	public override object FNOOFEDENDP()
	{
		return MFODPBEJEBD;
	}
}
