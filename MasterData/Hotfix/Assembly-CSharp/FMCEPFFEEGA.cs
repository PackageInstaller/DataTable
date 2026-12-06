using System.Collections.Generic;
using UnityEngine;

public class FMCEPFFEEGA : MDCOPBEKDBP
{
	private uint IAKBKOCGKEE;

	private LIAFBIKIECM FEANDGJECFK;

	private int MFEIPLNIPLK;

	public FMCEPFFEEGA(IList<int> OIPNMIIEPGM)
		: base(OIPNMIIEPGM)
	{
		IAKBKOCGKEE = ((FCBPBFMBPGL != null && FCBPBFMBPGL.Count > 0) ? ((uint)FCBPBFMBPGL.get_Item(0)) : 0u);
		FEANDGJECFK = ((FCBPBFMBPGL != null && FCBPBFMBPGL.Count > 1) ? ((LIAFBIKIECM)FCBPBFMBPGL.get_Item(1)) : LIAFBIKIECM.Less);
		MFEIPLNIPLK = ((FCBPBFMBPGL != null && FCBPBFMBPGL.Count > 2) ? FCBPBFMBPGL.get_Item(2) : 0);
	}

	public override bool DMJLOACCBPO(NOIBENINIII DKCCIKDMMLJ)
	{
		if (FCBPBFMBPGL == null || FCBPBFMBPGL.Count < 3)
		{
			Debug.LogError("BuffStackCompareCondition 参数不足，需要 [buffId, ETriggerCompareType, 目标层数]，必定返回不通过！");
			return false;
		}
		int iMBDBDFDNLH = DKCCIKDMMLJ.NPNJFEFMCEN?.OMBEDLLEOMM(IAKBKOCGKEE)?.PLOJGEPEHHL ?? 0;
		return KFFFOLPGEBE(iMBDBDFDNLH, MFEIPLNIPLK);
	}

	private bool KFFFOLPGEBE(int IMBDBDFDNLH, int IEELGIJIDAL)
	{
		return FEANDGJECFK switch
		{
			LIAFBIKIECM.Less => IMBDBDFDNLH < IEELGIJIDAL, 
			LIAFBIKIECM.LessEqual => IMBDBDFDNLH <= IEELGIJIDAL, 
			LIAFBIKIECM.Equal => IMBDBDFDNLH == IEELGIJIDAL, 
			LIAFBIKIECM.Greater => IMBDBDFDNLH > IEELGIJIDAL, 
			LIAFBIKIECM.GreaterEqual => IMBDBDFDNLH >= IEELGIJIDAL, 
			LIAFBIKIECM.NotEqual => IMBDBDFDNLH != IEELGIJIDAL, 
			_ => false, 
		};
	}
}
