using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.Logic;

public class LgChaseEnemyComponent : LogicBaseEntityComponent
{
	private LevelEntity _entity;

	private int _refreshChasingPointTimer;

	private Vector3Logic _lastLockingEntityPos;

	public override uint MaxStore => 50u;

	public Vector3Logic chaseStartPos { get; internal set; }

	public Vector3Logic chaseStartDir { get; internal set; }

	public LevelHeroEntity lockingEntity { get; private set; }

	public override void Awake(BaseEntity entity)
	{
		_entity = entity as LevelEntity;
		chaseStartPos = _entity.position;
		chaseStartDir = _entity.dir;
		_refreshChasingPointTimer = 15;
	}

	public void LockEntity(LevelHeroEntity entity)
	{
		lockingEntity = entity;
		_lastLockingEntityPos = lockingEntity.position + new Vector3Logic(0f, 0.1f, 0f);
	}

	public override void LogicOnUpdate()
	{
		if (lockingEntity == null)
		{
			return;
		}
		_refreshChasingPointTimer++;
		if (_refreshChasingPointTimer >= 15)
		{
			_refreshChasingPointTimer = 0;
			if (!(lockingEntity.position == _lastLockingEntityPos))
			{
				_lastLockingEntityPos = lockingEntity.position;
				_entity.StartNavigation(lockingEntity.position, _entity.chaseSpeed);
			}
		}
	}

	public void SetActive(bool value)
	{
		_entity?.navigator.SetActive(value);
	}

	public override void StopComponentBehav()
	{
		if (_entity.navigator.isNavigating)
		{
			_entity.StopNavigation();
		}
	}

	public override void OnRelease()
	{
		lockingEntity = null;
		chaseStartPos = default;
		chaseStartDir = default;
		_entity = null;
		_refreshChasingPointTimer = 0;
		_lastLockingEntityPos = default;
	}
}
