using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class UserActionPanelController : APanelController
{
	private MonoUserActionPanelController monoData;

	[SerializeField]
	public AccountBtnItem accountBtnItem;

	private ModelPlayer _modelPlayer;

	private ModelTroop _modelTroop;

	private ModelDecoration _modelDecoration;

	private List<DecorationSort> _listGesture;

	private int _gestureIndex;

	protected override void OnOpen()
	{
		Signals.Get<RolePlayGestureFinishSignal>().AddListener(OnRolePlayGestureFinishSignal);
		_listGesture = CollectionPool<List<DecorationSort>, DecorationSort>.Get();
		_modelPlayer = ModelFacade4All.GetModel<ModelPlayer>();
		_modelTroop = ModelFacade4All.GetModel<ModelTroop>();
		_modelDecoration = ModelFacade4All.GetModel<ModelDecoration>();
		if (accountBtnItem == null)
		{
			accountBtnItem = monoData.transAccountBtnItem.GetComponent<AccountBtnItem>();
		}
		accountBtnItem.AddListeners();
		Signals.Get<SceneLightChange>().Dispatch(eLightMode.RoleDetails);
		Refresh();
	}

	protected override void OnClose()
	{
		Signals.Get<RolePlayGestureFinishSignal>().RemoveListener(OnRolePlayGestureFinishSignal);
		accountBtnItem.RemoveListeners();
		if (_listGesture != null)
		{
			CollectionPool<List<DecorationSort>, DecorationSort>.Release(_listGesture);
			_listGesture = null;
		}
		RoleDetailsGoController.Instance.PlayRoleIdleAnim();
		_gestureIndex = 0;
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void Refresh()
	{
		TroopUserData troop = _modelTroop.GetTroop(_modelTroop.CurTroopOutIndex);
		if (troop.aryTroopInfo.Length != 0)
		{
			TroopMemberInfo troopMemberInfo = troop.aryTroopInfo[0];
			FormationCamera gestureRolePos = TbFormationCamera.Instance.GetGestureRolePos();
			RoleDetailsGoController.Instance.PopPlayerLobbyRole(troopMemberInfo.id, gestureRolePos);
		}
		UIUtils.DoCamera(TbFormationCamera.Instance.GetGestureCameraData());
		if (_listGesture.Count == 0)
		{
			foreach (DecorationConfig data in PbConfigManager.GetTables().TbDecoration.DataList)
			{
				if (data.Type == 8 && data.Order != 0)
				{
					DecorationSort item = new DecorationSort
					{
						tbData = data,
						owned = _modelDecoration.IsOnwed(data.Id)
					};
					_listGesture.Add(item);
				}
			}
			_listGesture.Sort(TableUtils.SortDecoration);
		}
		monoData.scrollAction.ClearSelect();
		monoData.scrollAction.Clear();
		monoData.scrollAction.SetUpdateFunc(UpdateGestureCell);
		monoData.scrollAction.SetSelectChangeCallback(OnGestureSelectChange);
		monoData.scrollAction.UpdateScrollView(_listGesture, _gestureIndex);
		OnGestureSelectChange(-1, 0);
	}

	private void OnGestureSelectChange(int oldIndex, int newIndex)
	{
		if (newIndex >= 0 && newIndex < _listGesture.Count)
		{
			_gestureIndex = newIndex;
			DecorationConfig tbData = _listGesture.get_Item(newIndex).tbData;
			RoleDetailsGoController.Instance.PlayGesture(tbData.RelevanceId);
			RefreshBtnConfirm(tbData);
			accountBtnItem.RefreshInfo(tbData);
			UIHeadLoopCell uIHeadLoopCell = monoData.scrollAction.GetItem(newIndex) as UIHeadLoopCell;
			if (uIHeadLoopCell != null)
			{
				UIUtils.SetActive(uIHeadLoopCell.redDot, flag: false);
			}
			ModelFacade4All.GetModel<ModelDecoration>().LookDecoration(tbData.Id, 8);
		}
	}

	private void UpdateGestureCell(int index, AUILoopCell cell)
	{
		if (index < 0 || index >= _listGesture.Count)
		{
			return;
		}
		DecorationSort decorationSort = _listGesture.get_Item(index);
		DecorationConfig tbData = decorationSort.tbData;
		UIHeadLoopCell headCell = cell as UIHeadLoopCell;
		headCell.button.interactable = index != _gestureIndex;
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
		headCell.goUse.SetActive(value: false);
		headCell.goSelect.SetActive(_gestureIndex == index);
		UIUtils.SetActive(headCell.redDot, _modelDecoration.IsNew(tbData.Id, 8) && _modelDecoration.IsOnwed(tbData.Id));
		DecorationData decoData = _modelDecoration.GetOwnedDecoration(tbData.Id);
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

	private void OnRolePlayGestureFinishSignal()
	{
		if (_gestureIndex >= 0 && _gestureIndex < _listGesture.Count)
		{
			DecorationConfig tbData = _listGesture.get_Item(_gestureIndex).tbData;
			RoleDetailsGoController.Instance.PlayGesture(tbData.RelevanceId);
		}
	}

	private void RefreshBtnConfirm(DecorationConfig tbDecoration)
	{
		ModelDecoration model = ModelFacade4All.GetModel<ModelDecoration>();
		int headId = _modelPlayer.UserData.head.headId;
		bool flag = tbDecoration != null && model.IsOnwed(tbDecoration.Id);
		accountBtnItem.RefreshBtn(tbDecoration, tbDecoration != null && headId == tbDecoration.Id, flag ? model.GetOwnedDecoration(tbDecoration.Id) : null);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoUserActionPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
