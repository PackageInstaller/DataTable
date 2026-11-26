using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.DormProcess;

[Serializable]
public class DormProcessReturnCharacterInfo
{
	public EDormProcessCharacterType CharacterType;

	public Vector3 Pos;

	public bool IsEnableRot;

	public Vector3 Rot;

	public bool IsEnableScale;

	public Vector3 Scale = Vector3.one;

	[HideInInspector]
	[Obsolete]
	public int unitId;

	[Tooltip("关联第几个替换参数，0为不关联")]
	public int relativeReplaceParamItemIndex;

	[SerializeReference]
	public DormProcessReplaceAliveEntityFinder entityFinder;

	public Vector3 worldPosition { get; private set; }

	public Vector3 worldRotation { get; private set; }

	public EntityHandle replaceEntity { get; private set; }

	public DormProcessReplaceItem relativeReplaceParamItem { get; private set; }

	private List<int> GetReplaceParamItemIndexes()
	{
		List<int> list = new List<int>();
		list.Add(0);
		List<DormProcessReplaceItem> list2 = AzurWorld.DormProcessMgr?.Section?.storyReplaceParam?.replaceItems;
		if (list2 != null)
		{
			for (int i = 0; i < list2.Count; i++)
			{
				list.Add(i + 1);
			}
		}
		return list;
	}

	private bool HasReplaceParam()
	{
		List<DormProcessReplaceItem> list = AzurWorld.DormProcessMgr?.Section?.storyReplaceParam?.replaceItems;
		if (list != null)
		{
			return list.Count > 0;
		}
		return false;
	}

	private bool ShowReplaceEntityFinder()
	{
		return CharacterType == EDormProcessCharacterType.kMonster;
	}

	public void SetStoryCharacter()
	{
		DormProcessSection section = AzurWorld.DormProcessMgr.Section;
		if (null == section)
		{
			DormProcessLog.LogError("设置剧情播放返回值失败，找不到播放中的section！");
			return;
		}
		Transform playRootTransform = section.playRootTransform;
		if (null == playRootTransform)
		{
			worldPosition = Pos;
			worldRotation = Rot;
		}
		else
		{
			worldPosition = playRootTransform.localToWorldMatrix.MultiplyPoint(Pos);
			worldRotation = (playRootTransform.rotation * Quaternion.Euler(Rot)).eulerAngles;
		}
		if (relativeReplaceParamItemIndex > 0)
		{
			int num = relativeReplaceParamItemIndex - 1;
			List<DormProcessReplaceItem> list = section.storyReplaceParam?.replaceItems;
			if (list != null && num < list.Count)
			{
				relativeReplaceParamItem = list.get_Item(num);
				foreach (DormProcessReplaceRecord value in section.storyReplacedObjs.Values)
				{
					if (value != null && value.replaceItemIndex == num)
					{
						replaceEntity = value.aliveEntityHandle;
						break;
					}
				}
			}
		}
		if (replaceEntity == null && entityFinder != null)
		{
			replaceEntity = entityFinder.GetReplaceTargetEntity();
		}
	}

	public void ClearStoryCharacter()
	{
		replaceEntity = null;
	}
}
