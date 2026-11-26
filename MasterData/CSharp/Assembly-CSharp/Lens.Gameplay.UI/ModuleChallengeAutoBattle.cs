using Assets.Scripts.Gameplay.UI;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Azur.Gameplay.World.WorldInteract;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Setting;
using Protocal.Cs;
using Protocal.ProtoID;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleChallengeAutoBattle : UIModule, IUpdateSystem
{
	private enum PlayState
	{
		None,
		PlayerHanding,
		AutoBattleing
	}

	protected const string GB_PLAYER_HANDING = "gb_playerHanding";

	protected const string GB_AUTO_BATTLEING = "gb_autoBattleing";

	protected const string GB_AUTO_PLAYTIP = "gb_autoPlaytip";

	protected const string BTN_OFF = "btn_off";

	protected const string BTN_ON = "btn_on";

	protected const string SLIDER_TIME = "slider_time";

	protected const string PART_SHORT_KEY = "partShortKey";

	protected const string BTN_SET = "btn_set";

	protected const string PART_KEY_LOC = "partKeyLoc";

	protected GameObjectBinderWrapBool m_gbPlayerHanding;

	protected GameObjectBinderWrapBool m_gbAutoBattleing;

	protected GameObjectBinderWrapBool m_gbAutoPlaytip;

	protected GameObjectBinderWrapBool m_partShortKey;

	private TimerComponent m_TimerComponent;

	private LButton m_btnSet;

	private LButton m_btnOff;

	private LButton m_btnOn;

	private RectTransform m_partKeyLoc;

	private RectTransform m_btnSetLoc;

	public static SettingType SettingType = SettingType.ChallengeAutoBattle;

	private bool m_openState;

	private LImage m_slider_time;

	private PlayState m_playState;

	private static int lastStaminaChestId;

	private static bool openState;

	private static bool isFirstGetReward;

	private bool m_isCheckOpen;

	public static bool IsClickTriggerBoxed;

	public static bool IsUnlock;

	private CSBattleAutoFightSync.Status m_preStaus;

	private double duration;

	private double recoverTime;

	public static int DungeonId
	{
		get
		{
			int num = 0;
			if (AzurWorld.DungeonMgr.DungeonID != 0)
			{
				return AzurWorld.DungeonMgr.DungeonID;
			}
			return AzurWorld.MultipleDungeonMgr.GetDungeonID();
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_gbPlayerHanding = new GameObjectBinderWrapBool("gb_playerHanding", bind);
		m_gbAutoBattleing = new GameObjectBinderWrapBool("gb_autoBattleing", bind);
		m_gbAutoPlaytip = new GameObjectBinderWrapBool("gb_autoPlaytip", bind);
		m_partShortKey = new GameObjectBinderWrapBool("partShortKey", bind);
	}

	public override void Created()
	{
		m_TimerComponent = AddComponent<TimerComponent>();
		m_slider_time = bind.Get<RectTransform>("slider_time").GetComponent<LImage>();
		m_btnSet = bind.Get<RectTransform>("btn_set").GetComponent<LButton>();
		m_btnOn = bind.Get<RectTransform>("btn_on").GetComponent<LButton>();
		m_btnSet.onClick.AddListener(OnSetClick);
		m_btnSetLoc = bind.Get<RectTransform>("btn_set");
		m_btnOff = bind.Get<RectTransform>("btn_off").GetComponent<LButton>();
		m_partKeyLoc = bind.Get<RectTransform>("partKeyLoc");
		m_partShortKey.Value = false;
		InputManager.AddKeyListener(EInputKeyType.EMainAutoBattle, OnMainAutoPlayInput);
		InputManager.AddKeyListener(EInputKeyType.EMainAutoBattleSetting, OnSettingInput);
		LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "MainAutoBattle", 5, m_partKeyLoc, new Vector3(0f, 0f), 1f, LuaCallMode.Self);
		LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "MainAutoBattleSetting", 8, m_btnSetLoc, new Vector3(0f, 0f), 1f, LuaCallMode.Self);
		m_btnOn.onClick.AddListener(OnOffClick);
		m_btnOff.onClick.AddListener(OnOffClick);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.PlayerOperaRefreshAutoFight, OnPlayerHanded);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.BroadcastAutoFightToUI, OnAutoBattleing);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.ChallengeBeginGetReward, OnBeginGetReward);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.ChallengOpenGetRewarded, OnChallengOpenGetRewarded);
		lastStaminaChestId = 0;
		ResetData();
		IsUnlock = true;
		SwitchState(LoadSetState(DungeonId) == 1);
	}

	public override void Destroy()
	{
		base.Destroy();
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
	}

	private void ResetData()
	{
		IsUnlock = false;
		openState = false;
		isFirstGetReward = true;
		IsClickTriggerBoxed = false;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		if (AzurWorld.DungeonMgr.CheckIsDungeonScene())
		{
			int num = 0;
			TDDungeon data = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(AzurWorld.DungeonMgr.GetServerDungeonInfo().dungeonId);
			if (data != null)
			{
				num = data.dungeonType;
			}
			bool flag = false;
			if (num == 10)
			{
				GameActReDungeonStore store = StoreManager.GetStore<GameActReDungeonStore>();
				int curChallengeLevelId = store.GetCurChallengeLevelId();
				RepeatEventLevelMode levelModel = store.GetLevelModel(curChallengeLevelId);
				flag = store.IsLevelFreeStaminaFetched(curChallengeLevelId, levelModel);
			}
			else
			{
				flag = !AzurWorld.DungeonEntrustManager.store.IsCurChallengeFirst();
			}
			if (!flag)
			{
				m_btnSet.gameObject.SetActive(value: false);
			}
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		InputManager.RemoveKeyListener(EInputKeyType.EMainAutoBattle, OnMainAutoPlayInput);
		InputManager.RemoveKeyListener(EInputKeyType.EMainAutoBattleSetting, OnSettingInput);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.PlayerOperaRefreshAutoFight, OnPlayerHanded);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.BroadcastAutoFightToUI, OnAutoBattleing);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.ChallengeBeginGetReward, OnBeginGetReward);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.ChallengOpenGetRewarded, OnChallengOpenGetRewarded);
		m_TimerComponent.ClearTimer();
		SetCheckState(value: false);
		ResetData();
	}

	private void OnOffClick()
	{
		if (!IsClickTriggerBoxed)
		{
			SwitchState(!m_openState);
		}
	}

	private void SwitchState(bool state)
	{
		SetAutoState(state);
		SaveSetState(DungeonId, state ? 1 : 0);
	}

	private void SetAutoState(bool isOpen)
	{
		m_openState = isOpen;
		UIUtils.Print("SetAutoState " + isOpen);
		m_btnOn.SetActive(isOpen);
		m_btnOff.SetActive(!isOpen);
		openState = isOpen;
		if (!isOpen)
		{
			m_gbAutoPlaytip.Value = false;
		}
		SetCheckState(isOpen);
	}

	private void OnMainAutoPlayInput(bool isPress)
	{
		if (isPress)
		{
			OnOffClick();
		}
	}

	private void OnSettingInput(bool isPress)
	{
		if (isPress && m_openState)
		{
			OnSetClick();
		}
	}

	private void SendReport(CSBattleAutoFightSync.Status state)
	{
		if (m_preStaus != state)
		{
			CSBattleAutoFightSync cSBattleAutoFightSync = ProtoFactory.Get<CSBattleAutoFightSync>();
			cSBattleAutoFightSync.status = state;
			UIUtils.Print("SendReport " + state);
			NetManager.SendMessage(CSProtoIDType.CSProtoBattleAutoFightSync, cSBattleAutoFightSync);
			m_preStaus = state;
		}
	}

	private void OnBeginGetReward(EWorldEvent eventEnum, VarList param)
	{
		UIManager.Close<PageAutoBattleTip>();
		SetAutoState(isOpen: false);
	}

	private void OnChallengOpenGetRewarded(EWorldEvent eventEnum, VarList param)
	{
		isFirstGetReward = false;
	}

	private void SetCheckState(bool value)
	{
		UIUtils.Print("SetCheckState " + value);
		if (value)
		{
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.ChallengeAutoBattleCheckOpen);
			return;
		}
		SendReport(CSBattleAutoFightSync.Status.Stop);
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.ChallengeAutoBattleCheckClose);
	}

	private void OnPlayerHanded(EWorldEvent eventEnum, VarList param)
	{
		if (m_openState)
		{
			SendReport(CSBattleAutoFightSync.Status.Stop);
			recoverTime = TDGameTable.GetDataByDefaultInt("AUTOFIGHT_RECOVER_TIME", 10);
			duration = 0.0;
			m_gbAutoPlaytip.Value = true;
			m_gbPlayerHanding.Value = true;
			m_gbAutoBattleing.Value = false;
			m_playState = PlayState.PlayerHanding;
			UpdateSlider();
		}
	}

	private void UpdateSlider()
	{
		if (!TimeManager.pause)
		{
			double x = duration / recoverTime;
			x = math.min(x, 1.0);
			m_slider_time.fillAmount = (float)x;
			duration += TimeManager.globalDeltaTime;
		}
	}

	private void OnAutoBattleing(EWorldEvent eventEnum, VarList param)
	{
		if (m_openState)
		{
			if (param.GetBool(0))
			{
				SendReport(CSBattleAutoFightSync.Status.Start);
				m_playState = PlayState.AutoBattleing;
				m_gbPlayerHanding.Value = false;
				m_gbAutoPlaytip.Value = true;
				m_gbAutoBattleing.Value = true;
			}
			else
			{
				OnPlayerHanded(EWorldEvent.BroadcastAutoFightToUI, null);
			}
		}
	}

	private void OnSetClick()
	{
		UIManager.Open<PageAutoBattleTip>();
	}

	public static bool IsUnLock()
	{
		EWorldType worldType = GetWorldType();
		if (worldType != EWorldType.Dungeon && worldType != EWorldType.MultiDungeon)
		{
			return false;
		}
		if (!AzurWorld.Instance.IsMulitPlayerOnlineMode)
		{
			return AzurWorld.ManagedBattleMgr.IsUnLockAutoBattle(DungeonId);
		}
		return false;
	}

	private static EWorldType GetWorldType()
	{
		TDWorldCity data = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(AzurWorld.Instance.CurWorldId);
		if (data != null)
		{
			return (EWorldType)data.type;
		}
		return EWorldType.Invalid;
	}

	public static bool CanAutoGetReward()
	{
		if (IsUnlock && LoadSaveData() > 1)
		{
			return true;
		}
		return false;
	}

	public static bool TryAutoGetReward(int staminaChestId, WorldInteractActionInvoker.InteractReason reason)
	{
		bool num = openState && IsUnlock;
		bool flag = false;
		if (reason != WorldInteractActionInvoker.InteractReason.AutoFight)
		{
			IsClickTriggerBoxed = true;
		}
		if (num)
		{
			flag = CanAutoGetReward();
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.ChallengeBeginGetReward);
			if (reason != WorldInteractActionInvoker.InteractReason.AutoFight)
			{
				AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.Get("ui_autofight_autoclose_notice"));
			}
			else if (flag)
			{
				if (isFirstGetReward)
				{
					int t = LoadSaveData() - 1;
					LuaShitManager.L_MultiDungeonStore.DoAction<int, int, int, string, bool>("checkDungeonGetReward", staminaChestId, t, 0, null, t5: true);
				}
			}
			else
			{
				AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.Get("ui_autofight_autoclose_notice"));
			}
		}
		return (reason == WorldInteractActionInvoker.InteractReason.AutoFight) & flag;
	}

	public static void SaveSetState(int dungeonId, int state = 1)
	{
		PlayerPrefsUtility.SetInt($"ModuleChallengeAutoBattle{AzurWorld.playerMgr.myPlayerId}_{dungeonId}", state);
	}

	public static int LoadSetState(int dungeonId)
	{
		return PlayerPrefsUtility.GetInt($"ModuleChallengeAutoBattle{AzurWorld.playerMgr.myPlayerId}_{dungeonId}");
	}

	public static void SaveToLocal(int index)
	{
		string sdkUid = GameSettingManager.sdkUid;
		PlayerPrefsUtility.SetString($"setting_{sdkUid}_{(int)SettingType}", index.ToString());
		if (GameSettingManager.GetSettingData(SettingType) is ISettingValueItem settingValueItem)
		{
			settingValueItem.SetValueWithString(index.ToString());
		}
	}

	public static int LoadSaveData()
	{
		string sdkUid = GameSettingManager.sdkUid;
		string text = null;
		if (!string.IsNullOrEmpty(sdkUid))
		{
			text = PlayerPrefsUtility.GetString($"setting_{sdkUid}_{(int)SettingType}");
		}
		if (string.IsNullOrEmpty(text))
		{
			text = TDBaseTable<TDOptionDataTable, TDOptionData, int>.GetData((int)SettingType).defaultPara;
		}
		return int.Parse(text);
	}

	public void OnUpdate(float time)
	{
		if (m_openState && m_playState == PlayState.PlayerHanding)
		{
			UpdateSlider();
		}
	}
}
