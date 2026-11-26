using System;
using System.Collections.Generic;
using Azur.Core.MMap;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class SkillSyncInfo : IClass
{
	private bool m_useLockTargetPosition;

	private Vector3 m_lockTargetPosition;

	private TrackGroupSelectData? m_trackGroupSelectData;

	private bool isNormalAttackInterrupt;

	public bool inContinuousAttack { get; private set; }

	public bool eventBridgeInterrupt { get; private set; }

	public bool isReboundTime => reboundCount > 0;

	public int reboundCount { get; private set; }

	public ulong customReboundId { get; private set; }

	public int curReboundSkillId { get; private set; }

	public int nextContinuousAttackGroupId { get; private set; }

	public int nextContinuousAttackGroupIndex { get; private set; }

	public MyFloat continuousAttackProtectTime { get; private set; }

	public ESkillStateType skillState { get; private set; }

	public int curSkillId { get; private set; }

	public int lastSkillId { get; private set; }

	public int curSkillSlot { get; private set; }

	public int frameCount { get; private set; }

	public int curFrame { get; private set; }

	public MyFloat chargingTime { get; private set; }

	public List<Entity> curSkillLockTargets { get; private set; }

	public int forbiddenGroupMask { get; private set; }

	public bool forbiddenGroupMaskLocked { get; private set; }

	public int nextSkillId => nextSkillParam.nextSkillId;

	public int nextSkillIndex => nextSkillParam.nextSkillIndex;

	public NextSkillParam nextSkillParam { get; private set; }

	public MyFloat chargingVisualValue { get; private set; }

	public MyFloat chargingValue { get; private set; }

	public EEvadeDirectionType evadeType { get; private set; }

	public int reboundConfigId { get; private set; }

	public Vector3 reboundBulletPosition { get; private set; }

	public bool isBreakCombine { get; private set; }

	public IndicatorStateData.IndicatorState curIndicatorState { get; set; }

	public Dictionary<int, SkillTargetRecord> skillTargetRecodMap { get; private set; }

	public Dictionary<int, int> consumePackElementCount { get; private set; }

	public bool IsNormalAttackInterrupt
	{
		get
		{
			return isNormalAttackInterrupt;
		}
		set
		{
			isNormalAttackInterrupt = value;
		}
	}

	public SkillService.SkillTimeLinePosInfo skillTimeLinePosInfo { get; private set; }

	public bool hasSkillTimeLinePosInfo { get; private set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public event Action<int> onSkillStop;

	public event Action<int> behaviorAddHandler;

	public event Action<int> behaviorRemoveHandler;

	public void SetReboundConfigId(int reboundConfigId)
	{
		this.reboundConfigId = reboundConfigId;
	}

	public void SetBreakCombine(bool isBreakCombine)
	{
		this.isBreakCombine = isBreakCombine;
	}

	public void SetNextSkillParam(NextSkillParam nextSkillParam)
	{
		this.nextSkillParam = nextSkillParam;
	}

	public void SetReboundBulletPosition(Vector3 reboundBulletPosition)
	{
		this.reboundBulletPosition = reboundBulletPosition;
	}

	public SkillSyncInfo()
	{
		curSkillLockTargets = new List<Entity>(80);
		skillTargetRecodMap = new Dictionary<int, SkillTargetRecord>(10);
		forbiddenGroupMask = 0;
		inContinuousAttack = false;
		nextContinuousAttackGroupId = 0;
		nextContinuousAttackGroupIndex = 0;
		chargingTime = 0;
		evadeType = EEvadeDirectionType.Forward;
		curSkillSlot = 0;
		consumePackElementCount = new Dictionary<int, int>();
		chargingVisualValue = 0;
	}

	public void AddSkillTargetRecord(int skillId, SkillTargetRecord record)
	{
		if (!skillTargetRecodMap.TryAdd(skillId, record))
		{
			ClassManager.Free(skillTargetRecodMap.get_Item(skillId));
			skillTargetRecodMap.set_Item(skillId, record);
		}
	}

	public void InvokeSkillStop(int id)
	{
		onSkillStop?.Invoke(id);
	}

	public void SetContinuousAttack(bool b)
	{
		inContinuousAttack = b;
	}

	public void EnterReboundTime()
	{
		reboundCount++;
	}

	public void ExitReboundTime()
	{
		reboundCount--;
	}

	public void SetCustomReboundId(ulong customReboundId)
	{
		this.customReboundId = customReboundId;
		curReboundSkillId = curSkillId;
	}

	public void OnReboundSkillStop(int skillId)
	{
		if (curReboundSkillId == skillId)
		{
			ClearCustomReboundId();
		}
	}

	public void ClearCustomReboundId()
	{
		customReboundId = 0uL;
		curReboundSkillId = 0;
	}

	public void SetForbiddenSkillGroup(int index, bool locked = false)
	{
		if (!forbiddenGroupMaskLocked)
		{
			forbiddenGroupMask = index;
		}
		if (!forbiddenGroupMaskLocked & locked)
		{
			forbiddenGroupMaskLocked = true;
		}
	}

	public void SetChargingTime(MyFloat t)
	{
		chargingTime = t;
	}

	public void ClearForbiddenSkillGroup()
	{
		forbiddenGroupMaskLocked = false;
		forbiddenGroupMask = 0;
	}

	public bool IsForbiddenSkillGroup(int groupIndex)
	{
		int num = 1 << groupIndex;
		return (forbiddenGroupMask & num) > 0;
	}

	public void SetNextContinuousAttackGroupID(int id, int index, MyFloat protectTime)
	{
		nextContinuousAttackGroupId = id;
		nextContinuousAttackGroupIndex = index;
		continuousAttackProtectTime = protectTime;
	}

	public void SetSkillState(ESkillStateType stateType)
	{
		skillState = stateType;
		if (skillState == ESkillStateType.None)
		{
			SetBreakCombine(isBreakCombine: false);
		}
	}

	public void SetInContinuousAttack(bool b)
	{
		inContinuousAttack = b;
	}

	public void SetEventBridgeInterrupt(bool b)
	{
		eventBridgeInterrupt = b;
	}

	public void AddLockTarget(Entity entity, int skillID)
	{
		if (skillID == curSkillId)
		{
			curSkillLockTargets.Add(entity);
		}
	}

	public void SetCurSkillId(int skillId)
	{
		curSkillId = skillId;
	}

	public void SetCurSkillSlot(int skillId)
	{
		curSkillSlot = skillId;
	}

	public void SetLastSkillId(int skillId)
	{
		lastSkillId = skillId;
	}

	public int GetLastSkillId()
	{
		int result = lastSkillId;
		lastSkillId = 0;
		return result;
	}

	public void SetFrameCount(int frameGroupIndex, ConfigSkillPlayerData data)
	{
		foreach (ConfigFrameCountData item in data.frameCountDict)
		{
			frameCount = item.frameCount;
			if (item.key == frameGroupIndex)
			{
				frameCount = item.frameCount;
				break;
			}
		}
	}

	public void SetFrameCount(int frameCount)
	{
		this.frameCount = frameCount;
	}

	public void SetCurFrame(int frame)
	{
		curFrame = frame;
	}

	public void SetEvadeType(EEvadeDirectionType type)
	{
		evadeType = type;
	}

	public void SetConsumePackElementCount(int elementId, int count)
	{
		consumePackElementCount.set_Item(elementId, count);
	}

	public void SetTrackGroupSelectData(int skillId, int subSkillIndex, int whitelistTrackGroups, int priority)
	{
		m_trackGroupSelectData = new TrackGroupSelectData
		{
			skillId = skillId,
			subSkillIndex = subSkillIndex,
			whitelistTrackGroups = whitelistTrackGroups,
			priority = priority
		};
	}

	public void ClearTrackGroupSelectData()
	{
		m_trackGroupSelectData = null;
	}

	public TrackGroupSelectData? GetTrackGroupSelectData()
	{
		return m_trackGroupSelectData;
	}

	public void SetChargingValue(MyFloat value, MyFloat visualValue)
	{
		chargingValue = value;
		chargingVisualValue = visualValue;
	}

	public void SetSkillTimeLinePosInfo(SkillService.SkillTimeLinePosInfo skillTimeLinePosInfo)
	{
		this.skillTimeLinePosInfo = skillTimeLinePosInfo;
		hasSkillTimeLinePosInfo = true;
	}

	public void ClearSkillTimeLinePosInfo()
	{
		hasSkillTimeLinePosInfo = false;
		skillTimeLinePosInfo = default;
	}

	public void OnReset()
	{
		foreach (KeyValuePair<int, SkillTargetRecord> item in skillTargetRecodMap)
		{
			ClassManager.Free(item.Value);
		}
		skillTargetRecodMap.Clear();
		curSkillSlot = 0;
		nextSkillParam = default;
		reboundCount = 0;
		curReboundSkillId = 0;
		customReboundId = 0uL;
		evadeType = EEvadeDirectionType.Forward;
		chargingTime = 0;
		forbiddenGroupMask = 0;
		skillState = ESkillStateType.None;
		isBreakCombine = false;
		frameCount = 0;
		curSkillId = 0;
		behaviorAddHandler = null;
		behaviorRemoveHandler = null;
		onSkillStop = null;
		inContinuousAttack = false;
		eventBridgeInterrupt = false;
		nextContinuousAttackGroupId = 0;
		nextContinuousAttackGroupIndex = 0;
		continuousAttackProtectTime = 0;
		consumePackElementCount.Clear();
		curSkillLockTargets.Clear();
		m_trackGroupSelectData = null;
		ClearSkillTimeLinePosInfo();
	}
}
