using System.Collections.Generic;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KOCNPCCLDCH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<NMGHCJPONFO> NDHPFFMNCPB = new List<NMGHCJPONFO>();

	private StcTableDataMap<PMOGLJBMKBB> EGDJOCBCDMH;

	private List<uint> OCIIFODMDKE = new List<uint>();

	private RepeatedField<uint> DBHMKBEKPIL = new RepeatedField<uint>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private ScrollListChild FAALMOIFKAC;

	private Text KBOMLNAKKAE;

	private int IIGLAMFGCPF(PMOGLJBMKBB ACCGGGPIHAM, PMOGLJBMKBB FMDHHEJLPML)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (double)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xBC*/;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		foreach (NMGHCJPONFO item in NDHPFFMNCPB)
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = null;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		if (MMCIMBBDCPD.CEGOMBCLFEM is object[] array)
		{
			EGDJOCBCDMH = array[0] as StcTableDataMap<PMOGLJBMKBB>;
			OCIIFODMDKE = array[1] as List<uint>;
			DBHMKBEKPIL = array[2] as RepeatedField<uint>;
		}
	}

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = ACMGMJDGJHH;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = ACMGMJDGJHH;
	}

	private void AHBFABGMGKP()
	{
		List<PMOGLJBMKBB> list = new List<PMOGLJBMKBB>();
		List<PMOGLJBMKBB> list2 = new List<PMOGLJBMKBB>();
		for (int i = 0; i < OCIIFODMDKE.Count; i++)
		{
			uint num = OCIIFODMDKE.get_Item(i);
			PMOGLJBMKBB dataById = EGDJOCBCDMH.GetDataById(num);
			if (dataById != null && dataById.NLCEOGLCJCH == 1)
			{
				if (!DBHMKBEKPIL.Contains(num))
				{
					list2.Add(dataById);
				}
				else
				{
					list.Add(dataById);
				}
			}
		}
		list.Sort(IIGLAMFGCPF);
		list2.Sort(IIGLAMFGCPF);
		for (int j = 0; j < list.Count; j++)
		{
			PMOGLJBMKBB pMOGLJBMKBB = list.get_Item(j);
			Transform iIHMKDNGOAA = ((FAALMOIFKAC.transform.childCount <= j) ? FAALMOIFKAC.GHHMGPGKEBD() : FAALMOIFKAC.transform.GetChild(j));
			NMGHCJPONFO nMGHCJPONFO = new NMGHCJPONFO(iIHMKDNGOAA);
			nMGHCJPONFO.PKBKGFGNFBL(JPKBLHJDOAI.MEKONCAOKFG(pMOGLJBMKBB.KBAMPPCDABH), JPKBLHJDOAI.MEKONCAOKFG(pMOGLJBMKBB.FJAGNMDBGLK));
			nMGHCJPONFO.AGHHMENBCAK(IDJOLHPECMD: true);
			nMGHCJPONFO.PIMGKIHIJBA(KCJNNBOGDOA: false);
			NDHPFFMNCPB.Add(nMGHCJPONFO);
		}
		for (int k = 0; k < list2.Count; k++)
		{
			PMOGLJBMKBB pMOGLJBMKBB2 = list2.get_Item(k);
			Transform iIHMKDNGOAA2 = ((FAALMOIFKAC.transform.childCount <= k) ? FAALMOIFKAC.GHHMGPGKEBD() : FAALMOIFKAC.transform.GetChild(k));
			NMGHCJPONFO nMGHCJPONFO2 = new NMGHCJPONFO(iIHMKDNGOAA2);
			nMGHCJPONFO2.PKBKGFGNFBL(JPKBLHJDOAI.MEKONCAOKFG(pMOGLJBMKBB2.KBAMPPCDABH), JPKBLHJDOAI.MEKONCAOKFG(pMOGLJBMKBB2.FJAGNMDBGLK));
			nMGHCJPONFO2.AGHHMENBCAK(IDJOLHPECMD: true);
			nMGHCJPONFO2.PIMGKIHIJBA(KCJNNBOGDOA: true);
			NDHPFFMNCPB.Add(nMGHCJPONFO2);
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void ACMGMJDGJHH(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		KBOMLNAKKAE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TitleText");
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		KBOMLNAKKAE.text = HOMJKCMHFCE.OEFJKLGKDEC(920008);
		AHBFABGMGKP();
		EAIELJDFLDI();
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

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	public KOCNPCCLDCH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}
}
