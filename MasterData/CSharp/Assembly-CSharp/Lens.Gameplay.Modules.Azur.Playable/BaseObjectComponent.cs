using System;
using Azur.Gameplay.Units;

namespace Lens.Gameplay.Modules.Azur.Playable;

public class BaseObjectComponent : AzurUnitComponent
{
	private readonly Action<PlayableObject> m_OnEntityCreatedHandler;

	private readonly Action<PlayableObject, int> m_OnEntityDestroyHandler;

	private readonly Action<PlayableObject> m_OnEnemyGroupCreatedHandler;

	private readonly Action<PlayableObject, PlayableObject.EnemyGroupStatus> m_OnEnemyGroupStatusChangeHandler;

	private readonly Action<EnemyGroupUnit> m_OnEnemyGroupAllEnemyCreatedHandler;

	public PlayableObject BelongObject => m_Target as PlayableObject;

	public BaseObjectComponent()
	{
		m_OnEntityCreatedHandler = OnEntityCreated;
		m_OnEntityDestroyHandler = OnEntityDestroy;
		m_OnEnemyGroupCreatedHandler = OnEnemyGroupCreated;
		m_OnEnemyGroupStatusChangeHandler = OnEnemyGroupStatusChange;
		m_OnEnemyGroupAllEnemyCreatedHandler = OnEnemyGroupAllEnemyCreated;
	}

	protected override void OnCreate()
	{
		BelongObject.OnEntityCreated += m_OnEntityCreatedHandler;
		BelongObject.OnEntityDestroy += m_OnEntityDestroyHandler;
		BelongObject.OnEnemyGroupCreated += m_OnEnemyGroupCreatedHandler;
		BelongObject.OnEnemyGroupStatusChange += m_OnEnemyGroupStatusChangeHandler;
	}

	protected override void OnDispose()
	{
		BelongObject.OnEntityCreated -= m_OnEntityCreatedHandler;
		BelongObject.OnEntityDestroy -= m_OnEntityDestroyHandler;
		BelongObject.OnEnemyGroupCreated -= m_OnEnemyGroupCreatedHandler;
		BelongObject.OnEnemyGroupStatusChange -= m_OnEnemyGroupStatusChangeHandler;
	}

	protected override void OnUpdate(float deltaTime)
	{
	}

	protected override void OnWorldUpdate(float deltaTime)
	{
	}

	protected virtual void OnEntityCreated(PlayableObject playableObject)
	{
	}

	protected virtual void OnEntityDestroy(PlayableObject playableObject, int entityId)
	{
	}

	protected void OnEnemyGroupCreated(PlayableObject playableObject)
	{
		playableObject.enemyGroup.EventOnAllEnemyCreated.Add(m_OnEnemyGroupAllEnemyCreatedHandler);
	}

	protected virtual void OnEnemyGroupAllEnemyCreated(EnemyGroupUnit enemyGroupUnit)
	{
	}

	protected virtual void OnEnemyGroupStatusChange(PlayableObject playableObject, PlayableObject.EnemyGroupStatus status)
	{
	}
}
