using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.Logic;

public class LgEntityReturnToPostComponent : LogicBaseEntityComponent
{
	internal Vector3Logic chaseStartPos;

	internal Vector3Logic chaseStartDir;

	private LevelEntity _entity;

	public override uint MaxStore => 50u;

	public bool isRunning
	{
		get
		{
			if (_entity != null)
			{
				return _entity.navigator.isNavigating;
			}
			return false;
		}
	}

	public override void Awake(BaseEntity entity)
	{
		_entity = entity as LevelEntity;
	}

	public void Start(Vector3Logic targetPoint)
	{
		_entity.StartNavigation(targetPoint, _entity.chaseSpeed);
	}

	public override void LogicOnUpdate()
	{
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
		_entity = null;
	}
}
