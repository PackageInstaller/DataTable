using UnityEngine;

namespace Azur.Gameplay.World.WorldInteract;

public class WorldRangeCheckTarget_VirtualPoint : WorldRangeCheckTargetWrapper
{
	private Vector3 m_Pos;

	private float m_BoundsSize;

	public WorldRangeCheckTarget_VirtualPoint(Vector3 pos)
	{
		m_Pos = pos;
	}

	public WorldRangeCheckTarget_VirtualPoint(Vector3 pos, float boundSize)
	{
		m_Pos = pos;
		m_BoundsSize = boundSize;
	}

	public Vector3 GetPosition()
	{
		return m_Pos;
	}

	public override bool GetTarget(out Transform target, out float boundsSize)
	{
		boundsSize = 0f;
		target = null;
		return true;
	}

	public override bool IsTargetVisible()
	{
		return true;
	}
}
