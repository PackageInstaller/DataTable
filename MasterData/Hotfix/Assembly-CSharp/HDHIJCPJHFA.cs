using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HDHIJCPJHFA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class AHOIGOJHFAC
	{
		public uint AIHEPMBNIJA;

		public uint DKDGBEEPCEH;

		public Action OBEDKLNBJGK;

		public AHOIGOJHFAC()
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

	private class BHOGEBHGCKE
	{
		private readonly Transform IIOABMACGMK;

		private readonly Text DCLHIBHKHKB;

		private readonly Text DBFHOHHAFIG;

		private readonly Text LOAACKJFAJN;

		public void MHEEICBDOEE()
		{
			if (IIOABMACGMK != null)
			{
				UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
			}
		}

		public BHOGEBHGCKE(Transform IIHMKDNGOAA)
		{
			IIOABMACGMK = IIHMKDNGOAA;
			DCLHIBHKHKB = IIHMKDNGOAA.Find("Text_Name")?.GetComponent<Text>();
			DBFHOHHAFIG = IIHMKDNGOAA.Find("GrpNum/Text_Lv1")?.GetComponent<Text>();
			LOAACKJFAJN = IIHMKDNGOAA.Find("GrpNum/Text_Lv2")?.GetComponent<Text>();
			IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: true);
		}

		public void PKBKGFGNFBL(HLHNPKHPMED GLPCPDGIGML, uint AIHEPMBNIJA)
		{
			if (PDJCJKCBEOC.KJDBAKIFPLE(GLPCPDGIGML, (EBOAPJKHDLL)AIHEPMBNIJA, HHLADDBPHEK.AfterUpgrade, out var IFMGBIGDENN))
			{
				PDJCJKCBEOC.CPINBFGMJBH(IFMGBIGDENN, DCLHIBHKHKB, DBFHOHHAFIG, LOAACKJFAJN);
			}
		}
	}

	private uint AIHEPMBNIJA;

	private uint DKDGBEEPCEH;

	private Action OBEDKLNBJGK;

	private readonly List<Transform> BJPGPCLEPPP = new List<Transform>();

	private readonly List<BHOGEBHGCKE> PMPDEHBIKML = new List<BHOGEBHGCKE>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Text MDPHBEDHNFI;

	private RectTransform MDLCLCJIFBF;

	private Text DBFHOHHAFIG;

	private Text LOAACKJFAJN;

	private ScrollListChild AAGIMPEHIDA;

	private ScrollListChild PEEOEJKOLDN;

	private RectTransform CGJOIGOKJNI;

	private RectTransform BHCLNCLMFMN;

	private Text LDEHKMFJDAI;

	private Text PPOLEEEBFIA;

	private Image EFEGNMHMMLE;

	private void GNCHECNBGPA()
	{
		foreach (Transform item in BJPGPCLEPPP)
		{
			if (item != null)
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
		}
		BJPGPCLEPPP.Clear();
	}

	private void DLOFEACKEEJ()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject BPHHALPPCME) =>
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
		};
	}

	private void PHLDJPJEFPJ()
	{
		if (DBFHOHHAFIG != null)
		{
			DBFHOHHAFIG.text = "Lv." + ((DKDGBEEPCEH != 0) ? (DKDGBEEPCEH - 1) : 0u);
		}
		if (LOAACKJFAJN != null)
		{
			LOAACKJFAJN.text = "Lv." + DKDGBEEPCEH;
		}
		LDEHKMFJDAI.text = HOMJKCMHFCE.OEFJKLGKDEC(2018023);
		PPOLEEEBFIA.text = HOMJKCMHFCE.OEFJKLGKDEC(2018024);
		if (EFEGNMHMMLE != null && AIHEPMBNIJA != 0)
		{
			EFEGNMHMMLE.NOKAKOLECDM(APCFNMEIDEM.OOIALDOLBOF($"UIRes/Atlas/ES/Science/Icon_EsTechEnum_{AIHEPMBNIJA}"));
		}
		bool flag = DKDGBEEPCEH == 1;
		MDLCLCJIFBF.KJKHOEOBEPE(!flag);
		if (!(MDPHBEDHNFI == null))
		{
			if (flag)
			{
				MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(2018022);
				return;
			}
			JIDKHMPHPCB dataById = LKPKEOCIFAI.KOCENLDCNGP.GetDataById(AIHEPMBNIJA, ignoreEmpty: true);
			MDPHBEDHNFI.text = ((dataById != null) ? dataById.NALBOGJHKLA.EFBNCCHMFCE : string.Empty);
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		MDLCLCJIFBF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLv");
		DBFHOHHAFIG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv1");
		LOAACKJFAJN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv2");
		AAGIMPEHIDA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpAttributeNewList");
		PEEOEJKOLDN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpAttributeLvList");
		CGJOIGOKJNI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNewEmpty");
		BHCLNCLMFMN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLvEmpty");
		LDEHKMFJDAI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NewTitle");
		PPOLEEEBFIA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LvTitle");
		EFEGNMHMMLE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Logo");
	}

	private void JGNANHECAJA()
	{
		GNCHECNBGPA();
		if (AAGIMPEHIDA == null)
		{
			MEFOBDBMEHF();
			return;
		}
		List<HLHNPKHPMED> list = ADLADDLMOHN();
		for (int i = 0; i < list.Count; i++)
		{
			HLHNPKHPMED hLHNPKHPMED = list.get_Item(i);
			if (PDJCJKCBEOC.PDNHCCCIHAO((AECCNIIGOJK)hLHNPKHPMED.BLKGMOMMADI) && PDJCJKCBEOC.KJDBAKIFPLE(hLHNPKHPMED, (EBOAPJKHDLL)AIHEPMBNIJA, HHLADDBPHEK.AfterUpgrade, out var IFMGBIGDENN))
			{
				Transform transform = AAGIMPEHIDA.GHHMGPGKEBD();
				Text text = transform.Find("Text_Name")?.GetComponent<Text>();
				if (text != null)
				{
					text.text = IFMGBIGDENN.MOLMKCBPIAH;
				}
				transform.KJKHOEOBEPE(JLDANEKNAAH: true);
				BJPGPCLEPPP.Add(transform);
			}
		}
		MEFOBDBMEHF();
	}

	public HDHIJCPJHFA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is AHOIGOJHFAC aHOIGOJHFAC)
		{
			AIHEPMBNIJA = aHOIGOJHFAC.AIHEPMBNIJA;
			DKDGBEEPCEH = aHOIGOJHFAC.DKDGBEEPCEH;
			OBEDKLNBJGK = aHOIGOJHFAC.OBEDKLNBJGK;
		}
	}

	private void BMLNDINOKLO()
	{
		PHGFFMMMPPF();
		if (PEEOEJKOLDN == null)
		{
			CCNMGACNLKC();
			return;
		}
		List<HLHNPKHPMED> list = ADLADDLMOHN();
		for (int i = 0; i < list.Count; i++)
		{
			HLHNPKHPMED hLHNPKHPMED = list.get_Item(i);
			if (!PDJCJKCBEOC.PDNHCCCIHAO((AECCNIIGOJK)hLHNPKHPMED.BLKGMOMMADI))
			{
				BHOGEBHGCKE bHOGEBHGCKE = new BHOGEBHGCKE(PEEOEJKOLDN.GHHMGPGKEBD());
				bHOGEBHGCKE.PKBKGFGNFBL(hLHNPKHPMED, AIHEPMBNIJA);
				PMPDEHBIKML.Add(bHOGEBHGCKE);
			}
		}
		CCNMGACNLKC();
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

	private void PHGFFMMMPPF()
	{
		foreach (BHOGEBHGCKE item in PMPDEHBIKML)
		{
			item?.MHEEICBDOEE();
		}
		PMPDEHBIKML.Clear();
	}

	[CompilerGenerated]
	private void HBILOHMAPBG(GameObject BPHHALPPCME)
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

	protected override void FALCDMCOLAO()
	{
		GNCHECNBGPA();
		PHGFFMMMPPF();
		Action oBEDKLNBJGK = OBEDKLNBJGK;
		OBEDKLNBJGK = null;
		oBEDKLNBJGK?.Invoke();
		base.FALCDMCOLAO();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DLOFEACKEEJ();
		PHLDJPJEFPJ();
		JGNANHECAJA();
		BMLNDINOKLO();
	}

	private void MEFOBDBMEHF()
	{
		bool flag = BJPGPCLEPPP.Count > 0;
		AAGIMPEHIDA.KJKHOEOBEPE(flag);
		CGJOIGOKJNI.KJKHOEOBEPE(!flag);
	}

	private List<HLHNPKHPMED> ADLADDLMOHN()
	{
		List<HLHNPKHPMED> list = new List<HLHNPKHPMED>();
		HCOGKGGKCIM dataById = LKPKEOCIFAI.IDCAKLDCMIO.GetDataById(Singleton<MHJIIPMGNOD>.Instance.ACOMAGONNML, ignoreEmpty: true);
		if (dataById == null || dataById.BJHIGAPDGBP.Count == 0)
		{
			return list;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			HECEJNCEHMN dataById2 = LKPKEOCIFAI.ODKFPMEOIIM.GetDataById(dataById.BJHIGAPDGBP[i], ignoreEmpty: true);
			if (dataById2 == null || dataById2.GFGAGCCCFNG != AIHEPMBNIJA || dataById2.JJDBINEHHEK != DKDGBEEPCEH)
			{
				continue;
			}
			if (dataById2.CGACKCDAKAO == 0)
			{
				break;
			}
			LLAIJEBBHED dataById3 = LKPKEOCIFAI.CKFGIIDPHIG.GetDataById(dataById2.CGACKCDAKAO, ignoreEmpty: true);
			if (dataById3 == null || dataById3.BJHIGAPDGBP.Count == 0)
			{
				break;
			}
			for (int j = 0; j < dataById3.BJHIGAPDGBP.Count; j++)
			{
				HLHNPKHPMED dataById4 = LKPKEOCIFAI.DPHCDHDJFPN.GetDataById(dataById3.BJHIGAPDGBP[j], ignoreEmpty: true);
				if (dataById4 != null)
				{
					list.Add(dataById4);
				}
			}
			break;
		}
		return list;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void CCNMGACNLKC()
	{
		bool flag = PMPDEHBIKML.Count > 0;
		PEEOEJKOLDN.KJKHOEOBEPE(flag);
		BHCLNCLMFMN.KJKHOEOBEPE(!flag);
	}
}
