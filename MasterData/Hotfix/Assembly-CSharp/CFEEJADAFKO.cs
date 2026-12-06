using RootMotion.FinalIK;
using UnityEngine;

public class CFEEJADAFKO : JFJBHMNCMHP
{
	private LookAtIK FFMMEKGIPMB;

	private IKSolverLookAt BIIBCPEAIBB;

	private Transform NPJKLBCCGFL;

	private bool AAFMDLHMOGA;

	private IKSolverLookAt.LookAtBone[] CKJFMKCMAGH;

	public override bool DOPNDNCHIAB
	{
		get
		{
			return FFMMEKGIPMB?.enabled ?? false;
		}
		set
		{
			if (FFMMEKGIPMB != null)
			{
				FFMMEKGIPMB.enabled = value;
			}
		}
	}

	public override Transform KKGEHCPMFDC
	{
		get
		{
			if (BIIBCPEAIBB != null)
			{
				return BIIBCPEAIBB.target;
			}
			return null;
		}
		set
		{
			if (BIIBCPEAIBB != null)
			{
				BIIBCPEAIBB.target = value;
			}
		}
	}

	public override float KEGGDENOAGC
	{
		get
		{
			if (BIIBCPEAIBB != null)
			{
				return BIIBCPEAIBB.IKPositionWeight;
			}
			return 0f;
		}
		set
		{
			if (BIIBCPEAIBB != null)
			{
				BIIBCPEAIBB.IKPositionWeight = value;
			}
		}
	}

	public override bool AFFJPPPMDLD => AAFMDLHMOGA;

	public float OPCHOCAOOAM
	{
		get
		{
			return FFMMEKGIPMB?.solver?.bodyWeight ?? 0f;
		}
		set
		{
			if (!(FFMMEKGIPMB == null) && FFMMEKGIPMB.solver != null)
			{
				FFMMEKGIPMB.solver.bodyWeight = value;
			}
		}
	}

	public float AKLGJKJBBEI
	{
		get
		{
			return FFMMEKGIPMB?.solver?.headWeight ?? 0f;
		}
		set
		{
			if (!(FFMMEKGIPMB == null) && FFMMEKGIPMB.solver != null)
			{
				FFMMEKGIPMB.solver.headWeight = value;
			}
		}
	}

	public float NBJLPEIMGCH
	{
		get
		{
			return FFMMEKGIPMB?.solver?.eyesWeight ?? 0f;
		}
		set
		{
			if (!(FFMMEKGIPMB == null) && FFMMEKGIPMB.solver != null)
			{
				FFMMEKGIPMB.solver.eyesWeight = value;
			}
		}
	}

	public CFEEJADAFKO(Transform FPGEFLMBLHH)
	{
		FFMMEKGIPMB = FPGEFLMBLHH.gameObject.GetComponent<LookAtIK>();
		NPJKLBCCGFL = FPGEFLMBLHH;
		DOPNDNCHIAB = false;
		if (FFMMEKGIPMB.DHGJKKAFHDN() is IKSolverLookAt bIIBCPEAIBB)
		{
			BIIBCPEAIBB = bIIBCPEAIBB;
		}
		AAFMDLHMOGA = BIIBCPEAIBB != null;
	}

	public override void AAOMNENONNM()
	{
		if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public override void JMGMLGCOFKL(Vector3 OLFDNCCMMIL)
	{
		if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void FMGJDAKGKMA(Transform[] FFLKJFAHJBO)
	{
		if (BIIBCPEAIBB != null)
		{
			if (CKJFMKCMAGH == null)
			{
				CKJFMKCMAGH = BIIBCPEAIBB.spine;
			}
			BIIBCPEAIBB.spine = new IKSolverLookAt.LookAtBone[FFLKJFAHJBO.Length];
			for (int i = 0; i < FFLKJFAHJBO.Length; i++)
			{
				BIIBCPEAIBB.spine[i] = new IKSolverLookAt.LookAtBone(FFLKJFAHJBO[i]);
			}
			BIIBCPEAIBB.DIJEBFFMCGA(NPJKLBCCGFL);
		}
	}

	public void KMGDJCFOKME()
	{
		if (BIIBCPEAIBB != null && CKJFMKCMAGH != null)
		{
			BIIBCPEAIBB.spine = CKJFMKCMAGH;
			CKJFMKCMAGH = null;
		}
	}
}
