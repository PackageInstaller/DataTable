using System;
using CommonFrameWork;
using GF.DarKov;
using UnityEngine;

public class KKDCJFOJAPG : DzDebugLabelBar.OOGBGMADLFJ
{
	private PKGOIHEOFKL NNLIDNIINKL;

	public override float JPFCAKCGEDP()
	{
		return 20f;
	}

	public override string MMPOONHEJOP()
	{
		NOIBENINIII nOIBENINIII = PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL;
		if (nOIBENINIII == null)
		{
			return string.Empty;
		}
		NNLIDNIINKL.NIJCKENBIHJ();
		BKMDJICAOOE bKMDJICAOOE = DMAIBPDOCDD.PFHNHIIOKBJ?.ODCBCLAGCEA<BKMDJICAOOE>();
		if (bKMDJICAOOE != null)
		{
			NNLIDNIINKL.JJHMFADOJDJ("Map", bKMDJICAOOE.ILBMFDOIADL);
			NNLIDNIINKL.JJHMFADOJDJ("Difficulty", bKMDJICAOOE.BJHDNLKHMDJ);
		}
		NNLIDNIINKL.JJHMFADOJDJ("UID", Singleton<AccountNetCmdHandler>.Instance.GetUID());
		Vector3 vector = nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI;
		NNLIDNIINKL.JJHMFADOJDJ("Pos", $"({vector.x:F1}, {vector.y:F1}, {vector.z:F1})");
		NNLIDNIINKL.JJHMFADOJDJ(DateTime.Now.ToString("g"));
		return NNLIDNIINKL.CKJJKFLLPIE();
	}

	public KKDCJFOJAPG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = ((object[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
		/*Error near IL_0003: Unknown opcode: 0xCF*/;
	}

	public override bool NFPCBJLKFBL()
	{
		DebugDarKovUIConfig debugDarKovUIConfig = GEFOHDNPMNG.CNHHMFDDDEK<DebugDarKovUIConfig>();
		if (((object)debugDarKovUIConfig != null && !debugDarKovUIConfig.ShowInGameDebugInfo) || PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL == null)
		{
			return false;
		}
		return DMAIBPDOCDD.PFHNHIIOKBJ?.ODCBCLAGCEA<BKMDJICAOOE>() != null;
	}
}
