using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class UserBubblePanelController : APanelController
{
	private MonoUserBubblePanelController monoData;

	[SerializeField]
	public AccountBtnItem accountBtnItem;

	private const float BUBBLE_MAX_WIDTH = 360f;

	private List<DecorationSort> _listDataBubble;

	private int _selectIndex;

	private LobbyUserDecorationInfo _userDecorationInfo;

	private Vector2 _iconSize;

	private ModelPlayer _modelPlayer;

	protected override void OnOpen()
	{
		_modelPlayer = ModelFacade4All.GetModel<ModelPlayer>();
		_listDataBubble = CollectionPool<List<DecorationSort>, DecorationSort>.Get();
		Signals.Get<ApplyDecorationSignal>().AddListener(OnApplyDecorationSignal);
		Signals.Get<DecorationExpiredSignal>().AddListener(OnDecorationExpired);
		if (accountBtnItem == null)
		{
			accountBtnItem = monoData.transAccountBtnItem.GetComponent<AccountBtnItem>();
		}
		accountBtnItem.AddListeners();
		GameConst gameConst = PbConfigManager.GetTables().TbGameConst.Get(1);
		_iconSize = ((gameConst != null && gameConst.FloatArray != null && gameConst.FloatArray.Count >= 2) ? new Vector2(gameConst.FloatArray.get_Item(0), gameConst.FloatArray.get_Item(1)) : new Vector2(310f, 118f));
		Refresh();
	}

	protected override void OnClose()
	{
		accountBtnItem.RemoveListeners();
		Signals.Get<ApplyDecorationSignal>().RemoveListener(OnApplyDecorationSignal);
		Signals.Get<DecorationExpiredSignal>().RemoveListener(OnDecorationExpired);
		if (_listDataBubble != null)
		{
			CollectionPool<List<DecorationSort>, DecorationSort>.Release(_listDataBubble);
			_listDataBubble = null;
		}
		MonoSingleton<LobbyFactory>.Instance.RecycleUserDecoration(_userDecorationInfo);
		_userDecorationInfo = default;
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void Refresh()
	{
		RefreshHead();
		RefreshBubble();
	}

	private void RefreshHead()
	{
		ModelPlayer model = ModelFacade4All.GetModel<ModelPlayer>();
		UserHeadItemView component = monoData.UserHeadItemView.GetComponent<UserHeadItemView>();
		if (component != null)
		{
			component.Refresh(model.UserData.head.headId, model.UserData.head.frameId, model.UserData.Level);
		}
		monoData.txtUsername.SetText(model.RoleName);
	}

	private void RefreshBubble()
	{
		if (_listDataBubble == null)
		{
			return;
		}
		_listDataBubble.Clear();
		List<DecorationConfig> dataList = PbConfigManager.GetTables().TbDecoration.DataList;
		ModelPlayer model = ModelFacade4All.GetModel<ModelPlayer>();
		ModelDecoration model2 = ModelFacade4All.GetModel<ModelDecoration>();
		foreach (DecorationConfig item2 in dataList)
		{
			if (item2.Type == 4 && item2.Order != 0)
			{
				DecorationSort item = new DecorationSort
				{
					tbData = item2,
					owned = model2.IsOnwed(item2.Id)
				};
				_listDataBubble.Add(item);
			}
		}
		_listDataBubble.Sort(TableUtils.SortDecoration);
		model2.LookDecoration(model.UserData.head.headId, 4);
		_selectIndex = Mathf.Max(0, _listDataBubble.FindIndex(MatchBubble));
		monoData.scrollBubble.ClearSelect();
		monoData.scrollBubble.Clear();
		monoData.scrollBubble.SetUpdateFunc(UpdateBubbleLoopCell);
		monoData.scrollBubble.SetSelectChangeCallback(OnBubbleSelectChange);
		monoData.scrollBubble.UpdateScrollView(_listDataBubble, _selectIndex);
		OnBubbleSelectChange(-1, _selectIndex);
	}

	private void RefreshListSelection()
	{
		monoData.scrollBubble.UpdateDataIncrementally();
	}

	private bool MatchBubble(DecorationSort headSort)
	{
		ModelPlayer model = ModelFacade4All.GetModel<ModelPlayer>();
		return headSort.tbData.Id == model.UserData.head.bubbleId;
	}

	private void OnBubbleSelectChange(int oldIndex, int newIndex)
	{
		if (newIndex < 0 || newIndex >= _listDataBubble.Count)
		{
			return;
		}
		ModelDecoration model = ModelFacade4All.GetModel<ModelDecoration>();
		ModelPlayer model2 = ModelFacade4All.GetModel<ModelPlayer>();
		DecorationSort decorationSort = _listDataBubble.get_Item(newIndex);
		MonoSingleton<LobbyFactory>.Instance.RecycleUserDecoration(_userDecorationInfo);
		if (!string.IsNullOrEmpty(decorationSort.tbData.Prefab))
		{
			_userDecorationInfo = MonoSingleton<LobbyFactory>.Instance.PopUserDecoration(decorationSort.tbData.Id, monoData.transBubble, Vector3.zero, Vector3.zero, Vector3.one);
			if (_userDecorationInfo.gObj != null)
			{
				UserBubbleItemView component = _userDecorationInfo.gObj.GetComponent<UserBubbleItemView>();
				if (component != null)
				{
					component.SetText(582uL);
					component.CalcuRect(360f);
				}
			}
		}
		accountBtnItem.RefreshInfo(decorationSort.tbData);
		_selectIndex = newIndex;
		model.LookDecoration(decorationSort.tbData.Id, 4);
		monoData.scrollBubble.UpdateItem(newIndex);
		int bubbleId = model2.UserData.head.bubbleId;
		bool flag = decorationSort.tbData != null && model.IsOnwed(decorationSort.tbData.Id);
		accountBtnItem.RefreshBtn(decorationSort.tbData, decorationSort.tbData != null && bubbleId == decorationSort.tbData.Id, flag ? model.GetOwnedDecoration(decorationSort.tbData.Id) : null);
	}

	private void UpdateBubbleLoopCell(int index, AUILoopCell cell)
	{
		UserBubbleLoopCell loopCell = cell as UserBubbleLoopCell;
		loopCell.button.interactable = _selectIndex != index;
		ModelPlayer model = ModelFacade4All.GetModel<ModelPlayer>();
		ModelDecoration model2 = ModelFacade4All.GetModel<ModelDecoration>();
		if (index < 0 || index >= _listDataBubble.Count)
		{
			return;
		}
		DecorationSort decorationSort = _listDataBubble.get_Item(index);
		UIUtils.SetImage(decorationSort.tbData.Icon, loopCell.imgBubble);
		if (index == 0)
		{
			loopCell.txtBubble.SetText(string.Empty);
			loopCell.imgBubble.rectTransform.sizeDelta = _iconSize;
		}
		else
		{
			loopCell.txtBubble.SetTBText(582);
			loopCell.imgBubble.SetNativeSize();
		}
		if (loopCell.qualityItem != null)
		{
			loopCell.qualityItem.SetQuality(decorationSort.tbData.Quality);
		}
		ResourceItem resourceItem = new ResourceItem(decorationSort.tbData.Id, EResourceItemType.Decoration);
		if (loopCell._labelItem != null)
		{
			loopCell._labelItem.RefreshLabel(resourceItem.GetTag(), EItemLabelType.Small);
		}
		loopCell.SetLock(!decorationSort.owned);
		loopCell.goEquiped.SetActive(model.UserData.head.bubbleId == decorationSort.tbData.Id);
		loopCell.goSelect.SetActive(index == _selectIndex);
		loopCell.goReddot.SetActive(model2.IsNew(decorationSort.tbData.Id, 4));
		DecorationData decoData = model2.GetOwnedDecoration(decorationSort.tbData.Id);
		bool flag = decoData != null && decoData.IsInTrial();
		UIUtils.SetActive(loopCell.goTrialCard, flag);
		if (flag)
		{
			loopCell._trialTimer = MonoSingleton<TimerManager>.Instance.AddTimer(() =>
			{
				UIUtils.SetActive(loopCell.goTrialCard, decoData.IsInTrial());
				if (!decoData.IsInTrial())
				{
					loopCell.DestroyTrialTimer();
				}
			}, 0f, -1, 1f);
		}
		else
		{
			loopCell.DestroyTrialTimer();
		}
	}

	private void RefreshBtnConfirm(DecorationConfig tbDecoration)
	{
		ModelDecoration model = ModelFacade4All.GetModel<ModelDecoration>();
		int bubbleId = _modelPlayer.UserData.head.bubbleId;
		bool flag = tbDecoration != null && model.IsOnwed(tbDecoration.Id);
		accountBtnItem.RefreshBtn(tbDecoration, tbDecoration != null && bubbleId == tbDecoration.Id, flag ? model.GetOwnedDecoration(tbDecoration.Id) : null);
	}

	private void OnApplyDecorationSignal()
	{
		if (_selectIndex < _listDataBubble.Count)
		{
			RefreshBtnConfirm(_listDataBubble.get_Item(_selectIndex).tbData);
			RefreshListSelection();
		}
	}

	private void OnDecorationExpired(int decoId)
	{
		if (_listDataBubble.FindIndex((DecorationSort data) => data.tbData.Id == decoId) >= 0)
		{
			Refresh();
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoUserBubblePanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
