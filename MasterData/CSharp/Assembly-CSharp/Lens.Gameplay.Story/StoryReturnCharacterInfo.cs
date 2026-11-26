using System;
using System.Collections.Generic;
using Azur.Gameplay.Story;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryReturnCharacterInfo
{
	public StoryCharacterType CharacterType;

	public Vector3 Pos;

	public bool IsEnableRot;

	public Vector3 Rot;

	public bool IsEnableScale;

	public Vector3 Scale = Vector3.one;

	public bool IsBackToState;

	public EFsmStateType BackStateType = EFsmStateType.Idle;

	public string BackStateName = "Idle";

	public int BackStateDuration = 3000;

	[HideInInspector]
	[Obsolete]
	public int unitId;

	[Tooltip("关联第几个替换参数，0为不关联")]
	public int relativeReplaceParamItemIndex;

	[SerializeReference]
	public StoryReplaceAliveEntityFinder entityFinder;

	public Vector3 worldPosition { get; private set; }

	public Vector3 worldRotation { get; private set; }

	public EntityHandle replaceEntity { get; private set; }

	public StoryReplaceItem relativeReplaceParamItem { get; private set; }

	private List<int> GetReplaceParamItemIndexes()
	{
		List<int> list = new List<int>();
		list.Add(0);
		List<StoryReplaceItem> list2 = AzurWorld.StoryMgr?.Section?.storyReplaceParam?.replaceItems;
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
		List<StoryReplaceItem> list = AzurWorld.StoryMgr?.Section?.storyReplaceParam?.replaceItems;
		if (list != null)
		{
			return list.Count > 0;
		}
		return false;
	}

	private bool ShowReplaceEntityFinder()
	{
		if (CharacterType != StoryCharacterType.kMonster && CharacterType != StoryCharacterType.kHero)
		{
			return CharacterType == StoryCharacterType.kPet;
		}
		return true;
	}

	private bool IsMonster()
	{
		return CharacterType == StoryCharacterType.kMonster;
	}

	public void SetStoryCharacter()
	{
		StorySection section = AzurWorld.StoryMgr.Section;
		if (null == section)
		{
			StoryLog.LogError("设置剧情播放返回值失败，找不到播放中的section！");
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
			List<StoryReplaceItem> list = section.storyReplaceParam?.replaceItems;
			if (list != null && num < list.Count)
			{
				relativeReplaceParamItem = list.get_Item(num);
				foreach (StoryReplaceRecord value in section.storyReplacedObjs.Values)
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
