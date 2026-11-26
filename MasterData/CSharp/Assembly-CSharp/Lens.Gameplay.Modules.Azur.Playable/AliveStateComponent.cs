using System;

namespace Lens.Gameplay.Modules.Azur.Playable;

public class AliveStateComponent : BaseObjectComponent
{
	public event Action EventStateChanged;

	protected override void OnCreate()
	{
		base.OnCreate();
		if (BelongObject.IsEnemyGroup())
		{
			BelongObject.OnEnemyGroupStatusChange -= OnEnemyGroupStatusChange;
			BelongObject.OnEnemyGroupStatusChange += OnEnemyGroupStatusChange;
		}
	}

	protected override void OnDispose()
	{
		if (BelongObject.IsEnemyGroup())
		{
			BelongObject.OnEnemyGroupStatusChange -= OnEnemyGroupStatusChange;
		}
		EventStateChanged = null;
		base.OnDispose();
	}

	public void Create()
	{
		BelongObject.CreateEntity();
	}

	public bool IsEntityCreated()
	{
		if (BelongObject.IsEnemyGroup())
		{
			if (BelongObject.enemyGroup != null)
			{
				return BelongObject.enemyGroupStatus != PlayableObject.EnemyGroupStatus.AllEnemyRemoved;
			}
			return false;
		}
		if (BelongObject.entity != null)
		{
			return BelongObject.entity.IsValid();
		}
		return false;
	}

	public void Remove()
	{
		BelongObject.DestroyEntity();
	}

	public bool IsRemoved()
	{
		if (BelongObject.IsEnemyGroup())
		{
			return BelongObject.enemyGroupStatus == PlayableObject.EnemyGroupStatus.AllEnemyRemoved;
		}
		if (BelongObject.entity == null || !BelongObject.entity.IsValid())
		{
			return true;
		}
		return false;
	}

	private new void OnEnemyGroupStatusChange(PlayableObject _, PlayableObject.EnemyGroupStatus status)
	{
		if (EventStateChanged != null)
		{
			EventStateChanged();
		}
	}

	protected override void OnEntityCreated(PlayableObject playableObject)
	{
		base.OnEntityCreated(playableObject);
		EventStateChanged?.Invoke();
	}
}
