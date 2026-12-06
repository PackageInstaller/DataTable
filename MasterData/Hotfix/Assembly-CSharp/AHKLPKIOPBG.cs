using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AHKLPKIOPBG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class ENKFCBGKOKM
	{
		public FKDNMALGPJJ cpData;

		public FONGOMICIAJ item;

		public AHKLPKIOPBG _003C_003E4__this;

		internal void DNDPOJBCACP(GameObject x)
		{
			_003C_003E4__this.GJGAHNECKFK(cpData, item.FBLOLLOFEGM);
		}

		public ENKFCBGKOKM()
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

	private CLHFHGJABNF AMNLAPCHKLM;

	private Dictionary<int, FKDNMALGPJJ> CMPLEDNGBHG = new Dictionary<int, FKDNMALGPJJ>();

	public int MMNKMDNMDCA = -1;

	private long OOIEDNONODL;

	private List<FONGOMICIAJ> LDLHNCPIDOG = new List<FONGOMICIAJ>();

	private NBMHIEOAJJH LMFMAKKDNMJ = new NBMHIEOAJJH();

	private LuaBindingNew EBPOFLJGDIC;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private Text ALECGJNLLNK;

	private RectTransform EDFLIDPIOJB;

	private RectTransform PAIMEAMDOHG;

	private RectTransform FOAMHCANCNA;

	private RectTransform IIGEKFHDNBJ;

	private GFButton GJMNMFDEFAF;

	private ScrollListChild HFGHFMJGDEH;

	private Image HFNICJKPMAH;

	private Image GBPKIOJKBPO;

	private Text DCLHIBHKHKB;

	private Text HADEJOFJPGF;

	private Text JLANDIPLNBF;

	private Animator KNLOEPNJDIK;

	private RectTransform HDNOCBKKKCH;

	public void GJGAHNECKFK(FKDNMALGPJJ DMLAAAJAFLL, int JFDBEBMJNEE)
	{
		if (MMNKMDNMDCA != JFDBEBMJNEE)
		{
			DDENIJADGMB(DMLAAAJAFLL, JFDBEBMJNEE);
			LAPJKEEMGFK();
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		OOIEDNONODL = 0L;
	}

	public void IDFEGIMKOEM(uint BHOGADKFOCF, bool IGFDKGHPMNP)
	{
		uint dEMPCKPCKPG = (uint)HNPDKPBBNJF.PKJPHFKJKFG(AMNLAPCHKLM.PAPJDGEPNMB);
		uint gLMHFKJLMDP = 0u;
		if (AMNLAPCHKLM.NMELFILMEOH.Count > 0)
		{
			gLMHFKJLMDP = AMNLAPCHKLM.NMELFILMEOH[0];
		}
		else
		{
			Debug.LogError("[Oss] GunId is null!!!");
		}
		uint mDKCFBGGFFA = 1u;
		LMFMAKKDNMJ.EHHDIGMOFAA(dEMPCKPCKPG, gLMHFKJLMDP, mDKCFBGGFFA, BHOGADKFOCF, IGFDKGHPMNP);
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.GunPlotLog, null, LMFMAKKDNMJ);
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

	public void LAPJKEEMGFK()
	{
		foreach (FONGOMICIAJ item in LDLHNCPIDOG)
		{
			item.NILJJOGEGOD.interactable = item.FBLOLLOFEGM != MMNKMDNMDCA;
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		FJNHIPFPBME();
		Singleton<DMDCDBLCFBL>.Instance.MMOGHNEJENN((int)Singleton<DMDCDBLCFBL>.Instance.PNODHKOJGIE(1u));
		JBPKCCPHNCO();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		EDFLIDPIOJB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Read");
		PAIMEAMDOHG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Unread");
		FOAMHCANCNA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgLock");
		IIGEKFHDNBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgStart");
		GJMNMFDEFAF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Round");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTrans_Content");
		HFNICJKPMAH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Round");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		HADEJOFJPGF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PlotName");
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
	}

	public AHKLPKIOPBG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			AMNLAPCHKLM = BLBAOLKJKLI.CEGOMBCLFEM as CLHFHGJABNF;
		}
	}

	private void FJNHIPFPBME()
	{
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA.gameObject).onClick = (GameObject x) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIArchivesCenterChrPlotPanelV2);
		};
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN.gameObject).onClick = (GameObject x) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(GJMNMFDEFAF.gameObject).onClick = (GameObject MDLJCPCEJCM) =>
		{
			if (OOIEDNONODL == 0L || DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - OOIEDNONODL > 2)
			{
				OOIEDNONODL = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
				KECMOMBLHJL.CJCFMJDCPML(CMPLEDNGBHG.get_Item(MMNKMDNMDCA - 1).IHCHOJFOAAJ, (Action EKKHGACDHMG, bool IGFDKGHPMNP) =>
				{
					Singleton<DMDCDBLCFBL>.Instance.MMOGHNEJENN(MMNKMDNMDCA);
					JBPKCCPHNCO();
					IDFEGIMKOEM(CMPLEDNGBHG.get_Item(MMNKMDNMDCA - 1).IHCHOJFOAAJ, IGFDKGHPMNP);
				});
			}
		};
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

	public void DDENIJADGMB(FKDNMALGPJJ DMLAAAJAFLL, int JFDBEBMJNEE)
	{
		KNLOEPNJDIK.SetBool("Switch", value: true);
		int num = Singleton<DMDCDBLCFBL>.Instance.FNOFCEDDPOC(DMLAAAJAFLL.IHCHOJFOAAJ);
		MMNKMDNMDCA = JFDBEBMJNEE;
		ALECGJNLLNK.text = "0" + JFDBEBMJNEE;
		HADEJOFJPGF.text = JPKBLHJDOAI.MEKONCAOKFG(DMLAAAJAFLL.LOFOELMBDBM);
		FOAMHCANCNA.gameObject.SetActive(value: false);
		IIGEKFHDNBJ.gameObject.SetActive(value: true);
		HDNOCBKKKCH.gameObject.SetActive(value: false);
		JLANDIPLNBF.text = HOMJKCMHFCE.OEFJKLGKDEC(110050);
		EDFLIDPIOJB.gameObject.SetActive(num == 1);
		PAIMEAMDOHG.gameObject.SetActive(num != 1 && DMLAAAJAFLL.AGIAEBKPEIM.Count > 0);
	}

	public void JBPKCCPHNCO()
	{
		DCLHIBHKHKB.text = AMNLAPCHKLM.LOFOELMBDBM.EFBNCCHMFCE;
		GBPKIOJKBPO.sprite = APCFNMEIDEM.AFIPGJBMFPD("Img_ArchivesCenter_ChrCD_" + AMNLAPCHKLM.KDOFGHLOOCC);
		HFNICJKPMAH.color = OGHFECDKBND.JPDCCPKBBJJ(AMNLAPCHKLM.DEMILDDLMBN);
		GBPKIOJKBPO.sprite = APCFNMEIDEM.AFIPGJBMFPD("Img_ArchivesCenter_ChrCD_" + AMNLAPCHKLM.KDOFGHLOOCC);
		HFNICJKPMAH.color = OGHFECDKBND.JPDCCPKBBJJ(AMNLAPCHKLM.DEMILDDLMBN);
		List<uint> list = Singleton<DMDCDBLCFBL>.Instance.BMPDHNJBMDA(AMNLAPCHKLM.NMELFILMEOH[0]);
		FONGOMICIAJ fONGOMICIAJ = null;
		FKDNMALGPJJ fKDNMALGPJJ = null;
		int num = Singleton<DMDCDBLCFBL>.Instance.GJDKEOPACFF();
		for (int i = 0; i < list.Count; i++)
		{
			ENKFCBGKOKM CS_0024_003C_003E8__locals14 = new ENKFCBGKOKM();
			CS_0024_003C_003E8__locals14._003C_003E4__this = this;
			CS_0024_003C_003E8__locals14.cpData = LKPKEOCIFAI.LJHBBHBCDBE.GetDataById(list.get_Item(i));
			int jFDBEBMJNEE = i + 1;
			if (LDLHNCPIDOG.Count > i)
			{
				CS_0024_003C_003E8__locals14.item = LDLHNCPIDOG.get_Item(i);
			}
			else
			{
				CS_0024_003C_003E8__locals14.item = new FONGOMICIAJ(HFGHFMJGDEH.GHHMGPGKEBD());
				LDLHNCPIDOG.Add(CS_0024_003C_003E8__locals14.item);
			}
			CS_0024_003C_003E8__locals14.item.BIEEOMKECLI(JMIBAFKJDJF: true);
			CS_0024_003C_003E8__locals14.item.PKBKGFGNFBL(CS_0024_003C_003E8__locals14.cpData, jFDBEBMJNEE, AMNLAPCHKLM);
			MHCKECCEIAH.DCCGIKDBLPO(CS_0024_003C_003E8__locals14.item.NILJJOGEGOD.gameObject).onClick = (GameObject x) =>
			{
				CS_0024_003C_003E8__locals14._003C_003E4__this.GJGAHNECKFK(CS_0024_003C_003E8__locals14.cpData, CS_0024_003C_003E8__locals14.item.FBLOLLOFEGM);
			};
			CMPLEDNGBHG.set_Item(i, CS_0024_003C_003E8__locals14.cpData);
			if (i == num - 1)
			{
				fONGOMICIAJ = LDLHNCPIDOG.get_Item(i);
				fKDNMALGPJJ = CS_0024_003C_003E8__locals14.cpData;
			}
		}
		if (fONGOMICIAJ != null && fKDNMALGPJJ != null)
		{
			MMNKMDNMDCA = -1;
			GJGAHNECKFK(fKDNMALGPJJ, fONGOMICIAJ.FBLOLLOFEGM);
		}
		if (LDLHNCPIDOG.Count > list.Count)
		{
			for (int num2 = list.Count; num2 < LDLHNCPIDOG.Count; num2++)
			{
				LDLHNCPIDOG.get_Item(num2).BIEEOMKECLI(JMIBAFKJDJF: false);
			}
		}
	}

	[CompilerGenerated]
	private void NMBEPGHNMNK(GameObject MDLJCPCEJCM)
	{
		if (OOIEDNONODL == 0L || DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - OOIEDNONODL > 2)
		{
			OOIEDNONODL = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			KECMOMBLHJL.CJCFMJDCPML(CMPLEDNGBHG.get_Item(MMNKMDNMDCA - 1).IHCHOJFOAAJ, (Action EKKHGACDHMG, bool IGFDKGHPMNP) =>
			{
				Singleton<DMDCDBLCFBL>.Instance.MMOGHNEJENN(MMNKMDNMDCA);
				JBPKCCPHNCO();
				IDFEGIMKOEM(CMPLEDNGBHG.get_Item(MMNKMDNMDCA - 1).IHCHOJFOAAJ, IGFDKGHPMNP);
			});
		}
	}

	[CompilerGenerated]
	private void FBPPEEMJHBD(Action EKKHGACDHMG, bool IGFDKGHPMNP)
	{
		Singleton<DMDCDBLCFBL>.Instance.MMOGHNEJENN(MMNKMDNMDCA);
		JBPKCCPHNCO();
		IDFEGIMKOEM(CMPLEDNGBHG.get_Item(MMNKMDNMDCA - 1).IHCHOJFOAAJ, IGFDKGHPMNP);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		OOIEDNONODL = 0L;
		MMNKMDNMDCA = -1;
		for (int num = LDLHNCPIDOG.Count - 1; num >= 0; num--)
		{
			LDLHNCPIDOG.get_Item(num).MHEEICBDOEE();
		}
		LDLHNCPIDOG.Clear();
	}
}
