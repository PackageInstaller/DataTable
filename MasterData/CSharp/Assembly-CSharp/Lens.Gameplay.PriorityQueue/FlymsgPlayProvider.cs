using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Flows;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Manager.UIManager;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.PriorityQueue;

public class FlymsgPlayProvider : IDequeueCheckProvider, IPlayProvider
{
	private int colliderMask;

	private bool lockState;

	private Action<PriorityItem> actionShowFlymsg;

	private List<int> toPause = new List<int>();

	public bool isInBattle;

	private HashSet<string> m_whiteList;

	public bool LockState => lockState;

	public FlymsgPlayProvider(Action<PriorityItem> actionShowFlymsg)
	{
		this.actionShowFlymsg = actionShowFlymsg;
	}

	public void SetBattleState(bool isInBattle)
	{
		this.isInBattle = isInBattle;
	}

	public bool CheckDequeueable(PriorityQueue queue, PriorityItem item)
	{
		if (IsLockState(item.name))
		{
			return false;
		}
		if (TDBaseTable<TDUiViewTable, TDUiView, int>.GetInstance().TryGetByName(item.name, out var uiView))
		{
			bool flag = colliderMask > 0 && (uiView.position & colliderMask) != 0;
			if (flag && uiView.priority == 0)
			{
				return false;
			}
			if (!CheckEnable(item.name))
			{
				return false;
			}
			if (flag && !TryPauseMask(item.name, uiView.priority, uiView.position))
			{
				return false;
			}
			if (GameFlow.inLoading && !uiView.blockIgnore.Contains(1))
			{
				return false;
			}
			if (isInBattle && !uiView.blockIgnore.Contains(2))
			{
				return false;
			}
		}
		return true;
	}

	public void Play(PriorityItem item)
	{
		if (TDBaseTable<TDUiViewTable, TDUiView, int>.GetInstance().TryGetByName(item.name, out var uiView))
		{
			colliderMask |= uiView.position;
		}
		actionShowFlymsg?.Invoke(item);
	}

	public void SetLockState(bool lockState)
	{
		this.lockState = lockState;
	}

	public void OnCloseFlymsg(string name)
	{
		if (TDBaseTable<TDUiViewTable, TDUiView, int>.GetInstance().TryGetByName(name, out var uiView))
		{
			colliderMask &= ~uiView.position;
		}
	}

	public void OnClearFlymsg()
	{
		colliderMask = 0;
	}

	public bool CheckEnable(string name)
	{
		if (TDBaseTable<TDUiViewTable, TDUiView, int>.GetInstance().TryGetByName(name, out var uiView))
		{
			switch (uiView.flyMsgType)
			{
			case 1:
			{
				ScriptablePageMode top = UIManager.GetGroup(EUIGroup.Stack).top;
				if (top == null)
				{
					return false;
				}
				if (GameFlow.inLoading)
				{
					return false;
				}
				if (!(top.name == UIPageName.pageMainCity))
				{
					return top.name == "PageQuickItemBar";
				}
				return true;
			}
			case 2:
				return true;
			case 3:
				if (UIManager.IsPageShowed("loading"))
				{
					return false;
				}
				if (AzurWorld.StoryMgr.IsPlaying)
				{
					return false;
				}
				if (LuaShitManager.GuideManager.DoFunc<bool>("isGuideOnRunning"))
				{
					return false;
				}
				return true;
			}
		}
		return true;
	}

	public void SetWhiteList(string flyMsgName)
	{
		if (m_whiteList == null)
		{
			m_whiteList = new HashSet<string>();
		}
		m_whiteList.Add(flyMsgName);
	}

	public void RemoveFromWhiteList(string flyMsgName)
	{
		m_whiteList?.Remove(flyMsgName);
	}

	private bool IsLockState(string name)
	{
		if (lockState)
		{
			return !m_whiteList.Contains(name);
		}
		return false;
	}

	private bool TryPauseMask(string name, int priority, int mask)
	{
		toPause.Clear();
		IReadOnlyList<PriorityItem> flymsgPlaying = AzurWorld.FlymsgManager.FlymsgPlaying;
		for (int i = 0; i < flymsgPlaying.Count; i++)
		{
			PriorityItem priorityItem = flymsgPlaying.get_Item(i);
			if (priorityItem.name == name)
			{
				return false;
			}
			if (TDBaseTable<TDUiViewTable, TDUiView, int>.GetInstance().TryGetByName(priorityItem.name, out var uiView) && (uiView.position & mask) != 0)
			{
				if (uiView.priority >= priority)
				{
					return false;
				}
				toPause.Add(priorityItem.UUID);
			}
		}
		for (int j = 0; j < toPause.Count; j++)
		{
			AzurWorld.FlymsgManager.PauseFlymsg(toPause.get_Item(j));
		}
		return true;
	}
}
