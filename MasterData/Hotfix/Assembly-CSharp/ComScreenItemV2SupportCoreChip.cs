using System.Collections.Generic;
using GF2.Data;

public class ComScreenItemV2SupportCoreChip : ComScreenItemV2
{
	public enum KOFELEOIFJH
	{
		RankListIndex,
		CoreMainIndex,
		CoreSubIndex
	}

	public enum IMMDIIOMFFH
	{
		Rank = 250048,
		GetTime = 56
	}

	public class FHPPKDNFPMJ : CELIGHEOLLK
	{
		private IMMDIIOMFFH BDCJAKMAIIC;

		public IMMDIIOMFFH IDFOMEDOOAE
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

		public FHPPKDNFPMJ()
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

	private List<GFPDJEOLCMC> BFPFFDAJJBF;

	private List<GFPDJEOLCMC> CGJMMCMDOEJ;

	protected int HGPPPOMEIPE;

	protected int JPOCEPFAEBJ;

	protected int KIBLHPFAMFM;

	protected int NECLHIFKABA;

	protected int BBGNHNLBKPG;

	protected List<FHPPKDNFPMJ> IJFDDIHHJAI = new List<FHPPKDNFPMJ>();

	public override string APPKJGCOPBM => "SupportCoreChipSortType";

	protected void ONNDFDHEBOP()
	{
		if (HGPPPOMEIPE == 0 && JPOCEPFAEBJ == 0 && KIBLHPFAMFM == 0 && NECLHIFKABA == 0 && BBGNHNLBKPG == 0)
		{
			CGJMMCMDOEJ = BFPFFDAJJBF;
			return;
		}
		CGJMMCMDOEJ = new List<GFPDJEOLCMC>();
		foreach (GFPDJEOLCMC item in BFPFFDAJJBF)
		{
			if (HGPILIGPNFE(item))
			{
				CGJMMCMDOEJ.Add(item);
			}
		}
	}

	protected void EBNNCNEKNDH()
	{
		string fGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(823006);
		List<DMCIOPEEOME> list = new List<DMCIOPEEOME>();
		string bKEKLECCHAF = HOMJKCMHFCE.OEFJKLGKDEC(80044);
		list.Add(new DMCIOPEEOME(0, bKEKLECCHAF, 0, GetInstanceID()));
		List<int> list2 = new List<int>();
		foreach (uint item in LKPKEOCIFAI.CMKMBAFGHCP.JIBCFOOFJLB)
		{
			list2.Add((int)item);
		}
		for (int i = 0; i < list2.Count; i++)
		{
			int num = list2.get_Item(i);
			DevelopProperty developProperty = (DevelopProperty)num;
			DOJMNCEFIOO dOJMNCEFIOO = HOMJKCMHFCE.JPIJOIMLAHE(developProperty.ToString());
			list.Add(new DMCIOPEEOME(i + 1, dOJMNCEFIOO.JNBNDPLPCHO.EFBNCCHMFCE, num, GetInstanceID()));
		}
		CEONKPCCCBO.KJMNDLGGJFB(2, list, fGEANDDHBBM);
		CEONKPCCCBO.AFEFMOJEIME(2, 0);
	}

	public override object FNOOFEDENDP()
	{
		return CGJMMCMDOEJ;
	}

	protected void DKILNGCIBIN()
	{
		string fGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(823005);
		List<DMCIOPEEOME> list = new List<DMCIOPEEOME>();
		string bKEKLECCHAF = HOMJKCMHFCE.OEFJKLGKDEC(80044);
		list.Add(new DMCIOPEEOME(0, bKEKLECCHAF, 0, GetInstanceID()));
		List<int> list2 = new List<int>();
		foreach (uint item in LKPKEOCIFAI.CMKMBAFGHCP.DDNHLNIOAKD)
		{
			list2.Add((int)item);
		}
		for (int i = 0; i < list2.Count; i++)
		{
			int num = list2.get_Item(i);
			string bKEKLECCHAF2 = LKPKEOCIFAI.IHHCANLBKJC.GetDataById(num).MJCCJIAMGLI.EFBNCCHMFCE;
			list.Add(new DMCIOPEEOME(i + 1, bKEKLECCHAF2, num, GetInstanceID()));
		}
		CEONKPCCCBO.KJMNDLGGJFB(1, list, fGEANDDHBBM);
		CEONKPCCCBO.AFEFMOJEIME(1, 0);
	}

	public override void AKHPANHMLIF()
	{
		FHPPKDNFPMJ oIAPNLFMIFI = IJFDDIHHJAI.get_Item(0);
		foreach (FHPPKDNFPMJ item in IJFDDIHHJAI)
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

	public override void HEFKDEGEPCJ()
	{
		HGPPPOMEIPE = CEONKPCCCBO.NEIGHNDNDKE(0);
		NECLHIFKABA = CEONKPCCCBO.NEIGHNDNDKE(1);
		BBGNHNLBKPG = CEONKPCCCBO.NEIGHNDNDKE(2);
		ONNDFDHEBOP();
		bool flag = HGPPPOMEIPE != 0 || JPOCEPFAEBJ != 0 || KIBLHPFAMFM != 0 || NECLHIFKABA != 0 || BBGNHNLBKPG != 0;
		FilterId = (flag ? 1 : 0);
		IJHGKFFMLLP(flag, "", DEBDEHJEODA: false);
		LGCNDICBEGJ();
		FIJIBCGDPBJ();
	}

	public override void OBIBHNGNHKN()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF6*/;
	}

	public override void HJGEEPHJFBJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF5*/;
	}

	public override void MPCNKJNKGOL()
	{
		base.MPCNKJNKGOL();
		IsMultipleChoice = true;
		DPIHNDLKBBM();
		OBIBHNGNHKN();
	}

	public override void EAIBEJKLNHH()
	{
		CKDBKBCFCPB();
		DKILNGCIBIN();
		EBNNCNEKNDH();
	}

	protected bool HGPILIGPNFE(GFPDJEOLCMC OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.INPCDELNIBI() == null)
		{
			return false;
		}
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(OIAPNLFMIFI.MCGAGLHLLPG);
		if (oIJFLKHENML == null)
		{
			return false;
		}
		DJLMPMPJEBI dJLMPMPJEBI = OIAPNLFMIFI.BMHDJIOLBML();
		if (dJLMPMPJEBI == null)
		{
			return false;
		}
		bool flag = CEONKPCCCBO.ENAIADAGBCM(0, oIJFLKHENML.IILPPJKCLIO);
		bool flag2 = CEONKPCCCBO.ENAIADAGBCM(1, (int)dJLMPMPJEBI.NLNIODAMACF);
		bool flag3 = false;
		foreach (uint item in LKPKEOCIFAI.CMKMBAFGHCP.JIBCFOOFJLB)
		{
			if (CEONKPCCCBO.ENAIADAGBCM(2, (int)item) && DHCBOKOAOOE.DBCGCFFKLEO(dJLMPMPJEBI.NJAPFKJDJBP, (DevelopProperty)item) != 0)
			{
				flag3 = true;
				break;
			}
		}
		return flag & flag2 & flag3;
	}

	public override void LGCNDICBEGJ()
	{
		if (CGJMMCMDOEJ == null)
		{
			CGJMMCMDOEJ = new List<GFPDJEOLCMC>();
		}
		if (SortId != 0)
		{
			IMMDIIOMFFH sortId = (IMMDIIOMFFH)SortId;
			if (sortId == IMMDIIOMFFH.GetTime)
			{
				CGJMMCMDOEJ.Sort((GFPDJEOLCMC a, GFPDJEOLCMC b) =>
				{
					//IL_000c: Invalid comparison between Unknown and I4
					if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (checked((sbyte)/*Error near IL_0003: Stack underflow*/) != 0)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((int)/*Error near IL_000e: Stack underflow*/ >= -1218955466)
					{
						/*Error: Invalid branch target*/;
					}
					if ((int)/*Error near IL_0013: Stack underflow*/ != 0)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0013: Invalid branch target*/;
				});
			}
			else
			{
				CGJMMCMDOEJ.Sort((GFPDJEOLCMC a, GFPDJEOLCMC b) =>
				{
					//IL_0045: Unknown result type (might be due to invalid IL or missing references)
					//IL_002e: Unknown result type (might be due to invalid IL or missing references)
					//IL_0044: Invalid comparison between Unknown and F8
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error near IL_0002: Unknown opcode: 0xEE*/;
					}
					if (/*Error near IL_0024: Stack underflow*/ == /*Error near IL_0024: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0026: Stack underflow*/ != /*Error near IL_0026: Stack underflow*/)
					{
						if ((int)/*Error near IL_0045: Stack underflow*/ != 0)
						{
							/*Error: Invalid branch target*/;
						}
						_ = /*Error near IL_0046: Stack underflow*/% /*Error near IL_0046: Stack underflow*/;
						/*Error near IL_0046: Unknown opcode: 0xBB*/;
					}
					uint num = (uint)/*Error near IL_0027: Stack underflow*/;
					if (/*Error near IL_0029: Stack underflow*/ > /*Error near IL_0029: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_002e: Stack underflow*/ <= /*Error near IL_002e: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_003F val = /*Error near IL_002f: Stack underflow*/% /*Error near IL_002f: Stack underflow*/;
					if ((int)/*Error near IL_002f: ldarg 50 (out-of-bounds)*/ == 0)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0038: Stack underflow*/ > val)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0038: stloc 3 (out-of-bounds)*/;
					if (/*Error near IL_003e: Stack underflow*/ >= /*Error near IL_003e: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0043: Stack underflow*/ > /*Error near IL_0043: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((double)/*Error near IL_0046: Stack underflow*/ < (double)/*Error near IL_0044: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0046: Unknown opcode: 0xBB*/;
				});
			}
		}
		else
		{
			CGJMMCMDOEJ.Sort((GFPDJEOLCMC a, GFPDJEOLCMC b) =>
			{
				//IL_0028: Invalid comparison between I4 and Unknown
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					if (/*Error near IL_0021: Stack underflow*/ > /*Error near IL_0021: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0025: Stack underflow*/ < /*Error near IL_0021: ldarg 51 (out-of-bounds)*/)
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
				/*Error near IL_0002: Unknown opcode: 0xEF*/;
			});
		}
		if (IsReverse)
		{
			CGJMMCMDOEJ.Reverse();
		}
	}

	public override void MAPDNMHOMOA()
	{
		base.MAPDNMHOMOA();
	}

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		List<GFPDJEOLCMC> collection = JPFCMHEDDEJ as List<GFPDJEOLCMC>;
		BFPFFDAJJBF = new List<GFPDJEOLCMC>(collection);
		CGJMMCMDOEJ = new List<GFPDJEOLCMC>(collection);
	}

	public override void HDEPLPCJLMC()
	{
		base.HDEPLPCJLMC();
		CEONKPCCCBO.AFEFMOJEIME(0, HGPPPOMEIPE);
		CEONKPCCCBO.AFEFMOJEIME(1, NECLHIFKABA);
		CEONKPCCCBO.AFEFMOJEIME(2, BBGNHNLBKPG);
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

	protected virtual void DPIHNDLKBBM()
	{
		IJFDDIHHJAI.Add(new FHPPKDNFPMJ
		{
			IDFOMEDOOAE = IMMDIIOMFFH.Rank,
			MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(250048)
		});
		IJFDDIHHJAI.Add(new FHPPKDNFPMJ
		{
			IDFOMEDOOAE = IMMDIIOMFFH.GetTime,
			MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(56)
		});
	}

	public override void AIKOOBOIANL()
	{
		BFODLAFCLJK();
		foreach (FHPPKDNFPMJ item in IJFDDIHHJAI)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN((int)item.IDFOMEDOOAE);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == (int)item.IDFOMEDOOAE);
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
}
