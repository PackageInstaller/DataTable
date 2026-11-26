using Cysharp.Threading.Tasks;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class MonsterMultipleHpSystem : ISystem, IClass, ITransmit
{
	private MonsterData m_monsterData;

	private EntityHandle m_monsterEntity;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string className { get; set; } = "MonsterControlSystem";

	public bool isUpdateFrameAble { get; } = true;

	public void OnReset()
	{
	}

	private void OnMaxHpChange(int hpIndex)
	{
		m_monsterData.OnHpIndexChange(hpIndex);
	}

	public async UniTask Initialize(EntityHandle entity)
	{
		m_monsterEntity = entity;
		m_monsterData = m_monsterEntity.entity.data as MonsterData;
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		if (type == ETransmitType.MonsterHpChange)
		{
			OnMaxHpChange(m_monsterData.aliveProperty.hpIndex + 1);
		}
	}
}
