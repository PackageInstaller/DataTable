using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class PVPLobbyRoomSettingsUITask(string _1) : UITask(typeof(PVPLobbyRoomSettingsUITask).Name)
{
	private const string m_roomLobbyKey = "RoomLobbyKey";

	private const string m_settingTypeKey = "SettingTypeKey";

	private PVPLobbyRoomSettingsUICtrl m_mainCtrl;

	private PVPLobbyRoomInitInfo m_roomInitInfo;

	private PVPLobbyRoomBaseInfo m_roomInfo;

	private int m_roomId;

	private UIIntent m_roomLobbyUIIntent;

	private PVPLobbyettingsType m_settingsType;

	private bool m_isChange;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "PVPLobbyRoomSettingsUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LiuHuoPrefab_ABS/LiuHuoSetupUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "PVPLobbyRoomSettingsUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PVPLobbyRoomSettingsUICtrl"),
			m_ctrlName = "PVPLobbyRoomSettingsUICtrl"
		}
	};

	private bool IsBanPick => m_roomInitInfo.GameInitParams.get_Item(GameInitParamType.PVPLobby_BattleMode) != 1;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static PVPLobbyRoomSettingsUITask StartUITask(UIIntent _1 = null, PVPLobbyettingsType _1 = PVPLobbyettingsType.Normal)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(PVPLobbyRoomSettingsUITask).Name);
		uIIntentCustom.SetParam("RoomLobbyKey", _1);
		uIIntentCustom.SetParam("SettingTypeKey", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom) is PVPLobbyRoomSettingsUITask result))
		{
			Debug.LogError("start PVPLobbyRoomSettingsUITask error! ");
			return null;
		}
		return result;
	}

	public static void StopUITask()
	{
		if (UIManager.Instance.FindUITaskWithName(typeof(PVPLobbyRoomSettingsUITask).Name, _1: false) is PVPLobbyRoomSettingsUITask pVPLobbyRoomSettingsUITask)
		{
			pVPLobbyRoomSettingsUITask.Stop();
		}
	}

	private void InitDataFromUIIntent(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_roomLobbyUIIntent = uIIntentCustom.GetClassParam<UIIntent>("RoomLobbyKey");
			m_settingsType = uIIntentCustom.GetStructParam<PVPLobbyettingsType>("SettingTypeKey");
			m_roomInfo = PVPLobbyRoomUtil.GetRoomInfo();
			if (m_roomInfo == null)
			{
				m_roomInitInfo = new PVPLobbyRoomInitInfo();
				m_roomInitInfo.BattleSceneId = ConfigDataPVPLobbySetupInfo.Default.BattleSceneIds.get_Item(0);
				m_roomInitInfo.RoomType = PVPLobbyRoomType.Public;
				m_roomInitInfo.GameInitParams = new Dictionary<GameInitParamType, int>(PVPLobbyUtils.DefaultRoomSettings);
			}
			else
			{
				m_roomInfo = PVPLobbyRoomUtil.GetRoomInfo();
				m_roomId = m_roomInfo.RoomId;
				m_roomInitInfo = m_roomInfo.InitInfo._0024Ikb();
			}
		}
		m_isChange = false;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitDataFromUIIntent(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnQuitBtnClick -= OnQuitBtnClick;
			m_mainCtrl.EventOnConfirmBtnClick -= OnCreateOrModifyRoom;
			m_mainCtrl.EventOnPanleTypeBtnClick -= OnPanleTypeBtnClick;
			m_mainCtrl.EventOnSetBattleMode -= OnSetBattleMode;
			m_mainCtrl.EventOnSetBanPick -= OnSetBanPick;
			m_mainCtrl.EventOnSetFormationCharNum -= OnSetFormationCharNum;
			m_mainCtrl.EventOnSetOtherSetting -= OnSetOtherSetting;
			m_mainCtrl.EventOnSetDanAtLeast -= OnSetDanAtLeast;
			m_mainCtrl.EventOnMapSelectBtnClick -= OnMapSelectBtnClick;
			m_mainCtrl.EventOnRankSliderChange -= OnRankSliderChange;
		}
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitDataFromUIIntent(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
	}

	protected override void OnTick()
	{
		base.OnTick();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as PVPLobbyRoomSettingsUICtrl;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnQuitBtnClick += OnQuitBtnClick;
			m_mainCtrl.EventOnConfirmBtnClick += OnCreateOrModifyRoom;
			m_mainCtrl.EventOnPanleTypeBtnClick += OnPanleTypeBtnClick;
			m_mainCtrl.EventOnSetBattleMode += OnSetBattleMode;
			m_mainCtrl.EventOnSetBanPick += OnSetBanPick;
			m_mainCtrl.EventOnSetFormationCharNum += OnSetFormationCharNum;
			m_mainCtrl.EventOnSetOtherSetting += OnSetOtherSetting;
			m_mainCtrl.EventOnSetDanAtLeast += OnSetDanAtLeast;
			m_mainCtrl.EventOnMapSelectBtnClick += OnMapSelectBtnClick;
			m_mainCtrl.EventOnRankSliderChange += OnRankSliderChange;
		}
	}

	protected override void UpdateView()
	{
		if (m_mainCtrl == null)
		{
			Debug.LogError("PVPLobbyRoomSettingsUITask UpdateView m_mainCtrl = null");
			return;
		}
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			m_mainCtrl.ClearInputFile(m_roomInitInfo.RoomName, m_roomInitInfo.RoomPwd);
			PlayUIProcess(m_mainCtrl.CreateShowUIProcess(_1: true));
		}
		m_mainCtrl.UpdateView(m_roomInitInfo, m_settingsType);
	}

	protected override void PostUpdateView()
	{
	}

	private void OnQuitBtnClick()
	{
		PlayUIProcess(m_mainCtrl.CreateShowUIProcess(_1: false), _1: true, delegate
		{
			Stop();
		});
	}

	private void OnPanleTypeBtnClick(PVPLobbyettingsType _1)
	{
		m_settingsType = _1;
		UpdateView();
	}

	private void OnCreateOrModifyRoom()
	{
		if (Singleton<SensitiveWordManager>.Default._0024ldb("", m_mainCtrl.RoomName))
		{
			CommonUtility.ShowErrorCodeStringInfo(-7);
			return;
		}
		if (m_mainCtrl.RoomName.Length == 0)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PVPLobbyRoomNameEmpty);
			return;
		}
		if (m_roomInitInfo.RoomName != m_mainCtrl.RoomName)
		{
			SetChange();
			m_roomInitInfo.RoomName = m_mainCtrl.RoomName;
		}
		if (m_roomInitInfo.RoomPwd != m_mainCtrl.RoomPwd)
		{
			string roomPwd = m_mainCtrl.RoomPwd;
			for (int i = 0; i < roomPwd.Length; i++)
			{
				char c = roomPwd.get_Chars(i);
				if (c < '0' || c > '9')
				{
					m_mainCtrl.RoomPwd = m_roomInitInfo.RoomPwd;
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PVPLobbyPwdError);
					return;
				}
			}
			SetChange();
			m_roomInitInfo.RoomPwd = m_mainCtrl.RoomPwd;
		}
		if (m_roomInitInfo.RoomPwd.Length > 0)
		{
			m_roomInitInfo.RoomType = PVPLobbyRoomType.Private;
		}
		else
		{
			m_roomInitInfo.RoomType = PVPLobbyRoomType.Public;
		}
		if (m_roomInfo == null)
		{
			new PVPLobbyRoomCreateReqNetTask(m_roomInitInfo).Send((PVPLobbyRoomCreateReqNetTask pVPLobbyRoomCreateReqNetTask) =>
			{
				if (pVPLobbyRoomCreateReqNetTask.Result == 0)
				{
					if (UIManager.Instance.FindUITaskWithName(m_roomLobbyUIIntent.TargetTaskName, _1: false) is PVPLobbyMainUITask pVPLobbyMainUITask)
					{
						pVPLobbyMainUITask.Pause();
					}
					PVPLobbyRoomUITask.StartUITask(m_roomLobbyUIIntent);
					Pause();
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(pVPLobbyRoomCreateReqNetTask.Result);
				}
			});
			return;
		}
		Debug.Log("PVPLobby ModifyRoomSetting RoomId:" + m_roomInfo.RoomId + "  UserId:" + GameStaticVar.gamePlayer._0024ojD() + "  HostId:" + m_roomInfo.HostUserId);
		if (!m_isChange)
		{
			Pause();
			return;
		}
		PVPLobbyRoomPlayerBaseInfo guestPlayerInfo = PVPLobbyRoomUtil.GetGuestPlayerInfo();
		if (guestPlayerInfo != null && m_roomInfo._0024Nkb(guestPlayerInfo._0024pkb()))
		{
			MessageBox.Show(StringTableId.StringTableId_PVPLobbySettingModifyTip, SendRoomModifyReq, null);
		}
		else
		{
			SendRoomModifyReq();
		}
	}

	private void SendRoomModifyReq()
	{
		new PVPLobbyRoomModifyReqNetTask(m_roomId, m_roomInitInfo).Send((PVPLobbyRoomModifyReqNetTask pVPLobbyRoomModifyReqNetTask) =>
		{
			if (pVPLobbyRoomModifyReqNetTask.Result == 0)
			{
				Pause();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(pVPLobbyRoomModifyReqNetTask.Result);
			}
		});
	}

	private void OnMapSelectBtnClick(int _1)
	{
		if (m_settingsType == PVPLobbyettingsType.Map && m_roomInitInfo.BattleSceneId != _1)
		{
			m_roomInitInfo.BattleSceneId = _1;
			SetChange();
			UpdateView();
		}
	}

	private void OnRankSliderChange(int _1)
	{
		if (m_roomInitInfo.DanAtLeast != _1)
		{
			m_roomInitInfo.DanAtLeast = _1;
			SetChange();
			UpdateView();
		}
	}

	private void OnSetBattleMode(PVPLobbyBattleModeType _1)
	{
		if (m_roomInitInfo.GameInitParams.get_Item(GameInitParamType.PVPLobby_BattleMode) != (int)_1)
		{
			m_roomInitInfo.GameInitParams.set_Item(GameInitParamType.PVPLobby_BattleMode, (int)_1);
			if (_1 == PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPPlus)
			{
				m_roomInitInfo.GameInitParams.set_Item(GameInitParamType.PVPLobby_FormationCharNum, 5);
			}
			SetChange();
			UpdateView();
		}
	}

	private void OnSetBanPick(bool _1)
	{
		if (IsBanPick == _1)
		{
			return;
		}
		if (!_1 && m_roomInitInfo.GameInitParams.get_Item(GameInitParamType.PVPLobby_BattleMode) == 3)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PVPLobbyModeSetting);
			return;
		}
		if (_1 && m_roomInitInfo.GameInitParams.get_Item(GameInitParamType.PVPLobby_FormationCharNum) > 5)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PVPLobbyBPSetting);
			return;
		}
		if (_1)
		{
			m_roomInitInfo.GameInitParams.set_Item(GameInitParamType.PVPLobby_BattleMode, 2);
		}
		else
		{
			m_roomInitInfo.GameInitParams.set_Item(GameInitParamType.PVPLobby_BattleMode, 1);
		}
		SetChange();
		UpdateView();
	}

	private void OnSetFormationCharNum(int _1)
	{
		if (m_roomInitInfo.GameInitParams.get_Item(GameInitParamType.PVPLobby_FormationCharNum) == _1)
		{
			return;
		}
		if (m_roomInitInfo.GameInitParams.get_Item(GameInitParamType.PVPLobby_BattleMode) == 3)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PVPLobbyModeSetting);
			return;
		}
		if (_1 > 5)
		{
			m_roomInitInfo.GameInitParams.set_Item(GameInitParamType.PVPLobby_BattleMode, 1);
		}
		m_roomInitInfo.GameInitParams.set_Item(GameInitParamType.PVPLobby_FormationCharNum, _1);
		SetChange();
		UpdateView();
	}

	private void OnSetOtherSetting(GameInitParamType _1, int _1)
	{
		if (m_roomInitInfo.GameInitParams.get_Item(_1) != _1)
		{
			m_roomInitInfo.GameInitParams.set_Item(_1, _1);
			SetChange();
			UpdateView();
		}
	}

	private void OnSetDanAtLeast(int _1)
	{
		if (m_roomInitInfo.DanAtLeast != _1)
		{
			if (ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(_1) == null)
			{
				Debug.LogError("OnSetDanAtLeast PeakArenaDanInfo Is Null ID:" + _1);
				return;
			}
			m_roomInitInfo.DanAtLeast = _1;
			SetChange();
			UpdateView();
		}
	}

	private void SetChange()
	{
		m_isChange = true;
	}
}
