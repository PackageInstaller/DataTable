using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MOMCFLFJNOP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class OBFMKKLJFMF
	{
		public IEJHBHJDEGA item;

		public MOMCFLFJNOP _003C_003E4__this;

		public OBFMKKLJFMF()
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

		internal void PBBGBDCALAH(GameObject o)
		{
			_003C_003E4__this.JANJCJEIHJC(item);
		}
	}

	private Transform BANMAPIFICH;

	private Transform HDNOCBKKKCH;

	private UICountdown AEAEMNGPIFA;

	private Text ALECGJNLLNK;

	private Text PBNALMNMEMM;

	private Image PECOHJBOCGA;

	private Image DEAACEKKILK;

	private GFButton GGMOOAPGDEF;

	private GFButton JEPLCIEJPFF;

	private Button GDAFPBPJKPG;

	private Transform BPHOHGJFFDP;

	private GFButton HIMBEEJACDI;

	private GFPSNavigableGrid HGPMGAEKBMA;

	private ScrollListChild FBPLLOOBPCA;

	private SuperGridScrollerController IGBLNABFKPG;

	private Animator KNLOEPNJDIK;

	private MJHJCPICCOD GLDNHPMNLLD;

	private List<IEJHBHJDEGA> GBLGNOBFEOG = new List<IEJHBHJDEGA>();

	private IEJHBHJDEGA PJNHMCAHPIG;

	private List<KEJPPILPAHO> KFPOLFBMMJB = new List<KEJPPILPAHO>(3);

	private JDENBPILABA IJMNAOGKDDL;

	private bool GNPNEHAOGEL;

	private bool JMMKLONPIPE;

	private int NCEBKLCNCCL;

	private ELFHGMIKNKC OAEENCIHHJD;

	private long HJJGNKDKNMC;

	private AJKNCHEJGEA NJPPCFKJPGO;

	protected override void FAGHHFMMNLH()
	{
		LuaBindingNew componentInChildren = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		BANMAPIFICH = componentInChildren.GMBACJEEACH<Transform>("mTrans_BtnBack");
		HDNOCBKKKCH = componentInChildren.GMBACJEEACH<Transform>("mTrans_RedPoint");
		AEAEMNGPIFA = componentInChildren.GMBACJEEACH<UICountdown>("mText_Time");
		ALECGJNLLNK = componentInChildren.GMBACJEEACH<Text>("mText_Num");
		PBNALMNMEMM = componentInChildren.GMBACJEEACH<Text>("mText_AllNum");
		PECOHJBOCGA = componentInChildren.GMBACJEEACH<Image>("mImg_RewardIcon");
		DEAACEKKILK = componentInChildren.GMBACJEEACH<Image>("mImg_QualityColor");
		GGMOOAPGDEF = componentInChildren.GMBACJEEACH<GFButton>("mBtn_Reward");
		JEPLCIEJPFF = componentInChildren.GMBACJEEACH<GFButton>("mBtn_Record");
		BPHOHGJFFDP = componentInChildren.GMBACJEEACH<Transform>("mTrans_Hint");
		HIMBEEJACDI = componentInChildren.GMBACJEEACH<GFButton>("mBtn_GotoPS");
		HGPMGAEKBMA = componentInChildren.GMBACJEEACH<GFPSNavigableGrid>("mGFPSNavigableGrid_GrpList");
		UIContainer component = BANMAPIFICH.GetComponent<UIContainer>();
		GDAFPBPJKPG = component.BAELAHFIHKD();
		FBPLLOOBPCA = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_LeftList");
		KNLOEPNJDIK = componentInChildren.GMBACJEEACH<Animator>("mAnimator_Root");
		IGBLNABFKPG = componentInChildren.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_List");
		IGBLNABFKPG.FNDPOPNPFMI = FNDPOPNPFMI;
		IGBLNABFKPG.PLPAJEHLGFB = PLPAJEHLGFB;
		MHCKECCEIAH.DCCGIKDBLPO(GGMOOAPGDEF).onClick = PHIKHCNJKHL;
		MHCKECCEIAH.DCCGIKDBLPO(JEPLCIEJPFF).onClick = JGMIFJHGDDF;
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = NODMPBIEKNK;
		PMOLCIHHPJO();
		Singleton<MessageSystemEx>.Instance.AddListener(1800u, NIGAHMJFOJE);
		Singleton<MessageSystemEx>.Instance.AddListener(1135u, HDIKBDOIMDB);
		Singleton<MessageSystemEx>.Instance.AddListener(1804u, GAGIDDLOGDO);
		base.FAGHHFMMNLH();
	}

	public void JANJCJEIHJC(IEJHBHJDEGA IEILGMKCPBD, bool MJILMANNECM = true)
	{
		if (!((PJNHMCAHPIG != null && PJNHMCAHPIG.Equals(IEILGMKCPBD)) & MJILMANNECM))
		{
			if (PJNHMCAHPIG != null)
			{
				PJNHMCAHPIG.KBHKCIHMBBK(GFDABLKFBKG: false);
			}
			PJNHMCAHPIG = IEILGMKCPBD;
			PJNHMCAHPIG.KBHKCIHMBBK(GFDABLKFBKG: true);
			Singleton<KILGDGPEMBF>.Instance.IIAIANNHIIN.TryGetValue(PJNHMCAHPIG.JPCDKDEOKMG.EHONGMEIAIK, out IJMNAOGKDDL);
			EKPCKIDMCAN();
			JIJBGJHFNGM();
			FMGKFHCONNH();
		}
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		Singleton<KILGDGPEMBF>.Instance.IIAIANNHIIN.TryGetValue(PJNHMCAHPIG.JPCDKDEOKMG.EHONGMEIAIK, out IJMNAOGKDDL);
	}

	protected override void FGIGFEIJEMG()
	{
		Singleton<KILGDGPEMBF>.Instance.EGAAOGADCGG((int CLPIBAHMDDP) =>
		{
			if (CLPIBAHMDDP == -1000001)
			{
				OJGJMCOHDLM();
			}
		});
		base.FGIGFEIJEMG();
	}

	protected override bool HCDKEKMLENA()
	{
		return JMMKLONPIPE;
	}

	public void EKPCKIDMCAN()
	{
		if (PJNHMCAHPIG == null || PJNHMCAHPIG.JPCDKDEOKMG == null || PJNHMCAHPIG.JPCDKDEOKMG.PFDFBLLGMIF == null)
		{
			return;
		}
		FJCGPAFIHFP fJCGPAFIHFP = PJNHMCAHPIG.JPCDKDEOKMG;
		RepeatedField<uint> repeatedField = fJCGPAFIHFP.PFDFBLLGMIF;
		int count = PJNHMCAHPIG.JPCDKDEOKMG.PFDFBLLGMIF.Count;
		if (fJCGPAFIHFP.INDMMDHLCMO)
		{
			if (Singleton<KILGDGPEMBF>.Instance.PLCOCACAEEC())
			{
				IGBLNABFKPG.NDHGHLJMJKB = count;
				string key = Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "_" + fJCGPAFIHFP.PHFCPKNENHD + "_Nightmare";
				if (PlayerPrefs.GetInt(key, 0) == 0)
				{
					PlayerPrefs.SetInt(key, 1);
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIUniteExOpenDialog);
				}
			}
			else
			{
				IGBLNABFKPG.NDHGHLJMJKB = count - 1;
			}
		}
		else
		{
			IGBLNABFKPG.NDHGHLJMJKB = count;
		}
		IGBLNABFKPG.OOBMAFNFHCM();
		RepeatedField<uint> repeatedField2 = repeatedField;
		int nCEBKLCNCCL = count - 1;
		for (int i = 0; i < count; i++)
		{
			uint num = repeatedField2[i];
			IILCJCLDEJN dataById = LKPKEOCIFAI.DJHHOPIHPFD.GetDataById(num);
			_ = dataById.FGFDEEDIBAO;
			_ = Singleton<KILGDGPEMBF>.Instance.PPMEDKKEMKC;
			if (!OAJLOCJGCKM(dataById))
			{
				nCEBKLCNCCL = ((i > 0) ? (i - 1) : 0);
				break;
			}
		}
		OAEENCIHHJD?.OFCHJEBIIKP();
		OAEENCIHHJD = null;
		NCEBKLCNCCL = nCEBKLCNCCL;
		OAEENCIHHJD = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(10, (object BPHHALPPCME) =>
		{
			IGBLNABFKPG.CHMBEHKCGJE(NCEBKLCNCCL, IBNEEGGFFAD: true, () =>
			{
				LoopGridViewItem loopGridViewItem = IGBLNABFKPG.LKJODPPBHEN(NCEBKLCNCCL);
				if (loopGridViewItem != null)
				{
					HGPMGAEKBMA.HPLJKFPDDLE(loopGridViewItem);
				}
			});
		});
	}

	private bool OAJLOCJGCKM(IILCJCLDEJN CBJIPHODKNB)
	{
		bool result = false;
		if (CBJIPHODKNB == null)
		{
			return result;
		}
		uint num = CBJIPHODKNB.FGFDEEDIBAO;
		HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(num);
		if (CBJIPHODKNB.ANPOOLOPBPL)
		{
			return true;
		}
		if (dataById == null)
		{
			return result;
		}
		uint num2 = CBJIPHODKNB.ALIEKLKFKJL;
		result = num2 == 0 && CBJIPHODKNB.DGOMADGFNEN <= Singleton<AccountNetCmdHandler>.Instance.GetLevel();
		if (num2 == 0)
		{
			return result;
		}
		IILCJCLDEJN dataById2 = LKPKEOCIFAI.DJHHOPIHPFD.GetDataById(num2);
		if (dataById2 == null)
		{
			return result;
		}
		uint iHCHOJFOAAJ = dataById2.FGFDEEDIBAO;
		OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(iHCHOJFOAAJ, NOFFPLPFIDD: false);
		if (!CBJIPHODKNB.AGCCHIDIENA && (oJKLJBHFLLF == null || oJKLJBHFLLF.IGAHIEELFOG <= 0))
		{
			return false;
		}
		if (CBJIPHODKNB.DGOMADGFNEN > Singleton<AccountNetCmdHandler>.Instance.GetLevel())
		{
			if (oJKLJBHFLLF == null || oJKLJBHFLLF.IGAHIEELFOG <= 0)
			{
				return false;
			}
			return true;
		}
		return true;
	}

	private void PMOLCIHHPJO(bool MJILMANNECM = true)
	{
		MapField<uint, JDENBPILABA> mapField = Singleton<KILGDGPEMBF>.Instance.IIAIANNHIIN;
		foreach (IEJHBHJDEGA item in GBLGNOBFEOG)
		{
			item.FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
		if (mapField == null)
		{
			return;
		}
		if (mapField.Count > 0)
		{
			List<uint> list = new List<uint>();
			foreach (KeyValuePair<uint, JDENBPILABA> item2 in mapField)
			{
				list.Add(item2.Key);
			}
			list.Sort();
			IEJHBHJDEGA iEJHBHJDEGA = null;
			for (int i = 0; i < list.Count; i++)
			{
				uint num = list.get_Item(i);
				if (i >= GBLGNOBFEOG.Count)
				{
					OBFMKKLJFMF CS_0024_003C_003E8__locals6 = new OBFMKKLJFMF();
					CS_0024_003C_003E8__locals6._003C_003E4__this = this;
					Transform iIHMKDNGOAA = FBPLLOOBPCA.GHHMGPGKEBD();
					CS_0024_003C_003E8__locals6.item = new IEJHBHJDEGA(iIHMKDNGOAA);
					MHCKECCEIAH.DCCGIKDBLPO(CS_0024_003C_003E8__locals6.item.CIFANPMKBKP).onClick = (GameObject o) =>
					{
						CS_0024_003C_003E8__locals6._003C_003E4__this.JANJCJEIHJC(CS_0024_003C_003E8__locals6.item);
					};
					GBLGNOBFEOG.Add(CS_0024_003C_003E8__locals6.item);
				}
				IEJHBHJDEGA iEJHBHJDEGA2 = GBLGNOBFEOG.get_Item(i);
				iEJHBHJDEGA2.FPNPPHIPMGF(JMIBAFKJDJF: true);
				iEJHBHJDEGA2.PKBKGFGNFBL(num, i);
				IJKDHCJDCBO(iEJHBHJDEGA2);
				if (num == Singleton<KILGDGPEMBF>.Instance.OBPJINCKIEE)
				{
					iEJHBHJDEGA = iEJHBHJDEGA2;
				}
			}
			if (list.Count <= 1)
			{
				FBPLLOOBPCA.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			}
			if (iEJHBHJDEGA == null)
			{
				iEJHBHJDEGA = GBLGNOBFEOG.get_Item(0);
			}
			JANJCJEIHJC(iEJHBHJDEGA, MJILMANNECM);
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
		}
		BPHOHGJFFDP.gameObject.SetActive(HDEMJKEDONI());
	}

	[CompilerGenerated]
	private void NNNOCDPJPKM(int KFBBKDNAHNC)
	{
		if (KFBBKDNAHNC == -1000001)
		{
			PMOLCIHHPJO(MJILMANNECM: false);
			IAOOMKHPKAL();
			AGBABEOCKBD();
			MCMILPKDCFI();
		}
	}

	[CompilerGenerated]
	private void GBDJACIPCDN(int CLPIBAHMDDP)
	{
		if (!(MLLNNPOCEDM == null) && !(JEPLCIEJPFF == null) && !(JEPLCIEJPFF.gameObject == null))
		{
			JEPLCIEJPFF.gameObject.JMHGAPHAOEO(Singleton<KILGDGPEMBF>.Instance.BEJILJJLIDI.Count > 0);
		}
	}

	protected override void ALOHINJCNFG()
	{
		foreach (IEJHBHJDEGA item in GBLGNOBFEOG)
		{
			IJKDHCJDCBO(item);
		}
		if (PJNHMCAHPIG != null)
		{
			HDNOCBKKKCH.gameObject.KLCJCELOAKB(PJNHMCAHPIG.MNBCGNIDJGE);
		}
		base.ALOHINJCNFG();
		MCMILPKDCFI();
		Singleton<KILGDGPEMBF>.Instance.GADEFDKIHJC((int CLPIBAHMDDP) =>
		{
			if (!(MLLNNPOCEDM == null) && !(JEPLCIEJPFF == null) && !(JEPLCIEJPFF.gameObject == null))
			{
				JEPLCIEJPFF.gameObject.JMHGAPHAOEO(Singleton<KILGDGPEMBF>.Instance.BEJILJJLIDI.Count > 0);
			}
		});
		IGBLNABFKPG.OOBMAFNFHCM();
	}

	protected override void FALCDMCOLAO()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1800u, NIGAHMJFOJE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1135u, HDIKBDOIMDB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1804u, GAGIDDLOGDO);
		foreach (IEJHBHJDEGA item in GBLGNOBFEOG)
		{
			item.MHEEICBDOEE();
		}
		GBLGNOBFEOG.Clear();
		foreach (KEJPPILPAHO item2 in KFPOLFBMMJB)
		{
			item2.MHEEICBDOEE();
		}
		KFPOLFBMMJB.Clear();
		OAEENCIHHJD?.OFCHJEBIIKP();
		OAEENCIHHJD = null;
		if (NJPPCFKJPGO != null)
		{
			NJPPCFKJPGO.OFCHJEBIIKP();
			NJPPCFKJPGO = null;
		}
		base.FALCDMCOLAO();
	}

	[CompilerGenerated]
	private void KDCFFAHFDCM(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP == -1000001)
		{
			OJGJMCOHDLM();
		}
	}

	[CompilerGenerated]
	private void HDIDJEADOEO(object BPHHALPPCME)
	{
		IGBLNABFKPG.CHMBEHKCGJE(NCEBKLCNCCL, IBNEEGGFFAD: true, () =>
		{
			LoopGridViewItem loopGridViewItem = IGBLNABFKPG.LKJODPPBHEN(NCEBKLCNCCL);
			if (loopGridViewItem != null)
			{
				HGPMGAEKBMA.HPLJKFPDDLE(loopGridViewItem);
			}
		});
	}

	private void PLPAJEHLGFB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (PJNHMCAHPIG != null)
		{
			uint bEPPOPHGNEA = PJNHMCAHPIG.JPCDKDEOKMG.PFDFBLLGMIF[JFDBEBMJNEE];
			if (OIAPNLFMIFI.DMLAAAJAFLL is BBIMLMKCBJG bBIMLMKCBJG)
			{
				bBIMLMKCBJG.PKBKGFGNFBL(bEPPOPHGNEA, IJMNAOGKDDL, JFDBEBMJNEE);
			}
		}
	}

	private bool HDEMJKEDONI()
	{
		if (PJNHMCAHPIG == null)
		{
			return false;
		}
		if (PJNHMCAHPIG.JPCDKDEOKMG == null)
		{
			return false;
		}
		if (PJNHMCAHPIG.JPCDKDEOKMG.PFDFBLLGMIF == null)
		{
			return false;
		}
		uint num = PJNHMCAHPIG.JPCDKDEOKMG.PFDFBLLGMIF[6];
		IILCJCLDEJN dataById = LKPKEOCIFAI.DJHHOPIHPFD.GetDataById(num);
		HNOIJIAPLAD dataById2 = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(dataById.FGFDEEDIBAO);
		return Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(dataById2.IHCHOJFOAAJ).ILCLKEOEEBF != 15;
	}

	private void NODMPBIEKNK(GameObject BPHHALPPCME)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		Singleton<KILGDGPEMBF>.Instance.HMIDFHLNMPG(0u);
	}

	private void GAGIDDLOGDO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (PJNHMCAHPIG == null || PJNHMCAHPIG.JPCDKDEOKMG == null || PJNHMCAHPIG.JPCDKDEOKMG.PFDFBLLGMIF == null)
		{
			return;
		}
		JMMKLONPIPE = true;
		RepeatedField<uint> repeatedField = PJNHMCAHPIG.JPCDKDEOKMG.PFDFBLLGMIF;
		if (repeatedField.Count <= NCEBKLCNCCL)
		{
			return;
		}
		uint num = repeatedField[NCEBKLCNCCL];
		IILCJCLDEJN dataById = LKPKEOCIFAI.DJHHOPIHPFD.GetDataById(num);
		if (dataById != null)
		{
			HNOIJIAPLAD dataById2 = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(dataById.FGFDEEDIBAO);
			if (dataById2 != null)
			{
				PDOCNHDPILG.LKIEPGNONHF(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(310102), dataById2.LOFOELMBDBM.EFBNCCHMFCE));
			}
		}
	}

	private void HDIKBDOIMDB(object BPHHALPPCME)
	{
		IGBLNABFKPG.HCGEOCMKBIB();
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object obj) =>
		{
			if (NKLBABKMABP.MOCANMMNIJF != 0 && NKLBABKMABP.JKKINPFEHHB.Count > 0)
			{
				IILCJCLDEJN dataById = LKPKEOCIFAI.DJHHOPIHPFD.GetDataById(NKLBABKMABP.MOCANMMNIJF);
				if (dataById != null)
				{
					HNOIJIAPLAD dataById2 = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(dataById.MKFKIGOPDGB);
					if (dataById2 != null)
					{
						int count = dataById2.IIHDGNAOLPM.Count;
						uint aCCGGGPIHAM = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(dataById.MKFKIGOPDGB).ILCLKEOEEBF;
						int num = 0;
						for (int i = 0; i < count; i++)
						{
							if (Singleton<ANLAMDLLMCM>.Instance.GBDFBGAHJFO(aCCGGGPIHAM, 1 << i) > 0)
							{
								num++;
							}
						}
						if (num >= count)
						{
							HDEAIECBBLC hDEAIECBBLC = new HDEAIECBBLC
							{
								MOCANMMNIJF = NKLBABKMABP.MOCANMMNIJF
							};
							for (int j = 0; j < NKLBABKMABP.JKKINPFEHHB.Count; j++)
							{
								hDEAIECBBLC.JKKINPFEHHB.Add(NKLBABKMABP.JKKINPFEHHB.get_Item(j));
							}
							if (hDEAIECBBLC.JKKINPFEHHB.Count > 0)
							{
								Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIUniteChallengeDialog, hDEAIECBBLC);
							}
							else
							{
								NKLBABKMABP.MOCANMMNIJF = 0u;
								NKLBABKMABP.JKKINPFEHHB.Clear();
							}
						}
						else
						{
							NKLBABKMABP.MOCANMMNIJF = 0u;
							NKLBABKMABP.JKKINPFEHHB.Clear();
						}
					}
				}
			}
		});
	}

	private void AGBABEOCKBD()
	{
		if (NJPPCFKJPGO != null)
		{
			NJPPCFKJPGO.OFCHJEBIIKP();
			NJPPCFKJPGO = null;
		}
		long num = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(IJMNAOGKDDL.PFINJNBFBFG)?.DPNEGCDHJHI ?? 0;
		if (num <= 0)
		{
			HJJGNKDKNMC = 0L;
		}
		else
		{
			HJJGNKDKNMC = (int)(num - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
			if (HJJGNKDKNMC <= 0)
			{
				HJJGNKDKNMC = 0L;
			}
		}
		NJPPCFKJPGO = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(HJJGNKDKNMC, (object obj) =>
		{
			MessageBox.ShowMidBtn(HOMJKCMHFCE.OEFJKLGKDEC(393019), HOMJKCMHFCE.OEFJKLGKDEC(393023), (object data) =>
			{
				_ = 3;
				/*Error near IL_0001: Unknown opcode: 0xEC*/;
			});
		});
	}

	private void JIJBGJHFNGM()
	{
		foreach (KEJPPILPAHO item in KFPOLFBMMJB)
		{
			item.FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
		if (IJMNAOGKDDL != null)
		{
			uint num = IJMNAOGKDDL.FKJBEHMNAPM;
			_ = (LKPKEOCIFAI.FPMLKKGBGNE.GetDataById(num, ignoreEmpty: true)?.BJHIGAPDGBP)?.Count;
		}
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		IAOOMKHPKAL();
		AGBABEOCKBD();
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		GNPNEHAOGEL = true;
		JMMKLONPIPE = true;
	}

	private void IAOOMKHPKAL()
	{
		long jLKKOINJCJM = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(IJMNAOGKDDL.PFINJNBFBFG)?.DPNEGCDHJHI ?? 0;
		AEAEMNGPIFA.GMBABDPHHIL(jLKKOINJCJM);
	}

	private void NIGAHMJFOJE(object BPHHALPPCME)
	{
		MessageBox.ShowMidBtn(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(310076), null, null, (object DGFEBFLBECB) =>
		{
			GNPNEHAOGEL = false;
			Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
		});
	}

	protected override void HEIOIBOCHLK()
	{
		IAOOMKHPKAL();
		AGBABEOCKBD();
		base.HEIOIBOCHLK();
	}

	private void PHIKHCNJKHL(GameObject BPHHALPPCME)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIUniteRewardDialog, IJMNAOGKDDL);
	}

	public MOMCFLFJNOP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		EIJFLKEIEOB = true;
		NGHOELNANMG = false;
		GNPNEHAOGEL = ((BLBAOLKJKLI.CEGOMBCLFEM != null) ? ((bool)BLBAOLKJKLI.CEGOMBCLFEM) : Singleton<KILGDGPEMBF>.Instance.EPFDPEIEDBM());
		JMMKLONPIPE = GNPNEHAOGEL;
	}

	protected override void INBCAKGPCNG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ == /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void OJGJMCOHDLM()
	{
		Singleton<KILGDGPEMBF>.Instance.HKGFONIOFDM((int KFBBKDNAHNC) =>
		{
			if (KFBBKDNAHNC == -1000001)
			{
				PMOLCIHHPJO(MJILMANNECM: false);
				IAOOMKHPKAL();
				AGBABEOCKBD();
				MCMILPKDCFI();
			}
		});
	}

	private void FNDPOPNPFMI(LoopGridViewItem OIAPNLFMIFI)
	{
		BBIMLMKCBJG iMBDBDFDNLH = new BBIMLMKCBJG(OIAPNLFMIFI.HEBBAPGFALO);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void IJKDHCJDCBO(IEJHBHJDEGA IEILGMKCPBD)
	{
		if (IEILGMKCPBD.JPCDKDEOKMG != null)
		{
			uint aFDKIKMNAHL = IEILGMKCPBD.JPCDKDEOKMG.EHONGMEIAIK;
			LOMLPPMLFJB lOMLPPMLFJB = Singleton<KILGDGPEMBF>.Instance.BAKENJCBIMI(aFDKIKMNAHL);
			uint num = 0u;
			if (lOMLPPMLFJB != null)
			{
				num = Singleton<KILGDGPEMBF>.Instance.DIHOIHKBCLA(lOMLPPMLFJB.IHCHOJFOAAJ, aFDKIKMNAHL);
			}
			IEILGMKCPBD.HDABKPKFCOA(num != 0);
		}
	}

	[CompilerGenerated]
	private void AGJKBMKELKC()
	{
		LoopGridViewItem loopGridViewItem = IGBLNABFKPG.LKJODPPBHEN(NCEBKLCNCCL);
		if (loopGridViewItem != null)
		{
			HGPMGAEKBMA.HPLJKFPDDLE(loopGridViewItem);
		}
	}

	private void EGNDMPIABGF(GameObject BPHHALPPCME)
	{
		uint num = IJMNAOGKDDL.FKJBEHMNAPM;
		if (num != 0)
		{
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.FPMLKKGBGNE.GetDataById(num)?.BJHIGAPDGBP;
			if (repeatedField != null)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIUniteChrDialog, repeatedField);
			}
		}
	}

	private void MCMILPKDCFI()
	{
		if (!GNPNEHAOGEL)
		{
			JMMKLONPIPE = false;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIUniteNewSeasonDialog);
			GNPNEHAOGEL = true;
		}
	}

	[CompilerGenerated]
	private void BACPBCHAOOF(object DGFEBFLBECB)
	{
		GNPNEHAOGEL = false;
		Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
	}

	private void JGMIFJHGDDF(GameObject BPHHALPPCME)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIUniteRecordDialog);
	}

	private void FMGKFHCONNH()
	{
		if (IJMNAOGKDDL != null)
		{
			LOMLPPMLFJB lOMLPPMLFJB = null;
			lOMLPPMLFJB = Singleton<KILGDGPEMBF>.Instance.BAKENJCBIMI(IJMNAOGKDDL.PHFCPKNENHD);
			uint num = 0u;
			int num2 = 0;
			if (lOMLPPMLFJB != null)
			{
				int index = lOMLPPMLFJB.CJMOHNKPPKA.Count - 1;
				num = lOMLPPMLFJB.CJMOHNKPPKA[index];
				num2 = Singleton<KILGDGPEMBF>.Instance.GMNKIEGONGM(IJMNAOGKDDL.PHFCPKNENHD);
				uint.TryParse(lOMLPPMLFJB.FEJHPDMBNJH.Split(';')[0].Split(',')[0].Split(':')[0], out var result);
				ALECGJNLLNK.text = num2.ToString();
				PBNALMNMEMM.text = "/" + num;
				OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(result);
				APCFNMEIDEM.KCDPEBICDPI((int)result, PECOHJBOCGA);
				Color color = HOMJKCMHFCE.BNKHNBLJLLJ(oIJFLKHENML.LLHOLOLDGHL);
				DEAACEKKILK.color = color;
			}
		}
		if (PJNHMCAHPIG != null)
		{
			HDNOCBKKKCH.gameObject.KLCJCELOAKB(PJNHMCAHPIG.MNBCGNIDJGE);
		}
	}
}
