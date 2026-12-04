using System;
using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class GamePlayTagContainerCfg : IResetable, IDisposable
{
	public List<int> Alltags;

	public int Count;

	public void Initialize(int capacity)
	{
		if (Alltags == null)
		{
			Alltags = CollectionPool<List<int>, int>.Get();
		}
		else
		{
			Alltags.Clear();
		}
		Alltags.Capacity = capacity;
		Count = Alltags.Count;
	}

	public void AddTag(World world, int tagID)
	{
		if (Alltags == null)
		{
			Initialize(1);
		}
		if (!Alltags.Contains(tagID))
		{
			Alltags.Add(tagID);
			Count = Alltags.Count;
		}
	}

	public void RemoveTag(World world, int tagID)
	{
		if (Alltags == null)
		{
			Initialize(0);
		}
		Alltags.Remove(tagID);
		Count = Alltags.Count;
	}

	public void AddTagListToContainer(World world, List<int> container)
	{
		if (container == null)
		{
			return;
		}
		if (Alltags == null)
		{
			Initialize(container.Count);
		}
		foreach (int item in container)
		{
			AddTag(world, item);
		}
	}

	public bool HasTag(World world, int tagID)
	{
		if (Alltags == null || Alltags.Count == 0)
		{
			return false;
		}
		return GameplayTagQuery.HasTag(world, Alltags, tagID);
	}

	public bool HasAllTags(World world, GamePlayTagContainerCfg matchContainer)
	{
		if (matchContainer == null || matchContainer.Count == 0)
		{
			return true;
		}
		if (Alltags == null || Alltags.Count == 0)
		{
			return false;
		}
		return GameplayTagQuery.HasAllTags(world, this, matchContainer);
	}

	public bool HasAnyTags(World world, GamePlayTagContainerCfg matchContainer)
	{
		if (matchContainer == null || matchContainer.Count == 0)
		{
			return true;
		}
		if (Alltags == null || Alltags.Count == 0)
		{
			return false;
		}
		return GameplayTagQuery.HasAnyTags(world, this, matchContainer);
	}

	public bool HasTagByMatchType(World world, GamePlayTagContainerCfg matchContainer, EGamePlayTagMatchType matchType)
	{
		return matchType switch
		{
			EGamePlayTagMatchType.HasAny => HasAnyTags(world, matchContainer), 
			EGamePlayTagMatchType.HasAll => HasAllTags(world, matchContainer), 
			EGamePlayTagMatchType.NoHasAny => !HasAnyTags(world, matchContainer), 
			EGamePlayTagMatchType.NoHasAll => !HasAllTags(world, matchContainer), 
			_ => LogDefaultAndReturnTrue(matchType, matchContainer), 
		};
	}

	private static bool LogDefaultAndReturnTrue(EGamePlayTagMatchType unknown, GamePlayTagContainerCfg c)
	{
		return true;
	}

	public bool HasTagByMatchType(World world, List<int> tags, EGamePlayTagMatchType matchType)
	{
		return matchType switch
		{
			EGamePlayTagMatchType.HasAny => HasAnyTagsFromList(world, tags), 
			EGamePlayTagMatchType.HasAll => HasAllTagsFromList(world, tags), 
			EGamePlayTagMatchType.NoHasAny => !HasAnyTagsFromList(world, tags), 
			EGamePlayTagMatchType.NoHasAll => !HasAllTagsFromList(world, tags), 
			_ => true, 
		};
	}

	private bool HasAnyTagsFromList(World world, List<int> tags)
	{
		if (tags == null || tags.Count == 0)
		{
			return true;
		}
		if (Alltags == null || Alltags.Count == 0)
		{
			return false;
		}
		foreach (int tag in tags)
		{
			if (Alltags.Contains(tag))
			{
				return true;
			}
		}
		return false;
	}

	private bool HasAllTagsFromList(World world, List<int> tags)
	{
		if (tags == null || tags.Count == 0)
		{
			return true;
		}
		if (Alltags == null || Alltags.Count == 0)
		{
			return false;
		}
		foreach (int tag in tags)
		{
			if (!Alltags.Contains(tag))
			{
				return false;
			}
		}
		return true;
	}

	public void GetAllTags(World world, List<int> result)
	{
		if (result == null)
		{
			return;
		}
		result.Clear();
		foreach (int alltag in Alltags)
		{
			result.Add(alltag);
		}
	}

	public override int GetHashCode()
	{
		int num = 17;
		num = num * 23 + Count.GetHashCode();
		for (int i = 0; i < Count; i++)
		{
			num = num * 23 + Alltags[i].GetHashCode();
		}
		return num;
	}

	public void Dispose()
	{
		Reset();
	}

	public void Reset()
	{
		if (Alltags != null)
		{
			Alltags.Clear();
			CollectionPool<List<int>, int>.Release(Alltags);
			Alltags = null;
		}
		Count = 0;
	}

	public string GetDebugInfo()
	{
		return "[GamePlayTags:" + string.Join('-', Alltags) + "]";
	}
}
