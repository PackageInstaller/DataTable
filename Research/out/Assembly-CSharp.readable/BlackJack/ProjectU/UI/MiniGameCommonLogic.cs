using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public abstract class MiniGameCommonLogic : UITask
{
	public Action<Vector3, int> ControllerCollectFunc;

	public Action<int> ControllerTick;

	public Action ControllerClearIngredients;

	public GameState m_state;

	public MiniGameCommonContext m_commonCtx = new MiniGameCommonContext();

	private readonly int s_timeCheatingThreshold = 2;

	public MiniGameCommonLogic(string p1)
		: base(p1)
	{
	}

	public void Tick()
	{
		if (m_commonCtx != null)
		{
			m_commonCtx.m_gameCostUnitySeconds += Time.deltaTime;
		}
		switch (m_state)
		{
		case GameState.Running:
			CatchInputToCollect();
			if (ControllerTick != null)
			{
				ControllerTick(m_commonCtx.m_frameCount);
			}
			TickCountDown();
			break;
		case GameState.TimeOut:
			EndGame();
			break;
		default:
			Debug.LogError("MiniGame: m_state is None, not a valid state");
			break;
		case GameState.Pause:
		case GameState.ReadyToStart:
		case GameState.GameEnd:
			break;
		}
	}

	public void TickCountDown()
	{
		m_commonCtx.m_frameCount++;
		float num = (int)m_commonCtx.m_countDownSeconds.Value;
		m_commonCtx.m_countDownSeconds.Value -= Time.deltaTime;
		if (m_commonCtx.m_countDownSeconds.Value <= 0f)
		{
			m_state = GameState.TimeOut;
			return;
		}
		int num2 = (int)m_commonCtx.m_countDownSeconds.Value;
		if (num - (float)num2 == 1f)
		{
			m_commonCtx.m_costTimeSeconds.Value++;
			TickPerSecond(num2, m_commonCtx.m_costTimeSeconds.Value);
		}
	}

	public void CatchInputToCollect()
	{
		bool flag = Input.touchCount > 0;
		bool mouseButtonDown = Input.GetMouseButtonDown(0);
		Vector2 vector;
		if (flag)
		{
			Touch touch = Input.GetTouch(0);
			if (touch.phase != TouchPhase.Began)
			{
				return;
			}
			vector = touch.position;
		}
		else
		{
			if (!mouseButtonDown)
			{
				return;
			}
			vector = Input.mousePosition;
		}
		ControllerCollectFunc(vector, GetPlayerAttackValue());
	}

	public void ForceCloseGame()
	{
		TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_FalseData));
		CloseGameUI();
	}

	public void CloseGameUI()
	{
		m_state = GameState.Pause;
		ControllerClearIngredients();
		ChangeBgmAfterGameClosed();
		Pause();
		ReturnPrevUITask();
		Stop();
	}

	public bool DetectCheating()
	{
		m_commonCtx.m_gameEndTimeStamp = GameStaticVar.gamePlayer._0024PUd();
		double totalSeconds = (m_commonCtx.m_gameEndTimeStamp - m_commonCtx.m_gameStartTimeStamp).TotalSeconds;
		bool flag = totalSeconds >= (double)(m_commonCtx.m_gameCostUnitySeconds + (float)s_timeCheatingThreshold);
		bool flag2 = totalSeconds <= (double)(m_commonCtx.m_gameCostUnitySeconds - (float)s_timeCheatingThreshold);
		Debug.Log($"Start timeStamp : {m_commonCtx.m_gameStartTimeStamp}, End timeStamp : {m_commonCtx.m_gameEndTimeStamp}");
		Debug.Log($"Elapsed Time : {totalSeconds}, unityCostTime : {m_commonCtx.m_gameCostUnitySeconds}");
		Debug.Log($"State After Game End : {m_state}");
		return flag | flag2;
	}

	public abstract void ChangeBgmAfterGameClosed();

	public abstract void LoadAllData();

	public abstract int GetPlayerAttackValue();

	public abstract void TickPerSecond(int p1, int p2);

	public abstract void StartGame();

	public abstract void EndGame();
}
