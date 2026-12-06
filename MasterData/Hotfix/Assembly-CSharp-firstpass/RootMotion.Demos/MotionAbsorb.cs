using System;
using RootMotion.FinalIK;
using UnityEngine;

namespace RootMotion.Demos;

public class MotionAbsorb : OffsetModifier
{
	[Serializable]
	public enum Mode
	{
		Position,
		PositionOffset
	}

	[Serializable]
	public class Absorber
	{
		[Tooltip("The type of effector (hand, foot, shoulder...) - this is just an enum")]
		public FullBodyBipedEffector effector;

		[Tooltip("How much should motion be absorbed on this effector")]
		public float weight = 1f;

		private Vector3 position;

		private Quaternion rotation = Quaternion.identity;

		private IKEffector e;

		public void GMMNFLLAJFI(IKSolverFullBodyBiped NJJAAKBPFPF, Mode GDOKHMHOCKH)
		{
			e = NJJAAKBPFPF.MFLOGMKLINF(effector);
			switch (GDOKHMHOCKH)
			{
			case Mode.Position:
				e.position = e.bone.position;
				e.rotation = e.bone.rotation;
				break;
			case Mode.PositionOffset:
				position = e.bone.position;
				rotation = e.bone.rotation;
				break;
			}
		}

		public void LDDAGPILMGO(float IEPEBCKJHKF)
		{
			e.bone.rotation = Quaternion.Slerp(e.bone.rotation, rotation, IEPEBCKJHKF * weight);
		}

		public void IKFEKJOELCN(float IEPEBCKJHKF)
		{
			e.positionOffset += (position - e.bone.position) * IEPEBCKJHKF * weight;
		}

		public void EFOEEABPMKL(float IEPEBCKJHKF)
		{
			e.positionWeight = IEPEBCKJHKF * weight;
			e.rotationWeight = IEPEBCKJHKF * weight;
		}
	}

	[Tooltip("Use either effector position, position weight, rotation, rotationWeight or positionOffset and rotating the bone directly.")]
	public Mode mode;

	[Tooltip("Array containing the absorbers")]
	public Absorber[] absorbers;

	[Tooltip("Weight falloff curve (how fast will the effect reduce after impact)")]
	public AnimationCurve falloff;

	[Tooltip("How fast will the impact fade away. (if 1, effect lasts for 1 second)")]
	public float falloffSpeed = 1f;

	private float IGGJIGCDGHA;

	private float IEPEBCKJHKF;

	private Mode JAHPFEGELBK;

	protected override void Start()
	{
		base.Start();
		IKSolverFullBodyBiped solver = ik.solver;
		solver.OnPostUpdate = (IKSolver.BAOKIKPBPCC)Delegate.Combine(solver.OnPostUpdate, new IKSolver.BAOKIKPBPCC(GGIIMLOLOEH));
		JAHPFEGELBK = mode;
	}

	private void GGIIMLOLOEH()
	{
		if (!(IGGJIGCDGHA <= 0f) && mode != Mode.Position)
		{
			for (int i = 0; i < absorbers.Length; i++)
			{
				absorbers[i].LDDAGPILMGO(IEPEBCKJHKF * weight);
			}
		}
	}

	protected override void KHGICOIJGPG()
	{
		if (IGGJIGCDGHA <= 0f)
		{
			return;
		}
		mode = JAHPFEGELBK;
		IGGJIGCDGHA -= Time.deltaTime * falloffSpeed;
		IEPEBCKJHKF = falloff.Evaluate(IGGJIGCDGHA);
		if (mode == Mode.Position)
		{
			for (int i = 0; i < absorbers.Length; i++)
			{
				absorbers[i].EFOEEABPMKL(IEPEBCKJHKF * weight);
			}
		}
		else
		{
			for (int j = 0; j < absorbers.Length; j++)
			{
				absorbers[j].IKFEKJOELCN(IEPEBCKJHKF * weight);
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (ik != null)
		{
			IKSolverFullBodyBiped solver = ik.solver;
			solver.OnPostUpdate = (IKSolver.BAOKIKPBPCC)Delegate.Remove(solver.OnPostUpdate, new IKSolver.BAOKIKPBPCC(GGIIMLOLOEH));
		}
	}

	private void OnCollisionEnter(Collision EPCMFJADIGC)
	{
		if (!(IGGJIGCDGHA > 0f))
		{
			IGGJIGCDGHA = 1f;
			for (int i = 0; i < absorbers.Length; i++)
			{
				absorbers[i].GMMNFLLAJFI(ik.solver, mode);
			}
		}
	}
}
