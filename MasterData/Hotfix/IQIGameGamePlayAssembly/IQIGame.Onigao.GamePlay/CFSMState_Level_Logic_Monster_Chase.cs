using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class CFSMState_Level_Logic_Monster_Chase : CFSMState<LevelEntity, CFSMLevel_Logic_MonsterData>
{
	private LgChaseEnemyComponent _chaseCom;

	private float _activeChaseDelay;

	public override void OnInit()
	{
	}

	public override void OnEnter(int prevStateId)
	{
		entity.RemoveComponent<LgEntityPatrolComponent>();
		_chaseCom = entity.AddComponent<LgChaseEnemyComponent>();
		data.isOutOfPost = true;
		data.chaseStartPos = entity.position;
		entity.region.NotifyMonsterChasing(entity, data.lockingEntity, isChasing: true);
	}

	public override void OnUpdate(float deltaTime)
	{
		_activeChaseDelay += deltaTime;
		if (_activeChaseDelay >= 1f)
		{
			_chaseCom.LockEntity(data.lockingEntity);
			_activeChaseDelay = 0f;
		}
	}

	public override void OnExit()
	{
		LevelHeroEntity lockingEntity = data.lockingEntity;
		_activeChaseDelay = 0f;
		_chaseCom = null;
		entity.RemoveComponent<LgChaseEnemyComponent>();
		entity.region.NotifyMonsterChasing(entity, lockingEntity, isChasing: false);
	}

	public override void OnReset()
	{
		base.OnReset();
		_chaseCom = null;
		_activeChaseDelay = 0f;
	}
}
