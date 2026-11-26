using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class ModulePamiLetterTextView : UIModule
{
	private const string REPLY = "rect_reply";

	private const string END = "rect_end";

	private const string UP_RED = "rect_up_red";

	private const string DOWN_RED = "rect_down_red";

	protected BinderWrap<bool> p_reply;

	protected BinderWrap<bool> p_end;

	protected BinderWrap<bool> p_upRed;

	protected BinderWrap<bool> p_downRed;

	private const string LETTER_TEXT_LIST = "letterText_list";

	private const string LETTER_TEXT_SCROLL = "letterText_scroll";

	private const string REPLY_LIST = "reply_list";

	private const string END_LAYOUT = "end_Layout";

	protected LList p_letterTextList;

	protected LScrollView p_letterTextListScrollView;

	protected LList p_replyList;

	protected LayoutElement p_endLayout;

	protected PamiLetter p_letter;

	protected bool p_isRead;

	protected TableComponent<CellPamiLetterReply> p_cellReplys;

	protected TableComponent<CellPamiLetterText> p_cellTexts;

	protected CellPamiLetterText p_playingSoundCell;

	private PamiLetterText p_replyText;

	public LList ReplyList => p_replyList;

	public event Action OnInteractiveStateChanged;

	public override void BindComponent()
	{
		base.BindComponent();
		p_letterTextList = bind.GetComponent<LList>("letterText_list");
		p_letterTextListScrollView = bind.GetComponent<LScrollView>("letterText_scroll");
		p_replyList = bind.GetComponent<LList>("reply_list");
		p_endLayout = bind.GetComponent<LayoutElement>("end_Layout");
		p_reply = new BinderWrap<bool>("rect_reply", bind);
		p_end = new BinderWrap<bool>("rect_end", bind);
		p_upRed = new BinderWrap<bool>("rect_up_red", bind);
		p_downRed = new BinderWrap<bool>("rect_down_red", bind);
	}

	public override void Created()
	{
		p_cellReplys = AddComponent<TableComponent<CellPamiLetterReply>>();
		LList lList = p_letterTextList;
		lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(lList.onAddHandler, new Action<GameObject, int, bool>(OnAddToTextList));
		LList lList2 = p_letterTextList;
		lList2.onDeleteHandler = (Action<GameObject, int, bool>)Delegate.Combine(lList2.onDeleteHandler, new Action<GameObject, int, bool>(OnRemoveFromTextList));
		p_cellTexts = AddComponent<TableComponent<CellPamiLetterText>>();
		LList lList3 = p_replyList;
		lList3.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(lList3.onAddHandler, new Action<GameObject, int, bool>(OnAddToReplyList));
		LList lList4 = p_replyList;
		lList4.onDeleteHandler = (Action<GameObject, int, bool>)Delegate.Combine(lList4.onDeleteHandler, new Action<GameObject, int, bool>(OnRemoveFromReplyList));
		p_letterTextListScrollView.onValueChanged.AddListener(OnScrollChanged);
	}

	public void SetLetter(PamiLetter letter, bool isRefresh)
	{
		if (!isRefresh && TryRefreshLetterReadState(letter))
		{
			OnScrollChanged(Vector2.zero);
			return;
		}
		p_letter = letter;
		if (isRefresh)
		{
			p_isRead = p_letter.latestRead;
			SetPlayingVoiceCell(null);
		}
		p_reply.value = false;
		p_end.value = false;
		p_replyText = default;
		int num = 0;
		foreach (PamiLetterText text in letter.textList)
		{
			TDPamiLetterText data = TDBaseTable<TDPamiLetterTextTable, TDPamiLetterText, int>.GetData(text.textId);
			num++;
			if (data.isEnd != 0)
			{
				p_end.value = true;
			}
			if (data.teamId == 0)
			{
				continue;
			}
			if (text.replyId != 0)
			{
				num++;
				if (TDBaseTable<TDPamiLetterReplyTable, TDPamiLetterReply, int>.GetData(text.replyId).textId == 0)
				{
					p_end.value = true;
				}
			}
			else
			{
				p_replyText = text;
			}
		}
		int totalCount = p_letterTextList.totalCount;
		p_letterTextList.totalCount = num;
		p_letterTextList.ReloadData();
		int num2 = num - 1;
		num = 0;
		for (int i = 0; i < letter.textList.Count; i++)
		{
			PamiLetterText textData = letter.textList.get_Item(i);
			TDPamiLetterText data2 = TDBaseTable<TDPamiLetterTextTable, TDPamiLetterText, int>.GetData(textData.textId);
			CellPamiLetterText cellByIndex = p_cellTexts.GetCellByIndex(num++);
			cellByIndex.Refresh(letter, ref textData, data2);
			if (cellByIndex.showRed)
			{
				num2 = Math.Min(num2, num - 1);
			}
			if (data2.teamId != 0 && textData.replyId != 0)
			{
				TDPamiLetterReply data3 = TDBaseTable<TDPamiLetterReplyTable, TDPamiLetterReply, int>.GetData(textData.replyId);
				CellPamiLetterText cellByIndex2 = p_cellTexts.GetCellByIndex(num++);
				cellByIndex2.Refresh(letter, ref textData, data3);
				cellByIndex2.PlayNewAnim();
				if (cellByIndex2.showRed)
				{
					num2 = Math.Min(num2, num - 1);
				}
			}
			if (!isRefresh && num > totalCount)
			{
				num2 = num - 1;
			}
		}
		if (isRefresh)
		{
			ShowReply(show: false);
		}
		RebuildLayout();
		OnScrollChanged(Vector2.zero);
		if (num2 >= 0)
		{
			GameObject gameObject = ((num2 != num - 1 || !p_end.value) ? p_cellTexts.GetCellByIndex(num2).gameObject : (p_end.bindData.obj as GameObject));
			p_letterTextListScrollView.ScrollTo(gameObject.transform as RectTransform);
		}
		OnInteractiveStateChanged?.Invoke();
	}

	public void Clear()
	{
		SetPlayingVoiceCell(null);
		p_letter = null;
		p_replyText = default;
		p_isRead = false;
		p_reply.value = false;
		p_end.value = false;
		p_upRed.value = false;
		p_downRed.value = false;
		p_endLayout.minHeight = 0f;
		p_letterTextList.totalCount = 0;
		p_letterTextList.ReloadData();
		p_replyList.totalCount = 0;
		p_replyList.ReloadData();
		OnInteractiveStateChanged?.Invoke();
	}

	private bool TryRefreshLetterReadState(PamiLetter letter)
	{
		if (p_letter == null || p_letter.guid != letter.guid)
		{
			return false;
		}
		int num = letter.textList.Count;
		foreach (PamiLetterText text in letter.textList)
		{
			if (TDBaseTable<TDPamiLetterTextTable, TDPamiLetterText, int>.GetData(text.textId).teamId != 0 && text.replyId != 0)
			{
				num++;
			}
		}
		if (num != p_letterTextList.totalCount)
		{
			return false;
		}
		PamiStore store = StoreManager.GetStore<PamiStore>();
		int num2 = 0;
		foreach (PamiLetterText text2 in letter.textList)
		{
			CellPamiLetterText cellByIndex = p_cellTexts.GetCellByIndex(num2++);
			PamiLetterTextFlag pamiLetterTextFlag = cellByIndex.textFlag & ~PamiLetterTextFlag.NotRead;
			PamiLetterTextFlag pamiLetterTextFlag2 = text2.flag & ~PamiLetterTextFlag.NotRead;
			if (cellByIndex.guid != text2.guid || cellByIndex.replyId != 0 || cellByIndex.displayTimestamp != store.GetTextDisplayTimestamp(letter, text2) || pamiLetterTextFlag != pamiLetterTextFlag2)
			{
				return false;
			}
			cellByIndex.textFlag = text2.flag;
			if (text2.replyId != 0)
			{
				cellByIndex = p_cellTexts.GetCellByIndex(num2++);
				if (cellByIndex.guid != 0 || cellByIndex.replyId != text2.replyId || cellByIndex.displayTimestamp != text2.replyDisplayTimestamp || cellByIndex.textFlag != PamiLetterTextFlag.None)
				{
					return false;
				}
			}
		}
		return true;
	}

	public override void OnShow()
	{
		p_reply.value = false;
	}

	public override void OnHide()
	{
		SetPlayingVoiceCell(null);
	}

	public override void Destroy()
	{
		SetPlayingVoiceCell(null);
		LList lList = p_letterTextList;
		lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(lList.onAddHandler, new Action<GameObject, int, bool>(OnAddToTextList));
		LList lList2 = p_letterTextList;
		lList2.onDeleteHandler = (Action<GameObject, int, bool>)Delegate.Remove(lList2.onDeleteHandler, new Action<GameObject, int, bool>(OnRemoveFromTextList));
		LList lList3 = p_replyList;
		lList3.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(lList3.onAddHandler, new Action<GameObject, int, bool>(OnAddToReplyList));
		LList lList4 = p_replyList;
		lList4.onDeleteHandler = (Action<GameObject, int, bool>)Delegate.Remove(lList4.onDeleteHandler, new Action<GameObject, int, bool>(OnRemoveFromReplyList));
		p_letterTextListScrollView.onValueChanged.RemoveListener(OnScrollChanged);
		base.Destroy();
	}

	private void OnAddToTextList(GameObject obj, int id, bool isAnim)
	{
		p_cellTexts.Spawn(obj, id).parent = this;
	}

	private void OnRemoveFromTextList(GameObject obj, int id, bool isAnim)
	{
		p_cellTexts.Despawn(id);
	}

	private void OnScrollChanged(Vector2 position)
	{
		bool flag = false;
		bool flag2 = false;
		Rect rect = p_letterTextListScrollView.viewport.rect;
		RectTransform content = p_letterTextListScrollView.content;
		foreach (KeyValuePair<GameObject, CellPamiLetterText> cell in p_cellTexts.GetCells())
		{
			CellPamiLetterText value = cell.Value;
			if (value.guid != 0 && value.showRed)
			{
				RectTransform rectTransform = cell.Key.transform as RectTransform;
				Vector2 anchoredPosition = rectTransform.anchoredPosition;
				float num = anchoredPosition.y + rectTransform.rect.yMin;
				float num2 = anchoredPosition.y + rectTransform.rect.yMax;
				flag = flag || num2 + content.anchoredPosition.y > rect.yMax + 16f;
				flag2 = flag2 || num2 + content.anchoredPosition.y < rect.yMin - 8f;
				if (num + content.anchoredPosition.y >= rect.yMin && value.textFlag.HasFlag(PamiLetterTextFlag.NotRead))
				{
					ReadLetter();
					value.textFlag &= ~PamiLetterTextFlag.NotRead;
				}
			}
		}
		if (p_letterTextList.totalCount > 0 && content.rect.yMin + content.anchoredPosition.y >= rect.yMin)
		{
			int index = p_letterTextList.totalCount - 1;
			if (p_cellTexts.GetCellByIndex(index).textFlag.HasFlag(PamiLetterTextFlag.NotReplied))
			{
				ShowReply(show: true);
			}
		}
		p_upRed.value = flag;
		p_downRed.value = flag2;
	}

	private void RebuildLayout()
	{
		if (p_end.value)
		{
			p_endLayout.minHeight = 60f;
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(p_letterTextList.transform as RectTransform);
		LayoutRebuilder.ForceRebuildLayoutImmediate(gameObject.transform as RectTransform);
		LayoutRebuilder.ForceRebuildLayoutImmediate(p_letterTextListScrollView.content);
		if (p_end.value)
		{
			float height = p_letterTextListScrollView.viewport.rect.height;
			float height2 = p_letterTextListScrollView.content.rect.height;
			if (height2 < height)
			{
				p_endLayout.minHeight = 60f + height - height2;
			}
		}
	}

	private void ReadLetter()
	{
		if (!p_isRead)
		{
			p_isRead = true;
			StoreManager.GetStore<PamiStore>().ReqPamiMailRead(p_letter.guid);
		}
	}

	public void ShowReply(bool show)
	{
		if (!show || p_replyText.guid == 0)
		{
			p_reply.value = false;
		}
		else if (!p_reply.value)
		{
			int teamId = TDBaseTable<TDPamiLetterTextTable, TDPamiLetterText, int>.GetData(p_replyText.textId).teamId;
			p_reply.value = true;
			p_replyList.totalCount = 0;
			for (int i = 1; i <= 3 && !(TDBaseTable<TDPamiLetterReplyTable, TDPamiLetterReply, int>.GetData(teamId * 10 + i) == null); i++)
			{
				p_replyList.totalCount++;
			}
			p_replyList.ReloadData();
			for (int j = 0; j < p_replyList.totalCount; j++)
			{
				CellPamiLetterReply cellByIndex = p_cellReplys.GetCellByIndex(j);
				int replyId = teamId * 10 + j + 1;
				cellByIndex.Refresh(replyId);
			}
			OnInteractiveStateChanged?.Invoke();
		}
	}

	private void OnAddToReplyList(GameObject obj, int id, bool isAnim)
	{
		p_cellReplys.Spawn(obj, id).parent = this;
	}

	private void OnRemoveFromReplyList(GameObject obj, int id, bool isAnim)
	{
		p_cellReplys.Despawn(id);
	}

	public void SendReply(int replyId)
	{
		if (!TDBaseTable<TDPamiLetterReplyTable, TDPamiLetterReply, int>.GetInstance().HasKey(replyId))
		{
			return;
		}
		PamiStore store = StoreManager.GetStore<PamiStore>();
		TDPamiLetterList letterConfig = TDBaseTable<TDPamiLetterListTable, TDPamiLetterList, int>.GetData(p_letter.letterId);
		OnNetMsgCallback callback = null;
		if (letterConfig.taskId != 0)
		{
			callback = (int errorCode, object message) =>
			{
				if (errorCode == 0)
				{
					CommonUIOptions<int> commonUIOptions = ClassManager.Get<CommonUIOptions<int>>();
					commonUIOptions.value = letterConfig.taskId;
					UIManager.Open<PagePamiTalkTask>(commonUIOptions);
				}
			};
		}
		store.ReqPamiMailReply(p_replyText.guid, replyId, callback);
		TDPamiLetterReply data = TDBaseTable<TDPamiLetterReplyTable, TDPamiLetterReply, int>.GetData(replyId);
		p_letterTextList.totalCount++;
		p_letterTextList.ReloadData();
		CellPamiLetterText cellByIndex = p_cellTexts.GetCellByIndex(p_letterTextList.totalCount - 1);
		cellByIndex.Refresh(p_letter, ref p_replyText, data);
		ShowReply(show: false);
		RebuildLayout();
		p_letterTextListScrollView.ScrollTo(cellByIndex.gameObject.transform as RectTransform);
		cellByIndex.PlayNewAnim();
		p_replyText = default;
		OnInteractiveStateChanged?.Invoke();
	}

	public void SetPlayingVoiceCell(CellPamiLetterText letter)
	{
		p_playingSoundCell?.StopVoice();
		p_playingSoundCell = letter;
	}

	public bool HasPendingReply()
	{
		return p_replyText.guid != 0;
	}

	public bool IsReplyVisible()
	{
		return p_reply.value;
	}

	public bool HasAnyInteractiveElement()
	{
		if (HasPendingReply() && IsReplyVisible())
		{
			return true;
		}
		foreach (CellPamiLetterText value in p_cellTexts.GetCells().Values)
		{
			if (value.HasAnyInteractive)
			{
				return true;
			}
		}
		return false;
	}
}
