using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class SmallTheatreModule : Singleton<SmallTheatreModule>
{
	private Dictionary<SmallTheatreTriggerType, List<CfgSmallTheater>> _triggerTypeMap = new Dictionary<SmallTheatreTriggerType, List<CfgSmallTheater>>();

	private Queue<int> _waitingQueue = new Queue<int>();

	private HashSet<int> _recordingTheatres = new HashSet<int>();

	private bool _isShowing;

	private int _playingCid;

	private int _playingDialogCid;

	private bool _playingRecorded;

	private int _lifecycleVersion;

	private uint _triggerDelayTimer;

	private SmallTheatrePauseReason? _pauseReason;

	private int _storyRequestCount;

	private int _pauseVersion;

	private bool _resumePending;

	private bool IsPaused => _pauseReason.HasValue;

	private SmallTheatreModule()
	{
	}

	public void InitModule(PlayerPOD playerPOD)
	{
		foreach (CfgSmallTheater data in TableCenter.smallTheater.DataList)
		{
			if (!_triggerTypeMap.TryGetValue(data.TriggerType, out var value))
			{
				value = new List<CfgSmallTheater>();
				_triggerTypeMap.Add(data.TriggerType, value);
			}
			value.Add(data);
		}
		GameDataCenter.PlayerData.triggeredSmallTheaters = new HashSet<int>(playerPOD.triggeredSmallTheaters);
		AddListeners();
	}

	public void ClearModule()
	{
		_lifecycleVersion++;
		_isShowing = false;
		_playingCid = 0;
		_playingDialogCid = 0;
		_playingRecorded = false;
		_pauseReason = null;
		_storyRequestCount = 0;
		_pauseVersion = 0;
		_resumePending = false;
		_waitingQueue.Clear();
		_recordingTheatres.Clear();
		CleartTriggerDelayTimer();
		RemoveListeners();
		_triggerTypeMap.Clear();
	}

	private void AddListeners()
	{
		MsgDispatcher.AddListener<List<int>>(MsgEventType.QuestCommit, OnQuestCommit);
		MsgDispatcher.AddListener<ItemData, ItemChangeType>(MsgEventType.OneItemChanged, OnAddItem);
		MsgDispatcher.AddListener<int>(MsgEventType.StoryEnd, OnStoryEnd);
		MsgDispatcher.AddListener<int>(MsgEventType.BattleView_Exit, OnBattleEnd);
	}

	private void RemoveListeners()
	{
		MsgDispatcher.RemoveListener<List<int>>(MsgEventType.QuestCommit, OnQuestCommit);
		MsgDispatcher.RemoveListener<ItemData, ItemChangeType>(MsgEventType.OneItemChanged, OnAddItem);
		MsgDispatcher.RemoveListener<int>(MsgEventType.StoryEnd, OnStoryEnd);
		MsgDispatcher.RemoveListener<int>(MsgEventType.BattleView_Exit, OnBattleEnd);
	}

	private void OnQuestCommit(List<int> cids)
	{
		foreach (int cid in cids)
		{
			Trigger(SmallTheatreTriggerType.QuestEnd, cid);
		}
	}

	private void OnAddItem(ItemData itemData, ItemChangeType changeType)
	{
		if (changeType == ItemChangeType.Add)
		{
			Trigger(SmallTheatreTriggerType.GainItem, itemData.cid);
		}
	}

	private void OnStoryEnd(int cid)
	{
		Trigger(SmallTheatreTriggerType.StoryEnd, cid, 5).Forget();
	}

	private void OnBattleEnd(int monsterTeamGroupCid)
	{
		Trigger(SmallTheatreTriggerType.BattleEnd, monsterTeamGroupCid, 5).Forget();
	}

	private async UniTaskVoid Trigger(SmallTheatreTriggerType triggerType, int param, int frame)
	{
		CleartTriggerDelayTimer();
		try
		{
			_triggerDelayTimer = ManagerCenter.Timer.StartOneTimer(frame, TimerType.Frame);
			await _triggerDelayTimer.AwaitTimer();
			Trigger(triggerType, param);
		}
		catch (OperationCanceledException)
		{
		}
		_triggerDelayTimer = 0u;
	}

	private void CleartTriggerDelayTimer()
	{
		if (_triggerDelayTimer != 0)
		{
			_triggerDelayTimer.StopTimer();
			_triggerDelayTimer = 0u;
		}
	}

	public void Trigger(SmallTheatreTriggerType triggerType, int param)
	{
		CfgSmallTheater cfgSmallTheater = null;
		if (_triggerTypeMap.TryGetValue(triggerType, out var value))
		{
			foreach (CfgSmallTheater item in value)
			{
				if (!item.Disabled && item.TriggerParam == param)
				{
					cfgSmallTheater = item;
					break;
				}
			}
		}
		if (cfgSmallTheater != null && InnerCanTrigger(cfgSmallTheater) && CheckCondition(cfgSmallTheater))
		{
			EnqueuePlay(cfgSmallTheater.Id);
		}
	}

	public void Play(int cid)
	{
		CfgSmallTheater cfgSmallTheater = TableCenter.smallTheater.Get(cid);
		if (InnerCanTrigger(cfgSmallTheater) && CheckCondition(cfgSmallTheater))
		{
			EnqueuePlay(cfgSmallTheater.Id);
		}
	}

	private void EnqueuePlay(int cid)
	{
		_waitingQueue.Enqueue(cid);
		TryPlayQueue();
	}

	private bool CheckCondition(CfgSmallTheater targetCfg)
	{
		if (!ConditionSystemUtil.Check(targetCfg.Condition).Item1)
		{
			return false;
		}
		if (targetCfg.Probability > 0 && UnityEngine.Random.Range(0, 10000) >= targetCfg.Probability)
		{
			return false;
		}
		return true;
	}

	private async UniTask InnerPlay()
	{
		int version = _lifecycleVersion;
		int pauseVersion = _pauseVersion;
		_isShowing = true;
		try
		{
			while (version == _lifecycleVersion && pauseVersion == _pauseVersion && !IsPaused && (_playingCid != 0 || _waitingQueue.Count > 0))
			{
				if (_playingCid == 0)
				{
					int num = _waitingQueue.Dequeue();
					CfgSmallTheater targetCfg = TableCenter.smallTheater.Get(num);
					if (!InnerCanTrigger(targetCfg))
					{
						continue;
					}
					_playingCid = num;
				}
				int cid = _playingCid;
				try
				{
					bool flag = await ManagerCenter.UI.ShowWindowAsync<UISmallTheatre>(UD_SmallTheatre.Create(cid, _playingDialogCid));
					if (version != _lifecycleVersion || pauseVersion != _pauseVersion || IsPaused)
					{
						break;
					}
					UISmallTheatre uISmallTheatre = (flag ? ManagerCenter.UI.GetInteractTaskUI<UISmallTheatre>() : null);
					if (uISmallTheatre == null)
					{
						if (ClearQueueOnInterrupt(version, pauseVersion))
						{
							LogGame.LogWarning($"小剧场[{cid}]未能打开或已关闭，清空本轮待播队列。");
						}
						break;
					}
					if (!_playingRecorded)
					{
						_playingRecorded = true;
						Record(cid, version).Forget();
					}
					IQIGame.Onigao.Game.UIInteractResult<int> uIInteractResult = await uISmallTheatre.AwaitOperation();
					if (version != _lifecycleVersion || pauseVersion != _pauseVersion || IsPaused)
					{
						break;
					}
					if (uIInteractResult.type == IQIGame.Onigao.Game.UIInteractResultType.BreakCancel)
					{
						if (_waitingQueue.Count > 0)
						{
							LogGame.LogError($"小剧场[{cid}]被意外关闭，但此时还有同时触发的其他小剧场(如{_waitingQueue.Peek()})在排队，该剧场将无法表现。");
							ClearQueueOnInterrupt(version, pauseVersion);
						}
						break;
					}
				}
				catch (OperationCanceledException)
				{
					ClearQueueOnInterrupt(version, pauseVersion);
					break;
				}
				catch (Exception e)
				{
					ClearQueueOnInterrupt(version, pauseVersion);
					LogGame.LogException(e);
					break;
				}
				finally
				{
					if (version == _lifecycleVersion && pauseVersion == _pauseVersion)
					{
						_playingCid = 0;
						_playingDialogCid = 0;
						_playingRecorded = false;
					}
				}
			}
		}
		finally
		{
			if (version == _lifecycleVersion)
			{
				_isShowing = false;
			}
		}
	}

	private async UniTaskVoid Record(int cid, int version)
	{
		_recordingTheatres.Add(cid);
		try
		{
			CNetPlayer.TriggerSmallTheaterResultData triggerSmallTheaterResultData = await PlayerModule.NetCore.CS_triggerSmallTheater(cid);
			if (version == _lifecycleVersion && triggerSmallTheaterResultData.IsSuccess && GameDataCenter.PlayerData != null)
			{
				GameDataCenter.PlayerData.triggeredSmallTheaters.Add(cid);
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
		finally
		{
			if (version == _lifecycleVersion)
			{
				_recordingTheatres.Remove(cid);
			}
		}
	}

	private bool InnerCanTrigger(CfgSmallTheater targetCfg)
	{
		if (!targetCfg.IsRepeat && (GameDataCenter.PlayerData.triggeredSmallTheaters.Contains(targetCfg.Id) || _playingCid == targetCfg.Id || _waitingQueue.Contains(targetCfg.Id) || _recordingTheatres.Contains(targetCfg.Id)))
		{
			return false;
		}
		return true;
	}

	public void Pause(SmallTheatrePauseReason reason)
	{
		if (reason == SmallTheatrePauseReason.Story && _pauseReason != SmallTheatrePauseReason.Battle)
		{
			_storyRequestCount++;
		}
		if (!IsPaused)
		{
			_pauseReason = reason;
			_pauseVersion++;
			UISmallTheatre interactTaskUI = ManagerCenter.UI.GetInteractTaskUI<UISmallTheatre>();
			if (_playingCid != 0 && interactTaskUI != null && interactTaskUI.isActive)
			{
				_playingDialogCid = interactTaskUI.CurrentDialogCid;
			}
			ManagerCenter.UI.CloseWindow<UISmallTheatre>();
		}
	}

	public void TryResume(SmallTheatrePauseReason reason)
	{
		if (_pauseReason == reason && (reason != SmallTheatrePauseReason.Story || --_storyRequestCount <= 0))
		{
			_pauseReason = null;
			if (!_resumePending)
			{
				_resumePending = true;
				ResumeQueueAsync().Forget();
			}
		}
	}

	private async UniTask ResumeQueueAsync()
	{
		int version = _lifecycleVersion;
		try
		{
			do
			{
				await UniTask.Yield();
				if (version != _lifecycleVersion || IsPaused)
				{
					return;
				}
			}
			while (_isShowing);
		}
		finally
		{
			if (version == _lifecycleVersion)
			{
				_resumePending = false;
			}
		}
		TryPlayQueue();
	}

	private void TryPlayQueue()
	{
		if (!IsPaused && !_resumePending && !_isShowing && (_playingCid != 0 || _waitingQueue.Count > 0))
		{
			InnerPlay().Forget();
		}
	}

	private bool ClearQueueOnInterrupt(int version, int pauseVersion)
	{
		if (version != _lifecycleVersion || pauseVersion != _pauseVersion || IsPaused)
		{
			return false;
		}
		_waitingQueue.Clear();
		return true;
	}
}
