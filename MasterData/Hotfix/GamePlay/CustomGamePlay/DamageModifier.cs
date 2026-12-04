using System;
using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

[Serializable]
public struct DamageModifier : IResetable
{
	private GamePlayTagContainerCfg damageTags;

	public EGamePlayTagMatchType matchType;

	public EModifyType modifyType;

	public float modifyNum;

	public int applyType;

	public float ApplyPropertyModifier(World world, GamePlayTagContainerCfg damageTag, float value, int stack, int damageType = 0)
	{
		float result = value;
		if (applyType != 2 && applyType != damageType)
		{
			return result;
		}
		if (damageTag != null && !damageTag.HasTagByMatchType(world, damageTags, matchType))
		{
			return result;
		}
		if (modifyType == EModifyType.Add)
		{
			result = value + modifyNum * (float)stack;
		}
		else if (modifyType == EModifyType.Multiplication)
		{
			result = value * modifyNum * (float)stack;
		}
		return result;
	}

	public void SetDamageTags(World world, List<int> tags)
	{
		damageTags = CommonObjectPool.Instance().GetOneObject<GamePlayTagContainerCfg>();
		damageTags.Initialize(tags.Count);
		damageTags.AddTagListToContainer(world, tags);
	}

	public void Reset()
	{
		CommonObjectPool.Instance().RecycleToPool(ref damageTags);
		damageTags = null;
	}
}
