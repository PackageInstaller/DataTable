using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BBGNBIOLJED : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class GECNKMNMJOO
	{
		public int index;

		public BBGNBIOLJED _003C_003E4__this;

		public GECNKMNMJOO()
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

		internal void GGOGHFBFAML(int code)
		{
			if (code == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
			{
				Singleton<BGOLELMCJCK>.Instance.POCHODNCIHH.RemoveAt(index);
				_003C_003E4__this.ENNENDDLIMN();
			}
		}
	}

	private List<BKLCCOKKKEH> DIMGFIBILEO = new List<BKLCCOKKKEH>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private RectTransform INDJIGPILHB;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform FJEAONFIMDO;

	private RectTransform BMNCCMPLDIK;

	private RectTransform OFDBDCLIBJJ;

	private Animator OJKFPJOMLLA;

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void ENGADFKMDHK()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIGuildJoinRecordDialog);
	}

	private void ENNENDDLIMN()
	{
		bool flag = Singleton<BGOLELMCJCK>.Instance.POCHODNCIHH.Count > 0;
		FJEAONFIMDO.gameObject.SetActive(!flag);
		BMNCCMPLDIK.gameObject.SetActive(flag);
		for (int i = 0; i < DIMGFIBILEO.Count; i++)
		{
			DIMGFIBILEO.get_Item(i).AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int j = 0; j < Singleton<BGOLELMCJCK>.Instance.POCHODNCIHH.Count; j++)
		{
			BKLCCOKKKEH bKLCCOKKKEH;
			if (DIMGFIBILEO.Count <= j)
			{
				bKLCCOKKKEH = new BKLCCOKKKEH(FAALMOIFKAC.GHHMGPGKEBD());
				DIMGFIBILEO.Add(bKLCCOKKKEH);
			}
			else
			{
				bKLCCOKKKEH = DIMGFIBILEO.get_Item(j);
			}
			bKLCCOKKKEH.AGHHMENBCAK(IDJOLHPECMD: true);
			bKLCCOKKKEH.NPPCEMJMHEE(KHAHGBBOBCE);
			bKLCCOKKKEH.PKBKGFGNFBL(j, Singleton<BGOLELMCJCK>.Instance.POCHODNCIHH[j]);
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		FJEAONFIMDO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mText_None");
		BMNCCMPLDIK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpInfo");
		OFDBDCLIBJJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpTips");
		OJKFPJOMLLA = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnima_Root");
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		ENNENDDLIMN();
	}

	private void ELNDJNFKFON(GameObject PJIBLJBPEAO)
	{
		ENGADFKMDHK();
	}

	private void KHAHGBBOBCE(int JFDBEBMJNEE)
	{
		GECNKMNMJOO CS_0024_003C_003E8__locals5 = new GECNKMNMJOO();
		CS_0024_003C_003E8__locals5.index = JFDBEBMJNEE;
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		Singleton<BGOLELMCJCK>.Instance.BLNLCBEPIEL(Singleton<BGOLELMCJCK>.Instance.POCHODNCIHH[CS_0024_003C_003E8__locals5.index].JKGLMHDDPKA, (int code) =>
		{
			if (code == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
			{
				Singleton<BGOLELMCJCK>.Instance.POCHODNCIHH.RemoveAt(CS_0024_003C_003E8__locals5.index);
				CS_0024_003C_003E8__locals5._003C_003E4__this.ENNENDDLIMN();
			}
		});
	}

	public BBGNBIOLJED(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		for (int i = 0; i < DIMGFIBILEO.Count; i++)
		{
			DIMGFIBILEO.get_Item(i).LKOLLIOIEBI();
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = ELNDJNFKFON;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = ELNDJNFKFON;
	}
}
