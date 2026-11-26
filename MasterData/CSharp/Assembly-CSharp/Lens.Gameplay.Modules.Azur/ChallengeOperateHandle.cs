using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.Azur;

public readonly struct ChallengeOperateHandle
{
	public ChallengeMutexKey Key { get; }

	public ulong Version { get; }

	private ChallengeContext Context => AzurWorld.ChallengeMgr?.FindContext(Key, Version);

	public bool IsValid => Context != null;

	internal ChallengeOperateHandle(ChallengeMutexKey key, ulong version)
	{
		Key = key;
		Version = version;
	}

	public void CloseChallengeTarget(bool immediately = false, string mark = "")
	{
		AzurWorld.ChallengeMgr?.CloseContext(Key, Version, immediately, mark);
	}

	public void ClearTargets()
	{
		Context?.Targets.Clear();
	}

	public void ClearGroup()
	{
		Context?.Groups.Clear();
	}

	public bool IsEmpty()
	{
		return (Context?.Items.Count ?? 0) == 0;
	}

	public ChallengeTimeViewData GetTimeData()
	{
		return new ChallengeTimeViewData(this, Context?.Timer);
	}

	public int AddItem(IChallengeItemInitData data)
	{
		ChallengeContext context = Context;
		if (context == null)
		{
			return -1;
		}
		context.UseDirectTargets();
		return context.Targets.AddItem(data);
	}

	public void RemoveItem(int id)
	{
		Context?.Targets.RemoveItem(id);
	}

	public void UpdateItemData(IChallengeItemUpdateData data)
	{
		Context?.Targets.UpdateItemData(data.Id, data);
	}

	public void UpdateItemData(int id, IChallengeItemUpdateData data)
	{
		Context?.Targets.UpdateItemData(id, data);
	}

	public void UpdateItemStatus(int id, EChallengeStatus status)
	{
		Context?.Targets.UpdateItemStatus(id, status);
	}

	public void MarkSubordinateChallengeStatus(EChallengeStatus status, bool ignoreSuccess = true)
	{
		Context?.Targets.MarkSubordinateChallengeStatus(status, ignoreSuccess);
	}

	public int GetIdByIndex(int index)
	{
		return Context?.Targets.GetIdByIndex(index) ?? (-1);
	}

	public T FindItem<T>(int id) where T : ChallengeItem
	{
		ChallengeContext context = Context;
		if (context == null)
		{
			return null;
		}
		return context.Targets.FindItem<T>(id);
	}

	public IReadOnlyList<ChallengeItem> GetAllItem()
	{
		return Context?.Items;
	}

	public IReadOnlyList<T> GetItems<T>(EChallengeTargetItemType type) where T : ChallengeItem
	{
		return Context?.Targets.GetItems<T>(type) ?? Array.Empty<T>();
	}

	public IReadOnlyList<ChallengeItemDungeon> GetDungeonItems()
	{
		return GetItems<ChallengeItemDungeon>(EChallengeTargetItemType.Dungeon);
	}

	public void SetResetAction(Action action)
	{
		Context?.SetResetAction(action);
	}

	public void SetReStartAction(Action action)
	{
		Context?.SetRestartAction(action);
	}

	public void SetRetryTipKeys(string title, string content)
	{
		Context?.Targets.SetRetryTipKeys(title, content);
	}

	public void SetShowResetKeyP(bool show)
	{
		ChallengeContext context = Context;
		if (context != null)
		{
			context.showResetKeyP = show;
			context.NotifyTargetsChanged();
		}
	}

	public void InitGroup(int groupId, bool checkMap = false)
	{
		Context?.InitGroup(groupId, checkMap);
	}

	public bool GetChallenge()
	{
		return Context?.Groups.GetChallenge() ?? false;
	}

	public int GetProgressById(int id)
	{
		return Context?.Groups.GetProgressById(id) ?? (-1);
	}

	public void RefreshSubordinateChallengeStatus(int status, bool overrideStatus)
	{
		Context?.Groups.RefreshSubordinateChallengeStatus(status, overrideStatus);
	}

	public void StartTimer(TimeLimitInitData data, bool autoRun, Action onEnd = null)
	{
		Context?.Timer.Start(data, autoRun, onEnd);
	}

	public void StopTimer(bool immediate = false)
	{
		Context?.Timer.Stop(immediate);
	}

	public void SuspendTimer()
	{
		Context?.Timer.Suspend();
	}

	public void ResumeTimer()
	{
		Context?.Timer.Resume();
	}

	public void TickTimer(float deltaTime)
	{
		Context?.Timer.Tick(deltaTime);
	}

	public void StartAutoTick()
	{
		Context?.Timer.StartAutoTick();
	}

	public void StartTickAfterStartAnim()
	{
		Context?.Timer.StartTickAfterStartAnim();
	}

	internal void StartTickAfterStartAnim(uint timerVersion)
	{
		ChallengeTimeHandler challengeTimeHandler = Context?.Timer;
		if (challengeTimeHandler != null && challengeTimeHandler.Version == timerVersion)
		{
			challengeTimeHandler.StartTickAfterStartAnim();
		}
	}

	public void InvokeReset()
	{
		Context?.ResetAction?.Invoke();
	}

	public void InvokeRestart()
	{
		Context?.RestartAction?.Invoke();
	}
}
