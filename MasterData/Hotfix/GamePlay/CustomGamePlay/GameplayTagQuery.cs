using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

public static class GameplayTagQuery
{
	public static bool HasTag(World world, List<int> originalTag, int tagID)
	{
		if (originalTag == null)
		{
			return false;
		}
		foreach (int item in originalTag)
		{
			if (item == tagID || IsTagChildOf(world, item, tagID))
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsTagChildOf(World world, int srcTagId, int dstTagId)
	{
		return GamePlayStaticUtils.AllocGamePlayTag(world, srcTagId)?.IsChildOf(dstTagId) ?? false;
	}

	public static bool HasAnyTags(World world, GamePlayTagContainerCfg originalTag, GamePlayTagContainerCfg matchContainer)
	{
		if (originalTag == null || matchContainer == null)
		{
			return false;
		}
		List<int> alltags = originalTag.Alltags;
		List<int> alltags2 = matchContainer.Alltags;
		bool result = false;
		foreach (int item in alltags2)
		{
			if (HasTag(world, alltags, item))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public static bool HasAllTags(World world, GamePlayTagContainerCfg originalTag, GamePlayTagContainerCfg matchContainer)
	{
		if (matchContainer == null)
		{
			return true;
		}
		if (originalTag == null)
		{
			return false;
		}
		List<int> alltags = originalTag.Alltags;
		List<int> alltags2 = matchContainer.Alltags;
		bool result = true;
		foreach (int item in alltags2)
		{
			if (!HasTag(world, alltags, item))
			{
				result = false;
				break;
			}
		}
		return result;
	}
}
