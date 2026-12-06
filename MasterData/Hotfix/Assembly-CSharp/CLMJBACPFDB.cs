using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CLMJBACPFDB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint OJOMLALPNHM;

	private List<DPPPPDNLGAH> IAFKBGKNJAH = new List<DPPPPDNLGAH>();

	private List<float> EJLIKIGOILM = new List<float>();

	private List<uint> POEDINDGEEO = new List<uint>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MKKIEBOAPAL;

	private Text ENLFHBKPHGO;

	private SmoothMask PICPKHFMOAD;

	private ScrollListChild AMJJCEFAFOJ;

	public CLMJBACPFDB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		OJOMLALPNHM = Convert.ToUInt32(BLBAOLKJKLI.CEGOMBCLFEM);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		PJDBLMHDNGH();
	}

	private void ELNDJNFKFON(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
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

	private void BECGLGNGOJH()
	{
		PGBKJMJHMEG pGBKJMJHMEG = Singleton<DFPIPJGBAHF>.Instance.FBEBLMLHFLK(OJOMLALPNHM);
		ENLFHBKPHGO.text = HOMJKCMHFCE.OEFJKLGKDEC(500021) + pGBKJMJHMEG.DHJGDEJOFCP;
		for (int i = 0; i < POEDINDGEEO.Count; i++)
		{
			DPPPPDNLGAH dPPPPDNLGAH = new DPPPPDNLGAH(AMJJCEFAFOJ.GHHMGPGKEBD());
			dPPPPDNLGAH.PKBKGFGNFBL(POEDINDGEEO.get_Item(i), OJOMLALPNHM, OJEECEJIDFF);
			IAFKBGKNJAH.Add(dPPPPDNLGAH);
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(AMJJCEFAFOJ.GetComponent<RectTransform>());
		float x = LHNGKALMHLN.PGCMAAPABCK(AMJJCEFAFOJ.GetComponent<RectTransform>()).x;
		for (int j = 0; j < IAFKBGKNJAH.Count; j++)
		{
			float item = IAFKBGKNJAH.get_Item(j).IIOABMACGMK.GetComponent<RectTransform>().anchoredPosition.x / x;
			EJLIKIGOILM.Add(item);
		}
		LANGPACDPED();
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

	private void GBJKFDGPBIB()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(31201u, PCAHIFENIPE);
	}

	private void DNBBEIKFFEO()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = ELNDJNFKFON;
		MHCKECCEIAH.DCCGIKDBLPO(MKKIEBOAPAL).onClick = ELNDJNFKFON;
		GBJKFDGPBIB();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		POEDINDGEEO = Singleton<DFPIPJGBAHF>.Instance.EOCOALIGNGL(OJOMLALPNHM);
		DNBBEIKFFEO();
		BECGLGNGOJH();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void PCAHIFENIPE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LANGPACDPED();
	}

	private void PJDBLMHDNGH()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(31201u, PCAHIFENIPE);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MKKIEBOAPAL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close1");
		ENLFHBKPHGO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Record");
		PICPKHFMOAD = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mPro_Reward");
		AMJJCEFAFOJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollList_Item");
	}

	private void OJEECEJIDFF(MJHJCPICCOD OIAPNLFMIFI, uint IKFDAONOKLM)
	{
		List<uint> list = Singleton<DFPIPJGBAHF>.Instance.OMEAOJBJGMB(OJOMLALPNHM);
		GCHLLOOIEBA dataById = LKPKEOCIFAI.GBOKHMMOBBP.GetDataById(IKFDAONOKLM);
		uint num = Singleton<DFPIPJGBAHF>.Instance.FBEBLMLHFLK(OJOMLALPNHM).DHJGDEJOFCP;
		if (list.IndexOf(IKFDAONOKLM) > -1 || dataById.CCFNJIAIHMB > num)
		{
			NLMJDPDDGON.JLKLAKGIIAK(OIAPNLFMIFI.JPCDKDEOKMG, 0, BIOLIGKLMKG: false, NHFOLONOJIO: false, (ulong)OIAPNLFMIFI.BDAJNBJMNKM());
			return;
		}
		List<uint> list2 = new List<uint>();
		for (int i = 0; i < POEDINDGEEO.Count; i++)
		{
			if (LKPKEOCIFAI.GBOKHMMOBBP.GetDataById(POEDINDGEEO.get_Item(i)).CCFNJIAIHMB <= num && list.IndexOf(POEDINDGEEO.get_Item(i)) == -1)
			{
				list2.Add(POEDINDGEEO.get_Item(i));
			}
		}
		Singleton<DFPIPJGBAHF>.Instance.BIGHGICMNKM(list2, OJOMLALPNHM);
	}

	private void LANGPACDPED()
	{
		uint num = Singleton<DFPIPJGBAHF>.Instance.FBEBLMLHFLK(OJOMLALPNHM).DHJGDEJOFCP;
		float num2 = 0f;
		for (int i = 0; i < POEDINDGEEO.Count; i++)
		{
			GCHLLOOIEBA dataById = LKPKEOCIFAI.GBOKHMMOBBP.GetDataById(POEDINDGEEO.get_Item(i));
			if (dataById.CCFNJIAIHMB <= num)
			{
				num2 = EJLIKIGOILM.get_Item(i);
				continue;
			}
			if (i == 0)
			{
				num2 = (float)num * 1f / (float)dataById.CCFNJIAIHMB * EJLIKIGOILM.get_Item(i);
				break;
			}
			GCHLLOOIEBA dataById2 = LKPKEOCIFAI.GBOKHMMOBBP.GetDataById(POEDINDGEEO.get_Item(i - 1));
			uint num3 = num - dataById2.CCFNJIAIHMB;
			uint num4 = dataById.CCFNJIAIHMB - dataById2.CCFNJIAIHMB;
			float num5 = (float)num3 * 1f / (float)num4 * (EJLIKIGOILM.get_Item(i) - EJLIKIGOILM.get_Item(i - 1));
			num2 += num5;
			break;
		}
		PICPKHFMOAD.FillAmount = num2;
		for (int j = 0; j < IAFKBGKNJAH.Count; j++)
		{
			IAFKBGKNJAH.get_Item(j).LANGPACDPED();
		}
	}
}
