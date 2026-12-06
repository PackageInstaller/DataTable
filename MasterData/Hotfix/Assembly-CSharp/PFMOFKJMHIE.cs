using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PFMOFKJMHIE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private readonly MBHFHFKPLFE JPCDKDEOKMG;

	private readonly List<DNKAAFONPEH> PBNPHDDDOHB = new List<DNKAAFONPEH>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private ScrollListChild KAJIADBBMCL;

	private RectTransform ABDALNLHEPI;

	public PFMOFKJMHIE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		JPCDKDEOKMG = BLBAOLKJKLI.CEGOMBCLFEM as MBHFHFKPLFE;
	}

	private void BLNADMDHGNK()
	{
		NFLKPGBCBDO();
		if (JPCDKDEOKMG == null || JPCDKDEOKMG.FLIDBOPDCLF == null)
		{
			RectTransform aBDALNLHEPI = ABDALNLHEPI;
			if ((object)aBDALNLHEPI != null)
			{
				aBDALNLHEPI.gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			return;
		}
		foreach (uint item in JPCDKDEOKMG.FLIDBOPDCLF)
		{
			MKGFCAGOKMA mKGFCAGOKMA = Singleton<MHJIIPMGNOD>.Instance.KPBMLNLBHOJ(item);
			NLMBNNKCAJH nLMBNNKCAJH = ((mKGFCAGOKMA == null) ? null : Singleton<MHJIIPMGNOD>.Instance.NMMGNCPCNAG(mKGFCAGOKMA.IMEGLDFKOOA));
			if (mKGFCAGOKMA != null && nLMBNNKCAJH != null)
			{
				Transform transform = KAJIADBBMCL?.JBJILGPFMHJ();
				if (!(transform == null))
				{
					DNKAAFONPEH dNKAAFONPEH = new DNKAAFONPEH(transform);
					dNKAAFONPEH.PKBKGFGNFBL(nLMBNNKCAJH, mKGFCAGOKMA);
					PBNPHDDDOHB.Add(dNKAAFONPEH);
				}
			}
		}
		ABDALNLHEPI?.gameObject.KJKHOEOBEPE(PBNPHDDDOHB.Count == 0);
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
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

	protected override void FALCDMCOLAO()
	{
		NFLKPGBCBDO();
		base.FALCDMCOLAO();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		GDAFPBPJKPG.HNHNMLLJGOI(PMFPKGHKKNI);
		MDOKDHOMPNJ.HNHNMLLJGOI(PMFPKGHKKNI);
		BLNADMDHGNK();
	}

	private void NFLKPGBCBDO()
	{
		foreach (DNKAAFONPEH item in PBNPHDDDOHB)
		{
			item.MHEEICBDOEE();
		}
		PBNPHDDDOHB.Clear();
		KAJIADBBMCL?.PNIJEOPHBEE();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		KAJIADBBMCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpList");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
	}
}
