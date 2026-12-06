using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JDCPIKIOHNO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class KHOPKGIFLDC
	{
		public bool PNKOKNMLNPB;

		public DOLCKPBHMGD FNNNMMLONBH;

		public KHOPKGIFLDC(bool CBJLPPMNDPD, DOLCKPBHMGD IIHMHEMIEPJ)
		{
			PNKOKNMLNPB = CBJLPPMNDPD;
			FNNNMMLONBH = IIHMHEMIEPJ;
		}
	}

	[CompilerGenerated]
	private sealed class NJLNLMAKAEI
	{
		public KeyValuePair<uint, uint> kvp;

		public JDCPIKIOHNO _003C_003E4__this;

		public NJLNLMAKAEI()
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

		internal void MPLHNNNOJEO()
		{
			_003C_003E4__this.BHMGLFGDPGC(kvp.Key);
		}
	}

	private bool CBJLPPMNDPD;

	private DOLCKPBHMGD IIHMHEMIEPJ;

	private float JHONGFKPGBB;

	private uint EKPOIBLAHKO;

	private uint ECPEOJKNEBC;

	private List<OCINOKGJJJE> NMADCNHILHG = new List<OCINOKGJJJE>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button JJANDLPLIGB;

	private Button HLBCLDBCECP;

	private RectTransform EOLEPGLMBEN;

	private RectTransform KCLJHJBGHGG;

	private Text FNJLCPOMDEG;

	private ScrollListChild LLKEDGLGPPH;

	private ScrollListChild GBHIFMHPBPO;

	private Text MDPHBEDHNFI;

	private Button DFKHKPJCBEP;

	private Text ALECGJNLLNK;

	private Text NMOACOHKBKM;

	private Button BBFLFFAIFLJ;

	private Button DODANKLOPFJ;

	private Slider BBEIHANBGDB;

	private RectTransform MNIMDPJAEFF;

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void GPFKBKJOJHF(GameObject PJIBLJBPEAO)
	{
		if (!(JHONGFKPGBB <= 1f))
		{
			PJAJDMHKDDN(JHONGFKPGBB - 1f);
		}
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void BHMGLFGDPGC(uint IHCHOJFOAAJ)
	{
		if (CBJLPPMNDPD)
		{
			if (EKPOIBLAHKO == IHCHOJFOAAJ)
			{
				EKPOIBLAHKO = 0u;
			}
			else
			{
				EKPOIBLAHKO = IHCHOJFOAAJ;
			}
			PJENNLIPHMP();
		}
	}

	private void PJENNLIPHMP()
	{
		int num = 0;
		if (EKPOIBLAHKO != 0)
		{
			num = 1;
		}
		foreach (OCINOKGJJJE item in NMADCNHILHG)
		{
			item.NKKEJDKGIKJ(item.BJHIGAPDGBP == EKPOIBLAHKO);
		}
		MNIMDPJAEFF.gameObject.KLCJCELOAKB(EKPOIBLAHKO != 0 && CBJLPPMNDPD && ECPEOJKNEBC > 1);
		JJANDLPLIGB.interactable = num == 1 || !CBJLPPMNDPD;
		FNJLCPOMDEG.gameObject.KLCJCELOAKB(CBJLPPMNDPD);
		FNJLCPOMDEG.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(260155), num, "1");
	}

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(DFKHKPJCBEP).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(HLBCLDBCECP).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(JJANDLPLIGB).onClick = IIKKCAPIEGJ;
		MHCKECCEIAH.DCCGIKDBLPO(BBFLFFAIFLJ).onClick = ANJMAJHIIFH;
		MHCKECCEIAH.DCCGIKDBLPO(DODANKLOPFJ).onClick = GPFKBKJOJHF;
	}

	[CompilerGenerated]
	private void DJMIEMAMLFM(float IMBDBDFDNLH)
	{
		PJAJDMHKDDN(IMBDBDFDNLH);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		JJANDLPLIGB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Comfirm");
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Cancel");
		EOLEPGLMBEN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpHave");
		KCLJHJBGHGG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSel");
		FNJLCPOMDEG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Sel");
		LLKEDGLGPPH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollList_Have");
		GBHIFMHPBPO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollList_Sel");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		DFKHKPJCBEP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BgClose");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		NMOACOHKBKM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MaxNum");
		BBFLFFAIFLJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Add");
		DODANKLOPFJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Reduce");
		BBEIHANBGDB = EBPOFLJGDIC.GMBACJEEACH<Slider>("mSlider_Num");
		MNIMDPJAEFF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Num");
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		KHOPKGIFLDC kHOPKGIFLDC = MMCIMBBDCPD.CEGOMBCLFEM as KHOPKGIFLDC;
		CBJLPPMNDPD = kHOPKGIFLDC.PNKOKNMLNPB;
		IIHMHEMIEPJ = kHOPKGIFLDC.FNNNMMLONBH;
		CABFAEFNFJI();
		EAIELJDFLDI();
		EKPOIBLAHKO = 0u;
		PJAJDMHKDDN(1f);
		JBPKCCPHNCO();
	}

	private void DMGLLIDENOI()
	{
		DODANKLOPFJ.interactable = JHONGFKPGBB > 1f;
		BBFLFFAIFLJ.interactable = JHONGFKPGBB != (float)ECPEOJKNEBC && JHONGFKPGBB != 0f;
		BBEIHANBGDB.value = JHONGFKPGBB;
		ALECGJNLLNK.text = Mathf.Floor(JHONGFKPGBB).ToString();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void ANJMAJHIIFH(GameObject PJIBLJBPEAO)
	{
		if (!(JHONGFKPGBB >= (float)ECPEOJKNEBC))
		{
			PJAJDMHKDDN(JHONGFKPGBB + 1f);
		}
	}

	private void PJAJDMHKDDN(float IMBDBDFDNLH)
	{
		JHONGFKPGBB = IMBDBDFDNLH;
		DMGLLIDENOI();
	}

	public JDCPIKIOHNO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	private void IIKKCAPIEGJ(GameObject PJIBLJBPEAO)
	{
		if (CBJLPPMNDPD)
		{
			if (EKPOIBLAHKO == 0)
			{
				return;
			}
			JJANDLPLIGB.interactable = false;
			Singleton<JALCBCMCHPM>.Instance.ALIPAHPONCA(IIHMHEMIEPJ.IHCHOJFOAAJ, EKPOIBLAHKO, (uint)JHONGFKPGBB, (int FBALCCPOKGO) =>
			{
				if (FBALCCPOKGO == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
				{
					Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
					Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
				}
				JJANDLPLIGB.interactable = true;
			});
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		foreach (OCINOKGJJJE item in NMADCNHILHG)
		{
			item.MHEEICBDOEE();
		}
		NMADCNHILHG.Clear();
	}

	private void JBPKCCPHNCO()
	{
		MDPHBEDHNFI.text = JPKBLHJDOAI.MEKONCAOKFG(IIHMHEMIEPJ.LOFOELMBDBM);
		if (CBJLPPMNDPD)
		{
			MDPHBEDHNFI.text = ((IIHMHEMIEPJ.IHCHOJFOAAJ == 1001) ? HOMJKCMHFCE.OEFJKLGKDEC(260148) : HOMJKCMHFCE.OEFJKLGKDEC(260149));
		}
		else
		{
			MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(260111);
		}
		ECPEOJKNEBC = (uint)Singleton<JALCBCMCHPM>.Instance.NABEHHPFFFP(IIHMHEMIEPJ.IHCHOJFOAAJ);
		EOLEPGLMBEN.gameObject.KLCJCELOAKB(IIHMHEMIEPJ.KOBOAGOEIPP.Count > 0);
		HLBCLDBCECP.transform.parent.gameObject.KLCJCELOAKB(CBJLPPMNDPD);
		MNIMDPJAEFF.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		UITemplate component = JJANDLPLIGB.transform.GetComponent<UITemplate>();
		if (CBJLPPMNDPD)
		{
			component.Texts[0].text = HOMJKCMHFCE.OEFJKLGKDEC(260157);
			JHONGFKPGBB = 1f;
			NMOACOHKBKM.text = ECPEOJKNEBC.ToString();
			BBEIHANBGDB.minValue = 1f;
			BBEIHANBGDB.maxValue = ECPEOJKNEBC;
			BBEIHANBGDB.onValueChanged.AddListener((float IMBDBDFDNLH) =>
			{
				PJAJDMHKDDN(IMBDBDFDNLH);
			});
			DMGLLIDENOI();
		}
		else
		{
			component.Texts[0].text = HOMJKCMHFCE.OEFJKLGKDEC(320002);
		}
		foreach (OCINOKGJJJE item in NMADCNHILHG)
		{
			item.MHEEICBDOEE();
		}
		NMADCNHILHG.Clear();
		ScrollListChild component2 = LLKEDGLGPPH.transform.GetComponent<ScrollListChild>();
		ScrollListChild component3 = GBHIFMHPBPO.transform.GetComponent<ScrollListChild>();
		if (component2 != null)
		{
			foreach (KeyValuePair<uint, uint> item2 in IIHMHEMIEPJ.KOBOAGOEIPP)
			{
				OCINOKGJJJE oCINOKGJJJE = new OCINOKGJJJE(component2.GHHMGPGKEBD());
				oCINOKGJJJE.PKBKGFGNFBL(item2.Key, item2.Value, NHGJFIGOIGG: false, CBJLPPMNDPD);
				NMADCNHILHG.Add(oCINOKGJJJE);
			}
		}
		if (component3 != null)
		{
			using IEnumerator<KeyValuePair<uint, uint>> enumerator2 = IIHMHEMIEPJ.FJOHFBDLKDH.GetEnumerator();
			while (enumerator2.MoveNext())
			{
				NJLNLMAKAEI CS_0024_003C_003E8__locals6 = new NJLNLMAKAEI();
				CS_0024_003C_003E8__locals6._003C_003E4__this = this;
				CS_0024_003C_003E8__locals6.kvp = enumerator2.Current;
				OCINOKGJJJE oCINOKGJJJE2 = new OCINOKGJJJE(component3.GHHMGPGKEBD());
				oCINOKGJJJE2.PKBKGFGNFBL(CS_0024_003C_003E8__locals6.kvp.Key, CS_0024_003C_003E8__locals6.kvp.Value, NHGJFIGOIGG: true, CBJLPPMNDPD, () =>
				{
					CS_0024_003C_003E8__locals6._003C_003E4__this.BHMGLFGDPGC(CS_0024_003C_003E8__locals6.kvp.Key);
				});
				NMADCNHILHG.Add(oCINOKGJJJE2);
			}
		}
		PJENNLIPHMP();
	}

	[CompilerGenerated]
	private void KAFPMDADKCJ(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
		}
		JJANDLPLIGB.interactable = true;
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
}
