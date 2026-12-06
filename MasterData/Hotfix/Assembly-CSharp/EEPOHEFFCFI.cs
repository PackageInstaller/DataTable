using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EEPOHEFFCFI : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<AMLDDJMLKGK> BHGAKIAIGPI = new List<AMLDDJMLKGK>();

	private List<HMIEFAAKFLM> BBDDJFOGABC = new List<HMIEFAAKFLM>();

	private OIJFLKHENML OEDJAIAEONJ;

	private MJHJCPICCOD OICOHDOLLEI;

	private int PLNDEKDFFBJ = int.MaxValue;

	private int MKIEDPDFGLG;

	private int CLAMOBEFCLH = 1;

	private AJKNCHEJGEA IGGJIGCDGHA;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Button EFNGIBDCLCK;

	private Button EKLHLCICAGO;

	private Component EGGFMCMCMOK;

	private Text MDPHBEDHNFI;

	private RectTransform BBFCDCALDGI;

	private RectTransform DNBENIJCFAG;

	private Text CPCDMCOIBMM;

	private Text OGGOKLGICCO;

	private RectTransform HKBALBGAEGG;

	private RectTransform GDILILGFDMO;

	private Button MPNJGNMICBC;

	private Button NPONJGIGPIN;

	private Button GLIKJEEEFHH;

	private Button LNAKFGKKMCP;

	private RectTransform PKADAJJHHDP;

	private Slider BKPAABANANL;

	private Text JHLCGCEPODD;

	private Text EPOJBJHJILL;

	private VerticalLayoutGroup KJIIBHDJKAG;

	private ScrollRect BNAAGCCBIII;

	private RectTransform EDOGGLLBNCF;

	private RectTransform BAOCFFCJELG;

	private ScrollListChild FAALMOIFKAC;

	private void ODPKGLMFBIE(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			CNOJEBGJKCK();
			int num = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(OEDJAIAEONJ.IHCHOJFOAAJ, 0L);
			Singleton<MessageSystemEx>.Instance.SendMessage(1160u, OEDJAIAEONJ.IHCHOJFOAAJ, num);
			if (MKIEDPDFGLG == 0)
			{
				AIGCGOECLDE();
				return;
			}
			MKIEDPDFGLG = 1;
			DMGLLIDENOI();
		}
	}

	protected override void MHEEICBDOEE()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ ^ /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void GPFKBKJOJHF(GameObject PJIBLJBPEAO)
	{
		if (MKIEDPDFGLG > 1)
		{
			PJAJDMHKDDN(MKIEDPDFGLG - 1);
		}
	}

	private void FAPICEEJJGF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject go) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIRepositoryComposeDialog);
		};
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = (GameObject go) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIRepositoryComposeDialog);
		};
		MHCKECCEIAH.DCCGIKDBLPO(EFNGIBDCLCK).onClick = (GameObject go) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIRepositoryComposeDialog);
		};
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = LLHAEMJEDBJ;
		MHCKECCEIAH.DCCGIKDBLPO(NPONJGIGPIN).onClick = ANJMAJHIIFH;
		MHCKECCEIAH.DCCGIKDBLPO(MPNJGNMICBC).onClick = GPFKBKJOJHF;
		MHCKECCEIAH.DCCGIKDBLPO(GLIKJEEEFHH).onClick = AIBJEJEPNJA;
		MHCKECCEIAH.DCCGIKDBLPO(LNAKFGKKMCP).onClick = FIBPGCAOIPF;
		EBPOFLJGDIC.ELDBBLFAKNG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_R3, (HIDInputActionBinding MEDBFFEIMGC) =>
		{
			if (PLNDEKDFFBJ >= 0 && PLNDEKDFFBJ < BHGAKIAIGPI.Count)
			{
				BHGAKIAIGPI.get_Item(PLNDEKDFFBJ).NNOHFBDHPGI();
			}
		}, PPMBNIEFEDN.Common_Square);
	}

	private void AIGCGOECLDE()
	{
		int num = 0;
		for (int i = 0; i < BBDDJFOGABC.Count; i++)
		{
			HMIEFAAKFLM hMIEFAAKFLM = BBDDJFOGABC.get_Item(i);
			if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK((uint)hMIEFAAKFLM.HFECNFHCGGM, 0L) >= hMIEFAAKFLM.PLOJGEPEHHL)
			{
				num = i;
				break;
			}
		}
		int count = BBDDJFOGABC.Count;
		float height = HKBALBGAEGG.parent.GetComponent<RectTransform>().rect.height;
		float spacing = KJIIBHDJKAG.spacing;
		float num2 = 100f;
		if (HKBALBGAEGG.childCount > 0)
		{
			LayoutElement component = HKBALBGAEGG.GetChild(0).GetComponent<LayoutElement>();
			if (component != null)
			{
				num2 = component.minHeight;
			}
		}
		float num3 = num2 * (float)count + spacing * (float)(count + 1);
		BNAAGCCBIII.inertia = false;
		if (num3 > height)
		{
			float num4 = 0f;
			if (num < 2)
			{
				num4 = 0f;
			}
			else
			{
				num4 = ((num != count - 1) ? ((float)(num - 1) * (spacing + num2)) : (num3 - height));
			}
			FLDPHCBCHLC.HEJEFEKHGNE(HKBALBGAEGG, num4, 0f, 1f);
		}
		if (IGGJIGCDGHA != null)
		{
			IGGJIGCDGHA.OFCHJEBIIKP();
		}
		IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object BPHHALPPCME) =>
		{
			BNAAGCCBIII.inertia = true;
		});
		BHMGLFGDPGC(num);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		EFNGIBDCLCK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnCancel");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Component>("mText_Content");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		BBFCDCALDGI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnLeft");
		DNBENIJCFAG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnRight");
		CPCDMCOIBMM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ItemCount");
		OGGOKLGICCO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Rate");
		HKBALBGAEGG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ComposeContent");
		GDILILGFDMO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ItemContent");
		MPNJGNMICBC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_SliderReduce");
		NPONJGIGPIN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_SliderAdd");
		GLIKJEEEFHH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Max");
		LNAKFGKKMCP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Min");
		PKADAJJHHDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Knot");
		BKPAABANANL = EBPOFLJGDIC.GMBACJEEACH<Slider>("mSlider_Decompose");
		JHLCGCEPODD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Max");
		EPOJBJHJILL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ComposeNum");
		KJIIBHDJKAG = EBPOFLJGDIC.GMBACJEEACH<VerticalLayoutGroup>("mVerticalLayoutGroup_Item");
		BNAAGCCBIII = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_Item");
		EDOGGLLBNCF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBg");
		BAOCFFCJELG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mInput_TargetItem");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
	}

	private void ANJMAJHIIFH(GameObject PJIBLJBPEAO)
	{
		if (MKIEDPDFGLG < CLAMOBEFCLH)
		{
			PJAJDMHKDDN(MKIEDPDFGLG + 1);
		}
	}

	[CompilerGenerated]
	private void GCJMLHBHMLK(object BPHHALPPCME)
	{
		BNAAGCCBIII.inertia = true;
	}

	[CompilerGenerated]
	private void PIOHBIDHLAN(HIDInputActionBinding MEDBFFEIMGC)
	{
		if (PLNDEKDFFBJ >= 0 && PLNDEKDFFBJ < BHGAKIAIGPI.Count)
		{
			BHGAKIAIGPI.get_Item(PLNDEKDFFBJ).NNOHFBDHPGI();
		}
	}

	private void LLHAEMJEDBJ(GameObject PJIBLJBPEAO)
	{
		if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			if (MKIEDPDFGLG == 0)
			{
				PDOCNHDPILG.LMNJKPJOPIG(1105);
			}
			else if (PLNDEKDFFBJ >= 0 && PLNDEKDFFBJ < BBDDJFOGABC.Count)
			{
				HMIEFAAKFLM hMIEFAAKFLM = BBDDJFOGABC.get_Item(PLNDEKDFFBJ);
				Singleton<EEDEOLNDCFF>.Instance.OKAFHKBPNNN(OEDJAIAEONJ.IHCHOJFOAAJ, (uint)MKIEDPDFGLG, (uint)hMIEFAAKFLM.HFECNFHCGGM, ODPKGLMFBIE);
			}
		}
	}

	private void FIBPGCAOIPF(GameObject PJIBLJBPEAO)
	{
		PJAJDMHKDDN(1);
	}

	protected override void FALCDMCOLAO()
	{
		EBPOFLJGDIC.BOMPAAMLPKN();
		foreach (AMLDDJMLKGK item in BHGAKIAIGPI)
		{
			item.MHEEICBDOEE();
		}
		if (OICOHDOLLEI != null)
		{
			OICOHDOLLEI.MHEEICBDOEE();
		}
		if (IGGJIGCDGHA != null)
		{
			IGGJIGCDGHA.OFCHJEBIIKP();
			IGGJIGCDGHA = null;
		}
		BHGAKIAIGPI.Clear();
		BBDDJFOGABC.Clear();
		base.FALCDMCOLAO();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MPCNKJNKGOL();
		FAPICEEJJGF();
	}

	private void DOGBDJNFICI(float IMBDBDFDNLH)
	{
		PJAJDMHKDDN((int)IMBDBDFDNLH);
	}

	private void MPCNKJNKGOL()
	{
		PLNDEKDFFBJ = int.MaxValue;
		OICOHDOLLEI = new MJHJCPICCOD(GDILILGFDMO, OCGOGGDCOFE: true);
		OICOHDOLLEI.AGBIEHDPONB(OEDJAIAEONJ, 0, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: true, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L, CHEKMPBOPHL: true);
		EBPOFLJGDIC.PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Square, OICOHDOLLEI.HOODHEPCCMM, BAOCFFCJELG);
		BBDDJFOGABC.Clear();
		foreach (KeyValuePair<uint, uint> item in OEDJAIAEONJ.NALNEPHBGGI)
		{
			uint key = item.Key;
			uint value = item.Value;
			if (HOMJKCMHFCE.LCKCNCHCODK(key, HOMJKCMHFCE.AMIMOHLAOML.ItemCompose))
			{
				BBDDJFOGABC.Add(new HMIEFAAKFLM
				{
					HFECNFHCGGM = (int)key,
					PLOJGEPEHHL = (int)value
				});
			}
		}
		BBDDJFOGABC.Sort((HMIEFAAKFLM a, HMIEFAAKFLM b) =>
		{
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(a.HFECNFHCGGM);
			OIJFLKHENML oIJFLKHENML2 = HOMJKCMHFCE.OMFPOKKFHHO(b.HFECNFHCGGM);
			return oIJFLKHENML.LLHOLOLDGHL.CompareTo(oIJFLKHENML2.LLHOLOLDGHL);
		});
		for (int num = 0; num < BBDDJFOGABC.Count; num++)
		{
			AMLDDJMLKGK aMLDDJMLKGK = new AMLDDJMLKGK(FAALMOIFKAC.GHHMGPGKEBD());
			aMLDDJMLKGK.PKBKGFGNFBL(BBDDJFOGABC.get_Item(num), (uint)num, this);
			BHGAKIAIGPI.Add(aMLDDJMLKGK);
		}
		UITemplate component = GLIKJEEEFHH.transform.GetComponent<UITemplate>();
		UITemplate component2 = LNAKFGKKMCP.transform.GetComponent<UITemplate>();
		if (component != null)
		{
			Text[] texts = component.Texts;
			if (texts != null && texts.Length != 0)
			{
				component.Texts[0].text = HOMJKCMHFCE.OEFJKLGKDEC(1078);
			}
		}
		if (component2 != null)
		{
			Text[] texts2 = component2.Texts;
			if (texts2 != null && texts2.Length != 0)
			{
				component2.Texts[0].text = HOMJKCMHFCE.OEFJKLGKDEC(1079);
			}
		}
		Transform transform = EDOGGLLBNCF.GetChild(0).Find("GrpBg/ImgBg3");
		if (transform != null)
		{
			transform.gameObject.SetActive(value: false);
		}
		AIGCGOECLDE();
	}

	private void CNOJEBGJKCK()
	{
		int num = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(OEDJAIAEONJ.IHCHOJFOAAJ, 0L);
		CPCDMCOIBMM.text = HOMJKCMHFCE.OEFJKLGKDEC(808, num);
		if (PLNDEKDFFBJ < 0 || PLNDEKDFFBJ >= BBDDJFOGABC.Count)
		{
			LoggerHelper.Error("UIRepositoryComposeDialog: Invalid selectIndex");
			return;
		}
		HMIEFAAKFLM hMIEFAAKFLM = BBDDJFOGABC.get_Item(PLNDEKDFFBJ);
		OGGOKLGICCO.text = $"{hMIEFAAKFLM.PLOJGEPEHHL}:1";
		foreach (AMLDDJMLKGK item in BHGAKIAIGPI)
		{
			item.JGELFPBBMKF();
			item.OCJHPGDFPFE((uint)PLNDEKDFFBJ);
		}
		int num2 = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK((uint)hMIEFAAKFLM.HFECNFHCGGM, 0L);
		if (num2 >= hMIEFAAKFLM.PLOJGEPEHHL)
		{
			CLAMOBEFCLH = Mathf.FloorToInt((float)num2 / (float)hMIEFAAKFLM.PLOJGEPEHHL);
			CLAMOBEFCLH = ((CLAMOBEFCLH < (int)LKPKEOCIFAI.HJEOEEHIBHG.PAFBPAPLFFI) ? CLAMOBEFCLH : ((int)LKPKEOCIFAI.HJEOEEHIBHG.PAFBPAPLFFI));
			JHLCGCEPODD.text = CLAMOBEFCLH.ToString();
			BKPAABANANL.minValue = 1f;
			BKPAABANANL.maxValue = CLAMOBEFCLH;
			BKPAABANANL.onValueChanged.RemoveAllListeners();
			BKPAABANANL.onValueChanged.AddListener(DOGBDJNFICI);
			DMGLLIDENOI();
		}
		else
		{
			JHLCGCEPODD.text = "1";
			BKPAABANANL.minValue = 1f;
			BKPAABANANL.maxValue = 1f;
			CLAMOBEFCLH = 1;
			BKPAABANANL.value = 0f;
			MKIEDPDFGLG = 0;
			DMGLLIDENOI();
		}
	}

	public EEPOHEFFCFI(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM is KHKMBAEBCCK kHKMBAEBCCK)
		{
			OEDJAIAEONJ = kHKMBAEBCCK.OEDJAIAEONJ;
		}
		else
		{
			LoggerHelper.Error("UIRepositoryComposeDialog: Invalid UserData");
		}
	}

	private void DMGLLIDENOI()
	{
		LNAKFGKKMCP.NPHPGCCJMMO(MKIEDPDFGLG > 1);
		MPNJGNMICBC.NPHPGCCJMMO(MKIEDPDFGLG > 1);
		bool jLDANEKNAAH = MKIEDPDFGLG != CLAMOBEFCLH && MKIEDPDFGLG != 0;
		GLIKJEEEFHH.NPHPGCCJMMO(jLDANEKNAAH);
		NPONJGIGPIN.NPHPGCCJMMO(jLDANEKNAAH);
		BKPAABANANL.SetValueWithoutNotify(MKIEDPDFGLG);
		EPOJBJHJILL.text = Mathf.FloorToInt(MKIEDPDFGLG).ToString();
	}

	public void BHMGLFGDPGC(int JFDBEBMJNEE)
	{
		if (PLNDEKDFFBJ != JFDBEBMJNEE)
		{
			PLNDEKDFFBJ = JFDBEBMJNEE;
			PJAJDMHKDDN(1);
			CNOJEBGJKCK();
		}
	}

	private void PJAJDMHKDDN(int IMBDBDFDNLH)
	{
		MKIEDPDFGLG = IMBDBDFDNLH;
		DMGLLIDENOI();
	}

	private void AIBJEJEPNJA(GameObject PJIBLJBPEAO)
	{
		PJAJDMHKDDN(CLAMOBEFCLH);
	}
}
