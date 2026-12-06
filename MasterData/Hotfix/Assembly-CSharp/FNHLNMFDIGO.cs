using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FNHLNMFDIGO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<uint> BMFDFFOKBLL = new List<uint>();

	private List<DIJOCJMFLIL> LMONCBPPNJA = new List<DIJOCJMFLIL>();

	private uint OEEGAOGFBAM;

	private Dictionary<uint, JJGBLJLHBGG> IPBGOIENJAL = new Dictionary<uint, JJGBLJLHBGG>();

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild JFAHKNOBLNL;

	private GFButton OMBLGEKENFA;

	private Button OEOODLHGMJK;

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
		base.HEIOIBOCHLK();
		BMFDFFOKBLL.Clear();
		foreach (DIJOCJMFLIL item in LMONCBPPNJA)
		{
			item.MHEEICBDOEE();
		}
		LMONCBPPNJA.Clear();
		LKPKEOCIFAI.CGELICDEEND.ForcePreLoadAll();
		LKPKEOCIFAI.CILKOPPBDIP.ForcePreLoadAll();
		for (int i = 0; i < LKPKEOCIFAI.CGELICDEEND.Count; i++)
		{
			BMFDFFOKBLL.Add(LKPKEOCIFAI.CGELICDEEND[i].BJHIGAPDGBP);
		}
		BMFDFFOKBLL = BMFDFFOKBLL.OrderByDescending((uint o) => o).ToList();
		for (int num = 0; num < BMFDFFOKBLL.Count; num++)
		{
			DIJOCJMFLIL dIJOCJMFLIL = new DIJOCJMFLIL(JFAHKNOBLNL.GHHMGPGKEBD());
			dIJOCJMFLIL.PKBKGFGNFBL(BMFDFFOKBLL.get_Item(num), num, KKNLBJGNNBB);
			LMONCBPPNJA.Add(dIJOCJMFLIL);
		}
		if (BMFDFFOKBLL.Count > 0)
		{
			KKNLBJGNNBB(0);
		}
	}

	private void KKNLBJGNNBB(int JFDBEBMJNEE)
	{
		for (int i = 0; i < LMONCBPPNJA.Count; i++)
		{
			LMONCBPPNJA.get_Item(i).OHAIOICGFAL(i == JFDBEBMJNEE);
		}
		OEEGAOGFBAM = BMFDFFOKBLL.get_Item(JFDBEBMJNEE);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = FNPEFJKOMKG;
		MHCKECCEIAH.DCCGIKDBLPO(OEOODLHGMJK).onClick = AKLMJGJJLOL;
	}

	private void FNPEFJKOMKG(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIGuildBattleGMDialog, KOOODOBOGBA.OFPKOLFGBEM.Watermark);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	public FNHLNMFDIGO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		JFAHKNOBLNL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Item");
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Back");
		OEOODLHGMJK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_AddBuff");
	}

	private void AKLMJGJJLOL(GameObject PJIBLJBPEAO)
	{
		if (OEEGAOGFBAM == 0)
		{
			Debug.LogError("请先选择一个赛季！");
			return;
		}
		if (!IPBGOIENJAL.TryGetValue(OEEGAOGFBAM, out var value))
		{
			value = new JJGBLJLHBGG
			{
				NEHAAJCANMG = OEEGAOGFBAM
			};
			IPBGOIENJAL.set_Item(OEEGAOGFBAM, value);
		}
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildBattleGMChooseBuffDialog, value, 0u, KOOODOBOGBA.OFPKOLFGBEM.Watermark);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}
}
