using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CPEANGDIOIJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class KMBOGDLLDLA
	{
		public LDLDDKKCPLH PKHLELKHHIC;

		public KMBOGDLLDLA(LDLDDKKCPLH AEMNBFLDPLA)
		{
			PKHLELKHHIC = AEMNBFLDPLA;
		}
	}

	private LDLDDKKCPLH AEMNBFLDPLA;

	private KHLHEMECDPM LIBJHDKCLGM;

	private OOEDOMCFFAM AOFNJNOGPNC;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button DFKHKPJCBEP;

	private Image JLAOPHIJGLJ;

	private ScrollListChild DFHJOEODLNM;

	private ScrollListChild ADKJHBBECLN;

	public CPEANGDIOIJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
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

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void FAGHHFMMNLH()
	{
		if (MMCIMBBDCPD.CEGOMBCLFEM is KMBOGDLLDLA kMBOGDLLDLA)
		{
			AEMNBFLDPLA = kMBOGDLLDLA.PKHLELKHHIC;
			LIBJHDKCLGM = AEMNBFLDPLA.NDNLKANMBJF();
		}
		CABFAEFNFJI();
		EAIELJDFLDI();
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(AEMNBFLDPLA.HNBNOGKEIIL.get_Item(0).IMJMMNPMIEH);
		if (oIJFLKHENML != null)
		{
			AOFNJNOGPNC = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(oIJFLKHENML.FJOHFBDLKDH[0]);
			JLAOPHIJGLJ.sprite = APCFNMEIDEM.KDGEMOJPHDK(AOFNJNOGPNC.CLPIBAHMDDP);
		}
		CNIIGPCEEBF();
		HADILIIBPBK();
		Singleton<ELCLECKEIGP>.Instance.BGNHOHOCPIN(AOFNJNOGPNC.IHCHOJFOAAJ);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void CNIIGPCEEBF()
	{
		for (int i = 0; i < DFHJOEODLNM.transform.childCount; i++)
		{
			Object.Destroy(DFHJOEODLNM.transform.GetChild(i).gameObject);
		}
		if (LIBJHDKCLGM == null || LIBJHDKCLGM.LHEEHFCFMMJ.Count <= 0)
		{
			return;
		}
		foreach (uint item in LIBJHDKCLGM.LHEEHFCFMMJ)
		{
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(item);
			if (dataById != null)
			{
				new MJHJCPICCOD(DFHJOEODLNM.GHHMGPGKEBD()).AGBIEHDPONB(dataById, 0, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
			}
		}
	}

	private void EAIELJDFLDI()
	{
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		ButtonEventTriggerListener.GMBACJEEACH(DFKHKPJCBEP).onClick = PMFPKGHKKNI;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		DFKHKPJCBEP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BgClose");
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
		DFHJOEODLNM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSlc_Item");
		ADKJHBBECLN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSlc_Feature");
	}

	private void HADILIIBPBK()
	{
		for (int i = 0; i < ADKJHBBECLN.transform.childCount; i++)
		{
			Object.Destroy(ADKJHBBECLN.transform.GetChild(i).gameObject);
		}
		if (AOFNJNOGPNC == null || AOFNJNOGPNC.DAKIMHLPEDM.Count <= 0)
		{
			return;
		}
		foreach (uint item in AOFNJNOGPNC.DAKIMHLPEDM)
		{
			if (item != 13 || Singleton<KDNAIFILDIH>.Instance.EOACMDIDFFB(AOFNJNOGPNC))
			{
				AECEAOHBKOK dataById = LKPKEOCIFAI.CFEMGNJMNNH.GetDataById(item);
				if (dataById != null)
				{
					new KPKJNAMHJDO(ADKJHBBECLN.GHHMGPGKEBD()).PKBKGFGNFBL(dataById, AOFNJNOGPNC.IHCHOJFOAAJ);
				}
			}
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}
}
