using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BLHONFCJKMJ : EHKDLBMHLFP
{
	private uint JDELLKJPCJH;

	private long DFENLGALDEA;

	private List<OOFOEEAPFJM> JHDGFPINPLC = new List<OOFOEEAPFJM>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform MKHIDAGGAKH;

	private Button NMLEDDFACCG;

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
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

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void GPHNFJHIPEF(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void FFOIIHJFIBC()
	{
		for (int num = JHDGFPINPLC.Count - 1; num >= 0; num--)
		{
			JHDGFPINPLC.get_Item(num).MHEEICBDOEE();
		}
		JHDGFPINPLC.Clear();
	}

	private void OALMCODOAAD(GameObject PJIBLJBPEAO)
	{
		if (!Singleton<LPLPFHDNJHM>.Instance.FGGHDEDMANB(JDELLKJPCJH) || CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		Singleton<LPLPFHDNJHM>.Instance.OGNOGMLDIFO(JDELLKJPCJH, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == -1000001)
			{
				OKCIDFPCPOB();
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			}
		});
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		FFOIIHJFIBC();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		OKCIDFPCPOB();
		OJEBPCEDGBL();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		MKHIDAGGAKH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAction");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReceive");
	}

	public BLHONFCJKMJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			JPMAEMHFPPK jPMAEMHFPPK = (JPMAEMHFPPK)BLBAOLKJKLI.CEGOMBCLFEM;
			JDELLKJPCJH = jPMAEMHFPPK.HADLJHNHFNC;
			DFENLGALDEA = jPMAEMHFPPK.ONICPOLHFEP;
		}
	}

	private void OKCIDFPCPOB()
	{
		MKHIDAGGAKH.EJIOKCJNFOL(Singleton<LPLPFHDNJHM>.Instance.FGGHDEDMANB(JDELLKJPCJH));
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.FDEJKKOCCLC.GetDataById(JDELLKJPCJH).BJHIGAPDGBP;
		if (JHDGFPINPLC == null)
		{
			JHDGFPINPLC = new List<OOFOEEAPFJM>();
		}
		for (int i = JHDGFPINPLC.Count; i < repeatedField.Count; i++)
		{
			JHDGFPINPLC.Add(null);
		}
		for (int j = 0; j < repeatedField.Count; j++)
		{
			if (JHDGFPINPLC.get_Item(j) == null)
			{
				OOFOEEAPFJM oOFOEEAPFJM = new OOFOEEAPFJM(FAALMOIFKAC.GHHMGPGKEBD(), OKCIDFPCPOB);
				oOFOEEAPFJM.PKBKGFGNFBL(repeatedField[j], JDELLKJPCJH);
				JHDGFPINPLC.set_Item(j, oOFOEEAPFJM);
			}
			else
			{
				JHDGFPINPLC.get_Item(j).PKBKGFGNFBL(repeatedField[j], JDELLKJPCJH);
			}
		}
	}

	[CompilerGenerated]
	private void ENCPBPCLAHN(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			OKCIDFPCPOB();
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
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

	protected override long DMOHGDOLALP()
	{
		return DFENLGALDEA;
	}

	private void OJEBPCEDGBL()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = GPHNFJHIPEF;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = GPHNFJHIPEF;
		MHCKECCEIAH.DCCGIKDBLPO(NMLEDDFACCG).onClick = OALMCODOAAD;
	}
}
