using System.Runtime.CompilerServices;
using RootMotion.FinalIK;
using UnityEngine;

public class NOAMDGLJPDP : JFJBHMNCMHP
{
	private IK AFOPKENFLGE;

	private IKSolverHeuristic KMHDDMMIADK;

	[CompilerGenerated]
	private readonly bool JFOHPFFGCEE__BackingField;

	public override bool DOPNDNCHIAB
	{
		get
		{
			return AFOPKENFLGE?.enabled ?? false;
		}
		set
		{
			if (AFOPKENFLGE != null)
			{
				AFOPKENFLGE.enabled = value;
			}
		}
	}

	public override Transform KKGEHCPMFDC
	{
		get
		{
			if (KMHDDMMIADK != null)
			{
				return KMHDDMMIADK.target;
			}
			return null;
		}
		set
		{
			if (KMHDDMMIADK != null)
			{
				KMHDDMMIADK.target = value;
			}
		}
	}

	public override float KEGGDENOAGC
	{
		get
		{
			if (KMHDDMMIADK != null)
			{
				return KMHDDMMIADK.IKPositionWeight;
			}
			return 0f;
		}
		set
		{
			if (KMHDDMMIADK != null)
			{
				KMHDDMMIADK.IKPositionWeight = value;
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
		if (AFOPKENFLGE is GFAimIK gFAimIK)
		{
			return GLOHNDDICHG.OEOEOIIONHD(Vector3.forward, gFAimIK.initialDirection);
		}
		return base.AFPJDOKPJKH();
	}

	public NOAMDGLJPDP(IK PLCPKFDFEGJ)
	{
		AFOPKENFLGE = PLCPKFDFEGJ;
		KMHDDMMIADK = AFOPKENFLGE.DHGJKKAFHDN() as IKSolverHeuristic;
		JFOHPFFGCEE__BackingField = KMHDDMMIADK != null;
	}

	public override void AAOMNENONNM()
	{
		if (AFOPKENFLGE != null)
		{
			AFOPKENFLGE.AAOMNENONNM();
		}
	}

	public override void JMGMLGCOFKL(Vector3 OLFDNCCMMIL)
	{
		if (AFOPKENFLGE is GFAimIK gFAimIK)
		{
			gFAimIK.initialDirection = OLFDNCCMMIL;
		}
	}
}
