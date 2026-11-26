using Cysharp.Threading.Tasks;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiBoBossMultipleHpSystem : ISystem, IClass, ITransmit
{
	private KiBoBossData m_monsterData;

	private EntityHandle m_monsterEntity;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string className { get; set; } = "KiBoBossMultipleHpSystem";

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
		m_monsterData = m_monsterEntity.entity.data as KiBoBossData;
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.EntityExitBattle:
			OnMaxHpChange(0);
			break;
		case ETransmitType.MonsterHpChange:
			OnMaxHpChange(m_monsterData.aliveProperty.hpIndex + 1);
			break;
		}
	}
}
