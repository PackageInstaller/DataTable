using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIGirlMemoryEntity : Entity
{
	public UIGirlMemoryBook book;

	public UIGirlMemoryTable table;

	private Action<int> _onBookItemClicked;

	private Action<int> _onTableItemClicked;

	private float _curAlpha = 1f;

	private float _targetAlpha = 1f;

	private float _fadeSpeed;

	private bool _isFadingAlpha;

	public void Pause()
	{
		book?.Pause();
	}

	public void Resume()
	{
		book?.Resume();
	}

	public void EvaluateTimelineEnd()
	{
		book?.EvaluateTimelineEnd();
	}

	public void PrepareTimeline()
	{
		book?.PrepareTimeline();
	}

	public UniTask PlayPreparedTimeline(CancellationToken token = default(CancellationToken))
	{
		return book?.PlayPreparedTimeline(token) ?? UniTask.CompletedTask;
	}

	public void PrepareEntryAnimation(bool showEnd)
	{
		book?.PrepareEntryAnimation(showEnd);
	}

	public UniTask PlayEntryAnimationAsync(CancellationToken token)
	{
		return book?.PlayEntryAnimationAsync(token) ?? UniTask.CompletedTask;
	}

	public void StopEntryAnimation()
	{
		book?.StopEntryAnimation();
	}

	public UniTask PlayFadeIn()
	{
		SetFadeAlpha(0f);
		FadeToAlpha(1f, 0.3f);
		return UniTask.CompletedTask;
	}

	public UniTask PlayFadeOut()
	{
		SetFadeAlpha(1f);
		FadeToAlpha(0f, 0.3f);
		return UniTask.CompletedTask;
	}

	public void SetFadeAlpha(float alpha)
	{
		_curAlpha = alpha;
		_targetAlpha = alpha;
		_fadeSpeed = 0f;
		ApplyFadeAlpha(alpha);
	}

	private void FadeToAlpha(float alpha, float duration)
	{
		_targetAlpha = alpha;
		if (duration <= 0f)
		{
			SetFadeAlpha(alpha);
			return;
		}
		_fadeSpeed = Mathf.Abs(_targetAlpha - _curAlpha) / duration;
		if (!_isFadingAlpha)
		{
			FadeAlphaAsync().Forget();
		}
	}

	private void ApplyFadeAlpha(float alpha)
	{
		if (book != null)
		{
			book.SetAlpha(alpha);
		}
		if (table != null)
		{
			table.SetAlpha(alpha);
		}
	}

	private async UniTaskVoid FadeAlphaAsync()
	{
		_isFadingAlpha = true;
		try
		{
			while (this != null && gameObject != null && !Mathf.Approximately(_curAlpha, _targetAlpha))
			{
				_curAlpha = Mathf.MoveTowards(_curAlpha, _targetAlpha, _fadeSpeed * Time.unscaledDeltaTime);
				ApplyFadeAlpha(_curAlpha);
				await UniTask.Yield();
			}
		}
		finally
		{
			_isFadingAlpha = false;
		}
	}

	public void RegisterBookItemClicked(Action<int> onItemClicked)
	{
		_onBookItemClicked = (Action<int>)Delegate.Combine(_onBookItemClicked, onItemClicked);
	}

	public void UnRegisterBookItemClicked(Action<int> onItemClicked)
	{
		_onBookItemClicked = (Action<int>)Delegate.Remove(_onBookItemClicked, onItemClicked);
	}

	public void RegisterTableItemClicked(Action<int> onItemClicked)
	{
		_onTableItemClicked = (Action<int>)Delegate.Combine(_onTableItemClicked, onItemClicked);
	}

	public void UnRegisterTableItemClicked(Action<int> onItemClicked)
	{
		_onTableItemClicked = (Action<int>)Delegate.Remove(_onTableItemClicked, onItemClicked);
	}

	public void RegisterStageSignalReceived(Action onSignal)
	{
		book?.RegisterStageSignalReceived(onSignal);
	}

	public void UnRegisterStageSignalReceived(Action onSignal)
	{
		book?.UnRegisterStageSignalReceived(onSignal);
	}

	private void OnBookItemClicked(int index)
	{
		_onBookItemClicked?.Invoke(index);
	}

	private void OnTableItemClicked(int chapterId)
	{
		_onTableItemClicked?.Invoke(chapterId);
	}

	public override void OnLoadComplete()
	{
		base.OnLoadComplete();
		book = gameObject.GetComponent<UIGirlMemoryBook>();
		table = gameObject.GetComponent<UIGirlMemoryTable>();
		book?.UnRegisterItemClicked(OnBookItemClicked);
		book?.RegisterItemClicked(OnBookItemClicked);
		table?.UnRegisterItemClicked(OnTableItemClicked);
		table?.RegisterItemClicked(OnTableItemClicked);
	}

	public override void OnGetFromPool()
	{
		base.OnGetFromPool();
		UIGirlMemoryDissolveUtil.ResetThreshold(gameObject);
		book?.RegisterItemClicked(OnBookItemClicked);
		table?.RegisterItemClicked(OnTableItemClicked);
	}

	public override void OnPutBackToPool()
	{
		base.OnPutBackToPool();
		UIGirlMemoryDissolveUtil.ResetThreshold(gameObject);
		book?.UnRegisterItemClicked(OnBookItemClicked);
		table?.UnRegisterItemClicked(OnTableItemClicked);
	}

	public override void OnReset()
	{
		base.OnReset();
		book = null;
		table = null;
		_onBookItemClicked = null;
		_onTableItemClicked = null;
		_fadeSpeed = 0f;
	}
}
