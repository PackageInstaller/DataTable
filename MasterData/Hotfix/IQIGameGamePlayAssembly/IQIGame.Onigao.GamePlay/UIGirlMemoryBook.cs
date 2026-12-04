using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace IQIGame.Onigao.GamePlay;

public class UIGirlMemoryBook : MonoBehaviour
{
	private const int Item1AnimationFallbackDelaySeconds = 3;

	private const float AnimationCompletionTolerance = 0.0001f;

	public PlayableDirector playableDirector;

	public Animator commonAnimator;

	public List<UIGirlMemoryBookItem> items = new List<UIGirlMemoryBookItem>();

	public ExSignalReceiverBinding receiver;

	public ExButton btnBg;

	public Animation entryAnimation;

	private bool _autoPause;

	private Action<int> _onItemClicked;

	private Action _onStageSignalReceived;

	private CancellationTokenSource _playCancel;

	private bool _isPlaying;

	private CanvasGroup _canvasGroup;

	private readonly List<Animation> _itemAnimations = new List<Animation>();

	private int _playingItemIndex = -1;

	private bool _isEntryAnimationPlaying;

	public bool IsEntryAnimationPlaying => _isEntryAnimationPlaying;

	public bool IsItemAppearanceAnimationPlaying
	{
		get
		{
			for (int i = 0; i < _itemAnimations.Count; i++)
			{
				Animation animation = _itemAnimations.get_Item(i);
				if ((bool)animation && animation.isActiveAndEnabled && animation.isPlaying)
				{
					return true;
				}
			}
			return false;
		}
	}

	private void Awake()
	{
		for (int i = 0; i < items.Count; i++)
		{
			int index = i;
			items.get_Item(i).RegisterOnClick(() =>
			{
				_onItemClicked?.Invoke(index);
			});
		}
		receiver.RegisterAction(string.Empty, OnSignalReceived);
		btnBg.onClick.AddListener(OnBtnBgClick);
		_canvasGroup = GetComponent<CanvasGroup>();
		CacheItemAnimations();
		PrepareTimelineAsset();
	}

	private void OnDestroy()
	{
		StopEntryAnimation();
		StopCurrentItemState(completed: false);
		for (int i = 0; i < items.Count; i++)
		{
			items.get_Item(i).ClearRegister();
		}
		receiver.UnRegisterAction(string.Empty, OnSignalReceived);
		btnBg.onClick.RemoveListener(OnBtnBgClick);
		_onItemClicked = null;
		_onStageSignalReceived = null;
	}

	public void RegisterItemClicked(Action<int> onClicked)
	{
		_onItemClicked = (Action<int>)Delegate.Combine(_onItemClicked, onClicked);
	}

	public void UnRegisterItemClicked(Action<int> onClicked)
	{
		_onItemClicked = (Action<int>)Delegate.Remove(_onItemClicked, onClicked);
	}

	public void RegisterStageSignalReceived(Action onSignal)
	{
		_onStageSignalReceived = (Action)Delegate.Combine(_onStageSignalReceived, onSignal);
	}

	public void UnRegisterStageSignalReceived(Action onSignal)
	{
		_onStageSignalReceived = (Action)Delegate.Remove(_onStageSignalReceived, onSignal);
	}

	public async UniTask Play(bool autoNext)
	{
		_playCancel?.Cancel();
		_playCancel?.Dispose();
		_autoPause = !autoNext;
		CancellationTokenSource rPlayCancel = (_playCancel = new CancellationTokenSource());
		_isPlaying = true;
		try
		{
			await playableDirector.PlayAsync(null, unscaleTime: false, startWithCurrent: false, rPlayCancel.Token, timeout: false);
		}
		finally
		{
			if (_playCancel == rPlayCancel)
			{
				_isPlaying = false;
				_autoPause = true;
				_playCancel = null;
				rPlayCancel.Dispose();
			}
		}
	}

	public void Pause()
	{
		if ((bool)playableDirector)
		{
			playableDirector.Pause();
		}
		_isPlaying = false;
	}

	public void Resume()
	{
		if ((bool)playableDirector)
		{
			playableDirector.Resume();
		}
		_isPlaying = true;
	}

	public void Stop()
	{
		CancellationTokenSource playCancel = _playCancel;
		_playCancel = null;
		playCancel?.Cancel();
		playCancel?.Dispose();
		if ((bool)playableDirector)
		{
			playableDirector.Pause();
		}
		_isPlaying = false;
		_autoPause = true;
		StopCurrentItemState(completed: false);
	}

	public void PrepareTimeline()
	{
		if ((bool)playableDirector && !(playableDirector.playableAsset == null))
		{
			Stop();
			ResetItemPlaybackEffects();
			SampleItemAnimations(toEnd: false);
			playableDirector.time = 0.0;
			playableDirector.Evaluate();
			PlayActiveItemAnimations();
		}
	}

	public async UniTask PlayPreparedTimeline(CancellationToken token = default(CancellationToken))
	{
		if ((bool)playableDirector && !(playableDirector.playableAsset == null))
		{
			await UniTask.NextFrame(PlayerLoopTiming.LastPostLateUpdate, token);
			if (!token.IsCancellationRequested && (bool)playableDirector && !(playableDirector.playableAsset == null))
			{
				await Play(autoNext: true);
			}
		}
	}

	public void PrepareEntryAnimation(bool showEnd)
	{
		if ((bool)entryAnimation && !(entryAnimation.clip == null))
		{
			entryAnimation.Stop();
			entryAnimation.clip.SampleAnimation(entryAnimation.gameObject, showEnd ? entryAnimation.clip.length : 0f);
		}
	}

	public async UniTask PlayEntryAnimationAsync(CancellationToken token)
	{
		_isEntryAnimationPlaying = true;
		try
		{
			if (!entryAnimation || entryAnimation.clip == null)
			{
				await WaitForItem1AnimationAsync(token);
				return;
			}
			AnimationClip clip = entryAnimation.clip;
			AnimationState animationState = entryAnimation.get_Item(clip.name);
			if (animationState == null)
			{
				LogGame.LogError("有声书入口动画缺少AnimationState，clip=" + clip.name + ", object=" + name);
				await WaitForItem1AnimationAsync(token);
				return;
			}
			PrepareEntryAnimation(showEnd: false);
			animationState.wrapMode = WrapMode.Once;
			animationState.time = 0f;
			if (!entryAnimation.Play(animationState.name))
			{
				LogGame.LogError("有声书入口动画启动失败，clip=" + clip.name + ", object=" + name);
				await WaitForItem1AnimationAsync(token);
				return;
			}
			await WaitForItem1AnimationAsync(token);
			if ((bool)entryAnimation)
			{
			}
		}
		catch (OperationCanceledException)
		{
			StopEntryAnimation();
			PrepareEntryAnimation(showEnd: false);
			throw;
		}
		finally
		{
			_isEntryAnimationPlaying = false;
		}
	}

	private async UniTask WaitForItem1AnimationAsync(CancellationToken token)
	{
		Animation rItemAnimation = GetItem1Animation();
		if (!rItemAnimation || !rItemAnimation.isActiveAndEnabled || rItemAnimation.clip == null)
		{
			await WaitForItem1AnimationFallbackAsync(token);
			return;
		}
		AnimationClip rClip = rItemAnimation.clip;
		AnimationState rState = rItemAnimation.get_Item(rClip.name);
		if (rState == null || rClip.length <= 0f)
		{
			await WaitForItem1AnimationFallbackAsync(token);
		}
		else if (!rItemAnimation.isPlaying)
		{
			if (!(rState.time >= rClip.length - 0.0001f))
			{
				await WaitForItem1AnimationFallbackAsync(token);
			}
		}
		else
		{
			await UniTask.WaitUntil(() => !rItemAnimation || !rItemAnimation.isPlaying || rState.time >= rClip.length - 0.0001f, PlayerLoopTiming.Update, token);
		}
	}

	private Animation GetItem1Animation()
	{
		if (items == null || items.Count == 0 || !items.get_Item(0))
		{
			return null;
		}
		return items.get_Item(0).GetComponent<Animation>();
	}

	private async UniTask WaitForItem1AnimationFallbackAsync(CancellationToken token)
	{
		await UniTask.Delay(TimeSpan.FromSeconds(3.0), ignoreTimeScale: false, PlayerLoopTiming.Update, token);
	}

	public void StopEntryAnimation()
	{
		_isEntryAnimationPlaying = false;
		if ((bool)entryAnimation)
		{
			entryAnimation.Stop();
		}
	}

	public void EvaluateTimelineEnd()
	{
		if (!playableDirector || playableDirector.playableAsset == null)
		{
			PrepareEntryAnimation(showEnd: true);
			return;
		}
		playableDirector.time = playableDirector.playableAsset.duration;
		playableDirector.Evaluate();
		Pause();
		SampleItemAnimations(toEnd: true);
		ResetItemPlaybackEffects();
		SampleItemAnimations(toEnd: false);
		PlayActiveItemAnimations();
		PrepareEntryAnimation(showEnd: true);
	}

	public void SetAlpha(float alpha)
	{
		GetOrCreateCanvasGroup().alpha = alpha;
	}

	public void PlayItemState(int index, bool hasCvAudio)
	{
		bool flag = _playingItemIndex == index;
		if (flag)
		{
			ResetCommonAnimation();
		}
		else
		{
			StopCurrentItemState(completed: false);
		}
		if (index < 0 || index >= items.Count)
		{
			return;
		}
		UIGirlMemoryBookItem uIGirlMemoryBookItem = items.get_Item(index);
		if ((bool)uIGirlMemoryBookItem)
		{
			PlayCommonAnimation(uIGirlMemoryBookItem);
			if (flag)
			{
				uIGirlMemoryBookItem.RestartItemEffects(hasCvAudio);
			}
			else
			{
				uIGirlMemoryBookItem.PlayItemEffects(hasCvAudio);
			}
			_playingItemIndex = index;
		}
	}

	public void PlayTimelineItemEffects(int index, bool hasCvAudio)
	{
		if (_playingItemIndex == index)
		{
			return;
		}
		StopCurrentItemState(completed: true);
		if (index >= 0 && index < items.Count)
		{
			UIGirlMemoryBookItem uIGirlMemoryBookItem = items.get_Item(index);
			if ((bool)uIGirlMemoryBookItem)
			{
				PlayCommonAnimation(uIGirlMemoryBookItem);
				uIGirlMemoryBookItem.PlayItemEffects(hasCvAudio);
				_playingItemIndex = index;
			}
		}
	}

	public void StopCurrentItemState(bool completed)
	{
		ResetCommonAnimation();
		if (_playingItemIndex >= 0 && _playingItemIndex < items.Count)
		{
			UIGirlMemoryBookItem uIGirlMemoryBookItem = items.get_Item(_playingItemIndex);
			if ((bool)uIGirlMemoryBookItem)
			{
				uIGirlMemoryBookItem.StopItemEffects(completed);
			}
		}
		_playingItemIndex = -1;
	}

	public void StopItemState(int index, bool completed)
	{
		if (_playingItemIndex == index)
		{
			StopCurrentItemState(completed);
		}
	}

	public void ResetItemPlaybackEffects()
	{
		StopCurrentItemState(completed: false);
		for (int i = 0; i < items.Count; i++)
		{
			items.get_Item(i)?.ResetItemEffects();
		}
	}

	private void PlayCommonAnimation(UIGirlMemoryBookItem item)
	{
		if ((bool)commonAnimator && (bool)item && (bool)item.commonAnimationClip && commonAnimator.isActiveAndEnabled && !(commonAnimator.runtimeAnimatorController == null))
		{
			int num = Animator.StringToHash("Base Layer." + item.commonAnimationClip.name);
			if (commonAnimator.HasState(0, num))
			{
				commonAnimator.Play(num, 0, 0f);
				commonAnimator.Update(0f);
			}
		}
	}

	private void ResetCommonAnimation()
	{
		if ((bool)commonAnimator && commonAnimator.isActiveAndEnabled)
		{
			commonAnimator.Rebind();
			commonAnimator.Update(0f);
		}
	}

	private void OnSignalReceived(ExSignalReceiverBinding receiver, ExSignalEmitter maker)
	{
		if (_autoPause && (bool)playableDirector)
		{
			playableDirector.Pause();
		}
		_onStageSignalReceived?.Invoke();
	}

	private void OnBtnBgClick()
	{
		if (_isPlaying)
		{
			Resume();
		}
	}

	private CanvasGroup GetOrCreateCanvasGroup()
	{
		if (_canvasGroup == null)
		{
			_canvasGroup = GetComponent<CanvasGroup>();
			if (_canvasGroup == null)
			{
				_canvasGroup = gameObject.AddComponent<CanvasGroup>();
			}
		}
		return _canvasGroup;
	}

	private void CacheItemAnimations()
	{
		_itemAnimations.Clear();
		for (int i = 0; i < items.Count; i++)
		{
			UIGirlMemoryBookItem uIGirlMemoryBookItem = items.get_Item(i);
			if (!uIGirlMemoryBookItem)
			{
				continue;
			}
			Animation[] componentsInChildren = uIGirlMemoryBookItem.GetComponentsInChildren<Animation>(includeInactive: true);
			foreach (Animation animation in componentsInChildren)
			{
				if ((bool)animation && !uIGirlMemoryBookItem.IsItemPlaybackAnimation(animation) && !_itemAnimations.Contains(animation))
				{
					_itemAnimations.Add(animation);
				}
			}
		}
	}

	private void SampleItemAnimations(bool toEnd)
	{
		for (int i = 0; i < _itemAnimations.Count; i++)
		{
			Animation animation = _itemAnimations.get_Item(i);
			if ((bool)animation && !(animation.clip == null))
			{
				animation.Stop();
				animation.clip.SampleAnimation(animation.gameObject, toEnd ? animation.clip.length : 0f);
			}
		}
	}

	private void PlayActiveItemAnimations()
	{
		for (int i = 0; i < _itemAnimations.Count; i++)
		{
			Animation animation = _itemAnimations.get_Item(i);
			if ((bool)animation && animation.gameObject.activeInHierarchy)
			{
				animation.Play();
			}
		}
	}

	private void PrepareTimelineAsset()
	{
		if (!playableDirector)
		{
			return;
		}
		TimelineAsset timelineAsset = playableDirector.playableAsset as TimelineAsset;
		if (timelineAsset == null)
		{
			return;
		}
		List<PlayableBinding> list = ListPool<PlayableBinding>.Get();
		timelineAsset.GetOutputs(includeMarkerTrack: false, list);
		foreach (PlayableBinding item in list)
		{
			UnityEngine.Object sourceObject = item.sourceObject;
			if (!(sourceObject == null) && sourceObject is ExSignalBindingTrack key && playableDirector.GetGenericBinding(key) == null)
			{
				playableDirector.SetGenericBinding(key, receiver);
			}
		}
		ListPool<PlayableBinding>.Put(list);
	}
}
