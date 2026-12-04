using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class UserTitlePanelController : APanelController
{
	private MonoUserTitlePanelController monoData;

	[SerializeField]
	public AccountBtnItem accountBtnItem;

	private ModelPlayer _modelPlayer;

	private ModelDecoration _modelDecoration;

	private ComUserTitleItemView _userTitleItemView;

	private List<DecorationSort> _listDecoration;

	private int _decorationIndex;

	private uint _trialTimer;

	private Vector2 _iconSize;

	protected override void OnOpen()
	{
		_listDecoration = CollectionPool<List<DecorationSort>, DecorationSort>.Get();
		_modelPlayer = ModelFacade4All.GetModel<ModelPlayer>();
		_modelDecoration = ModelFacade4All.GetModel<ModelDecoration>();
		_userTitleItemView = monoData.goComUserTitleItem.GetComponent<ComUserTitleItemView>();
		Signals.Get<ApplyDecorationSignal>().AddListener(OnApplyDecorationSignal);
		Signals.Get<DecorationExpiredSignal>().AddListener(OnDecorationExpired);
		if (accountBtnItem == null)
		{
			accountBtnItem = monoData.transAccountBtnItem.GetComponent<AccountBtnItem>();
		}
		accountBtnItem.AddListeners();
		GameConst gameConst = PbConfigManager.GetTables().TbGameConst.Get(3);
		_iconSize = ((gameConst != null && gameConst.FloatArray != null && gameConst.FloatArray.Count >= 2) ? new Vector2(gameConst.FloatArray.get_Item(0), gameConst.FloatArray.get_Item(1)) : new Vector2(286f, 62f));
		Refresh();
	}

	protected override void OnClose()
	{
		accountBtnItem.RemoveListeners();
		Signals.Get<ApplyDecorationSignal>().RemoveListener(OnApplyDecorationSignal);
		Signals.Get<DecorationExpiredSignal>().RemoveListener(OnDecorationExpired);
		if (_listDecoration != null)
		{
			CollectionPool<List<DecorationSort>, DecorationSort>.Release(_listDecoration);
			_listDecoration = null;
		}
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void Refresh()
	{
		if (_listDecoration.Count == 0)
		{
			foreach (DecorationConfig data in PbConfigManager.GetTables().TbDecoration.DataList)
			{
				if (data.Type == 5 && data.Order != 0)
				{
					DecorationSort item = new DecorationSort
					{
						tbData = data,
						owned = _modelDecoration.IsOnwed(data.Id)
					};
					_listDecoration.Add(item);
				}
			}
			_listDecoration.Sort(TableUtils.SortDecoration);
		}
		_modelDecoration.LookDecoration(_modelPlayer.UserData.head.honorificId, 5);
		_decorationIndex = _listDecoration.FindIndex(MatchDecoration);
		monoData.scrollTitle.ClearSelect();
		monoData.scrollTitle.Clear();
		monoData.scrollTitle.SetUpdateFunc(UpdateDecorationCell);
		monoData.scrollTitle.SetSelectChangeCallback(OnDecorationSelectChange);
		monoData.scrollTitle.UpdateScrollView(_listDecoration, _decorationIndex);
		OnDecorationSelectChange(-1, (_decorationIndex >= 0) ? _decorationIndex : 0);
	}

	private void RefreshListSelection()
	{
		monoData.scrollTitle.UpdateDataIncrementally();
	}

	private bool MatchDecoration(DecorationSort headSort)
	{
		return headSort.tbData.Id == _modelPlayer.UserData.head.honorificId;
	}

	private void OnDecorationSelectChange(int oldIndex, int newIndex)
	{
		if (newIndex >= 0 && newIndex < _listDecoration.Count)
		{
			_decorationIndex = newIndex;
			DecorationConfig tbData = _listDecoration.get_Item(newIndex).tbData;
			_userTitleItemView.Refresh(tbData.Id);
			_userTitleItemView.ResetRectTransMidCenter();
			RefreshBtnConfirm(tbData);
			accountBtnItem.RefreshInfo(tbData);
			UserCellTitleItemView userCellTitleItemView = monoData.scrollTitle.GetItem(newIndex) as UserCellTitleItemView;
			if (userCellTitleItemView != null)
			{
				UIUtils.SetActive(userCellTitleItemView.goReddot, flag: false);
			}
			_modelDecoration.LookDecoration(tbData.Id, 5);
		}
	}

	private void UpdateDecorationCell(int index, AUILoopCell cell)
	{
		if (index < 0 || index >= _listDecoration.Count)
		{
			return;
		}
		DecorationSort decorationSort = _listDecoration.get_Item(index);
		DecorationConfig tbData = decorationSort.tbData;
		UserCellTitleItemView decorationCell = cell as UserCellTitleItemView;
		decorationCell.button.interactable = index != _decorationIndex;
		UIUtils.SetImage(tbData.Icon, decorationCell.imgIcon);
		if (decorationCell.qualityItem != null)
		{
			decorationCell.qualityItem.SetQuality(tbData.Quality);
		}
		ResourceItem resourceItem = new ResourceItem(tbData.Id, EResourceItemType.Decoration);
		if (decorationCell.labelItem != null)
		{
			decorationCell.labelItem.RefreshLabel(resourceItem.GetTag(), EItemLabelType.Small);
		}
		decorationCell.SetLock(!decorationSort.owned);
		decorationCell.goEquiped.SetActive(tbData.Id == _modelPlayer.UserData.head.honorificId);
		decorationCell.goSelect.SetActive(_decorationIndex == index);
		UIUtils.SetActive(decorationCell.goReddot, _modelDecoration.IsNew(tbData.Id, 5) && _modelDecoration.IsOnwed(tbData.Id));
		DecorationData decoData = _modelDecoration.GetOwnedDecoration(tbData.Id);
		bool flag = decoData != null && decoData.IsInTrial();
		UIUtils.SetActive(decorationCell.goTrialCard, flag);
		if (index == 0)
		{
			decorationCell.txtName.SetText(string.Empty);
			decorationCell.imgIcon.rectTransform.sizeDelta = _iconSize;
		}
		else
		{
			decorationCell.txtName.SetTBText(tbData.Title);
			decorationCell.imgIcon.SetNativeSize();
		}
		if (flag)
		{
			decorationCell._trialTimer = MonoSingleton<TimerManager>.Instance.AddTimer(() =>
			{
				UIUtils.SetActive(decorationCell.goTrialCard, decoData.IsInTrial());
				if (!decoData.IsInTrial())
				{
					decorationCell.DestroyTrialTimer();
				}
			}, 0f, -1, 1f);
		}
		else
		{
			decorationCell.DestroyTrialTimer();
		}
	}

	private void RefreshBtnConfirm(DecorationConfig tbDecoration)
	{
		ModelDecoration model = ModelFacade4All.GetModel<ModelDecoration>();
		int honorificId = _modelPlayer.UserData.head.honorificId;
		bool flag = tbDecoration != null && model.IsOnwed(tbDecoration.Id);
		accountBtnItem.RefreshBtn(tbDecoration, tbDecoration != null && honorificId == tbDecoration.Id, flag ? model.GetOwnedDecoration(tbDecoration.Id) : null);
	}

	private void OnApplyDecorationSignal()
	{
		if (_decorationIndex < _listDecoration.Count)
		{
			RefreshBtnConfirm(_listDecoration.get_Item(_decorationIndex).tbData);
			RefreshListSelection();
		}
	}

	private void OnDecorationExpired(int decoId)
	{
		if (_listDecoration.FindIndex((DecorationSort data) => data.tbData.Id == decoId) >= 0)
		{
			Refresh();
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoUserTitlePanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
