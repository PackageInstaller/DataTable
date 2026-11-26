using System;
using System.Collections.Generic;
using Azur.Gameplay.CommonAction;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.EEP;

[Serializable]
public class EEPProcessActionConfig : EEPProcessConfigBase
{
	public EEPGroupFilterMode groupFilterMode;

	public List<WorldConst.EEEPEntityGroup> groupList = new List<WorldConst.EEEPEntityGroup>();

	public bool isAutoReleaseUnusedGroups;

	[SerializeReference]
	public List<EEPCommonActionDataBase> actionDataList;

	public bool GetUsedGroups(List<WorldConst.EEEPEntityGroup> usedGroups, int numGroups)
	{
		usedGroups.Clear();
		if (groupFilterMode == EEPGroupFilterMode.None)
		{
			return false;
		}
		for (int i = 0; i < numGroups; i++)
		{
			WorldConst.EEEPEntityGroup item = (WorldConst.EEEPEntityGroup)i;
			switch (groupFilterMode)
			{
			case EEPGroupFilterMode.Default:
			case EEPGroupFilterMode.All:
				usedGroups.Add(item);
				break;
			case EEPGroupFilterMode.Include:
				if (groupList.Contains(item))
				{
					usedGroups.Add(item);
				}
				break;
			case EEPGroupFilterMode.Exclude:
				if (!groupList.Contains(item))
				{
					usedGroups.Add(item);
				}
				break;
			}
		}
		return usedGroups.Count > 0;
	}

	public bool GetUnusedGroups(List<WorldConst.EEEPEntityGroup> unusedGroups, int numGroups)
	{
		unusedGroups.Clear();
		if (groupFilterMode == EEPGroupFilterMode.Default || groupFilterMode == EEPGroupFilterMode.All)
		{
			return false;
		}
		for (int i = 0; i < numGroups; i++)
		{
			WorldConst.EEEPEntityGroup item = (WorldConst.EEEPEntityGroup)i;
			switch (groupFilterMode)
			{
			case EEPGroupFilterMode.None:
				unusedGroups.Add(item);
				break;
			case EEPGroupFilterMode.Include:
				if (!groupList.Contains(item))
				{
					unusedGroups.Add(item);
				}
				break;
			case EEPGroupFilterMode.Exclude:
				if (groupList.Contains(item))
				{
					unusedGroups.Add(item);
				}
				break;
			}
		}
		return unusedGroups.Count > 0;
	}
}
