using System;
using System.Collections.Generic;
using Azur.Gameplay.WorldAbility;
using Lens.Framework;

namespace Lens.Gameplay.Modules.Azur;

public class GameplayTagContainer : IClass, IGameplayTagContainerOperate
{
	public struct GameplayTagChangeParam
	{
		private int m_EntityId;

		private ulong m_WorldUnitId;

		private Action<GameplayTagChangeParam> m_OnTagChanged;

		public int EntityId => m_EntityId;

		public ulong WorldUnitId => m_WorldUnitId;

		public GameplayTagChangeParam(int entityId, Action<GameplayTagChangeParam> onTagChanged)
		{
			m_EntityId = entityId;
			m_WorldUnitId = 0uL;
			m_OnTagChanged = onTagChanged;
		}

		public GameplayTagChangeParam(ulong worldUnitId, Action<GameplayTagChangeParam> onTagChanged)
		{
			m_EntityId = 0;
			m_WorldUnitId = worldUnitId;
			m_OnTagChanged = onTagChanged;
		}

		public void Invoke()
		{
			m_OnTagChanged?.Invoke(this);
		}
	}

	private Dictionary<int, GameplayTag> m_tags;

	private List<int> m_waitingForRemoveTags;

	public ulong EntityID;

	public ulong WorldUnitID;

	private const int C_DEFAULT_CAPACITY = 4;

	private static int s_GameplayTagChangeListenerId;

	private Dictionary<int, GameplayTagChangeParam> m_tagChangeListeners;

	private bool m_IsDispatchingTagChanged;

	private HashSet<int> m_PendingRemoveListenerIds;

	private List<(int, GameplayTagChangeParam)> m_PendingAddListeners;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		ClearAllTags();
		m_waitingForRemoveTags?.Clear();
		m_tagChangeListeners?.Clear();
		m_PendingAddListeners?.Clear();
		m_PendingRemoveListenerIds?.Clear();
		m_IsDispatchingTagChanged = false;
	}

	public void AddTag(string tagToAdd)
	{
		GameplayTagNode tagNode = GameplayTagManager.Instance.GetTagNode(tagToAdd);
		if (tagNode != null)
		{
			AddTag(tagNode.GameplayTag);
		}
	}

	public bool AddTag(GameplayTag tagToAdd)
	{
		if (GamePlayTagRecordManager.Instance != null)
		{
			if (EntityID != 0L)
			{
				GamePlayTagRecordManager.Instance.SetEntityTag(EntityID, tagToAdd.Tag, add: true, HasTag(tagToAdd.Tag));
			}
			else if (WorldUnitID != 0L)
			{
				GamePlayTagRecordManager.Instance.SetWorldUnitTag(WorldUnitID, tagToAdd.Tag, add: true, HasTag(tagToAdd.Tag));
			}
		}
		if (m_tags == null)
		{
			m_tags = new Dictionary<int, GameplayTag>();
		}
		if (m_tags.ContainsKey(tagToAdd.HashCode))
		{
			return false;
		}
		GameplayTagNode tagNode = GameplayTagManager.Instance.GetTagNode(tagToAdd);
		if (tagNode == null)
		{
			return false;
		}
		if (tagNode.UniqueParentHashCode > 0)
		{
			GameplayTagNode tagNode2 = GameplayTagManager.Instance.GetTagNode(tagNode.UniqueParentHashCode);
			if (tagNode2 != null)
			{
				RemoveTag(tagNode2.GameplayTag);
			}
		}
		m_tags.set_Item(tagToAdd.HashCode, tagToAdd);
		NotifyTagChanged();
		return true;
	}

	public void RemoveTag(string tagToRemove)
	{
		GameplayTagNode tagNode = GameplayTagManager.Instance.GetTagNode(tagToRemove);
		if (tagNode != null)
		{
			RemoveTag(tagNode.GameplayTag);
		}
	}

	public bool RemoveTag(GameplayTag tagToRemove)
	{
		if (m_tags == null)
		{
			return false;
		}
		if (m_waitingForRemoveTags == null)
		{
			m_waitingForRemoveTags = new List<int>();
		}
		bool flag = false;
		foreach (GameplayTag value in m_tags.Values)
		{
			if (value.HasTag(tagToRemove))
			{
				m_waitingForRemoveTags.Add(value.HashCode);
				flag = true;
			}
		}
		if (GamePlayTagRecordManager.Instance != null)
		{
			if (EntityID != 0L)
			{
				GamePlayTagRecordManager.Instance.SetEntityTag(EntityID, tagToRemove.Tag, add: false, flag);
			}
			else if (WorldUnitID != 0L)
			{
				GamePlayTagRecordManager.Instance.SetWorldUnitTag(WorldUnitID, tagToRemove.Tag, add: false, flag);
			}
		}
		if (flag)
		{
			foreach (int waitingForRemoveTag in m_waitingForRemoveTags)
			{
				m_tags.Remove(waitingForRemoveTag);
			}
			m_waitingForRemoveTags.Clear();
			NotifyTagChanged();
		}
		return true;
	}

	public bool HasTag(string tagToCheck)
	{
		if (GameplayTagManager.Instance.GetTagNode(tagToCheck) == null)
		{
			return false;
		}
		return HasTag(new GameplayTag(tagToCheck));
	}

	public bool HasTag(GameplayTag tagToCheck)
	{
		if (m_tags == null)
		{
			return false;
		}
		if (m_tags.ContainsKey(tagToCheck.HashCode))
		{
			return true;
		}
		foreach (GameplayTag value in m_tags.Values)
		{
			if (value.HasTag(tagToCheck))
			{
				return true;
			}
		}
		return false;
	}

	public bool HasTagExcept(string tagToCheck, params string[] exceptTags)
	{
		GameplayTagNode tagNode = GameplayTagManager.Instance.GetTagNode(tagToCheck);
		if (tagNode == null)
		{
			return false;
		}
		if (!HasTag(tagNode.GameplayTag) || m_tags == null)
		{
			return false;
		}
		foreach (GameplayTag value in m_tags.Values)
		{
			bool flag = false;
			foreach (string tag in exceptTags)
			{
				GameplayTagNode tagNode2 = GameplayTagManager.Instance.GetTagNode(tag);
				if (tagNode2 != null && value.HasTag(tagNode2.GameplayTag))
				{
					flag = true;
					break;
				}
			}
			if (!flag && value.HasTag(tagNode.GameplayTag))
			{
				return true;
			}
		}
		return false;
	}

	public bool HasTagReverse(string tagToCheck)
	{
		return HasTagReverse(new GameplayTag(tagToCheck));
	}

	public bool HasTagReverse(GameplayTag tagToCheck)
	{
		if (m_tags == null)
		{
			return false;
		}
		foreach (GameplayTag value in m_tags.Values)
		{
			if (tagToCheck.HasTag(value))
			{
				return true;
			}
		}
		return false;
	}

	public bool OperateHasTag(GameplayTag checkTag)
	{
		if (m_tags == null)
		{
			return false;
		}
		foreach (GameplayTag value in m_tags.Values)
		{
			if (checkTag.HashCode == value.HashCode)
			{
				return true;
			}
		}
		return false;
	}

	public bool GetAllTags(ref List<GameplayTag> tags)
	{
		if (m_tags == null)
		{
			return true;
		}
		foreach (KeyValuePair<int, GameplayTag> tag in m_tags)
		{
			tags.Add(tag.Value);
		}
		return true;
	}

	public void ClearAllTags()
	{
		m_tags?.Clear();
		NotifyTagChanged();
	}

	public int AddTagChangedListener(GameplayTagChangeParam changeParam)
	{
		int nextGameplayTagChangeListenId = GetNextGameplayTagChangeListenId();
		if (m_IsDispatchingTagChanged)
		{
			if (m_PendingAddListeners == null)
			{
				m_PendingAddListeners = new List<(int, GameplayTagChangeParam)>(4);
			}
			m_PendingAddListeners.Add((nextGameplayTagChangeListenId, changeParam));
			return nextGameplayTagChangeListenId;
		}
		if (m_tagChangeListeners == null)
		{
			m_tagChangeListeners = new Dictionary<int, GameplayTagChangeParam>(4);
		}
		m_tagChangeListeners.set_Item(nextGameplayTagChangeListenId, changeParam);
		return nextGameplayTagChangeListenId;
	}

	public bool RemoveTagChangedListener(int listenerId)
	{
		if (m_IsDispatchingTagChanged)
		{
			if (m_PendingRemoveListenerIds == null)
			{
				m_PendingRemoveListenerIds = new HashSet<int>(4);
			}
			m_PendingRemoveListenerIds.Add(listenerId);
			return true;
		}
		if (m_tagChangeListeners == null)
		{
			return false;
		}
		return m_tagChangeListeners.Remove(listenerId);
	}

	private void NotifyTagChanged()
	{
		if (m_tagChangeListeners == null || m_tagChangeListeners.Count == 0)
		{
			return;
		}
		m_IsDispatchingTagChanged = true;
		try
		{
			foreach (GameplayTagChangeParam value in m_tagChangeListeners.Values)
			{
				value.Invoke();
			}
		}
		finally
		{
			m_IsDispatchingTagChanged = false;
			FlushPendingTagChangedListenerOperations();
		}
	}

	private void FlushPendingTagChangedListenerOperations()
	{
		if (m_PendingAddListeners != null && m_PendingAddListeners.Count > 0)
		{
			foreach (var pendingAddListener in m_PendingAddListeners)
			{
				m_tagChangeListeners.set_Item(pendingAddListener.Item1, pendingAddListener.Item2);
			}
			m_PendingAddListeners.Clear();
		}
		if (m_PendingRemoveListenerIds == null || m_PendingRemoveListenerIds.Count <= 0)
		{
			return;
		}
		foreach (int pendingRemoveListenerId in m_PendingRemoveListenerIds)
		{
			m_tagChangeListeners.Remove(pendingRemoveListenerId);
		}
		m_PendingRemoveListenerIds.Clear();
	}

	private int GetNextGameplayTagChangeListenId()
	{
		return ++s_GameplayTagChangeListenerId;
	}
}
