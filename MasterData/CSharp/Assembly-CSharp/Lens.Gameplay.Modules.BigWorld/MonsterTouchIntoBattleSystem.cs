using Cysharp.Threading.Tasks;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class MonsterTouchIntoBattleSystem : ISystem, IClass, ITransmit, IDead
{
	private EntityHandle m_monsterEntity;

	private CircleRangeChecker m_touchRangeChecker;

	private Vector3 m_colliderCenter;

	public string className { get; set; } = "MonsterTouchIntoBattleSystem";

	public bool isUpdateFrameAble { get; } = true;

	public uint objIndex { get; set; }

	public int version { get; set; }

	async UniTask ISystem.Initialize(EntityHandle entity)
	{
		m_monsterEntity = entity;
		InitRangeChecker();
	}

	void ITransmit.OnTransmit(ETransmitType type, ITransmitArgs args)
	{
	}

	void IClass.OnReset()
	{
		RecycleRangeChecker();
		m_colliderCenter = Vector3.zero;
	}

	void IDead.OnDead()
	{
	}

	private void InitRangeChecker()
	{
		m_touchRangeChecker = ClassManager.Get<CircleRangeChecker>();
		float colliderRadius = m_monsterEntity.GetEntity<MonsterEntity>().GetColliderRadius();
		colliderRadius = ((!(colliderRadius < 0f)) ? (0.5f + colliderRadius * 1.8f) : 4.2f);
		m_touchRangeChecker.Init(colliderRadius);
		m_colliderCenter = m_monsterEntity.GetEntity<MonsterEntity>().GetColliderCenter();
	}

	private void RecycleRangeChecker()
	{
		if (m_touchRangeChecker != null)
		{
			ClassManager.Free(m_touchRangeChecker);
			m_touchRangeChecker = null;
		}
	}
}
