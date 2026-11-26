using System;
using System.Collections.Generic;
using Lens.Framework;

namespace Lens.Gameplay.Modules.Azur;

public class ChallengeTargetHandler
{
	internal Action Changed;

	internal Action BeforeRelease;

	private int m_IdGenerator;

	private List<ChallengeItem> m_ChallengeItems = new List<ChallengeItem>(10);

	public Action OnReset { get; private set; }

	public Action OnRestart { get; private set; }

	public string RetryTitleKey { get; private set; }

	public string RetryContentKey { get; private set; }

	public List<ChallengeItem> GetAllItem()
	{
		return m_ChallengeItems;
	}

	public bool IsEmpty()
	{
		return m_ChallengeItems.Count < 1;
	}

	[Obsolete("使用重载：GetItems<ItemT>(EChallengeTargetItemType type)")]
	public IReadOnlyList<ChallengeItemDungeon> GetDungeonItems()
	{
		List<ChallengeItemDungeon> list = new List<ChallengeItemDungeon>(m_ChallengeItems.Count);
		foreach (ChallengeItem challengeItem in m_ChallengeItems)
		{
			if (challengeItem.Type == EChallengeTargetItemType.Dungeon)
			{
				list.Add(challengeItem as ChallengeItemDungeon);
			}
		}
		return list;
	}

	public IReadOnlyList<ItemT> GetItems<ItemT>(EChallengeTargetItemType type) where ItemT : ChallengeItem
	{
		List<ItemT> list = new List<ItemT>();
		foreach (ChallengeItem challengeItem in m_ChallengeItems)
		{
			if (challengeItem.Type == type && challengeItem is ItemT item)
			{
				list.Add(item);
			}
		}
		return list;
	}

	internal void ResetForReuse()
	{
		Changed = null;
		BeforeRelease = null;
		Clear();
		m_IdGenerator = 0;
	}

	public void Clear()
	{
		BeforeRelease?.Invoke();
		for (int num = m_ChallengeItems.Count - 1; num >= 0; num--)
		{
			ClassManager.Free(m_ChallengeItems.get_Item(num));
			m_ChallengeItems.RemoveAt(num);
		}
		OnReset = null;
		OnRestart = null;
		RetryTitleKey = null;
		RetryContentKey = null;
		RefreshUI();
	}

	public int AddItem(IChallengeItemInitData initData)
	{
		ChallengeItem challengeItem;
		switch (initData.itemType)
		{
		case EChallengeTargetItemType.Counter:
			challengeItem = ClassManager.Get<ChallengeItemCounter>();
			break;
		case EChallengeTargetItemType.TimeLimit:
			challengeItem = ClassManager.Get<ChallengeItemCounter>();
			break;
		case EChallengeTargetItemType.Dungeon:
			challengeItem = ClassManager.Get<ChallengeItemDungeon>();
			break;
		case EChallengeTargetItemType.TargetHp:
			challengeItem = ClassManager.Get<ChallengeItemHp>();
			break;
		case EChallengeTargetItemType.PlayableCounter:
			challengeItem = ClassManager.Get<PlayableCounterChallengeTargetItem>();
			break;
		default:
			return -1;
		}
		m_IdGenerator++;
		challengeItem.Id = m_IdGenerator;
		challengeItem.Type = initData.itemType;
		challengeItem.Init(initData);
		m_ChallengeItems.Add(challengeItem);
		RefreshUI();
		return challengeItem.Id;
	}

	public void RemoveItem(int itemId)
	{
		int num = -1;
		for (int num2 = m_ChallengeItems.Count - 1; num2 >= 0; num2--)
		{
			if (m_ChallengeItems.get_Item(num2).Id == itemId)
			{
				num = num2;
				break;
			}
		}
		if (num >= 0)
		{
			BeforeRelease?.Invoke();
			ClassManager.Free(m_ChallengeItems.get_Item(num));
			m_ChallengeItems.RemoveAt(num);
			RefreshUI();
		}
	}

	[Obsolete("data中ID定义有点多余，请使用重载：UpdateItemData(int id, IChallengeItemUpdateData data)")]
	public void UpdateItemData(IChallengeItemUpdateData data)
	{
		ChallengeItem challengeItem = FindItem(data.Id);
		if (challengeItem != null)
		{
			challengeItem.RefreshData(data);
			RefreshUI();
		}
	}

	public void UpdateItemData(int id, IChallengeItemUpdateData data)
	{
		ChallengeItem challengeItem = FindItem(id);
		if (challengeItem != null)
		{
			challengeItem.RefreshData(data);
			RefreshUI();
		}
	}

	public void UpdateItemStatus(int id, EChallengeStatus status)
	{
		ChallengeItem challengeItem = FindItem(id);
		if (challengeItem != null)
		{
			challengeItem.UpdateStatus(status);
			RefreshUI();
		}
	}

	public void MarkSubordinateChallengeStatus(EChallengeStatus status, bool ignoreSuccess = true)
	{
		foreach (ChallengeItem challengeItem in m_ChallengeItems)
		{
			if (challengeItem.itemGroup != EItemGroup.Main && (!ignoreSuccess || challengeItem.Status != EChallengeStatus.Success))
			{
				challengeItem.UpdateStatus(status);
			}
		}
		RefreshUI();
	}

	public void SetResetAction(Action action)
	{
		OnReset = action;
		RefreshUI();
	}

	public void SetReStartAction(Action action)
	{
		OnRestart = action;
		RefreshUI();
	}

	public void SetRetryTipKeys(string titleKey, string contentKey)
	{
		RetryTitleKey = titleKey;
		RetryContentKey = contentKey;
		RefreshUI();
	}

	public int GetIdByIndex(int idx)
	{
		if (idx >= 0 && m_ChallengeItems.Count > idx)
		{
			return m_ChallengeItems.get_Item(idx).Id;
		}
		return -1;
	}

	private ChallengeItem FindItem(int id)
	{
		foreach (ChallengeItem challengeItem in m_ChallengeItems)
		{
			if (challengeItem.Id == id)
			{
				return challengeItem;
			}
		}
		return null;
	}

	public T FindItem<T>(int id) where T : ChallengeItem
	{
		return FindItem(id) as T;
	}

	private void RefreshUI()
	{
		Changed?.Invoke();
	}
}
