using UnityEngine;

namespace Azur.Gameplay.GeometricPathFramework;

public abstract class BasePathSegment
{
	protected Vector3 m_StartPosition;

	protected Vector3 m_StartForward;

	protected Vector3 m_EndPosition;

	protected Vector3 m_EndForward;

	protected float m_Length;

	protected float m_StartPathCoverage;

	protected float m_EndPathCoverage;

	public Vector3 startPosition => m_StartPosition;

	public Vector3 startForward => m_StartForward;

	public Vector3 endPosition => m_EndPosition;

	public Vector3 endForward => m_EndForward;

	public float length => m_Length;

	public float startPathCoverage => m_StartPathCoverage;

	public float endPathCoverage => m_EndPathCoverage;

	protected BasePathSegment(Vector3 startPosition, Vector3 startForward, Vector3 endPosition, Vector3 endForward, float startCoverage)
	{
		m_StartPosition = startPosition;
		m_StartForward = startForward;
		m_EndPosition = endPosition;
		m_EndForward = endForward;
		m_StartPathCoverage = startCoverage;
	}

	public abstract void Setup();

	public virtual void UpdateSegmentCoverage(ref float startCoverage)
	{
		m_StartPathCoverage = startCoverage;
		m_EndPathCoverage = startCoverage + m_Length;
		startCoverage = m_EndPathCoverage;
	}

	public abstract void ComputePositionAndRotation(float pathCoverage, out Vector3 position, out Vector3 direction);
}
