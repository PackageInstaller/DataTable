using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class UserLoadingBroderPanelController : APanelController
{
	private MonoUserLoadingBroderPanelController monoData;

	[SerializeField]
	public AccountBtnItem accountBtnItem;

	private ModelPlayer _modelPlayer;

	private List<DecorationSort> _listDecoration;

	private int _decorationIndex;

	private int _decorationId;

	private ComUserLoadingBroderItemView _loadingBroderItemView;

	private Vector2 _iconSize;

	protected override void OnOpen()
	{
		_modelPlayer = ModelFacade4All.GetModel<ModelPlayer>();
		_listDecoration = CollectionPool<List<DecorationSort>, DecorationSort>.Get();
		Signals.Get<ApplyDecorationSignal>().AddListener(OnApplyDecorationSignal);
		Signals.Get<DecorationExpiredSignal>().AddListener(OnDecorationExpired);
		_loadingBroderItemView = monoData.ComUserLoadingBroderItem.GetComponent<ComUserLoadingBroderItemView>();
		if (accountBtnItem == null)
		{
			accountBtnItem = monoData.transAccountBtnItem.GetComponent<AccountBtnItem>();
		}
		accountBtnItem.AddListeners();
		GameConst gameConst = PbConfigManager.GetTables().TbGameConst.Get(4);
		_iconSize = ((gameConst != null && gameConst.FloatArray != null && gameConst.FloatArray.Count >= 2) ? new Vector2(gameConst.FloatArray.get_Item(0), gameConst.FloatArray.get_Item(1)) : new Vector2(128f, 216f));
		Refresh();
	}

	protected override void OnClose()
	{
		accountBtnItem.RemoveListeners();
		Signals.Get<ApplyDecorationSignal>().RemoveListener(OnApplyDecorationSignal);
		Signals.Get<DecorationExpiredSignal>().RemoveListener(OnDecorationExpired);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void Refresh()
	{
		int curRoleId = ModelFacade4All.GetModel<ModelTroop>().CurRoleId;
		Tables tables = PbConfigManager.GetTables();
		RoleBaseConfig roleBaseConfig = tables.TbRoleBase.Get(curRoleId);
		RoleAvatarConfig roleAvatarConfig = tables.TbRoleAvatar.Get((roleBaseConfig?.AvatarId).Value);
		if (roleAvatarConfig != null)
		{
			UIUtils.SetImageAsync(roleAvatarConfig.RoleLdCard, monoData.rawimgRoleCard);
		}
		RefreshDecoration();
	}

	private void RefreshDecoration()
	{
		if (_listDecoration == null)
		{
			return;
		}
		RefreshBtnConfirm(null);
		_listDecoration.Clear();
		List<DecorationConfig> dataList = PbConfigManager.GetTables().TbDecoration.DataList;
		ModelDecoration model = ModelFacade4All.GetModel<ModelDecoration>();
		_decorationId = _modelPlayer.UserData.head.loadingBorderId;
		_decorationIndex = 0;
		foreach (DecorationConfig item2 in dataList)
		{
			if (item2.Id == _modelPlayer.UserData.head.loadingBorderId)
			{
				RefreshUserDecoration(item2.Id);
			}
			if (item2.Type == 6 && item2.Order != 0)
			{
				DecorationSort item = new DecorationSort
				{
					tbData = item2,
					owned = model.IsOnwed(item2.Id)
				};
				_listDecoration.Add(item);
			}
		}
		_listDecoration.Sort(TableUtils.SortDecoration);
		model.LookDecoration(_modelPlayer.UserData.head.loadingBorderId, 6);
		_decorationIndex = Mathf.Max(0, _listDecoration.FindIndex(MatchDecoration));
		monoData.scrollDecoration.ClearSelect();
		monoData.scrollDecoration.Clear();
		monoData.scrollDecoration.SetUpdateFunc(UpdateDecorationCell);
		monoData.scrollDecoration.SetSelectChangeCallback(OnDecorationSelectChange);
		monoData.scrollDecoration.UpdateScrollView(_listDecoration, _decorationIndex);
		OnDecorationSelectChange(-1, _decorationIndex);
	}

	private void RefreshListSelection()
	{
		monoData.scrollDecoration.UpdateDataIncrementally();
	}

	private bool MatchDecoration(DecorationSort DecorationSort)
	{
		return DecorationSort.tbData.Id == _modelPlayer.UserData.head.loadingBorderId;
	}

	private void UpdateDecorationCell(int index, AUILoopCell cell)
	{
		ModelDecoration model = ModelFacade4All.GetModel<ModelDecoration>();
		DecorationSort decorationSort = _listDecoration.get_Item(index);
		DecorationConfig tbData = decorationSort.tbData;
		UIHeadLoopCell headCell = cell as UIHeadLoopCell;
		headCell.button.interactable = index != _decorationIndex;
		UIUtils.SetImage(tbData.Icon, headCell.Icon);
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
		headCell.goUse.SetActive(_modelPlayer.UserData.head.loadingBorderId == tbData.Id);
		headCell.goSelect.SetActive(_decorationId == tbData.Id);
		UIUtils.SetActive(headCell.redDot, model.IsNew(tbData.Id, 6) && model.IsOnwed(tbData.Id));
		DecorationData decoData = model.GetOwnedDecoration(tbData.Id);
		bool flag = decoData != null && decoData.IsInTrial();
		UIUtils.SetActive(headCell.goTrialCard, flag);
		if (index == 0)
		{
			headCell.Icon.rectTransform.sizeDelta = _iconSize;
		}
		else
		{
			headCell.Icon.SetNativeSize();
		}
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

	private void OnDecorationSelectChange(int oldIndex, int newIndex)
	{
		if (newIndex >= 0 && newIndex < _listDecoration.Count)
		{
			DecorationConfig tbData = _listDecoration.get_Item(newIndex).tbData;
			RefreshUserDecoration(tbData.Id);
			_decorationId = tbData.Id;
			_decorationIndex = newIndex;
			accountBtnItem.RefreshInfo(tbData);
			RefreshBtnConfirm(tbData);
			UIHeadLoopCell uIHeadLoopCell = monoData.scrollDecoration.GetItem(newIndex) as UIHeadLoopCell;
			if (uIHeadLoopCell != null)
			{
				UIUtils.SetActive(uIHeadLoopCell.redDot, flag: false);
			}
			ModelFacade4All.GetModel<ModelDecoration>().LookDecoration(tbData.Id, 6);
		}
	}

	private void RefreshBtnConfirm(DecorationConfig tbDecoration)
	{
		ModelDecoration model = ModelFacade4All.GetModel<ModelDecoration>();
		int loadingBorderId = _modelPlayer.UserData.head.loadingBorderId;
		bool flag = tbDecoration != null && model.IsOnwed(tbDecoration.Id);
		accountBtnItem.RefreshBtn(tbDecoration, tbDecoration != null && loadingBorderId == tbDecoration.Id, flag ? model.GetOwnedDecoration(tbDecoration.Id) : null);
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

	private void RefreshUserDecoration(int id)
	{
		_loadingBroderItemView.Refresh(id);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoUserLoadingBroderPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
