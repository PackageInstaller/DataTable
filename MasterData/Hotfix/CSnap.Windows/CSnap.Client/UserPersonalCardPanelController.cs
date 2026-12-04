using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class UserPersonalCardPanelController : APanelController
{
	private MonoUserPersonalCardPanelController monoData;

	private MonofriendListItem monofriendListItem;

	private MonoFriendInfoFloatingPanelController monoFriendInfoFloatingPanel;

	private FriendInfoFloatingItemView _friendInfoFloatingItemView;

	private FriendMainCellItemView _friendMainCellItemView;

	private List<DecorationSort> _listDataPersonalCard;

	private int _selectIndex;

	private ModelPlayer _modelPlayer;

	private LinkedList<UserPersonalCardShowType> showList = new LinkedList<UserPersonalCardShowType>();

	private LinkedListNode<UserPersonalCardShowType> currentShow;

	private LobbyUserCardInfo _userCardInfo;

	[SerializeField]
	public AccountBtnItem accountBtnItem;

	protected override void OnOpen()
	{
		Signals.Get<ApplyDecorationSignal>().AddListener(OnApplyDecorationSignal);
		Signals.Get<DecorationExpiredSignal>().AddListener(OnDecorationExpired);
		_modelPlayer = ModelFacade4All.GetModel<ModelPlayer>();
		showList.AddLast(UserPersonalCardShowType.PersonalPage);
		showList.AddLast(UserPersonalCardShowType.Show);
		showList.AddLast(UserPersonalCardShowType.FriendList);
		currentShow = showList.First;
		_friendInfoFloatingItemView = monoData.goFriendInfoFloatingPanelController.GetComponent<FriendInfoFloatingItemView>();
		_friendMainCellItemView = monoData.goFriendListItem.GetComponent<FriendMainCellItemView>();
		_listDataPersonalCard = CollectionPool<List<DecorationSort>, DecorationSort>.Get();
		if (accountBtnItem == null)
		{
			accountBtnItem = monoData.transAccountBtnItem.GetComponent<AccountBtnItem>();
		}
		accountBtnItem.AddListeners();
		RoleDetailsGoController.Instance.ClearAll();
		Refresh();
	}

	protected override void OnClose()
	{
		accountBtnItem.RemoveListeners();
		Signals.Get<ApplyDecorationSignal>().RemoveListener(OnApplyDecorationSignal);
		Signals.Get<DecorationExpiredSignal>().RemoveListener(OnDecorationExpired);
		if (_listDataPersonalCard != null)
		{
			CollectionPool<List<DecorationSort>, DecorationSort>.Release(_listDataPersonalCard);
			_listDataPersonalCard = null;
		}
		RecycleUserCard();
	}

	protected override void OnReset()
	{
		UIUtils.DoCamera(TbFormationCamera.Instance.GetUserInfoCameraData());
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
		RefreshPersonalCard();
	}

	private void RefreshHead()
	{
		_friendInfoFloatingItemView.RefreshUser(null);
		_friendMainCellItemView.RefreshUser(null);
	}

	private void RefreshPersonalCard()
	{
		SwitchPreview();
		if (_listDataPersonalCard == null)
		{
			return;
		}
		_listDataPersonalCard.Clear();
		List<DecorationConfig> dataList = PbConfigManager.GetTables().TbDecoration.DataList;
		ModelDecoration model = ModelFacade4All.GetModel<ModelDecoration>();
		foreach (DecorationConfig item2 in dataList)
		{
			if (item2.Type == 3 && item2.Order != 0)
			{
				DecorationSort item = new DecorationSort
				{
					tbData = item2,
					owned = model.IsOnwed(item2.Id)
				};
				_listDataPersonalCard.Add(item);
			}
		}
		_listDataPersonalCard.Sort(TableUtils.SortDecoration);
		model.LookDecoration(_modelPlayer.UserData.head.cardId, 3);
		_selectIndex = Mathf.Max(0, _listDataPersonalCard.FindIndex(MatchPersonalCard));
		monoData.scrollDecorationCard.ClearSelect();
		monoData.scrollDecorationCard.Clear();
		monoData.scrollDecorationCard.SetUpdateFunc(UpdatePersonalCardLoopCell);
		monoData.scrollDecorationCard.SetSelectChangeCallback(OnPersonalCardSelectChange);
		monoData.scrollDecorationCard.UpdateScrollView(_listDataPersonalCard, _selectIndex);
		OnPersonalCardSelectChange(-1, _selectIndex);
	}

	private void RefreshListSelection()
	{
		monoData.scrollDecorationCard.UpdateDataIncrementally();
	}

	private void OnPersonalCardSelectChange(int oldIndex, int newIndex)
	{
		if (newIndex >= 0 && newIndex < _listDataPersonalCard.Count)
		{
			ModelDecoration model = ModelFacade4All.GetModel<ModelDecoration>();
			DecorationSort decorationSort = _listDataPersonalCard.get_Item(newIndex);
			if (!string.IsNullOrEmpty(decorationSort.tbData.Prefab))
			{
				RecycleUserCard();
				_userCardInfo = MonoSingleton<LobbyFactory>.Instance.PopUserCardBG(decorationSort.tbData.Id);
				_friendInfoFloatingItemView.RefreshDecoration(_modelPlayer.UserData.head.headId, _modelPlayer.UserData.head.frameId, decorationSort.tbData.Id, _modelPlayer.UserData.head.honorificId);
				_friendMainCellItemView.RefreshDecoration(_modelPlayer.UserData.head.headId, _modelPlayer.UserData.head.frameId, decorationSort.tbData.Id, _modelPlayer.UserData.head.honorificId);
			}
			accountBtnItem.RefreshInfo(decorationSort.tbData);
			_selectIndex = newIndex;
			model.LookDecoration(decorationSort.tbData.Id, 3);
			int cardId = _modelPlayer.UserData.head.cardId;
			bool flag = decorationSort.tbData != null && model.IsOnwed(decorationSort.tbData.Id);
			accountBtnItem.RefreshBtn(decorationSort.tbData, decorationSort.tbData != null && cardId == decorationSort.tbData.Id, flag ? model.GetOwnedDecoration(decorationSort.tbData.Id) : null);
		}
	}

	private bool MatchPersonalCard(DecorationSort headSort)
	{
		ModelPlayer model = ModelFacade4All.GetModel<ModelPlayer>();
		return headSort.tbData.Id == model.UserData.head.cardId;
	}

	private void UpdatePersonalCardLoopCell(int index, AUILoopCell cell)
	{
		UIPersonalCardLoopCell loopCell = cell as UIPersonalCardLoopCell;
		ModelPlayer model = ModelFacade4All.GetModel<ModelPlayer>();
		ModelDecoration model2 = ModelFacade4All.GetModel<ModelDecoration>();
		if (index < 0 || index >= _listDataPersonalCard.Count)
		{
			return;
		}
		DecorationSort decorationSort = _listDataPersonalCard.get_Item(index);
		if (!(loopCell != null))
		{
			return;
		}
		loopCell.button.interactable = index != _selectIndex;
		UIUtils.SetImageAsync(decorationSort.tbData.Icon, loopCell.imgPersonalCard);
		loopCell.SetLock(!decorationSort.owned);
		loopCell.goUse.gameObject.SetActive(model.UserData.head.cardId == decorationSort.tbData.Id);
		loopCell.goSelectBg.gameObject.SetActive(index == _selectIndex);
		if (loopCell.qualityItem != null)
		{
			loopCell.qualityItem.SetQuality(decorationSort.tbData.Quality);
		}
		ResourceItem resourceItem = new ResourceItem(decorationSort.tbData.Id, EResourceItemType.Decoration);
		if (loopCell.labelItem != null)
		{
			loopCell.labelItem.RefreshLabel(resourceItem.GetTag(), EItemLabelType.Small);
		}
		loopCell.reddot.SetActive(model2.IsNew(decorationSort.tbData.Id, 3));
		if (currentShow.Value != UserPersonalCardShowType.PersonalPage)
		{
			return;
		}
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
		int cardId = _modelPlayer.UserData.head.cardId;
		bool flag = tbDecoration != null && model.IsOnwed(tbDecoration.Id);
		accountBtnItem.RefreshBtn(tbDecoration, tbDecoration != null && cardId == tbDecoration.Id, flag ? model.GetOwnedDecoration(tbDecoration.Id) : null);
	}

	private void OnApplyDecorationSignal()
	{
		if (_selectIndex < _listDataPersonalCard.Count)
		{
			RefreshBtnConfirm(_listDataPersonalCard.get_Item(_selectIndex).tbData);
			RefreshListSelection();
		}
	}

	private void OnDecorationExpired(int decoId)
	{
		if (currentShow.Value == UserPersonalCardShowType.PersonalPage && _listDataPersonalCard.FindIndex((DecorationSort data) => data.tbData.Id == decoId) >= 0)
		{
			Refresh();
		}
	}

	private void SwitchPreview()
	{
		Signals.Get<UserInfoGBShowSignal>().Dispatch(currentShow.Value != UserPersonalCardShowType.PersonalPage);
		switch (currentShow.Value)
		{
		case UserPersonalCardShowType.PersonalPage:
			monoData.txtSwitchTxt.SetText(586uL);
			UIUtils.SetActive(monoData.goFriendList.gameObject, flag: false);
			UIUtils.SetActive(monoData.goFriendPop.gameObject, flag: false);
			UIUtils.SetActive(monofriendListItem.transFriendListCardMask.gameObject, flag: false);
			UIUtils.SetActive(monoFriendInfoFloatingPanel.transFriendPopCard.gameObject, flag: false);
			_friendInfoFloatingItemView.Resize();
			break;
		case UserPersonalCardShowType.Show:
			monoData.txtSwitchTxt.SetText(587uL);
			UIUtils.SetActive(monoData.goFriendList.gameObject, flag: false);
			UIUtils.SetActive(monoData.goFriendPop.gameObject, flag: true);
			UIUtils.SetActive(monofriendListItem.transFriendListCardMask.gameObject, flag: false);
			UIUtils.SetActive(monoFriendInfoFloatingPanel.transFriendPopCard.gameObject, flag: true);
			_friendInfoFloatingItemView.PlayDecoration();
			break;
		case UserPersonalCardShowType.FriendList:
			monoData.txtSwitchTxt.SetText(588uL);
			UIUtils.SetActive(monoData.goFriendList.gameObject, flag: true);
			UIUtils.SetActive(monoData.goFriendPop.gameObject, flag: false);
			UIUtils.SetActive(monofriendListItem.transFriendListCardMask.gameObject, flag: true);
			UIUtils.SetActive(monoFriendInfoFloatingPanel.transFriendPopCard.gameObject, flag: false);
			_friendMainCellItemView.Resize();
			_friendMainCellItemView.PlayDecoration();
			break;
		}
	}

	private void RecycleUserCard()
	{
		if (!_userCardInfo.Equals(null))
		{
			MonoSingleton<LobbyFactory>.Instance.RecycleUserCard(_userCardInfo);
			_userCardInfo = default;
		}
	}

	private void OnBtnConfirmClick()
	{
		if (_selectIndex >= 0 && _selectIndex < _listDataPersonalCard.Count)
		{
			DecorationSort decorationSort = _listDataPersonalCard.get_Item(_selectIndex);
			ModelFacade4All.GetModel<ModelPlayer>().On_CS_ApplyDecoration(decorationSort.tbData.Id);
		}
	}

	private void OnBtnSwitchLeftBtnClick()
	{
		if (currentShow.Previous == null)
		{
			if (showList.Last != null)
			{
				currentShow = showList.Last;
				SwitchPreview();
			}
		}
		else
		{
			currentShow = currentShow.Previous;
			SwitchPreview();
		}
	}

	private void OnBtnSwitchRightBtnClick()
	{
		if (currentShow.Next == null)
		{
			if (showList.First != null)
			{
				currentShow = showList.First;
				SwitchPreview();
			}
		}
		else
		{
			currentShow = currentShow.Next;
			SwitchPreview();
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoUserPersonalCardPanelController>();
		}
		if (monofriendListItem == null)
		{
			monofriendListItem = monoData.goFriendListItem.GetComponent<MonofriendListItem>();
		}
		if (monoFriendInfoFloatingPanel == null)
		{
			monoFriendInfoFloatingPanel = monoData.goFriendInfoFloatingPanelController.GetComponent<MonoFriendInfoFloatingPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnSwitchLeftBtn.onClick.AddListener(OnBtnSwitchLeftBtnClick);
		monoData.btnSwitchRightBtn.onClick.AddListener(OnBtnSwitchRightBtnClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnSwitchLeftBtn.onClick.RemoveListener(OnBtnSwitchLeftBtnClick);
		monoData.btnSwitchRightBtn.onClick.RemoveListener(OnBtnSwitchRightBtnClick);
	}
}
