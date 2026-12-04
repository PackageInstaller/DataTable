using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public abstract class AoeBehaviorBase : IResetable
{
	public uint OwnerEntityId;

	public World? OwnerWorld;

	public abstract void AnalysisParam(Entity aoeEntity, ref AoeModel aoeModel, AoeSpawnParameter aoeSpawnParameter, List<int> paramA, List<int> paramB, List<int> paramC, List<int> paramD);

	public abstract void OnReset();

	public virtual void OnInit(Entity aoeEntity, ref AoeModel aoeModel)
	{
	}

	public void Init(Entity aoeEntity, ref AoeModel aoeModel, World world)
	{
		if (aoeEntity != null)
		{
			OwnerWorld = world;
			OwnerEntityId = aoeEntity.ID;
			OnInit(aoeEntity, ref aoeModel);
		}
	}

	public virtual void Reset()
	{
		OnReset();
	}
}
