using System.Collections.Generic;
using GF2.Data;

public class ComScreenItemV2SupportChip : ComScreenItemV2
{
	public enum NLGHGLEMDPE
	{
		RankListIndex,
		MainAttrIndex,
		ViceAttrIndex,
		CoreMainIndex,
		CoreSubIndex
	}

	public enum FONKNJALDKO
	{
		Rank = 250048,
		GetTime = 56,
		Rank3 = 398062,
		Rank4 = 398063,
		Rank5 = 398064
	}

	public class OBIJJIOKNNN
	{
		public List<CCACJCMPLPE> ADOJKENBDPO;

		public List<GFPDJEOLCMC> GDDOBNLKFIG;

		public OBIJJIOKNNN()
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
	}

	public class IGAJHCKHGMA : CELIGHEOLLK
	{
		private FONKNJALDKO BDCJAKMAIIC;

		public FONKNJALDKO IDFOMEDOOAE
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

		public IGAJHCKHGMA()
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

	protected OBIJJIOKNNN BFPFFDAJJBF;

	protected OBIJJIOKNNN CGJMMCMDOEJ;

	protected int HGPPPOMEIPE;

	protected int JPOCEPFAEBJ;

	protected int KIBLHPFAMFM;

	protected int NECLHIFKABA;

	protected int BBGNHNLBKPG;

	private bool EGKOAIJNJEM;

	private bool JNEMDHDEKNP;

	protected List<IGAJHCKHGMA> IJFDDIHHJAI = new List<IGAJHCKHGMA>();

	public override string APPKJGCOPBM => "SupportChipSortType";

	protected void LIDKKGBDAHF()
	{
		if (!EGKOAIJNJEM)
		{
			return;
		}
		string fGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(823003);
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
		CEONKPCCCBO.KJMNDLGGJFB(1, list, fGEANDDHBBM);
		CEONKPCCCBO.AFEFMOJEIME(1, 0);
	}

	protected void DKILNGCIBIN()
	{
		if (!JNEMDHDEKNP)
		{
			return;
		}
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
		CEONKPCCCBO.KJMNDLGGJFB(3, list, fGEANDDHBBM);
		CEONKPCCCBO.AFEFMOJEIME(3, 0);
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
		bool flag2 = CEONKPCCCBO.ENAIADAGBCM(3, (int)dJLMPMPJEBI.NLNIODAMACF);
		bool flag3 = false;
		foreach (uint item in LKPKEOCIFAI.CMKMBAFGHCP.JIBCFOOFJLB)
		{
			if (CEONKPCCCBO.ENAIADAGBCM(4, (int)item) && DHCBOKOAOOE.DBCGCFFKLEO(dJLMPMPJEBI.NJAPFKJDJBP, (DevelopProperty)item) != 0)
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
			CGJMMCMDOEJ = new OBIJJIOKNNN
			{
				ADOJKENBDPO = new List<CCACJCMPLPE>(),
				GDDOBNLKFIG = new List<GFPDJEOLCMC>()
			};
		}
		if (SortId != 0)
		{
			FONKNJALDKO sortId = (FONKNJALDKO)SortId;
			if (sortId == FONKNJALDKO.GetTime)
			{
				if (EGKOAIJNJEM)
				{
					CGJMMCMDOEJ.ADOJKENBDPO?.Sort((CCACJCMPLPE a, CCACJCMPLPE b) =>
					{
						if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error near IL_0002: Unknown opcode: 0xF5*/;
					});
				}
				if (JNEMDHDEKNP)
				{
					CGJMMCMDOEJ.GDDOBNLKFIG?.Sort((GFPDJEOLCMC a, GFPDJEOLCMC b) =>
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
			}
			else
			{
				if (EGKOAIJNJEM)
				{
					CGJMMCMDOEJ.ADOJKENBDPO?.Sort((CCACJCMPLPE a, CCACJCMPLPE b) =>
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
				if (JNEMDHDEKNP)
				{
					CGJMMCMDOEJ.GDDOBNLKFIG?.Sort((GFPDJEOLCMC a, GFPDJEOLCMC b) =>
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
		}
		else
		{
			if (EGKOAIJNJEM)
			{
				CGJMMCMDOEJ.ADOJKENBDPO?.Sort((CCACJCMPLPE a, CCACJCMPLPE b) =>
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
			if (JNEMDHDEKNP)
			{
				CGJMMCMDOEJ.GDDOBNLKFIG?.Sort((GFPDJEOLCMC a, GFPDJEOLCMC b) =>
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
		}
		if (IsReverse)
		{
			if (EGKOAIJNJEM)
			{
				CGJMMCMDOEJ.ADOJKENBDPO?.Reverse();
			}
			if (JNEMDHDEKNP)
			{
				CGJMMCMDOEJ.GDDOBNLKFIG?.Reverse();
			}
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
		bool flag2 = CEONKPCCCBO.ENAIADAGBCM(1, (int)kJJCMBGPOAE.IBLMIIKGGJM);
		bool flag3 = KIBLHPFAMFM == 0;
		for (int i = 0; i < OIAPNLFMIFI.GGHLAMLOCNK.Count; i++)
		{
			int num = i + 1;
			if (num != kJJCMBGPOAE.IBLMIIKGGJM && OIAPNLFMIFI.GGHLAMLOCNK[i] != 0 && CEONKPCCCBO.ENAIADAGBCM(2, num))
			{
				flag3 = true;
				break;
			}
		}
		return flag & flag2 & flag3;
	}

	public override void HDEPLPCJLMC()
	{
		base.HDEPLPCJLMC();
		CEONKPCCCBO.AFEFMOJEIME(0, HGPPPOMEIPE);
		CEONKPCCCBO.AFEFMOJEIME(1, JPOCEPFAEBJ);
		CEONKPCCCBO.AFEFMOJEIME(2, KIBLHPFAMFM);
		CEONKPCCCBO.AFEFMOJEIME(3, NECLHIFKABA);
		CEONKPCCCBO.AFEFMOJEIME(4, BBGNHNLBKPG);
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

	public override void HEFKDEGEPCJ()
	{
		HGPPPOMEIPE = CEONKPCCCBO.NEIGHNDNDKE(0);
		JPOCEPFAEBJ = CEONKPCCCBO.NEIGHNDNDKE(1);
		KIBLHPFAMFM = CEONKPCCCBO.NEIGHNDNDKE(2);
		NECLHIFKABA = CEONKPCCCBO.NEIGHNDNDKE(3);
		BBGNHNLBKPG = CEONKPCCCBO.NEIGHNDNDKE(4);
		ONNDFDHEBOP();
		bool flag = HGPPPOMEIPE != 0 || JPOCEPFAEBJ != 0 || KIBLHPFAMFM != 0 || NECLHIFKABA != 0 || BBGNHNLBKPG != 0;
		FilterId = (flag ? 1 : 0);
		IJHGKFFMLLP(flag, "", DEBDEHJEODA: false);
		LGCNDICBEGJ();
		FIJIBCGDPBJ();
	}

	public override void AIKOOBOIANL()
	{
		BFODLAFCLJK();
		foreach (IGAJHCKHGMA item in IJFDDIHHJAI)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN((int)item.IDFOMEDOOAE);
			pDHNMMKJDLN.MHCBHMHCEJC(item.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == (int)item.IDFOMEDOOAE);
		}
	}

	public override void EAIBEJKLNHH()
	{
		CKDBKBCFCPB();
		LIDKKGBDAHF();
		DIMBNFJMLEM();
		DKILNGCIBIN();
		EBNNCNEKNDH();
	}

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		OBIJJIOKNNN oBIJJIOKNNN = JPFCMHEDDEJ as OBIJJIOKNNN;
		BFPFFDAJJBF = new OBIJJIOKNNN();
		if (oBIJJIOKNNN.ADOJKENBDPO == null)
		{
			EGKOAIJNJEM = false;
			BFPFFDAJJBF.ADOJKENBDPO = new List<CCACJCMPLPE>();
		}
		else
		{
			EGKOAIJNJEM = true;
			BFPFFDAJJBF.ADOJKENBDPO = new List<CCACJCMPLPE>(oBIJJIOKNNN.ADOJKENBDPO);
		}
		if (oBIJJIOKNNN.GDDOBNLKFIG == null)
		{
			JNEMDHDEKNP = false;
			BFPFFDAJJBF.GDDOBNLKFIG = new List<GFPDJEOLCMC>();
		}
		else
		{
			JNEMDHDEKNP = true;
			BFPFFDAJJBF.GDDOBNLKFIG = new List<GFPDJEOLCMC>(oBIJJIOKNNN.GDDOBNLKFIG);
		}
		CGJMMCMDOEJ = new OBIJJIOKNNN
		{
			ADOJKENBDPO = new List<CCACJCMPLPE>(BFPFFDAJJBF.ADOJKENBDPO),
			GDDOBNLKFIG = new List<GFPDJEOLCMC>(BFPFFDAJJBF.GDDOBNLKFIG)
		};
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

	protected void ONNDFDHEBOP()
	{
		if (HGPPPOMEIPE == 0 && JPOCEPFAEBJ == 0 && KIBLHPFAMFM == 0 && NECLHIFKABA == 0 && BBGNHNLBKPG == 0)
		{
			CGJMMCMDOEJ = BFPFFDAJJBF;
			return;
		}
		CGJMMCMDOEJ = new OBIJJIOKNNN
		{
			ADOJKENBDPO = new List<CCACJCMPLPE>(),
			GDDOBNLKFIG = new List<GFPDJEOLCMC>()
		};
		if (EGKOAIJNJEM)
		{
			foreach (CCACJCMPLPE item in BFPFFDAJJBF.ADOJKENBDPO)
			{
				if (DMFGNMKMCIE(item))
				{
					CGJMMCMDOEJ.ADOJKENBDPO.Add(item);
				}
			}
		}
		if (!JNEMDHDEKNP)
		{
			return;
		}
		foreach (GFPDJEOLCMC item2 in BFPFFDAJJBF.GDDOBNLKFIG)
		{
			if (HGPILIGPNFE(item2))
			{
				CGJMMCMDOEJ.GDDOBNLKFIG.Add(item2);
			}
		}
	}

	protected void EBNNCNEKNDH()
	{
		if (!JNEMDHDEKNP)
		{
			return;
		}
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
		CEONKPCCCBO.KJMNDLGGJFB(4, list, fGEANDDHBBM);
		CEONKPCCCBO.AFEFMOJEIME(4, 0);
	}

	protected void DIMBNFJMLEM()
	{
		if (!EGKOAIJNJEM)
		{
			return;
		}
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

	public override void MAPDNMHOMOA()
	{
		base.MAPDNMHOMOA();
	}

	public override object FNOOFEDENDP()
	{
		return CGJMMCMDOEJ;
	}

	public override void AKHPANHMLIF()
	{
		IGAJHCKHGMA oIAPNLFMIFI = IJFDDIHHJAI.get_Item(0);
		foreach (IGAJHCKHGMA item in IJFDDIHHJAI)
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

	protected virtual void DPIHNDLKBBM()
	{
		IJFDDIHHJAI.Add(new IGAJHCKHGMA
		{
			IDFOMEDOOAE = FONKNJALDKO.Rank,
			MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(250048)
		});
		IJFDDIHHJAI.Add(new IGAJHCKHGMA
		{
			IDFOMEDOOAE = FONKNJALDKO.GetTime,
			MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(56)
		});
	}

	public override void MPCNKJNKGOL()
	{
		base.MPCNKJNKGOL();
		IsMultipleChoice = true;
		DPIHNDLKBBM();
		OBIBHNGNHKN();
	}
}
