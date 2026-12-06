using UnityEngine;

namespace RootMotion.FinalIK;

public abstract class Poser : SolverManager
{
	public Transform poseRoot;

	[Range(0f, 1f)]
	public float weight = 1f;

	[Range(0f, 1f)]
	public float localRotationWeight = 1f;

	[Range(0f, 1f)]
	public float localPositionWeight;

	private bool JOHCLJKEGLP;

	protected abstract void DFKMFAHCEEL();

	protected abstract void MNDDLLLELFL();

	protected override void KGADBPEOJDC()
	{
		if (JOHCLJKEGLP)
		{
			KHOLNMILCLH();
		}
	}

	protected abstract void KHOLNMILCLH();

	public abstract void FNLPLBONOIB();

	public void BEBEIAODLPF()
	{
		DFKMFAHCEEL();
	}

	protected override void MDOINGLALGO()
	{
		if (!JOHCLJKEGLP)
		{
			MNDDLLLELFL();
			JOHCLJKEGLP = true;
		}
	}

	protected override void PEDJIJHHONO()
	{
		if (!JOHCLJKEGLP)
		{
			MDOINGLALGO();
		}
		if (JOHCLJKEGLP)
		{
			DFKMFAHCEEL();
		}
	}
}
