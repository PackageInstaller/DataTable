using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.Logic;

public class LgFollowHeroComponent : LogicBaseEntityComponent
{
	private LevelEntity _entity;

	private LevelHeroEntity _hero;

	private Vector3Logic _lastHeroPos;

	public override uint MaxStore => 5u;

	public override void Awake(BaseEntity entity)
	{
		_entity = (LevelEntity)entity;
	}

	public void SetHero(LevelHeroEntity heroEntity)
	{
		_hero = heroEntity;
		_hero.player.entityFollowingMe = _entity;
	}

	public override void LogicOnUpdate()
	{
		if (_hero == null)
		{
			return;
		}
		Vector3Logic vector3Logic = _hero.position + -_hero.dir * 100f;
		if ((_lastHeroPos - vector3Logic).sqrMagnitude > 10f)
		{
			_lastHeroPos = vector3Logic;
			if (TryGetFollowTarget(vector3Logic, out var followTarget))
			{
				_entity.StartNavigation(followTarget, _hero.moveSpeed);
			}
		}
		Vector3Logic dirUnnormalized = vector3Logic - _entity.position;
		dirUnnormalized.y = 0f;
		_entity.dirUnnormalized = dirUnnormalized;
	}

	public override void StopComponentBehav()
	{
		if (_entity.navigator.isNavigating)
		{
			_entity.StopNavigation();
		}
	}

	private bool TryGetFollowTarget(Vector3Logic idealTarget, out Vector3Logic followTarget)
	{
		if (_entity.region.terrain.TryMove(idealTarget, idealTarget, out followTarget))
		{
			return true;
		}
		Vector3Logic position = _hero.position;
		Vector3Logic vector3Logic = idealTarget - position;
		for (int num = 4; num >= 0; num--)
		{
			Vector3Logic endPos = position + vector3Logic * ((float)num / 4f);
			if (_entity.region.terrain.TryMove(position, endPos, out followTarget))
			{
				return true;
			}
		}
		followTarget = default;
		return false;
	}

	public override void OnRelease()
	{
		if (_hero != null)
		{
			_hero.player.entityFollowingMe = null;
			_hero = null;
		}
		_entity = null;
		_lastHeroPos = default;
	}
}
