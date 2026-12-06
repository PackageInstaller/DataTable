using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LKCLBDFEJFH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private struct DLBMMBHFHNG
	{
		public GameObject IIHMKDNGOAA;

		public Text GIDBNECCLLE;

		public Text CDJKJBGIPGF;
	}

	[CompilerGenerated]
	private sealed class AALNGDPDLCI
	{
		public BBBFIEDCCGO loveRewardItem;

		public LKCLBDFEJFH _003C_003E4__this;

		public AALNGDPDLCI()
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

		internal void FCONHNFENPO(GameObject x)
		{
			_003C_003E4__this.OJEECEJIDFF(loveRewardItem);
		}
	}

	private EOICOPLMKAL HFFBNOLPGEK;

	private List<DLBMMBHFHNG> IEDJHADICBF = new List<DLBMMBHFHNG>();

	private EBOKHIFNPPP GBABMABCIOM;

	private List<uint> KBLOOOFEFMC = new List<uint>();

	private List<uint> OCBGHPPAEHN = new List<uint>();

	private List<BBBFIEDCCGO> ELHGKDFMHMF = new List<BBBFIEDCCGO>();

	private List<EBOKHIFNPPP> NJFFAFGFKOL;

	private BBBFIEDCCGO EEFANNEKKBG;

	private uint BAIOKKDKODG;

	private bool NDIOAPOKNPA;

	private bool LIJIFBEGPIA;

	private int PLNDEKDFFBJ;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MKKIEBOAPAL;

	private RectTransform KPAMJKOGOPL;

	private Text BAEGEHGFEBI;

	private RectTransform PIPNNGOAIBI;

	private RectTransform BELDFIMLLEP;

	private RectTransform HFGHFMJGDEH;

	private RectTransform CCJDOGJCBGO;

	private Text EMDHPDJJINA;

	private SuperGridScrollerController IGBLNABFKPG;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild FIPPNOKFPGA;

	private RectTransform AMCEGDLMKLJ;

	private Text PCDAIGGMDHP;

	private Text AFCAIHMKMDE;

	private Text DCLHIBHKHKB;

	private Animator KNLOEPNJDIK;

	private RectTransform AOHDPAOICOM;

	private RectTransform MEIKCKMMPII;

	private RectTransform BNMPJJOHGOG;

	private RectTransform MDFIJJNGHLI;

	private RectTransform MCLHOMGAGEK;

	private Text EPCMBLPKIEN;

	private Text ALECGJNLLNK;

	private Text MNNCEGFBCDB;

	private Text PGNJGOFEKHH;

	private RectTransform HNAOCMMBIHD;

	private RectTransform KHNIMJKHHOC;

	private RectTransform HAMIOCAPJIL;

	private void FIGAEPEAOKO()
	{
		NJFFAFGFKOL = Singleton<CBKFICBBIIB>.Instance.FICPIDJGBEA();
		for (int i = 0; i < NJFFAFGFKOL.Count; i++)
		{
			AALNGDPDLCI CS_0024_003C_003E8__locals8 = new AALNGDPDLCI();
			CS_0024_003C_003E8__locals8._003C_003E4__this = this;
			if (ELHGKDFMHMF.Count > i)
			{
				CS_0024_003C_003E8__locals8.loveRewardItem = ELHGKDFMHMF.get_Item(i);
			}
			else
			{
				CS_0024_003C_003E8__locals8.loveRewardItem = new BBBFIEDCCGO(FIPPNOKFPGA.GHHMGPGKEBD());
				ELHGKDFMHMF.Add(CS_0024_003C_003E8__locals8.loveRewardItem);
			}
			CS_0024_003C_003E8__locals8.loveRewardItem.PKBKGFGNFBL(NJFFAFGFKOL.get_Item(i), HFFBNOLPGEK, i);
			MHCKECCEIAH.DCCGIKDBLPO(CS_0024_003C_003E8__locals8.loveRewardItem.IKCABEANHLO).onClick = (GameObject x) =>
			{
				CS_0024_003C_003E8__locals8._003C_003E4__this.OJEECEJIDFF(CS_0024_003C_003E8__locals8.loveRewardItem);
			};
		}
		if (HFFBNOLPGEK.GNJKHHNHNDO.IKFEJIEOGIP < LKPKEOCIFAI.EKOLJCJLCJM.NNGJKGLBDDL)
		{
			OJEECEJIDFF(ELHGKDFMHMF.get_Item((int)HFFBNOLPGEK.GNJKHHNHNDO.IKFEJIEOGIP));
		}
		else
		{
			OJEECEJIDFF(ELHGKDFMHMF.get_Item((int)(LKPKEOCIFAI.EKOLJCJLCJM.NNGJKGLBDDL - 1)));
		}
	}

	private void PLPAJEHLGFB(int JFDBEBMJNEE, LoopGridViewItem FJBGLHBOJJI)
	{
		if (KBLOOOFEFMC.Count > JFDBEBMJNEE)
		{
			uint num = KBLOOOFEFMC.get_Item(JFDBEBMJNEE);
			uint iNBEPFFJIJG = OCBGHPPAEHN.get_Item(JFDBEBMJNEE);
			MJHJCPICCOD mJHJCPICCOD = (MJHJCPICCOD)FJBGLHBOJJI.DMLAAAJAFLL;
			mJHJCPICCOD.AGBIEHDPONB(HOMJKCMHFCE.OMFPOKKFHHO(num), (int)iNBEPFFJIJG, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
			mJHJCPICCOD.FJMNGEOGJKF(HFFBNOLPGEK.GNJKHHNHNDO.IKFEJIEOGIP >= EEFANNEKKBG.GBABMABCIOM.BGFEOLEEFFE);
		}
	}

	private void FNDPOPNPFMI(LoopGridViewItem FJBGLHBOJJI)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0003: Stack underflow*/<< (int)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xA8*/;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void FJNHIPFPBME()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG.gameObject).onClick = (GameObject x) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(MKKIEBOAPAL.gameObject).onClick = (GameObject x) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(PIPNNGOAIBI.gameObject).onClick = (GameObject MDLJCPCEJCM) =>
		{
			if (BAIOKKDKODG == 1)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormArchivesCenterSelectPanel);
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormGiftPanel);
			}
			if (NDIOAPOKNPA)
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDormLoveRewardDialog);
			}
		};
		EBPOFLJGDIC.HEGNACLEPMC(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_LB, HNAOCMMBIHD, GENMBIMPANO);
		EBPOFLJGDIC.HEGNACLEPMC(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_RB, KHNIMJKHHOC, ILIDDHANMEF);
	}

	[CompilerGenerated]
	private void KKDHKLOJAAJ(GameObject MDLJCPCEJCM)
	{
		if (BAIOKKDKODG == 1)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormArchivesCenterSelectPanel);
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormGiftPanel);
		}
		if (NDIOAPOKNPA)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDormLoveRewardDialog);
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		EBPOFLJGDIC.BOMPAAMLPKN();
		for (int i = 0; i < ELHGKDFMHMF.Count; i++)
		{
			ELHGKDFMHMF.get_Item(i).MHEEICBDOEE();
		}
		ELHGKDFMHMF.Clear();
		for (int j = 0; j < IEDJHADICBF.Count; j++)
		{
			Object.Destroy(IEDJHADICBF.get_Item(j).IIHMKDNGOAA);
		}
		IEDJHADICBF.Clear();
		IGBLNABFKPG.NDHGHLJMJKB = 0;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		FJNHIPFPBME();
		NGHOELNANMG = true;
		CCJDOGJCBGO.gameObject.SetActive(value: false);
		HFFBNOLPGEK = Singleton<CBKFICBBIIB>.Instance.HBIKIDDDINF();
		LIJIFBEGPIA = Singleton<CBKFICBBIIB>.Instance.LIMEBACAPIC(HFFBNOLPGEK.OMPKIALFHKL);
		EMDHPDJJINA.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(300045), HFFBNOLPGEK.KHPNDKKKENF.LOFOELMBDBM.EFBNCCHMFCE);
		FIGAEPEAOKO();
		IGBLNABFKPG.FNDPOPNPFMI = FNDPOPNPFMI;
		IGBLNABFKPG.PLPAJEHLGFB = PLPAJEHLGFB;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MKKIEBOAPAL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close1");
		KPAMJKOGOPL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Gift");
		BAEGEHGFEBI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ArchivesDes");
		PIPNNGOAIBI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mBtn_DormLoveGift");
		BELDFIMLLEP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_List");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		CCJDOGJCBGO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DormArchivesCenterUnlock");
		EMDHPDJJINA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChrRepay");
		IGBLNABFKPG = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_List");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		FIPPNOKFPGA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_RewardList");
		AMCEGDLMKLJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LockText");
		PCDAIGGMDHP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lock");
		AFCAIHMKMDE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NoRewards");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		AOHDPAOICOM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GiftList");
		MEIKCKMMPII = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GiftNone");
		BNMPJJOHGOG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AttributeList");
		MDFIJJNGHLI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Attribute1");
		MCLHOMGAGEK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Attribute2");
		EPCMBLPKIEN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Attribute");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		MNNCEGFBCDB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Attribute1");
		PGNJGOFEKHH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num1");
		HNAOCMMBIHD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PS_TabL");
		KHNIMJKHHOC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PS_TabR");
		HAMIOCAPJIL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRewardList");
	}

	private void GENMBIMPANO()
	{
		PLNDEKDFFBJ--;
		if (PLNDEKDFFBJ < 0)
		{
			PLNDEKDFFBJ = 0;
		}
		if (PLNDEKDFFBJ >= ELHGKDFMHMF.Count)
		{
			PLNDEKDFFBJ = ELHGKDFMHMF.Count - 1;
		}
		OJEECEJIDFF(ELHGKDFMHMF.get_Item(PLNDEKDFFBJ));
	}

	public LKCLBDFEJFH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		NGHOELNANMG = true;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			NDIOAPOKNPA = (bool)BLBAOLKJKLI.CEGOMBCLFEM;
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		for (int i = 0; i < ELHGKDFMHMF.Count; i++)
		{
			ELHGKDFMHMF.get_Item(i).HCBMGOFIGLH();
		}
		Singleton<AccountNetCmdHandler>.Instance.LGKODDCCNKH(AccountNetCmdHandler.GAOFFMFLDNB.Vow);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	public void JIOAFNAOKFI(uint FPCNONMLGJO)
	{
		GBABMABCIOM = LKPKEOCIFAI.MDMCPGJELFF.GetDataById(FPCNONMLGJO);
		if (LIJIFBEGPIA || (!LIJIFBEGPIA && FPCNONMLGJO <= LKPKEOCIFAI.EKOLJCJLCJM.BONBNPEBLOM))
		{
			KBLOOOFEFMC = Singleton<CBKFICBBIIB>.Instance.BLINFIKNOML(GBABMABCIOM);
			OCBGHPPAEHN = Singleton<CBKFICBBIIB>.Instance.FPOKJMNDGJJ();
			if (KBLOOOFEFMC.Count == 0)
			{
				AFCAIHMKMDE.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(300055), HFFBNOLPGEK.KHPNDKKKENF.LOFOELMBDBM.EFBNCCHMFCE);
			}
			else
			{
				AFCAIHMKMDE.text = "";
			}
			if (FPCNONMLGJO == 1)
			{
				BAIOKKDKODG = 1u;
				AMCEGDLMKLJ.gameObject.SetActive(value: false);
				DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(300054);
				MEIKCKMMPII.gameObject.SetActive(value: true);
				AOHDPAOICOM.gameObject.SetActive(value: false);
				BNMPJJOHGOG.gameObject.SetActive(value: false);
			}
			else
			{
				if (HFFBNOLPGEK.GNJKHHNHNDO.IKFEJIEOGIP >= FPCNONMLGJO)
				{
					BAIOKKDKODG = 1u;
					AMCEGDLMKLJ.gameObject.SetActive(value: false);
					DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(300054);
				}
				else
				{
					BAIOKKDKODG = 2u;
					DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(300053);
					PCDAIGGMDHP.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(300009), FPCNONMLGJO);
					AMCEGDLMKLJ.gameObject.SetActive(value: true);
				}
				AOHDPAOICOM.gameObject.SetActive(value: true);
				MEIKCKMMPII.gameObject.SetActive(value: false);
				IGBLNABFKPG.NDHGHLJMJKB = KBLOOOFEFMC.Count;
				IGBLNABFKPG.OOBMAFNFHCM();
				MDFIJJNGHLI.gameObject.SetActive(value: false);
				MCLHOMGAGEK.gameObject.SetActive(value: false);
				List<string> list = Singleton<CBKFICBBIIB>.Instance.KCILCJMKPKK(GBABMABCIOM.FKHILEHKBOL);
				List<string> list2 = Singleton<CBKFICBBIIB>.Instance.KPDALLMGIGI();
				if (list.Count > 0)
				{
					EPCMBLPKIEN.text = list.get_Item(0);
					ALECGJNLLNK.text = $"+{list2.get_Item(0)}";
					MDFIJJNGHLI.gameObject.SetActive(value: true);
				}
				if (list.Count > 1)
				{
					MNNCEGFBCDB.text = list.get_Item(1);
					PGNJGOFEKHH.text = $"+{list2.get_Item(1)}";
					MCLHOMGAGEK.gameObject.SetActive(value: true);
				}
				BNMPJJOHGOG.gameObject.SetActive(list.Count > 0);
			}
			BEKMOCFCILD(FPCNONMLGJO);
		}
		else
		{
			BAEGEHGFEBI.text = HOMJKCMHFCE.OEFJKLGKDEC(300056);
			AFCAIHMKMDE.text = HOMJKCMHFCE.OEFJKLGKDEC(300056);
			AOHDPAOICOM.gameObject.SetActive(value: false);
			BNMPJJOHGOG.gameObject.SetActive(value: false);
			MEIKCKMMPII.gameObject.SetActive(value: true);
			AMCEGDLMKLJ.gameObject.SetActive(value: false);
			PIPNNGOAIBI.gameObject.SetActive(value: false);
		}
	}

	private void ILIDDHANMEF()
	{
		PLNDEKDFFBJ++;
		if (PLNDEKDFFBJ < 0)
		{
			PLNDEKDFFBJ = 0;
		}
		if (PLNDEKDFFBJ >= ELHGKDFMHMF.Count)
		{
			PLNDEKDFFBJ = ELHGKDFMHMF.Count - 1;
		}
		OJEECEJIDFF(ELHGKDFMHMF.get_Item(PLNDEKDFFBJ));
	}

	private void BEKMOCFCILD(uint FPCNONMLGJO)
	{
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		if (Singleton<CBKFICBBIIB>.Instance.LPMPMGEDEHC(HFFBNOLPGEK.OMPKIALFHKL) && Singleton<CBKFICBBIIB>.Instance.LIMEBACAPIC(HFFBNOLPGEK.OMPKIALFHKL))
		{
			if (GBABMABCIOM.IHLBHNFAMGG != 0)
			{
				MLIJHIJMPPP mLIJHIJMPPP = Singleton<CBKFICBBIIB>.Instance.IELFNKBFFPE(HFFBNOLPGEK.OMPKIALFHKL, GBABMABCIOM.IHLBHNFAMGG);
				if (mLIJHIJMPPP != null)
				{
					list.Add(HOMJKCMHFCE.OEFJKLGKDEC(300040));
					list2.Add(mLIJHIJMPPP.FGEANDDHBBM.EFBNCCHMFCE);
				}
			}
			if (GBABMABCIOM.LLDNGHMDOKF != 0)
			{
				AHBNJLPOPOA aHBNJLPOPOA = Singleton<CBKFICBBIIB>.Instance.AJNCDBKJGNE(HFFBNOLPGEK.OMPKIALFHKL, GBABMABCIOM.LLDNGHMDOKF);
				if (aHBNJLPOPOA != null)
				{
					list.Add(HOMJKCMHFCE.OEFJKLGKDEC(300041));
					list2.Add(JPKBLHJDOAI.MEKONCAOKFG(aHBNJLPOPOA.LOFOELMBDBM));
				}
			}
			if (GBABMABCIOM.CFOCGEJILOI != 0)
			{
				NPMNHFOAPPF nPMNHFOAPPF = Singleton<CBKFICBBIIB>.Instance.OHCKBOKICBP(HFFBNOLPGEK.OMPKIALFHKL, GBABMABCIOM.CFOCGEJILOI);
				if (nPMNHFOAPPF != null)
				{
					list.Add(HOMJKCMHFCE.OEFJKLGKDEC(300042));
					list2.Add(JPKBLHJDOAI.MEKONCAOKFG(nPMNHFOAPPF.HCOFMKGEPLK));
				}
			}
			for (int i = 0; i < list.Count; i++)
			{
				DLBMMBHFHNG item;
				if (IEDJHADICBF.Count > i)
				{
					item = IEDJHADICBF.get_Item(i);
				}
				else
				{
					GameObject gameObject = Object.Instantiate(CCJDOGJCBGO.gameObject, HFGHFMJGDEH);
					gameObject.transform.SetAsLastSibling();
					gameObject.SetActive(value: true);
					item = BLFBIAHKNOP(gameObject);
					IEDJHADICBF.Add(item);
				}
				item.IIHMKDNGOAA.SetActive(value: true);
				item.GIDBNECCLLE.text = list.get_Item(i);
				item.CDJKJBGIPGF.text = list2.get_Item(i);
			}
			if (list.Count == 0)
			{
				BELDFIMLLEP.gameObject.SetActive(value: false);
				PIPNNGOAIBI.gameObject.SetActive(value: false);
				if (FPCNONMLGJO >= LKPKEOCIFAI.EKOLJCJLCJM.NNGJKGLBDDL)
				{
					BAEGEHGFEBI.text = HOMJKCMHFCE.OEFJKLGKDEC(300056);
				}
				else
				{
					BAEGEHGFEBI.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(300044), HFFBNOLPGEK.KHPNDKKKENF.LOFOELMBDBM.EFBNCCHMFCE);
				}
			}
			else
			{
				BAEGEHGFEBI.text = "";
				BELDFIMLLEP.gameObject.SetActive(value: true);
				PIPNNGOAIBI.gameObject.SetActive(value: true);
			}
		}
		else
		{
			BAEGEHGFEBI.text = HOMJKCMHFCE.OEFJKLGKDEC(300056);
			BELDFIMLLEP.gameObject.SetActive(value: false);
			PIPNNGOAIBI.gameObject.SetActive(value: false);
		}
		if (IEDJHADICBF.Count > list.Count)
		{
			for (int j = list.Count; j < IEDJHADICBF.Count; j++)
			{
				IEDJHADICBF.get_Item(j).IIHMKDNGOAA.SetActive(value: false);
			}
		}
	}

	private DLBMMBHFHNG BLFBIAHKNOP(GameObject IIHMKDNGOAA)
	{
		return new DLBMMBHFHNG
		{
			IIHMKDNGOAA = IIHMKDNGOAA,
			GIDBNECCLLE = IIHMKDNGOAA.transform.Find("Text_Type").GetComponent<Text>(),
			CDJKJBGIPGF = IIHMKDNGOAA.transform.Find("Text_Title").GetComponent<Text>()
		};
	}

	public void OJEECEJIDFF(BBBFIEDCCGO IOMMBJCBOLC)
	{
		if (EEFANNEKKBG == null || EEFANNEKKBG.JFDBEBMJNEE != IOMMBJCBOLC.JFDBEBMJNEE)
		{
			PLNDEKDFFBJ = IOMMBJCBOLC.JFDBEBMJNEE;
			EEFANNEKKBG?.HPLJKFPDDLE(GFDABLKFBKG: false);
			EEFANNEKKBG = IOMMBJCBOLC;
			EEFANNEKKBG.HPLJKFPDDLE(GFDABLKFBKG: true);
			JIOAFNAOKFI(EEFANNEKKBG.GBABMABCIOM.BGFEOLEEFFE);
			KNLOEPNJDIK.SetTrigger("Tab_FadeIn");
		}
		HNPDKPBBNJF.EJIOKCJNFOL(HNAOCMMBIHD, PLNDEKDFFBJ > 0);
		HNPDKPBBNJF.EJIOKCJNFOL(KHNIMJKHHOC, PLNDEKDFFBJ < ELHGKDFMHMF.Count - 1);
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}
}
