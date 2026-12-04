using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class UserHeadPanelController : APanelController
{
	[SerializeField]
	public AccountBtnItem accountBtnItem;

	private ModelPlayer _modelPlayer;

	private List<DecorationSort> listDataHead;

	private int m_headIndex;

	private int m_selectedHeadId;

	private int m_usingHeadId;

	private UserHeadItemView _userHeadItemView;

	private MonoUserHeadPanelController monoData;

	protected override void OnOpen()
	{
		_modelPlayer = ModelFacade4All.GetModel<ModelPlayer>();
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
		base.OnClose();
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
		ModelDecoration model = ModelFacade4All.GetModel<ModelDecoration>();
		m_usingHeadId = (m_selectedHeadId = _modelPlayer.UserData.head.headId);
		m_headIndex = 0;
		foreach (DecorationConfig item2 in dataList)
		{
			if (item2.Id == _modelPlayer.UserData.head.headId)
			{
				RefreshUserDecoration(item2.Id);
			}
			if (item2.Type == 1 && item2.Order != 0)
			{
				DecorationSort item = new DecorationSort
				{
					tbData = item2,
					owned = model.IsOnwed(item2.Id)
				};
				listDataHead.Add(item);
			}
		}
		listDataHead.Sort(TableUtils.SortDecoration);
		model.LookDecoration(_modelPlayer.UserData.head.headId, 1);
		m_headIndex = listDataHead.FindIndex(MatchHead);
		monoData.scrollViewHead.ClearSelect();
		monoData.scrollViewHead.Clear();
		monoData.scrollViewHead.SetUpdateFunc(UpdateHeadCell);
		monoData.scrollViewHead.SetSelectChangeCallback(OnHeadSelectChange);
		monoData.scrollViewHead.UpdateScrollView(listDataHead, m_headIndex);
		OnHeadSelectChange(-1, m_headIndex);
	}

	private void RefreshListSelection()
	{
		monoData.scrollViewHead.UpdateDataIncrementally();
	}

	private bool MatchHead(DecorationSort headSort)
	{
		return headSort.tbData.Id == _modelPlayer.UserData.head.headId;
	}

	private void UpdateHeadCell(int index, AUILoopCell cell)
	{
		ModelDecoration model = ModelFacade4All.GetModel<ModelDecoration>();
		DecorationSort decorationSort = listDataHead.get_Item(index);
		DecorationConfig tbData = decorationSort.tbData;
		UIHeadLoopCell headCell = cell as UIHeadLoopCell;
		headCell.button.interactable = index != m_headIndex;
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
		headCell.goUse.SetActive(m_usingHeadId == tbData.Id);
		headCell.goSelect.SetActive(m_selectedHeadId == tbData.Id);
		UIUtils.SetActive(headCell.redDot, model.IsNew(tbData.Id, 1) && model.IsOnwed(tbData.Id));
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
			RefreshUserDecoration(tbData.Id);
			m_selectedHeadId = tbData.Id;
			m_headIndex = newIndex;
			accountBtnItem.RefreshInfo(tbData);
			RefreshBtnConfirm(tbData);
			UIHeadLoopCell uIHeadLoopCell = monoData.scrollViewHead.GetItem(newIndex) as UIHeadLoopCell;
			if (uIHeadLoopCell != null)
			{
				UIUtils.SetActive(uIHeadLoopCell.redDot, flag: false);
			}
			ModelFacade4All.GetModel<ModelDecoration>().LookDecoration(decorationSort.tbData.Id, 1);
		}
	}

	private void RefreshBtnConfirm(DecorationConfig tbDecoration)
	{
		ModelDecoration model = ModelFacade4All.GetModel<ModelDecoration>();
		int headId = _modelPlayer.UserData.head.headId;
		bool flag = tbDecoration != null && model.IsOnwed(tbDecoration.Id);
		accountBtnItem.RefreshBtn(tbDecoration, tbDecoration != null && headId == tbDecoration.Id, flag ? model.GetOwnedDecoration(tbDecoration.Id) : null);
	}

	private void OnApplyDecorationSignal()
	{
		if (m_headIndex < listDataHead.Count)
		{
			RefreshBtnConfirm(listDataHead.get_Item(m_headIndex).tbData);
			m_usingHeadId = ModelFacade4All.GetModel<ModelPlayer>().UserData.head.headId;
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

	private void RefreshUserDecoration(int id)
	{
		_userHeadItemView.Refresh(id, _modelPlayer.UserData.head.frameId);
	}

	protected override void AddMonoData()
	{
		base.AddMonoData();
		monoData = GetComponent<MonoUserHeadPanelController>();
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
