using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public abstract class BulletBaseMove : IClass
{
	public struct BulletMoveResult
	{
		public Vector3 toDir;

		public Vector3 toTarget;

		public Quaternion rotation;
	}

	protected IBulletMoveAgent m_bulletMoveAgent;

	protected IBulletMoveData m_bulletMoveData;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public float curDistance { get; protected set; }

	public virtual void OnReset()
	{
		m_bulletMoveAgent = null;
		curDistance = 0f;
		m_bulletMoveAgent = null;
		m_bulletMoveData = null;
	}

	public virtual void Init(IBulletMoveAgent bulletMove, IBulletMoveData bulletData)
	{
		m_bulletMoveAgent = bulletMove;
		m_bulletMoveData = bulletData;
	}

	public virtual void Update(float deltaTime)
	{
		Move(deltaTime, out var moveResult);
		Apply(moveResult);
	}

	public abstract void Move(float deltaTime, out BulletMoveResult moveResult);

	public virtual void Apply(BulletMoveResult moveResult)
	{
		curDistance += Vector3.Distance(m_bulletMoveData.curPos, moveResult.toTarget);
		m_bulletMoveAgent?.SetRotation(moveResult.rotation);
		m_bulletMoveAgent?.SetPosition(moveResult.toTarget);
		m_bulletMoveAgent?.SetCurDir(moveResult.toDir.normalized);
		m_bulletMoveAgent?.SetMoveDistance(curDistance);
	}
}
