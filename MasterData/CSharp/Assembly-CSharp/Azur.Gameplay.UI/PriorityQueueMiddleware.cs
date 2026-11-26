using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.PriorityQueue;

namespace Azur.Gameplay.UI;

public class PriorityQueueMiddleware : IMiddleware
{
	private PriorityQueue priorityQueuePage;

	private PagePlayProvider pagePlayer;

	private int timerID;

	public void Initialize()
	{
		pagePlayer = new PagePlayProvider
		{
			onLoadingBlocked = ScheduleQueuePlay
		};
	}

	public bool Push(string name, UIOptions options, Action<bool> callback = null, IDequeueEventProvider eventProvider = null, ILifeCheckProvider lifeCheckProvider = null)
	{
		if (AzurWorld.PriorityQueueManager == null)
		{
			if (options != null && options.objIndex != 0)
			{
				ClassManager.Free(options);
			}
			return false;
		}
		if (priorityQueuePage == null)
		{
			priorityQueuePage = AzurWorld.PriorityQueueManager.CreateQueue().SetPushCheckProvider(pagePlayer).SetPlayCheckProvider(pagePlayer)
				.SetPlayProvider(pagePlayer)
				.SetSortProvider(new UIViewPrioritySorter());
		}
		object args = ((callback != null) ? ((object)(options, callback)) : options);
		PriorityItem priorityItem = ClassManager.Get<PriorityItem>();
		priorityItem.Initialize(name, args);
		priorityItem.eventProvider = eventProvider;
		priorityItem.lifeCheckProvider = lifeCheckProvider;
		if (priorityQueuePage.EnQueue(priorityItem))
		{
			ScheduleQueuePlay();
			return true;
		}
		priorityItem.FreeWithBoxedArgs();
		return false;
	}

	public bool Pop(string name)
	{
		if (AzurWorld.PriorityQueueManager == null || priorityQueuePage == null || !IsPending(name))
		{
			return false;
		}
		priorityQueuePage.Pop(name)?.FreeWithBoxedArgs();
		return true;
	}

	public bool IsPending(string name)
	{
		return priorityQueuePage?.Contains(name) ?? false;
	}

	public void OnPostTrigger(EUIStatus eve, Page p)
	{
		if (eve == EUIStatus.Closed)
		{
			if (p.name == pagePlayer.curPageName)
			{
				pagePlayer.curPageName = null;
			}
			priorityQueuePage?.Play();
			if (IsQueueEmpty())
			{
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.UIQueueClean);
			}
		}
		if (eve == EUIStatus.Showed)
		{
			priorityQueuePage?.Play();
		}
	}

	public void OnPreTrigger(EUIStatus eve, Page p)
	{
	}

	public void OnStoryFree(EStoryEvent id, VarList args)
	{
		if (priorityQueuePage != null && priorityQueuePage.QueueCount != 0)
		{
			ScheduleQueuePlay();
		}
	}

	private void ScheduleQueuePlay()
	{
		if (timerID == 0)
		{
			timerID = TimerMgr.instance.Once(DealyQueuePlay, 0.1f, "DealyQueuePlay");
		}
	}

	private void StopQueuePlay()
	{
		if (timerID != 0)
		{
			TimerMgr.instance.Stop(timerID);
			timerID = 0;
		}
	}

	private void DealyQueuePlay(float t)
	{
		timerID = 0;
		priorityQueuePage?.Play();
	}

	public bool IsClean()
	{
		if (priorityQueuePage == null)
		{
			return true;
		}
		if (timerID > 0 || !string.IsNullOrEmpty(pagePlayer.curPageName))
		{
			return false;
		}
		return true;
	}

	public bool IsQueueEmpty()
	{
		if (priorityQueuePage == null)
		{
			return true;
		}
		if (timerID > 0 || priorityQueuePage.QueueCount > 0 || pagePlayer.CheckCurPageValid())
		{
			return false;
		}
		return true;
	}

	public void Pause()
	{
		pagePlayer.ClearWhiteList();
		pagePlayer.SetLockState(lockState: true);
		StopQueuePlay();
	}

	public void Resume()
	{
		pagePlayer.ClearWhiteList();
		pagePlayer.SetLockState(lockState: false);
		priorityQueuePage?.Play();
	}

	public void SetWhiteList(List<string> whiteList)
	{
		pagePlayer.SetWhiteList(whiteList);
		pagePlayer.SetLockState(lockState: true);
		priorityQueuePage?.Play();
	}

	public void Clear()
	{
		StopQueuePlay();
		priorityQueuePage?.Clear();
		pagePlayer.ClearWhiteList();
		pagePlayer.SetLockState(lockState: false);
	}
}
