using System;
using System.Collections.Generic;
using CSnap.Core;
using cfg.common;

namespace CustomGamePlay;

[Serializable]
public struct PropertyModifier
{
	public EPropertyEnum propertyEnum;

	public EModifyType modifyType;

	public float modifyNum;

	public bool bIsOpenGamePlayTag;

	public EGamePlayTagMatchType matchModel;

	public List<int> targetGamePlayTags;

	public void SetModifyNum(float newValue)
	{
		modifyNum = newValue;
	}

	public float ApplyPropertyModifier(World world, EPropertyEnum property, float value, int stack, GamePlayTagContainerCfg targetTagContainer = null, uint carrierEntityId = 0u, GamePlayTagContainerCfg buffTag = null)
	{
		float result = value;
		if (propertyEnum != property)
		{
			return result;
		}
		bool flag = false;
		bool flag2 = false;
		if (!bIsOpenGamePlayTag)
		{
			flag = true;
		}
		else
		{
			if (targetTagContainer == null)
			{
				targetTagContainer = CommonObjectPool.Instance().GetOneObject<GamePlayTagContainerCfg>();
				flag2 = true;
			}
			if (targetTagContainer.HasTagByMatchType(world, targetGamePlayTags, matchModel))
			{
				flag = true;
			}
		}
		if (flag)
		{
			float modifyPropertyBuffNumByTag = GamePlayStaticUtils.GetModifyPropertyBuffNumByTag(world, carrierEntityId, buffTag, modifyNum);
			if (modifyType == EModifyType.Add)
			{
				result = value + modifyPropertyBuffNumByTag * (float)stack;
			}
			else if (modifyType == EModifyType.Multiplication)
			{
				result = value * modifyPropertyBuffNumByTag * (float)stack;
			}
		}
		if (flag2)
		{
			CommonObjectPool.Instance().RecycleToPool(ref targetTagContainer);
		}
		return result;
	}
}
