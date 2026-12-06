using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;

public class ComScreenItemV2WorldBossChrSupport : ComScreenItemV2
{
	public enum BDNENPADOJI
	{
		Default = 570205,
		Score
	}

	[CompilerGenerated]
	private sealed class FABMMBAMCHD
	{
		public uint voteId;

		public ComScreenItemV2WorldBossChrSupport _003C_003E4__this;

		public FABMMBAMCHD()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal int MBEKCPOKIHE(MBMALCLKELO a, MBMALCLKELO b)
		{
			uint num = a.IHCHOJFOAAJ;
			uint num2 = b.IHCHOJFOAAJ;
			if (num == voteId || num2 == voteId)
			{
				if (num != voteId)
				{
					return 1;
				}
				return -1;
			}
			MBMALCLKELO dataById = LKPKEOCIFAI.FJGKDEHCBJB.GetDataById(num);
			MBMALCLKELO dataById2 = LKPKEOCIFAI.FJGKDEHCBJB.GetDataById(num2);
			int num3 = dataById.CJNEODFGAGP.CompareTo(dataById2.CJNEODFGAGP);
			if (num3 != 0)
			{
				return num3;
			}
			return num.CompareTo(num2);
		}

		internal int PBJKOBGNEMH(MBMALCLKELO a, MBMALCLKELO b)
		{
			uint num = a.IHCHOJFOAAJ;
			uint num2 = b.IHCHOJFOAAJ;
			if (num == voteId || num2 == voteId)
			{
				if (num != voteId)
				{
					return 1;
				}
				return -1;
			}
			MBMALCLKELO dataById = LKPKEOCIFAI.FJGKDEHCBJB.GetDataById(num);
			int num3 = LKPKEOCIFAI.FJGKDEHCBJB.GetDataById(num2).CJNEODFGAGP.CompareTo(dataById.CJNEODFGAGP);
			if (num3 != 0)
			{
				return num3;
			}
			return num2.CompareTo(num);
		}

		internal int NOAGNMKDFGI(MBMALCLKELO a, MBMALCLKELO b)
		{
			uint num = a.IHCHOJFOAAJ;
			uint num2 = b.IHCHOJFOAAJ;
			if (num == voteId || num2 == voteId)
			{
				if (num != voteId)
				{
					return 1;
				}
				return -1;
			}
			uint num3 = _003C_003E4__this.EPCHDJCAGPB(num);
			uint num4 = _003C_003E4__this.EPCHDJCAGPB(num2);
			if (num3 != num4)
			{
				return num3.CompareTo(num4);
			}
			ulong num5 = _003C_003E4__this.ENDALHAEANF(num);
			ulong num6 = _003C_003E4__this.ENDALHAEANF(num2);
			if (num5 != num6)
			{
				return num6.CompareTo(num5);
			}
			MBMALCLKELO dataById = LKPKEOCIFAI.FJGKDEHCBJB.GetDataById(num);
			MBMALCLKELO dataById2 = LKPKEOCIFAI.FJGKDEHCBJB.GetDataById(num2);
			int num7 = dataById.CJNEODFGAGP.CompareTo(dataById2.CJNEODFGAGP);
			if (num7 != 0)
			{
				return num7;
			}
			return num.CompareTo(num2);
		}

		internal int NMGLGHCLFIO(MBMALCLKELO a, MBMALCLKELO b)
		{
			uint num = a.IHCHOJFOAAJ;
			uint num2 = b.IHCHOJFOAAJ;
			if (num == voteId || num2 == voteId)
			{
				if (num != voteId)
				{
					return 1;
				}
				return -1;
			}
			uint num3 = _003C_003E4__this.EPCHDJCAGPB(num);
			uint num4 = _003C_003E4__this.EPCHDJCAGPB(num2);
			if (num3 != num4)
			{
				return num4.CompareTo(num3);
			}
			ulong num5 = _003C_003E4__this.ENDALHAEANF(num);
			ulong num6 = _003C_003E4__this.ENDALHAEANF(num2);
			if (num5 != num6)
			{
				return num5.CompareTo(num6);
			}
			MBMALCLKELO dataById = LKPKEOCIFAI.FJGKDEHCBJB.GetDataById(num);
			int num7 = LKPKEOCIFAI.FJGKDEHCBJB.GetDataById(num2).CJNEODFGAGP.CompareTo(dataById.CJNEODFGAGP);
			if (num7 != 0)
			{
				return num7;
			}
			return num2.CompareTo(num);
		}
	}

	private List<MBMALCLKELO> GIINEABDHFE;

	protected List<MBMALCLKELO> JLJELMJKIPI;

	private uint LNELHJPOFHG;

	private List<CELIGHEOLLK> IJFDDIHHJAI;

	public override string APPKJGCOPBM => "SortType_WorldBossChrSupport";

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		base.ELJBEGGFCNM(JPFCMHEDDEJ);
		GIINEABDHFE = (List<MBMALCLKELO>)JPFCMHEDDEJ;
		JLJELMJKIPI = GIINEABDHFE;
		LGCNDICBEGJ();
	}

	public override void KAPHEOOPLNA(int IMBDBDFDNLH)
	{
		if (!FOMGBOIBOGC(APPKJGCOPBM))
		{
			PGCDLFJOLEL.JLMFMPLFJFL(APPKJGCOPBM, IMBDBDFDNLH);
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

	public override void MPCNKJNKGOL()
	{
		base.MPCNKJNKGOL();
		IJFDDIHHJAI = new List<CELIGHEOLLK>();
		foreach (BDNENPADOJI value in Enum.GetValues(typeof(BDNENPADOJI)))
		{
			IJFDDIHHJAI.Add(new CELIGHEOLLK
			{
				BJHIGAPDGBP = (int)value,
				MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC((int)value)
			});
		}
		HDOBCLLKPOF(DOPNDNCHIAB: false);
		OBIBHNGNHKN();
	}

	public override void CJEKKEPDMHJ()
	{
		CELIGHEOLLK cELIGHEOLLK = IJFDDIHHJAI.get_Item(0);
		SortId = cELIGHEOLLK.BJHIGAPDGBP;
		OIBPFMIJDFM(cELIGHEOLLK);
		LGCNDICBEGJ();
	}

	private ulong ENDALHAEANF(uint IODEHIBODGP)
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0x78*/;
	}

	public override object FNOOFEDENDP()
	{
		return JLJELMJKIPI;
	}

	public ComScreenItemV2WorldBossChrSupport()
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

	public override void AMKMDIKFMGE(object LCHDHKPOFMB)
	{
		LNELHJPOFHG = (uint)LCHDHKPOFMB;
		MPCNKJNKGOL();
		AIKOOBOIANL();
	}

	public override void LGCNDICBEGJ()
	{
		FABMMBAMCHD CS_0024_003C_003E8__locals24 = new FABMMBAMCHD();
		CS_0024_003C_003E8__locals24._003C_003E4__this = this;
		if (SortId == 0 || JLJELMJKIPI == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals24.voteId = Singleton<BNDNAEHHCIL>.Instance.IHMNLGKIEFI(LNELHJPOFHG);
		CS_0024_003C_003E8__locals24.voteId = Singleton<JPNCPBHPNLA>.Instance.EBKECMLHDEK(CS_0024_003C_003E8__locals24.voteId);
		if (!IsReverse)
		{
			switch ((BDNENPADOJI)SortId)
			{
			case BDNENPADOJI.Default:
				JLJELMJKIPI.Sort((MBMALCLKELO a, MBMALCLKELO b) =>
				{
					uint num = a.IHCHOJFOAAJ;
					uint num2 = b.IHCHOJFOAAJ;
					if (num == CS_0024_003C_003E8__locals24.voteId || num2 == CS_0024_003C_003E8__locals24.voteId)
					{
						if (num != CS_0024_003C_003E8__locals24.voteId)
						{
							return 1;
						}
						return -1;
					}
					MBMALCLKELO dataById = LKPKEOCIFAI.FJGKDEHCBJB.GetDataById(num);
					MBMALCLKELO dataById2 = LKPKEOCIFAI.FJGKDEHCBJB.GetDataById(num2);
					int num3 = dataById.CJNEODFGAGP.CompareTo(dataById2.CJNEODFGAGP);
					return (num3 != 0) ? num3 : num.CompareTo(num2);
				});
				break;
			case BDNENPADOJI.Score:
				JLJELMJKIPI.Sort((MBMALCLKELO a, MBMALCLKELO b) =>
				{
					uint num = a.IHCHOJFOAAJ;
					uint num2 = b.IHCHOJFOAAJ;
					if (num == CS_0024_003C_003E8__locals24.voteId || num2 == CS_0024_003C_003E8__locals24.voteId)
					{
						if (num != CS_0024_003C_003E8__locals24.voteId)
						{
							return 1;
						}
						return -1;
					}
					uint num3 = CS_0024_003C_003E8__locals24._003C_003E4__this.EPCHDJCAGPB(num);
					uint num4 = CS_0024_003C_003E8__locals24._003C_003E4__this.EPCHDJCAGPB(num2);
					if (num3 != num4)
					{
						return num3.CompareTo(num4);
					}
					ulong num5 = CS_0024_003C_003E8__locals24._003C_003E4__this.ENDALHAEANF(num);
					ulong num6 = CS_0024_003C_003E8__locals24._003C_003E4__this.ENDALHAEANF(num2);
					if (num5 != num6)
					{
						return num6.CompareTo(num5);
					}
					MBMALCLKELO dataById = LKPKEOCIFAI.FJGKDEHCBJB.GetDataById(num);
					MBMALCLKELO dataById2 = LKPKEOCIFAI.FJGKDEHCBJB.GetDataById(num2);
					int num7 = dataById.CJNEODFGAGP.CompareTo(dataById2.CJNEODFGAGP);
					return (num7 != 0) ? num7 : num.CompareTo(num2);
				});
				break;
			}
			return;
		}
		switch ((BDNENPADOJI)SortId)
		{
		case BDNENPADOJI.Default:
			JLJELMJKIPI.Sort((MBMALCLKELO a, MBMALCLKELO b) =>
			{
				uint num = a.IHCHOJFOAAJ;
				uint num2 = b.IHCHOJFOAAJ;
				if (num == CS_0024_003C_003E8__locals24.voteId || num2 == CS_0024_003C_003E8__locals24.voteId)
				{
					if (num != CS_0024_003C_003E8__locals24.voteId)
					{
						return 1;
					}
					return -1;
				}
				MBMALCLKELO dataById = LKPKEOCIFAI.FJGKDEHCBJB.GetDataById(num);
				int num3 = LKPKEOCIFAI.FJGKDEHCBJB.GetDataById(num2).CJNEODFGAGP.CompareTo(dataById.CJNEODFGAGP);
				return (num3 != 0) ? num3 : num2.CompareTo(num);
			});
			break;
		case BDNENPADOJI.Score:
			JLJELMJKIPI.Sort((MBMALCLKELO a, MBMALCLKELO b) =>
			{
				uint num = a.IHCHOJFOAAJ;
				uint num2 = b.IHCHOJFOAAJ;
				if (num == CS_0024_003C_003E8__locals24.voteId || num2 == CS_0024_003C_003E8__locals24.voteId)
				{
					if (num != CS_0024_003C_003E8__locals24.voteId)
					{
						return 1;
					}
					return -1;
				}
				uint num3 = CS_0024_003C_003E8__locals24._003C_003E4__this.EPCHDJCAGPB(num);
				uint num4 = CS_0024_003C_003E8__locals24._003C_003E4__this.EPCHDJCAGPB(num2);
				if (num3 != num4)
				{
					return num4.CompareTo(num3);
				}
				ulong num5 = CS_0024_003C_003E8__locals24._003C_003E4__this.ENDALHAEANF(num);
				ulong num6 = CS_0024_003C_003E8__locals24._003C_003E4__this.ENDALHAEANF(num2);
				if (num5 != num6)
				{
					return num5.CompareTo(num6);
				}
				MBMALCLKELO dataById = LKPKEOCIFAI.FJGKDEHCBJB.GetDataById(num);
				int num7 = LKPKEOCIFAI.FJGKDEHCBJB.GetDataById(num2).CJNEODFGAGP.CompareTo(dataById.CJNEODFGAGP);
				return (num7 != 0) ? num7 : num2.CompareTo(num);
			});
			break;
		}
	}

	public override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
	}

	public static bool FOMGBOIBOGC(string EFBNCCHMFCE)
	{
		if (!string.IsNullOrEmpty(EFBNCCHMFCE))
		{
			for (int i = 0; i < EFBNCCHMFCE.Length; i++)
			{
				if (!char.IsWhiteSpace(EFBNCCHMFCE.get_Chars(i)))
				{
					return false;
				}
			}
		}
		return true;
	}

	public override void AKHPANHMLIF()
	{
		CELIGHEOLLK oIAPNLFMIFI = IJFDDIHHJAI.get_Item(0);
		foreach (CELIGHEOLLK item in IJFDDIHHJAI)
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

	public override void AIKOOBOIANL()
	{
		base.AIKOOBOIANL();
		BFODLAFCLJK();
		foreach (CELIGHEOLLK item in IJFDDIHHJAI)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN(item.BJHIGAPDGBP);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == item.BJHIGAPDGBP);
		}
	}

	public override void OBIBHNGNHKN()
	{
		SortId = PGCDLFJOLEL.OOCOIBFDPPE(APPKJGCOPBM, 570205);
	}

	private uint EPCHDJCAGPB(uint IODEHIBODGP)
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0x78*/;
	}
}
