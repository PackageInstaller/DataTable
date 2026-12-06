using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Playstation.SDKBridge;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IOFLNIBLODN : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class NCMABLNLKAM
	{
		public IOFLNIBLODN _003C_003E4__this;

		public INCOCGJCMFI beforeType;

		public Action _003C_003E9__2;

		internal void PKMEBAMNPAD(int ret)
		{
			if (ret != -1000001)
			{
				return;
			}
			KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL();
			if ((mCCHHLJGDBF != null && mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG != 41058) || _003C_003E4__this.BDMIKEEGEHP)
			{
				return;
			}
			NJOOFBFHBHB nJOOFBFHBHB = new NJOOFBFHBHB(3u, 41058u, 41058u, 4u);
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.PopupPushLog, null, nJOOFBFHBHB);
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.7f, (object obj) =>
			{
				/*Error: ldloca 42 (out-of-bounds)*/;
				/*Error near IL_0002: Unknown opcode: 0xAA*/;
			});
			_003C_003E4__this.IBEHLMFIKAB();
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(new PBAGCMJFFDJ(() =>
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(1158u, null);
				Singleton<MessageSystemEx>.Instance.SendMessage(1183u, null);
				Singleton<MessageSystemEx>.Instance.SendMessage(1184u, null);
				if (beforeType != INCOCGJCMFI.AdvanceOne)
				{
					CBLGHACLOKH.HNNIIOCAMJI = true;
				}
				_003C_003E4__this.ENGADFKMDHK();
			}));
		}

		internal void JIADCMDNMOA()
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1158u, null);
			Singleton<MessageSystemEx>.Instance.SendMessage(1183u, null);
			Singleton<MessageSystemEx>.Instance.SendMessage(1184u, null);
			if (beforeType != INCOCGJCMFI.AdvanceOne)
			{
				CBLGHACLOKH.HNNIIOCAMJI = true;
			}
			_003C_003E4__this.ENGADFKMDHK();
		}

		public NCMABLNLKAM()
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

	private List<NFDIPPMGKBL> ACLFBGENJGO = new List<NFDIPPMGKBL>();

	private List<NFDIPPMGKBL> MKJANMJBAAC = new List<NFDIPPMGKBL>();

	private List<HNPPFPGFFLC> FNHNKMHAAAM = new List<HNPPFPGFFLC>();

	private List<MJHJCPICCOD> CCLEGKNDEEA = new List<MJHJCPICCOD>();

	private List<MJHJCPICCOD> OEPMIONFPNG = new List<MJHJCPICCOD>();

	private List<MJHJCPICCOD> NGDCGLGGOGF = new List<MJHJCPICCOD>();

	private List<DMLIKFIGAAB> FDFCFNEHBIL = new List<DMLIKFIGAAB>();

	private List<NMJDFGLJELF> PJBOHFOEPPA = new List<NMJDFGLJELF>();

	private JDJKFDGCPJN PBGFBDDMCEK;

	private List<GFDHNEMDHEP> NKHBPFLGMDF = new List<GFDHNEMDHEP>();

	private List<GFDHNEMDHEP> KPDIMNECGCP = new List<GFDHNEMDHEP>();

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform KDNLOHNPLBJ;

	private RectTransform NJGNJABMCBC;

	private Component HMFCJOEIOIM;

	private Text DCLHIBHKHKB;

	private Text EHJJHDDOCPM;

	private Text OHNPNPGEJAH;

	private GFButton FEPJJAOFMLJ;

	private GFButton BFDBMABGMFB;

	private Animator IIELBLPBLKC;

	private Animator ECOIADBEELI;

	private Animator KHHIAHEADBK;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private ScrollListChild OAMFBLPDCOF;

	private ScrollListChild CHKACNEFCOL;

	private ScrollListChild EAENLPKCAOP;

	private ScrollListChild NELODOOOEKD;

	private ScrollListChild BGKPDMLOMLM;

	private RectTransform JNPAAFHCKHA;

	private RectTransform KGAPKPOEFLN;

	private RectTransform IADPPFGEKNF;

	private RectTransform JGEBMLPLOBE;

	private RectTransform DDKJEHBNIIB;

	private HIDInputBindPage PJLFIIJCNCL;

	private HIDInputBindPage CNLOMBEILBH;

	private GFPSScrollInput EEJEOCEGFMO;

	private GFPSScrollInput CNGMAHGGFKJ;

	private RectTransform LCJBOPKNICI;

	private Text MBKFGBHFBAO;

	[CompilerGenerated]
	private void KCOBKGFOBKN(HIDInputBindPage BPHHALPPCME)
	{
		EEJEOCEGFMO.enabled = false;
		CNGMAHGGFKJ.enabled = true;
	}

	private void NPFHNMLKDPO(GameObject PJIBLJBPEAO)
	{
		NCMABLNLKAM CS_0024_003C_003E8__locals6 = new NCMABLNLKAM();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.beforeType = Singleton<AFAFONNFOPA>.Instance.OCJNIGJJBJF;
		Singleton<AFAFONNFOPA>.Instance.FOBIBJIIIBH(INCOCGJCMFI.AdvanceTwo, (int ret) =>
		{
			if (ret == -1000001)
			{
				KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL();
				if ((mCCHHLJGDBF == null || mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG == 41058) && !CS_0024_003C_003E8__locals6._003C_003E4__this.BDMIKEEGEHP)
				{
					NJOOFBFHBHB nJOOFBFHBHB = new NJOOFBFHBHB(3u, 41058u, 41058u, 4u);
					Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.PopupPushLog, null, nJOOFBFHBHB);
					Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.7f, (object obj) =>
					{
						/*Error: ldloca 42 (out-of-bounds)*/;
						/*Error near IL_0002: Unknown opcode: 0xAA*/;
					});
					CS_0024_003C_003E8__locals6._003C_003E4__this.IBEHLMFIKAB();
					Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(new PBAGCMJFFDJ(() =>
					{
						Singleton<MessageSystemEx>.Instance.SendMessage(1158u, null);
						Singleton<MessageSystemEx>.Instance.SendMessage(1183u, null);
						Singleton<MessageSystemEx>.Instance.SendMessage(1184u, null);
						if (CS_0024_003C_003E8__locals6.beforeType != INCOCGJCMFI.AdvanceOne)
						{
							CBLGHACLOKH.HNNIIOCAMJI = true;
						}
						CS_0024_003C_003E8__locals6._003C_003E4__this.ENGADFKMDHK();
					}));
				}
			}
		}, PBGFBDDMCEK);
	}

	[CompilerGenerated]
	private void DGAOCDJCOGM(HIDInputBindPage BPHHALPPCME)
	{
		CNGMAHGGFKJ.enabled = false;
		EEJEOCEGFMO.enabled = true;
	}

	private void HEGKACIPADM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		IBEHLMFIKAB();
		JJOIBBKCOJP();
	}

	private void ELNDJNFKFON(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	public IOFLNIBLODN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	private void HHCFHJJGPMA()
	{
		uint num = Singleton<AFAFONNFOPA>.Instance.KLKFILKBPDC;
		AMONOMMLEJI dataById = LKPKEOCIFAI.GNFDBMFHKGC.GetDataById(num);
		if (dataById != null)
		{
			MKMCNLGKGJO mKMCNLGKGJO = Singleton<KILGDGPEMBF>.Instance.AHJKCLKLJCJ(EAOCDGOHLLM.PlanFunctionBattlepass);
			if (mKMCNLGKGJO != null)
			{
				DCLHIBHKHKB.text = dataById.JOFALFADDFL.EFBNCCHMFCE;
				_ = Singleton<AFAFONNFOPA>.Instance.OCJNIGJJBJF;
				DKPKAKAEJLO.ODOGCFLNIEM(mKMCNLGKGJO.INGKKACELNO).ToString("yyyy/MM/dd");
				DKPKAKAEJLO.ODOGCFLNIEM(mKMCNLGKGJO.ONICPOLHFEP).ToString("yyyy/MM/dd");
				AHAAANFKJGJ();
				FMGKFHCONNH();
				IBEHLMFIKAB();
			}
		}
	}

	private void ENGADFKMDHK()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void AHAAANFKJGJ()
	{
		for (int i = 0; i < NKHBPFLGMDF.Count; i++)
		{
			DMLIKFIGAAB dMLIKFIGAAB;
			if (i < FDFCFNEHBIL.Count)
			{
				dMLIKFIGAAB = FDFCFNEHBIL.get_Item(i);
			}
			else
			{
				dMLIKFIGAAB = new DMLIKFIGAAB(OAMFBLPDCOF.GHHMGPGKEBD());
				FDFCFNEHBIL.Add(dMLIKFIGAAB);
			}
			dMLIKFIGAAB.PKBKGFGNFBL(NKHBPFLGMDF.get_Item(i));
		}
		for (int j = 0; j < KPDIMNECGCP.Count; j++)
		{
			NMJDFGLJELF nMJDFGLJELF;
			if (j < PJBOHFOEPPA.Count)
			{
				nMJDFGLJELF = PJBOHFOEPPA.get_Item(j);
			}
			else
			{
				nMJDFGLJELF = new NMJDFGLJELF(CHKACNEFCOL.GHHMGPGKEBD());
				PJBOHFOEPPA.Add(nMJDFGLJELF);
			}
			nMJDFGLJELF.PKBKGFGNFBL(KPDIMNECGCP.get_Item(j));
		}
	}

	private void HOHIFCAPLGA(List<HNPPFPGFFLC> NMLMPFEBAHA, uint KOKKEMABOMA, uint KKNJLNOCKJM)
	{
		int num = 0;
		for (int i = 0; i < NMLMPFEBAHA.Count; i++)
		{
			if (NMLMPFEBAHA.get_Item(i).HFECNFHCGGM == KOKKEMABOMA)
			{
				num = NMLMPFEBAHA.get_Item(i).MBDABOECGJH;
				NMLMPFEBAHA.get_Item(i).MBDABOECGJH = (int)(num + KKNJLNOCKJM);
			}
		}
		if (num == 0)
		{
			NMLMPFEBAHA.Add(new HNPPFPGFFLC
			{
				HFECNFHCGGM = (int)KOKKEMABOMA,
				MBDABOECGJH = (int)KKNJLNOCKJM
			});
		}
	}

	private void FMGKFHCONNH()
	{
		LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE((uint)LKPKEOCIFAI.NFHGNKKDPII.IGHEDGIKLDA);
		if (lDLDDKKCPLH != null)
		{
			EHJJHDDOCPM.text = lDLDDKKCPLH.EBPAKPNIJJE();
		}
		JJOIBBKCOJP();
		List<NFDIPPMGKBL> list = HOMJKCMHFCE.JGMJGFMGHIE((int)Singleton<AFAFONNFOPA>.Instance.MBIOLPEPLBM.BJHIGAPDGBP);
		for (int i = 0; i < list.Count; i++)
		{
			NFDIPPMGKBL nFDIPPMGKBL = list.get_Item(i);
			if (nFDIPPMGKBL.LDEGPPKONFJ == 1)
			{
				ACLFBGENJGO.Add(nFDIPPMGKBL);
			}
			else
			{
				MKJANMJBAAC.Add(nFDIPPMGKBL);
			}
		}
		for (int num = (int)Singleton<AFAFONNFOPA>.Instance.MBIOLPEPLBM.BNMOFKOHMOO; num >= 1; num--)
		{
			HOEEDENLMHN dataById = LKPKEOCIFAI.JHLNAJNPAEG.GetDataById(Singleton<AFAFONNFOPA>.Instance.MBIOLPEPLBM.LDEGPPKONFJ * 1000 + num, ignoreEmpty: true);
			if (dataById != null)
			{
				foreach (KeyValuePair<uint, uint> item in dataById.LCMNOPGILLF)
				{
					HOHIFCAPLGA(FNHNKMHAAAM, item.Key, item.Value);
				}
			}
		}
		FNHNKMHAAAM = (from item in FNHNKMHAAAM
			orderby (long)HOMJKCMHFCE.OMFPOKKFHHO(item.HFECNFHCGGM).PAPJDGEPNMB == 8 descending, HOMJKCMHFCE.OMFPOKKFHHO(item.HFECNFHCGGM).IILPPJKCLIO descending
			select item).ThenByDescending((Func<HNPPFPGFFLC, int>)((HNPPFPGFFLC item) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (double)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0x78*/;
		})).ToList();
		for (int num2 = 0; num2 < FNHNKMHAAAM.Count; num2++)
		{
			MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(EAENLPKCAOP.GHHMGPGKEBD());
			mJHJCPICCOD.OEFDOBHINHI((uint)FNHNKMHAAAM.get_Item(num2).HFECNFHCGGM, FNHNKMHAAAM.get_Item(num2).MBDABOECGJH, 0L);
			bool jMIBAFKJDJF = HOMJKCMHFCE.OMFPOKKFHHO((uint)FNHNKMHAAAM.get_Item(num2).HFECNFHCGGM).PAPJDGEPNMB == LGKMAACCKOO.Giftpick.GetHashCode();
			mJHJCPICCOD.EMEKLHGJJBL(jMIBAFKJDJF);
			CCLEGKNDEEA.Add(mJHJCPICCOD);
		}
		for (int num3 = 0; num3 < MKJANMJBAAC.Count; num3++)
		{
			NFDIPPMGKBL nFDIPPMGKBL2 = MKJANMJBAAC.get_Item(num3);
			if (nFDIPPMGKBL2.DHHFGFLMJFF == 0)
			{
				continue;
			}
			MJHJCPICCOD mJHJCPICCOD2 = new MJHJCPICCOD(NELODOOOEKD.GHHMGPGKEBD());
			foreach (KeyValuePair<uint, uint> item2 in nFDIPPMGKBL2.CICBJAGANKJ)
			{
				mJHJCPICCOD2.OEFDOBHINHI(item2.Key, (int)item2.Value, 0L);
				if ((long)HOMJKCMHFCE.OMFPOKKFHHO(item2.Key).NLCEOGLCJCH == 40)
				{
					mJHJCPICCOD2.DAFEIGDONAF(JMIBAFKJDJF: false);
				}
			}
			OEPMIONFPNG.Add(mJHJCPICCOD2);
		}
		for (int num4 = 0; num4 < FNHNKMHAAAM.Count; num4++)
		{
			MJHJCPICCOD mJHJCPICCOD3 = new MJHJCPICCOD(BGKPDMLOMLM.GHHMGPGKEBD());
			mJHJCPICCOD3.OEFDOBHINHI((uint)FNHNKMHAAAM.get_Item(num4).HFECNFHCGGM, FNHNKMHAAAM.get_Item(num4).MBDABOECGJH, 0L);
			bool jMIBAFKJDJF2 = HOMJKCMHFCE.OMFPOKKFHHO((uint)FNHNKMHAAAM.get_Item(num4).HFECNFHCGGM).PAPJDGEPNMB == LGKMAACCKOO.Giftpick.GetHashCode();
			mJHJCPICCOD3.EMEKLHGJJBL(jMIBAFKJDJF2);
			NGDCGLGGOGF.Add(mJHJCPICCOD3);
		}
	}

	[CompilerGenerated]
	private void ALMDCIHAFNE(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO != -1000001)
		{
			return;
		}
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL();
		if ((mCCHHLJGDBF == null || mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG == 41058) && !BDMIKEEGEHP)
		{
			NJOOFBFHBHB nJOOFBFHBHB = new NJOOFBFHBHB(3u, 41058u, 41058u, 4u);
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.PopupPushLog, null, nJOOFBFHBHB);
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.7f, (object obj) =>
			{
				/*Error: ldloca 42 (out-of-bounds)*/;
				/*Error near IL_0002: Unknown opcode: 0xAA*/;
			});
			IBEHLMFIKAB();
			ENGADFKMDHK();
			Singleton<MessageSystemEx>.Instance.SendMessage(1183u, null);
			Singleton<MessageSystemEx>.Instance.SendMessage(1184u, null);
			CBLGHACLOKH.HNNIIOCAMJI = true;
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		GEODFLMPBKA();
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = ELNDJNFKFON;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = CFDDNGDEHAC;
		MHCKECCEIAH.DCCGIKDBLPO(FEPJJAOFMLJ).onClick = GGFOHPBILEN;
		MHCKECCEIAH.DCCGIKDBLPO(BFDBMABGMFB).onClick = NPFHNMLKDPO;
		Singleton<MessageSystemEx>.Instance.AddListener(1158u, HEGKACIPADM);
		NJOOFBFHBHB nJOOFBFHBHB = new NJOOFBFHBHB(3u, 41058u, 41058u, 1u);
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.PopupPushLog, null, nJOOFBFHBHB);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void CFDDNGDEHAC(GameObject PJIBLJBPEAO)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	private void GEODFLMPBKA()
	{
		HOEEDENLMHN hOEEDENLMHN = CBLGHACLOKH.GFFPJINGBPH(Singleton<AFAFONNFOPA>.Instance.KLKFILKBPDC);
		if (hOEEDENLMHN != null)
		{
			foreach (KeyValuePair<uint, uint> item in hOEEDENLMHN.LCMNOPGILLF)
			{
				uint key = item.Key;
				uint value = item.Value;
				NKHBPFLGMDF.Add(new GFDHNEMDHEP
				{
					LHDBHFGNLEJ = OHPJJGCICCD.ShowItem,
					HFECNFHCGGM = key,
					MBDABOECGJH = value
				});
				KPDIMNECGCP.Add(new GFDHNEMDHEP
				{
					LHDBHFGNLEJ = OHPJJGCICCD.ShowItem,
					HFECNFHCGGM = key,
					MBDABOECGJH = value
				});
			}
		}
		string[] array = LKPKEOCIFAI.HJEOEEHIBHG.HMPFDBLNPOG.Split(';');
		uint[] array2 = array[0].Split(',').Select(uint.Parse).ToArray();
		uint[] array3 = array[1].Split(',').Select(uint.Parse).ToArray();
		for (int i = 0; i < array2.Length; i++)
		{
			NKHBPFLGMDF.Add(new GFDHNEMDHEP
			{
				LHDBHFGNLEJ = OHPJJGCICCD.TextDes,
				MOMEFAKPFBL = array2[i]
			});
		}
		for (int j = 0; j < array3.Length; j++)
		{
			KPDIMNECGCP.Add(new GFDHNEMDHEP
			{
				LHDBHFGNLEJ = OHPJJGCICCD.TextDes,
				MOMEFAKPFBL = array3[j],
				BHGPMKAELMK = (j >= array2.Length)
			});
		}
	}

	private void JJOIBBKCOJP()
	{
		INCOCGJCMFI iNCOCGJCMFI = Singleton<AFAFONNFOPA>.Instance.OCJNIGJJBJF;
		PBGFBDDMCEK = null;
		if (iNCOCGJCMFI == INCOCGJCMFI.AdvanceOne)
		{
			LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE((uint)LKPKEOCIFAI.NFHGNKKDPII.KLBCJGMNILB);
			int num = 0;
			if (lDLDDKKCPLH != null && lDLDDKKCPLH.KFLGEBPKECI() == GMALPIDMFKE.DiscountTicket)
			{
				num = 1;
			}
			LCJBOPKNICI.KJKHOEOBEPE(iNCOCGJCMFI != INCOCGJCMFI.AdvanceTwo && num > 0);
			MBKFGBHFBAO.KJKHOEOBEPE(iNCOCGJCMFI != INCOCGJCMFI.AdvanceTwo && num > 0);
			if (num > 0)
			{
				if (lDLDDKKCPLH != null)
				{
					JDJKFDGCPJN jDJKFDGCPJN = lDLDDKKCPLH.HMOKBLLDINC();
					if (jDJKFDGCPJN != null)
					{
						jDJKFDGCPJN.PJFHEMCFMOC = true;
						PBGFBDDMCEK = jDJKFDGCPJN;
						OHNPNPGEJAH.text = jDJKFDGCPJN.IMBGCEDBICP;
						MBKFGBHFBAO.text = jDJKFDGCPJN.PBLEOLLEPFM;
					}
				}
			}
			else if (lDLDDKKCPLH != null)
			{
				OHNPNPGEJAH.text = lDLDDKKCPLH.NPAELKKBLIA();
			}
			return;
		}
		LDLDDKKCPLH lDLDDKKCPLH2 = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE((uint)LKPKEOCIFAI.NFHGNKKDPII.JLAFJELPOHM);
		int num2 = 0;
		if (lDLDDKKCPLH2 != null && lDLDDKKCPLH2.KFLGEBPKECI() == GMALPIDMFKE.DiscountTicket)
		{
			num2 = 1;
		}
		LCJBOPKNICI.KJKHOEOBEPE(iNCOCGJCMFI != INCOCGJCMFI.AdvanceTwo && num2 > 0);
		MBKFGBHFBAO.KJKHOEOBEPE(iNCOCGJCMFI != INCOCGJCMFI.AdvanceTwo && num2 > 0);
		if (num2 > 0)
		{
			if (lDLDDKKCPLH2 != null)
			{
				JDJKFDGCPJN jDJKFDGCPJN2 = lDLDDKKCPLH2.HMOKBLLDINC();
				if (jDJKFDGCPJN2 != null)
				{
					jDJKFDGCPJN2.PJFHEMCFMOC = true;
					PBGFBDDMCEK = jDJKFDGCPJN2;
					OHNPNPGEJAH.text = jDJKFDGCPJN2.IMBGCEDBICP;
					MBKFGBHFBAO.text = jDJKFDGCPJN2.PBLEOLLEPFM;
				}
			}
		}
		else if (lDLDDKKCPLH2 != null)
		{
			OHNPNPGEJAH.text = lDLDDKKCPLH2.NPAELKKBLIA();
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<MessageSystemEx>.Instance.RemoveListener(1158u, HEGKACIPADM);
		PlaystationSDKBridge.IMEHFOJFKKB.MBBJCBGPEMG();
		NJOOFBFHBHB nJOOFBFHBHB = new NJOOFBFHBHB(3u, 41058u, 41058u, 5u);
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.PopupPushLog, null, nJOOFBFHBHB);
		for (int i = 0; i < CCLEGKNDEEA.Count; i++)
		{
			UnityEngine.Object.Destroy(CCLEGKNDEEA.get_Item(i).IGPGPFPFPKL().gameObject);
		}
		for (int j = 0; j < OEPMIONFPNG.Count; j++)
		{
			UnityEngine.Object.Destroy(OEPMIONFPNG.get_Item(j).IGPGPFPFPKL().gameObject);
		}
		for (int k = 0; k < NGDCGLGGOGF.Count; k++)
		{
			UnityEngine.Object.Destroy(NGDCGLGGOGF.get_Item(k).IGPGPFPFPKL().gameObject);
		}
		for (int l = 0; l < FDFCFNEHBIL.Count; l++)
		{
			UnityEngine.Object.Destroy(FDFCFNEHBIL.get_Item(l).IIOABMACGMK.gameObject);
		}
		for (int m = 0; m < PJBOHFOEPPA.Count; m++)
		{
			UnityEngine.Object.Destroy(PJBOHFOEPPA.get_Item(m).IIOABMACGMK.gameObject);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(1158u, null);
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		HHCFHJJGPMA();
		PlaystationSDKBridge.IMEHFOJFKKB.EPJFBEGCNHC(FANGAPKCDGL.Center);
		INCOCGJCMFI iNCOCGJCMFI = Singleton<AFAFONNFOPA>.Instance.OCJNIGJJBJF;
		if (iNCOCGJCMFI == INCOCGJCMFI.Base || iNCOCGJCMFI == INCOCGJCMFI.None)
		{
			EBPOFLJGDIC.JDDIIOKDCEM(DDKJEHBNIIB, IADPPFGEKNF);
			CNGMAHGGFKJ.enabled = false;
			EEJEOCEGFMO.enabled = true;
		}
		else
		{
			EBPOFLJGDIC.JDDIIOKDCEM(DDKJEHBNIIB, JGEBMLPLOBE);
			EEJEOCEGFMO.enabled = false;
			CNGMAHGGFKJ.enabled = true;
		}
		PJLFIIJCNCL.OnSelectAction = (HIDInputBindPage BPHHALPPCME) =>
		{
			CNGMAHGGFKJ.enabled = false;
			EEJEOCEGFMO.enabled = true;
		};
		CNLOMBEILBH.OnSelectAction = (HIDInputBindPage BPHHALPPCME) =>
		{
			EEJEOCEGFMO.enabled = false;
			CNGMAHGGFKJ.enabled = true;
		};
	}

	private void GGFOHPBILEN(GameObject PJIBLJBPEAO)
	{
		Singleton<AFAFONNFOPA>.Instance.FOBIBJIIIBH(INCOCGJCMFI.AdvanceOne, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == -1000001)
			{
				KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL();
				if ((mCCHHLJGDBF == null || mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG == 41058) && !BDMIKEEGEHP)
				{
					NJOOFBFHBHB nJOOFBFHBHB = new NJOOFBFHBHB(3u, 41058u, 41058u, 4u);
					Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.PopupPushLog, null, nJOOFBFHBHB);
					Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.7f, (object obj) =>
					{
						/*Error: ldloca 42 (out-of-bounds)*/;
						/*Error near IL_0002: Unknown opcode: 0xAA*/;
					});
					IBEHLMFIKAB();
					ENGADFKMDHK();
					Singleton<MessageSystemEx>.Instance.SendMessage(1183u, null);
					Singleton<MessageSystemEx>.Instance.SendMessage(1184u, null);
					CBLGHACLOKH.HNNIIOCAMJI = true;
				}
			}
		});
	}

	private void IBEHLMFIKAB()
	{
		INCOCGJCMFI iNCOCGJCMFI = Singleton<AFAFONNFOPA>.Instance.OCJNIGJJBJF;
		KDNLOHNPLBJ.gameObject.JMHGAPHAOEO(iNCOCGJCMFI == INCOCGJCMFI.Base || iNCOCGJCMFI == INCOCGJCMFI.None);
		JNPAAFHCKHA.gameObject.JMHGAPHAOEO(iNCOCGJCMFI == INCOCGJCMFI.AdvanceOne || iNCOCGJCMFI == INCOCGJCMFI.AdvanceTwo);
		NJGNJABMCBC.gameObject.JMHGAPHAOEO(iNCOCGJCMFI != INCOCGJCMFI.AdvanceTwo);
		KGAPKPOEFLN.gameObject.JMHGAPHAOEO(iNCOCGJCMFI == INCOCGJCMFI.AdvanceTwo);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KDNLOHNPLBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnCostBuy");
		NJGNJABMCBC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnCostBuy1");
		HMFCJOEIOIM = EBPOFLJGDIC.GMBACJEEACH<Component>("mTrans_Mask");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		EHJJHDDOCPM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CostNum");
		OHNPNPGEJAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CostNum1");
		FEPJJAOFMLJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnCostBuy");
		BFDBMABGMFB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnCostBuy1");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		ECOIADBEELI = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_BtnCostBuy");
		KHHIAHEADBK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_BtnCostBuy1");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		OAMFBLPDCOF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mNormalInfoList");
		CHKACNEFCOL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mPromateList");
		EAENLPKCAOP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mNormalReward");
		NELODOOOEKD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mPromateReward1");
		BGKPDMLOMLM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mPromateReward2");
		JNPAAFHCKHA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Bought1");
		KGAPKPOEFLN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Bought2");
		IADPPFGEKNF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpUnlockList");
		JGEBMLPLOBE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpPromateList");
		DDKJEHBNIIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Root");
		PJLFIIJCNCL = EBPOFLJGDIC.GMBACJEEACH<HIDInputBindPage>("mHIDInputBindPage_GrpUnlockList");
		CNLOMBEILBH = EBPOFLJGDIC.GMBACJEEACH<HIDInputBindPage>("mHIDInputBindPage_GrpPromateList");
		EEJEOCEGFMO = EBPOFLJGDIC.GMBACJEEACH<GFPSScrollInput>("mGFPSScrollInput_UnlockList");
		CNGMAHGGFKJ = EBPOFLJGDIC.GMBACJEEACH<GFPSScrollInput>("mGFPSScrollInput_PromateList");
		LCJBOPKNICI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Tips");
		MBKFGBHFBAO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BeforeNum");
	}
}
