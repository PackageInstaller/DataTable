using System.Collections.Generic;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Logic;

public abstract class LgLevelDelayActionBase : IReusableClass
{
	protected LevelPlayer _player;

	protected int _execFrame;

	protected List<LevelEntity> _entities = new List<LevelEntity>();

	public abstract uint MaxStore { get; }

	public List<LevelEntity> entities => _entities;

	public LevelPlayer player => _player;

	public bool isExpired { get; private set; }

	public Level level => ((_entities.Count > 0) ? _entities.get_Item(0).region : _player.region).level;

	protected void Init(LevelPlayer player, List<LevelEntity> entities, int delayFrame)
	{
		_player = player;
		_entities.Clear();
		if (entities != null)
		{
			_entities.AddRange(entities);
		}
		_execFrame = level.levelFrame + delayFrame;
	}

	public abstract void OnExecute();

	public void LogicOnUpdate()
	{
		if (!isExpired && level.levelFrame >= _execFrame)
		{
			OnExecute();
			isExpired = true;
		}
	}

	public virtual void OnReset()
	{
		_player = null;
		_execFrame = 0;
		isExpired = false;
		_entities.Clear();
	}
}
