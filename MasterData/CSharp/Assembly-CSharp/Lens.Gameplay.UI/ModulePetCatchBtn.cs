using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Modules.Integrate;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Unity.Mathematics;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class ModulePetCatchBtn : UIModule
{
	protected class Const
	{
		public static string fill_maskCatchPet = "fill_maskCatchPet";

		public static string go_disableCatch = "go_disableCatch";

		public static string onDown_petCatch = "onDown_petCatch";

		public static string onUp_petCatch = "onUp_petCatch";
	}

	private ControllingEntitySwitchListener m_ControllingEntitySwitchListener;

	private TimerComponent _timer;

	private int _petCatchNum;

	private float _cdNum;

	private float _fillMaskCatchPet;

	private Animator _petCatchAnim;

	private LuaTable _playerStore = LuaShitManager.GetTable("L_PlayerStore");

	private SystemUnlockStore _systemUnlockStore;

	private Dictionary<int, List<RectTransform>> _systemToTrans = new Dictionary<int, List<RectTransform>>();

	private Dictionary<int, SystemLocker> _systemLockers = new Dictionary<int, SystemLocker>();

	public override void Created()
	{
		_timer = AddComponent<TimerComponent>();
		bind.SetAction(Const.onDown_petCatch, OnDown_PetCatch);
		bind.SetAction(Const.onUp_petCatch, OnUp_PetCatch);
		bind.SetFloat(Const.fill_maskCatchPet, 0f);
		_fillMaskCatchPet = 0f;
		_petCatchAnim = bind.GetComponent<Animator>("petCatchAnimation");
		_systemUnlockStore = StoreManager.GetStore<SystemUnlockStore>();
	}

	public override void OnOpen()
	{
		RegisterListeners();
		_timer.AddTimer("ModulePetCatchBtn", SetTime);
		_petCatchNum = 0;
		EventAdapter<ESystemUnlockEvent>.instance?.Listen(ESystemUnlockEvent.UpdateSystem, RefreshSystemWrapper);
		RefreshPetCatchStatus();
	}

	public override void OnShow()
	{
		ShortcutGuidePcManager.SetShortcutActive(19, isActive: true);
		base.OnShow();
	}

	public override void OnHide()
	{
		ShortcutGuidePcManager.SetShortcutActive(19, isActive: false);
		base.OnHide();
	}

	private void SetTime(float deltaTime)
	{
		if (EntityManager.MainPlayer != null && EntityManager.MainPlayer.IsValid())
		{
			float catchCoolDown = EntityManager.MainPlayer.GetEntity<PlayerEntity>().data.catchCoolDown;
			float catchCd = EntityManager.MainPlayer.GetEntity<PlayerEntity>().data.catchCd;
			if (_cdNum > 0.01f && catchCoolDown == 0f)
			{
				_petCatchAnim.SetTrigger("Ready");
			}
			_cdNum = catchCoolDown;
			float num = (catchCd - catchCoolDown) / catchCd;
			if (math.abs(_fillMaskCatchPet - num) > 0.01f)
			{
				bind.SetFloat(Const.fill_maskCatchPet, num);
				_fillMaskCatchPet = num;
			}
		}
	}

	private void RefreshPetCatchStatus()
	{
		if (!_systemUnlockStore.GetSystemIsOpen(1006))
		{
			bind.GetComponent<RectTransform>("rect_cellPetCatch").gameObject.SetActive(value: false);
		}
		else
		{
			if (status == EUIStatus.Hide)
			{
				return;
			}
			TDWorldCity data = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(AzurWorld.Instance.CurWorldId, showErrorTips: false);
			bool flag = false;
			if (data.featureBlockList != null)
			{
				foreach (int featureBlock in data.featureBlockList)
				{
					if (featureBlock == 1006)
					{
						flag = true;
						break;
					}
				}
			}
			bool flag2 = flag;
			bind.GetComponent<RectTransform>("rect_cellPetCatch").gameObject.SetActive(!AppConfigManager.IsPcPlatformForUI && !flag2);
			bind.SetBool(Const.go_disableCatch, flag2);
			bool isAdd = !flag2 && !AzurWorld.HomeMgr.isInHome;
			ShortcutGuidePcManager.ShowSingleShortcut(19, isAdd, flag2);
		}
	}

	private void InitSystem()
	{
		_systemToTrans.Clear();
		_systemLockers.Clear();
		List<RectTransform> list = new List<RectTransform>();
		list.Add(bind.GetComponent<RectTransform>("rect_cellPetCatch"));
		_systemToTrans.Add(1006, list);
		foreach (KeyValuePair<int, List<RectTransform>> systemToTran in _systemToTrans)
		{
			SystemLocker systemLocker = AzurWorld.IntegrateMgr.SystemUnlockModule.TryGenerateLocker(systemToTran.Key);
			if (systemLocker != null)
			{
				_systemLockers.Add(systemToTran.Key, systemLocker);
				RefreshSystem(systemToTran.Key, bUnlock: false);
				systemLocker.SetCallback((int j, bool k) =>
				{
					RefreshSystem(j, k);
				}, null, gameObject);
			}
		}
	}

	private void RefreshSystem(int systemId, bool bUnlock)
	{
		List<RectTransform> list = _systemToTrans.get_Item(systemId);
		SystemLocker systemLocker = _systemLockers.get_Item(systemId);
		foreach (RectTransform item in list)
		{
			systemLocker.TryShowOrHide(item, bUnlock);
		}
		if (AppConfigManager.IsPcPlatformForUI)
		{
			bind.GetComponent<RectTransform>("rect_cellPetCatch").gameObject.SetActive(value: false);
		}
	}

	private void RefreshSystemWrapper(ESystemUnlockEvent id, VarList args)
	{
		int id2 = args.GetInt(0);
		RefreshSystem(id2);
	}

	private void DestroyAllLocker()
	{
		foreach (SystemLocker value in _systemLockers.Values)
		{
			AzurWorld.IntegrateMgr.SystemUnlockModule.RemoveLocker(value);
		}
		_systemToTrans.Clear();
	}

	private void OnPetCatchNotice(PetCatchNoticeArgs args)
	{
		if (!_systemUnlockStore.GetSystemIsOpen(1006) || AzurWorld.PetCatchManagerMgr.IsNestCoopPetCatch())
		{
			return;
		}
		if (args.noticeType.Equals("noticeCatchMonsterCount"))
		{
			if (args.catchCount > 0 && args.catchCount > _petCatchNum && EntityManager.MainPlayer.GetEntity<PlayerEntity>().data.catchCoolDown <= 0f)
			{
				_petCatchAnim.SetTrigger("Ready");
			}
			_petCatchNum = args.catchCount;
		}
		else if (args.noticeType.Equals("noticeCatchPlayerCount"))
		{
			string value = TDWordsTable.GetValue("notice_pet_catch_in_battle_switch");
			AzurWorld.FlymsgManager.ShowNormalMsg(value);
		}
	}

	private void OnPlayerStoreRefresh()
	{
		RefreshPetCatchStatus();
	}

	private void RegisterListeners()
	{
		if (m_ControllingEntitySwitchListener == null)
		{
			m_ControllingEntitySwitchListener = new ControllingEntitySwitchListener();
		}
		EventAdapter<EModuleBattleEvents>.instance.Listen(EModuleBattleEvents.MainControlSnapshot, OnMainControlSnapshot);
		m_ControllingEntitySwitchListener.Bind(OnControllingEntitySwitch);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnPlayerUnitCreateEvent);
		LuaShitManager.BattleDataManager.DoMgrAddListenerFunc<PetCatchNoticeArgs>("petCatchNotice", OnPetCatchNotice);
		_playerStore.DoStoreListenCallFunc("playerStore_refreshPlayerStatus", OnPlayerStoreRefresh);
		LuaShitManager.GetTable("L_SettingStore").DoStoreListenCallFunc("refreshEquipment", OnRefreshSkillPanel);
	}

	private void RemoveListeners()
	{
		EventAdapter<EModuleBattleEvents>.instance.Cancel(EModuleBattleEvents.MainControlSnapshot, OnMainControlSnapshot);
		m_ControllingEntitySwitchListener?.Unbind();
		m_ControllingEntitySwitchListener = null;
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnPlayerUnitCreateEvent);
		LuaShitManager.BattleDataManager.DoMgrRemoveListenerFunc<PetCatchNoticeArgs>("petCatchNotice", OnPetCatchNotice);
		_playerStore.DoStoreUnListenCallFunc("playerStore_refreshPlayerStatus", OnPlayerStoreRefresh);
		LuaShitManager.GetTable("L_SettingStore").DoStoreUnListenCallFunc("refreshEquipment", OnRefreshSkillPanel);
	}

	public override void OnClose()
	{
		RemoveListeners();
		EventAdapter<ESystemUnlockEvent>.instance?.Cancel(ESystemUnlockEvent.UpdateSystem, RefreshSystemWrapper);
		_timer.RemoveTimer("ModulePetCatchBtn");
		ShortcutGuidePcManager.ShowSingleShortcut(19, isAdd: false, isGray: false);
	}

	private void RefreshSystem(int id)
	{
		RefreshPetCatchStatus();
	}

	private void OnRefreshSkillPanel()
	{
		bind.GetComponent<RectTransform>("rect_cellPetCatch").gameObject.SetActive(!AppConfigManager.IsPcPlatformForUI);
	}

	private void OnMainControlSnapshot(EModuleBattleEvents id, VarList args)
	{
		RefreshForControllingEntity();
	}

	private void OnControllingEntitySwitch(EntityHandle lastHandle, EntityHandle nextHandle)
	{
		RefreshForControllingEntity();
	}

	private void RefreshForControllingEntity()
	{
		_cdNum = (EntityManager.MainPlayer?.GetEntity<PlayerEntity>()?.data)?.catchCoolDown ?? 0f;
	}

	private void OnPlayerUnitCreateEvent(EPlayerEvent id, VarList args)
	{
		_cdNum = EntityManager.MainPlayer.GetEntity<PlayerEntity>().data.catchCoolDown;
	}

	private void OnDown_PetCatch()
	{
	}

	private void OnUp_PetCatch()
	{
		if (LuaShitManager.PetManager.DoFunc<bool>("judgeCanCatchPet"))
		{
			LuaShitManager.PlayerManager.DoAction("firePetCatchUp");
		}
	}
}
