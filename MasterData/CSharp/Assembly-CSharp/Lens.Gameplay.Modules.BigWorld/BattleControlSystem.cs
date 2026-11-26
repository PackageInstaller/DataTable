using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

namespace Lens.Gameplay.Modules.BigWorld;

public class BattleControlSystem : ISystem, IClass, ITransmit
{
	private EntityHandle m_playerEntity;

	private bool isInBattle;

	public string className { get; set; } = "BattleControlSystem";

	public bool isUpdateFrameAble { get; } = true;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public async UniTask Initialize(EntityHandle entity)
	{
		m_playerEntity = entity;
	}

	void IClass.OnReset()
	{
	}

	void ITransmit.OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.CreateHero:
			if (EntityManager.GetEntity(((GenericIntTransmitArgs)(object)args).value)?.entity is AliveEntity aliveEntity2)
			{
				aliveEntity2.state.SetBool(aliveEntity2.state.globalData.InBattle, isInBattle);
				aliveEntity2.data.animator.SetBool(AnimParamHash.InBattle, isInBattle);
			}
			break;
		case ETransmitType.FightStart:
			isInBattle = true;
			{
				foreach (EntityHandle childEntity in m_playerEntity.GetEntity<PlayerEntity>().data.childEntities)
				{
					if (childEntity.entity != null)
					{
						childEntity.entity.state.SetBool(childEntity.entity.state.globalData.InBattle, isInBattle);
						childEntity.entity.data.animator.SetBool(AnimParamHash.InBattle, isInBattle);
					}
				}
				break;
			}
		case ETransmitType.FightExit:
			isInBattle = false;
			foreach (EntityHandle childEntity2 in m_playerEntity.GetEntity<PlayerEntity>().data.childEntities)
			{
				if (childEntity2.entity != null)
				{
					childEntity2.entity.state.SetBool(childEntity2.entity.state.globalData.InBattle, isInBattle);
					childEntity2.entity.data.animator.SetBool(AnimParamHash.InBattle, isInBattle);
				}
			}
			LockUtility.ClearTmpCache();
			break;
		case ETransmitType.CreateControllable:
			if (EntityManager.GetEntity(((GenericIntTransmitArgs)(object)args).value)?.entity is AliveEntity aliveEntity)
			{
				aliveEntity.state.SetBool(aliveEntity.state.globalData.InBattle, isInBattle);
				aliveEntity.data.animator.SetBool(AnimParamHash.InBattle, isInBattle);
			}
			break;
		}
	}
}
