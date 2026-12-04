using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIEquipInfo : UIBaseWindow
{
	protected class UIB_UIEquipInfo
	{
		public GameObject topLeftBack { get; protected set; }

		public GameObject toggleTab { get; protected set; }

		public RectTransform panel { get; protected set; }

		public GameObject equipDetail { get; protected set; }

		public ExButton buttonLock { get; protected set; }

		public GameObject iconLock { get; protected set; }

		public GameObject iconUnlock { get; protected set; }

		public GameObject assetBar { get; protected set; }

		public GameObject mask { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("topLeftBack", out var value);
			topLeftBack = value;
			__binding.TryGetVariableValue<GameObject>("toggleTab", out var value2);
			toggleTab = value2;
			__binding.TryGetVariableValue<RectTransform>("panel", out var value3);
			panel = value3;
			__binding.TryGetVariableValue<GameObject>("equipDetail", out var value4);
			equipDetail = value4;
			__binding.TryGetVariableValue<ExButton>("buttonLock", out var value5);
			buttonLock = value5;
			__binding.TryGetVariableValue<GameObject>("iconLock", out var value6);
			iconLock = value6;
			__binding.TryGetVariableValue<GameObject>("iconUnlock", out var value7);
			iconUnlock = value7;
			__binding.TryGetVariableValue<GameObject>("assetBar", out var value8);
			assetBar = value8;
			__binding.TryGetVariableValue<GameObject>("mask", out var value9);
			mask = value9;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIEquipInfo",
		layer = EUILayer.Normal,
		isFullScreen = true
	};

	private PrearrangedListAdapter<UIN_EquipInfoTab> tabs;

	private UIN_EquipInfoDetail detail;

	private UIN_EquipInfoLevel _upLvNode;

	private UIN_EquipInfoStar _upStarNode;

	private UIN_EquipInfoReborn _rebornNode;

	private bool isLock;

	private bool[] _childLoading = new bool[4];

	private UIBaseNode currView;

	public override IUICreateConfig createConfig => _createConfig;

	private UD_EquipInfo udEquip => _data as UD_EquipInfo;

	protected UIB_UIEquipInfo ui { get; set; }

	private UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIEquipInfo();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		tabs = InitPrearrangedList<UIN_EquipInfoTab>(ui.toggleTab, OnTabChanged);
		detail = InitChildNode<UIN_EquipInfoDetail>(ui.equipDetail);
		ui.buttonLock.onClick.AddListener(OnClickLock);
		InitChildNode<UIN_TopLeftBack>(ui.topLeftBack, showFollowParent: true);
		InitChildNode<UIN_AssetBar>(ui.assetBar, showFollowParent: true).Show(APIUIEquip.assetBarItems);
		isUpdate = true;
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		detail.ResetSwitchEffect();
	}

	private void OnClickLock()
	{
		SendChangeLock().Forget();
	}

	private async UniTaskVoid SendChangeLock()
	{
		bool bIsLock = !isLock;
		if ((await EquipmentModule.NetCore.CS_lockEquip(new List<long> { udEquip.equipItem.id }, bIsLock)).IsSuccess)
		{
			isLock = bIsLock;
			ViewBtn();
			ViewCurrPanel();
		}
	}

	protected override void OnDispose()
	{
		tabs = null;
		detail = null;
		_upLvNode = null;
		_upStarNode = null;
		_rebornNode = null;
		currView = null;
		isLock = false;
	}

	protected override void OnShow(UIBaseData data)
	{
		Refresh();
	}

	protected override void AddMsgListeners()
	{
	}

	private void OnMsgEquipSkinChanged()
	{
		ViewCurrPanel();
	}

	public void ChangeEquip(bool isNext)
	{
		int equipIndex = udEquip.equipIndex;
		int num = 0;
		num = ((!isNext) ? Math.Max(equipIndex - 1, 0) : Math.Min(equipIndex + 1, udEquip.equipCount));
		if (num != equipIndex)
		{
			udEquip.ChangeEquip(num);
			Refresh();
		}
	}

	public void Refresh()
	{
		isLock = udEquip.equipItem.isLock;
		ViewTab();
		ViewBtn();
		ViewCurrPanel();
	}

	private void ViewBtn()
	{
		ui.iconLock.SetActive(isLock);
		ui.iconUnlock.SetActive(!isLock);
	}

	private void ViewTab()
	{
		ItemEquipmentData equipItem = udEquip.equipItem;
		if (equipItem.star == 1 && equipItem.level == 1 && udEquip.viewType == UIEquipInfoTabType.Reborn)
		{
			udEquip.viewType = UIEquipInfoTabType.Details;
		}
		tabs.RefillCells(4, -1);
	}

	private void OnTabChanged(UIN_EquipInfoTab item, int index)
	{
		ItemEquipmentData equipItem = udEquip.equipItem;
		item.RegisterOnNavigateRequested(NavigateTo);
		item.Show(index, APIUIEquip.GetInfoTabName(index), equipItem.id);
		item.SetSelected(index == (int)udEquip.viewType);
		if (index == 3 && equipItem.star == 1 && equipItem.level == 1)
		{
			item.Hide();
		}
	}

	private void NavigateTo(UIEquipInfoTabType page)
	{
		udEquip.viewType = page;
		Refresh();
	}

	private void ViewCurrPanel()
	{
		ShowLockBtn(isShow: true);
		ui.mask.SetActive(value: true);
		switch (udEquip.viewType)
		{
		case UIEquipInfoTabType.Details:
			ViewDetails();
			break;
		case UIEquipInfoTabType.UpLv:
			ViewUpLv().Forget();
			break;
		case UIEquipInfoTabType.UpStar:
			ViewUpStar().Forget();
			break;
		case UIEquipInfoTabType.Reborn:
			ViewReborn().Forget();
			break;
		}
	}

	private void ViewDetails()
	{
		if (currView != null && currView != detail)
		{
			currView.Hide();
		}
		currView = detail;
		detail.Show(udEquip);
		ui.mask.SetActive(value: false);
	}

	private async UniTaskVoid ViewUpLv()
	{
		if (_childLoading[1])
		{
			return;
		}
		if (_upLvNode == null)
		{
			string infoNodePrefabAssetPath = APIUIEquip.GetInfoNodePrefabAssetPath(UIEquipInfoTabType.UpLv);
			if (string.IsNullOrEmpty(infoNodePrefabAssetPath))
			{
				return;
			}
			try
			{
				_childLoading[1] = true;
				_upLvNode = await InitChildNodeAsync<UIN_EquipInfoLevel>(infoNodePrefabAssetPath, ui.panel);
			}
			finally
			{
				_childLoading[1] = false;
			}
		}
		if (udEquip.viewType == UIEquipInfoTabType.UpLv)
		{
			if (currView != null && currView != _upLvNode)
			{
				currView.Hide();
			}
			currView = _upLvNode;
			_upLvNode?.Show(udEquip);
			ui.mask.SetActive(value: false);
		}
	}

	private async UniTaskVoid ViewUpStar()
	{
		if (_childLoading[2])
		{
			return;
		}
		if (_upStarNode == null)
		{
			string infoNodePrefabAssetPath = APIUIEquip.GetInfoNodePrefabAssetPath(UIEquipInfoTabType.UpStar);
			if (string.IsNullOrEmpty(infoNodePrefabAssetPath))
			{
				return;
			}
			try
			{
				_childLoading[2] = true;
				_upStarNode = await InitChildNodeAsync<UIN_EquipInfoStar>(infoNodePrefabAssetPath, ui.panel);
			}
			finally
			{
				_childLoading[2] = false;
			}
		}
		if (udEquip.viewType == UIEquipInfoTabType.UpStar)
		{
			if (currView != null && currView != _upStarNode)
			{
				currView.Hide();
			}
			currView = _upStarNode;
			_upStarNode?.Show(udEquip);
			ui.mask.SetActive(value: false);
		}
	}

	private async UniTaskVoid ViewReborn()
	{
		if (_childLoading[3])
		{
			return;
		}
		if (_rebornNode == null)
		{
			string infoNodePrefabAssetPath = APIUIEquip.GetInfoNodePrefabAssetPath(UIEquipInfoTabType.Reborn);
			if (string.IsNullOrEmpty(infoNodePrefabAssetPath))
			{
				return;
			}
			try
			{
				_childLoading[3] = true;
				_rebornNode = await InitChildNodeAsync<UIN_EquipInfoReborn>(infoNodePrefabAssetPath, ui.panel);
			}
			finally
			{
				_childLoading[3] = false;
			}
		}
		if (udEquip.viewType == UIEquipInfoTabType.Reborn)
		{
			if (currView != null && currView != _rebornNode)
			{
				currView.Hide();
			}
			currView = _rebornNode;
			_rebornNode?.Show(udEquip);
			ui.mask.SetActive(value: false);
		}
	}

	public void ShowEquipPicture()
	{
	}

	public void ShowLockBtn(bool isShow)
	{
		ui.buttonLock.gameObject.SetActive(isShow);
	}
}
