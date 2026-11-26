using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Utility;

namespace Azur.Gameplay.GameEvent;

public class ModuleBattleEventDispatcher
{
	private ControllingEntitySwitchListener m_ControllingEntitySwitchListener;

	private PlayerManager m_BoundPlayerManager;

	private const string FastRunParameterName = "FastRun";

	private static ModuleBattleEventDispatcher _instance;

	private bool _observing;

	private int _observedHeroEntityId = -1;

	private int _observedPetEntityId = -1;

	private Lens.Gameplay.Modules.BigWorld.HeroData _observedHeroData;

	private AliveProperty _observedHeroAliveProperty;

	private SkillProperty _observedHeroSkillProperty;

	private Fsm _observedHeroFsm;

	private PetData _observedPetData;

	private AliveProperty _observedPetAliveProperty;

	private SkillProperty _observedPetSkillProperty;

	private bool _cachedHasShield;

	private int _cachedShieldHp;

	private float _cdEvade;

	private int _chargeEvade = -1;

	private float _cdSkill2;

	private int _chargeSkill2 = -1;

	private float _cdUltra;

	private float _cdCountermeasures;

	private int _chargeCountermeasures = -1;

	private bool _cachedFastRun;

	private bool _fastRunCacheInited;

	private int _fastRunParameterIndex = -1;

	private float _cachedPetUltCD;

	private float _cachedPetHideShowCD;

	public static ModuleBattleEventDispatcher instance => _instance;

	public static void CreateInstance()
	{
		if (_instance == null)
		{
			_instance = new ModuleBattleEventDispatcher();
		}
	}

	public static void DestroyInstance()
	{
		_instance?.Cleanup();
		_instance = null;
	}

	private ModuleBattleEventDispatcher()
	{
		MJLog.LogImportant("[Dispatcher] ctor — instance created");
	}

	private void RegisterPlayerEvents()
	{
		UnregisterPlayerEvents();
		PlayerManager playerMgr = AzurWorld.playerMgr;
		if (playerMgr == null)
		{
			MJLog.LogImportant("[Dispatcher] RegisterPlayerEvents — playerMgr is NULL, events NOT registered");
			return;
		}
		playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		playerMgr.RegisterEvent(EPlayerEvent.EPlayerSwitchHeroFinish, OnPlayerSwitchHeroFinish);
		playerMgr.RegisterEvent(EPlayerEvent.ERefreshPetCreateEvent, OnRefreshPetCreateEvent);
		m_BoundPlayerManager = playerMgr;
		MJLog.LogImportant("[Dispatcher] RegisterPlayerEvents — OK");
	}

	private void UnregisterPlayerEvents()
	{
		m_ControllingEntitySwitchListener?.Unbind();
		m_ControllingEntitySwitchListener = null;
		PlayerManager boundPlayerManager = m_BoundPlayerManager;
		if (boundPlayerManager != null)
		{
			boundPlayerManager.UnregisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
			boundPlayerManager.UnregisterEvent(EPlayerEvent.EPlayerSwitchHeroFinish, OnPlayerSwitchHeroFinish);
			boundPlayerManager.UnregisterEvent(EPlayerEvent.ERefreshPetCreateEvent, OnRefreshPetCreateEvent);
		}
		m_BoundPlayerManager = null;
	}

	private void OnControllingEntitySwitch(EntityHandle lastHandle, EntityHandle nextHandle)
	{
		TryRebindObservedEntities();
	}

	private void OnMainControlSet(EPlayerEvent id, VarList args)
	{
		MJLog.LogImportant("[Dispatcher] ◆ OnMainControlSet fired");
		TryRebindObservedEntities();
	}

	private void OnPlayerSwitchHeroFinish(EPlayerEvent id, VarList args)
	{
		TryRebindObservedEntities();
	}

	private void OnRefreshPetCreateEvent(EPlayerEvent id, VarList args)
	{
		if (args != null && args.count >= 1 && args.GetUint(0) == AzurWorld.playerMgr?.myPlayerId)
		{
			if (_observedHeroEntityId >= 0)
			{
				RebindPetObservedEvents();
			}
			else
			{
				TryRebindObservedEntities();
			}
		}
	}

	public void OnPlayerMgrReady()
	{
		MJLog.LogImportant("[Dispatcher] OnPlayerMgrReady called");
		RegisterPlayerEvents();
		TryRebindObservedEntities();
	}

	private void TryRebindObservedEntities()
	{
		HeroEntity currentHeroEntity = GetCurrentHeroEntity();
		Lens.Gameplay.Modules.BigWorld.HeroData heroData = currentHeroEntity?.data;
		PetEntity currentPetEntity = GetCurrentPetEntity(currentHeroEntity);
		if (_observedHeroEntityId != (heroData?.entityId ?? (-1)))
		{
			UnregisterObservedEvents();
			ResetCache();
			if (heroData != null)
			{
				_observing = true;
				RegisterHeroEvents(currentHeroEntity);
				RegisterPetEvents(currentPetEntity);
			}
		}
		else
		{
			UpdateObservedPet(currentPetEntity);
		}
		EventAdapter<EModuleBattleEvents>.instance.DispatchEvent(EModuleBattleEvents.MainControlSnapshot, VarList.Get() < _observedHeroEntityId < (_observedPetEntityId >= 0));
		DispatchCurrentSnapshot();
	}

	private void UpdateObservedPet(PetEntity petEntity)
	{
		PetData petData = petEntity?.data;
		if (_observedPetEntityId != (petData?.entityId ?? (-1)))
		{
			UnregisterPetEvents();
			_cachedPetUltCD = -1f;
			_cachedPetHideShowCD = -1f;
			RegisterPetEvents(petEntity);
		}
	}

	private void RebindPetObservedEvents()
	{
		HeroEntity currentHeroEntity = GetCurrentHeroEntity();
		if ((currentHeroEntity?.data?.entityId ?? (-1)) != _observedHeroEntityId)
		{
			TryRebindObservedEntities();
			return;
		}
		UpdateObservedPet(GetCurrentPetEntity(currentHeroEntity));
		DispatchCurrentPetSnapshot();
	}

	private void UnregisterObservedEvents()
	{
		if (_observedHeroData != null)
		{
			_observedHeroData.RemovePetEntityChangeEvent(OnHeroPetEntityChange);
		}
		if (_observedHeroAliveProperty != null)
		{
			_observedHeroAliveProperty.RemoveSpHpChangeEvent(OnHeroHpSpChange);
		}
		if (_observedHeroSkillProperty != null)
		{
			_observedHeroSkillProperty.RemoveSkillCooldownChangeEvent(OnHeroSkillCooldownChanged);
		}
		if (_observedHeroFsm != null)
		{
			UnregisterHeroFastRunEvent();
		}
		_observedHeroData = null;
		_observedHeroAliveProperty = null;
		_observedHeroSkillProperty = null;
		_observedHeroFsm = null;
		_observedHeroEntityId = -1;
		UnregisterPetEvents();
		_observing = false;
	}

	private void RegisterHeroEvents(HeroEntity heroEntity)
	{
		if (m_ControllingEntitySwitchListener == null)
		{
			m_ControllingEntitySwitchListener = new ControllingEntitySwitchListener();
			m_ControllingEntitySwitchListener.Bind(OnControllingEntitySwitch);
		}
		_observedHeroData = heroEntity.data;
		_observedHeroAliveProperty = heroEntity.data.aliveProperty;
		_observedHeroSkillProperty = heroEntity.data.skillProperty;
		_observedHeroFsm = heroEntity.state;
		_observedHeroEntityId = heroEntity.data.entityId;
		_observedHeroData.RegisterPetEntityChangeEvent(OnHeroPetEntityChange);
		_observedHeroAliveProperty.RegisterSpHpChangeEvent(OnHeroHpSpChange);
		_observedHeroSkillProperty.RegisterSkillCooldownChangeEvent(OnHeroSkillCooldownChanged);
		RegisterHeroFastRunEvent();
	}

	private void RegisterHeroFastRunEvent()
	{
		_fastRunParameterIndex = _observedHeroFsm?.GetIndex("FastRun") ?? (-1);
		if (_fastRunParameterIndex >= 0 && _observedHeroFsm?.globalData != null)
		{
			_observedHeroFsm.globalData.parameterChangeListeners.RegisterBoolListener(_fastRunParameterIndex, OnHeroFastRunChanged);
		}
	}

	private void UnregisterHeroFastRunEvent()
	{
		if (_fastRunParameterIndex >= 0 && _observedHeroFsm?.globalData != null)
		{
			_observedHeroFsm.globalData.parameterChangeListeners.UnregisterBoolListener(_fastRunParameterIndex, OnHeroFastRunChanged);
		}
		_fastRunParameterIndex = -1;
	}

	private void RegisterPetEvents(PetEntity petEntity)
	{
		if (petEntity != null && petEntity.data != null)
		{
			_observedPetData = petEntity.data;
			_observedPetAliveProperty = petEntity.data.aliveProperty;
			_observedPetSkillProperty = petEntity.data.skillProperty;
			_observedPetEntityId = petEntity.data.entityId;
			_observedPetAliveProperty.RegisterSpHpChangeEvent(OnPetHpSpChange);
			_observedPetData.RegisterAliveStateChangeEvent(OnPetAliveStateChange);
			_observedPetData.RegisterFluentBehaviorTypeChangeEvent(OnPetFluentBehaviorTypeChange);
			_observedPetData.RegisterPetStateChangeEvent(OnPetDataStateChange);
			_observedPetData.RegisterHideShowStateChangeEvent(OnPetHideShowStateChange);
			_observedPetData.RegisterPetBreakTargetChangeEvent(OnPetBreakTargetChange);
			_observedPetData.RegisterJointStrikeTypeChangeEvent(OnPetJointStrikeTypeChange);
			_observedPetSkillProperty.RegisterSkillCooldownChangeEvent(OnPetSkillCooldownChanged);
		}
	}

	private void UnregisterPetEvents()
	{
		if (_observedPetAliveProperty != null)
		{
			_observedPetAliveProperty.RemoveSpHpChangeEvent(OnPetHpSpChange);
		}
		if (_observedPetData != null)
		{
			_observedPetData.RemoveAliveStateChangeEvent(OnPetAliveStateChange);
			_observedPetData.RemoveFluentBehaviorTypeChangeEvent(OnPetFluentBehaviorTypeChange);
			_observedPetData.RemovePetStateChangeEvent(OnPetDataStateChange);
			_observedPetData.RemoveHideShowStateChangeEvent(OnPetHideShowStateChange);
			_observedPetData.RemovePetBreakTargetChangeEvent(OnPetBreakTargetChange);
			_observedPetData.RemoveJointStrikeTypeChangeEvent(OnPetJointStrikeTypeChange);
		}
		if (_observedPetSkillProperty != null)
		{
			_observedPetSkillProperty.RemoveSkillCooldownChangeEvent(OnPetSkillCooldownChanged);
		}
		_observedPetData = null;
		_observedPetAliveProperty = null;
		_observedPetSkillProperty = null;
		_observedPetEntityId = -1;
	}

	private void DispatchCurrentSnapshot()
	{
		HeroEntity currentHeroEntity = GetCurrentHeroEntity();
		if (currentHeroEntity != null && currentHeroEntity.data != null && currentHeroEntity.data.entityId == _observedHeroEntityId)
		{
			OnHeroHpSpChange(EAliveSpHpChangeType.HpChange, 0);
			OnHeroHpSpChange(EAliveSpHpChangeType.SpChange, 0);
			CheckSkillStates(currentHeroEntity);
		}
		DispatchCurrentPetSnapshot();
	}

	private void DispatchCurrentPetSnapshot()
	{
		PetEntity currentPetEntity = GetCurrentPetEntity();
		EventAdapter<EModuleBattleEvents>.instance.DispatchEvent(EModuleBattleEvents.PetEntityChange, VarList.Get() < (currentPetEntity != null));
		if (currentPetEntity != null && currentPetEntity.data != null)
		{
			OnPetHpSpChange(EAliveSpHpChangeType.HpChange, 0);
			OnPetHpSpChange(EAliveSpHpChangeType.SpChange, 0);
			EventAdapter<EModuleBattleEvents>.instance.DispatchEvent(EModuleBattleEvents.PetAliveStateChange, VarList.Get() < (int)currentPetEntity.data.aliveState);
			EventAdapter<EModuleBattleEvents>.instance.DispatchEvent(EModuleBattleEvents.PetBreakTargetChange, VarList.Get() < currentPetEntity.data.existPetBreakTarget);
			EventAdapter<EModuleBattleEvents>.instance.DispatchEvent(EModuleBattleEvents.PetJointStrikeTypeChange, VarList.Get() < (int)currentPetEntity.data.jointStrikeType < (int)currentPetEntity.data.jointStrikeType);
			CheckPetStates(currentPetEntity);
			CheckPetHideShowState(currentPetEntity);
		}
	}

	private void OnHeroHpSpChange(EAliveSpHpChangeType type, int delta)
	{
		if (IsObservedHeroValid(out var heroEntity))
		{
			AliveProperty aliveProperty = heroEntity.data.aliveProperty;
			switch (type)
			{
			case EAliveSpHpChangeType.MaxHpChange:
			case EAliveSpHpChangeType.HpChange:
				EventAdapter<EModuleBattleEvents>.instance.DispatchEvent(EModuleBattleEvents.HeroHpChange, VarList.Get() < aliveProperty.luaHp < aliveProperty.luaMaxHp);
				CheckShield(aliveProperty);
				break;
			case EAliveSpHpChangeType.SpChange:
				EventAdapter<EModuleBattleEvents>.instance.DispatchEvent(EModuleBattleEvents.HeroSpChange, VarList.Get() < aliveProperty.luaSp < aliveProperty.luaMaxSp);
				break;
			}
		}
	}

	private void OnPetHpSpChange(EAliveSpHpChangeType type, int delta)
	{
		if (IsObservedPetValid(out var petEntity))
		{
			AliveProperty aliveProperty = petEntity.data.aliveProperty;
			switch (type)
			{
			case EAliveSpHpChangeType.MaxHpChange:
			case EAliveSpHpChangeType.HpChange:
				EventAdapter<EModuleBattleEvents>.instance.DispatchEvent(EModuleBattleEvents.PetHpChange, VarList.Get() < aliveProperty.luaHp < aliveProperty.luaMaxHp);
				break;
			case EAliveSpHpChangeType.SpChange:
				EventAdapter<EModuleBattleEvents>.instance.DispatchEvent(EModuleBattleEvents.PetSpChange, VarList.Get() < aliveProperty.sp < aliveProperty.maxSp);
				break;
			}
		}
	}

	private void CheckShield(AliveProperty prop)
	{
		bool flag = prop.luaShieldOutputCount > 0 || prop.luaShieldHitCount > 0;
		int num = ((prop.luaShieldOutputCount > 0) ? prop.luaShieldOutputHp : prop.luaShieldHitHp);
		int luaMaxHp = prop.luaMaxHp;
		if (_cachedHasShield != flag || _cachedShieldHp != num)
		{
			_cachedHasShield = flag;
			_cachedShieldHp = num;
			EventAdapter<EModuleBattleEvents>.instance.DispatchEvent(EModuleBattleEvents.HeroShieldChange, VarList.Get() < flag < num < luaMaxHp);
		}
	}

	private void OnHeroSkillCooldownChanged()
	{
		if (IsObservedHeroValid(out var heroEntity))
		{
			CheckSkillStates(heroEntity);
		}
	}

	private void OnHeroFastRunChanged(bool isFastRun)
	{
		if (IsObservedHeroValid(out var heroEntity) && heroEntity.state == _observedHeroFsm)
		{
			DispatchFastRunState(isFastRun);
		}
	}

	private void OnPetSkillCooldownChanged()
	{
		if (IsObservedPetValid(out var petEntity))
		{
			CheckPetStates(petEntity);
		}
	}

	private void OnHeroPetEntityChange(EntityHandle oldPet, EntityHandle newPet)
	{
		RebindPetObservedEvents();
	}

	private void OnPetAliveStateChange(EEntityAliveState oldState, EEntityAliveState newState)
	{
		if (IsObservedPetValid())
		{
			EventAdapter<EModuleBattleEvents>.instance.DispatchEvent(EModuleBattleEvents.PetAliveStateChange, VarList.Get() < (int)newState);
			EventAdapter<EModuleBattleEvents>.instance.DispatchEvent(EModuleBattleEvents.PetStateChange);
		}
	}

	private void OnPetFluentBehaviorTypeChange(EFluentBehaviorType oldType, EFluentBehaviorType newType)
	{
		if (IsObservedPetValid(out var petEntity))
		{
			EventAdapter<EModuleBattleEvents>.instance.DispatchEvent(EModuleBattleEvents.PetStateChange);
			CheckPetStates(petEntity);
		}
	}

	private void OnPetDataStateChange()
	{
		if (IsObservedPetValid())
		{
			EventAdapter<EModuleBattleEvents>.instance.DispatchEvent(EModuleBattleEvents.PetStateChange);
		}
	}

	private void OnPetHideShowStateChange()
	{
		if (IsObservedPetValid(out var petEntity))
		{
			EventAdapter<EModuleBattleEvents>.instance.DispatchEvent(EModuleBattleEvents.PetStateChange);
			CheckPetHideShowState(petEntity);
		}
	}

	private void OnPetBreakTargetChange(bool hasTarget)
	{
		if (IsObservedPetValid())
		{
			EventAdapter<EModuleBattleEvents>.instance.DispatchEvent(EModuleBattleEvents.PetBreakTargetChange, VarList.Get() < hasTarget);
		}
	}

	private void OnPetJointStrikeTypeChange(EPetJoinStrikeType oldType, EPetJoinStrikeType newType)
	{
		if (IsObservedPetValid())
		{
			EventAdapter<EModuleBattleEvents>.instance.DispatchEvent(EModuleBattleEvents.PetJointStrikeTypeChange, VarList.Get() < (int)newType < (int)oldType);
		}
	}

	private void CheckSkillStates(HeroEntity heroEntity)
	{
		if (heroEntity.data.entityId == _observedHeroEntityId)
		{
			SkillProperty skillProperty = heroEntity.data.skillProperty;
			CheckOneSkillCD(skillProperty, ESkillSlotType.Evade, ref _cdEvade, ref _chargeEvade);
			CheckOneSkillCD(skillProperty, ESkillSlotType.Skill2, ref _cdSkill2, ref _chargeSkill2);
			CheckOneSkillCD(skillProperty, ESkillSlotType.Countermeasures, ref _cdCountermeasures, ref _chargeCountermeasures);
			int cachedCharge = -1;
			CheckOneSkillCD(skillProperty, ESkillSlotType.UltraSkill, ref _cdUltra, ref cachedCharge);
			CheckFastRunState(heroEntity);
		}
	}

	private void CheckOneSkillCD(SkillProperty skillProp, ESkillSlotType slotType, ref float cachedCD, ref int cachedCharge)
	{
		SkillProperty.Skill skill = skillProp.GetSkillBySlot((int)slotType);
		if (skill != null)
		{
			if (slotType == ESkillSlotType.Skill2)
			{
				skill = skillProp.GetSkill(skill.id) ?? skill;
			}
			CoolDown coolDown = skill.coolDown;
			float num = MyFloatUtility.GetFloat(coolDown.coolTime);
			bool flag = cachedCD > 0.001f;
			bool flag2 = num > 0.001f;
			if (cachedCD >= 0f && (cachedCD - num > 0.001f || num - cachedCD > 0.001f))
			{
				EventAdapter<EModuleBattleEvents>.instance.DispatchEvent(EModuleBattleEvents.SkillCooldownRefresh, VarList.Get() < (int)slotType);
			}
			if (!flag & flag2)
			{
				EventAdapter<EModuleBattleEvents>.instance.DispatchEvent(EModuleBattleEvents.SkillCDStart, VarList.Get() < (int)slotType);
			}
			else if (flag && !flag2)
			{
				EventAdapter<EModuleBattleEvents>.instance.DispatchEvent(EModuleBattleEvents.SkillCDEnd, VarList.Get() < (int)slotType);
			}
			cachedCD = num;
			int currentChargeCount = coolDown.currentChargeCount;
			if (cachedCharge >= 0 && cachedCharge != currentChargeCount)
			{
				EventAdapter<EModuleBattleEvents>.instance.DispatchEvent(EModuleBattleEvents.SkillChargeCountChange, VarList.Get() < (int)slotType < currentChargeCount < cachedCharge);
			}
			cachedCharge = currentChargeCount;
		}
	}

	private void CheckPetStates(PetEntity petEntity)
	{
		if (petEntity.data.entityId == _observedPetEntityId)
		{
			float num = petEntity.PetUltimateCdTime(out var _);
			bool flag = _cachedPetUltCD > 0.001f;
			bool flag2 = num > 0.001f;
			if (!flag & flag2)
			{
				EventAdapter<EModuleBattleEvents>.instance.DispatchEvent(EModuleBattleEvents.PetUltimateCDStart);
			}
			else if (flag && !flag2)
			{
				EventAdapter<EModuleBattleEvents>.instance.DispatchEvent(EModuleBattleEvents.PetUltimateCDEnd);
			}
			_cachedPetUltCD = num;
		}
	}

	private void CheckPetHideShowState(PetEntity petEntity)
	{
		if (petEntity.data.entityId == _observedPetEntityId && petEntity.GetPlayer() != null)
		{
			float num = petEntity.PetHideShowCdTime(out var _, out var state);
			bool flag = _cachedPetHideShowCD > 0.001f;
			bool flag2 = num > 0.001f;
			if (!flag & flag2)
			{
				EventAdapter<EModuleBattleEvents>.instance.DispatchEvent(EModuleBattleEvents.PetHideShowCDStart, VarList.Get() < state);
			}
			else if (flag && !flag2)
			{
				EventAdapter<EModuleBattleEvents>.instance.DispatchEvent(EModuleBattleEvents.PetHideShowCDEnd, VarList.Get() < state);
			}
			_cachedPetHideShowCD = num;
		}
	}

	private void CheckFastRunState(HeroEntity heroEntity)
	{
		if (heroEntity.data.entityId == _observedHeroEntityId)
		{
			bool isFastRun = heroEntity.state != null && heroEntity.state.GetBool(23);
			DispatchFastRunState(isFastRun);
		}
	}

	private void DispatchFastRunState(bool isFastRun)
	{
		if (!_fastRunCacheInited || _cachedFastRun != isFastRun)
		{
			_cachedFastRun = isFastRun;
			_fastRunCacheInited = true;
			EventAdapter<EModuleBattleEvents>.instance.DispatchEvent(EModuleBattleEvents.HeroFastRunChange, VarList.Get() < isFastRun);
		}
	}

	public static void DispatchHeroUltimateOverLimitChange(int slot, EHeroUltimateOverLimitState state)
	{
		EventAdapter<EModuleBattleEvents>.instance.DispatchEvent(EModuleBattleEvents.HeroUltimateOverLimitChange, VarList.Get() < slot < (int)state);
	}

	private void ResetCache()
	{
		_cachedHasShield = false;
		_cachedShieldHp = 0;
		_cdEvade = -1f;
		_chargeEvade = -1;
		_cdSkill2 = -1f;
		_chargeSkill2 = -1;
		_cdUltra = -1f;
		_cdCountermeasures = -1f;
		_chargeCountermeasures = -1;
		_cachedFastRun = false;
		_fastRunCacheInited = false;
		_cachedPetUltCD = -1f;
		_cachedPetHideShowCD = -1f;
	}

	private void Cleanup()
	{
		UnregisterObservedEvents();
		UnregisterPlayerEvents();
	}

	private bool IsObservedHeroValid()
	{
		HeroEntity heroEntity;
		return IsObservedHeroValid(out heroEntity);
	}

	private bool IsObservedHeroValid(out HeroEntity heroEntity)
	{
		heroEntity = null;
		if (!_observing || _observedHeroEntityId < 0)
		{
			return false;
		}
		heroEntity = GetCurrentHeroEntity();
		if (heroEntity != null && heroEntity.data != null)
		{
			return heroEntity.data.entityId == _observedHeroEntityId;
		}
		return false;
	}

	private bool IsObservedPetValid()
	{
		PetEntity petEntity;
		return IsObservedPetValid(out petEntity);
	}

	private bool IsObservedPetValid(out PetEntity petEntity)
	{
		petEntity = null;
		if (!_observing || _observedPetEntityId < 0)
		{
			return false;
		}
		petEntity = GetCurrentPetEntity();
		if (petEntity != null && petEntity.data != null)
		{
			return petEntity.data.entityId == _observedPetEntityId;
		}
		return false;
	}

	private static HeroEntity GetCurrentHeroEntity()
	{
		return EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>();
	}

	private static PetEntity GetCurrentPetEntity()
	{
		return GetCurrentPetEntity(GetCurrentHeroEntity());
	}

	private static PetEntity GetCurrentPetEntity(HeroEntity heroEntity)
	{
		return (heroEntity?.data?.petEntity)?.GetEntity<PetEntity>();
	}
}
