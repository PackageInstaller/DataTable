using System;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public abstract class UIN_BaseSecSysNoticeItem : UIBaseNode
{
	protected uint _showDelayTimer;

	protected bool _timerStarted;

	protected float _targetMovePosY;

	public bool isExpired { get; protected set; } = true;

	public float height { get; protected set; }

	protected override void OnInit()
	{
		height = transform.sizeDelta.y;
	}

	protected override void OnShow()
	{
		isExpired = false;
	}

	protected override void OnHide()
	{
		BreakAll();
		_targetMovePosY = 0f;
	}

	protected override void OnUpdate(float dt, float unscaledDt)
	{
		Vector2 anchoredPosition = transform.anchoredPosition;
		if (transform.anchoredPosition.y < _targetMovePosY)
		{
			anchoredPosition.y += dt * APIUISecondarySystemNoticePanel.ItemMoveUpSpeed;
		}
		else
		{
			anchoredPosition.y = _targetMovePosY;
		}
		transform.anchoredPosition = anchoredPosition;
		TryStartExpirationTimer();
	}

	protected override void OnDispose()
	{
		height = 0f;
	}

	protected abstract Tween Fade(float endValue, float duration);

	protected void TryStartExpirationTimer()
	{
		if (!_timerStarted && !(transform.anchoredPosition.y < 0f))
		{
			StartExpirationTimer().Forget();
		}
	}

	protected async UniTaskVoid StartExpirationTimer()
	{
		_timerStarted = true;
		_showDelayTimer = ManagerCenter.Timer.StartOneTimer(APIUISecondarySystemNoticePanel.ItemShowDuration);
		try
		{
			await _showDelayTimer.AwaitTimer();
		}
		catch (OperationCanceledException)
		{
			isExpired = true;
			return;
		}
		catch (Exception e)
		{
			isExpired = true;
			LogGame.LogException(e);
			return;
		}
		try
		{
			await DOTween.Sequence().SetLink(transform.gameObject).SetTarget(transform)
				.Append(Fade(0f, APIUISecondarySystemNoticePanel.ItemFadeoutDuration))
				.ToUniTask();
			isExpired = true;
		}
		catch (OperationCanceledException)
		{
			isExpired = true;
		}
		catch (Exception e2)
		{
			isExpired = true;
			LogGame.LogException(e2);
		}
	}

	protected void BreakAll()
	{
		_timerStarted = false;
		if (_showDelayTimer != 0)
		{
			_showDelayTimer.StopTimer();
			_showDelayTimer = 0u;
		}
		transform.DOKill();
		isExpired = true;
	}

	public void MoveUp()
	{
		_targetMovePosY += height;
	}
}
