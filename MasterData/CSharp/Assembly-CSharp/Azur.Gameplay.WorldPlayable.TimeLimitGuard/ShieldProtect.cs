using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.TimeLimitGuard;

public class ShieldProtect : IUpdatablePlayableModule, IPlayableModule, IClass
{
	private ChallengeOperateHandle m_ChallengeHandle;

	private const float GUARD_TARGET_ANIM_DURATION = 60f;

	protected const float FADE_EXTRA_TIME = 0.5f;

	protected PlayableUnit m_PlayableUnit;

	protected ShieldProtectInitData m_Data;

	protected PlayableGuardTargetComponent m_GuardTargetComp;

	protected PlayableMonsterWaveComponent m_MonsterWaveComp;

	protected LangString m_ChallengeTargetWord;

	protected ChallengeItemHpUpdateData m_ChallengeUpdateData;

	protected bool m_CountDown;

	protected float m_HpRatio;

	protected bool m_IsFading;

	protected float m_RemainFadeTime;

	protected bool m_ClearEnemyGroup;

	protected float m_NowTime;

	protected int m_rangeID;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public bool isUnique => true;

	PlayableUnit IPlayableModule.playableUnit
	{
		get
		{
			return m_PlayableUnit;
		}
		set
		{
			m_PlayableUnit = value;
		}
	}

	public bool initialized { get; private set; }

	public bool isGuardPlaying { get; private set; }

	public bool isSuccess { get; private set; }

	public int successScore { get; private set; }

	protected string guardTargetAnimState => m_Data.guardTargetAnimState;

	private event Action<IPlayableModule> m_OnStartEvent;

	private event Action<IPlayableModule, bool> m_OnStopEvent;

	private ChallengeOperateHandle EnsureChallengeHandle()
	{
		if (!m_ChallengeHandle.IsValid)
		{
			m_ChallengeHandle = AzurWorld.ChallengeMgr.ShowChallengeTarget(new ChallengeMutexKey(EChallengeMutexKey.Playable, m_PlayableUnit.id));
		}
		return m_ChallengeHandle;
	}

	public void OnReset()
	{
		ResetAll();
	}

	public void OnCreate()
	{
	}

	public void OnPlayableStart()
	{
		StartInternal();
	}

	public void OnPlayableStop()
	{
	}

	public void RegisterOnStartEvent(Action<IPlayableModule> cb)
	{
		m_OnStartEvent += cb;
	}

	public void UnregisterOnStartEvent(Action<IPlayableModule> cb)
	{
		m_OnStartEvent -= cb;
	}

	public void RegisterOnStopEvent(Action<IPlayableModule, bool> cb)
	{
		m_OnStopEvent += cb;
	}

	public void UnregisterOnStopEvent(Action<IPlayableModule, bool> cb)
	{
		m_OnStopEvent -= cb;
	}

	public void OnUpdate(float deltaTime)
	{
		UpdateTimer(deltaTime);
		CheckGuardTargetStatus();
	}

	public void OnWorldUpdate(float deltaTime)
	{
	}

	public void OnRenderUpdate(float deltaTime)
	{
	}

	public void Initialize(ShieldProtectInitData initData)
	{
		initialized = false;
		if (m_PlayableUnit == null)
		{
			MJLog.LogError("[守护玩法] 未找到所属对应玩法实例,初始化失败！", ELogModule.Playable);
			return;
		}
		string playableUnitName = "守护玩法";
		PlayableGuardTargetInitData initData2 = new PlayableGuardTargetInitData
		{
			playableUnitName = playableUnitName,
			guardTargetTag = initData.guardTargetTag,
			dummyGuardTargetTag = initData.dummyGuardTargetTag,
			guardTargetAnimState = initData.guardTargetAnimState,
			guardTime = -1f,
			hideDummyEntity = false,
			onGuardTargetInstanceCreated = OnGuardTargetInstanceCreated,
			onGuardTargetDying = OnGuardTargetDying
		};
		m_GuardTargetComp = m_PlayableUnit.AddComponent<PlayableGuardTargetComponent>();
		if (!m_GuardTargetComp.Initialize(initData2))
		{
			return;
		}
		PlayableMonsterWaveInitData initData3 = new PlayableMonsterWaveInitData
		{
			playableUnitName = playableUnitName,
			monsterGroupIdList = new List<int>(initData.monsterGroupIdList),
			monsterSpawnIntervals = new List<float>(initData.monsterSpawnIntervals),
			onEnemyGroupCreated = OnEnemyGroupCreated,
			onAllWaveEnemyDying = OnAllWaveEnemyDying,
			onEnemyRemoved = null
		};
		m_MonsterWaveComp = m_PlayableUnit.AddComponent<PlayableMonsterWaveComponent>();
		if (!m_MonsterWaveComp.Initialize(initData3))
		{
			ResetInitData();
			MJLog.LogError("[守护玩法] 玩法未正确配置怪物组,找不到对应的怪物组子对象,初始化失败！", ELogModule.Playable);
			return;
		}
		m_ChallengeTargetWord = null;
		if (!string.IsNullOrEmpty(initData.challengeTargetWordKey))
		{
			m_ChallengeTargetWord = TDWordsTable.GetData(initData.challengeTargetWordKey).words;
			if (m_ChallengeTargetWord == null)
			{
				MJLog.LogError("[守护玩法] 玩法未正确配置挑战UI word key,给定的Key找不到对应word,key:{0}！", initData.challengeTargetWordKey, ELogModule.Playable);
			}
		}
		m_Data = initData;
		initialized = true;
	}

	public bool Start()
	{
		if (!initialized)
		{
			MJLog.LogError("[守护玩法] 玩法未初始化，开始失败！", ELogModule.Playable);
			return false;
		}
		StartInternal();
		return true;
	}

	protected void OnGuardTargetInstanceCreated(EntityHandle guardTargetEntity)
	{
		m_GuardTargetComp.UpdateGuardTime(m_NowTime);
		ShowChallengeTargetUI();
		m_MonsterWaveComp.SetTargetEntityToAll(guardTargetEntity);
	}

	private void OnGuardTargetDying()
	{
		OnGuardFail();
	}

	protected void CheckGuardTargetStatus()
	{
		if (initialized && isGuardPlaying && !m_IsFading && m_GuardTargetComp?.monsterEntity != null)
		{
			AliveProperty aliveProperty = m_GuardTargetComp.monsterEntity.data.aliveProperty;
			m_HpRatio = aliveProperty.hpPercent;
			UpdateChallengeTargetHp(Mathf.FloorToInt(aliveProperty.hp));
		}
	}

	private void OnEnemyGroupCreated(EnemyGroupInstanceComponent enemyGroupInstanceComponent)
	{
		if (enemyGroupInstanceComponent != null && m_GuardTargetComp?.monsterEntity != null)
		{
			int entityId = m_GuardTargetComp.monsterEntity.data.entityId;
			m_MonsterWaveComp.SetTargetEntityToMonster(enemyGroupInstanceComponent.enemyGroup, entityId);
		}
	}

	private void OnAllWaveEnemyDying()
	{
		OnGuardSuccess();
	}

	protected void StartInternal()
	{
		if (initialized && !isGuardPlaying)
		{
			isSuccess = false;
			successScore = 0;
			isGuardPlaying = true;
			InitAndStartGuardTimer();
			m_GuardTargetComp.StartGuardTarget();
			m_MonsterWaveComp.StartSpawning();
			ShowChallengeUI();
			AddRangeCheck();
			DriveManager.AddDrive(EExternalDrive.HeroAllDead, OnHeroAllDead);
			m_OnStartEvent?.Invoke(this);
		}
	}

	private void AddRangeCheck()
	{
		m_rangeID = m_PlayableUnit.GetComponent<PlayableRangeCheckComponent>()?.AddRangeCheck(-1, m_Data.leaveBattleRange, triggerOnInit: true, checkTransfer: false, OnRangeChanged) ?? 0;
	}

	private void OnRangeChanged(bool isIn, int _)
	{
		if (!isIn)
		{
			OnGuardFail();
		}
	}

	protected void ResetAll()
	{
		ResetGuardData();
		ResetInitData();
		m_OnStartEvent = null;
		m_OnStopEvent = null;
	}

	protected void ResetInitData()
	{
		initialized = false;
		m_Data = default;
		m_PlayableUnit.RemoveComponent<PlayableGuardTargetComponent>();
		m_GuardTargetComp = null;
		m_PlayableUnit.RemoveComponent<PlayableMonsterWaveComponent>();
		m_MonsterWaveComp = null;
		m_ChallengeTargetWord = null;
		initialized = false;
		isSuccess = false;
	}

	protected void ResetGuardData()
	{
		if (initialized && isGuardPlaying)
		{
			m_MonsterWaveComp?.ResetGuardData();
			m_ChallengeUpdateData?.Reset();
			m_NowTime = 0f;
			isGuardPlaying = false;
			m_IsFading = false;
			m_RemainFadeTime = 0f;
			m_ClearEnemyGroup = false;
			DriveManager.RemoveDrive(EExternalDrive.HeroAllDead, OnHeroAllDead);
		}
	}

	protected void OnHeroAllDead(BaseDriveArgs args)
	{
		if (isGuardPlaying)
		{
			OnGuardFail();
		}
	}

	protected void OnGuardFail()
	{
		m_Data.onBeforeFail?.Invoke(this);
		SetChallengeTargetResult(success: false);
		m_ClearEnemyGroup = true;
		m_Data.onFail?.Invoke(this);
		OnGuardFinished();
	}

	protected void OnGuardSuccess()
	{
		isSuccess = true;
		successScore = 0;
		m_PlayableUnit?.SetFinishResultData((uint)successScore);
		SetChallengeTargetResult(success: true);
		m_Data.onSuccess?.Invoke(this);
		OnGuardFinished();
	}

	protected void OnGuardFinished()
	{
		if (initialized && isGuardPlaying)
		{
			CloseChallengeUI();
			m_GuardTargetComp.StopGuardTarget();
			StartFade();
			m_PlayableUnit.GetComponent<PlayableRangeCheckComponent>()?.RemoveRangeCheck(m_rangeID);
			m_rangeID = 0;
		}
	}

	protected void StartFade()
	{
		if (m_ClearEnemyGroup)
		{
			m_IsFading = true;
			m_RemainFadeTime = 2f;
			m_MonsterWaveComp?.StartFadeEnemy();
		}
		else
		{
			m_RemainFadeTime = 0f;
			OnFadeEnd();
		}
	}

	protected void OnFadeEnd()
	{
		m_IsFading = false;
		ResetGuardData();
		m_Data.onEnd?.Invoke(this);
		m_OnStopEvent?.Invoke(this, isSuccess);
	}

	protected void InitAndStartGuardTimer()
	{
		m_NowTime = 0f;
	}

	protected void UpdateTimer(float deltaTime)
	{
		if (!initialized || !isGuardPlaying)
		{
			return;
		}
		m_NowTime += deltaTime;
		if (m_IsFading)
		{
			m_RemainFadeTime -= deltaTime;
			if (m_RemainFadeTime <= 0f)
			{
				OnFadeEnd();
			}
		}
		else
		{
			m_GuardTargetComp.UpdateGuardTime(m_NowTime);
			m_MonsterWaveComp.UpdateSpawning(deltaTime);
		}
	}

	protected void ShowChallengeUI()
	{
		m_ChallengeHandle = AzurWorld.ChallengeMgr.ShowChallengeTarget(new ChallengeMutexKey(EChallengeMutexKey.Playable, m_PlayableUnit.id));
		m_ChallengeHandle.ClearTargets();
	}

	protected void CloseChallengeUI()
	{
		m_ChallengeHandle.ClearTargets();
		m_ChallengeHandle.CloseChallengeTarget();
	}

	protected void ShowChallengeTargetUI()
	{
		if (m_ChallengeTargetWord != null && m_GuardTargetComp?.monsterEntity != null)
		{
			AliveProperty aliveProperty = m_GuardTargetComp.monsterEntity.data.aliveProperty;
			ChallengeItemHpInitData data = new ChallengeItemHpInitData
			{
				showMode = ChallengeItemHp.EHpShowMode.ContentFormat,
				Content = m_ChallengeTargetWord.value,
				itemType = EChallengeTargetItemType.TargetHp,
				maxHp = Mathf.FloorToInt(aliveProperty.maxHp),
				startHp = Mathf.FloorToInt(aliveProperty.hp)
			};
			if (m_ChallengeUpdateData == null)
			{
				m_ChallengeUpdateData = new ChallengeItemHpUpdateData();
			}
			m_ChallengeUpdateData.Reset();
			m_ChallengeUpdateData.Id = EnsureChallengeHandle().AddItem(data);
		}
	}

	protected void UpdateChallengeTargetHp(int newHp)
	{
		if (m_ChallengeUpdateData != null && m_ChallengeUpdateData.Id != 0)
		{
			m_ChallengeUpdateData.curHp = newHp;
			m_ChallengeHandle.UpdateItemData(m_ChallengeUpdateData);
		}
	}

	protected void SetChallengeTargetResult(bool success)
	{
		if (m_ChallengeUpdateData != null && m_ChallengeUpdateData.Id != 0)
		{
			if (success)
			{
				m_ChallengeUpdateData.sucFlag = true;
			}
			else
			{
				m_ChallengeUpdateData.failFlag = true;
			}
			m_ChallengeHandle.UpdateItemData(m_ChallengeUpdateData);
		}
	}
}
