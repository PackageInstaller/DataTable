using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.EEP;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.CommonAction;

public abstract class EEPEntityGroupAction : EEPEntityGroupableAction
{
	protected IEEPFindEntity m_FindEntity;

	protected List<int> m_EntityIdList = new List<int>();

	protected bool InitActionEntities(EEPEntityGroupActionData actionData, List<int> indexList)
	{
		WorldConst.EEEPEntityGroup safeEntityGroupIndex = (WorldConst.EEEPEntityGroup)EEPCommonActionBase.GetSafeEntityGroupIndex(entityGroupIndex);
		return InitActionEntitiesHelper(safeEntityGroupIndex, m_EntityIdList, indexList);
	}

	protected bool InitActionEntitiesHelper(WorldConst.EEEPEntityGroup entityGroup, List<int> actualEntityIdList, List<int> indexList)
	{
		if (!GetBlackBoardValue<IEEPFindEntity>("EEP_FindEntity", out m_FindEntity) || m_FindEntity == null)
		{
			SetStatus(ECommonActionStatus.Fail);
			return false;
		}
		List<int> entityIDList = AzurCollectionPool<List<int>, int>.Get();
		if (!m_FindEntity.GetEntity(entityGroup, ref entityIDList) || entityIDList.Count == 0)
		{
			SetStatus(ECommonActionStatus.Fail);
			AzurCollectionPool<List<int>, int>.Release(entityIDList);
			return false;
		}
		if (limitedIndicesInGroup == null)
		{
			EEPCommonActionBase.InitIndicesByTotalNum(entityIDList.Count, indexList);
		}
		else
		{
			indexList.AddRange(limitedIndicesInGroup);
		}
		actualEntityIdList.Clear();
		foreach (int index in indexList)
		{
			actualEntityIdList.Add(entityIDList.get_Item(index % entityIDList.Count));
		}
		AzurCollectionPool<List<int>, int>.Release(entityIDList);
		return actualEntityIdList.Count > 0;
	}

	protected override void OnStop()
	{
		m_EntityIdList.Clear();
		m_FindEntity = null;
		base.OnStop();
	}
}
