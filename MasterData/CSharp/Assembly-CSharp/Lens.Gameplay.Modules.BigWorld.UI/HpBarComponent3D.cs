using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class HpBarComponent3D : Base3DBarComponent
{
	public Color enemyCol;

	public Color playerCol;

	public override void Init(IHeadInfoComponent parent)
	{
		base.Init(parent);
		AliveEntity entity = m_aliveEntity.GetEntity<AliveEntity>();
		entity.data.aliveProperty.RegisterSpHpChangeEvent(OnPropertyChange);
		ECampType campType = entity.data.campType;
		Color color = ((campType == ECampType.Player || campType == KiboDuelDefine.SelfCamp) ? playerCol : enemyCol);
		layer1.color = color;
		float fillAmount = entity.data.aliveProperty.hp / entity.data.aliveProperty.maxHp;
		layer1.fillAmount = fillAmount;
		layer2.fillAmount = fillAmount;
	}

	public override void Release()
	{
		(m_aliveEntity?.GetEntity<AliveEntity>())?.data?.aliveProperty.RemoveSpHpChangeEvent(OnPropertyChange);
		base.Release();
	}

	private void OnPropertyChange(EAliveSpHpChangeType arg1, int arg2)
	{
		if (arg1 == EAliveSpHpChangeType.MaxHpChange || arg1 == EAliveSpHpChangeType.HpChange)
		{
			AliveEntity entity = m_aliveEntity.GetEntity<AliveEntity>();
			OnValueChange(entity.data.aliveProperty.hp / entity.data.aliveProperty.maxHp);
		}
	}

	public override void OnReceiveOtherComponentEvent(EBattleHeadInfoEventType type)
	{
	}
}
