using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;

public class ComScreenItemV2VoicePlot : ComScreenItemV2
{
	[CompilerGenerated]
	private sealed class OFEFELMLGDC
	{
		public uint loveLevel;

		public OFEFELMLGDC()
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

		internal int CLDIJIOHOIK(NPMNHFOAPPF a, NPMNHFOAPPF b)
		{
			bool flag = loveLevel >= a.CFOCGEJILOI;
			bool flag2 = loveLevel >= b.CFOCGEJILOI;
			if (flag == flag2)
			{
				if (a.OGKIHDKIKKP == b.OGKIHDKIKKP)
				{
					return a.IHCHOJFOAAJ.CompareTo(b.IHCHOJFOAAJ);
				}
				return a.OGKIHDKIKKP.CompareTo(b.OGKIHDKIKKP);
			}
			if (flag)
			{
				return -1;
			}
			return 1;
		}
	}

	private List<NPMNHFOAPPF> BDBNGBPIPFG;

	private RepeatedField<NKGOPMDJPNG> BEFOKAGMHBL;

	private PDHNMMKJDLN JOAOPHOBHPD;

	private Dictionary<uint, int> PONBPIBODMC = new Dictionary<uint, int>
	{
		[1u] = 300048,
		[2u] = 300049,
		[3u] = 300050
	};

	public override string APPKJGCOPBM => "VoicePlotSortType";

	public override void OBIBHNGNHKN()
	{
		SortId = GameSettingConfig.GetInt(APPKJGCOPBM, 300051);
		if (SortId != 300048 && SortId != 300049 && SortId != 300050)
		{
			SortId = 300051;
		}
	}

	public void ANKFABNJIHJ()
	{
	}

	public void KNOPALMOJIA()
	{
		GameSettingConfig.SetInt(APPKJGCOPBM, 300051);
	}

	public override void AIKOOBOIANL()
	{
		base.AIKOOBOIANL();
		foreach (NKGOPMDJPNG item in BEFOKAGMHBL)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN(item.BJHIGAPDGBP);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == item.BJHIGAPDGBP);
			if (SortId == item.BJHIGAPDGBP)
			{
				JOAOPHOBHPD = pDHNMMKJDLN;
			}
		}
	}

	public override void AKHPANHMLIF()
	{
		if (BEFOKAGMHBL.Count <= 0)
		{
			return;
		}
		foreach (NKGOPMDJPNG item in BEFOKAGMHBL)
		{
			if (item.BJHIGAPDGBP == SortId)
			{
				OIBPFMIJDFM(item);
				break;
			}
		}
		base.AKHPANHMLIF();
	}

	public override object FNOOFEDENDP()
	{
		OFEFELMLGDC CS_0024_003C_003E8__locals4 = new OFEFELMLGDC();
		List<NPMNHFOAPPF> list = new List<NPMNHFOAPPF>();
		if (BDBNGBPIPFG == null)
		{
			return list;
		}
		if (SortId == 300051)
		{
			list = BDBNGBPIPFG;
		}
		else
		{
			for (int i = 0; i < BDBNGBPIPFG.Count; i++)
			{
				if (PONBPIBODMC.get_Item(BDBNGBPIPFG.get_Item(i).OGKIHDKIKKP) == SortId)
				{
					list.Add(BDBNGBPIPFG.get_Item(i));
				}
			}
		}
		CS_0024_003C_003E8__locals4.loveLevel = 0u;
		EOICOPLMKAL eOICOPLMKAL = Singleton<CBKFICBBIIB>.Instance.HBIKIDDDINF();
		if (eOICOPLMKAL != null)
		{
			EBOKHIFNPPP dataById = LKPKEOCIFAI.MDMCPGJELFF.GetDataById(eOICOPLMKAL.GNJKHHNHNDO.IKFEJIEOGIP);
			CS_0024_003C_003E8__locals4.loveLevel = dataById.CFOCGEJILOI;
		}
		list.Sort((NPMNHFOAPPF a, NPMNHFOAPPF b) =>
		{
			bool flag = CS_0024_003C_003E8__locals4.loveLevel >= a.CFOCGEJILOI;
			bool flag2 = CS_0024_003C_003E8__locals4.loveLevel >= b.CFOCGEJILOI;
			if (flag == flag2)
			{
				if (a.OGKIHDKIKKP == b.OGKIHDKIKKP)
				{
					return a.IHCHOJFOAAJ.CompareTo(b.IHCHOJFOAAJ);
				}
				return a.OGKIHDKIKKP.CompareTo(b.OGKIHDKIKKP);
			}
			return (!flag) ? 1 : (-1);
		});
		return list;
	}

	public override void MPCNKJNKGOL()
	{
		mBtn_TypeScreen.gameObject.SetActive(value: false);
		OCILDFPDHKJ.gameObject.SetActive(value: false);
		BEFOKAGMHBL = new RepeatedField<NKGOPMDJPNG>();
		if (Singleton<CBKFICBBIIB>.Instance.LPMPMGEDEHC(Singleton<CBKFICBBIIB>.Instance.DKIGAHEKDIH()))
		{
			BEFOKAGMHBL.Add(new NKGOPMDJPNG
			{
				BJHIGAPDGBP = 300048,
				MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(300048)
			});
		}
		BEFOKAGMHBL.Add(new NKGOPMDJPNG
		{
			BJHIGAPDGBP = 300049,
			MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(300049)
		});
		BEFOKAGMHBL.Add(new NKGOPMDJPNG
		{
			BJHIGAPDGBP = 300050,
			MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(300050)
		});
		BEFOKAGMHBL.Add(new NKGOPMDJPNG
		{
			BJHIGAPDGBP = 300051,
			MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(300051)
		});
		OBIBHNGNHKN();
	}

	protected override PDHNMMKJDLN HFAGKGFLKFJ()
	{
		if (BEFOKAGMHBL == null)
		{
			return null;
		}
		return JOAOPHOBHPD;
	}

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		base.ELJBEGGFCNM(JPFCMHEDDEJ);
		BDBNGBPIPFG = (List<NPMNHFOAPPF>)JPFCMHEDDEJ;
	}

	public override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
	}
}
