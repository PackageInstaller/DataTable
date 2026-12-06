using System.Collections.Generic;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OLNOBAOGIJO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<JGAMJKMKLFI> EEBBHPKFCJL = new List<JGAMJKMKLFI>();

	private StcTableDataMap<PMOGLJBMKBB> EGDJOCBCDMH;

	private List<uint> OCIIFODMDKE = new List<uint>();

	private RepeatedField<uint> DBHMKBEKPIL = new RepeatedField<uint>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private ScrollListChild FAALMOIFKAC;

	private Text KBOMLNAKKAE;

	private void ACMGMJDGJHH(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = ACMGMJDGJHH;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = ACMGMJDGJHH;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		foreach (JGAMJKMKLFI item in EEBBHPKFCJL)
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		EEBBHPKFCJL.Clear();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = null;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		KBOMLNAKKAE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TitleText");
	}

	private int IIGLAMFGCPF(PMOGLJBMKBB ACCGGGPIHAM, PMOGLJBMKBB FMDHHEJLPML)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (double)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xBC*/;
	}

	private void IHPKMKNEODH()
	{
		List<PMOGLJBMKBB> list = new List<PMOGLJBMKBB>();
		for (int i = 0; i < OCIIFODMDKE.Count; i++)
		{
			uint num = OCIIFODMDKE.get_Item(i);
			PMOGLJBMKBB dataById = EGDJOCBCDMH.GetDataById(num);
			if (dataById != null && dataById.NLCEOGLCJCH == 0 && DBHMKBEKPIL.Contains(num))
			{
				list.Add(dataById);
			}
		}
		list.Sort(IIGLAMFGCPF);
		for (int j = 0; j < list.Count; j++)
		{
			PMOGLJBMKBB pMOGLJBMKBB = list.get_Item(j);
			Transform transform = ((FAALMOIFKAC.transform.childCount <= j) ? FAALMOIFKAC.GHHMGPGKEBD() : FAALMOIFKAC.transform.GetChild(j));
			JGAMJKMKLFI jGAMJKMKLFI = new JGAMJKMKLFI(transform);
			jGAMJKMKLFI.PKBKGFGNFBL(JPKBLHJDOAI.MEKONCAOKFG(pMOGLJBMKBB.OCFGMBHFMNC), JPKBLHJDOAI.MEKONCAOKFG(pMOGLJBMKBB.FKEEFAPCCMK));
			transform.KJKHOEOBEPE(JLDANEKNAAH: true);
			EEBBHPKFCJL.Add(jGAMJKMKLFI);
		}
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

	public OLNOBAOGIJO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		KBOMLNAKKAE.text = HOMJKCMHFCE.OEFJKLGKDEC(920007);
		IHPKMKNEODH();
		EAIELJDFLDI();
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

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}
}
