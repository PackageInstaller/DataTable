using System;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.USDK;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UISetting : UIBaseWindow
{
	protected class UIB_UISetting
	{
		public GameObject toggleGroups { get; protected set; }

		public ExButton button_Logout { get; protected set; }

		public GameObject setting_Other { get; protected set; }

		public GameObject setting_Audio { get; protected set; }

		public GameObject setting_Game { get; protected set; }

		public ExButtonBack button_Back { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("toggleGroups", out var value);
			toggleGroups = value;
			__binding.TryGetVariableValue<ExButton>("button_Logout", out var value2);
			button_Logout = value2;
			__binding.TryGetVariableValue<GameObject>("setting_Other", out var value3);
			setting_Other = value3;
			__binding.TryGetVariableValue<GameObject>("setting_Audio", out var value4);
			setting_Audio = value4;
			__binding.TryGetVariableValue<GameObject>("setting_Game", out var value5);
			setting_Game = value5;
			__binding.TryGetVariableValue<ExButtonBack>("button_Back", out var value6);
			button_Back = value6;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UISetting",
		layer = EUILayer.Middle,
		blurType = UIBlurType.All
	};

	private PrearrangedListAdapter<UIN_CommonToggleOn> settingTabs;

	private UIN_SettingGame settingGame;

	private UIN_SettingAudio settingAudio;

	private UIN_SettingOther _settingOther;

	private UIBaseNode currentNode;

	private UISettingTabType indexSelectedTab;

	private int _tabNum;

	private UISettingTabType _defaultTabType;

	private bool _showBattleButton;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UISetting ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UISetting();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		settingTabs = InitPrearrangedList<UIN_CommonToggleOn>(ui.toggleGroups, OnTabChanges);
		settingTabs.InitSelector(new UIListSelector<UIN_CommonToggleOn>.SelectorData
		{
			selectedType = UnitSelectType.ByExToggle,
			maxSelectCount = 1,
			onValueChanged = OnTabSelected
		});
		settingGame = InitChildNode<UIN_SettingGame>(ui.setting_Game);
		settingAudio = InitChildNode<UIN_SettingAudio>(ui.setting_Audio);
		_settingOther = InitChildNode<UIN_SettingOther>(ui.setting_Other);
		UISettingTabType[] array = (UISettingTabType[])Enum.GetValues(typeof(UISettingTabType));
		_tabNum = array.Length;
	}

	protected override void OnShow(UIBaseData data)
	{
		UD_Setting uD_Setting = data as UD_Setting;
		_defaultTabType = uD_Setting?.tabType ?? UISettingTabType.SettingGame;
		settingGame.SetShowBattleButton(uD_Setting?.showBattleButton ?? false);
		ShowView();
		_showBattleButton = uD_Setting?.showBattleButton ?? false;
		if (_showBattleButton)
		{
			Singleton<BattleManager>.Instance.Pause();
		}
	}

	protected override void OnHide()
	{
		currentNode?.Hide();
		currentNode = null;
		indexSelectedTab = UISettingTabType.SettingGame;
		if (_showBattleButton)
		{
			Singleton<BattleManager>.Instance.Resume();
		}
	}

	protected override void AddUGUIListener()
	{
		ui.button_Logout.onClick.AddListener(OnClickLogout);
		ui.button_Back.onClick.AddListener(OnClickBtnBack);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void OnClickBtnBack()
	{
		Close();
	}

	private void ShowView()
	{
		ShowSettingTabs();
	}

	private void ShowSettingTabs()
	{
		settingTabs.RefillCells(_tabNum, (int)_defaultTabType);
	}

	private void OnTabChanges(UIN_CommonToggleOn item, int index)
	{
		item.Show(index);
	}

	private void OnTabSelected(int index, UIN_CommonToggleOn item, bool isOn)
	{
		if (isOn)
		{
			ShowCurrent((UISettingTabType)index);
		}
	}

	private void ShowCurrent(UISettingTabType type)
	{
		Save(indexSelectedTab);
		currentNode?.Hide();
		currentNode = null;
		indexSelectedTab = type;
		switch (type)
		{
		case UISettingTabType.SettingGame:
			currentNode = settingGame;
			settingGame.Show();
			break;
		case UISettingTabType.SettingAudio:
			currentNode = settingAudio;
			settingAudio.Show();
			break;
		case UISettingTabType.SettingOther:
			currentNode = _settingOther;
			_settingOther.Show();
			break;
		}
	}

	private void Save(UISettingTabType type)
	{
		if (currentNode != null)
		{
			switch (type)
			{
			case UISettingTabType.SettingAudio:
				settingAudio.Save();
				break;
			case UISettingTabType.SettingGame:
				settingGame.Save();
				break;
			default:
				LogGame.LogWarning($"Toggle {type} do not support save yet.");
				break;
			case UISettingTabType.SettingOther:
				break;
			}
		}
	}

	private async UniTaskVoid OnClickLogoutAsync()
	{
		Save(indexSelectedTab);
		if (Singleton<SDKModule>.Instance.IsSDKMode())
		{
			IQIUSDK.Instance.logout();
			return;
		}
		await Singleton<GameServerModule>.Instance.Logout();
		Singleton<ProcedureFSM>.Instance.ChangeState<ProcedureReset>();
	}

	private void OnClickLogout()
	{
		NoticeModule.ShowNotice(APIUISettings.NoticeCid_LogOut, () =>
		{
			OnClickLogoutAsync().Forget();
		});
	}

	public override void Close()
	{
		Save(indexSelectedTab);
		base.Close();
	}
}
