using System;
using System.Collections.Generic;
using System.Threading;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_MemoryBook : UIBaseNode
{
	protected class UIB_UIN_MemoryBook
	{
		public RectTransform panel_Book { get; protected set; }

		public GameObject bookControl { get; protected set; }

		public ExButton button_PlayBook { get; protected set; }

		public ExButton button_StopBook { get; protected set; }

		public ExImage img_PlayBook { get; protected set; }

		public ExImage img_StopBook { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<RectTransform>("panel_Book", out var value);
			panel_Book = value;
			__binding.TryGetVariableValue<GameObject>("bookControl", out var value2);
			bookControl = value2;
			__binding.TryGetVariableValue<ExButton>("button_PlayBook", out var value3);
			button_PlayBook = value3;
			__binding.TryGetVariableValue<ExButton>("button_StopBook", out var value4);
			button_StopBook = value4;
			__binding.TryGetVariableValue<ExImage>("img_PlayBook", out var value5);
			img_PlayBook = value5;
			__binding.TryGetVariableValue<ExImage>("img_StopBook", out var value6);
			img_StopBook = value6;
		}
	}

	private UIGirlMemoryEntity curBookEntity;

	private UIGirlMemory.ChapterData _chapter;

	private int _bookPage = -1;

	private AudioPlayback _curBookAudio;

	private UniTaskCompletionSource _curBookAudioCompletion;

	private bool _autoPlayingBook;

	private CancellationTokenSource _bookPlayCts;

	private int _manualPlaybackVersion;

	private int _curAudioIndex = -1;

	private IReadOnlyList<int> _curPageCvList;

	private UIGirlMemoryEntity _curPageCvListEntity;

	private UIGirlMemoryBook _curAudioBook;

	private int _curAudioItemIndex = -1;

	private bool _isCurrentPageTimelineComplete;

	protected UIB_UIN_MemoryBook ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	public bool HasBookEntity => curBookEntity != null;

	public int CurPage => _bookPage;

	public int PageCount => _chapter?.memoryBooks.Count ?? 0;

	public bool IsAutoPlaying => _autoPlayingBook;

	private AudioPlayback CurBookAudio => _curBookAudio;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_MemoryBook();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		Clear();
	}

	protected override void AddUGUIListener()
	{
		ui.button_PlayBook.onClick.AddListener(OnBtnPlayBook_Clicked);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public async UniTask ShowChapter(UIGirlMemory.ChapterData chapter, bool autoPlay, bool fadeIn = false)
	{
		Clear();
		_chapter = chapter;
		UIGirlMemoryDissolveUtil.ResetThreshold(gameObject);
		Show();
		SetPlayBookButtonVisible(visible: false);
		if (_chapter != null)
		{
			SetImageSprite(ui.img_PlayBook, APIUIGirlMemory.GetPlayBookSpritePath(_chapter.cfg.SoulId));
			SetImageSprite(ui.img_StopBook, APIUIGirlMemory.GetStopBookSpritePath(_chapter.cfg.SoulId));
		}
		if ((bool)ui.button_StopBook)
		{
			ui.button_StopBook.gameObject.SetActive(value: false);
		}
		if ((bool)ui.bookControl)
		{
			ui.bookControl.SetActive(!autoPlay);
		}
		if (!autoPlay)
		{
			await ShowPage(0, showPageEnd: true, fadeIn);
			if (isActive && ui != null)
			{
				SetPlayBookButtonVisible(visible: true);
			}
			return;
		}
		await UniTask.WaitUntil(() => !isActive || !Singleton<PopUpUIModule>.Instance.hasPopUpUI);
		await ShowPage(0, showPageEnd: false, fadeIn);
		if (isActive && ui != null)
		{
			PlayCurrentPageFromStart().Forget();
		}
	}

	public async UniTask ShowPage(int page, bool showPageEnd = true, bool fadeIn = false)
	{
		if (_chapter == null)
		{
			return;
		}
		_isCurrentPageTimelineComplete = showPageEnd;
		string memoryBookPath = _chapter.GetMemoryBookPath(page);
		if (string.IsNullOrEmpty(memoryBookPath))
		{
			return;
		}
		ClearCurBookEntity();
		UIGirlMemoryDissolveUtil.ResetThreshold(gameObject);
		if (!(ManagerCenter.Entity.Get(memoryBookPath, 20) is UIGirlMemoryEntity rEntity))
		{
			return;
		}
		curBookEntity = rEntity;
		_bookPage = page;
		SetPlayBookButtonVisible(visible: false);
		EntityLoadState entityLoadState = await rEntity.Load();
		if (!isActive || ui == null || curBookEntity != rEntity || entityLoadState == EntityLoadState.Error)
		{
			if (curBookEntity == rEntity)
			{
				FreeBookEntity();
			}
			return;
		}
		_curPageCvList = GetPageCvList(page);
		_curPageCvListEntity = rEntity;
		rEntity.transform.SetParent(ui.panel_Book, worldPositionStays: false);
		rEntity.RegisterBookItemClicked(OnBookItem_Clicked);
		rEntity.SetFadeAlpha(1f);
		if (showPageEnd)
		{
			rEntity.EvaluateTimelineEnd();
		}
		else
		{
			rEntity.PrepareEntryAnimation(showEnd: false);
		}
		if (fadeIn)
		{
			await rEntity.PlayFadeIn();
		}
		SetPlayBookButtonVisible(showPageEnd);
	}

	public UniTask PlayFadeOut()
	{
		return curBookEntity?.PlayFadeOut() ?? UniTask.CompletedTask;
	}

	public void Clear()
	{
		StopBookPlayback();
		FreeBookEntity();
		_chapter = null;
		_bookPage = -1;
		_autoPlayingBook = false;
		_isCurrentPageTimelineComplete = false;
	}

	public void StopAudio(bool stopItemState = true)
	{
		AudioPlayback curBookAudio = _curBookAudio;
		UIGirlMemoryBook uIGirlMemoryBook = _curAudioBook ?? curBookEntity?.book;
		_curBookAudio = null;
		_curBookAudioCompletion = null;
		_curAudioBook = null;
		_curAudioItemIndex = -1;
		if (curBookAudio != null)
		{
			ManagerCenter.Audio.StopAudioByBack(curBookAudio);
		}
		if (stopItemState)
		{
			uIGirlMemoryBook?.StopCurrentItemState(completed: false);
		}
	}

	public void StopPlaybackForTurn()
	{
		StopBookPlayback();
		if (isActive && ui != null)
		{
			SetPlayBookButtonVisible(visible: true);
			if ((bool)ui.button_StopBook)
			{
				ui.button_StopBook.gameObject.SetActive(value: false);
			}
		}
	}

	private void ClearCurBookEntity()
	{
		StopCurrentBookEntityPlayback();
		FreeBookEntity();
		StopAudio();
		_curPageCvList = null;
		_curPageCvListEntity = null;
		_curAudioIndex = -1;
	}

	private bool IsBookPlaybackValid(UIGirlMemoryEntity entity)
	{
		if (isActive && ui != null && entity != null && curBookEntity == entity && entity.book != null)
		{
			return _curPageCvListEntity == entity;
		}
		return false;
	}

	private IReadOnlyList<int> GetPageCvList(int page)
	{
		if (_chapter == null || _chapter.cfg == null || _chapter.cfg.MemoryBookCVId == null || page < 0 || page >= _chapter.cfg.MemoryBookCVId.Count)
		{
			return Array.Empty<int>();
		}
		return _chapter.cfg.MemoryBookCVId.get_Item(page) ?? Array.Empty<int>();
	}

	private bool HasCurrentPageCv()
	{
		IReadOnlyList<int> pageCvList = GetPageCvList(_bookPage);
		if (pageCvList != null)
		{
			return pageCvList.Count > 0;
		}
		return false;
	}

	private void SetPlayBookButtonVisible(bool visible)
	{
		if (ui != null && (bool)ui.button_PlayBook)
		{
			ui.button_PlayBook.gameObject.SetActive(visible && HasCurrentPageCv());
		}
	}

	private void StopBookPlayback()
	{
		StopCurrentPagePlayback();
		_curPageCvList = null;
		_curPageCvListEntity = null;
	}

	private void StopCurrentPagePlayback()
	{
		_manualPlaybackVersion++;
		_bookPlayCts?.Cancel();
		_bookPlayCts?.Dispose();
		_bookPlayCts = null;
		StopCurrentBookEntityPlayback();
		_curAudioIndex = -1;
		_autoPlayingBook = false;
	}

	private void StopCurrentBookEntityPlayback()
	{
		StopAudio();
		curBookEntity?.UnRegisterStageSignalReceived(OnStageSignalReceived);
		curBookEntity?.StopEntryAnimation();
		curBookEntity?.book?.Stop();
	}

	private async UniTask PlayCurrentPageBySignalAsync(CancellationToken token)
	{
		_curAudioIndex = 0;
		_isCurrentPageTimelineComplete = false;
		UIGirlMemoryEntity rEntity = curBookEntity;
		if (token.IsCancellationRequested || !IsBookPlaybackValid(rEntity))
		{
			return;
		}
		rEntity.PrepareTimeline();
		await rEntity.PlayEntryAnimationAsync(token);
		if (token.IsCancellationRequested || !IsBookPlaybackValid(rEntity))
		{
			return;
		}
		rEntity.RegisterStageSignalReceived(OnStageSignalReceived);
		try
		{
			UniTask uniTask = rEntity.PlayPreparedTimeline(token);
			PlayCurrentAudio(playTimelineItemEffects: true);
			await uniTask;
			if (!token.IsCancellationRequested && IsBookPlaybackValid(rEntity))
			{
				rEntity.book?.StopCurrentItemState(completed: true);
				await PlayRemainingAudioAsync(token, rEntity);
				if (!token.IsCancellationRequested && IsBookPlaybackValid(rEntity))
				{
					_isCurrentPageTimelineComplete = true;
				}
			}
		}
		finally
		{
			rEntity.UnRegisterStageSignalReceived(OnStageSignalReceived);
		}
	}

	private async UniTaskVoid PlayCurrentPageFromStart()
	{
		StopCurrentPagePlayback();
		CancellationTokenSource rPlayCts = (_bookPlayCts = new CancellationTokenSource());
		_autoPlayingBook = true;
		if (isActive && ui != null)
		{
			if ((bool)ui.button_PlayBook)
			{
				ui.button_PlayBook.gameObject.SetActive(value: false);
			}
			if ((bool)ui.button_StopBook)
			{
				ui.button_StopBook.gameObject.SetActive(value: false);
			}
		}
		try
		{
			await PlayCurrentPageBySignalAsync(rPlayCts.Token);
		}
		catch (OperationCanceledException)
		{
		}
		finally
		{
			if (_bookPlayCts == rPlayCts)
			{
				_bookPlayCts = null;
				rPlayCts.Dispose();
				_autoPlayingBook = false;
				if (isActive && ui != null)
				{
					if ((bool)ui.bookControl)
					{
						ui.bookControl.SetActive(value: true);
					}
					SetPlayBookButtonVisible(visible: true);
					if ((bool)ui.button_StopBook)
					{
						ui.button_StopBook.gameObject.SetActive(value: false);
					}
				}
			}
		}
	}

	private void OnStageSignalReceived()
	{
		CancellationTokenSource bookPlayCts = _bookPlayCts;
		if (isActive && bookPlayCts != null)
		{
			OnStageSignalReceivedAsync(bookPlayCts.Token, curBookEntity).Forget();
		}
	}

	private async UniTaskVoid OnStageSignalReceivedAsync(CancellationToken token, UIGirlMemoryEntity entity)
	{
		if (token.IsCancellationRequested || !IsBookPlaybackValid(entity))
		{
			return;
		}
		bool rPausedTimeline = CurBookAudio != null;
		if (rPausedTimeline)
		{
			entity.Pause();
		}
		await WaitCurrentAudioIfPlayingAsync();
		if (!token.IsCancellationRequested && IsBookPlaybackValid(entity))
		{
			_curAudioIndex++;
			PlayCurrentAudio(playTimelineItemEffects: true);
			if (rPausedTimeline)
			{
				entity.Resume();
			}
		}
	}

	private async UniTask WaitCurrentAudioIfPlayingAsync()
	{
		UniTaskCompletionSource curBookAudioCompletion = _curBookAudioCompletion;
		if (curBookAudioCompletion != null)
		{
			await curBookAudioCompletion.Task;
		}
	}

	private void StartBookAudio(int itemIndex, int audioId, bool startItemState = true, bool controlsItemState = true)
	{
		StopAudio(stopItemState: false);
		UIGirlMemoryBook uIGirlMemoryBook = curBookEntity?.book;
		if (startItemState)
		{
			uIGirlMemoryBook?.PlayItemState(itemIndex, audioId > 0);
		}
		AudioPlayback audioPlayback = ManagerCenter.Audio.PlayAudioById(audioId);
		if (audioPlayback == null)
		{
			if (controlsItemState)
			{
				uIGirlMemoryBook?.StopItemState(itemIndex, completed: false);
			}
			LogGame.LogWarning($"MemoryBook audio playback unavailable, chapter={_chapter?.cid}, page={_bookPage}, itemIndex={itemIndex}, audioId={audioId}");
		}
		else
		{
			_curBookAudio = audioPlayback;
			_curAudioBook = uIGirlMemoryBook;
			_curAudioItemIndex = itemIndex;
			ObserveBookAudioAsync(audioPlayback, _curBookAudioCompletion = new UniTaskCompletionSource(), uIGirlMemoryBook, itemIndex, controlsItemState).Forget();
		}
	}

	private async UniTask ObserveBookAudioAsync(AudioPlayback playback, UniTaskCompletionSource completion, UIGirlMemoryBook book, int itemIndex, bool controlsItemState)
	{
		Exception error = null;
		try
		{
			await playback.ToUniTask();
		}
		catch (Exception ex)
		{
			error = ex;
		}
		if (_curBookAudioCompletion == completion)
		{
			_curBookAudio = null;
			_curBookAudioCompletion = null;
			_curAudioBook = null;
			_curAudioItemIndex = -1;
			if (controlsItemState)
			{
				book?.StopItemState(itemIndex, error == null);
			}
		}
		if (error is OperationCanceledException ex2)
		{
			completion.TrySetCanceled(ex2.CancellationToken);
		}
		else if (error != null)
		{
			completion.TrySetException(error);
		}
		else
		{
			completion.TrySetResult();
		}
	}

	private void PlayCurrentAudio(bool playTimelineItemEffects)
	{
		UIGirlMemoryBook uIGirlMemoryBook = curBookEntity?.book;
		int audioId = 0;
		bool flag = false;
		if (_curPageCvList != null && _curAudioIndex >= 0 && _curAudioIndex < _curPageCvList.Count)
		{
			CfgCV cfgCV = TableCenter.cv.Get(_curPageCvList.get_Item(_curAudioIndex));
			if (cfgCV != null && cfgCV.AudioID > 0)
			{
				audioId = cfgCV.AudioID;
				flag = true;
			}
		}
		if (playTimelineItemEffects)
		{
			uIGirlMemoryBook?.PlayTimelineItemEffects(_curAudioIndex, flag);
		}
		if (flag)
		{
			StartBookAudio(_curAudioIndex, audioId, startItemState: false, controlsItemState: false);
		}
	}

	private async UniTask PlayRemainingAudioAsync(CancellationToken token, UIGirlMemoryEntity entity)
	{
		if (_curPageCvList == null)
		{
			return;
		}
		await WaitCurrentAudioIfPlayingAsync();
		if (token.IsCancellationRequested || (entity != null && !IsBookPlaybackValid(entity)))
		{
			return;
		}
		if (_curAudioIndex < _curPageCvList.Count - 1)
		{
			LogGame.LogWarning($"MemoryBook timeline signals not enough, chapter={_chapter?.cid}, page={_bookPage}, audioIndex={_curAudioIndex}, cvCount={_curPageCvList.Count}");
		}
		while (++_curAudioIndex < _curPageCvList.Count && !token.IsCancellationRequested)
		{
			PlayCurrentAudio(playTimelineItemEffects: false);
			await WaitCurrentAudioIfPlayingAsync();
			if (token.IsCancellationRequested || !isActive)
			{
				break;
			}
		}
	}

	private void FreeBookEntity()
	{
		UIGirlMemoryEntity uIGirlMemoryEntity = curBookEntity;
		curBookEntity = null;
		if (uIGirlMemoryEntity != null)
		{
			uIGirlMemoryEntity.SetFadeAlpha(1f);
			uIGirlMemoryEntity.UnRegisterBookItemClicked(OnBookItem_Clicked);
			ManagerCenter.Entity.HideEntity(uIGirlMemoryEntity);
		}
	}

	private void OnBookItem_Clicked(int index)
	{
		UIGirlMemoryBook uIGirlMemoryBook = curBookEntity?.book;
		if (_isCurrentPageTimelineComplete && ((object)uIGirlMemoryBook == null || !uIGirlMemoryBook.IsEntryAnimationPlaying) && ((object)uIGirlMemoryBook == null || !uIGirlMemoryBook.IsItemAppearanceAnimationPlaying))
		{
			if (_autoPlayingBook)
			{
				StopCurrentPagePlayback();
			}
			PlayBookAudio(index, ++_manualPlaybackVersion).Forget();
		}
	}

	private void OnBtnPlayBook_Clicked()
	{
		PlayCurrentPageFromStart().Forget();
	}

	private async UniTaskVoid PlayBookAudio(int index, int playbackVersion)
	{
		if (index < 0 || playbackVersion != _manualPlaybackVersion)
		{
			return;
		}
		UIGirlMemoryBook uIGirlMemoryBook = curBookEntity?.book;
		IReadOnlyList<int> pageCvList = GetPageCvList(_bookPage);
		if (isActive && ui != null)
		{
			SetPlayBookButtonVisible(visible: true);
			if ((bool)ui.button_StopBook)
			{
				ui.button_StopBook.gameObject.SetActive(value: false);
			}
		}
		try
		{
			if (index >= pageCvList.Count)
			{
				StopAudio(stopItemState: false);
				uIGirlMemoryBook?.PlayItemState(index, hasCvAudio: false);
				return;
			}
			CfgCV cfgCV = TableCenter.cv.Get(pageCvList.get_Item(index));
			if (cfgCV != null && cfgCV.AudioID > 0)
			{
				StartBookAudio(index, cfgCV.AudioID);
				await WaitCurrentAudioIfPlayingAsync();
			}
			else
			{
				StopAudio(stopItemState: false);
				uIGirlMemoryBook?.PlayItemState(index, hasCvAudio: false);
			}
		}
		catch (OperationCanceledException)
		{
		}
		finally
		{
			if (playbackVersion == _manualPlaybackVersion && isActive && ui != null)
			{
				SetPlayBookButtonVisible(visible: true);
				if ((bool)ui.button_StopBook)
				{
					ui.button_StopBook.gameObject.SetActive(value: false);
				}
			}
		}
	}
}
