using System;
using System.Collections.Generic;
using System.Threading;
using AK.Wwise;
using Azur.Gameplay.Core.Extension;
using Azur.Gameplay.Log;
using Cysharp.Threading.Tasks;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.UI;

[CSPage("pageStoryReview")]
public class PageStoryReview : Page
{
	protected const string PLACE_HOLDER = "PlaceHolder";

	protected const string TABLE_VIEW = "TableView";

	protected const string CANVAS_RECT = "CanvasRect";

	protected const string HIDE_BTN = "HideBtn";

	protected const string ACTIVE_LINE_BG = "ActiveLineBg";

	protected RectTransform m_placeHolder;

	protected LTableView m_tableView;

	protected RectTransform m_canvasRect;

	protected LButton m_hideBtn;

	protected RectTransform m_activeLineBg;

	public const string Name = "pageStoryReview";

	private List<StoryLogBlock> m_Logs;

	private AudioSourceWrap m_PlayingWrap;

	private TableComponent<CellStoryReview> m_TableCellStoryReviewCarp;

	private CancellationTokenSource _finishCellPlayAnim;

	public override void BindComponent()
	{
		base.BindComponent();
		m_placeHolder = bind.GetComponent<RectTransform>("PlaceHolder");
		m_tableView = bind.GetComponent<LTableView>("TableView");
		m_canvasRect = bind.GetComponent<RectTransform>("CanvasRect");
		m_hideBtn = bind.GetComponent<LButton>("HideBtn");
		m_activeLineBg = bind.GetComponent<RectTransform>("ActiveLineBg");
	}

	public override void Created()
	{
		m_hideBtn.onClick.AddListener(Close);
		m_TableCellStoryReviewCarp = AddComponent<TableComponent<CellStoryReview>>();
		LTableView tableView = m_tableView;
		tableView.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(tableView.cellOnUseDelegate, new CellOnUseDelegate(InitItem));
	}

	public override void OnPreOpen()
	{
		AzurWorld.StoryMgr.PauseOnReview(isPause: true);
		AzurWorld.NpcDialogMgr.PauseOnReview(isPause: true);
	}

	public override void OnOpen()
	{
		AudioManager.Play("Play_SFX_System_UI_Narrative_Review_Click");
		m_tableView.enabled = true;
		ShowStoryLog();
		if (UIManager.GetPage("dialogWindow_NewStory") is PageStory pageStory && pageStory.canvas != null)
		{
			pageStory.OnShowStoryReview();
		}
	}

	public override void OnClose()
	{
		if (UIManager.GetPage("dialogWindow_NewStory") is PageStory pageStory && pageStory.canvas != null)
		{
			pageStory.OnHideStoryReview();
		}
		StopAllVoices();
		AzurWorld.StoryMgr.PauseOnReview(isPause: false);
		AzurWorld.NpcDialogMgr.PauseOnReview(isPause: false);
		base.OnClose();
	}

	private void InitItem(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		if (id < 0 || id >= m_Logs.Count)
		{
			MJLog.LogError(" 剧情回看 GridView 搞砸了");
			return;
		}
		GameObject go = cell.gameObject;
		m_TableCellStoryReviewCarp.Spawn(go, id).Refresh(id, m_Logs.get_Item(id), OnItemVoiceClick);
	}

	private void Close()
	{
		AudioManager.Play("Play_SFX_System_UI_Narrative_Review_Close");
		_finishCellPlayAnim?.Cancel();
		_finishCellPlayAnim?.Dispose();
		UIManager.Close<PageStoryReview>();
	}

	private void ShowStoryLog()
	{
		m_Logs = AzurWorld.StoryMgr.playedFragments;
		m_activeLineBg.SetActive(m_Logs.Count > 0);
		m_tableView.totalCount = m_Logs.Count;
		m_tableView.FocusItemIndexLast(m_Logs.Count - 1, force: true, immediately: true);
		List<Animation> list = new List<Animation>();
		foreach (Transform child in m_tableView.content.gameObject.GetComponent<RectTransform>().GetChildren())
		{
			child.GetComponent<CanvasGroup>().alpha = 0f;
			list.Add(child.GetComponent<Animation>());
		}
		_finishCellPlayAnim = new CancellationTokenSource();
		PlayCellShowAnim(list, 10f, _finishCellPlayAnim.Token).Forget();
		m_placeHolder.gameObject.SetActive(m_Logs.Count == 0);
		m_tableView.gameObject.SetActive(m_Logs.Count > 0);
	}

	private async UniTask PlayCellShowAnim(List<Animation> list, float delayMs, CancellationToken token)
	{
		await UniTask.NextFrame();
		for (int i = 0; i < list.Count; i++)
		{
			list.get_Item(i).gameObject.GetComponent<CanvasGroup>().alpha = 1f;
			list.get_Item(i).Play("anim_review_cell_show");
			await UniTask.Delay(TimeSpan.FromMilliseconds(delayMs), ignoreTimeScale: false, PlayerLoopTiming.Update, token);
		}
	}

	private async UniTask PlayCellShowAnim(float delayMs, CancellationToken token)
	{
		for (int i = m_Logs.Count - 1; i >= 0; i--)
		{
			Transform child = m_tableView.gameObject.GetComponent<RectTransform>().GetChild(i);
			child.GetComponent<CanvasGroup>().alpha = 1f;
			child.GetComponent<Animation>().Play("anim_review_cell_show");
			await UniTask.Delay(TimeSpan.FromMilliseconds(delayMs), ignoreTimeScale: false, PlayerLoopTiming.Update, token);
		}
	}

	private void OnItemVoiceClick(int index)
	{
		if (index < m_Logs.Count)
		{
			PlaySingleVoice(m_Logs.get_Item(index), index);
		}
	}

	private void PlaySingleVoice(StoryLogBlock log, int index)
	{
		StopAllVoices();
		m_PlayingWrap = AudioManager.Play(log.voiceEvent, CameraManager.mainCamera.gameObject, () =>
		{
			m_TableCellStoryReviewCarp.GetCellByIndex(index)?.OnVoiceOver();
		});
	}

	private void StopAllVoices()
	{
		if (m_PlayingWrap.IsValid())
		{
			m_PlayingWrap.Stop();
		}
		foreach (KeyValuePair<GameObject, CellStoryReview> cell in m_TableCellStoryReviewCarp.GetCells())
		{
			cell.Value?.CloseVoiceBg();
		}
	}
}
