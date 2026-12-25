using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class PVPLobbyRoomSettingsUITask(string p1) : UITask(typeof(PVPLobbyRoomSettingsUITask).Name)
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

	public static PVPLobbyRoomSettingsUITask StartUITask(UIIntent p1 = null, PVPLobbyettingsType p2 = PVPLobbyettingsType.Normal)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(PVPLobbyRoomSettingsUITask).Name);
		uIIntentCustom.SetParam("RoomLobbyKey", p1);
		uIIntentCustom.SetParam("SettingTypeKey", p2);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom) is PVPLobbyRoomSettingsUITask result))
		{
			Debug.LogError("start PVPLobbyRoomSettingsUITask error! ");
			return null;
		}
		return result;
	}

	public static void StopUITask()
	{
		if (UIManager.Instance.FindUITaskWithName(typeof(PVPLobbyRoomSettingsUITask).Name, p2: false) is PVPLobbyRoomSettingsUITask pVPLobbyRoomSettingsUITask)
		{
			pVPLobbyRoomSettingsUITask.Stop();
		}
	}

	private void InitDataFromUIIntent(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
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
				m_roomInitInfo = m_roomInfo.InitInfo._0024OKb();
			}
		}
		m_isChange = false;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitDataFromUIIntent(p1 as UIIntentCustom);
		return base.OnStart(p1, p2);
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

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitDataFromUIIntent(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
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
			PlayUIProcess(m_mainCtrl.CreateShowUIProcess(p1: true));
		}
		m_mainCtrl.UpdateView(m_roomInitInfo, m_settingsType);
	}

	protected override void PostUpdateView()
	{
	}

	private void OnQuitBtnClick()
	{
		PlayUIProcess(m_mainCtrl.CreateShowUIProcess(p1: false), p2: true, (UIProcess p1, bool p2) =>
		{
			Stop();
		});
	}

	private void OnPanleTypeBtnClick(PVPLobbyettingsType p1)
	{
		m_settingsType = p1;
		UpdateView();
	}

	private void OnCreateOrModifyRoom()
	{
		if (Singleton<SensitiveWordManager>.Default._0024QDb("", m_mainCtrl.RoomName))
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
			new PVPLobbyRoomCreateReqNetTask(m_roomInitInfo).Send((PVPLobbyRoomCreateReqNetTask p1) =>
			{
				if (p1.Result == 0)
				{
					if (UIManager.Instance.FindUITaskWithName(m_roomLobbyUIIntent.TargetTaskName, p2: false) is PVPLobbyMainUITask pVPLobbyMainUITask)
					{
						pVPLobbyMainUITask.Pause();
					}
					PVPLobbyRoomUITask.StartUITask(m_roomLobbyUIIntent);
					Pause();
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(p1.Result);
				}
			});
			return;
		}
		Debug.Log("PVPLobby ModifyRoomSetting RoomId:" + m_roomInfo.RoomId + "  UserId:" + GameStaticVar.gamePlayer._0024qkD() + "  HostId:" + m_roomInfo.HostUserId);
		if (!m_isChange)
		{
			Pause();
			return;
		}
		PVPLobbyRoomPlayerBaseInfo guestPlayerInfo = PVPLobbyRoomUtil.GetGuestPlayerInfo();
		if (guestPlayerInfo != null && m_roomInfo._0024TKb(guestPlayerInfo._0024vKb()))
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
		new PVPLobbyRoomModifyReqNetTask(m_roomId, m_roomInitInfo).Send((PVPLobbyRoomModifyReqNetTask p1) =>
		{
			if (p1.Result == 0)
			{
				Pause();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(p1.Result);
			}
		});
	}

	private void OnMapSelectBtnClick(int p1)
	{
		if (m_settingsType == PVPLobbyettingsType.Map && m_roomInitInfo.BattleSceneId != p1)
		{
			m_roomInitInfo.BattleSceneId = p1;
			SetChange();
			UpdateView();
		}
	}

	private void OnRankSliderChange(int p1)
	{
		if (m_roomInitInfo.DanAtLeast != p1)
		{
			m_roomInitInfo.DanAtLeast = p1;
			SetChange();
			UpdateView();
		}
	}

	private void OnSetBattleMode(PVPLobbyBattleModeType p1)
	{
		if (m_roomInitInfo.GameInitParams.get_Item(GameInitParamType.PVPLobby_BattleMode) != (int)p1)
		{
			m_roomInitInfo.GameInitParams.set_Item(GameInitParamType.PVPLobby_BattleMode, (int)p1);
			if (p1 == PVPLobbyBattleModeType.PVPLobbyBattleModeType_PVPPlus)
			{
				m_roomInitInfo.GameInitParams.set_Item(GameInitParamType.PVPLobby_FormationCharNum, 5);
			}
			SetChange();
			UpdateView();
		}
	}

	private void OnSetBanPick(bool p1)
	{
		if (IsBanPick == p1)
		{
			return;
		}
		if (!p1 && m_roomInitInfo.GameInitParams.get_Item(GameInitParamType.PVPLobby_BattleMode) == 3)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PVPLobbyModeSetting);
			return;
		}
		if (p1 && m_roomInitInfo.GameInitParams.get_Item(GameInitParamType.PVPLobby_FormationCharNum) > 5)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PVPLobbyBPSetting);
			return;
		}
		if (p1)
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

	private void OnSetFormationCharNum(int p1)
	{
		if (m_roomInitInfo.GameInitParams.get_Item(GameInitParamType.PVPLobby_FormationCharNum) == p1)
		{
			return;
		}
		if (m_roomInitInfo.GameInitParams.get_Item(GameInitParamType.PVPLobby_BattleMode) == 3)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PVPLobbyModeSetting);
			return;
		}
		if (p1 > 5)
		{
			m_roomInitInfo.GameInitParams.set_Item(GameInitParamType.PVPLobby_BattleMode, 1);
		}
		m_roomInitInfo.GameInitParams.set_Item(GameInitParamType.PVPLobby_FormationCharNum, p1);
		SetChange();
		UpdateView();
	}

	private void OnSetOtherSetting(GameInitParamType p1, int p2)
	{
		if (m_roomInitInfo.GameInitParams.get_Item(p1) != p2)
		{
			m_roomInitInfo.GameInitParams.set_Item(p1, p2);
			SetChange();
			UpdateView();
		}
	}

	private void OnSetDanAtLeast(int p1)
	{
		if (m_roomInitInfo.DanAtLeast != p1)
		{
			if (ConfigDataLoader.Instance.GetConfigDataPeakArenaDanInfo(p1) == null)
			{
				Debug.LogError("OnSetDanAtLeast PeakArenaDanInfo Is Null ID:" + p1);
				return;
			}
			m_roomInitInfo.DanAtLeast = p1;
			SetChange();
			UpdateView();
		}
	}

	private void SetChange()
	{
		m_isChange = true;
	}
}
