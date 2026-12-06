using System.Runtime.CompilerServices;
using UnityEngine;

namespace RootMotion.FinalIK;

public abstract class Grounder : MonoBehaviour
{
	public delegate void ODAAKMIIBFB();

	[Range(0f, 1f)]
	[Tooltip("The master weight. Use this to fade in/out the grounding effect.")]
	public float weight = 1f;

	[Tooltip("The Grounding solver. Not to confuse with IK solvers.")]
	public Grounding solver = new Grounding();

	public ODAAKMIIBFB OnPreGrounder;

	public ODAAKMIIBFB OnPostGrounder;

	[CompilerGenerated]
	private bool NCDLAPELBFD__BackingField;

	public bool JOHCLJKEGLP
	{
		[CompilerGenerated]
		get
		{
			return NCDLAPELBFD__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			NCDLAPELBFD__BackingField = value;
		}
	}

	protected abstract void IAJOOEPBCPK();

	protected void HAJCHPBDPMN(string DKMPBDOFJNA)
	{
		FBGGNGGLJNB.CMHFCBLMKEL(DKMPBDOFJNA, transform);
	}

	private Vector3 LPLJOPMIBFB(Grounding.NILMCKJFJDD BFDBKEPPBJN)
	{
		Vector3 tangent = BFDBKEPPBJN.PPJGFEAOAKE.position - solver.root.position;
		if (!solver.rotateSolver || solver.root.up == Vector3.up)
		{
			return new Vector3(tangent.x, 0f, tangent.z);
		}
		Vector3 normal = solver.root.up;
		Vector3.OrthoNormalize(ref normal, ref tangent);
		return tangent;
	}

	private Vector3 EFIPJHCGLLF(Grounding.NILMCKJFJDD BFDBKEPPBJN)
	{
		Vector3 vector = LPLJOPMIBFB(BFDBKEPPBJN);
		float num = (Vector3.Dot(solver.root.forward, vector.normalized) + 1f) * 0.5f;
		float magnitude = (BFDBKEPPBJN.PICDOLGCDAO - BFDBKEPPBJN.PPJGFEAOAKE.position).magnitude;
		return vector * magnitude * num;
	}

	protected abstract void NBIJGMAGKOP();

	protected Vector3 JLAAPDABMDI()
	{
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < solver.legs.Length; i++)
		{
			zero += EFIPJHCGLLF(solver.legs[i]);
		}
		return zero;
	}

	public abstract void NIEPBAHFJHB();
}
