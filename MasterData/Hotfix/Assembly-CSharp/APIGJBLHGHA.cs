using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class APIGJBLHGHA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class BECHOCFNDGJ
	{
		public readonly HNOIJIAPLAD HPOFMLPILJM;

		public BECHOCFNDGJ(HNOIJIAPLAD PLIAKPIMEOB)
		{
			HPOFMLPILJM = PLIAKPIMEOB;
		}
	}

	private HNOIJIAPLAD MKIAKIDCMOJ;

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	private Text DCLHIBHKHKB;

	private Text BALPIFAECBK;

	private Text PKFKHBDEMNG;

	private Text NHPFLPCEEAA;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private RectTransform INDJIGPILHB;

	private ScrollListChild CAGOOGALKNF;

	private RectTransform NFDGKIDIJBK;

	private RectTransform JEBCEHIOMLB;

	private RectTransform KMDKLKHOKAK;

	private RectTransform JIOKJAICPNO;

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected unsafe override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		if (MMCIMBBDCPD.CEGOMBCLFEM != null)
		{
			BECHOCFNDGJ bECHOCFNDGJ = (BECHOCFNDGJ)MMCIMBBDCPD.CEGOMBCLFEM;
			if (bECHOCFNDGJ != null)
			{
				MKIAKIDCMOJ = bECHOCFNDGJ.HPOFMLPILJM;
			}
			else
			{
				Debug.LogError("param == null in UICombatEXBuffDialog.OnInit()!");
			}
		}
		else
		{
			Debug.LogError("UIParam.UserData == null in UICombatEXBuffDialog.OnInit()!");
		}
		if (MKIAKIDCMOJ.LNJMKFILNNF.Count > 0)
		{
			NFDGKIDIJBK.gameObject.SetActive(value: true);
			for (int i = 0; i < MKIAKIDCMOJ.LNJMKFILNNF.Count; i++)
			{
				AMOLJFDNBBA dataById = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(MKIAKIDCMOJ.LNJMKFILNNF[i]);
				Transform obj = ((i == 0) ? KMDKLKHOKAK : Object.Instantiate(KMDKLKHOKAK.gameObject, NFDGKIDIJBK).transform);
				obj.Find("GrpText/Text_Name").GetComponent<Text>().text = JPKBLHJDOAI.MEKONCAOKFG(dataById.MOLMKCBPIAH);
				obj.Find("GrpText/Text_Des").GetComponent<Text>().text = OGENCOPOFLA(dataById);
				obj.Find("GrpWeather/Root/Icon_Weather").GetComponent<Image>().sprite = APCFNMEIDEM.EDNEPIAHFOO(dataById.POCDOGDOJGI);
			}
		}
		else
		{
			NFDGKIDIJBK.gameObject.SetActive(value: false);
		}
		if (MKIAKIDCMOJ.BMEACNGCOKB.Count > 0)
		{
			JEBCEHIOMLB.gameObject.SetActive(value: true);
			for (int j = 0; j < MKIAKIDCMOJ.BMEACNGCOKB.Count; j++)
			{
				AMOLJFDNBBA dataById2 = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(MKIAKIDCMOJ.BMEACNGCOKB[j]);
				Transform obj2 = ((j == 0) ? JIOKJAICPNO : Object.Instantiate(JIOKJAICPNO.gameObject, JEBCEHIOMLB).transform);
				obj2.Find("GrpText/Text_Name").GetComponent<Text>().text = JPKBLHJDOAI.MEKONCAOKFG(dataById2.MOLMKCBPIAH);
				obj2.Find("GrpText/Text_Des").GetComponent<Text>().text = OGENCOPOFLA(dataById2);
				obj2.Find("GrpBuff/Root/Icon_Buff").GetComponent<Image>().sprite = APCFNMEIDEM.EDNEPIAHFOO(dataById2.POCDOGDOJGI);
			}
		}
		else
		{
			JEBCEHIOMLB.gameObject.SetActive(value: false);
		}
		ButtonEventTriggerListener.GMBACJEEACH(MDOKDHOMPNJ.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((ulong)(*(long*)(nint)/*Error near IL_0003: Stack underflow*/) > ulong.MaxValue)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((ulong)(*(long*)(nint)/*Error near IL_0003: Stack underflow*/) > ulong.MaxValue)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		};
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	public APIGJBLHGHA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void ACMGMJDGJHH()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		PKFKHBDEMNG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name_1");
		NHPFLPCEEAA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des_1");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		CAGOOGALKNF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpCurrency");
		NFDGKIDIJBK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpWeather");
		JEBCEHIOMLB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBuff");
		KMDKLKHOKAK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ItemWeather");
		JIOKJAICPNO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ItemBuff");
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

	[CompilerGenerated]
	private unsafe void CMJHBAFOFHF(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((ulong)(*(long*)(nint)/*Error near IL_0003: Stack underflow*/) > ulong.MaxValue)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private string OGENCOPOFLA(AMOLJFDNBBA GNHNOJGJINP)
	{
		string format = JPKBLHJDOAI.MEKONCAOKFG(GNHNOJGJINP.CBKAMNBKFLA);
		string text = GNHNOJGJINP.EKLCJLPPFLD;
		List<string> list = new List<string>();
		if (!MFOJJCADFLK.FNGCCMMKDEK(text))
		{
			string[] array = text.Split(';');
			for (int i = 0; i < array.Length; i++)
			{
				string iNDFEGPJJLP = array[i].Split(':')[1];
				list.Add(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(iNDFEGPJJLP.BGEHJPHGIKO()).MOLMKCBPIAH));
			}
		}
		object[] args = list.ToArray();
		return string.Format(format, args);
	}

	[CompilerGenerated]
	private unsafe void HGIAEHNKAIA(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((ulong)(*(long*)(nint)/*Error near IL_0003: Stack underflow*/) > ulong.MaxValue)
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
}
