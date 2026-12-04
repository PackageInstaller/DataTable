#define LOG_PUBLISH
#define LOG_WARNING
using System;
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay.MessageService;
using Entitas;
using cfg;
using cfg.common;

namespace CustomGamePlay;

public class PassiveSkillBase : IPassiveSkill, IResetable
{
	private int mCfgEventType;

	public float Duration;

	public float DynDuration;

	public float TickTimeHandle;

	public EPassiveLifeType PassiveLifeType;

	public int Priority;

	public int SkillID;

	protected int RemoveStackType;

	protected int Stack;

	protected int ticked;

	protected long SkillVFXIndex;

	protected List<int> SkillActionAddPassiveSkillID;

	protected List<int> SkillActionAddBuffID;

	private bool TickNotImmediately;

	private bool IsClientTickIndependent;

	private bool IsDisabledTriggerNotify;

	private World _OwnerWorld;

	protected uint mEntityBelongTo;

	protected uint mEntityFrom;

	protected int mEntityFromTeamId;

	private bool m_IsActive;

	private bool m_IsPause;

	private bool m_IsAllocated;

	private SkillCfg mCfg;

	private PassiveSkillComponent OwnerComp;

	private PassiveSkillInfoComponent PassiveSkillInfoComp;

	public OnPassiveEventCallBack mListenerCallback;

	public OnPassiveEventRemoveCallBack mListenerRemoveCallback;

	public OnPassiveAntiCheatCallBack mOnPassiveAntiCheatCallBack;

	private float m_lastTime;

	public bool m_IsNeedRemoveAfterAdd;

	public bool m_isFinishAdd;

	public BDSource BDSource;

	public bool IsValidAfterRebuild;

	private List<(int, SkillActionContextBase)> actionContextBaseList;

	public float TickTime;

	public float CDTime;

	public float EventRate;

	private PassiveSkill SkillConfig;

	private bool isTriggrDebugOneFrame;

	private uint isTriggrDebugAtFrame;

	private uint lastTriggerFrame;

	public RankFactor RankFactor { get; private set; }

	public bool IsRunning
	{
		get
		{
			if (m_IsActive && !m_IsPause)
			{
				return m_IsAllocated;
			}
			return false;
		}
	}

	public bool IsAllocated => m_IsAllocated;

	public float3 SkillEffectBias => GetConfigValue((PassiveSkill config) => 0.001f * ((config.SkillEffectBias.Count == 3) ? new float3(config.SkillEffectBias[0], config.SkillEffectBias[1], config.SkillEffectBias[2]) : float3.zero));

	public float3 TriggerSkillEffectBias => GetConfigValue((PassiveSkill config) => 0.001f * ((config.TriggerSkillEffectBias.Count == 3) ? new float3(config.TriggerSkillEffectBias[0], config.TriggerSkillEffectBias[1], config.TriggerSkillEffectBias[2]) : float3.zero));

	public SkillCfg LoadCfg(World world, int skillID, int RankFactorThousand)
	{
		_OwnerWorld = world;
		m_IsAllocated = true;
		Tables tables = _OwnerWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables();
		SkillConfig = tables.TbPassiveSkill.Get(skillID);
		if (SkillConfig == null)
		{
			Log.Error("[PassiveSkill]SkillID:" + skillID + " is null,Please Check!");
			return default;
		}
		if (!GameConfigManager.TrySetCachedSkillConfig(world, SkillConfig, out mCfg))
		{
			Log.Error("[PassiveSkill] TryAddSkillCfg failed:" + skillID + " is null,Please Check!");
			return default;
		}
		TickTime = (float)SkillConfig.TickTime * 0.001f;
		EventRate = (float)SkillConfig.EventRate * 0.001f;
		Duration = (float)SkillConfig.LifeTime * 0.001f;
		CDTime = (float)SkillConfig.CdTime * 0.001f;
		mCfgEventType = SkillConfig.EventType;
		PassiveLifeType = (EPassiveLifeType)SkillConfig.SkillType;
		Priority = SkillConfig.Priority;
		RemoveStackType = SkillConfig.RemoveStackType;
		DynDuration = Duration;
		Stack = 0;
		ticked = 0;
		TickTimeHandle = 0f;
		SkillID = skillID;
		if (RankFactorThousand == 0)
		{
			Log.Error($"[PassiveSkillBase][exception] loadCfg RankFactorThousand == 0, skillId:{skillID}");
		}
		RankFactor = new RankFactor(RankFactorThousand);
		if (mCfgEventType == 9)
		{
			TickNotImmediately = SkillConfig.EventParamC.GetByIndex(0) > 0;
			IsClientTickIndependent = SkillConfig.ClientTickIndependent > 0;
			IsDisabledTriggerNotify = SkillConfig.EventParamD.GetByIndex(0) > 0;
		}
		else
		{
			TickNotImmediately = false;
			IsClientTickIndependent = false;
			IsDisabledTriggerNotify = false;
		}
		LoadSkillActionContextBase(tables);
		return mCfg;
	}

	private void LoadSkillActionContextBase(Tables tables)
	{
		actionContextBaseList = CollectionPool<List<(int, SkillActionContextBase)>, (int, SkillActionContextBase)>.Get();
		for (int i = 0; i < SkillConfig.SkillActionList.Count; i++)
		{
			int num = SkillConfig.SkillActionList[i];
			bool flag = false;
			foreach (var actionContextBase in actionContextBaseList)
			{
				if (actionContextBase.Item1 == num)
				{
					flag = true;
					break;
				}
			}
			if (!flag && tables.TbSkillActionConfig.DataMap.TryGetValue(num, out var value))
			{
				SkillActionContextBase skillActionContextBase = PassiveSkillUtils.AllocSkillActionContextBase(_OwnerWorld, value);
				if (skillActionContextBase != null)
				{
					actionContextBaseList.Add((num, skillActionContextBase));
				}
			}
		}
		for (int j = 0; j < SkillConfig.RemoveSkillActionList.Count; j++)
		{
			int num2 = SkillConfig.RemoveSkillActionList[j];
			bool flag2 = false;
			foreach (var actionContextBase2 in actionContextBaseList)
			{
				if (actionContextBase2.Item1 == num2)
				{
					flag2 = true;
					break;
				}
			}
			if (!flag2 && tables.TbSkillActionConfig.DataMap.TryGetValue(num2, out var value2))
			{
				PassiveSkillUtils.AllocSkillActionContextBase(_OwnerWorld, value2);
				SkillActionContextBase skillActionContextBase2 = PassiveSkillUtils.AllocSkillActionContextBase(_OwnerWorld, value2);
				if (skillActionContextBase2 != null)
				{
					actionContextBaseList.Add((num2, skillActionContextBase2));
				}
			}
		}
	}

	private SkillActionContextBase GetSkillActionContextBase(int actionId)
	{
		foreach (var (num, result) in actionContextBaseList)
		{
			if (actionId == num)
			{
				return result;
			}
		}
		return null;
	}

	public PassiveSkill GetCfg()
	{
		return SkillConfig;
	}

	public SkillCfg GetSkillCfg()
	{
		return mCfg;
	}

	public float GetPassiveSkillDuration()
	{
		return Duration;
	}

	public float GetPassiveSkillElapsedTime()
	{
		return math.max(DynDuration - Duration, 0f);
	}

	public float GetPassiveSkillMaxDuration()
	{
		return DynDuration;
	}

	public float GetPassiveSkillExpectedTotalDuration()
	{
		return DynDuration * (float)Stack;
	}

	public int GetPassiveSkillStack()
	{
		return Stack;
	}

	private float3 GetConfigValue(Func<PassiveSkill, float3> selector)
	{
		if (SkillConfig == null)
		{
			return default;
		}
		return selector(SkillConfig);
	}

	public void Init(uint unitIDFrom, uint unitIDAttach, uint currentFrame, BDSource BDSource, bool isServerPawnSetup)
	{
		mEntityBelongTo = unitIDAttach;
		mEntityFrom = unitIDFrom;
		mEntityFromTeamId = (int)TeamUtils.GetTeamGroupId(_OwnerWorld, mEntityFrom);
		this.BDSource = BDSource;
		m_isFinishAdd = false;
		m_IsAllocated = true;
		OnActive(1u);
		m_IsPause = false;
		TickTime *= 1f + GamePlayStaticUtils.GetFinalPropertyValue(_OwnerWorld, mEntityBelongTo, EPropertyEnum.PassiveSkillTickTimeRate, mCfg.PassiveGamePlayTagContainer);
		EventRate = GamePlayStaticUtils.ApplyPropertyModifier(_OwnerWorld, EPropertyEnum.PassiveSkillEventRate, EventRate, mEntityBelongTo, mCfg.PassiveGamePlayTagContainer);
		Duration = GamePlayStaticUtils.ApplyPropertyModifier(_OwnerWorld, EPropertyEnum.CauseBDLifeTimeCoe, Duration, mEntityFrom, mCfg.PassiveGamePlayTagContainer);
		Duration = GamePlayStaticUtils.ApplyPropertyModifier(_OwnerWorld, EPropertyEnum.CarrierBDLifeTimeCoe, Duration, mEntityBelongTo, mCfg.PassiveGamePlayTagContainer);
		DynDuration = Duration;
		OwnerComp = _OwnerWorld.GetEntity(mEntityBelongTo).GetComponent<PassiveSkillComponent, Game>();
		PassiveSkillInfoComp = _OwnerWorld.GetSingletonComponent<PassiveSkillInfoComponent>();
		if (_OwnerWorld.IsRunningDedicatedServer() || _OwnerWorld.IsStandalone)
		{
			foreach (int item in SkillConfig.EntityGamPlayTag)
			{
				GamePlayStaticUtils.AddGamePlayTag(_OwnerWorld, mEntityBelongTo, item);
			}
		}
		SpawnSkillEffect();
		RegisterEvents(isServerPawnSetup);
	}

	public void AddSoundEffect(World world, uint EntityID, string SoundEffect)
	{
		if (!string.IsNullOrEmpty(SoundEffect))
		{
			AudioUtil.PostEvent(world, EntityID, SoundEffect);
		}
	}

	public void OnRoleEnterStage()
	{
	}

	public void OnRoleExitStage()
	{
	}

	public uint GetCarrierId()
	{
		return mEntityBelongTo;
	}

	public uint GetCasterId()
	{
		return mEntityFrom;
	}

	public int GetCasterTeamId()
	{
		return mEntityFromTeamId;
	}

	public bool GetIsActive()
	{
		return m_IsActive;
	}

	public void OnOwnerDead()
	{
		if (SkillConfig.BlockWhenOwnerDead == 1)
		{
			SetPause(state: true);
			if (_OwnerWorld.IsRunningClient())
			{
				VFXUtils.GetVFX(_OwnerWorld, SkillVFXIndex)?.StopVFX();
			}
		}
	}

	public void OnOwnerRespawn()
	{
		if (SkillConfig.BlockWhenOwnerDead == 1)
		{
			SetPause(state: false);
			if (_OwnerWorld.IsRunningClient())
			{
				VFXUtils.GetVFX(_OwnerWorld, SkillVFXIndex)?.ReplayVFX();
			}
		}
	}

	public void SetActiveState(bool state)
	{
		m_IsActive = state;
	}

	private void SetPause(bool state)
	{
		m_IsPause = state;
	}

	public int GetLegalAddStackNum(int addNum)
	{
		return math.clamp(Stack + addNum, 1, SkillConfig.MaxLevel) - Stack;
	}

	public void AddStack(int addNum, uint unitIDFrom)
	{
		int stack = Stack;
		Stack += addNum;
		Stack = math.clamp(Stack, 1, SkillConfig.MaxLevel);
		_ = Stack;
		mEntityFrom = unitIDFrom;
		if (SkillConfig.AddStackRefreshType == 0)
		{
			Duration = DynDuration;
			OnStackRefresh();
		}
		else if (SkillConfig.AddStackRefreshType == 1 && Stack == SkillConfig.MaxLevel)
		{
			Duration = DynDuration;
			OnStackRefresh();
		}
	}

	public void OverrideRankFactor(int RankFactorThousand)
	{
		RankFactor = new RankFactor(RankFactorThousand);
	}

	public void InitStack(int initNum)
	{
		Stack = initNum;
		Stack = math.clamp(Stack, 1, SkillConfig.MaxLevel);
	}

	public void AddBindingBuffId(int buffId)
	{
		if (SkillActionAddBuffID == null)
		{
			SkillActionAddBuffID = CollectionPool<List<int>, int>.Get();
			SkillActionAddBuffID.Clear();
		}
		if (!SkillActionAddBuffID.Contains(buffId))
		{
			SkillActionAddBuffID.Add(buffId);
		}
	}

	public void AddBindingPassiveId(int passiveId)
	{
		if (passiveId == SkillID)
		{
			Log.Error($"[PassiveSkill][exception] PassiveId:{passiveId}] repeat add self!!! checkConfig!!!");
			return;
		}
		if (SkillActionAddPassiveSkillID == null)
		{
			SkillActionAddPassiveSkillID = CollectionPool<List<int>, int>.Get();
			SkillActionAddPassiveSkillID.Clear();
		}
		if (!SkillActionAddPassiveSkillID.Contains(passiveId))
		{
			SkillActionAddPassiveSkillID.Add(passiveId);
		}
	}

	private void OnStackRefresh()
	{
		if (SkillConfig.StackRefrshActiveType == 1 && (mCfgEventType == 0 || mCfgEventType == 9) && (mCfgEventType != 9 || !TickNotImmediately))
		{
			TryTrigger(_OwnerWorld, new PassiveTriggerParams
			{
				senderId = mEntityFrom
			});
		}
	}

	public void ChangeRemoveStackType(int type)
	{
		RemoveStackType = type;
	}

	public int GetRemoveStackType()
	{
		return RemoveStackType;
	}

	public void RefreshLifeTime()
	{
		Duration = DynDuration;
	}

	public void ChangeTickTime(float tickTimeRate)
	{
		TickTime *= 1f + tickTimeRate;
	}

	public void ChangeTriggerRate(float changeNum, int changeType)
	{
		switch (changeType)
		{
		case 0:
			EventRate += changeNum;
			break;
		case 1:
			EventRate *= changeNum;
			break;
		case 2:
			EventRate = changeNum;
			break;
		}
	}

	public void ForceEnterCD(float oneTimeCDTime)
	{
		if (oneTimeCDTime > 0f)
		{
			CDTime = oneTimeCDTime;
		}
		else
		{
			CDTime = (float)SkillConfig.CdTime * 0.001f;
		}
		m_lastTime = _OwnerWorld.CommandFrameTime;
	}

	public float GetRemainCD()
	{
		if (CDTime == 0f)
		{
			return 0f;
		}
		float commandFrameTime = _OwnerWorld.CommandFrameTime;
		float num = CDTime - commandFrameTime + m_lastTime;
		if (num <= 0f)
		{
			return 0f;
		}
		return num;
	}

	public void RemoveStack(int removeNum, bool bIsRefreshDuration = true)
	{
		if (Stack != 1)
		{
			if (removeNum >= Stack)
			{
				removeNum = Stack - 1;
			}
			Stack -= removeNum;
			if (bIsRefreshDuration)
			{
				Duration = DynDuration;
			}
		}
	}

	public int GetStack()
	{
		return Stack;
	}

	public virtual void OnTick(World world, uint currentFrame)
	{
		if (IsRunning && mCfgEventType == 9)
		{
			TryTrigger(world, new PassiveTriggerParams
			{
				senderId = mEntityFrom
			});
		}
	}

	public virtual bool CheckRate()
	{
		if (SkillConfig.ConditionalAType == 8)
		{
			List<int> conditionalAParamA = SkillConfig.ConditionalAParamA;
			if (conditionalAParamA.Count < 1)
			{
				Log.Error("[PassiveSkill]技能：" + SkillConfig.Id + " 条件检查-异常抗性检查参数配置错误，请检查");
			}
			EPropertyEnum propertyEnum = (EPropertyEnum)conditionalAParamA[0];
			float eventRate = EventRate;
			float num = GamePlayStaticUtils.GetFinalPropertyValue(_OwnerWorld, GetCarrierId(), propertyEnum) / 1000f;
			eventRate *= 1f - num;
			return RandomUtil.worldRandomFloat(0f, 1f) < eventRate;
		}
		return RandomUtil.worldRandomFloat(0f, 1f) < EventRate;
	}

	private bool CheckCondition(uint selfID, uint senderID, PassiveCommandArgs? args = null)
	{
		if (SkillConfig.ConditionGroupId != 0)
		{
			ConditionCheckContext context = new ConditionCheckContext
			{
				SelfId = selfID,
				OpponentId = senderID,
				CasterId = mEntityFrom,
				HintId = SkillID,
				Source = EConditionCheckSource.SkillPassive
			};
			return ConditionUtil.CheckCondition(_OwnerWorld, SkillConfig.ConditionGroupId, context);
		}
		return CheckConditionCombine(selfID, senderID, args);
	}

	private bool CheckConditionCombine(uint selfID, uint senderID, PassiveCommandArgs? args = null)
	{
		int conditionalItem = SkillConfig.ConditionalItem;
		bool flag = CheckConditionDetail(0, selfID, senderID);
		if ((conditionalItem == 0) & flag)
		{
			return true;
		}
		if (conditionalItem == 1 && !flag)
		{
			return false;
		}
		bool flag2 = CheckConditionDetail(1, selfID, senderID);
		if (conditionalItem == 0)
		{
			return flag | flag2;
		}
		return flag & flag2;
	}

	public bool CheckConditionDetail(int useParam, uint selfID, uint senderID)
	{
		ConditionCheckContext context = new ConditionCheckContext
		{
			SelfId = selfID,
			OpponentId = senderID,
			CasterId = mEntityFrom,
			HintId = SkillID,
			Source = EConditionCheckSource.SkillPassive
		};
		switch (useParam)
		{
		case 0:
		{
			if (SkillConfig.ConditionalAType == 0)
			{
				return true;
			}
			if (!_OwnerWorld.GetSingletonComponent<ConditionPrototypeComponent>().PassiveSkillConditionCheckPrototypeDict_A.TryGetValue(SkillID, out IConditionCheckBase value2))
			{
				return false;
			}
			return value2.CheckCondition(_OwnerWorld, context, 0);
		}
		case 1:
		{
			if (SkillConfig.ConditionalBType == 0)
			{
				return false;
			}
			if (!_OwnerWorld.GetSingletonComponent<ConditionPrototypeComponent>().PassiveSkillConditionCheckPrototypeDict_B.TryGetValue(SkillID, out IConditionCheckBase value))
			{
				return false;
			}
			return value.CheckCondition(_OwnerWorld, context, 0);
		}
		default:
			return false;
		}
	}

	public virtual bool CheckCD()
	{
		if (_OwnerWorld.CommandFrameTime - m_lastTime < CDTime)
		{
			return false;
		}
		return true;
	}

	public bool CheckBlockIDList(uint selfID, uint senderID, PassiveCommandArgs? args = null)
	{
		for (int i = 0; i < SkillConfig.BlockIDList.Count; i++)
		{
			if (OwnerComp.PassiveSkillComp.AllSkillDic.ContainsKey(SkillConfig.BlockIDList[i]))
			{
				return false;
			}
		}
		return true;
	}

	public void OnActive(uint currentFrame)
	{
		m_IsActive = true;
	}

	public void OnRemove(uint currentFrame)
	{
		m_IsActive = false;
		FSkillActionExecuteParam executeParam = new FSkillActionExecuteParam
		{
			SkillActionExecuteWay = ESkillActionExecuteWay.PassiveSkill,
			BDSource = BDSource,
			PassiveSkillBase = this,
			PassiveTriggerTiming = EPassiveSkillActionTriggerTiming.SkillRemove,
			ExecuteFrame = _OwnerWorld.CommandFrame,
			RankFactor = RankFactor
		};
		TbSkillActionConfig tbSkillActionConfig = _OwnerWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbSkillActionConfig;
		for (int i = 0; i < SkillConfig.RemoveSkillActionList.Count; i++)
		{
			if (SkillConfig != null)
			{
				int num = SkillConfig.RemoveSkillActionList[i];
				executeParam.ActionContextBase = GetSkillActionContextBase(num);
				if (tbSkillActionConfig.DataMap.TryGetValue(num, out var value))
				{
					PassiveSkillUtils.ExcuteSkillAction(_OwnerWorld, mEntityBelongTo, mEntityFrom, mEntityFrom, value, executeParam);
				}
			}
		}
		_OwnerWorld.GetService<IMessageSystem>("MessageService").DoBroadCast(9008u, mEntityBelongTo, new PassiveSkillRemoveMsgArgs
		{
			PassiveSkillBase = this
		});
		UnRegisterEvents();
		if (_OwnerWorld.IsRunningDedicatedServer() || _OwnerWorld.IsStandalone)
		{
			HandleRemoveBuffOrSkill();
		}
		if (_OwnerWorld.IsRunningDedicatedServer() || _OwnerWorld.IsStandalone)
		{
			foreach (int item in SkillConfig.EntityGamPlayTag)
			{
				GamePlayStaticUtils.RemoveGamePlayTag(_OwnerWorld, mEntityBelongTo, item);
			}
		}
		if (_OwnerWorld.IsRunningClient() && CheckSountPlay(mEntityBelongTo, mEntityFrom))
		{
			AddSoundEffect(_OwnerWorld, mEntityBelongTo, SkillConfig.SoundEffectFadeout);
		}
	}

	private bool CheckSountPlay(uint mEntityBelongTo, uint mEntityFrom)
	{
		int soundEffectTarget = SkillConfig.SoundEffectTarget;
		uint cameraOwnerEntityID = CameraUtil.GetCameraOwnerEntityID(_OwnerWorld);
		if (cameraOwnerEntityID == 0)
		{
			return soundEffectTarget == 0;
		}
		uint num = cameraOwnerEntityID;
		switch (soundEffectTarget)
		{
		case 0:
			return true;
		case 1:
		case 2:
			return num == mEntityBelongTo;
		case 3:
			return num == mEntityFrom;
		default:
			return true;
		}
	}

	public void Reset()
	{
		mCfgEventType = 0;
		Duration = 0f;
		DynDuration = 0f;
		TickTimeHandle = 0f;
		PassiveLifeType = EPassiveLifeType.Always;
		Priority = 0;
		SkillID = 0;
		RemoveStackType = 0;
		Stack = 0;
		ticked = 0;
		SkillVFXIndex = 0L;
		m_IsNeedRemoveAfterAdd = false;
		m_isFinishAdd = false;
		BDSource = default;
		TickNotImmediately = false;
		IsClientTickIndependent = false;
		m_IsAllocated = false;
		IsDisabledTriggerNotify = false;
		if (SkillActionAddPassiveSkillID != null)
		{
			SkillActionAddPassiveSkillID.Clear();
			CollectionPool<List<int>, int>.Release(SkillActionAddPassiveSkillID);
			SkillActionAddPassiveSkillID = null;
		}
		if (SkillActionAddBuffID != null)
		{
			SkillActionAddBuffID.Clear();
			CollectionPool<List<int>, int>.Release(SkillActionAddBuffID);
			SkillActionAddBuffID = null;
		}
		foreach (var actionContextBase in actionContextBaseList)
		{
			SkillActionContextBase obj = actionContextBase.Item2;
			CommonObjectPool.Instance().RecycleToPool(ref obj);
		}
		actionContextBaseList.Clear();
		CollectionPool<List<(int, SkillActionContextBase)>, (int, SkillActionContextBase)>.Release(actionContextBaseList);
		actionContextBaseList = null;
		mEntityBelongTo = 0u;
		mEntityFrom = 0u;
		mEntityFromTeamId = 0;
		_OwnerWorld = null;
		m_IsActive = false;
		m_IsPause = false;
		mCfg = default;
		OwnerComp = null;
		PassiveSkillInfoComp = null;
		mListenerCallback = null;
		mListenerRemoveCallback = null;
		mOnPassiveAntiCheatCallBack = null;
		m_lastTime = 0f;
		TickTime = 0f;
		CDTime = 0f;
		EventRate = 0f;
		SkillConfig = null;
		IsValidAfterRebuild = false;
	}

	public void OnFinished(uint currentFrame)
	{
	}

	public void OnRefresh(uint currentFrame)
	{
	}

	public bool bIsActive()
	{
		return m_IsActive;
	}

	private void RegisterEvents(bool isServerPawnSetup)
	{
		if (!_OwnerWorld.IsRunningDedicatedServer() && !_OwnerWorld.IsStandalone)
		{
			return;
		}
		switch ((CommandID)mCfgEventType)
		{
		case CommandID.ENone:
			TryTrigger(_OwnerWorld, new PassiveTriggerParams
			{
				senderId = mEntityFrom,
				isServerPawnSetup = isServerPawnSetup
			});
			break;
		case CommandID.ETickType:
			if (!TickNotImmediately)
			{
				TryTrigger(_OwnerWorld, new PassiveTriggerParams
				{
					senderId = mEntityFrom,
					isServerPawnSetup = isServerPawnSetup
				});
			}
			break;
		default:
			RegisterPassiveOperationID((CommandID)mCfgEventType);
			break;
		}
		CommandID removeEventType = (CommandID)SkillConfig.RemoveEventType;
		if (removeEventType != CommandID.ENone && removeEventType != CommandID.ETickType)
		{
			RegisterRemoveEventOperationID((CommandID)SkillConfig.RemoveEventType);
		}
	}

	private void UnRegisterEvents()
	{
		if (_OwnerWorld.IsRunningDedicatedServer() || _OwnerWorld.IsStandalone)
		{
			if (mCfgEventType != 0)
			{
				UnRegisterPassiveOperationID((CommandID)mCfgEventType);
			}
			CommandID removeEventType = (CommandID)SkillConfig.RemoveEventType;
			if (removeEventType != CommandID.ENone && removeEventType != CommandID.ETickType)
			{
				UnRegisterRemoveEventOperationID((CommandID)SkillConfig.RemoveEventType);
			}
		}
	}

	private void HandleRemoveBuffOrSkill()
	{
		if (SkillConfig.IsRemoveBindingBuff != 0)
		{
			List<int> skillActionAddBuffID = SkillActionAddBuffID;
			if (skillActionAddBuffID != null && skillActionAddBuffID.Count > 0)
			{
				for (int i = 0; i < SkillActionAddBuffID.Count; i++)
				{
					int buffID = SkillActionAddBuffID[i];
					BuffUtils.RemoveBuffFromEntity(_OwnerWorld, buffID, _OwnerWorld.GetEntity(mEntityBelongTo));
				}
				SkillActionAddBuffID.Clear();
			}
		}
		if (SkillConfig.IsRemoveBindingSkill != 0 && SkillActionAddPassiveSkillID != null)
		{
			for (int j = 0; j < SkillActionAddPassiveSkillID.Count; j++)
			{
				int skillID = SkillActionAddPassiveSkillID[j];
				PassiveSkillUtils.RemovePassiveSKill(_OwnerWorld, mEntityBelongTo, mEntityFrom, skillID);
			}
			SkillActionAddPassiveSkillID.Clear();
		}
	}

	private void RegisterPassiveOperationID(CommandID cfgCommandID)
	{
		PassiveCommandIDComponent component = _OwnerWorld.GetEntity(mEntityBelongTo).GetComponent<PassiveCommandIDComponent, Game>();
		if (component != null)
		{
			mListenerCallback = GetPassiveEventCallBack(cfgCommandID);
			component.RegisterCommandHandle(cfgCommandID, Priority, OnTriggerListenerCallback);
		}
	}

	private void RegisterRemoveEventOperationID(CommandID cfgCommandID)
	{
		PassiveCommandIDComponent component = _OwnerWorld.GetEntity(mEntityBelongTo).GetComponent<PassiveCommandIDComponent, Game>();
		if (component != null)
		{
			mListenerRemoveCallback = GetPassiveRemoveEventCallBack(cfgCommandID);
			component.RegisterCommandHandle(cfgCommandID, Priority, OnTriggerRemoveCallback);
		}
		else
		{
			Log.Warning($"RegisterPassiveOperationID {cfgCommandID} but Fail");
		}
	}

	private OnPassiveEventCallBack GetPassiveEventCallBack(CommandID operationID)
	{
		Dictionary<CommandID, PassiveEventListenerBase> listenerKV = PassiveSkillInfoComp.ListenerKV;
		if (listenerKV == null)
		{
			Log.Warning("GetPassiveEventCB NULL Dic");
			return null;
		}
		listenerKV.TryGetValue(operationID, out var value);
		if (value != null)
		{
			return value?.OnPassiveEventCallBack;
		}
		return null;
	}

	private OnPassiveEventRemoveCallBack GetPassiveRemoveEventCallBack(CommandID operationID)
	{
		Dictionary<CommandID, PassiveEventListenerBase> listenerKV = PassiveSkillInfoComp.ListenerKV;
		if (listenerKV == null)
		{
			Log.Warning("GetPassiveEventCB NULL Dic");
			return null;
		}
		listenerKV.TryGetValue(operationID, out var value);
		if (value != null)
		{
			return value?.OnPassiveEventRemoveCallBack;
		}
		return null;
	}

	private void OnTriggerListenerCallback(CommandID commandId, uint actorSelf, uint actorSend, PassiveCommandArgs? args)
	{
		if (mListenerCallback != null)
		{
			mListenerCallback(commandId, this, actorSelf, actorSend, args);
		}
	}

	private void OnTriggerRemoveCallback(CommandID commandId, uint actorSelf, uint actorSend, PassiveCommandArgs? args)
	{
		if (mListenerRemoveCallback != null)
		{
			mListenerRemoveCallback(commandId, this, actorSelf, actorSend, args);
		}
	}

	private void UnRegisterPassiveOperationID(CommandID cfgCommandID)
	{
		PassiveCommandIDComponent component = _OwnerWorld.GetEntity(mEntityBelongTo).GetComponent<PassiveCommandIDComponent, Game>();
		if (component != null)
		{
			mListenerCallback = null;
			component.UnRegisterCommandHandle(cfgCommandID, OnTriggerListenerCallback);
		}
		else
		{
			Log.Warning($"UnRegisterPassiveOperationID {cfgCommandID} but Fail");
		}
	}

	private void UnRegisterRemoveEventOperationID(CommandID cfgCommandID)
	{
		PassiveCommandIDComponent component = _OwnerWorld.GetEntity(mEntityBelongTo).GetComponent<PassiveCommandIDComponent, Game>();
		if (component != null)
		{
			mListenerCallback = null;
			component.UnRegisterCommandHandle(cfgCommandID, OnTriggerRemoveCallback);
		}
		else
		{
			Log.Warning($"UnRegisterPassiveOperationID {cfgCommandID} but Fail");
		}
	}

	public void TryTrigger(World world, PassiveTriggerParams triggerParams)
	{
		uint senderId = triggerParams.senderId;
		PassiveCommandArgs args = triggerParams.args;
		if ((!_OwnerWorld.IsRunningDedicatedServer() && !_OwnerWorld.IsStandalone && (mCfgEventType != 9 || !IsClientTickIndependent)) || !IsRunning || !CheckBlockIDList(mEntityBelongTo, senderId, args) || !CheckCondition(mEntityBelongTo, senderId, args) || !CheckRate() || !CheckCD())
		{
			return;
		}
		AddTriggerTimes();
		if (LastCheckCondition())
		{
			if (_OwnerWorld.IsRunningDedicatedServer())
			{
				PassiveDataAnalysisImpl();
			}
			OnTrigger(world, triggerParams);
		}
	}

	private void PassiveDataAnalysisImpl()
	{
		if (PassiveSkillUtils.PassiveDataAnalysis == null)
		{
			PassiveSkillUtils.PassiveDataAnalysis = new PassiveDataAnalysis();
		}
		PassiveSkillUtils.PassiveDataAnalysis.PassiveTriggerAnalyze(_OwnerWorld, SkillID);
		if (!Enumerable.Contains(PassiveDataAnalysis.WhiteList, SkillID))
		{
			PassiveFromParams fromParams = new PassiveFromParams
			{
				OwnerId = mEntityBelongTo,
				CasterId = mEntityFrom,
				PassiveID = SkillID
			};
			PassiveSkillUtils.PassiveDataAnalysis.PassiveOneFrameCreate2Analysis(_OwnerWorld, fromParams);
			PassiveSkillUtils.PassiveDataAnalysis.OneFrameTriggerTimes++;
			PassiveSkillUtils.PassiveDataAnalysis.OneFrameTriggerMaxTimes = math.max(PassiveSkillUtils.PassiveDataAnalysis.OneFrameTriggerTimes, PassiveSkillUtils.PassiveDataAnalysis.OneFrameTriggerMaxTimes);
			if (PassiveSkillUtils.PassiveDataAnalysis.OneFrameTriggerTimes >= 250)
			{
				NetUtils.IsNetCongested(_OwnerWorld);
			}
			if (!BattleLogHelper.IsIgnoreDebugHighFrequencyIDs(SkillID))
			{
				BattleLogHelper.PrintLog($"PassiveSkill{SkillID},TriggerSuccess.Owner Entity{mEntityBelongTo}", EBattleLogType.PassiveSkill);
			}
		}
	}

	private void OnTrigger(World world, PassiveTriggerParams triggerParams)
	{
		if (_OwnerWorld.IsRunningDedicatedServer() || _OwnerWorld.IsStandalone)
		{
			OnTrigger_Server(world, triggerParams);
		}
		else if (_OwnerWorld.IsRunningClient())
		{
			OnTrigger_Client(world, triggerParams);
		}
	}

	private void OnTrigger_Server(World world, PassiveTriggerParams triggerParams)
	{
		uint senderId = triggerParams.senderId;
		bool isServerPawnSetup = triggerParams.isServerPawnSetup;
		PassiveCommandArgs args = triggerParams.args;
		int id = SkillConfig.Id;
		int isNeedRemoveWhenActive = SkillConfig.IsNeedRemoveWhenActive;
		uint carrierId = GetCarrierId();
		uint casterId = GetCasterId();
		bool flag = true;
		if (mCfgEventType == 9 && IsClientTickIndependent)
		{
			flag = false;
		}
		if (IsDisabledTriggerNotify)
		{
			flag = false;
		}
		if (world.IsRunningDedicatedServer() & flag)
		{
			SendTriggerNotify_Server(world, carrierId, senderId, id, isServerPawnSetup);
		}
		GameStatisEventUtilAddSkillTrigger(casterId);
		TriggerBuff(carrierId, senderId, id);
		TriggerAddPassive(carrierId, senderId);
		OnTriggerPassiveEventImpl(world, carrierId, senderId, args, _OwnerWorld.CommandFrame);
		if (!IsAllocated)
		{
			return;
		}
		if (isNeedRemoveWhenActive == 1 || (isNeedRemoveWhenActive == 2 && Stack <= 1))
		{
			if (m_isFinishAdd)
			{
				PassiveSkillUtils.RemovePassiveSKill(world, carrierId, casterId, id);
			}
			else
			{
				m_IsNeedRemoveAfterAdd = true;
			}
		}
		else if (isNeedRemoveWhenActive == 2)
		{
			RemoveStack(1, bIsRefreshDuration: false);
		}
	}

	private void SendTriggerNotify_Server(World world, uint carrierId, uint senderId, int skillID, bool isServerPawnSetup = false)
	{
		if (!isServerPawnSetup)
		{
			FTriggerSkillNetInfo fTriggerSkillNetInfo = new FTriggerSkillNetInfo
			{
				CasterEntityId = senderId,
				CarrierEntityID = carrierId,
				SkillID = skillID
			};
			Entity entity = world.GetEntity(carrierId);
			PassiveSkillUtils.AddPassiveSkillNetInfoToBattleKeyInfos(_OwnerWorld, entity, ref fTriggerSkillNetInfo);
		}
		else
		{
			PawnPassiveTriggerSetupParam item = new PawnPassiveTriggerSetupParam
			{
				CasterEntityId = senderId,
				CarrierEntityID = carrierId,
				SkillID = skillID,
				BDSource = BDSource
			};
			Entity entity2 = world.GetEntity(carrierId);
			((entity2 != null) ? entity2.GetComponent<PawnSetupParamComponent>() : null)?.SetupPassiveTriggerList.Add(item);
		}
	}

	public void ClientTriggerByNotify(World world, uint buffTarget, uint senderId)
	{
		AddTriggerTimes();
		OnTrigger(world, new PassiveTriggerParams
		{
			senderId = senderId
		});
	}

	private void GameStatisEventUtilAddSkillTrigger(uint casterId)
	{
		if (mEntityFrom == mEntityBelongTo)
		{
			GameSkillEvent oneObject = CommonObjectPool.Instance().GetOneObject<GameSkillEvent>();
			oneObject.EntityId = casterId;
			oneObject.SourceId = (int)BDSource.BDSourceId;
			oneObject.isPassiveSkill = true;
			GameStatisEventUtil.AddEvent(_OwnerWorld, oneObject);
		}
	}

	private void OnTrigger_Client(World world, PassiveTriggerParams triggerParams)
	{
		uint num = mEntityBelongTo;
		uint senderId = triggerParams.senderId;
		if (IsRunning)
		{
			int id = SkillConfig.Id;
			TriggerBuff(num, senderId, id);
			TriggerAddPassive(num, senderId);
			OnTriggerPassiveEventImpl(world, num, senderId);
			ClientPlayTriggerEffect();
			int isNeedRemoveWhenActive = SkillConfig.IsNeedRemoveWhenActive;
			if (isNeedRemoveWhenActive == 1 || (isNeedRemoveWhenActive == 2 && Stack <= 1))
			{
				m_IsActive = false;
			}
			else if (isNeedRemoveWhenActive == 2)
			{
				RemoveStack(1, bIsRefreshDuration: false);
			}
		}
	}

	public void TryRemove(uint buffTarget, uint senderId, PassiveCommandArgs? args = null)
	{
		if (_OwnerWorld.IsRunningDedicatedServer() || _OwnerWorld.IsStandalone)
		{
			PassiveSkillUtils.RemovePassiveSKill(_OwnerWorld, mEntityBelongTo, senderId, SkillID);
		}
	}

	protected void AddTriggerTimes()
	{
		ticked++;
		m_lastTime = _OwnerWorld.CommandFrameTime;
		CDTime = (float)SkillConfig.CdTime * 0.001f;
	}

	protected bool LastCheckCondition()
	{
		if (SkillConfig.ConditionalAType == 1)
		{
			int num = SkillConfig.ConditionalAParamA[0];
			return ticked % num == 0;
		}
		return true;
	}

	protected virtual void TriggerBuff(uint actorID, uint casterID, int skillID)
	{
		for (int i = 0; i < SkillConfig.EventParamA.Count; i++)
		{
			int num = SkillConfig.EventParamA[i];
			BuffSpawnParam param = new BuffSpawnParam(num, actorID, mEntityFrom, 1, SkillID, BDSource, RankFactor.RankFactorThousand);
			BuffUtils.AddBuffToEntity(_OwnerWorld, param);
			AddBindingBuffId(num);
		}
	}

	protected virtual void TriggerAddPassive(uint actorID, uint casterID)
	{
		for (int i = 0; i < SkillConfig.EventParamB.Count; i++)
		{
			int num = SkillConfig.EventParamB[i];
			if (num == SkillID)
			{
				Log.Error($"[PassiveSkill][exception] PassiveId:{num}] repeat add self!!! checkConfig EventParamB!!!");
				break;
			}
			PassiveSkillFromParams fromParams = PassiveSkillFromParams.Default();
			fromParams.targetEntity = _OwnerWorld.GetEntity(actorID);
			fromParams.casterEntity = _OwnerWorld.GetEntity(mEntityFrom);
			fromParams.skillId = num;
			fromParams.BDSource = BDSource;
			fromParams.RankFactorThousand = RankFactor.RankFactorThousand;
			PassiveSkillUtils.AddPassiveSkill(_OwnerWorld, fromParams);
			AddBindingPassiveId(num);
		}
	}

	private void OnTriggerPassiveEventImpl(World world, uint carrierId, uint senderId, PassiveCommandArgs? args = null, uint triggerFrame = 0u)
	{
		FSkillActionExecuteParam executeParam = new FSkillActionExecuteParam
		{
			SkillActionExecuteWay = ESkillActionExecuteWay.PassiveSkill,
			PassiveSkillBase = this,
			PassiveCommandArgs = args,
			PassiveTriggerTiming = EPassiveSkillActionTriggerTiming.SkillTrigger,
			ExecuteFrame = triggerFrame,
			BDSource = BDSource,
			RankFactor = RankFactor
		};
		TbSkillActionConfig tbSkillActionConfig = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbSkillActionConfig;
		int count = SkillConfig.SkillActionList.Count;
		for (int i = 0; i < count; i++)
		{
			if (SkillConfig != null)
			{
				int num = SkillConfig.SkillActionList[i];
				executeParam.ActionContextBase = GetSkillActionContextBase(num);
				if (tbSkillActionConfig.DataMap.TryGetValue(num, out var value))
				{
					PassiveSkillUtils.ExcuteSkillAction(_OwnerWorld, carrierId, senderId, mEntityFrom, value, executeParam);
				}
			}
		}
		if (IsAllocated)
		{
			OwnerComp?.PassiveSkillComp.OnSkillTrigger?.Invoke(this);
			world?.GetService<IMessageSystem>("MessageService").DoBroadCast(9012u, new PassiveSkillTriggerMsgArgs
			{
				PassiveSkillBase = this
			});
		}
	}

	private void SpawnSkillEffect()
	{
		if (!_OwnerWorld.IsRunningDedicatedServer() && SkillConfig.SkillEffect != 0)
		{
			SkillVFXIndex = 0L;
			EEffectTeamType effectTeamType = EEffectTeamType.Default;
			if (SkillConfig.UseEffectTeamColor == 1)
			{
				effectTeamType = (TeamUtils.IsLocalTeamMate(_OwnerWorld, mEntityBelongTo) ? EEffectTeamType.Friend : EEffectTeamType.Enemy);
			}
			int vFXIndexId = SkillConfig.SkillEffect;
			if (_OwnerWorld.GetEntity(mEntityBelongTo).HasTag(1003) && SkillConfig.MonsterSkillEffect != 0)
			{
				vFXIndexId = SkillConfig.MonsterSkillEffect;
			}
			VFXSkillEffectSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXSkillEffectSpawnParam>();
			oneObject.VFXTypeId = 7u;
			oneObject.VFXIndexId = vFXIndexId;
			oneObject.Rotation = quaternion.identity;
			oneObject.ReceiverEntityId = mEntityBelongTo;
			oneObject.SpawnerEntityId = mEntityFrom;
			oneObject.skillID = SkillConfig.Id;
			oneObject.Scale = new float3(1f, 1f, 1f);
			oneObject.Position = float3.zero;
			oneObject.EffectTeamType = effectTeamType;
			oneObject.DebugInfo = new VFXBaseSpawnDebugInfo
			{
				Source = EVFXSpawnSource.SkillPassive,
				HintID = SkillID
			};
			oneObject.SocketName = SkillConfig.EffectSocketName;
			oneObject.BiasPosition = SkillEffectBias;
			IBasePawnActor entityActor = _OwnerWorld.GetEntityActor<IBasePawnActor>(_OwnerWorld.GetEntity(mEntityBelongTo));
			SkillVFXIndex = entityActor.AttachEffectTo(oneObject);
			if (CheckSountPlay(mEntityBelongTo, mEntityFrom))
			{
				AddSoundEffect(_OwnerWorld, mEntityBelongTo, SkillConfig.SoundEffectFadein);
			}
		}
	}

	private void ClientPlayTriggerEffect()
	{
		if (!_OwnerWorld.IsRunningDedicatedServer() && SkillConfig.TriggerSkillEffect != 0)
		{
			EEffectTeamType effectTeamType = EEffectTeamType.Default;
			if (SkillConfig.UseEffectTeamColor == 1)
			{
				effectTeamType = (TeamUtils.IsLocalTeamMate(_OwnerWorld, mEntityBelongTo) ? EEffectTeamType.Friend : EEffectTeamType.Enemy);
			}
			int vFXIndexId = SkillConfig.TriggerSkillEffect;
			if (_OwnerWorld.GetEntity(mEntityBelongTo).HasTag(1003) && SkillConfig.MonsterTriggerSkillEffect != 0)
			{
				vFXIndexId = SkillConfig.MonsterTriggerSkillEffect;
			}
			VFXSkillEffectSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXSkillEffectSpawnParam>();
			oneObject.VFXTypeId = 7u;
			oneObject.VFXIndexId = vFXIndexId;
			oneObject.Position = _OwnerWorld.GetEntity(mEntityBelongTo).GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor.GetLogicPos();
			oneObject.Rotation = quaternion.identity;
			oneObject.ReceiverEntityId = mEntityBelongTo;
			oneObject.SpawnerEntityId = mEntityFrom;
			oneObject.skillID = SkillConfig.Id;
			oneObject.Scale = new float3(1f, 1f, 1f);
			oneObject.Position = float3.zero;
			oneObject.EffectTeamType = effectTeamType;
			oneObject.DebugInfo = new VFXBaseSpawnDebugInfo
			{
				Source = EVFXSpawnSource.SkillPassive,
				HintID = SkillID
			};
			oneObject.SocketName = SkillConfig.TriggerEffectSocketName;
			oneObject.BiasPosition = SkillEffectBias;
			IBasePawnActor entityActor = _OwnerWorld.GetEntityActor<IBasePawnActor>(_OwnerWorld.GetEntity(mEntityBelongTo));
			SkillVFXIndex = entityActor.AttachEffectTo(oneObject);
		}
	}

	public FPassiveSkillForceRepInfo GetPassiveSkillForceRepInfo()
	{
		return new FPassiveSkillForceRepInfo
		{
			passiveSkillConfigID = SkillConfig.Id,
			Duration = Duration,
			TickTimeHandle = TickTimeHandle,
			Stack = Stack,
			ticked = ticked,
			mEntityBelongTo = mEntityBelongTo,
			mEntityFrom = mEntityFrom,
			m_IsActive = m_IsActive,
			m_IsPause = m_IsPause,
			m_lastTime = m_lastTime,
			BDSource = BDSource,
			RankFactorThousand = RankFactor.RankFactorThousand
		};
	}

	public void OverrideInfoBySkillForceRepInfo(FPassiveSkillForceRepInfo info)
	{
		Duration = info.Duration;
		TickTimeHandle = info.TickTimeHandle;
		Stack = info.Stack;
		ticked = info.ticked;
		mEntityBelongTo = info.mEntityBelongTo;
		mEntityFrom = info.mEntityFrom;
		m_IsActive = info.m_IsActive;
		m_IsPause = info.m_IsPause;
		m_lastTime = info.m_lastTime;
		BDSource = info.BDSource;
	}
}
