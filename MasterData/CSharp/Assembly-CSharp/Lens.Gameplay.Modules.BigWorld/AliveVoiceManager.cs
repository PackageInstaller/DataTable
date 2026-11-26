using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Story;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class AliveVoiceManager : Singleton<AliveVoiceManager>
{
	public delegate void VoiceCallback(int id);

	public delegate void VoiceUnitRuleCallback(ulong UUId, int type, int tagID, string dynamicText);

	public enum VoiceType
	{
		EVoiceNone = 0,
		EVoiceFightStart = 1,
		EVoiceHeroExit = 2,
		EVoiceHeroEnter = 3,
		EVoiceBreak = 4,
		EVoiceInDanger = 6,
		EVoiceDead = 7,
		EVoiceEliteBossDead = 8,
		EVoiceEvade = 9,
		EVoiceJump = 10,
		EVoiceHurt = 11,
		EVoiceGreatHurt = 12,
		EVoiceHeal = 13,
		EVoiceEnterWitchTime = 14,
		EElementOverMaximum = 16,
		EElementBomb = 17,
		EVoiceEnterBreakStateOffField = 18,
		EVoiceEnterDebuffStateOffField = 19,
		EVoicePetUltraSkillReadyOffField = 23,
		EVoicePetUltraSkillFinishOffField = 24,
		EVoiceEvadeBoostStartOffField = 25,
		EVoicePetJointStrikeSkillStartOffField = 26,
		EVoiceUltraSkillStartOffField = 27,
		EEnterBossField = 29,
		EBossStartBattle = 30,
		EBossChangeState = 31,
		EBossWeak = 32,
		EVoiceBossKeySkillHit = 33,
		EVoiceBossKeySkillWarning = 34,
		EVoiceBossInvincibleSkillWarning = 35,
		EVoiceBossSummonSkillWarning = 36,
		EVoiceBossDead = 37,
		EVoiceNestCoopCatchSuccess = 42,
		EVoiceNestCoopCatchFail = 43,
		EVoicePetCatch = 15,
		EVoiceComboTarget1 = 20,
		EVoiceComboTarget2 = 21,
		EVoiceComboTarget3 = 22,
		EVoiceFightWin = 28,
		EDischargeAble = 38,
		EBossTransform = 39,
		ESummonBattle = 40,
		EProprietaryKiboSkill = 41,
		EVoiceIdle = 201,
		[InspectorName("[关卡] 早上的问候")]
		EVoiceGreetingMorning = 203,
		[InspectorName("[关卡] 下午的问候")]
		EVoiceGreetingAfternoon = 204,
		[InspectorName("[关卡] 晚上的问候")]
		EVoiceGreetingEvening = 205,
		[InspectorName("[关卡] 宝箱开启")]
		EVoiceTreasureGet = 209,
		[InspectorName("[关卡] 解谜完成")]
		EVoiceNormalPuzzleSolve = 213,
		[InspectorName("[关卡] 完成英雄切换")]
		EVoiceHeroSwitch = 215,
		[InspectorName("[关卡] 遇到一般敌人")]
		EVoiceNormalEnemy = 218,
		[InspectorName("[关卡] 遭遇强敌")]
		EVoiceStrongEnemy = 219,
		[InspectorName("[关卡] 行踪暴露")]
		EVoiceFoundbyEnemy = 220,
		[InspectorName("[关卡] 解谜开始")]
		EVoiceSummonPuzzle = 235,
		[InspectorName("[关卡] 传送点完成解锁")]
		EVoiceUnLockTeleport = 239,
		[InspectorName("[关卡] 奇波解谜-沟通(宠物语音)")]
		EVoicePetTalkPuzzle = 506,
		[InspectorName("[关卡] 奇波解谜-元素能力(宠物语音)")]
		EVoicePetSkillPuzzle = 507,
		[InspectorName("[关卡] 探索发现宝箱")]
		EVoiceTreasureFound = 208,
		[InspectorName("[关卡] 探索发现采集点")]
		EVoiceResourceFound = 210,
		[InspectorName("[关卡] 采集成功")]
		EVoiceCollectSuccess = 211,
		[InspectorName("[关卡] 解谜完成-重要")]
		EVoiceImportantPuzzleSolve = 212,
		[InspectorName("[关卡] 缺少交互道具")]
		EVoiceItemRequired = 214,
		[InspectorName("[关卡] 发现地标建筑")]
		EVoiceSceneryFound = 216,
		[InspectorName("[关卡] 发现地标中小物件")]
		EVoiceLandmarkFound = 217,
		[InspectorName("[关卡] 血量较低关心")]
		EVoiceHealCare = 229,
		[InspectorName("[关卡] 完成任务")]
		EVoiceMissionComplete = 230,
		[InspectorName("[关卡] 进入场景")]
		EVoiceEnterMap = 237,
		[InspectorName("[关卡] 进入场景-出身地")]
		EVoiceEnterBirthPlace = 238,
		[InspectorName("[关卡] 接取任务")]
		EVoiceMissionAccept = 242,
		[HideInInspector]
		EVoiceIdleFavor1 = 301,
		[HideInInspector]
		EVoiceIdleFavor2 = 302,
		[HideInInspector]
		EVoiceIdleFavor3 = 303,
		[HideInInspector]
		EVoiceIdleFavor4 = 304,
		[HideInInspector]
		EVoiceIdleFavor5 = 305,
		[HideInInspector]
		EVoiceIdleFavor6 = 306,
		[HideInInspector]
		EVoiceIdleFavor7 = 307,
		[HideInInspector]
		EVoiceIdleFavor8 = 308,
		[HideInInspector]
		EVoiceIdleFavor9 = 309,
		[HideInInspector]
		EVoiceIdleFavor10 = 310,
		EVoiceEscapeBattle = 221,
		EVoiceWinBattleHPHigh = 222,
		EVoiceWinBattleHPMed = 223,
		EVoiceWinBattleHPLow = 224,
		EVoiceLoseBattle = 225,
		EVoiceMVP = 226,
		EVoiceAudience = 227,
		EVoiceVictory = 228,
		EVoiceMountRide = 231,
		EVoiceMountFly = 232,
		EVoiceMountSwim = 233,
		EVoicePetUltraSkillReady = 501,
		EVoicePetResponseBreak = 502,
		EVoicePetResponseLowHP = 503,
		EVoicePetResponseSkill = 504,
		EVoicePetResponseChargeSkill = 512,
		EVoicePetPassiveSkill = 505,
		EVoicePetHurt = 508,
		EVoicePetLowHP = 509,
		EVoicePetDead = 510,
		EVoicePetReborn = 511,
		EVoiceHomePetSleep = 513,
		EVoiceHomePetHungry = 514,
		EVoiceHomePetHappy = 515,
		EVoiceHomePetIdle = 516
	}

	public struct GlobalGroupRequest
	{
		public int entityId;

		public TDBattleMessageUnitrule rule;

		public string sfxPath;

		public string dynamicText;
	}

	private Action m_allStopCallback;

	private VoiceCallback m_callback;

	private VoiceUnitRuleCallback m_unitRulecallback;

	private static Dictionary<int, List<GlobalGroupRequest>> m_globalGroupRequest = new Dictionary<int, List<GlobalGroupRequest>>();

	private static List<int> m_currentGlobalGroup = new List<int>();

	private Dictionary<uint, uint> m_VoicePlayData = new Dictionary<uint, uint>();

	private readonly Dictionary<int, float> m_VoiceTime = new Dictionary<int, float>();

	private bool m_isInHome;

	private VoiceEvent _voiceEvent;

	private List<IAliveVoice> _alives = new List<IAliveVoice>();

	public static int EnableVoice { get; set; } = 0;

	public static EBattlerServerFinishType lastBattleResult { get; private set; } = EBattlerServerFinishType.None;

	public static void AddGroupID(uint _groupID, uint _randomIndex)
	{
		Singleton<AliveVoiceManager>.p_instance.m_VoicePlayData.set_Item(_groupID, _randomIndex);
	}

	public static int GetGroupIndex(uint _groupID)
	{
		if (Singleton<AliveVoiceManager>.p_instance.m_VoicePlayData.ContainsKey(_groupID))
		{
			return (int)Singleton<AliveVoiceManager>.p_instance.m_VoicePlayData.get_Item(_groupID);
		}
		return -1;
	}

	public override void Initialize(Options options = null)
	{
		base.Initialize(options);
	}

	public override void EnterGame()
	{
		base.EnterGame();
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.EnterBattle, OnEnterBattle);
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.ExitBattle, OnExitBattle);
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.OnDead, OnDead);
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.OnReborn, OnReborn);
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.OnElementInjected, OnElementInjected);
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.OnTriggerElementTrigger, OnTriggerElementTrigger);
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.EnterWeakState, OnEnterWeakState);
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.CDReady, OnCDReady);
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.OnSkillStart, OnSkillStart);
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.OnSkillStop, OnSkillStop);
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.OnHpChange, OnHpChange);
		EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.MonsterInEnterBattleRangeChange, OnEnterBossField);
		DriveManager.AddDrive(EExternalDrive.CreateTeamEnd, OnCreateTeamEnd);
		ExternalManager.AddEvent(EExternalEventType.MountStateChange, OnMountStateChange);
		ExternalManager.AddEvent(EExternalEventType.PetHomeEnter, OnPetHomeEnter);
		ExternalManager.AddEvent(EExternalEventType.PetHomeExit, OnPetHomeExit);
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.CollectSuccess, OnCollectSuccess);
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.ItemLack, OnItemLack);
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.ResourceFound, OnResourceFound);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnExitBattle, OnExitBattle);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldEnd, OnFlowOver);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.TransferSceneEnd, OnFlowOver);
		InitializeVoiceEvent();
		EnableVoice = 0;
		m_isInHome = false;
		EventAdapter<VoiceType>.instance.Dispatch(VoiceType.EVoiceIdle);
		AzurWorld.FreedomDialogMgr.RegisterEvent(EFreedomDialogEvent.Start, OnFreedomDialogStart);
	}

	public override void ExitGame()
	{
		base.ExitGame();
		m_allStopCallback = null;
		m_callback = null;
		m_unitRulecallback = null;
		EnableVoice = 0;
		m_isInHome = false;
		m_globalGroupRequest.Clear();
		m_currentGlobalGroup.Clear();
		foreach (KeyValuePair<int, IAliveVoice> item in AliveVoiceDefine.voiceControlDic)
		{
			item.Value.Dispose();
		}
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.EnterBattle, OnEnterBattle);
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.ExitBattle, OnExitBattle);
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.OnDead, OnDead);
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.OnReborn, OnReborn);
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.OnElementInjected, OnElementInjected);
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.OnTriggerElementTrigger, OnTriggerElementTrigger);
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.EnterWeakState, OnEnterWeakState);
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.CDReady, OnCDReady);
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.OnSkillStart, OnSkillStart);
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.OnSkillStop, OnSkillStop);
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.OnHpChange, OnHpChange);
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.MonsterInEnterBattleRangeChange, OnEnterBossField);
		DriveManager.RemoveDrive(EExternalDrive.CreateTeamEnd, OnCreateTeamEnd);
		ExternalManager.RemoveEvent(EExternalEventType.MountStateChange, OnMountStateChange);
		ExternalManager.RemoveEvent(EExternalEventType.PetHomeEnter, OnPetHomeEnter);
		ExternalManager.RemoveEvent(EExternalEventType.PetHomeExit, OnPetHomeExit);
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.CollectSuccess, OnCollectSuccess);
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.ItemLack, OnItemLack);
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.ResourceFound, OnResourceFound);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnExitBattle, OnExitBattle);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldEnd, OnFlowOver);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.TransferSceneEnd, OnFlowOver);
		ClearVoiceEvent();
		AzurWorld.FreedomDialogMgr.UnregisterEvent(EFreedomDialogEvent.Start, OnFreedomDialogStart);
		m_VoiceTime.Clear();
	}

	public override void Reset()
	{
		base.Reset();
	}

	public override void Update()
	{
		base.Update();
		UpdateEvents();
		UpdateGlobalGroup();
	}

	private void UpdateGlobalGroup()
	{
		foreach (KeyValuePair<int, List<GlobalGroupRequest>> item in m_globalGroupRequest)
		{
			int index = UnityEngine.Random.Range(0, item.Value.Count);
			GlobalGroupRequest globalGroupRequest = item.Value.get_Item(index);
			(EntityManager.GetAliveEntity(globalGroupRequest.entityId)?.entity?.GetSystem<AliveVoiceSystem>())?.PlayVoiceDirectly(globalGroupRequest.rule, globalGroupRequest.sfxPath, globalGroupRequest.dynamicText);
		}
		m_globalGroupRequest.Clear();
	}

	public static void TryToReset()
	{
	}

	public static TDBattleMessageUnitrule GetVoiceUnitRule(VoiceType type)
	{
		return TDBaseTable<TDBattleMessageUnitruleTable, TDBattleMessageUnitrule, int>.GetData((int)type);
	}

	public static void AddVoiceListener(VoiceCallback callback)
	{
		AliveVoiceManager aliveVoiceManager = Singleton<AliveVoiceManager>.p_instance;
		aliveVoiceManager.m_callback = (VoiceCallback)System.Delegate.Combine(aliveVoiceManager.m_callback, callback);
	}

	public static void AddVoiceUnitRuleListener(VoiceUnitRuleCallback callback)
	{
		AliveVoiceManager aliveVoiceManager = Singleton<AliveVoiceManager>.p_instance;
		aliveVoiceManager.m_unitRulecallback = (VoiceUnitRuleCallback)System.Delegate.Combine(aliveVoiceManager.m_unitRulecallback, callback);
	}

	public static void RemoveVoiceListener(VoiceCallback callback)
	{
		AliveVoiceManager aliveVoiceManager = Singleton<AliveVoiceManager>.p_instance;
		aliveVoiceManager.m_callback = (VoiceCallback)System.Delegate.Remove(aliveVoiceManager.m_callback, callback);
	}

	public void StopAll()
	{
		m_allStopCallback?.Invoke();
	}

	public static void AddVoiceAllStopListener(Action callback)
	{
		AliveVoiceManager aliveVoiceManager = Singleton<AliveVoiceManager>.p_instance;
		aliveVoiceManager.m_allStopCallback = (Action)System.Delegate.Combine(aliveVoiceManager.m_allStopCallback, callback);
	}

	public static void RemoveVoiceAllStopListener(Action callback)
	{
		AliveVoiceManager aliveVoiceManager = Singleton<AliveVoiceManager>.p_instance;
		aliveVoiceManager.m_allStopCallback = (Action)System.Delegate.Remove(aliveVoiceManager.m_allStopCallback, callback);
	}

	public static void RemoveVoiceUnitRuleListener(VoiceUnitRuleCallback callback)
	{
		AliveVoiceManager aliveVoiceManager = Singleton<AliveVoiceManager>.p_instance;
		aliveVoiceManager.m_unitRulecallback = (VoiceUnitRuleCallback)System.Delegate.Remove(aliveVoiceManager.m_unitRulecallback, callback);
	}

	public static void DispatcherListener(int id)
	{
		Singleton<AliveVoiceManager>.p_instance.m_callback?.Invoke(id);
	}

	public static void DispatcherUnitRuleListener(ulong UUID, int type, int tagID, string dynamicText = "")
	{
		Singleton<AliveVoiceManager>.p_instance.m_unitRulecallback?.Invoke(UUID, type, tagID, dynamicText);
	}

	public static bool PlayVoice(int voiceId, GameObject gameObject)
	{
		TDBattleMessage data = TDBaseTable<TDBattleMessageTable, TDBattleMessage, int>.GetData(voiceId);
		if (data == null)
		{
			Debug.LogErrorFormat("[voice]:找不到voice {0} 不在 battle_message表中", voiceId);
			return false;
		}
		_ = data.dialogueId;
		DispatcherListener(voiceId);
		return true;
	}

	public static bool PlayVoice(VoiceType voiceType, EntityHandle entity, string dynamicText = "", bool forcePlay = false)
	{
		return EntityPlayVoice(entity, voiceType, dynamicText, forcePlay);
	}

	public static bool PlayVoice(int voiceId)
	{
		if (voiceId == 31)
		{
			bool flag = false;
			if (EntityManager.ControllingHeroEntity != null)
			{
				flag = EntityPlayVoice(EntityManager.ControllingHeroEntity, VoiceType.EBossChangeState);
			}
			if (!flag)
			{
				RandomOffField(VoiceType.EBossChangeState);
			}
		}
		return true;
	}

	public static bool PlayVoice(VoiceType voiceType)
	{
		if (EntityManager.ControllingHeroEntity != null)
		{
			return EntityPlayVoice(EntityManager.ControllingHeroEntity, voiceType);
		}
		return false;
	}

	private void RandomAll(VoiceType voiceType)
	{
		List<EntityHandle> aliveHeros = EntityManager.GetAliveHeros();
		while (aliveHeros.Count != 0)
		{
			int index = UnityEngine.Random.Range(0, aliveHeros.Count);
			if (EntityPlayVoice(aliveHeros.get_Item(index), voiceType))
			{
				break;
			}
			aliveHeros.Remove(aliveHeros.get_Item(index));
		}
	}

	private void OnFreedomDialogStart(EFreedomDialogEvent id, VarList args)
	{
		StopAll();
	}

	private static bool RandomOffField(VoiceType voiceType)
	{
		List<EntityHandle> aliveHeroesOffField = EntityManager.GetAliveHeroesOffField();
		while (true)
		{
			if (aliveHeroesOffField.Count == 0)
			{
				return false;
			}
			int index = UnityEngine.Random.Range(0, aliveHeroesOffField.Count);
			if (EntityPlayVoice(aliveHeroesOffField.get_Item(index), voiceType))
			{
				break;
			}
			aliveHeroesOffField.Remove(aliveHeroesOffField.get_Item(index));
		}
		return true;
	}

	private static bool EntityPlayVoice(EntityHandle handle, VoiceType voiceType, string dynamicText = "", bool forcePlay = false)
	{
		if (handle == null || !handle.IsValid() || !handle.GetEntity<AliveEntity>().data.isMainControl)
		{
			return false;
		}
		AliveVoiceSystem system = handle.entity.GetSystem<AliveVoiceSystem>();
		if (system != null && system.PlayVoice(voiceType, dynamicText, forcePlay))
		{
			return true;
		}
		return false;
	}

	public static void AddGlobalGroup(int entityId, TDBattleMessageUnitrule rule, string sfxPath, string dynamicText)
	{
		if (!m_globalGroupRequest.TryGetValue(rule.messageGroup, out var value))
		{
			value = new List<GlobalGroupRequest>();
			m_globalGroupRequest.Add(rule.messageGroup, value);
		}
		GlobalGroupRequest item = new GlobalGroupRequest
		{
			entityId = entityId,
			rule = rule,
			sfxPath = sfxPath,
			dynamicText = dynamicText
		};
		value.Add(item);
	}

	public static void ActivateGlobalGroup(int groupID)
	{
		if (groupID != 0 && !m_currentGlobalGroup.Contains(groupID))
		{
			m_currentGlobalGroup.Add(groupID);
		}
	}

	public static void DeactivateGlobalGroup(int groupID)
	{
		if (groupID != 0 && m_currentGlobalGroup.Contains(groupID))
		{
			m_currentGlobalGroup.Remove(groupID);
		}
	}

	public static bool IsInGlobalGroup(int id)
	{
		if (id != 0)
		{
			return m_currentGlobalGroup.Contains(id);
		}
		return false;
	}

	public static void PlayOtherEntityVoice(ETransmitType _type, ITransmitArgs args)
	{
		List<EntityHandle> aliveHeroesOffField = EntityManager.GetAliveHeroesOffField();
		if (aliveHeroesOffField.Count > 0)
		{
			aliveHeroesOffField.get_Item(UnityEngine.Random.Range(0, aliveHeroesOffField.Count - 1)).GetEntity<HeroEntity>().Transmit(_type, args);
		}
	}

	private void OnEnterBattle(BaseTriggerParams obj)
	{
		lastBattleResult = EBattlerServerFinishType.None;
		bool flag = false;
		if (BattleManager.battleFieldEntity != null)
		{
			foreach (MonsterGroupBattleInfo nowBattleInfo in BattleManager.battleNormalCenter.GetNowBattleInfoList())
			{
				if (nowBattleInfo.enemyGroup.HasMonsterType(EMonsterType.BOSS))
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			bool flag2 = false;
			if (EntityManager.ControllingHeroEntity != null)
			{
				flag2 = EntityPlayVoice(EntityManager.ControllingHeroEntity, VoiceType.EBossStartBattle);
			}
			if (!flag2)
			{
				RandomOffField(VoiceType.EBossStartBattle);
			}
		}
		else
		{
			PlayVoice(VoiceType.EVoiceFightStart);
		}
	}

	private void OnExitBattle(BaseTriggerParams obj)
	{
		if (!(obj is ExitBattleTriggerParams exitBattleTriggerParams))
		{
			return;
		}
		lastBattleResult = exitBattleTriggerParams.exitBattleType;
		switch (exitBattleTriggerParams.exitBattleType)
		{
		case EBattlerServerFinishType.None:
			PlayVoice(VoiceType.EVoiceEscapeBattle, EntityManager.ControllingHeroEntity);
			break;
		case EBattlerServerFinishType.Win:
		{
			HPJudge(VoiceType.EVoiceWinBattleHPHigh, EntityManager.ControllingHeroEntity);
			HPJudge(VoiceType.EVoiceWinBattleHPMed, EntityManager.ControllingHeroEntity);
			HPJudge(VoiceType.EVoiceWinBattleHPLow, EntityManager.ControllingHeroEntity);
			List<EntityHandle> aliveHeroesOffField = EntityManager.GetAliveHeroesOffField();
			if (aliveHeroesOffField.Count <= 0)
			{
				break;
			}
			List<(int, float)> orderedDamageEntity = DPSRecordManager.GetOrderedDamageEntity();
			if (orderedDamageEntity.Count > 0 && orderedDamageEntity.get_Item(0).Item1 == EntityManager.ControllingHeroEntity?.entity?.data?.entityId && RandomOffField(VoiceType.EVoiceMVP))
			{
				break;
			}
			EntityHandle entityHandle = null;
			for (int i = 0; i < aliveHeroesOffField.Count; i++)
			{
				if (!aliveHeroesOffField.get_Item(i).GetEntity<HeroEntity>().data.HasAppeared)
				{
					entityHandle = aliveHeroesOffField.get_Item(i);
					break;
				}
			}
			if (entityHandle == null || !PlayVoice(VoiceType.EVoiceAudience, entityHandle))
			{
				RandomOffField(VoiceType.EVoiceVictory);
			}
			break;
		}
		case EBattlerServerFinishType.ForceOut:
			PlayVoice(VoiceType.EVoiceEscapeBattle, EntityManager.ControllingHeroEntity);
			break;
		case EBattlerServerFinishType.Defeat:
		case EBattlerServerFinishType.TimeOut:
			break;
		}
	}

	private void OnDead(BaseTriggerParams obj)
	{
		if (!(obj is TransmitTriggerParams transmitTriggerParams))
		{
			return;
		}
		Entity entity = transmitTriggerParams.entity.entity;
		if (!(entity is HeroEntity heroEntity))
		{
			if (!(entity is MonsterEntity monsterEntity))
			{
				if (entity is PetEntity petEntity && petEntity.data.IsPresent())
				{
					EntityPlayVoice(transmitTriggerParams.entity, VoiceType.EVoicePetDead, "", forcePlay: true);
				}
				return;
			}
			if (monsterEntity.data.monsterType == EMonsterType.BOSS)
			{
				EntityPlayVoice(EntityManager.ControllingHeroEntity, VoiceType.EVoiceEliteBossDead);
			}
			if (monsterEntity.data.monsterType == EMonsterType.Elite)
			{
				EntityPlayVoice(EntityManager.ControllingHeroEntity, VoiceType.EVoiceEliteBossDead);
			}
			if (monsterEntity.data.monsterType == EMonsterType.BOSS)
			{
				RandomOffField(VoiceType.EVoiceBossDead);
			}
		}
		else if (heroEntity == EntityManager.ControllingHeroEntity?.entity)
		{
			EntityPlayVoice(transmitTriggerParams.entity, VoiceType.EVoiceDead, "", forcePlay: true);
		}
	}

	private void OnReborn(BaseTriggerParams obj)
	{
		if (obj is TransmitTriggerParams transmitTriggerParams && transmitTriggerParams.entity.entity is PetEntity)
		{
			EntityPlayVoice(transmitTriggerParams.entity, VoiceType.EVoicePetReborn);
		}
	}

	private void OnEnterWeakState(BaseTriggerParams obj)
	{
		RandomOffField(VoiceType.EVoiceEnterBreakStateOffField);
	}

	private void OnElementInjected(BaseTriggerParams obj)
	{
		if (!(obj is OnElementInjectedTriggerParams onElementInjectedTriggerParams))
		{
			return;
		}
		if (onElementInjectedTriggerParams.entity == EntityManager.ControllingEntity && onElementInjectedTriggerParams.element.tags.Contains(54))
		{
			RandomOffField(VoiceType.EVoiceEnterDebuffStateOffField);
		}
		if (onElementInjectedTriggerParams.entity == EntityManager.ControllingEntity && onElementInjectedTriggerParams.element.tags.Contains(900))
		{
			RandomOffField(VoiceType.EVoiceBossKeySkillHit);
		}
		if (onElementInjectedTriggerParams.entity.entity.data.entityType == EEntityType.Monster && onElementInjectedTriggerParams.entity.entity is AliveEntity aliveEntity)
		{
			int elementsNum = aliveEntity.data.elementProperty.GetElementsNum(EElementTag.Reverberation);
			int voiceParamData = GetVoiceParamData(VoiceType.EDischargeAble);
			if (elementsNum >= voiceParamData)
			{
				PlayOtherEntityVoice(ETransmitType.DischargeAble, null);
			}
		}
	}

	private void OnTriggerElementTrigger(BaseTriggerParams obj)
	{
		if (obj is ElementTriggerParams { entity: not null } elementTriggerParams && elementTriggerParams.entity.entity is PetEntity petEntity && petEntity.data.IsPresent() && elementTriggerParams.element.tags.Contains(500))
		{
			TDSkill data = TDBaseTable<TDSkillTable, TDSkill, int>.GetData(elementTriggerParams.element.skillId);
			EntityPlayVoice(elementTriggerParams.entity, VoiceType.EVoicePetPassiveSkill, data.name.value);
		}
	}

	private int GetVoiceParamData(VoiceType _type, int _index = 0)
	{
		TDBattleMessageUnitrule voiceUnitRule = GetVoiceUnitRule(_type);
		if (voiceUnitRule == null)
		{
			return -1;
		}
		if (voiceUnitRule.GetEventParameter().Count < 0)
		{
			return -1;
		}
		return voiceUnitRule.GetEventParameter().get_Item(_index);
	}

	private void OnCDReady(BaseTriggerParams obj)
	{
		if (obj is CDReadyTriggerParams cDReadyTriggerParams && cDReadyTriggerParams.entity.entity is PetEntity petEntity && cDReadyTriggerParams.skill == petEntity.data.skillProperty.GetSkillBySlot(206) && petEntity.data.entityType != EEntityType.Mount && petEntity.data.aliveState == EEntityAliveState.Alive && !(petEntity.data.aliveProperty.hp <= 0f) && petEntity.data.IsPresent() && petEntity.data.isMainControl)
		{
			EntityPlayVoice(cDReadyTriggerParams.entity, VoiceType.EVoicePetUltraSkillReady);
			RandomOffField(VoiceType.EVoicePetUltraSkillReadyOffField);
		}
	}

	private void OnSkillStart(BaseTriggerParams obj)
	{
		if (!(obj is TransmitTriggerParams { args: OnSkillStartTransmitArgs args } transmitTriggerParams))
		{
			return;
		}
		if (transmitTriggerParams.entity.entity is HeroEntity heroEntity && heroEntity.data.isMainControl)
		{
			SkillProperty.Skill skill = heroEntity.data.skillProperty.GetSkill(args.skillId);
			if (skill == heroEntity.data.skillProperty.GetSkillBySlot(207))
			{
				RandomOffField(VoiceType.EVoiceEvadeBoostStartOffField);
			}
			else if (skill == heroEntity.data.skillProperty.GetSkillBySlot(4))
			{
				RandomOffField(VoiceType.EVoiceUltraSkillStartOffField);
			}
		}
		else if (transmitTriggerParams.entity.entity is PetEntity petEntity && petEntity.data.isMainControl)
		{
			SkillProperty.Skill skill2 = petEntity.data.skillProperty.GetSkill(args.skillId);
			if (skill2 == petEntity.data.skillProperty.GetSkillBySlot(601))
			{
				RandomOffField(VoiceType.EVoicePetJointStrikeSkillStartOffField);
			}
			if (petEntity.data.IsPresent())
			{
				if (skill2.config.GetPetSkillLogicTag().ContainsKey(300))
				{
					EntityPlayVoice(transmitTriggerParams.entity, VoiceType.EVoicePetResponseBreak);
				}
				else if (skill2.config.GetPetSkillLogicTag().ContainsKey(200))
				{
					EntityPlayVoice(transmitTriggerParams.entity, VoiceType.EVoicePetResponseLowHP);
				}
				else if (skill2.config.GetPetSkillLogicTag().ContainsKey(80))
				{
					EntityPlayVoice(transmitTriggerParams.entity, VoiceType.EVoicePetResponseSkill);
				}
				else if (skill2.config.GetPetSkillLogicTag().ContainsKey(150))
				{
					EntityPlayVoice(transmitTriggerParams.entity, VoiceType.EVoicePetResponseChargeSkill, skill2.skillConfig.name.value);
				}
				else if (skill2.config.GetSkillTag().Contains(21) && (skill2.config.skillValidityCondition.Contains(2) || skill2.config.skillValidityCondition.Contains(4) || skill2.config.skillValidityCondition.Contains(5)))
				{
					EntityPlayVoice(transmitTriggerParams.entity, VoiceType.EVoicePetPassiveSkill, skill2.skillConfig.name.value);
				}
			}
		}
		else if (transmitTriggerParams.entity.entity is MonsterEntity monsterEntity && monsterEntity.data.isMainControl)
		{
			SkillProperty.Skill skill3 = monsterEntity.data.skillProperty.GetSkill(args.skillId);
			if (skill3.config.GetSkillTag().Contains(900))
			{
				RandomOffField(VoiceType.EVoiceBossKeySkillWarning);
			}
			if (skill3.config.GetSkillTag().Contains(901))
			{
				RandomOffField(VoiceType.EVoiceBossInvincibleSkillWarning);
			}
			if (skill3.config.GetSkillTag().Contains(902))
			{
				RandomOffField(VoiceType.EVoiceBossSummonSkillWarning);
			}
			if (skill3.config.GetSkillTag().Contains(903))
			{
				PlayVoice(VoiceType.EBossTransform);
			}
		}
	}

	private void OnSkillStop(BaseTriggerParams obj)
	{
		if (obj is TransmitTriggerParams { args: OnSkillStopTransmitArgs args } transmitTriggerParams && transmitTriggerParams.entity.entity is PetEntity petEntity && petEntity.data.isMainControl && petEntity.data.skillProperty.GetSkill(args.skillId) == petEntity.data.skillProperty.GetSkillBySlot(206))
		{
			RandomOffField(VoiceType.EVoicePetUltraSkillFinishOffField);
		}
	}

	private void OnEnterBossField(EWorldObjectEvent id, VarList args)
	{
		if (args.GetBool(0))
		{
			bool flag = false;
			if (EntityManager.ControllingHeroEntity != null)
			{
				flag = EntityPlayVoice(EntityManager.ControllingHeroEntity, VoiceType.EEnterBossField);
			}
			if (!flag)
			{
				RandomOffField(VoiceType.EEnterBossField);
			}
		}
	}

	private void OnCreateTeamEnd(BaseDriveArgs obj)
	{
		if (lastBattleResult == EBattlerServerFinishType.Defeat)
		{
			PlayVoice(VoiceType.EVoiceLoseBattle, EntityManager.ControllingHeroEntity);
		}
		lastBattleResult = EBattlerServerFinishType.None;
	}

	private void OnMountStateChange(BaseEventArgs obj)
	{
		if (obj is MountStateChangeEventArgs { state: WorldMapPlayerMountStatusType.WmpmstWaterSurface })
		{
			PlayVoice(VoiceType.EVoiceMountSwim, EntityManager.ControllingHeroEntity);
		}
	}

	private void OnHpChange(BaseTriggerParams args)
	{
		if (!(args is OnHpChangeTriggerParams onHpChangeTriggerParams) || !(EntityManager.GetEntity(onHpChangeTriggerParams.executorEntity).entity is MonsterEntity monsterEntity) || !monsterEntity.data.isMainControl || monsterEntity.data.monsterType != EMonsterType.BOSS)
		{
			return;
		}
		float num = monsterEntity.data.aliveProperty.hp / monsterEntity.data.aliveProperty.maxHp;
		float num2 = monsterEntity.data.aliveProperty.hp + onHpChangeTriggerParams.value;
		if (num2 <= 0f)
		{
			num2 = 0f;
		}
		float num3 = num2 / monsterEntity.data.aliveProperty.maxHp;
		float num4 = (float)GetVoiceUnitRule(VoiceType.EBossWeak).GetEventParameter().get_Item(0) / 10000f;
		if (num > num4 && num3 <= num4)
		{
			bool flag = false;
			if (EntityManager.ControllingHeroEntity != null)
			{
				flag = EntityPlayVoice(EntityManager.ControllingHeroEntity, VoiceType.EBossWeak);
			}
			if (!flag)
			{
				RandomOffField(VoiceType.EBossWeak);
			}
		}
	}

	private bool HPJudge(VoiceType voiceType, EntityHandle aliveEntity)
	{
		if (aliveEntity == null || !aliveEntity.IsValid() || !aliveEntity.GetEntity<AliveEntity>().data.isMainControl)
		{
			return false;
		}
		TDBattleMessageUnitrule voiceUnitRule = GetVoiceUnitRule(voiceType);
		if (voiceUnitRule.GetEventParameter().Count < 2)
		{
			return false;
		}
		float num = aliveEntity.GetEntity<AliveEntity>().data.aliveProperty.hp / aliveEntity.GetEntity<AliveEntity>().data.aliveProperty.maxHp;
		float num2 = (float)voiceUnitRule.GetEventParameter().get_Item(0) / 10000f;
		if ((float)voiceUnitRule.GetEventParameter().get_Item(1) / 10000f < num && num <= num2)
		{
			PlayVoice(voiceType, EntityManager.ControllingHeroEntity);
			return true;
		}
		return false;
	}

	public static AudioSourceWrap PlayVoice(string voiceKey, int voiceIndex = 0, bool timerControl = true, int entityCfgId = 0)
	{
		TDSystemVoiceUnitrule data = TDSystemVoiceUnitruleTable.GetData(voiceKey);
		if (CheckPlay(voiceKey, timerControl))
		{
			AddVoiceTimer(data.id, data.blockTriggerDuration);
			string voiceId = data.GetVoiceId(voiceIndex);
			voiceId = ((entityCfgId > 0) ? StringTool.Format(voiceId, entityCfgId) : voiceId);
			return AudioManager.Play(voiceId);
		}
		return default;
	}

	public static AudioSourceWrap PlayWorldVoice(string voiceKey, GameObject gameObject, int voiceIndex = 0, bool timerControl = true)
	{
		TDSystemVoiceUnitrule data = TDSystemVoiceUnitruleTable.GetData(voiceKey);
		if (CheckPlay(voiceKey, timerControl))
		{
			AddVoiceTimer(data.id, data.blockTriggerDuration);
			return AudioManager.Play(data.GetVoiceId(voiceIndex), gameObject);
		}
		return default;
	}

	public static AudioSourceWrap PlayEntityVoice(string voiceKey, bool isDefaultHero = false, int voiceIndex = 0, bool timerControl = true, int entityCfgId = 0)
	{
		int entityCfgId2 = entityCfgId;
		if (isDefaultHero)
		{
			ulong defaultHeroGuid = AzurWorld.heroMgr.GetDefaultHeroGuid();
			entityCfgId2 = AzurWorld.heroMgr.GetHero(defaultHeroGuid).configId;
		}
		return PlayVoice(voiceKey, voiceIndex, timerControl, entityCfgId2);
	}

	public static bool CheckPlay(string voiceKey, bool timerControl = true)
	{
		TDSystemVoiceUnitrule data = TDSystemVoiceUnitruleTable.GetData(voiceKey);
		bool flag = data.blockTriggerDuration <= 0 || CheckVoiceTimer(data.id, timerControl);
		if (flag)
		{
			int triggerProbability = data.triggerProbability;
			int num = RandomUtility.Range(1, 10000);
			flag = triggerProbability >= num;
		}
		return flag;
	}

	private static void AddVoiceTimer(int id, int duration, bool timerControl = true)
	{
		float num = (float)duration * 0.001f;
		Singleton<AliveVoiceManager>.p_instance.m_VoiceTime.set_Item(id, timerControl ? (TimeManager.globalTime + num) : (TimeManager.realTime + num));
	}

	private static bool CheckVoiceTimer(int id, bool timerControl = true)
	{
		if (!Singleton<AliveVoiceManager>.p_instance.m_VoiceTime.TryGetValue(id, out var value))
		{
			return true;
		}
		if (!timerControl)
		{
			return TimeManager.realTime > value;
		}
		return TimeManager.globalTime > value;
	}

	private void OnPetHomeEnter(BaseEventArgs obj)
	{
		if (!m_isInHome && AzurWorld.HomeMgr.isInHome)
		{
			EnableVoice--;
			m_isInHome = true;
		}
	}

	private void OnPetHomeExit(BaseEventArgs obj)
	{
		if (m_isInHome && !AzurWorld.HomeMgr.isInHome)
		{
			EnableVoice++;
			m_isInHome = false;
		}
	}

	private void OnCollectSuccess(BaseTriggerParams args)
	{
		EventAdapter<VoiceType>.instance.Dispatch(VoiceType.EVoiceCollectSuccess);
	}

	private void OnItemLack(BaseTriggerParams args)
	{
		EventAdapter<VoiceType>.instance.Dispatch(VoiceType.EVoiceItemRequired);
	}

	private void OnResourceFound(BaseTriggerParams args)
	{
		EventAdapter<VoiceType>.instance.Dispatch(VoiceType.EVoiceResourceFound);
	}

	private void OnExitBattle(EWorldEvent tEvent, VarList args)
	{
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity == null || !(controllingHeroEntity.entity is HeroEntity { data: var data } heroEntity) || data?.aliveProperty == null)
		{
			return;
		}
		TDBattleMessageUnitrule voiceUnitRule = GetVoiceUnitRule(VoiceType.EVoiceHealCare);
		if (voiceUnitRule != null && voiceUnitRule.GetEventParameter().Count > 0)
		{
			float num = (float)voiceUnitRule.GetEventParameter().get_Item(0) / 10000f;
			if (heroEntity.data.aliveProperty.hp / heroEntity.data.aliveProperty.maxHp <= num)
			{
				EventAdapter<VoiceType>.instance.Dispatch(VoiceType.EVoiceHealCare);
			}
		}
	}

	private void OnFlowOver(EGameFlowEvent id, VarList args)
	{
		TDWorldCity data = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(AzurWorld.Instance.CurWorldId);
		if (data == null || data.type != 1)
		{
			return;
		}
		EventAdapter<VoiceType>.instance.Dispatch(VoiceType.EVoiceGreetingMorning);
		EventAdapter<VoiceType>.instance.Dispatch(VoiceType.EVoiceGreetingAfternoon);
		EventAdapter<VoiceType>.instance.Dispatch(VoiceType.EVoiceGreetingEvening);
		if (!AliveVoiceGreetingTime.IsOver() || !EntityManager.ControllingEntity.IsValid())
		{
			return;
		}
		Vector3 position = EntityManager.ControllingEntity.entity.transform.position;
		bool success = false;
		int closestPosition = TDWorldBorthposTable.GetClosestPosition(AzurWorld.Instance.CurWorldId, position, out success);
		if (!success)
		{
			return;
		}
		Vector3 position2 = TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetData(closestPosition).GetPosition();
		if (Vector3.Distance(position, position2) < 1f)
		{
			if (TDBaseTable<TDNationsGroupTable, TDNationsGroup, int>.GetData(TDBaseTable<TDHeroTable, TDHero, int>.GetData(EntityManager.ControllingEntity.entity.data.configId).groups).borhtposID.Contains(closestPosition))
			{
				EventAdapter<VoiceType>.instance.Dispatch(VoiceType.EVoiceEnterBirthPlace);
			}
			else
			{
				EventAdapter<VoiceType>.instance.Dispatch(VoiceType.EVoiceEnterMap);
			}
		}
	}

	public override void Ctor()
	{
		base.Ctor();
		_voiceEvent = EventAdapter<VoiceType>.CreateInstance() as VoiceEvent;
	}

	public void InitializeVoiceEvent()
	{
		foreach (int key in AliveVoiceDefine.voiceControlDic.Keys)
		{
			EventAdapter<VoiceType>.instance.Listen((VoiceType)key, OnEventVoiceCommonEvent);
		}
	}

	public void ClearVoiceEvent()
	{
		foreach (int key in AliveVoiceDefine.voiceControlDic.Keys)
		{
			EventAdapter<VoiceType>.instance.Cancel((VoiceType)key, OnEventVoiceCommonEvent);
		}
	}

	private void UpdateEvents()
	{
		for (int i = 0; i < _alives.Count; i++)
		{
			_alives.get_Item(i).Update();
			if (_alives.get_Item(i).CanReset())
			{
				_alives.get_Item(i).Reset();
				_alives.RemoveAt(i);
				i--;
			}
		}
	}

	public void OnEventVoiceCommonEvent(VoiceType id, VarList args)
	{
		if (AliveVoiceDefine.voiceControlDic.TryGetValue((int)id, out var value))
		{
			value.Init();
			value.CheckExecute(id, args);
			if (value.CanReset())
			{
				value.Reset();
			}
			else if (!_alives.Contains(value))
			{
				_alives.Add(value);
			}
		}
	}

	public static int GetVoiceEsencialParam(VoiceType id)
	{
		if (AliveVoiceDefine.voiceControlDic.TryGetValue((int)id, out var value))
		{
			return value.EsencialParam();
		}
		return 0;
	}
}
