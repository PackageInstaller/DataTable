using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NGCHAJCANOD : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class FPDDFMJAHLN
	{
		public uint ILGBDNIJIBM;

		public FPDDFMJAHLN()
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

	private class MMPJENJOJNE
	{
		private Text DCLHIBHKHKB;

		private RectTransform HCCCMKBBEIF;

		private GFButton CMABLGIBKDK;

		private Action<uint> GPIPHCCKPAL;

		[CompilerGenerated]
		private uint LPHIPICEKGA__BackingField;

		public uint OBMPCABEPHF
		{
			[CompilerGenerated]
			get
			{
				return LPHIPICEKGA__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				LPHIPICEKGA__BackingField = value;
			}
		}

		[CompilerGenerated]
		private void DDNIAJLAHML(GameObject NAPOICNDPCB)
		{
			GPIPHCCKPAL?.Invoke(OBMPCABEPHF);
		}

		public void FNHOIPPPNIL(string JOKMLKMJMFD)
		{
			UIRedPointWatcher.FNHOIPPPNIL(HCCCMKBBEIF, JOKMLKMJMFD);
		}

		public void MEGBENKDIPG(string EFAOABPGIJN)
		{
			DCLHIBHKHKB.text = EFAOABPGIJN;
		}

		public void PEFEECLIDJG(Action<uint> JJKNCOLEFOO)
		{
			GPIPHCCKPAL = JJKNCOLEFOO;
		}

		public void OCJHPGDFPFE(bool JGOFOKFGDKI)
		{
			CMABLGIBKDK.interactable = !JGOFOKFGDKI;
		}

		public MMPJENJOJNE(RectTransform IIHMKDNGOAA)
		{
			LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
			DCLHIBHKHKB = component.GMBACJEEACH<Text>("mText_Name");
			HCCCMKBBEIF = component.GMBACJEEACH<RectTransform>("mObj_RedPoint");
			CMABLGIBKDK = IIHMKDNGOAA.gameObject.GetComponentInChildren<GFButton>();
			MHCKECCEIAH.DCCGIKDBLPO(CMABLGIBKDK).onClick = (GameObject NAPOICNDPCB) =>
			{
				GPIPHCCKPAL?.Invoke(OBMPCABEPHF);
			};
		}

		public void CEJLOKCKGEN(uint LCHEENAAGGA)
		{
			OBMPCABEPHF = LCHEENAAGGA;
		}
	}

	private List<MMPJENJOJNE> KMMFAPHPICP = new List<MMPJENJOJNE>();

	private List<uint> JMLPJIBEAKO = new List<uint>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private ScrollListChild GJAKECGOPBM;

	private RectTransform OHKMBHIGNEL;

	private Animator EOBHELMIIEL;

	private Button NMLEDDFACCG;

	private SuperGridScrollerController IJFNIOFAOLH;

	private void AFKLKMDBBEB(GameObject ILBHDFODPJI)
	{
		EJIAJELHDEC eJIAJELHDEC = new EJIAJELHDEC();
		eJIAJELHDEC.NLCEOGLCJCH = JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.PastEventStage;
		long count = LKPKEOCIFAI.BLINLKLMOBJ.Count;
		for (int i = 0; i < count; i++)
		{
			uint num = LKPKEOCIFAI.BLINLKLMOBJ.GetDataByIndex(i).IHCHOJFOAAJ;
			bool flag = Singleton<JIOGEJPBIEP>.Instance.PJJEOBAKIAN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.PastEventStage, num);
			bool flag2 = Singleton<JIOGEJPBIEP>.Instance.PFFEHNLGLAG(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.PastEventStage, num);
			if (!(!flag | flag2))
			{
				eJIAJELHDEC.BJJDGJBHGNC.Add(num);
			}
		}
		if (eJIAJELHDEC.BJJDGJBHGNC.Count <= 0)
		{
			return;
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(eJIAJELHDEC, (int JENJHNLHGFO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				if (/*Error near IL_001c: Stack underflow*/ < /*Error near IL_001c: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
			_ = ((Array)/*Error near IL_0003: Stack underflow*/).LongLength;
			/*Error near IL_0003: Not a type handle*/;
		});
	}

	[CompilerGenerated]
	private void ILDGPAPJFEI(int JENJHNLHGFO)
	{
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			_ = ((Array)/*Error near IL_0003: Stack underflow*/).LongLength;
			/*Error near IL_0003: Not a type handle*/;
		}
		if (/*Error near IL_001c: Stack underflow*/ < /*Error near IL_001c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	protected override void FALCDMCOLAO()
	{
		GIJKHKOKNJF();
		IJFNIOFAOLH.FNDPOPNPFMI = null;
		IJFNIOFAOLH.PLPAJEHLGFB = null;
		base.FALCDMCOLAO();
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(NMLEDDFACCG).onClick = null;
	}

	private void LHHHPBKIBJF(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.DMLAAAJAFLL is MPHOLPOJJFM mPHOLPOJJFM)
		{
			mPHOLPOJJFM.PKBKGFGNFBL(JMLPJIBEAKO.get_Item(JFDBEBMJNEE));
			mPHOLPOJJFM.FMLOJIJGJJI();
		}
	}

	[CompilerGenerated]
	internal static int IOLLLDENHIA(uint HNPMAKOFEGO)
	{
		bool flag = Singleton<JIOGEJPBIEP>.Instance.PJJEOBAKIAN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.PastEventStage, HNPMAKOFEGO);
		bool flag2 = Singleton<JIOGEJPBIEP>.Instance.PFFEHNLGLAG(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.PastEventStage, HNPMAKOFEGO);
		if (!flag)
		{
			return 0;
		}
		if (flag2)
		{
			return 1;
		}
		return -1;
	}

	protected override bool ADOODEMNNML()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private void MCLMDBMMILG(GameObject ILBHDFODPJI)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	private int CJMBINMIHGP(uint JNIDIJFAOFC, uint CEPNJDNFMEA)
	{
		int num = IOLLLDENHIA(JNIDIJFAOFC);
		int value = IOLLLDENHIA(CEPNJDNFMEA);
		int num2 = num.CompareTo(value);
		if (num2 == 0)
		{
			num2 = JNIDIJFAOFC.CompareTo(CEPNJDNFMEA);
		}
		return num2;
	}

	private void GMEFNBIMCGK(LoopGridViewItem OIAPNLFMIFI)
	{
		MPHOLPOJJFM mPHOLPOJJFM = (MPHOLPOJJFM)(OIAPNLFMIFI.DMLAAAJAFLL = new MPHOLPOJJFM(OIAPNLFMIFI.HEBBAPGFALO));
		mPHOLPOJJFM.IMDFBOMDFPI(GBCKIHFHANC);
	}

	private void HCLBGANPGAM(GameObject ILBHDFODPJI)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void BECGLGNGOJH()
	{
		IJFNIOFAOLH.FNDPOPNPFMI = GMEFNBIMCGK;
		IJFNIOFAOLH.PLPAJEHLGFB = LHHHPBKIBJF;
		long count = LKPKEOCIFAI.HJDBIIEGKDE.Count;
		uint num = 0u;
		if (MMCIMBBDCPD.CEGOMBCLFEM is FPDDFMJAHLN fPDDFMJAHLN)
		{
			num = fPDDFMJAHLN.ILGBDNIJIBM;
		}
		for (long num2 = 0L; num2 < count; num2++)
		{
			HGBJNCBHLCJ dataByIndex = LKPKEOCIFAI.HJDBIIEGKDE.GetDataByIndex((int)num2);
			OOCKBIMPEMO dataById = LKPKEOCIFAI.BLINLKLMOBJ.GetDataById(dataByIndex.BJHIGAPDGBP[0]);
			MMPJENJOJNE mMPJENJOJNE = new MMPJENJOJNE(GJAKECGOPBM.AGKMMNILDEP());
			mMPJENJOJNE.MEGBENKDIPG(dataById.BDIIAODMIIM.EFBNCCHMFCE);
			mMPJENJOJNE.FNHOIPPPNIL(DIMDDAKHCEB.JBLGPBCFJFH(dataById.LCHEENAAGGA));
			mMPJENJOJNE.CEJLOKCKGEN(dataByIndex.OBMPCABEPHF);
			mMPJENJOJNE.PEFEECLIDJG(JANJCJEIHJC);
			KMMFAPHPICP.Add(mMPJENJOJNE);
			if (num == 0)
			{
				num = dataByIndex.OBMPCABEPHF;
			}
		}
		FFOLHHEHLBC(num);
	}

	private void FFOLHHEHLBC(uint PAPJDGEPNMB)
	{
		for (int i = 0; i < KMMFAPHPICP.Count; i++)
		{
			KMMFAPHPICP.get_Item(i).OCJHPGDFPFE(KMMFAPHPICP.get_Item(i).OBMPCABEPHF == PAPJDGEPNMB);
		}
		HGBJNCBHLCJ dataById = LKPKEOCIFAI.HJDBIIEGKDE.GetDataById(PAPJDGEPNMB);
		JMLPJIBEAKO.Clear();
		JMLPJIBEAKO.AddRange(dataById.BJHIGAPDGBP);
		IPPHGLHMOEI();
		IJFNIOFAOLH.CHMBEHKCGJE(0);
		IJFNIOFAOLH.HCGEOCMKBIB();
	}

	private bool DKDFJMPGGEJ(uint HNPMAKOFEGO)
	{
		bool flag = Singleton<JIOGEJPBIEP>.Instance.PJJEOBAKIAN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.PastEventStage, HNPMAKOFEGO);
		bool flag2 = Singleton<JIOGEJPBIEP>.Instance.PFFEHNLGLAG(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.PastEventStage, HNPMAKOFEGO);
		if (!flag | flag2)
		{
			return false;
		}
		return true;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BECGLGNGOJH();
		BAPLPIKFMKH();
	}

	private void IPPHGLHMOEI()
	{
		JMLPJIBEAKO.Sort(CJMBINMIHGP);
		IJFNIOFAOLH.FHFAPLPACHG(JMLPJIBEAKO.Count);
		IJFNIOFAOLH.OOBMAFNFHCM();
		long count = LKPKEOCIFAI.HJDBIIEGKDE.Count;
		bool jLDANEKNAAH = false;
		for (long num = 0L; num < count; num++)
		{
			HGBJNCBHLCJ dataByIndex = LKPKEOCIFAI.HJDBIIEGKDE.GetDataByIndex((int)num);
			if (Singleton<IFJDJAGJNEB>.Instance.FILJJONDFKN(dataByIndex.OBMPCABEPHF) > 0)
			{
				jLDANEKNAAH = true;
				break;
			}
		}
		NMLEDDFACCG.transform.parent.parent.gameObject.KJKHOEOBEPE(jLDANEKNAAH);
	}

	private void GBCKIHFHANC(uint HNPMAKOFEGO)
	{
		if (!DKDFJMPGGEJ(HNPMAKOFEGO))
		{
			return;
		}
		EJIAJELHDEC eJIAJELHDEC = new EJIAJELHDEC();
		eJIAJELHDEC.BJJDGJBHGNC.Add(HNPMAKOFEGO);
		eJIAJELHDEC.NLCEOGLCJCH = JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.PastEventStage;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(eJIAJELHDEC, (int JENJHNLHGFO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				if (/*Error near IL_001c: Stack underflow*/ < /*Error near IL_001c: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
			_ = ((Array)/*Error near IL_0003: Stack underflow*/).LongLength;
			/*Error near IL_0003: Not a type handle*/;
		});
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = HCLBGANPGAM;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = MCLMDBMMILG;
		MHCKECCEIAH.DCCGIKDBLPO(NMLEDDFACCG).onClick = AFKLKMDBBEB;
	}

	[CompilerGenerated]
	private void MJANAEIKJAB(int JENJHNLHGFO)
	{
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			_ = ((Array)/*Error near IL_0003: Stack underflow*/).LongLength;
			/*Error near IL_0003: Not a type handle*/;
		}
		if (/*Error near IL_001c: Stack underflow*/ < /*Error near IL_001c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public NGCHAJCANOD(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	private void JANJCJEIHJC(uint PAPJDGEPNMB)
	{
		FFOLHHEHLBC(PAPJDGEPNMB);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		GJAKECGOPBM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpLeftTabList");
		OHKMBHIGNEL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRight");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReceive");
		IJFNIOFAOLH = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mScroll_Achievement");
	}
}
