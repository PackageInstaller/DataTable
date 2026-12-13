using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FishGameContext : Singleton<FishGameContext>
{
	public E_FishGameState m_preFinishGameState;

	public E_FishGameState m_finishGameState;

	public float m_curTime;

	public float m_readyTime;

	public float m_lasTime;

	public List<ConfigDataFishInfo> m_fishLst = new List<ConfigDataFishInfo>();

	public int m_score;

	public float m_fishValTime;

	public int m_fishValScore;

	public FishStatus GetFishStatus { get; set; }

	public ConfigDataFishGameInfo FishGameInfo { get; private set; }

	public ConfigDataFishLevelInfo FishLevelConf { get; private set; }

	public ConfigDataFishMapInfo FishMapConf { get; private set; }

	public void StartGame(int _1)
	{
		m_curTime = 0f;
		m_fishLst.Clear();
		m_score = 0;
		m_readyTime = 3f;
		FishLevelConf = ConfigDataLoader.Instance.GetConfigDataFishLevelInfo(_1);
		FishMapConf = ConfigDataLoader.Instance.GetConfigDataFishMapInfo(FishLevelConf.MapId);
		Singleton<TickManager>.Instance.RegisterGlobalTick(OnTick);
		m_lasTime = FishLevelConf.LimitTime;
		SetState(E_FishGameState.Ready);
		GetFishStatus = FishStatus.Normal;
		m_fishValTime = 0f;
		m_fishValScore = 0;
	}

	public void EndGame(bool _1)
	{
		GetFishStatus = FishStatus.Normal;
		if (_1)
		{
			StartFinishNetTask(m_fishLst, m_score, FishLevelConf.ID, null);
		}
		else
		{
			UIUtility.StopUITask(typeof(MiniFishGameUITask).Name);
		}
		m_fishValTime = 0f;
		m_fishValScore = 0;
		m_curTime = 0f;
		m_fishLst.Clear();
		m_score = 0;
		m_readyTime = 0f;
		SetState(E_FishGameState.End);
		Singleton<TickManager>.Instance.UnregisterGlobalTick(OnTick);
	}

	public void PauseGame()
	{
		SetState(E_FishGameState.Pause);
	}

	public void ResumeGame()
	{
		SetState(m_preFinishGameState);
	}

	public void AddFish(ConfigDataFishInfo _1)
	{
		m_fishLst.Add(_1);
		m_score += _1.Score;
		if (FishLevelConf.FishScore > 0)
		{
			m_fishValScore += _1.Score;
			if (m_fishValScore >= FishLevelConf.FishScore && GetFishStatus != FishStatus.FishPower)
			{
				SetFishGetState(FishStatus.FishPower);
				Singleton<EventManager>.Instance._0024RNb(EventID.Fish_GetState_Chg);
			}
		}
	}

	private void SetFishGetState(FishStatus _1)
	{
		GetFishStatus = _1;
		Singleton<EventManager>.Instance._0024sNb(EventID.Fish_GetState_Chg, GetFishStatus);
		Debug.Log($"[FishGameContext] GetFishStatus State From {GetFishStatus} ");
		if (_1 == FishStatus.Normal)
		{
			m_fishValScore = 0;
		}
	}

	public void SetState(E_FishGameState _1)
	{
		if (m_finishGameState != _1)
		{
			m_preFinishGameState = m_finishGameState;
			m_finishGameState = _1;
			Singleton<EventManager>.Instance._0024sNb(EventID.Fish_State_Change, m_finishGameState);
			Debug.Log($"[FishGameContext] Change State From {m_finishGameState} ");
		}
	}

	public void StartFinishNetTask(List<ConfigDataFishInfo> _1, int _1, int _1, Action<bool> _1)
	{
		List<int> fishIds = new List<int>();
		foreach (ConfigDataFishInfo item in _1)
		{
			fishIds.Add(item.ID);
		}
		GetFishNetTask getFishNetTask = new GetFishNetTask(_1, m_score, fishIds);
		getFishNetTask.EventOnStop += (Task task) =>
		{
			GetFishNetTask getFishNetTask2 = task as GetFishNetTask;
			if (getFishNetTask2.Result == 0)
			{
				MiniFishGameResultUITask.StartTask(_1, _1, fishIds, () =>
				{
					UIUtility.StopUITask(typeof(MiniFishMainUITask).Name);
					UIUtility.StopUITask(typeof(MiniFishGameUITask).Name);
					UIUtility.UITaskLoadAllResCompleted(typeof(MiniFishGameResultUITask));
				});
				if (_1 != null)
				{
					_1(obj: true);
				}
			}
			else
			{
				fishIds.Clear();
				MiniFishGameResultUITask.StartTask(_1, 0, fishIds, () =>
				{
					UIUtility.StopUITask(typeof(MiniFishMainUITask).Name);
					UIUtility.StopUITask(typeof(MiniFishGameUITask).Name);
					UIUtility.UITaskLoadAllResCompleted(typeof(MiniFishGameResultUITask));
				});
				if (_1 != null)
				{
					_1(obj: false);
				}
				CommonUtility.ShowErrorCodeStringInfo(getFishNetTask2.Result);
			}
		};
		getFishNetTask.Start();
	}

	public E_FishGameState GetCurrentState()
	{
		return m_finishGameState;
	}

	public float GetLeftTime()
	{
		return m_lasTime - m_curTime;
	}

	protected override void Init()
	{
		m_finishGameState = E_FishGameState.None;
		FishGameInfo = ConfigDataLoader.Instance.GetConfigDataFishGameInfo(1);
		m_score = 0;
		m_curTime = 0f;
		m_readyTime = 3f;
	}

	protected override void UnInit()
	{
		m_finishGameState = E_FishGameState.None;
		m_readyTime = 0f;
		m_curTime = 3f;
	}

	private void OnTick(float _1)
	{
		_1 = Time.unscaledDeltaTime;
		if (Singleton<GuideManager>.HasInstance && Singleton<GuideManager>.Instance.isGuiding)
		{
			return;
		}
		if (m_finishGameState == E_FishGameState.Running || m_finishGameState == E_FishGameState.Fishing)
		{
			m_curTime += _1;
			if (m_curTime >= m_lasTime)
			{
				EndGame(_1: true);
			}
			else if (GetFishStatus == FishStatus.FishPower)
			{
				m_fishValTime += _1;
				if (m_fishValTime >= (float)FishLevelConf.FishScoreTime)
				{
					m_fishValTime = 0f;
					SetFishGetState(FishStatus.Normal);
				}
			}
		}
		else if (m_finishGameState == E_FishGameState.Ready)
		{
			m_readyTime -= _1;
			if (m_readyTime <= 0f)
			{
				SetState(E_FishGameState.Running);
				m_readyTime = 0f;
			}
		}
	}
}
