using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Enum;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIPlayerProfileSetting : UIBaseWindow
{
	protected class UIB_UIPlayerProfileSetting
	{
		public GameObject topLeftBack { get; protected set; }

		public GameObject playerProfileInfo { get; protected set; }

		public GameObject kanbanSetting { get; protected set; }

		public GameObject kanbanBgSetting { get; protected set; }

		public GameObject toggles { get; protected set; }

		public GameObject playerProfileEditHeros { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("topLeftBack", out var value);
			topLeftBack = value;
			__binding.TryGetVariableValue<GameObject>("playerProfileInfo", out var value2);
			playerProfileInfo = value2;
			__binding.TryGetVariableValue<GameObject>("kanbanSetting", out var value3);
			kanbanSetting = value3;
			__binding.TryGetVariableValue<GameObject>("kanbanBgSetting", out var value4);
			kanbanBgSetting = value4;
			__binding.TryGetVariableValue<GameObject>("toggles", out var value5);
			toggles = value5;
			__binding.TryGetVariableValue<GameObject>("playerProfileEditHeros", out var value6);
			playerProfileEditHeros = value6;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIPlayerProfileSetting",
		layer = EUILayer.Normal,
		isFullScreen = true
	};

	private UIN_PlayerProfileSettingInfo _playerProfileInfo;

	private UIN_KanbanSetting _kanbanSetting;

	private UIN_KanbanBgSetting _kanbanBgSetting;

	private UIN_PlayerProfileEditHeros _playerProfileEditHeros;

	private PrearrangedListAdapter<UIN_CommonToggleOn> _toggleTabs;

	private int _currentIndex;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIPlayerProfileSetting ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIPlayerProfileSetting();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		InitChildNode<UIN_TopLeftBack>(ui.topLeftBack, showFollowParent: true);
		_toggleTabs = InitPrearrangedList<UIN_CommonToggleOn>(ui.toggles, OnTabChanges);
		_toggleTabs.InitSelector(UnitSelectType.ByExToggle, OnTabSelected);
		_playerProfileInfo = InitChildNode<UIN_PlayerProfileSettingInfo>(ui.playerProfileInfo);
		_kanbanSetting = InitChildNode<UIN_KanbanSetting>(ui.kanbanSetting);
		_kanbanBgSetting = InitChildNode<UIN_KanbanBgSetting>(ui.kanbanBgSetting);
		_playerProfileEditHeros = InitChildNode<UIN_PlayerProfileEditHeros>(ui.playerProfileEditHeros);
	}

	protected override void OnShow(UIBaseData data)
	{
		_currentIndex = (data as UD_PlayerProfileSetting)?.index ?? 0;
		RefreshView();
		_playerProfileEditHeros.Hide();
	}

	protected override void OnHide()
	{
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return null;
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener<PlayerInfoKey>(MsgEventType.PlayerInfoChanged, OnPlayerInfoChanged);
	}

	private void OnPlayerInfoChanged(PlayerInfoKey key)
	{
		RefreshView();
	}

	protected override void OnDispose()
	{
	}

	private void RefreshView()
	{
		_toggleTabs?.RefillCells(3, _currentIndex);
	}

	private void OnTabSelected(int index, UIN_CommonToggleOn node, bool isOn)
	{
		if (isOn)
		{
			_currentIndex = index;
			_playerProfileEditHeros?.Hide();
			RefreshChildView();
		}
	}

	private void OnTabChanges(UIN_CommonToggleOn cell, int index)
	{
		cell.Show(index);
	}

	private void RefreshChildView()
	{
		_playerProfileInfo?.Hide();
		_kanbanSetting?.Hide();
		_kanbanBgSetting?.Hide();
		switch (_currentIndex)
		{
		case 0:
			_playerProfileInfo?.Show(OpenPlayerProfileEditHeros);
			break;
		case 1:
			_kanbanSetting?.Show();
			break;
		case 2:
			_kanbanBgSetting?.Show();
			break;
		}
	}

	private void OpenPlayerProfileEditHeros()
	{
		_playerProfileEditHeros.Show();
	}
}
