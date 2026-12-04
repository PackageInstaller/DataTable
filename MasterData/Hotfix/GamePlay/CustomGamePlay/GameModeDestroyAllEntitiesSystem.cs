using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class GameModeDestroyAllEntitiesSystem : ReactiveSystemBase<Game>
{
	protected World mWorld;

	protected sealed override void OnCreate()
	{
		IAllOfMatcher matcher = Matcher.AllOfTags(11);
		monitors += GetContext<Singleton>().GetGroup(matcher).OnAdded(Process);
	}

	private void Process(List<Entity> entities)
	{
		mWorld = GetWorld();
		if (mWorld.IsRunningDedicatedServer() || mWorld.IsRunningSimlateDedicatedServer())
		{
			ServerRealProcess();
		}
		else if (mWorld.IsRunningClient())
		{
			ClientRealProcess();
		}
	}

	protected virtual void ServerRealProcess()
	{
	}

	protected virtual void ClientRealProcess()
	{
	}

	public virtual void DestroySceneInteractEntity()
	{
		LevelUtils.DestroySceneInteractEntity(mWorld);
	}

	public virtual void DestroySceneDriftPlatformEntity()
	{
		LevelUtils.DestroySceneDriftPlatformEntity(mWorld);
	}

	public virtual void DestroySceneCompositeOrganEntity()
	{
		LevelUtils.DestroySceneCompositeOrganEntity(mWorld);
	}

	public virtual void DestroySceneDropItemEntity()
	{
		LevelUtils.DestroySceneDropItemEntity(mWorld);
	}

	public virtual void DestroySceneBDEntity_Client()
	{
	}

	public virtual void DestroySceneBDEntity_Server()
	{
	}

	public virtual void DestroySceneDynamicEntity()
	{
	}

	public virtual void DestroySceneSummonedEntity()
	{
	}

	public virtual void DestroySceneMonsterEntity()
	{
		LevelUtils.DestroySceneMonsterEntity(mWorld);
	}

	public virtual void DestroySceneAirBox()
	{
	}
}
