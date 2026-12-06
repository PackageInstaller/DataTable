using System.Runtime.CompilerServices;
using RootMotion.FinalIK;
using UnityEngine;

public class IIGFJDJCDBM : JFJBHMNCMHP
{
	private MultiAimIK PHJMNKLGECI;

	private IKSolverHeuristic[] OHBBJKFIGIA;

	[CompilerGenerated]
	private readonly bool JFOHPFFGCEE__BackingField;

	public override bool DOPNDNCHIAB
	{
		get
		{
			return PHJMNKLGECI.enabled;
		}
		set
		{
			PHJMNKLGECI.enabled = value;
		}
	}

	public override Transform KKGEHCPMFDC
	{
		get
		{
			if (AFFJPPPMDLD && OHBBJKFIGIA != null && OHBBJKFIGIA.Length != 0)
			{
				return OHBBJKFIGIA[0].target;
			}
			return null;
		}
		set
		{
			if (AFFJPPPMDLD)
			{
				IKSolverHeuristic[] oHBBJKFIGIA = OHBBJKFIGIA;
				for (int i = 0; i < oHBBJKFIGIA.Length; i++)
				{
					oHBBJKFIGIA[i].target = value;
				}
			}
		}
	}

	public override float KEGGDENOAGC
	{
		get
		{
			if (AFFJPPPMDLD && OHBBJKFIGIA != null && OHBBJKFIGIA.Length != 0)
			{
				return OHBBJKFIGIA[0].IKPositionWeight;
			}
			return 0f;
		}
		set
		{
			if (AFFJPPPMDLD)
			{
				IKSolverHeuristic[] oHBBJKFIGIA = OHBBJKFIGIA;
				for (int i = 0; i < oHBBJKFIGIA.Length; i++)
				{
					oHBBJKFIGIA[i].IKPositionWeight = value;
				}
			}
		}
	}

	public override bool AFFJPPPMDLD
	{
		[CompilerGenerated]
		get
		{
			return JFOHPFFGCEE__BackingField;
		}
	}

	public override float AFPJDOKPJKH()
	{
		if (AFFJPPPMDLD && OHBBJKFIGIA.Length != 0)
		{
			IK[] iKComponents = PHJMNKLGECI.IKComponents;
			for (int i = 0; i < iKComponents.Length; i++)
			{
				if (iKComponents[i] is GFAimIK gFAimIK)
				{
					return GLOHNDDICHG.OEOEOIIONHD(Vector3.forward, gFAimIK.initialDirection);
				}
			}
		}
		return base.AFPJDOKPJKH();
	}

	public IIGFJDJCDBM(MultiAimIK BAMLINHBGOC)
	{
		PHJMNKLGECI = BAMLINHBGOC;
		OHBBJKFIGIA = new IKSolverHeuristic[PHJMNKLGECI.IKComponents.Length];
		JFOHPFFGCEE__BackingField = true;
		for (int i = 0; i < PHJMNKLGECI.IKComponents.Length; i++)
		{
			if (PHJMNKLGECI.IKComponents[i].DHGJKKAFHDN() is IKSolverHeuristic iKSolverHeuristic)
			{
				OHBBJKFIGIA[i] = iKSolverHeuristic;
			}
			else
			{
				JFOHPFFGCEE__BackingField = false;
			}
		}
	}

	public override void JMGMLGCOFKL(Vector3 OLFDNCCMMIL)
	{
		IK[] iKComponents = PHJMNKLGECI.IKComponents;
		for (int i = 0; i < iKComponents.Length; i++)
		{
			if (iKComponents[i] is GFAimIK gFAimIK)
			{
				gFAimIK.initialDirection = OLFDNCCMMIL;
			}
		}
	}

	public override void AAOMNENONNM()
	{
		if (AFFJPPPMDLD)
		{
			IK[] iKComponents = PHJMNKLGECI.IKComponents;
			for (int i = 0; i < iKComponents.Length; i++)
			{
				iKComponents[i].AAOMNENONNM();
			}
		}
	}
}
