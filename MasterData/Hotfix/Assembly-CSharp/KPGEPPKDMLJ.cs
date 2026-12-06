using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KPGEPPKDMLJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint DHIALHLNLFH;

	private ICNPPCEGEMN KGKDMPAAENL;

	private List<JEOBAGADGAL> MIDHAEKDOPL;

	private List<Image> AAKHIPFLDLH;

	private Material PDMACHHFEIK;

	private List<KHIMDKCCACB> PLOAPIKPBKN;

	private List<KOOGKOPADKA> EBMGEIPJPLC = new List<KOOGKOPADKA>();

	private List<Image> GAHOKBNKAJO = new List<Image>();

	private DAOJFFKLHJC NPDIPMBCHDA;

	private List<ECBNAMBPPCI> JLCEAIOCDLD = new List<ECBNAMBPPCI>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MKKIEBOAPAL;

	private RectTransform JBNEPMNPOCA;

	private RectTransform PLLNEMOMPKH;

	private TextFit BBCOIGJDEBN;

	private ScrollListChild BLEMKNLLJMF;

	private ScrollListChild FAALMOIFKAC;

	private Image KEIBGLFAMHI;

	private RectTransform HFGHFMJGDEH;

	private Text MDPHBEDHNFI;

	private RectTransform KOCKKJICDBP;

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		PNPHCEENGFE();
		EEDCJMMEBBI();
	}

	private void CPEDBGDJBEP()
	{
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG).onClick = (GameObject go) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(MKKIEBOAPAL).onClick = (GameObject go) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		};
		JBNEPMNPOCA.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		PLLNEMOMPKH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		KGKDMPAAENL = Singleton<HNODGCDADKL>.Instance.HIGABJDGDJJ(DHIALHLNLFH);
		PLOAPIKPBKN = Singleton<HNODGCDADKL>.Instance.IPFFKLGCNFJ(DHIALHLNLFH);
		_ = KGKDMPAAENL;
		BPEABJHNNOE.JFHELBAHNIM(EANLGNOHIBE);
	}

	private void EEDCJMMEBBI()
	{
		if (NPDIPMBCHDA == null)
		{
			NPDIPMBCHDA = new DAOJFFKLHJC(BLEMKNLLJMF.GHHMGPGKEBD());
		}
		NPDIPMBCHDA.PKBKGFGNFBL();
		for (int i = 0; i < EBMGEIPJPLC.Count; i++)
		{
			ECBNAMBPPCI eCBNAMBPPCI;
			if (i >= JLCEAIOCDLD.Count)
			{
				eCBNAMBPPCI = new ECBNAMBPPCI(FAALMOIFKAC.GHHMGPGKEBD());
				JLCEAIOCDLD.Add(eCBNAMBPPCI);
			}
			else
			{
				eCBNAMBPPCI = JLCEAIOCDLD.get_Item(i);
			}
			eCBNAMBPPCI.PKBKGFGNFBL(EBMGEIPJPLC.get_Item(i));
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		NPDIPMBCHDA?.MHEEICBDOEE();
		NPDIPMBCHDA = null;
		for (int i = 0; i < GAHOKBNKAJO.Count; i++)
		{
			Object.Destroy(GAHOKBNKAJO.get_Item(i).gameObject);
		}
		GAHOKBNKAJO.Clear();
		for (int j = 0; j < JLCEAIOCDLD.Count; j++)
		{
			JLCEAIOCDLD.get_Item(j).MHEEICBDOEE();
		}
		JLCEAIOCDLD.Clear();
		for (int k = 0; k < AAKHIPFLDLH.Count; k++)
		{
			Object.Destroy(AAKHIPFLDLH.get_Item(k).gameObject);
		}
		AAKHIPFLDLH.Clear();
		Singleton<AHLDGDCHIPA>.Instance.IBEOOELGBFM(PDMACHHFEIK);
	}

	private void BONOBEGHMMM()
	{
		if (PLOAPIKPBKN == null)
		{
			return;
		}
		Dictionary<uint, KOOGKOPADKA> dictionary = new Dictionary<uint, KOOGKOPADKA>();
		for (int i = 0; i < PLOAPIKPBKN.Count; i++)
		{
			KHIMDKCCACB kHIMDKCCACB = PLOAPIKPBKN.get_Item(i);
			Image image = Object.Instantiate(KEIBGLFAMHI, HFGHFMJGDEH);
			image.transform.SetAsLastSibling();
			image.gameObject.SetActive(value: true);
			int num = (int)(kHIMDKCCACB.ALHBKKJKIEO - 1);
			if (MIDHAEKDOPL.Count > num)
			{
				image.transform.localPosition = new Vector3(MIDHAEKDOPL.get_Item(num).PLMGEHDBGHL, MIDHAEKDOPL.get_Item(num).DICDPMKDPDN, 0f);
			}
			KOOGKOPADKA dataById = LKPKEOCIFAI.FEMOLGDFHJI.GetDataById(kHIMDKCCACB.LKKDKMMMOKM, ignoreEmpty: true);
			if (dataById != null)
			{
				AMBOBCBHDLA dataById2 = LKPKEOCIFAI.OKHIEEFAALD.GetDataById(dataById.HFNENAHFCDM);
				if (dataById2 != null && !string.IsNullOrEmpty(dataById2.LOBIOAGBILB))
				{
					image.sprite = APCFNMEIDEM.BLPBBEDOMAL(dataById2.LOBIOAGBILB);
				}
				if (!dictionary.ContainsKey(kHIMDKCCACB.LKKDKMMMOKM))
				{
					dictionary.Add(kHIMDKCCACB.LKKDKMMMOKM, dataById);
				}
			}
			GAHOKBNKAJO.Add(image);
		}
		EBMGEIPJPLC.Clear();
		foreach (KOOGKOPADKA value in dictionary.Values)
		{
			EBMGEIPJPLC.Add(value);
		}
		EBMGEIPJPLC.Sort((KOOGKOPADKA x, KOOGKOPADKA y) => -x.DGHHDPMHDAG.CompareTo(y.DGHHDPMHDAG));
	}

	private void MEOEEPEPLCJ()
	{
		MIDHAEKDOPL = new List<JEOBAGADGAL>();
		AAKHIPFLDLH = new List<Image>();
		float num = KOCKKJICDBP.anchoredPosition.x - 86f;
		float num2 = KOCKKJICDBP.anchoredPosition.y - 196f;
		for (int i = 1; i <= 15; i++)
		{
			for (int j = 1; j <= 15; j++)
			{
				Image image = Object.Instantiate(KEIBGLFAMHI, HFGHFMJGDEH);
				image.transform.SetAsLastSibling();
				float num3 = (float)((i - 1) * 24) + num - 18f;
				float num4 = ((i % 2 != 0) ? ((float)((j - 1) * 27) + num2) : ((float)((j - 1) * 27) + num2 + 13f));
				image.transform.localPosition = new Vector3(num3, num4, 0f);
				image.gameObject.SetActive(value: true);
				JEOBAGADGAL item = new JEOBAGADGAL(num3, num4);
				MIDHAEKDOPL.Add(item);
				AAKHIPFLDLH.Add(image);
			}
		}
		PDMACHHFEIK = Singleton<JIHMNDGPNMF>.Instance.AGKKAPCGEOD("UIEffect/UILight/UI_Light_01");
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	public KPGEPPKDMLJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			DHIALHLNLFH = (uint)BLBAOLKJKLI.CEGOMBCLFEM;
		}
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

	public void PNPHCEENGFE()
	{
		for (int i = 0; i < AAKHIPFLDLH.Count; i++)
		{
			Image image = AAKHIPFLDLH.get_Item(i);
			string text = Singleton<HNODGCDADKL>.Instance.JMEDOOLJJNE((uint)(i + 1));
			if (!string.IsNullOrEmpty(text))
			{
				image.color = OGHFECDKBND.JPDCCPKBBJJ(text);
			}
			else
			{
				image.color = OGHFECDKBND.JPDCCPKBBJJ("333839");
			}
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		CPEDBGDJBEP();
		MEOEEPEPLCJ();
		BONOBEGHMMM();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MKKIEBOAPAL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close1");
		JBNEPMNPOCA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MapInfo");
		PLLNEMOMPKH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Process");
		BBCOIGJDEBN = EBPOFLJGDIC.GMBACJEEACH<TextFit>("mTextFit_Describe");
		BLEMKNLLJMF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Title");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		KEIBGLFAMHI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Event");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		KOCKKJICDBP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Map");
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}
}
