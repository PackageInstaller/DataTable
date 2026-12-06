using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NDNENMHKGNI : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class CJCGKLMOBCJ
	{
		public NDNENMHKGNI _003C_003E4__this;

		public INCOCGJCMFI beforeType;

		public Action _003C_003E9__2;

		internal void PKMEBAMNPAD(int ret)
		{
			if (ret != -1000001)
			{
				return;
			}
			KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL();
			if ((mCCHHLJGDBF != null && mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG != 10008) || _003C_003E4__this.BDMIKEEGEHP)
			{
				return;
			}
			NJOOFBFHBHB nJOOFBFHBHB = new NJOOFBFHBHB(3u, 10008u, 10008u, 4u);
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

		public CJCGKLMOBCJ()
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

	private List<MJHJCPICCOD> GMNDBKFILMJ = new List<MJHJCPICCOD>();

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform DKLLIFELCKK;

	private RectTransform KDNLOHNPLBJ;

	private RectTransform LBJAMBJGDIO;

	private RectTransform EEADHAPMHIP;

	private RectTransform NJGNJABMCBC;

	private RectTransform HMFCJOEIOIM;

	private Text AEAEMNGPIFA;

	private Text DCLHIBHKHKB;

	private Text EHJJHDDOCPM;

	private Text FFNCBNFLDJG;

	private Text OHNPNPGEJAH;

	private Component KKCAKFGEILN;

	private Component HGKPCMPGMEL;

	private GFButton FEPJJAOFMLJ;

	private Component LJIPIDKJGOF;

	private GFButton BFDBMABGMFB;

	private Image GCLAMIDCKEG;

	private Component HJJFKAAPBBD;

	private Animator IIELBLPBLKC;

	private Component GPHPPBEEGJA;

	private Animator ECOIADBEELI;

	private Component INOGCOLHJCP;

	private Animator KHHIAHEADBK;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private ScrollListChild JDDFHDLEILD;

	private ScrollListChild MLABGDADPNB;

	private RectTransform AKNMPCPAIAC;

	private RectTransform OAFOEHIJMPA;

	[CompilerGenerated]
	private void LPEADELEFKK(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO != -1000001)
		{
			return;
		}
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL();
		if ((mCCHHLJGDBF == null || mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG == 10008) && !BDMIKEEGEHP)
		{
			NJOOFBFHBHB nJOOFBFHBHB = new NJOOFBFHBHB(3u, 10008u, 10008u, 4u);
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

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private int GKDKGKKGFOE(HNPPFPGFFLC ACCGGGPIHAM, HNPPFPGFFLC FMDHHEJLPML)
	{
		int hFECNFHCGGM = ACCGGGPIHAM.HFECNFHCGGM;
		int hFECNFHCGGM2 = FMDHHEJLPML.HFECNFHCGGM;
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(hFECNFHCGGM);
		OIJFLKHENML oIJFLKHENML2 = HOMJKCMHFCE.OMFPOKKFHHO(hFECNFHCGGM2);
		GPJHOIEDJGH dataById = LKPKEOCIFAI.KLPCFEOOLAF.GetDataById(oIJFLKHENML.PAPJDGEPNMB);
		GPJHOIEDJGH dataById2 = LKPKEOCIFAI.KLPCFEOOLAF.GetDataById(oIJFLKHENML2.PAPJDGEPNMB);
		if (oIJFLKHENML.PAPJDGEPNMB != oIJFLKHENML2.PAPJDGEPNMB && oIJFLKHENML.PAPJDGEPNMB == LGKMAACCKOO.Giftpick.GetHashCode())
		{
			return -1;
		}
		if (oIJFLKHENML.PAPJDGEPNMB != oIJFLKHENML2.PAPJDGEPNMB && oIJFLKHENML2.PAPJDGEPNMB == LGKMAACCKOO.Giftpick.GetHashCode())
		{
			return 1;
		}
		if (dataById.LLHOLOLDGHL != dataById2.LLHOLOLDGHL)
		{
			return (int)(dataById.LLHOLOLDGHL - dataById2.LLHOLOLDGHL);
		}
		if (oIJFLKHENML.PAPJDGEPNMB != oIJFLKHENML2.PAPJDGEPNMB)
		{
			return oIJFLKHENML.PAPJDGEPNMB - oIJFLKHENML2.PAPJDGEPNMB;
		}
		if (oIJFLKHENML.LLHOLOLDGHL != oIJFLKHENML2.LLHOLOLDGHL)
		{
			return oIJFLKHENML2.LLHOLOLDGHL - oIJFLKHENML.LLHOLOLDGHL;
		}
		return (int)(oIJFLKHENML2.BJHIGAPDGBP - oIJFLKHENML.BJHIGAPDGBP);
	}

	private void CFDDNGDEHAC(GameObject PJIBLJBPEAO)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	private void IBEHLMFIKAB()
	{
		INCOCGJCMFI iNCOCGJCMFI = Singleton<AFAFONNFOPA>.Instance.OCJNIGJJBJF;
		DKLLIFELCKK.gameObject.JMHGAPHAOEO(iNCOCGJCMFI == INCOCGJCMFI.AdvanceOne || iNCOCGJCMFI == INCOCGJCMFI.AdvanceTwo);
		EEADHAPMHIP.gameObject.JMHGAPHAOEO(iNCOCGJCMFI == INCOCGJCMFI.AdvanceTwo);
		KDNLOHNPLBJ.gameObject.JMHGAPHAOEO(iNCOCGJCMFI == INCOCGJCMFI.Base || iNCOCGJCMFI == INCOCGJCMFI.None);
		NJGNJABMCBC.gameObject.JMHGAPHAOEO(iNCOCGJCMFI != INCOCGJCMFI.AdvanceTwo);
	}

	private void NPFHNMLKDPO(GameObject PJIBLJBPEAO)
	{
		CJCGKLMOBCJ CS_0024_003C_003E8__locals6 = new CJCGKLMOBCJ();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.beforeType = Singleton<AFAFONNFOPA>.Instance.OCJNIGJJBJF;
		Singleton<AFAFONNFOPA>.Instance.FOBIBJIIIBH(INCOCGJCMFI.AdvanceTwo, (int ret) =>
		{
			if (ret == -1000001)
			{
				KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL();
				if ((mCCHHLJGDBF == null || mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG == 10008) && !CS_0024_003C_003E8__locals6._003C_003E4__this.BDMIKEEGEHP)
				{
					NJOOFBFHBHB nJOOFBFHBHB = new NJOOFBFHBHB(3u, 10008u, 10008u, 4u);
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
		});
	}

	private void ENGADFKMDHK()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		NJOOFBFHBHB nJOOFBFHBHB = new NJOOFBFHBHB(3u, 10008u, 10008u, 5u);
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.PopupPushLog, null, nJOOFBFHBHB);
		for (int i = 0; i < CCLEGKNDEEA.Count; i++)
		{
			UnityEngine.Object.Destroy(CCLEGKNDEEA.get_Item(i).IGPGPFPFPKL().gameObject);
		}
		for (int j = 0; j < GMNDBKFILMJ.Count; j++)
		{
			UnityEngine.Object.Destroy(GMNDBKFILMJ.get_Item(j).IGPGPFPFPKL().gameObject);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(1158u, null);
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		JDDFHDLEILD.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		MLABGDADPNB.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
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

	private void GGFOHPBILEN(GameObject PJIBLJBPEAO)
	{
		Singleton<AFAFONNFOPA>.Instance.FOBIBJIIIBH(INCOCGJCMFI.AdvanceOne, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == -1000001)
			{
				KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL();
				if ((mCCHHLJGDBF == null || mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG == 10008) && !BDMIKEEGEHP)
				{
					NJOOFBFHBHB nJOOFBFHBHB = new NJOOFBFHBHB(3u, 10008u, 10008u, 4u);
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

	public NDNENMHKGNI(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = ELNDJNFKFON;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = CFDDNGDEHAC;
		MHCKECCEIAH.DCCGIKDBLPO(FEPJJAOFMLJ).onClick = GGFOHPBILEN;
		MHCKECCEIAH.DCCGIKDBLPO(BFDBMABGMFB).onClick = NPFHNMLKDPO;
		NJOOFBFHBHB nJOOFBFHBHB = new NJOOFBFHBHB(3u, 10008u, 10008u, 1u);
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.PopupPushLog, null, nJOOFBFHBHB);
	}

	private void HHCFHJJGPMA()
	{
		uint num = Singleton<AFAFONNFOPA>.Instance.KLKFILKBPDC;
		AMONOMMLEJI dataById = LKPKEOCIFAI.GNFDBMFHKGC.GetDataById(num);
		if (dataById == null)
		{
			return;
		}
		MKMCNLGKGJO mKMCNLGKGJO = Singleton<KILGDGPEMBF>.Instance.AHJKCLKLJCJ(EAOCDGOHLLM.PlanFunctionBattlepass);
		if (mKMCNLGKGJO != null)
		{
			DCLHIBHKHKB.text = dataById.JOFALFADDFL.EFBNCCHMFCE;
			if (Singleton<AFAFONNFOPA>.Instance.OCJNIGJJBJF == INCOCGJCMFI.AdvanceOne)
			{
				FFNCBNFLDJG.text = dataById.DKBGIGGMKEP.EFBNCCHMFCE;
			}
			else
			{
				FFNCBNFLDJG.text = dataById.HEMGPJOFHHP.EFBNCCHMFCE;
			}
			string arg = DKPKAKAEJLO.ODOGCFLNIEM(mKMCNLGKGJO.INGKKACELNO).ToString("yyyy/MM/dd");
			string arg2 = DKPKAKAEJLO.ODOGCFLNIEM(mKMCNLGKGJO.ONICPOLHFEP).ToString("yyyy/MM/dd");
			AEAEMNGPIFA.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(192036), arg, arg2);
			FMGKFHCONNH();
			IBEHLMFIKAB();
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		HHCFHJJGPMA();
	}

	private void ELNDJNFKFON(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DKLLIFELCKK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Unlocked");
		KDNLOHNPLBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnCostBuy");
		LBJAMBJGDIO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgLine");
		EEADHAPMHIP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Unlocked1");
		NJGNJABMCBC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnCostBuy1");
		HMFCJOEIOIM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Mask");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		EHJJHDDOCPM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CostNum");
		FFNCBNFLDJG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PlusName");
		OHNPNPGEJAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CostNum1");
		KKCAKFGEILN = EBPOFLJGDIC.GMBACJEEACH<Component>("mText_ChrName");
		HGKPCMPGMEL = EBPOFLJGDIC.GMBACJEEACH<Component>("mBtn_Unlocked");
		FEPJJAOFMLJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnCostBuy");
		LJIPIDKJGOF = EBPOFLJGDIC.GMBACJEEACH<Component>("mBtn_Unlocked1");
		BFDBMABGMFB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnCostBuy1");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		HJJFKAAPBBD = EBPOFLJGDIC.GMBACJEEACH<Component>("mImg_Quality");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		GPHPPBEEGJA = EBPOFLJGDIC.GMBACJEEACH<Component>("mAni_Unlocked");
		ECOIADBEELI = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_BtnCostBuy");
		INOGCOLHJCP = EBPOFLJGDIC.GMBACJEEACH<Component>("mAni_Unlocked1");
		KHHIAHEADBK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_BtnCostBuy1");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		JDDFHDLEILD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSListChild_Content");
		MLABGDADPNB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSListChild_Content1");
		AKNMPCPAIAC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_instItem");
		OAFOEHIJMPA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_instItemRoot");
	}

	private void FMGKFHCONNH()
	{
		LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE((uint)LKPKEOCIFAI.NFHGNKKDPII.IGHEDGIKLDA);
		if (lDLDDKKCPLH != null)
		{
			EHJJHDDOCPM.text = lDLDDKKCPLH.EBPAKPNIJJE();
		}
		if (Singleton<AFAFONNFOPA>.Instance.OCJNIGJJBJF == INCOCGJCMFI.AdvanceOne)
		{
			LDLDDKKCPLH lDLDDKKCPLH2 = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE((uint)LKPKEOCIFAI.NFHGNKKDPII.KLBCJGMNILB);
			if (lDLDDKKCPLH2 != null)
			{
				OHNPNPGEJAH.text = lDLDDKKCPLH2.NPAELKKBLIA();
			}
		}
		else
		{
			LDLDDKKCPLH lDLDDKKCPLH3 = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE((uint)LKPKEOCIFAI.NFHGNKKDPII.JLAFJELPOHM);
			if (lDLDDKKCPLH3 != null)
			{
				OHNPNPGEJAH.text = lDLDDKKCPLH3.NPAELKKBLIA();
			}
		}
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
		JDDFHDLEILD.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		MLABGDADPNB.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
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
			MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(JDDFHDLEILD.GHHMGPGKEBD());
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
			MJHJCPICCOD mJHJCPICCOD2 = new MJHJCPICCOD(MLABGDADPNB.GHHMGPGKEBD());
			foreach (KeyValuePair<uint, uint> item2 in nFDIPPMGKBL2.CICBJAGANKJ)
			{
				mJHJCPICCOD2.OEFDOBHINHI(item2.Key, (int)item2.Value, 0L);
				if ((long)HOMJKCMHFCE.OMFPOKKFHHO(item2.Key).NLCEOGLCJCH == 40)
				{
					mJHJCPICCOD2.DAFEIGDONAF(JMIBAFKJDJF: false);
				}
			}
			GMNDBKFILMJ.Add(mJHJCPICCOD2);
		}
		AKNMPCPAIAC.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
	}
}
