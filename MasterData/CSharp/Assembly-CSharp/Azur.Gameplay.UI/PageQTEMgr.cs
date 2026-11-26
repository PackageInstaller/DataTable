using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using DG.Tweening;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class PageQTEMgr : IDisposable
{
	private int m_UpdateTimerId = -1;

	private int m_UpdatePointSpeedAnimTimerId = -1;

	private float m_UpdateDeltaTimeMs;

	private float m_preTime;

	private float m_keyPos;

	private float m_QTELineWidth;

	private float m_QTEPointerSpeed;

	private float m_tempPointerSpeed;

	private float m_QTEPointerEndSpeed;

	private bool m_Direction;

	private bool m_startMove;

	private bool m_stopMove;

	private float m_dotweenTime = 0.2f;

	private float m_UpdatePointSpeedAnimTimer = 0.7f;

	private float m_tempPointerSpeedBase = 30f;

	private List<Tween> m_qteMoveSpeedTweens = new List<Tween>();

	private bool canMove
	{
		get
		{
			if (m_startMove)
			{
				return !m_stopMove;
			}
			return false;
		}
	}

	public PageQTEMgr(PageQTELineData param)
	{
		AzurWorld.Instance.PauseWorld();
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnPageQTEMoveStart, OnPageQTEMoveStartCall);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnPageQTEMovePause, OnPageQTEMovePauseCall);
		UIManager.Open<PageQTELine>(param);
		ParseParam(param);
		m_preTime = Time.realtimeSinceStartup;
		TimerMgr.instance.Stop(m_UpdateTimerId);
		m_UpdateTimerId = TimerMgr.instance.Repeat(UpdateKeyPos, m_UpdateDeltaTimeMs);
	}

	private void OnPageQTEMovePauseCall(EWorldEvent id, VarList args)
	{
		m_stopMove = args.GetBool(0);
		if (!m_stopMove)
		{
			m_tempPointerSpeed = m_tempPointerSpeedBase;
			if (m_UpdatePointSpeedAnimTimerId != -1)
			{
				TimerMgr.instance.Stop(m_UpdatePointSpeedAnimTimerId);
				m_UpdatePointSpeedAnimTimerId = -1;
			}
			RemoveTweens();
			DOTween.Kill("QTEMoveSpeedTween");
			m_UpdatePointSpeedAnimTimerId = TimerMgr.instance.Once(OnDelayedStartSpeedTween, m_UpdatePointSpeedAnimTimer);
		}
	}

	private void RemoveTweens()
	{
		foreach (Tween qteMoveSpeedTween in m_qteMoveSpeedTweens)
		{
			qteMoveSpeedTween?.Kill();
		}
		m_qteMoveSpeedTweens.Clear();
	}

	private void OnDelayedStartSpeedTween(float deltaTime)
	{
		Tween tween = DOTween.To(() => m_tempPointerSpeed, (float x) =>
		{
			m_tempPointerSpeed = x;
		}, m_QTEPointerSpeed, m_dotweenTime);
		tween.SetId("QTEMoveSpeedTween");
		m_qteMoveSpeedTweens.Add(tween);
	}

	private void OnPageQTEMoveStartCall(EWorldEvent id, VarList args)
	{
		m_startMove = true;
	}

	private void ParseParam(PageQTELineData param)
	{
		m_keyPos = param.keyStarPos;
		m_QTELineWidth = param.length;
		m_QTEPointerSpeed = param.speedNormal;
		m_tempPointerSpeed = param.speedNormal;
		m_QTEPointerEndSpeed = param.speedEnd;
	}

	private void UpdateKeyPos(float d)
	{
		float num = Time.realtimeSinceStartup - m_preTime;
		if (canMove)
		{
			float num2 = m_tempPointerSpeed * num / m_QTELineWidth;
			if (m_Direction)
			{
				m_keyPos = Mathf.Clamp(m_keyPos + num2, 0f, 1f);
				if (m_keyPos >= 1f)
				{
					m_Direction = !m_Direction;
				}
			}
			else
			{
				m_keyPos = Mathf.Clamp(m_keyPos - num2, 0f, 1f);
				if (m_keyPos <= 0f)
				{
					m_Direction = !m_Direction;
				}
			}
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnPageQTEMoveUpdate, VarList.Get() < m_keyPos);
		}
		m_preTime = Time.realtimeSinceStartup;
	}

	public void Dispose()
	{
		AzurWorld.Instance.ResumeWorld();
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnPageQTEMovePause, OnPageQTEMovePauseCall);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnPageQTEMoveStart, OnPageQTEMoveStartCall);
		RemoveTweens();
		m_UpdatePointSpeedAnimTimerId = -1;
		TimerMgr.instance.Stop(m_UpdateTimerId);
		m_UpdateTimerId = -1;
	}
}
