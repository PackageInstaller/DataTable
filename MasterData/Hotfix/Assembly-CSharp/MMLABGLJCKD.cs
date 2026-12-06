using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MMLABGLJCKD : CFLBLKFNEDD
{
	public class EHPCHIKEFPL : ODBPJMAPHKG
	{
		public List<uint> MDMFGIEFKKH;

		public bool BCDLIDLDECB;

		public bool NPDNCDLMJMG;

		public int EMJFPDEDCPB
		{
			get
			{
				/*Error: Read out of bounds.*/;
			}
		}

		public EHPCHIKEFPL()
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

		public void LKOLLIOIEBI()
		{
		}
	}

	private class CMIMLAFCAEC
	{
		public uint BJHCINKIEBB;

		public Action<uint> JONICICLMLF;

		public GameObject EHINKEJEODJ;

		private RectTransform AGDFMIPGEHJ;

		private GFButton GKALHOKINIG;

		public void LPGHBBNLIFA()
		{
			JIMABAGCJDM dataById = LKPKEOCIFAI.IJDAFGBKDFN.GetDataById(BJHCINKIEBB);
			LuaBindingNew component = EHINKEJEODJ.GetComponent<LuaBindingNew>();
			component.GMBACJEEACH<Image>("mImgIcon").sprite = APCFNMEIDEM.DJPIJMGCPPB("DarkzoneExplore/" + dataById.HJANMMINPGN);
			component.GMBACJEEACH<Text>("mTxtName").text = dataById.DPFGPFKGCJO.EFBNCCHMFCE;
			AGDFMIPGEHJ = component.GMBACJEEACH<RectTransform>("mTransRedPoint");
			GKALHOKINIG = EHINKEJEODJ.GetComponent<GFButton>();
			GKALHOKINIG.onClick.AddListener(LFOBCGNGCPB);
		}

		public void GCOIBHGFMOC()
		{
			GKALHOKINIG.onClick.RemoveListener(LFOBCGNGCPB);
		}

		public void LFOBCGNGCPB()
		{
			JONICICLMLF?.Invoke(BJHCINKIEBB);
		}

		public void LIECKMJFODD(bool IDJOLHPECMD)
		{
			AGDFMIPGEHJ.gameObject.SetActive(IDJOLHPECMD);
		}

		public void GHFBIPNAGJM(bool IMBDBDFDNLH)
		{
			GKALHOKINIG.interactable = IMBDBDFDNLH;
		}

		public CMIMLAFCAEC()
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

	private CGFLBIJCMLP BKPPFFLDHFG;

	private CKBCEGOJGIM IMLBHIJAFMG;

	private GFButton OFFLPEGLICP;

	private GFButton CAMEKNCAIAE;

	private GFButton BNKCOOGBIJH;

	private GFButton PANCHAPMINI;

	private ScrollListChild PGEIDNNFLEM;

	private ScrollListChild JOJIPBCAOFF;

	private EHPCHIKEFPL KIFPDPMGEFC;

	private EJJKNHGDALD KDJMFDJDBIF;

	private Dictionary<uint, CMIMLAFCAEC> JKLDNGDCEBM = new Dictionary<uint, CMIMLAFCAEC>();

	private uint KEIEIEDDHNH;

	private uint DGADGKIMACD;

	private OHIMIDAKCFI KMCPKIIDJHC;

	private HashSet<uint> PFDBJALBNDP = new HashSet<uint>();

	public override int EMJFPDEDCPB
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	public override string AJGKFGJFPIE => "DarkzoneExplore/DarkzoneExploreTalentPanel.prefab";

	protected override void BNFHAFJAGEO(LuaBindingNew JFECKPKINIC)
	{
		PGEIDNNFLEM = MANEBMKAMLM.GMBACJEEACH<ScrollListChild>("mListTab");
		PGEIDNNFLEM.PNIJEOPHBEE();
		foreach (KeyValuePair<uint, NodeTree> item in KDJMFDJDBIF.LHNKFCFEPCO)
		{
			CMIMLAFCAEC cMIMLAFCAEC = new CMIMLAFCAEC();
			cMIMLAFCAEC.BJHCINKIEBB = item.Key;
			cMIMLAFCAEC.JONICICLMLF = CLMIEPEEMOM;
			cMIMLAFCAEC.EHINKEJEODJ = PGEIDNNFLEM.JBJILGPFMHJ().gameObject;
			cMIMLAFCAEC.LPGHBBNLIFA();
			cMIMLAFCAEC.LIECKMJFODD(AHADIJFKFAO.NJDMPAIDLJC(item.Value));
			cMIMLAFCAEC.GHFBIPNAGJM(IMBDBDFDNLH: true);
			JKLDNGDCEBM.Add(item.Key, cMIMLAFCAEC);
		}
		OFFLPEGLICP = MANEBMKAMLM.GMBACJEEACH<GFButton>("mBtnBack");
		CAMEKNCAIAE = MANEBMKAMLM.GMBACJEEACH<GFButton>("mBtnHome");
		BNKCOOGBIJH = MANEBMKAMLM.GMBACJEEACH<GFButton>("mBtnDescription");
		PANCHAPMINI = MANEBMKAMLM.GMBACJEEACH<GFButton>("mBtnReset");
		AGAKLCLLJEN.IBMAIAPBOFM(OFFLPEGLICP, CFGCMHLILLK);
		AGAKLCLLJEN.IBMAIAPBOFM(PANCHAPMINI, DOBLKKAPOBL);
		JOJIPBCAOFF = JFECKPKINIC.GMBACJEEACH<ScrollListChild>("mTransInfo");
		if (JOJIPBCAOFF.PGCCFJPCIPJ().Count == 0)
		{
			JOJIPBCAOFF.JBJILGPFMHJ();
		}
	}

	private void FGNAEAMHKMI()
	{
		if (!KIFPDPMGEFC.BCDLIDLDECB)
		{
			Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
		}
	}

	protected override void KHKKOIACPJF(ODBPJMAPHKG DMLAAAJAFLL)
	{
		base.KHKKOIACPJF(DMLAAAJAFLL);
		KIFPDPMGEFC = DMLAAAJAFLL as EHPCHIKEFPL;
		BKPPFFLDHFG.LPGHBBNLIFA(AIMPLDPNJFG);
		if (KIFPDPMGEFC.BCDLIDLDECB)
		{
			CAMEKNCAIAE.gameObject.SetActive(value: false);
			BNKCOOGBIJH.gameObject.SetActive(value: false);
			PANCHAPMINI.gameObject.SetActive(value: false);
			foreach (CMIMLAFCAEC value in JKLDNGDCEBM.Values)
			{
				value.LIECKMJFODD(IDJOLHPECMD: false);
			}
			KMCPKIIDJHC = new NOLAKFMHDBG(MHFMELJNKHH.Exit, HCBCJBILGHI.Click, OFFLPEGLICP);
			DMAIBPDOCDD.GFKELAFAJHE.LFNNAENJADC(KMCPKIIDJHC);
		}
		CLMIEPEEMOM(KEIEIEDDHNH);
	}

	public void BNNMALFKLGH(EFPLOAKMJLD IGEOLOFOELG)
	{
		if (!KDJMFDJDBIF.LBJADEGGCHJ.Contains(IGEOLOFOELG.HFECNFHCGGM))
		{
			return;
		}
		PFDBJALBNDP.Clear();
		foreach (NodeTree value in KDJMFDJDBIF.LHNKFCFEPCO.Values)
		{
			FNCLIJJPOGL.KFGACMBNEHO(value, ref PFDBJALBNDP);
		}
		BKPPFFLDHFG.HANEFCHDJFJ(PFDBJALBNDP);
		bool hJAADDBHFJK = false;
		foreach (KeyValuePair<uint, CMIMLAFCAEC> item in JKLDNGDCEBM)
		{
			bool flag = AHADIJFKFAO.NJDMPAIDLJC(KDJMFDJDBIF.LHNKFCFEPCO.get_Item(item.Key));
			item.Value.LIECKMJFODD(flag);
			if (flag)
			{
				hJAADDBHFJK = true;
			}
		}
		KDJMFDJDBIF.JPMCCAIPOKG(hJAADDBHFJK);
	}

	private void DOBLKKAPOBL()
	{
		if (KIFPDPMGEFC.BCDLIDLDECB)
		{
			return;
		}
		if (KIFPDPMGEFC.MDMFGIEFKKH == null || KIFPDPMGEFC.MDMFGIEFKKH.Count == 0)
		{
			PDOCNHDPILG.LMNJKPJOPIG(240405);
			return;
		}
		MessageBox.DAMHDGAOLMP(HOMJKCMHFCE.OEFJKLGKDEC(251031), HOMJKCMHFCE.OEFJKLGKDEC(240406), null, (object param) =>
		{
			LPODCIIGHID.PJJDODHEOAJ(new MAAOJMOKGBN(), null, FPDPCLKGMJF.Main);
		}, null, KOOODOBOGBA.OFPKOLFGBEM.Default);
	}

	private void AIMPLDPNJFG(uint IHCHOJFOAAJ)
	{
		BKPPFFLDHFG.CKDNEEMPJJB(IHCHOJFOAAJ);
		if (IHCHOJFOAAJ == 0)
		{
			IMLBHIJAFMG.BNMIMODLHDJ();
			return;
		}
		NodeTree.Node node = BKPPFFLDHFG.HBHPEJABANN(IHCHOJFOAAJ);
		if (node != null)
		{
			IMLBHIJAFMG.HCNACLAIJAB(node);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		BKPPFFLDHFG = KDKIIMDDIBM(new CGFLBIJCMLP());
		IMLBHIJAFMG = KDKIIMDDIBM(new CKBCEGOJGIM());
		KDJMFDJDBIF = DMAIBPDOCDD.IDLJLMKJJJA.ODCBCLAGCEA<EJJKNHGDALD>();
		using Dictionary<uint, NodeTree>.KeyCollection.Enumerator enumerator = KDJMFDJDBIF.LHNKFCFEPCO.Keys.GetEnumerator();
		if (enumerator.MoveNext())
		{
			uint current = enumerator.Current;
			KEIEIEDDHNH = current;
		}
	}

	public void KLPGFLDAAGB(BLNIINNAMHC IHIJNGMLPPK)
	{
		KIFPDPMGEFC.MDMFGIEFKKH.Clear();
		foreach (NodeTree value in KDJMFDJDBIF.LHNKFCFEPCO.Values)
		{
			FNCLIJJPOGL.JPBDABPBLBF(value);
		}
		BKPPFFLDHFG.JPBDABPBLBF();
		foreach (KeyValuePair<uint, CMIMLAFCAEC> item in JKLDNGDCEBM)
		{
			NodeTree oPAMHLMAHEE = KDJMFDJDBIF.LHNKFCFEPCO.get_Item(item.Key);
			item.Value.LIECKMJFODD(AHADIJFKFAO.NJDMPAIDLJC(oPAMHLMAHEE));
		}
		AIMPLDPNJFG(0u);
		string text = HOMJKCMHFCE.OEFJKLGKDEC(240407);
		if (!string.IsNullOrEmpty(text))
		{
			PDOCNHDPILG.DBMKKEFBMDF(text);
		}
	}

	private void IIJICHDKHPG()
	{
	}

	protected override void FALCDMCOLAO(bool KOIOGLNOFPH)
	{
		foreach (CMIMLAFCAEC value in JKLDNGDCEBM.Values)
		{
			value.GCOIBHGFMOC();
		}
		JKLDNGDCEBM.Clear();
		PGEIDNNFLEM.PNIJEOPHBEE();
		DGADGKIMACD = 0u;
		AGAKLCLLJEN.IHDPIKDLLLP(OFFLPEGLICP, CFGCMHLILLK);
		AGAKLCLLJEN.IHDPIKDLLLP(PANCHAPMINI, DOBLKKAPOBL);
		JOJIPBCAOFF.PNIJEOPHBEE();
		if (KIFPDPMGEFC.BCDLIDLDECB)
		{
			DMAIBPDOCDD.GFKELAFAJHE.HEEJBBBGNNC(KMCPKIIDJHC);
		}
		base.FALCDMCOLAO(KOIOGLNOFPH);
	}

	public void CFGCMHLILLK()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDarkzoneTalentPanel);
	}

	protected override void OONPKLNIDAK()
	{
	}

	public void ACOFPLIJNCF(GMBMEPNEMNJ IHIJNGMLPPK)
	{
		KIFPDPMGEFC.MDMFGIEFKKH.Add(IHIJNGMLPPK.FFEKGHBPMJC);
		BKPPFFLDHFG.OBMDDMMDFFM(IHIJNGMLPPK.FFEKGHBPMJC);
		foreach (KeyValuePair<uint, CMIMLAFCAEC> item in JKLDNGDCEBM)
		{
			NodeTree oPAMHLMAHEE = KDJMFDJDBIF.LHNKFCFEPCO.get_Item(item.Key);
			item.Value.LIECKMJFODD(AHADIJFKFAO.NJDMPAIDLJC(oPAMHLMAHEE));
		}
		IMLBHIJAFMG.OOBMAFNFHCM();
	}

	private void CLMIEPEEMOM(uint NLNIODAMACF)
	{
		if (DGADGKIMACD != NLNIODAMACF)
		{
			if (DGADGKIMACD != 0)
			{
				JKLDNGDCEBM.get_Item(DGADGKIMACD).GHFBIPNAGJM(IMBDBDFDNLH: true);
			}
			DGADGKIMACD = NLNIODAMACF;
			JKLDNGDCEBM.get_Item(DGADGKIMACD).GHFBIPNAGJM(IMBDBDFDNLH: false);
			NodeTree dMLAAAJAFLL = KDJMFDJDBIF.LHNKFCFEPCO.get_Item(DGADGKIMACD);
			BKPPFFLDHFG.FFEPMHOEBGL(dMLAAAJAFLL);
			IMLBHIJAFMG.BNMIMODLHDJ();
			IOLNINABNNA.NPLHKJDDACM("Tab_FadeIn");
		}
	}

	public void ALOHINJCNFG()
	{
		BKPPFFLDHFG.HANEFCHDJFJ();
	}
}
