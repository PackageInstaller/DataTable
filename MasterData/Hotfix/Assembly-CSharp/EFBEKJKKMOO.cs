using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EFBEKJKKMOO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class ADPGKMCIEOF
	{
		public EFBEKJKKMOO _003C_003E4__this;

		public NEMCMBPHKDB item;

		public ADPGKMCIEOF()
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

		internal void BICOMKGPMGH()
		{
			if (_003C_003E4__this.LIBOMDLGFNL?.IHCHOJFOAAJ != item.DMLAAAJAFLL.IHCHOJFOAAJ)
			{
				_003C_003E4__this.OAJACBBNKCN(item, item.DMLAAAJAFLL);
			}
		}
	}

	private JBMCOJOIJKO.FNFAPNNDOMG.HNAFMFPLIFC.NEGJIGMKIEN.KEMIPLBBEKO GONBBCOBHHE;

	private NEMCMBPHKDB FIJGLHMJBIJ;

	private PLLDEKBIMMH LIBOMDLGFNL;

	private HCPMEFFIMNA FCPNBPDGMLB;

	private List<PLLDEKBIMMH> BBEJBOKIEEH;

	private MBEMPBFAGAM PNKNDMNEGDK;

	private uint FAFFJAMCEKH;

	private EGFPNOOBJKL ELBANEKBNJJ;

	private int CAFIBOIIPLB;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Image GCLAMIDCKEG;

	private Text ALECGJNLLNK;

	private GFButton LDCNPBDAFHA;

	private Text PGNJGOFEKHH;

	private SuperGridScrollerController IGBLNABFKPG;

	private Text MDPHBEDHNFI;

	private RectTransform FAMPMOOJCMA;

	private Text CACFOENHGOB;

	private Button GHDMDAPFCCB;

	private Image FDDLDACIDGD;

	private RectTransform KJLEGJJEJCA;

	private Button MKKIEBOAPAL;

	private RectTransform DHFBODKIKHC;

	private Text BALPIFAECBK;

	private Text POLLHGLNHMB;

	private Text EGGFMCMCMOK;

	private unsafe void CPEDBGDJBEP()
	{
		BPEABJHNNOE.JFHELBAHNIM(EANLGNOHIBE);
		GDAFPBPJKPG.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			//IL_0004: Invalid comparison between Unknown and F4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((float)/*Error near IL_0006: Stack underflow*/ >= (float)(*(int*)(nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		});
		GHDMDAPFCCB.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			if (CAFIBOIIPLB < FAFFJAMCEKH)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(410187));
			}
			else
			{
				Singleton<HNODGCDADKL>.Instance.PGOLBOPGEIE(0u, LIBOMDLGFNL.IHCHOJFOAAJ, IFNKOGPEFBM: false, (int FBALCCPOKGO) =>
				{
					if (FBALCCPOKGO == -1000001)
					{
						PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(106013));
						CAFIBOIIPLB -= (int)FAFFJAMCEKH;
						Singleton<HNODGCDADKL>.Instance.NDKIPBHOJJJ += FAFFJAMCEKH;
						GONBBCOBHHE.APILFIADOAO.Add(LIBOMDLGFNL.IHCHOJFOAAJ);
						IGBLNABFKPG.OOBMAFNFHCM();
						OPAPAIAPOKA();
					}
				});
			}
		});
		LDCNPBDAFHA.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			if (GONBBCOBHHE.FGGEABAEABB != 0)
			{
				Singleton<HNODGCDADKL>.Instance.DINGPKOIFIG((int ret) =>
				{
					if (ret == -1000001)
					{
						PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(270207));
					}
				});
			}
		});
		ELBANEKBNJJ = LKPKEOCIFAI.BIADPCJEOHB.GetDataById(Singleton<HNODGCDADKL>.Instance.MMMLMLCMHGC);
		BBEJBOKIEEH = Singleton<HNODGCDADKL>.Instance.PIKAKBNNCFL(GONBBCOBHHE);
		PNKNDMNEGDK = Singleton<HNODGCDADKL>.Instance.BFGLPEKIFHE();
		LIBOMDLGFNL = BBEJBOKIEEH.get_Item(0);
		IGBLNABFKPG.FNDPOPNPFMI = IMEGMNLEKDE;
		IGBLNABFKPG.PLPAJEHLGFB = IBKHNIKNMJB;
		IGBLNABFKPG.NDHGHLJMJKB = BBEJBOKIEEH.Count;
		IGBLNABFKPG.CHMBEHKCGJE(0);
		IGBLNABFKPG.OOBMAFNFHCM();
		if (ELBANEKBNJJ != null)
		{
			GCLAMIDCKEG.sprite = APCFNMEIDEM.IIJIOGDLGDF(ELBANEKBNJJ.NPFDCMCMNDA);
			FDDLDACIDGD.sprite = APCFNMEIDEM.IIJIOGDLGDF(ELBANEKBNJJ.NPFDCMCMNDA);
		}
		OPAPAIAPOKA();
		PGNJGOFEKHH.text = $"{GONBBCOBHHE.FGGEABAEABB}/{GONBBCOBHHE.AAMJMDEBHMH}";
		LDCNPBDAFHA.gameObject.JMHGAPHAOEO(GONBBCOBHHE.FGGEABAEABB != 0);
	}

	protected void PMFPKGHKKNI()
	{
		if (GONBBCOBHHE.APILFIADOAO.Count >= BBEJBOKIEEH.Count)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIActivityTourStoreDialog);
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnFinishShopEvent, null, null);
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIActivityTourStoreDialog);
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnFinishShopEvent, null, null);
		}
	}

	[CompilerGenerated]
	private unsafe void DAJHBNKBGPL(GameObject PJIBLJBPEAO)
	{
		//IL_0004: Invalid comparison between Unknown and F4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((float)/*Error near IL_0006: Stack underflow*/ >= (float)(*(int*)(nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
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

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	[CompilerGenerated]
	private void JPJEDBNCMJK(GameObject PJIBLJBPEAO)
	{
		if (CAFIBOIIPLB < FAFFJAMCEKH)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(410187));
			return;
		}
		Singleton<HNODGCDADKL>.Instance.PGOLBOPGEIE(0u, LIBOMDLGFNL.IHCHOJFOAAJ, IFNKOGPEFBM: false, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == -1000001)
			{
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(106013));
				CAFIBOIIPLB -= (int)FAFFJAMCEKH;
				Singleton<HNODGCDADKL>.Instance.NDKIPBHOJJJ += FAFFJAMCEKH;
				GONBBCOBHHE.APILFIADOAO.Add(LIBOMDLGFNL.IHCHOJFOAAJ);
				IGBLNABFKPG.OOBMAFNFHCM();
				OPAPAIAPOKA();
			}
		});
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

	protected void OAJACBBNKCN(NEMCMBPHKDB OHIEPLEMKIC, PLLDEKBIMMH NJGENGMECOO)
	{
		if (FIJGLHMJBIJ != null)
		{
			FIJGLHMJBIJ.NKKEJDKGIKJ(GFDABLKFBKG: false);
		}
		FIJGLHMJBIJ = OHIEPLEMKIC;
		LIBOMDLGFNL = NJGENGMECOO;
		FCPNBPDGMLB = LKPKEOCIFAI.MCICFOEIDJE.GetDataById(LIBOMDLGFNL.AIGDKNCFJMJ[0]);
		FIJGLHMJBIJ.NKKEJDKGIKJ(GFDABLKFBKG: true);
		MDPHBEDHNFI.text = FCPNBPDGMLB.LOFOELMBDBM.EFBNCCHMFCE;
		EGGFMCMCMOK.text = FCPNBPDGMLB.CKDEHPPKOEB.EFBNCCHMFCE;
		FAFFJAMCEKH = (uint)FIJGLHMJBIJ.FAFFJAMCEKH;
		CACFOENHGOB.text = FIJGLHMJBIJ.FAFFJAMCEKH.ToString();
		if (CAFIBOIIPLB < FAFFJAMCEKH)
		{
			CACFOENHGOB.color = new Color(215f / 255f, 84f / 255f, 84f / 255f);
		}
		else
		{
			CACFOENHGOB.color = new Color(26f / 255f, 44f / 255f, 0.2f);
		}
		int num = GONBBCOBHHE.APILFIADOAO.IndexOf(NJGENGMECOO.IHCHOJFOAAJ);
		FAMPMOOJCMA.gameObject.SetActive(num != -1);
		KJLEGJJEJCA.gameObject.SetActive(num == -1);
		bool flag = Singleton<HNODGCDADKL>.Instance.FFNMEONPMHE(LIBOMDLGFNL.IHCHOJFOAAJ);
		POLLHGLNHMB.text = (flag ? HOMJKCMHFCE.OEFJKLGKDEC(410205) : HOMJKCMHFCE.OEFJKLGKDEC(410256));
		bool flag2 = Singleton<HNODGCDADKL>.Instance.AGEHAEGLIKC(LIBOMDLGFNL.IHCHOJFOAAJ, out var MOCNOCHBIGD, HBIDGALKIGH: true);
		DHFBODKIKHC.KJKHOEOBEPE(!flag2);
		if (!flag2)
		{
			BALPIFAECBK.text = MOCNOCHBIGD;
		}
	}

	[CompilerGenerated]
	private unsafe void KDOICKHNDMJ()
	{
		//IL_0004: Invalid comparison between Unknown and F4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((float)/*Error near IL_0006: Stack underflow*/ >= (float)(*(int*)(nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private unsafe void HPJFGOMMBCF()
	{
		KOLLBCBJPCF.CPABNECANMF(KeyCode.Escape, () =>
		{
			//IL_0004: Invalid comparison between Unknown and F4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((float)/*Error near IL_0006: Stack underflow*/ >= (float)(*(int*)(nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		});
	}

	[CompilerGenerated]
	private void EGAOLLLEPAO(GameObject PJIBLJBPEAO)
	{
		if (GONBBCOBHHE.FGGEABAEABB == 0)
		{
			return;
		}
		Singleton<HNODGCDADKL>.Instance.DINGPKOIFIG((int ret) =>
		{
			if (ret == -1000001)
			{
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(270207));
			}
		});
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		FIJGLHMJBIJ.NKKEJDKGIKJ(GFDABLKFBKG: false);
		FIJGLHMJBIJ?.MHEEICBDOEE();
		FIJGLHMJBIJ = null;
		LIBOMDLGFNL = null;
		KOLLBCBJPCF.HBOFFMCBFLO(KeyCode.Escape);
	}

	public void DOPOJMJGCLP(JBMCOJOIJKO.FNFAPNNDOMG.HNAFMFPLIFC.NEGJIGMKIEN.KEMIPLBBEKO DMLAAAJAFLL)
	{
		GONBBCOBHHE = DMLAAAJAFLL;
		BBEJBOKIEEH = Singleton<HNODGCDADKL>.Instance.PIKAKBNNCFL(GONBBCOBHHE);
		LIBOMDLGFNL = BBEJBOKIEEH.get_Item(0);
		IGBLNABFKPG.NDHGHLJMJKB = BBEJBOKIEEH.Count;
		IGBLNABFKPG.CHMBEHKCGJE(0);
		IGBLNABFKPG.OOBMAFNFHCM();
		OPAPAIAPOKA();
		PGNJGOFEKHH.text = $"{GONBBCOBHHE.FGGEABAEABB}/{GONBBCOBHHE.AAMJMDEBHMH}";
		LDCNPBDAFHA.gameObject.JMHGAPHAOEO(GONBBCOBHHE.FGGEABAEABB != 0);
	}

	[CompilerGenerated]
	private void BHLAOIKKLGC(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(106013));
			CAFIBOIIPLB -= (int)FAFFJAMCEKH;
			Singleton<HNODGCDADKL>.Instance.NDKIPBHOJJJ += FAFFJAMCEKH;
			GONBBCOBHHE.APILFIADOAO.Add(LIBOMDLGFNL.IHCHOJFOAAJ);
			IGBLNABFKPG.OOBMAFNFHCM();
			OPAPAIAPOKA();
		}
	}

	public EFBEKJKKMOO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		GONBBCOBHHE = BLBAOLKJKLI.CEGOMBCLFEM as JBMCOJOIJKO.FNFAPNNDOMG.HNAFMFPLIFC.NEGJIGMKIEN.KEMIPLBBEKO;
	}

	public void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem FDMMKGKDJHI)
	{
		ADPGKMCIEOF CS_0024_003C_003E8__locals10 = new ADPGKMCIEOF();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		PLLDEKBIMMH pLLDEKBIMMH = BBEJBOKIEEH.get_Item(JFDBEBMJNEE);
		CS_0024_003C_003E8__locals10.item = (NEMCMBPHKDB)FDMMKGKDJHI.DMLAAAJAFLL;
		CS_0024_003C_003E8__locals10.item.PKBKGFGNFBL(pLLDEKBIMMH, PNKNDMNEGDK, ELBANEKBNJJ, GONBBCOBHHE);
		if (LIBOMDLGFNL?.IHCHOJFOAAJ == pLLDEKBIMMH.IHCHOJFOAAJ)
		{
			OAJACBBNKCN(CS_0024_003C_003E8__locals10.item, pLLDEKBIMMH);
		}
		CS_0024_003C_003E8__locals10.item.NIALENCKBPJ.onClick.AddListener(() =>
		{
			if (CS_0024_003C_003E8__locals10._003C_003E4__this.LIBOMDLGFNL?.IHCHOJFOAAJ != CS_0024_003C_003E8__locals10.item.DMLAAAJAFLL.IHCHOJFOAAJ)
			{
				CS_0024_003C_003E8__locals10._003C_003E4__this.OAJACBBNKCN(CS_0024_003C_003E8__locals10.item, CS_0024_003C_003E8__locals10.item.DMLAAAJAFLL);
			}
		});
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		LDCNPBDAFHA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Refresh");
		PGNJGOFEKHH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num1");
		IGBLNABFKPG = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_List");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		FAMPMOOJCMA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Sold");
		CACFOENHGOB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num2");
		GHDMDAPFCCB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Buy");
		FDDLDACIDGD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Item");
		KJLEGJJEJCA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Btn");
		MKKIEBOAPAL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close1");
		DHFBODKIKHC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpForbid");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		POLLHGLNHMB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Type");
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content");
	}

	private void OPAPAIAPOKA()
	{
		ALECGJNLLNK.text = CAFIBOIIPLB.ToString();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BPEABJHNNOE.JFHELBAHNIM(EANLGNOHIBE);
		CAFIBOIIPLB = Singleton<HNODGCDADKL>.Instance.CFPDINLKEEA;
		CPEDBGDJBEP();
		HPJFGOMMBCF();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	public void IMEGMNLEKDE(LoopGridViewItem FJBGLHBOJJI)
	{
		NEMCMBPHKDB iMBDBDFDNLH = new NEMCMBPHKDB(FJBGLHBOJJI.HEBBAPGFALO);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}
}
