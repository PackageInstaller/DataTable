using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.EEP;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.CommonAction;

public abstract class EEPCommonActionBase : BaseCommonAction
{
	private ECommonActionFailMode m_FailMode;

	public void SetEntityGroup(EEPCommonActionDataBase data, int entityGroupIndex)
	{
		if (data != null)
		{
			int entityGroupIndexWithDataAndParentIndex = GetEntityGroupIndexWithDataAndParentIndex(data, entityGroupIndex);
			SetEntityGroupIndexWithSafeIndex(entityGroupIndexWithDataAndParentIndex);
		}
	}

	public void SetLimitedIndicesInGroup(EEPCommonActionDataBase data, int entityGroupIndex, List<int> inLimitedIndicesInGroup, int wholeGroupSize, int wholeGroupRandomSeed)
	{
		if (data != null)
		{
			if (data is IEEPCommonActionDataSubGroupable { overrideIndexConstraint: not false } iEEPCommonActionDataSubGroupable)
			{
				TryOverrideIndexConstraintWithData(inLimitedIndicesInGroup, iEEPCommonActionDataSubGroupable, entityGroupIndex);
			}
			else
			{
				InheritInputLimitedIndicesInGroup(inLimitedIndicesInGroup, wholeGroupSize, wholeGroupRandomSeed);
			}
		}
	}

	public void TryOverrideIndexConstraintWithData(List<int> inLimitedIndicesInGroup, IEEPCommonActionDataSubGroupable subGroupableActionData, int entityGroupIndex)
	{
		EEPIndexSourceData indexSourceData = subGroupableActionData.indexSourceData;
		switch (indexSourceData.indexConstraintType)
		{
		case EEEPIndexSourceType.EntityGroup:
		{
			if (GetBlackBoardValue<IEEPFindEntity>("EEP_FindEntity", out var value2) && value2 != null)
			{
				List<int> entityList2 = GetEntityList(indexSourceData, subGroupableActionData, entityGroupIndex, value2);
				if (entityList2 != null)
				{
					InitLimitedIndicesInGroupByTotalNum(entityList2.Count);
					AzurCollectionPool<List<int>, int>.Release(entityList2);
				}
			}
			break;
		}
		case EEEPIndexSourceType.FixedNumber:
			InitLimitedIndicesInGroupByTotalNum(indexSourceData.count);
			break;
		case EEEPIndexSourceType.SingleIndex:
			InitLimitedIndicesInGroupBySingleIndex((int)indexSourceData.index);
			break;
		case EEEPIndexSourceType.Inverse:
		{
			if (GetBlackBoardValue<IEEPFindEntity>("EEP_FindEntity", out var value) && value != null)
			{
				List<int> entityList = GetEntityList(indexSourceData, subGroupableActionData, entityGroupIndex, value);
				if (entityList != null)
				{
					InitLimitedIndicesInGroupByInverse(inLimitedIndicesInGroup, indexSourceData, entityList);
					AzurCollectionPool<List<int>, int>.Release(entityList);
				}
			}
			break;
		}
		case EEEPIndexSourceType.NoConstraint:
			break;
		}
	}

	private List<int> GetEntityList(EEPIndexSourceData indexSourceData, IEEPCommonActionDataSubGroupable subGroupableActionData, int entityGroupIndex, IEEPFindEntity findEntity)
	{
		WorldConst.EEEPEntityGroup enemyGroup = (indexSourceData.useSpecifiedEntityGroup ? indexSourceData.entityGroup : ((WorldConst.EEEPEntityGroup)GetEntityGroupIndexWithDataAndParentIndex(subGroupableActionData, entityGroupIndex)));
		List<int> entityIDList = AzurCollectionPool<List<int>, int>.Get();
		if (!findEntity.GetEntity(enemyGroup, ref entityIDList) || entityIDList.Count == 0)
		{
			AzurCollectionPool<List<int>, int>.Release(entityIDList);
			return null;
		}
		return entityIDList;
	}

	private void InitLimitedIndicesInGroupByInverse(List<int> inLimitedIndicesInGroup, EEPIndexSourceData indexSourceData, List<int> entityList1)
	{
		if (!(this is IEEPCommonActionSubGroupable iEEPCommonActionSubGroupable))
		{
			return;
		}
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		for (int i = 0; i < entityList1.Count; i++)
		{
			if (!inLimitedIndicesInGroup.Contains(i))
			{
				list.Add(i);
			}
		}
		iEEPCommonActionSubGroupable.limitedIndicesInGroup = list;
		iEEPCommonActionSubGroupable.wholeGroupSize = list.Count;
		iEEPCommonActionSubGroupable.wholeGroupRandomSeed = Mathf.Abs(new System.Random().Next());
	}

	private void InitLimitedIndicesInGroupByTotalNum(int totalNum)
	{
		if (this is IEEPCommonActionSubGroupable iEEPCommonActionSubGroupable)
		{
			iEEPCommonActionSubGroupable.limitedIndicesInGroup = AzurCollectionPool<List<int>, int>.Get();
			InitIndicesByTotalNum(totalNum, iEEPCommonActionSubGroupable.limitedIndicesInGroup);
			iEEPCommonActionSubGroupable.wholeGroupSize = totalNum;
			iEEPCommonActionSubGroupable.wholeGroupRandomSeed = Mathf.Abs(new System.Random().Next());
		}
	}

	private void InitLimitedIndicesInGroupBySingleIndex(int index)
	{
		if (this is IEEPCommonActionSubGroupable iEEPCommonActionSubGroupable)
		{
			iEEPCommonActionSubGroupable.limitedIndicesInGroup = AzurCollectionPool<List<int>, int>.Get();
			iEEPCommonActionSubGroupable.limitedIndicesInGroup.Add(index);
			iEEPCommonActionSubGroupable.wholeGroupSize = 1;
			iEEPCommonActionSubGroupable.wholeGroupRandomSeed = Mathf.Abs(new System.Random().Next());
		}
	}

	private void InheritInputLimitedIndicesInGroup(List<int> inLimitedIndicesInGroup, int wholeGroupSize, int wholeGroupRandomSeed)
	{
		if (this is IEEPCommonActionSubGroupable iEEPCommonActionSubGroupable)
		{
			if (inLimitedIndicesInGroup != null)
			{
				iEEPCommonActionSubGroupable.limitedIndicesInGroup = AzurCollectionPool<List<int>, int>.Get();
				iEEPCommonActionSubGroupable.limitedIndicesInGroup.AddRange(inLimitedIndicesInGroup);
			}
			iEEPCommonActionSubGroupable.wholeGroupSize = wholeGroupSize;
			iEEPCommonActionSubGroupable.wholeGroupRandomSeed = wholeGroupRandomSeed;
		}
	}

	private int GetEntityGroupIndexWithDataAndParentIndex(EEPCommonActionDataBase data, int entityGroupIndex)
	{
		if (data is IEEPCommonActionDataEntityGroupable { useNonDefaultEntityGroup: not false } iEEPCommonActionDataEntityGroupable)
		{
			return (int)iEEPCommonActionDataEntityGroupable.specifiedEntityGroup;
		}
		return GetSafeEntityGroupIndex(entityGroupIndex);
	}

	private int GetEntityGroupIndexWithDataAndParentIndex(IEEPCommonActionDataSubGroupable data, int entityGroupIndex)
	{
		if (data is IEEPCommonActionDataEntityGroupable { useNonDefaultEntityGroup: not false } iEEPCommonActionDataEntityGroupable)
		{
			return (int)iEEPCommonActionDataEntityGroupable.specifiedEntityGroup;
		}
		return GetSafeEntityGroupIndex(entityGroupIndex);
	}

	private void SetEntityGroupIndexWithSafeIndex(int safeIndex)
	{
		if (this is IEEPCommonActionEntityGroupable iEEPCommonActionEntityGroupable)
		{
			iEEPCommonActionEntityGroupable.entityGroupIndex = safeIndex;
		}
	}

	public static void InitIndicesByTotalNum(int totalNum, List<int> indexList)
	{
		for (int i = 0; i < totalNum; i++)
		{
			indexList.Add(i);
		}
	}

	public static int GetSafeEntityGroupIndex(int entityGroupIndex)
	{
		if (entityGroupIndex >= 0)
		{
			return entityGroupIndex;
		}
		return 0;
	}

	protected uint GetEEPUnitID()
	{
		if (GetBlackBoardValue<uint>("EEP_UnitId", out var value))
		{
			return value;
		}
		return 0u;
	}

	protected T GetConfigEEPData<T>() where T : EEPCommonActionDataBase
	{
		if (configData is T result)
		{
			return result;
		}
		return null;
	}

	protected override void OnCreate()
	{
		base.OnCreate();
		EEPCommonActionDataBase configEEPData = GetConfigEEPData<EEPCommonActionDataBase>();
		if (configEEPData != null)
		{
			m_FailMode = configEEPData.failMode;
		}
	}

	protected override void OnExecute()
	{
		base.OnExecute();
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnDispose()
	{
		if (this is IEEPCommonActionSubGroupable { limitedIndicesInGroup: not null } iEEPCommonActionSubGroupable)
		{
			AzurCollectionPool<List<int>, int>.Release(iEEPCommonActionSubGroupable.limitedIndicesInGroup);
			iEEPCommonActionSubGroupable.limitedIndicesInGroup = null;
		}
		base.OnDispose();
	}

	public override bool NeedFailOuter()
	{
		if (IsFailed())
		{
			return m_FailMode == ECommonActionFailMode.FailOuter;
		}
		return false;
	}
}
