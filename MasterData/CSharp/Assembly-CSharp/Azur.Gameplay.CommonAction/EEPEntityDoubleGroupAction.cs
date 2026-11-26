using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.EEP;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.CommonAction;

public abstract class EEPEntityDoubleGroupAction : EEPEntityGroupAction
{
	protected List<int> m_SndEntityIdList = new List<int>();

	protected override void OnCreate()
	{
		base.OnCreate();
		EEPEntityDoubleGroupActionData configEEPData = GetConfigEEPData<EEPEntityDoubleGroupActionData>();
		CorrectIndicesInGroup(configEEPData);
	}

	private void CorrectIndicesInGroup(EEPEntityDoubleGroupActionData configData)
	{
		if (configData == null || configData.matchMode != EEPGroupMatchMode.FrontMatch || limitedIndicesInGroup == null || !GetBlackBoardValue<IEEPFindEntity>("EEP_FindEntity", out var value) || value == null)
		{
			return;
		}
		WorldConst.EEEPEntityGroup sndEntityGroup = configData.sndEntityGroup;
		List<int> entityIDList = AzurCollectionPool<List<int>, int>.Get();
		int num = (value.GetEntity(sndEntityGroup, ref entityIDList) ? entityIDList.Count : 0);
		int count = limitedIndicesInGroup.Count;
		int num2 = 0;
		for (int i = 0; i < count; i++)
		{
			if (limitedIndicesInGroup.get_Item(i) < num)
			{
				limitedIndicesInGroup.set_Item(num2, limitedIndicesInGroup.get_Item(i));
				num2++;
			}
		}
		limitedIndicesInGroup.RemoveRange(num2, count - num2);
	}

	protected bool InitActionSndEntities(EEPEntityDoubleGroupActionData actionData, List<int> indexList)
	{
		return InitActionEntitiesHelper(actionData.sndEntityGroup, m_SndEntityIdList, indexList);
	}
}
