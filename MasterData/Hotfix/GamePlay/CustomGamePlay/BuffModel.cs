using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public struct BuffModel : IResetable
{
	public int BuffId = 0;

	public int priority = 0;

	public int MaxStack = 0;

	public bool bIsPermanent = false;

	public float TickTime = 0f;

	public float StackDuration = 0f;

	public int BuffRemoveProxy = 0;

	public int BuffAddProxy = 0;

	public int LogicID = 0;

	private GamePlayTagContainerCfg BuffTagContainer = null;

	public Buff buffCfg = null;

	public BuffModel()
	{
	}

	public void SetGamePlayTagContainer(World world, List<int> tags)
	{
		BuffTagContainer = CommonObjectPool.Instance().GetOneObject<GamePlayTagContainerCfg>();
		BuffTagContainer.Initialize(tags.Count);
		BuffTagContainer.AddTagListToContainer(world, tags);
	}

	public GamePlayTagContainerCfg GetGamePlayTagContainer()
	{
		return BuffTagContainer;
	}

	public void Reset()
	{
		if (BuffTagContainer != null)
		{
			CommonObjectPool.Instance().RecycleToPool(ref BuffTagContainer);
		}
	}
}
