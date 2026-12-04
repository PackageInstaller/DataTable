using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public struct SkillCfg : IResetable
{
	public EGamePlayTagMatchType BlockTagMatchType = EGamePlayTagMatchType.HasAny;

	public int OppositionTagMatchType = 0;

	public GamePlayTagContainerCfg BlockTagContainer = null;

	public GamePlayTagContainerCfg OppositionTagContainer = null;

	public GamePlayTagContainerCfg PassiveGamePlayTagContainer = null;

	public SkillCfg()
	{
	}

	public void Init(World world, PassiveSkill info)
	{
		PassiveGamePlayTagContainer = CommonObjectPool.Instance().GetOneObject<GamePlayTagContainerCfg>();
		PassiveGamePlayTagContainer.Initialize(info.PassiveTag.Count);
		foreach (int item in info.PassiveTag)
		{
			PassiveGamePlayTagContainer.AddTag(world, item);
		}
		if (info.OppositionTagList.Count > 1)
		{
			OppositionTagContainer = CommonObjectPool.Instance().GetOneObject<GamePlayTagContainerCfg>();
			OppositionTagContainer.Initialize(info.OppositionTagList.Count - 1);
			for (int i = 0; i < info.OppositionTagList.Count; i++)
			{
				if (i == 0)
				{
					OppositionTagMatchType = info.OppositionTagList[i];
				}
				else
				{
					OppositionTagContainer.AddTag(world, info.OppositionTagList[i]);
				}
			}
		}
		if (info.BlockTagList.Count <= 1)
		{
			return;
		}
		BlockTagContainer = CommonObjectPool.Instance().GetOneObject<GamePlayTagContainerCfg>();
		BlockTagContainer.Initialize(info.BlockTagList.Count - 1);
		for (int j = 0; j < info.BlockTagList.Count; j++)
		{
			if (j == 0)
			{
				BlockTagMatchType = (EGamePlayTagMatchType)info.BlockTagList[j];
			}
			else
			{
				BlockTagContainer.AddTag(world, info.BlockTagList[j]);
			}
		}
	}

	public void Reset()
	{
		CommonObjectPool.Instance().RecycleToPool(ref PassiveGamePlayTagContainer);
		if (BlockTagContainer != null)
		{
			CommonObjectPool.Instance().RecycleToPool(ref BlockTagContainer);
		}
		if (OppositionTagContainer != null)
		{
			CommonObjectPool.Instance().RecycleToPool(ref OppositionTagContainer);
		}
	}
}
