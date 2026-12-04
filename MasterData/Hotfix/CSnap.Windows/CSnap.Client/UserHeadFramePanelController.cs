using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class UserHeadFramePanelController : APanelController
{
	private MonoUserHeadFramePanelController monoData;

	[SerializeField]
	public AccountBtnItem accountBtnItem;

	private List<DecorationSort> listDataHead;

	private int m_headFrameIndex;

	private int m_selectedHeadFrameId;

	private int m_usingHeadFrameId;

	private UserHeadItemView _userHeadItemView;

	protected override void OnOpen()
	{
		listDataHead = CollectionPool<List<DecorationSort>, DecorationSort>.Get();
		Signals.Get<ApplyDecorationSignal>().AddListener(OnApplyDecorationSignal);
		Signals.Get<DecorationExpiredSignal>().AddListener(OnDecorationExpired);
		_userHeadItemView = monoData.UserHeadItemView.GetComponent<UserHeadItemView>();
		if (accountBtnItem == null)
		{
			accountBtnItem = monoData.transAccountBtnItem.GetComponent<AccountBtnItem>();
		}
		accountBtnItem.AddListeners();
		Refresh();
	}

	protected override void OnClose()
	{
		accountBtnItem.RemoveListeners();
		if (listDataHead != null)
		{
			CollectionPool<List<DecorationSort>, DecorationSort>.Release(listDataHead);
			listDataHead = null;
		}
		Signals.Get<ApplyDecorationSignal>().RemoveListener(OnApplyDecorationSignal);
		Signals.Get<DecorationExpiredSignal>().RemoveListener(OnDecorationExpired);
	}

	private void Refresh()
	{
		RefreshHead();
	}

	private void RefreshHead()
	{
		if (listDataHead == null)
		{
			return;
		}
		RefreshBtnConfirm(null);
		listDataHead.Clear();
		List<DecorationConfig> dataList = PbConfigManager.GetTables().TbDecoration.DataList;
		ModelPlayer model = ModelFacade4All.GetModel<ModelPlayer>();
		ModelDecoration model2 = ModelFacade4All.GetModel<ModelDecoration>();
		m_usingHeadFrameId = (m_selectedHeadFrameId = model.UserData.head.frameId);
		m_headFrameIndex = 0;
		foreach (DecorationConfig item2 in dataList)
		{
			if (item2.Id == model.UserData.head.headId)
			{
				_userHeadItemView.RefreshHead(model.UserData.head.headId);
			}
			if (item2.Id == model.UserData.head.frameId)
			{
				_userHeadItemView.RefreshFrameId(model.UserData.head.frameId);
			}
			if (item2.Type == 2 && item2.Order != 0)
			{
				DecorationSort item = new DecorationSort
				{
					tbData = item2,
					owned = model2.IsOnwed(item2.Id)
				};
				listDataHead.Add(item);
			}
		}
		listDataHead.Sort(TableUtils.SortDecoration);
		model2.LookDecoration(model.UserData.head.frameId, 2);
		m_headFrameIndex = listDataHead.FindIndex(MatchHeadFrame);
		monoData.scrollViewHead.ClearSelect();
		monoData.scrollViewHead.Clear();
		monoData.scrollViewHead.SetUpdateFunc(UpdateHeadFrameCell);
		monoData.scrollViewHead.SetSelectChangeCallback(OnHeadSelectChange);
		monoData.scrollViewHead.UpdateScrollView(listDataHead, m_headFrameIndex);
		OnHeadSelectChange(-1, m_headFrameIndex);
	}

	private void RefreshListSelection()
	{
		monoData.scrollViewHead.UpdateDataIncrementally();
	}

	private bool MatchHead(DecorationSort headSort)
	{
		ModelPlayer model = ModelFacade4All.GetModel<ModelPlayer>();
		return headSort.tbData.Id == model.UserData.head.headId;
	}

	private bool MatchHeadFrame(DecorationSort headSort)
	{
		ModelPlayer model = ModelFacade4All.GetModel<ModelPlayer>();
		return headSort.tbData.Id == model.UserData.head.frameId;
	}

	private void UpdateHeadFrameCell(int index, AUILoopCell cell)
	{
		ModelDecoration model = ModelFacade4All.GetModel<ModelDecoration>();
		DecorationSort decorationSort = listDataHead.get_Item(index);
		DecorationConfig tbData = decorationSort.tbData;
		UIHeadLoopCell headCell = cell as UIHeadLoopCell;
		headCell.button.interactable = index != m_headFrameIndex;
		UIUtils.SetImageAsync(tbData.Icon, headCell.Icon);
		if (headCell.qualityItem != null)
		{
			headCell.qualityItem.SetQuality(tbData.Quality);
		}
		ResourceItem resourceItem = new ResourceItem(tbData.Id, EResourceItemType.Decoration);
		if (headCell.labelItem != null)
		{
			headCell.labelItem.RefreshLabel(resourceItem.GetTag(), EItemLabelType.Small);
		}
		headCell.SetLock(!decorationSort.owned);
		headCell.goUse.gameObject.SetActive(m_usingHeadFrameId == tbData.Id);
		headCell.goSelect.SetActive(m_selectedHeadFrameId == tbData.Id);
		UIUtils.SetActive(headCell.redDot, model.IsNew(tbData.Id, 2) && model.IsOnwed(tbData.Id));
		DecorationData decoData = model.GetOwnedDecoration(tbData.Id);
		bool flag = decoData != null && decoData.IsInTrial();
		UIUtils.SetActive(headCell.goTrialCard, flag);
		if (flag)
		{
			headCell._trialTimer = MonoSingleton<TimerManager>.Instance.AddTimer(() =>
			{
				UIUtils.SetActive(headCell.goTrialCard, decoData.IsInTrial());
				if (!decoData.IsInTrial())
				{
					headCell.DestroyTrialTimer();
				}
			}, 0f, -1, 1f);
		}
		else
		{
			headCell.DestroyTrialTimer();
		}
	}

	private void OnHeadSelectChange(int oldIndex, int newIndex)
	{
		if (newIndex >= 0 && newIndex < listDataHead.Count)
		{
			DecorationSort decorationSort = listDataHead.get_Item(newIndex);
			DecorationConfig tbData = decorationSort.tbData;
			_userHeadItemView.RefreshFrameId(tbData.Id);
			m_selectedHeadFrameId = tbData.Id;
			m_headFrameIndex = newIndex;
			accountBtnItem.RefreshInfo(tbData);
			RefreshBtnConfirm(tbData);
			UIHeadLoopCell uIHeadLoopCell = monoData.scrollViewHead.GetItem(newIndex) as UIHeadLoopCell;
			if (uIHeadLoopCell != null)
			{
				UIUtils.SetActive(uIHeadLoopCell.redDot, flag: false);
			}
			ModelFacade4All.GetModel<ModelDecoration>().LookDecoration(decorationSort.tbData.Id, 2);
		}
	}

	private void RefreshBtnConfirm(DecorationConfig tbDecoration)
	{
		ModelPlayer model = ModelFacade4All.GetModel<ModelPlayer>();
		ModelDecoration model2 = ModelFacade4All.GetModel<ModelDecoration>();
		int frameId = model.UserData.head.frameId;
		bool flag = tbDecoration != null && model2.IsOnwed(tbDecoration.Id);
		accountBtnItem.RefreshBtn(tbDecoration, tbDecoration != null && frameId == tbDecoration.Id, flag ? model2.GetOwnedDecoration(tbDecoration.Id) : null);
	}

	private void OnApplyDecorationSignal()
	{
		if (m_headFrameIndex < listDataHead.Count)
		{
			RefreshBtnConfirm(listDataHead.get_Item(m_headFrameIndex).tbData);
			m_usingHeadFrameId = ModelFacade4All.GetModel<ModelPlayer>().UserData.head.frameId;
			RefreshListSelection();
		}
	}

	private void OnDecorationExpired(int decoId)
	{
		if (listDataHead.FindIndex((DecorationSort data) => data.tbData.Id == decoId) >= 0)
		{
			Refresh();
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoUserHeadFramePanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
