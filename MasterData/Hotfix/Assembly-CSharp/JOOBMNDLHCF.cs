using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public sealed class JOOBMNDLHCF : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class JGLKEDDCJHI
	{
		public JOOBMNDLHCF _003C_003E4__this;

		public JHPCIBIEANF playerData;

		public JGLKEDDCJHI()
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

		internal void KINHMCKOPAF(string s, Object o, object arg3)
		{
			if (o != null)
			{
				GameObject gameObject = (GameObject)o;
				GFSpineUI component = gameObject.GetComponent<GFSpineUI>();
				if ((bool)component)
				{
					component.DFGBMGNIAOB(NMBFAHLNFFF: true);
				}
				MHCKECCEIAH.CDGBJPIFIIN(gameObject, _003C_003E4__this.HFHJMDDDOGK.gameObject);
				_003C_003E4__this.NNADKKIKKMM.Add(playerData.IHCHOJFOAAJ, gameObject);
			}
			_003C_003E4__this.NNJEDNPPBFL(playerData.IHCHOJFOAAJ);
		}
	}

	[CompilerGenerated]
	private sealed class OEILDIEJBDN
	{
		public long closeTime;

		public JOOBMNDLHCF _003C_003E4__this;

		public OEILDIEJBDN()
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

		internal void ONFOJBMNLDK(object o)
		{
			if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() < closeTime)
			{
				_003C_003E4__this.DGNDPOJDNBI.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(320020), NJLJGIPKOMP.DPNHHMCGAOC(closeTime));
			}
			else
			{
				_003C_003E4__this.DGNDPOJDNBI.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(320020), "0" + HOMJKCMHFCE.OEFJKLGKDEC(50));
			}
			if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= closeTime)
			{
				MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(320022), null, (object d) =>
				{
					_ = 3;
					/*Error near IL_0001: Unknown opcode: 0xEC*/;
				}, KOOODOBOGBA.OFPKOLFGBEM.Default);
				_003C_003E4__this.POMJAFHMFNI.OFCHJEBIIKP();
				_003C_003E4__this.POMJAFHMFNI = null;
			}
		}
	}

	private Text HEKKHOILICA;

	private Text DGNDPOJDNBI;

	private Text ECMBBPGCOMH;

	private Text AGJPLNGDACD;

	private Text FNFFHHCNLPI;

	private Text EFMLEMOFIEH;

	private Text ELOPLKOPDEK;

	private Text PHOEKHJNPFL;

	private Text KNDCCPAADCF;

	private Text JIHGHMPCLFK;

	private GFButton KFABIMDDNIO;

	private GFButton KNMFGIGAAKF;

	private GFButton PMPJLAHNIJI;

	private GFButton ALHCOJNMNHK;

	private ScrollListChild LNCGECFOJDD;

	private ScrollListChild HEHBAIOONEI;

	private Transform JBMCGPGIAKA;

	private Transform PIONBAHLJHE;

	private Transform HFHJMDDDOGK;

	private Image JLAOPHIJGLJ;

	private Dictionary<uint, GameObject> NNADKKIKKMM;

	private OEBNOHPPILG IEFPGLBLIBD;

	private List<AMBPIHBALCL> KCGMCLIFOAI;

	private List<GameObject> BHJJLDDFIML;

	private JHPCIBIEANF IOMJJOIODFH;

	private AJKNCHEJGEA POMJAFHMFNI;

	private long JCFDAMEPHAE;

	private int CPEBBANEDIO;

	private MAILIGGMICF DLEFHBPOOLD;

	public void MHJLAIADGPA(JHPCIBIEANF IOMJJOIODFH)
	{
		JGLKEDDCJHI CS_0024_003C_003E8__locals10 = new JGLKEDDCJHI();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		CS_0024_003C_003E8__locals10.playerData = IOMJJOIODFH;
		if (NNADKKIKKMM.TryGetValue(CS_0024_003C_003E8__locals10.playerData.IHCHOJFOAAJ, out var _))
		{
			NNJEDNPPBFL(CS_0024_003C_003E8__locals10.playerData.IHCHOJFOAAJ);
			return;
		}
		Singleton<JIHMNDGPNMF>.Instance.PFBMNIEDBFB(CS_0024_003C_003E8__locals10.playerData.ENLMGGLOEFO, (string s, Object o, object arg3) =>
		{
			if (o != null)
			{
				GameObject gameObject = (GameObject)o;
				GFSpineUI component = gameObject.GetComponent<GFSpineUI>();
				if ((bool)component)
				{
					component.DFGBMGNIAOB(NMBFAHLNFFF: true);
				}
				MHCKECCEIAH.CDGBJPIFIIN(gameObject, CS_0024_003C_003E8__locals10._003C_003E4__this.HFHJMDDDOGK.gameObject);
				CS_0024_003C_003E8__locals10._003C_003E4__this.NNADKKIKKMM.Add(CS_0024_003C_003E8__locals10.playerData.IHCHOJFOAAJ, gameObject);
			}
			CS_0024_003C_003E8__locals10._003C_003E4__this.NNJEDNPPBFL(CS_0024_003C_003E8__locals10.playerData.IHCHOJFOAAJ);
		});
	}

	public JOOBMNDLHCF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NNADKKIKKMM = new Dictionary<uint, GameObject>();
		KCGMCLIFOAI = new List<AMBPIHBALCL>();
		BHJJLDDFIML = new List<GameObject>();
	}

	private void CIBHKKGJLFC()
	{
		IEFPGLBLIBD = Singleton<DKLFMKBIOFE>.Instance.IKIHKKACMDA();
		if (CPEBBANEDIO != 0)
		{
			IEFPGLBLIBD = LKPKEOCIFAI.GAMIKCAPDJC.GetDataById(CPEBBANEDIO);
			Singleton<DKLFMKBIOFE>.Instance.DHCEAOOLEOC(IEFPGLBLIBD);
		}
		HEKKHOILICA.text = JPKBLHJDOAI.MEKONCAOKFG(IEFPGLBLIBD.LOFOELMBDBM);
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(IEFPGLBLIBD.HADLJHNHFNC);
		DGNDPOJDNBI.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(320020), NJLJGIPKOMP.DPNHHMCGAOC(dataById.ONICPOLHFEP));
		KFFLGAFACJG(dataById.ONICPOLHFEP);
		ECMBBPGCOMH.text = JPKBLHJDOAI.MEKONCAOKFG(IEFPGLBLIBD.OMGEIDFHJIO);
		AGJPLNGDACD.text = "0";
		FNFFHHCNLPI.text = "0";
		EFMLEMOFIEH.text = "0";
		Singleton<DKLFMKBIOFE>.Instance.KLENFFEPJOP(IEFPGLBLIBD.BJHIGAPDGBP, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
			{
				DACBNPJCPKG();
			}
		});
		KGABHEDEIKG();
	}

	[CompilerGenerated]
	private void GDGEBKMCIKF(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
		{
			DACBNPJCPKG();
		}
	}

	private void DOALAHNLDHF(GameObject PJIBLJBPEAO)
	{
		Singleton<IAEHKHOJJGL>.Instance.IOMJJOIODFH = IOMJJOIODFH;
		Singleton<IAEHKHOJJGL>.Instance.PILFGDCHEAF(JCFDAMEPHAE);
		Singleton<DKLFMKBIOFE>.Instance.NMMFDNLAALK(Singleton<DKLFMKBIOFE>.Instance.IKIHKKACMDA().IHCHOJFOAAJ);
		Singleton<FBMILMFLJFI>.Instance.EIIIIHJNPMA();
	}

	public void DACBNPJCPKG()
	{
		AGJPLNGDACD.text = Singleton<DKLFMKBIOFE>.Instance.NLGINKFOHMB().DHJGDEJOFCP.ToString();
		FNFFHHCNLPI.text = Singleton<DKLFMKBIOFE>.Instance.NLGINKFOHMB().JPHBINHCMEL.ToString();
		EFMLEMOFIEH.text = Singleton<DKLFMKBIOFE>.Instance.NLGINKFOHMB().LPCLHAAFECG.ToString();
	}

	private void OONPCFFJLGJ(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void FALCDMCOLAO()
	{
		if (POMJAFHMFNI != null)
		{
			POMJAFHMFNI.OFCHJEBIIKP();
			POMJAFHMFNI = null;
		}
		foreach (KeyValuePair<uint, GameObject> item in NNADKKIKKMM)
		{
			if (item.Value != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item.Value);
			}
		}
		for (int i = 0; i < BHJJLDDFIML.Count; i++)
		{
			Object.Destroy(BHJJLDDFIML.get_Item(i));
		}
		for (int j = 0; j < KCGMCLIFOAI.Count; j++)
		{
			KCGMCLIFOAI.get_Item(j)?.MHEEICBDOEE();
		}
		KCGMCLIFOAI.Clear();
		NNADKKIKKMM.Clear();
	}

	private void KGABHEDEIKG()
	{
		List<JHPCIBIEANF> list = LKPKEOCIFAI.OCPNFLCCCFI.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			AMBPIHBALCL aMBPIHBALCL = null;
			if (KCGMCLIFOAI.Count > i)
			{
				aMBPIHBALCL = KCGMCLIFOAI.get_Item(i);
			}
			else
			{
				aMBPIHBALCL = new AMBPIHBALCL(LNCGECFOJDD.childItem, LNCGECFOJDD.transform);
				KCGMCLIFOAI.Add(aMBPIHBALCL);
			}
			aMBPIHBALCL.PKBKGFGNFBL(list.get_Item(i), BJKPFFICHJI);
		}
		KCGMCLIFOAI.get_Item(0).FDLJOFLLPCM(null);
	}

	private void KFFLGAFACJG(long HAKHMKADMOO)
	{
		OEILDIEJBDN CS_0024_003C_003E8__locals11 = new OEILDIEJBDN();
		CS_0024_003C_003E8__locals11.closeTime = HAKHMKADMOO;
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		JCFDAMEPHAE = CS_0024_003C_003E8__locals11.closeTime;
		if (POMJAFHMFNI != null)
		{
			POMJAFHMFNI.OFCHJEBIIKP();
			POMJAFHMFNI = null;
		}
		int num = (int)(CS_0024_003C_003E8__locals11.closeTime - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		POMJAFHMFNI = Singleton<KDKFCFONNNI>.Instance.IGEEDENCGJL(1f, (object o) =>
		{
			if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() < CS_0024_003C_003E8__locals11.closeTime)
			{
				CS_0024_003C_003E8__locals11._003C_003E4__this.DGNDPOJDNBI.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(320020), NJLJGIPKOMP.DPNHHMCGAOC(CS_0024_003C_003E8__locals11.closeTime));
			}
			else
			{
				CS_0024_003C_003E8__locals11._003C_003E4__this.DGNDPOJDNBI.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(320020), "0" + HOMJKCMHFCE.OEFJKLGKDEC(50));
			}
			if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= CS_0024_003C_003E8__locals11.closeTime)
			{
				MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(320022), null, (object d) =>
				{
					_ = 3;
					/*Error near IL_0001: Unknown opcode: 0xEC*/;
				}, KOOODOBOGBA.OFPKOLFGBEM.Default);
				CS_0024_003C_003E8__locals11._003C_003E4__this.POMJAFHMFNI.OFCHJEBIIKP();
				CS_0024_003C_003E8__locals11._003C_003E4__this.POMJAFHMFNI = null;
			}
		}, null, num + 1);
	}

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(KNMFGIGAAKF).onClick = OONPCFFJLGJ;
		MHCKECCEIAH.DCCGIKDBLPO(KFABIMDDNIO).onClick = DOALAHNLDHF;
	}

	private void NNJEDNPPBFL(uint IHCHOJFOAAJ)
	{
		foreach (KeyValuePair<uint, GameObject> item in NNADKKIKKMM)
		{
			item.Value.SetActive(item.Key == IHCHOJFOAAJ);
		}
	}

	protected void KJFGJDCLECJ()
	{
		LuaBindingNew componentInChildren = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		HEKKHOILICA = componentInChildren.GMBACJEEACH<Text>("mText_Name");
		DGNDPOJDNBI = componentInChildren.GMBACJEEACH<Text>("mText_Time");
		ECMBBPGCOMH = componentInChildren.GMBACJEEACH<Text>("mText_Describe");
		AGJPLNGDACD = componentInChildren.GMBACJEEACH<Text>("mText_Num");
		FNFFHHCNLPI = componentInChildren.GMBACJEEACH<Text>("mText_Num1");
		EFMLEMOFIEH = componentInChildren.GMBACJEEACH<Text>("mText_Num2");
		ELOPLKOPDEK = componentInChildren.GMBACJEEACH<Text>("mText_Name1");
		PHOEKHJNPFL = componentInChildren.GMBACJEEACH<Text>("mText_Speed");
		KNDCCPAADCF = componentInChildren.GMBACJEEACH<Text>("mText_Speed1");
		JIHGHMPCLFK = componentInChildren.GMBACJEEACH<Text>("mText_Speed2");
		KFABIMDDNIO = componentInChildren.GMBACJEEACH<GFButton>("mBtn_Start");
		KNMFGIGAAKF = componentInChildren.GMBACJEEACH<GFButton>("mBtn_BtnBack");
		PMPJLAHNIJI = componentInChildren.GMBACJEEACH<GFButton>("mBtn_BtnHome");
		ALHCOJNMNHK = componentInChildren.GMBACJEEACH<GFButton>("mBtn_BtnDescription");
		LNCGECFOJDD = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		HEHBAIOONEI = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpCurrency");
		JBMCGPGIAKA = componentInChildren.GMBACJEEACH<Transform>("mTrans_GrpHPList");
		PIONBAHLJHE = componentInChildren.GMBACJEEACH<Transform>("mTrans_HP");
		HFHJMDDDOGK = componentInChildren.GMBACJEEACH<Transform>("mTransSpine_Chr");
		JLAOPHIJGLJ = componentInChildren.GMBACJEEACH<Image>("mImg_Avatar");
	}

	public void BJKPFFICHJI(JHPCIBIEANF IOMJJOIODFH, AMBPIHBALCL LCBIKJLIHFI)
	{
		this.IOMJJOIODFH = IOMJJOIODFH;
		PHOEKHJNPFL.text = IOMJJOIODFH.JPOAPHLPLOA.EFBNCCHMFCE;
		KNDCCPAADCF.text = IOMJJOIODFH.MDOMHAFLNBE.EFBNCCHMFCE;
		JIHGHMPCLFK.text = IOMJJOIODFH.BADGKDLFLCD.EFBNCCHMFCE;
		ELOPLKOPDEK.text = IOMJJOIODFH.LOFOELMBDBM.EFBNCCHMFCE;
		for (int i = 0; (double)i < IOMJJOIODFH.DFEOLOMNKLF; i++)
		{
			if (BHJJLDDFIML.Count <= i)
			{
				Transform transform = Object.Instantiate(PIONBAHLJHE, JBMCGPGIAKA);
				transform.gameObject.SetActive(value: true);
				BHJJLDDFIML.Add(transform.gameObject);
			}
		}
		for (int j = 0; j < KCGMCLIFOAI.Count; j++)
		{
			KCGMCLIFOAI.get_Item(j).NIALENCKBPJ.interactable = true;
		}
		LCBIKJLIHFI.NIALENCKBPJ.interactable = false;
		JLAOPHIJGLJ.sprite = APCFNMEIDEM.LLABCDOFIJG("Avatar", IOMJJOIODFH.NILFFKJENPI);
		MHJLAIADGPA(IOMJJOIODFH);
	}

	protected override void FAGHHFMMNLH()
	{
		KJFGJDCLECJ();
		EAIELJDFLDI();
		if (MMCIMBBDCPD.CEGOMBCLFEM != null)
		{
			CPEBBANEDIO = ((int[])MMCIMBBDCPD.CEGOMBCLFEM)[0];
		}
		CIBHKKGJLFC();
		PIONBAHLJHE.gameObject.SetActive(value: false);
	}
}
