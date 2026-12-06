using System.Collections.Generic;

public class ComScreenItemV2SupportBaseChip : ComScreenItemV2
{
	public enum DPGEGFDMKFM
	{
		RankListIndex,
		MainAttrIndex,
		ViceAttrIndex
	}

	public enum FANOFPKAGEO
	{
		Rank = 250048,
		GetTime = 56
	}

	public class FDBJCPBJHCG : CELIGHEOLLK
	{
		private FANOFPKAGEO BDCJAKMAIIC;

		public FANOFPKAGEO IDFOMEDOOAE
		{
			get
			{
				return BDCJAKMAIIC;
			}
			set
			{
				BDCJAKMAIIC = value;
				BJHIGAPDGBP = (int)value;
			}
		}

		public FDBJCPBJHCG()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			checked
			{
				_ = (byte)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Read out of bounds.*/;
			}
		}
	}

	private List<CCACJCMPLPE> BFPFFDAJJBF;

	private List<CCACJCMPLPE> CGJMMCMDOEJ;

	protected int HGPPPOMEIPE;

	protected int KIBLHPFAMFM;

	protected List<FDBJCPBJHCG> IJFDDIHHJAI = new List<FDBJCPBJHCG>();

	public override string APPKJGCOPBM => "SupportBaseChipSortType";

	public override void HEFKDEGEPCJ()
	{
		HGPPPOMEIPE = CEONKPCCCBO.NEIGHNDNDKE(0);
		KIBLHPFAMFM = CEONKPCCCBO.NEIGHNDNDKE(2);
		if (HGPPPOMEIPE == 0 && KIBLHPFAMFM == 0)
		{
			CGJMMCMDOEJ = BFPFFDAJJBF;
		}
		else
		{
			CGJMMCMDOEJ = new List<CCACJCMPLPE>();
			foreach (CCACJCMPLPE item in BFPFFDAJJBF)
			{
				if (DMFGNMKMCIE(item))
				{
					CGJMMCMDOEJ.Add(item);
				}
			}
		}
		bool flag = HGPPPOMEIPE != 0 || KIBLHPFAMFM != 0;
		FilterId = (flag ? 1 : 0);
		IJHGKFFMLLP(flag, "", DEBDEHJEODA: false);
		LGCNDICBEGJ();
		FIJIBCGDPBJ();
	}

	public override void LGCNDICBEGJ()
	{
		if (CGJMMCMDOEJ == null)
		{
			CGJMMCMDOEJ = new List<CCACJCMPLPE>();
		}
		if (SortId != 0)
		{
			FANOFPKAGEO sortId = (FANOFPKAGEO)SortId;
			if (sortId == FANOFPKAGEO.GetTime)
			{
				CGJMMCMDOEJ.Sort((CCACJCMPLPE a, CCACJCMPLPE b) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xF5*/;
				});
			}
			else
			{
				CGJMMCMDOEJ.Sort((CCACJCMPLPE a, CCACJCMPLPE b) =>
				{
					//IL_0020: Unknown result type (might be due to invalid IL or missing references)
					//IL_002e: Unknown result type (might be due to invalid IL or missing references)
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						_ = (nint)/*Error near IL_0003: Stack underflow*/;
						/*Error near IL_0003: Metadata token must be either a methoddef, memberref or methodspec*/;
					}
					if (/*Error near IL_0020: Stack underflow*/ == /*Error near IL_0020: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0021: Stack underflow*/ % /*Error near IL_0021: Stack underflow*/> /*Error near IL_0021: ldarga 55 (out-of-bounds)*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0029: Stack underflow*/ > /*Error near IL_0025: ldloc 13 (out-of-bounds)*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_002e: Stack underflow*/ < /*Error near IL_002e: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = /*Error near IL_002f: Stack underflow*/% /*Error near IL_002f: Stack underflow*/;
					/*Error near IL_002f: Unknown opcode: 0xF6*/;
				});
			}
		}
		else
		{
			CGJMMCMDOEJ.Sort((CCACJCMPLPE a, CCACJCMPLPE b) =>
			{
				//IL_0028: Invalid comparison between I4 and Unknown
				//IL_0003: Invalid comparison between Unknown and I
				//IL_0020: Unknown result type (might be due to invalid IL or missing references)
				//IL_0028: Invalid comparison between I4 and Unknown
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					if (/*Error near IL_0021: Stack underflow*/ > /*Error near IL_0021: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0025: Stack underflow*/ < /*Error near IL_0021: ldarga 51 (out-of-bounds)*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (7 <= (int)/*Error near IL_0026: ldarg 61 (out-of-bounds)*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = (long)/*Error near IL_002b: Stack underflow*/;
					_ = 8;
					/*Error: End of method reached without returning.*/;
				}
				if ((nint)/*Error near IL_0005: Stack underflow*/ >= (nint)/*Error near IL_0003: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_000a: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (4294967252u >= 13110u)
				{
					/*Error: Invalid branch target*/;
				}
				int num = (int)/*Error near IL_0019: Stack underflow*/;
				if (/*Error near IL_001b: Stack underflow*/ <= /*Error near IL_001b: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_001d: Stack underflow*/ != /*Error near IL_001d: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0020: Stack underflow*/ != /*Error near IL_0020: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0021: Stack underflow*/ / /*Error near IL_0021: Stack underflow*/< /*Error near IL_0021: ldarga 51 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (7 <= (int)/*Error near IL_0026: ldarg 61 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = (long)/*Error near IL_002b: Stack underflow*/;
				_ = 8;
				/*Error: End of method reached without returning.*/;
			});
		}
		if (IsReverse)
		{
			CGJMMCMDOEJ.Reverse();
		}
	}

	public override void AKHPANHMLIF()
	{
		FDBJCPBJHCG oIAPNLFMIFI = IJFDDIHHJAI.get_Item(0);
		foreach (FDBJCPBJHCG item in IJFDDIHHJAI)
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

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		BFPFFDAJJBF = new List<CCACJCMPLPE>((List<CCACJCMPLPE>)JPFCMHEDDEJ);
		CGJMMCMDOEJ = new List<CCACJCMPLPE>((List<CCACJCMPLPE>)JPFCMHEDDEJ);
	}

	public override void AIKOOBOIANL()
	{
		BFODLAFCLJK();
		foreach (FDBJCPBJHCG item in IJFDDIHHJAI)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN((int)item.IDFOMEDOOAE);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == (int)item.IDFOMEDOOAE);
		}
	}

	public override void OBIBHNGNHKN()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF6*/;
	}

	public override void HDEPLPCJLMC()
	{
		base.HDEPLPCJLMC();
		CEONKPCCCBO.AFEFMOJEIME(0, HGPPPOMEIPE);
		CEONKPCCCBO.AFEFMOJEIME(2, KIBLHPFAMFM);
	}

	public override object FNOOFEDENDP()
	{
		return CGJMMCMDOEJ;
	}

	protected virtual void DPIHNDLKBBM()
	{
		IJFDDIHHJAI.Add(new FDBJCPBJHCG
		{
			IDFOMEDOOAE = FANOFPKAGEO.Rank,
			MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(250048)
		});
		IJFDDIHHJAI.Add(new FDBJCPBJHCG
		{
			IDFOMEDOOAE = FANOFPKAGEO.GetTime,
			MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(56)
		});
	}

	public override void HJGEEPHJFBJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF5*/;
	}

	protected bool DMFGNMKMCIE(CCACJCMPLPE OIAPNLFMIFI)
	{
		KJJCMBGPOAE kJJCMBGPOAE = OIAPNLFMIFI.INPCDELNIBI();
		if (kJJCMBGPOAE == null)
		{
			return false;
		}
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(OIAPNLFMIFI.MCGAGLHLLPG);
		if (oIJFLKHENML == null)
		{
			return false;
		}
		bool flag = CEONKPCCCBO.ENAIADAGBCM(0, oIJFLKHENML.IILPPJKCLIO);
		bool flag2 = KIBLHPFAMFM == 0;
		for (int i = 0; i < OIAPNLFMIFI.GGHLAMLOCNK.Count; i++)
		{
			int num = i + 1;
			if (num != kJJCMBGPOAE.IBLMIIKGGJM && OIAPNLFMIFI.GGHLAMLOCNK[i] != 0 && CEONKPCCCBO.ENAIADAGBCM(2, num))
			{
				flag2 = true;
				break;
			}
		}
		return flag & flag2;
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

	protected void DIMBNFJMLEM()
	{
		string fGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(823004);
		List<DMCIOPEEOME> list = new List<DMCIOPEEOME>();
		string bKEKLECCHAF = HOMJKCMHFCE.OEFJKLGKDEC(80044);
		list.Add(new DMCIOPEEOME(0, bKEKLECCHAF, 0, GetInstanceID()));
		List<int> list2 = new List<int>();
		foreach (LFAMKCIBPJF item in LKPKEOCIFAI.JEDKDPFBHDJ.GetList())
		{
			list2.Add((int)item.IHCHOJFOAAJ);
		}
		for (int i = 0; i < list2.Count; i++)
		{
			int num = list2.get_Item(i);
			string bKEKLECCHAF2 = LKPKEOCIFAI.JEDKDPFBHDJ.GetDataById(num).MOLMKCBPIAH.EFBNCCHMFCE;
			list.Add(new DMCIOPEEOME(i + 1, bKEKLECCHAF2, num, GetInstanceID()));
		}
		CEONKPCCCBO.KJMNDLGGJFB(2, list, fGEANDDHBBM);
		CEONKPCCCBO.AFEFMOJEIME(2, 0);
	}

	protected void CKDBKBCFCPB()
	{
		string fGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(250048);
		List<int> list = new List<int>();
		foreach (DJOBJEPIONA item in LKPKEOCIFAI.CMCNJMOHNEO.GetList())
		{
			list.Add((int)item.IHCHOJFOAAJ);
		}
		List<DMCIOPEEOME> list2 = new List<DMCIOPEEOME>();
		string bKEKLECCHAF = HOMJKCMHFCE.OEFJKLGKDEC(80044);
		list2.Add(new DMCIOPEEOME(0, bKEKLECCHAF, 0, GetInstanceID()));
		for (int i = 0; i < list.Count; i++)
		{
			int num = list.get_Item(i);
			string bKEKLECCHAF2 = HOMJKCMHFCE.OEFJKLGKDEC(250042 + num);
			list2.Add(new DMCIOPEEOME(i + 1, bKEKLECCHAF2, num, GetInstanceID()));
		}
		CEONKPCCCBO.KJMNDLGGJFB(0, list2, fGEANDDHBBM);
		CEONKPCCCBO.AFEFMOJEIME(0, 0);
	}

	public override void EAIBEJKLNHH()
	{
		CKDBKBCFCPB();
		DIMBNFJMLEM();
	}

	public override void MPCNKJNKGOL()
	{
		base.MPCNKJNKGOL();
		IsMultipleChoice = true;
		DPIHNDLKBBM();
		OBIBHNGNHKN();
	}
}
