using System;
using System.Collections.Generic;
using Cinemachine;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class RecordInputManager : Singleton<RecordInputManager>
{
	public interface FrameOperaRecordInfo
	{
		bool alreadyRecorded { get; set; }

		int frameCount { get; set; }

		EIRecordValueType type { get; set; }
	}

	public enum ReplayExecutionPointType
	{
		FrameStart,
		InputUpdate,
		AttackPreInput,
		StateInput,
		EvadePreInputInterrupt,
		EvadePreInputCast,
		WalkStateChanged
	}

	public struct ReplayExecutionPoint : IEquatable<ReplayExecutionPoint>
	{
		public ReplayExecutionPointType type;

		public string inputAction;

		public int skillId;

		public int subSkillIndex;

		public int behaviorIndex;

		public int skillFrame;

		public int occurrence;

		public EFsmStateType stateType;

		public bool Equals(ReplayExecutionPoint other)
		{
			if (type == other.type && inputAction == other.inputAction && skillId == other.skillId && subSkillIndex == other.subSkillIndex && behaviorIndex == other.behaviorIndex && skillFrame == other.skillFrame && occurrence == other.occurrence)
			{
				return stateType == other.stateType;
			}
			return false;
		}

		public override bool Equals(object other)
		{
			if (other is ReplayExecutionPoint other2)
			{
				return Equals(other2);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return ((((((((((((((int)type * 397) ^ (inputAction?.GetHashCode() ?? 0)) * 397) ^ skillId) * 397) ^ subSkillIndex) * 397) ^ behaviorIndex) * 397) ^ skillFrame) * 397) ^ occurrence) * 397) ^ (int)stateType;
		}
	}

	public interface PositionedFrameOperaRecordInfo : FrameOperaRecordInfo
	{
		ReplayExecutionPoint executionPoint { get; set; }

		int sequence { get; set; }
	}

	public readonly struct ReplayExecutionPointScope : IDisposable
	{
		private readonly RecordInputManager m_manager;

		private readonly ReplayExecutionPoint m_previousPoint;

		public bool replaying { get; }

		internal ReplayExecutionPointScope(RecordInputManager manager, ReplayExecutionPoint previousPoint, bool replaying)
		{
			m_manager = manager;
			m_previousPoint = previousPoint;
			this.replaying = replaying;
		}

		public void Dispose()
		{
			if (m_manager != null)
			{
				if (replaying)
				{
					m_manager.m_replayExecutionPoint = m_previousPoint;
				}
				else
				{
					m_manager.m_recordExecutionPoint = m_previousPoint;
				}
			}
		}
	}

	public struct FrameInputKeyInfo : FrameOperaRecordInfo
	{
		public EInputKeyType inputType;

		public bool value;

		public bool alreadyRecorded { get; set; }

		public int frameCount { get; set; }

		public EIRecordValueType type { get; set; }
	}

	public struct FrameInputAxisInfo : FrameOperaRecordInfo
	{
		public InputManager.EInputAxisType inputType;

		public Vector2 value;

		public bool alreadyRecorded { get; set; }

		public int frameCount { get; set; }

		public EIRecordValueType type { get; set; }
	}

	public struct FrameInputSingleAxisInfo : FrameOperaRecordInfo
	{
		public InputManager.EInputSingleAxisType inputType;

		public float value;

		public bool alreadyRecorded { get; set; }

		public int frameCount { get; set; }

		public EIRecordValueType type { get; set; }
	}

	public struct FrameInputCameraPOVInfo : FrameOperaRecordInfo
	{
		public Vector3 forward;

		public bool alreadyRecorded { get; set; }

		public int frameCount { get; set; }

		public EIRecordValueType type { get; set; }
	}

	public struct FrameInputSkillDirInfo : FrameOperaRecordInfo
	{
		public Vector2 dir;

		public int skillId;

		public bool alreadyRecorded { get; set; }

		public int frameCount { get; set; }

		public EIRecordValueType type { get; set; }
	}

	public struct FrameInputSkillCastInfo : PositionedFrameOperaRecordInfo, FrameOperaRecordInfo
	{
		public Vector2 dir;

		public int slot;

		public int skillId;

		public ReplayExecutionPoint executionPoint { get; set; }

		public int sequence { get; set; }

		public bool alreadyRecorded { get; set; }

		public int frameCount { get; set; }

		public EIRecordValueType type { get; set; }
	}

	public struct FrameStateUpdateInfo : PositionedFrameOperaRecordInfo, FrameOperaRecordInfo
	{
		public MyVector2 playerMoveAxis;

		public Vector3 cameraForward;

		public ReplayExecutionPoint executionPoint { get; set; }

		public int sequence { get; set; }

		public bool alreadyRecorded { get; set; }

		public int frameCount { get; set; }

		public EIRecordValueType type { get; set; }
	}

	public struct FrameInputSkillInterruptInfo : PositionedFrameOperaRecordInfo, FrameOperaRecordInfo
	{
		public EInputEventType inputEventType;

		public ESkillEventType skillEventType;

		public Vector2 dir;

		public ReplayExecutionPoint executionPoint { get; set; }

		public int sequence { get; set; }

		public bool alreadyRecorded { get; set; }

		public int frameCount { get; set; }

		public EIRecordValueType type { get; set; }
	}

	public struct FrameInputJumpInfo : PositionedFrameOperaRecordInfo, FrameOperaRecordInfo
	{
		public bool isDoubleJump;

		public float jumpLateralSpeed;

		public ReplayExecutionPoint executionPoint { get; set; }

		public int sequence { get; set; }

		public bool alreadyRecorded { get; set; }

		public int frameCount { get; set; }

		public EIRecordValueType type { get; set; }
	}

	public struct FrameInputWalkInfo : PositionedFrameOperaRecordInfo, FrameOperaRecordInfo
	{
		public bool onWalk;

		public ReplayExecutionPoint executionPoint { get; set; }

		public int sequence { get; set; }

		public bool alreadyRecorded { get; set; }

		public int frameCount { get; set; }

		public EIRecordValueType type { get; set; }
	}

	public class OperaRecordInfo : IClass
	{
		public bool useExecutionPoints;

		public float initialRecordGlobalTime;

		public Quaternion initialRotation = Quaternion.identity;

		public bool initialOnWalk;

		public float initialJumpLateralSpeed;

		public int totalFrame;

		public List<FrameOperaRecordInfo> recordOpera = new List<FrameOperaRecordInfo>();

		public List<FrameOperaRecordInfo> recordData = new List<FrameOperaRecordInfo>();

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void OnReset()
		{
			useExecutionPoints = false;
			initialRecordGlobalTime = 0f;
			initialRotation = Quaternion.identity;
			initialOnWalk = false;
			initialJumpLateralSpeed = 0f;
			recordOpera.Clear();
			recordData.Clear();
			totalFrame = 0;
		}
	}

	public class OperaReplayInfo : IClass
	{
		public bool useExecutionPoints;

		public float initialRecordGlobalTime;

		public Quaternion initialRotation = Quaternion.identity;

		public bool initialOnWalk;

		public float initialJumpLateralSpeed;

		public int totalFrame;

		public Dictionary<int, List<FrameOperaRecordInfo>> replayOpera = new Dictionary<int, List<FrameOperaRecordInfo>>();

		public Dictionary<int, List<FrameOperaRecordInfo>> replayData = new Dictionary<int, List<FrameOperaRecordInfo>>();

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void OnReset()
		{
			useExecutionPoints = false;
			initialRecordGlobalTime = 0f;
			initialRotation = Quaternion.identity;
			initialOnWalk = false;
			initialJumpLateralSpeed = 0f;
			replayData.Clear();
			replayData.Clear();
			totalFrame = 0;
		}
	}

	private struct ReplayInfo(int replayId, PlayerEntity playerEntity, AliveEntity controlEntity, float recordGlobalTime)
	{
		public int replayId = replayId;

		public int currFrame = 0;

		public PlayerEntity playerEntity = playerEntity;

		public AliveEntity controlEntity = controlEntity;

		public Quaternion replayRotation = Quaternion.identity;

		public float recordGlobalTime = recordGlobalTime;

		public bool cooldownActive = true;
	}

	private float m_remainTime;

	private float m_replayTime;

	private BaseData.ControlMode m_controlMode;

	private bool m_recording;

	private int m_curRecordFrame;

	private int m_curReplayFrame;

	private float m_lastRecordTime;

	private float m_startTime;

	private Dictionary<int, OperaRecordInfo> m_recordSystemInfos = new Dictionary<int, OperaRecordInfo>();

	private List<ReplayInfo> m_startReplayInfoList = new List<ReplayInfo>();

	private List<ReplayInfo> m_replayInfoList = new List<ReplayInfo>();

	private Dictionary<int, OperaReplayInfo> m_replayInfoDict = new Dictionary<int, OperaReplayInfo>();

	private ReplayExecutionPoint m_recordExecutionPoint;

	private readonly Dictionary<ReplayExecutionPoint, int> m_recordPointOccurrences = new Dictionary<ReplayExecutionPoint, int>();

	private readonly Dictionary<ReplayExecutionPoint, int> m_replayPointOccurrences = new Dictionary<ReplayExecutionPoint, int>();

	private List<FrameOperaRecordInfo> m_replayFrameOperations;

	private int m_replayOperationCursor;

	private int m_activeReplayIndex = -1;

	private bool m_replayFrameActive;

	private ReplayExecutionPoint m_replayExecutionPoint;

	private int m_Id;

	private PlayerEntity m_playerEntity;

	private AliveEntity m_controlEntity;

	public bool drawRoutes;

	private int m_updateCount;

	public int fixedFrameCount = 60;

	private List<ReplayInfo> m_replayTempList = new List<ReplayInfo>();

	public BaseData.ControlMode controlMode => m_controlMode;

	public bool recording => m_recording;

	private ReplayInfo activeReplay
	{
		get
		{
			if (m_activeReplayIndex < 0 || m_activeReplayIndex >= m_replayInfoList.Count)
			{
				return default;
			}
			return m_replayInfoList.get_Item(m_activeReplayIndex);
		}
	}

	public float recordGlobalTime { get; private set; }

	public ReplayExecutionPointScope EnterInputUpdate(AliveEntity entity, string inputAction)
	{
		return EnterExecutionPoint(entity, new ReplayExecutionPoint
		{
			type = ReplayExecutionPointType.InputUpdate,
			inputAction = inputAction
		});
	}

	public ReplayExecutionPointScope EnterWalkStateChanged(AliveEntity entity, EFsmStateType previousState, EFsmStateType currentState)
	{
		if (previousState != EFsmStateType.Skill || (currentState != EFsmStateType.Idle && currentState != EFsmStateType.Run))
		{
			return default;
		}
		return EnterExecutionPoint(entity, new ReplayExecutionPoint
		{
			type = ReplayExecutionPointType.WalkStateChanged,
			stateType = currentState
		});
	}

	public ReplayExecutionPointScope EnterAttackPreInput(AliveEntity entity, int skillId, int subSkillIndex, int behaviorIndex, int skillFrame)
	{
		return EnterExecutionPoint(entity, new ReplayExecutionPoint
		{
			type = ReplayExecutionPointType.AttackPreInput,
			skillId = skillId,
			subSkillIndex = subSkillIndex,
			behaviorIndex = behaviorIndex,
			skillFrame = skillFrame
		});
	}

	public ReplayExecutionPointScope EnterEvadePreInputInterrupt(AliveEntity entity)
	{
		return EnterExecutionPoint(entity, new ReplayExecutionPoint
		{
			type = ReplayExecutionPointType.EvadePreInputInterrupt,
			inputAction = typeof(EvadeInputAction).FullName
		});
	}

	public ReplayExecutionPointScope EnterEvadePreInputCast(AliveEntity entity)
	{
		return EnterExecutionPoint(entity, new ReplayExecutionPoint
		{
			type = ReplayExecutionPointType.EvadePreInputCast,
			inputAction = typeof(EvadeInputAction).FullName
		});
	}

	private ReplayExecutionPointScope EnterExecutionPoint(AliveEntity entity, ReplayExecutionPoint point)
	{
		if (entity == null)
		{
			return default;
		}
		if (m_recording && entity == m_controlEntity)
		{
			ReplayExecutionPoint recordExecutionPoint = m_recordExecutionPoint;
			point.occurrence = NextPointOccurrence(m_recordPointOccurrences, point);
			m_recordExecutionPoint = point;
			return new ReplayExecutionPointScope(this, recordExecutionPoint, replaying: false);
		}
		if (m_replayFrameActive && entity == activeReplay.controlEntity)
		{
			point.occurrence = NextPointOccurrence(m_replayPointOccurrences, point);
			ReplayExecutionPoint replayExecutionPoint = m_replayExecutionPoint;
			m_replayExecutionPoint = point;
			DispatchReplayPoint(point);
			return new ReplayExecutionPointScope(this, replayExecutionPoint, replaying: true);
		}
		return default;
	}

	private static int NextPointOccurrence(Dictionary<ReplayExecutionPoint, int> occurrences, ReplayExecutionPoint point)
	{
		occurrences.TryGetValue(point, out var value);
		occurrences.set_Item(point, value + 1);
		return value;
	}

	private void BeginReplayFrame(int replayIndex, OperaReplayInfo operaReplayInfo)
	{
		m_activeReplayIndex = replayIndex;
		ReplayInfo replayInfo = m_replayInfoList.get_Item(replayIndex);
		recordGlobalTime = replayInfo.recordGlobalTime;
		m_replayExecutionPoint = default;
		m_replayOperationCursor = 0;
		m_replayPointOccurrences.Clear();
		operaReplayInfo.replayData.TryGetValue(replayInfo.currFrame, out m_replayFrameOperations);
		m_replayFrameActive = operaReplayInfo.useExecutionPoints;
	}

	private void DispatchReplayPoint(ReplayExecutionPoint point)
	{
		ReplayExecutionPoint replayExecutionPoint = m_replayExecutionPoint;
		m_replayExecutionPoint = point;
		try
		{
			DispatchReplayPointOperations(point);
		}
		finally
		{
			m_replayExecutionPoint = replayExecutionPoint;
		}
	}

	private void DispatchReplayPointOperations(ReplayExecutionPoint point)
	{
		while (m_replayFrameOperations != null && m_replayOperationCursor < m_replayFrameOperations.Count)
		{
			FrameOperaRecordInfo frameOperaRecordInfo = m_replayFrameOperations.get_Item(m_replayOperationCursor);
			if (((frameOperaRecordInfo is PositionedFrameOperaRecordInfo positionedFrameOperaRecordInfo) ? positionedFrameOperaRecordInfo.executionPoint : default(ReplayExecutionPoint)).Equals(point))
			{
				m_replayOperationCursor++;
				switch (frameOperaRecordInfo.type)
				{
				case EIRecordValueType.SingleAxis:
				case EIRecordValueType.Axis:
				case EIRecordValueType.Bool:
				{
					ReplayInputKeyArgs replayInputKeyArgs = ClassManager.Get<ReplayInputKeyArgs>();
					replayInputKeyArgs.recordInfo = frameOperaRecordInfo;
					activeReplay.playerEntity.Transmit(ETransmitType.ReplayInputKeyAction, replayInputKeyArgs);
					ClassManager.Free(replayInputKeyArgs);
					break;
				}
				case EIRecordValueType.SkillCast:
					PlaybackSkillCast(activeReplay.playerEntity, activeReplay.controlEntity, frameOperaRecordInfo);
					break;
				case EIRecordValueType.SkillInterrupt:
					PlaybackSkillInterrupt(activeReplay.playerEntity, activeReplay.controlEntity, frameOperaRecordInfo);
					break;
				case EIRecordValueType.Jump:
					PlaybackJump(activeReplay.playerEntity, activeReplay.controlEntity, frameOperaRecordInfo);
					break;
				case EIRecordValueType.WalkSwitch:
					PlaybackWalkSwitch(activeReplay.playerEntity, activeReplay.controlEntity, frameOperaRecordInfo);
					break;
				case EIRecordValueType.StateUpdate:
					PlaybackStateUpdateValue(activeReplay.playerEntity, activeReplay.controlEntity, frameOperaRecordInfo);
					break;
				}
				continue;
			}
			break;
		}
	}

	private void EndReplayFrame()
	{
		m_replayFrameActive = false;
		m_replayExecutionPoint = default;
		m_replayFrameOperations = null;
		m_replayOperationCursor = 0;
		m_activeReplayIndex = -1;
		m_replayPointOccurrences.Clear();
	}

	private void AddPositionedRecord(PositionedFrameOperaRecordInfo operation)
	{
		m_recordSystemInfos.get_Item(m_Id).recordData.Add(operation);
	}

	private static bool IsReplayClockOwner(ReplayInfo replay, int entityId)
	{
		if (replay.cooldownActive)
		{
			if (!replay.playerEntity.IsValid() || replay.playerEntity.data.entityId != entityId || replay.playerEntity.data.controlMode != BaseData.ControlMode.ReplayControl)
			{
				if (replay.controlEntity.IsValid() && replay.controlEntity.data.entityId == entityId)
				{
					return replay.controlEntity.data.controlMode == BaseData.ControlMode.ReplayControl;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private bool TryGetRecordGlobalTime(int entityId, out float time)
	{
		AliveData aliveData = null;
		time = 0f;
		if (m_controlMode == BaseData.ControlMode.RecordControl)
		{
			if (m_controlEntity.IsValid() && m_controlEntity.data.entityId == entityId && m_controlEntity.data.controlMode == BaseData.ControlMode.RecordControl)
			{
				aliveData = m_controlEntity.data;
			}
			else if (m_playerEntity.IsValid() && m_playerEntity.data.entityId == entityId && m_playerEntity.data.controlMode == BaseData.ControlMode.RecordControl)
			{
				aliveData = m_playerEntity.data;
			}
			if (aliveData != null)
			{
				time = recordGlobalTime;
				return true;
			}
		}
		ReplayInfo replay = activeReplay;
		if (IsReplayClockOwner(replay, entityId))
		{
			time = replay.recordGlobalTime;
			return true;
		}
		foreach (ReplayInfo startReplayInfo in m_startReplayInfoList)
		{
			if (IsReplayClockOwner(startReplayInfo, entityId))
			{
				time = startReplayInfo.recordGlobalTime;
				return true;
			}
		}
		foreach (ReplayInfo replayInfo in m_replayInfoList)
		{
			if (IsReplayClockOwner(replayInfo, entityId))
			{
				time = replayInfo.recordGlobalTime;
				return true;
			}
		}
		return false;
	}

	public bool IsRecordOrReplayEntity(int entityId)
	{
		float time;
		return TryGetRecordGlobalTime(entityId, out time);
	}

	public float GetRecordGlobalTime(int entityId)
	{
		if (TryGetRecordGlobalTime(entityId, out var time))
		{
			return time;
		}
		return 0f;
	}

	public float GetSkillCdTime(int entityId)
	{
		if (!TryGetRecordGlobalTime(entityId, out var time))
		{
			return TimeManager.globalTime;
		}
		return time;
	}

	private static void TranslateSkillCooldownTime(AliveEntity entity, float delta)
	{
		foreach (SkillProperty.Skill skill in entity.data.skillProperty.skills)
		{
			if (skill.coolDown.coolDownType == ECoolDownType.Hint)
			{
				skill.coolDown.lastCastTime += delta;
			}
		}
	}

	private void EndReplayCooldown(List<ReplayInfo> replays, PlayerEntity playerEntity)
	{
		for (int i = 0; i < replays.Count; i++)
		{
			ReplayInfo replay = replays.get_Item(i);
			if (playerEntity == null || replay.playerEntity == playerEntity)
			{
				EndReplayCooldown(ref replay);
				replays.set_Item(i, replay);
			}
		}
	}

	private void EndReplayCooldown(ref ReplayInfo replay)
	{
		if (replay.cooldownActive)
		{
			replay.cooldownActive = false;
			float delta = TimeManager.globalTime - replay.recordGlobalTime;
			if (replay.playerEntity.IsValid())
			{
				TranslateSkillCooldownTime(replay.playerEntity, delta);
				replay.playerEntity.data.controlMode = BaseData.ControlMode.NormalControl;
			}
			if (replay.controlEntity.IsValid() && replay.controlEntity != replay.playerEntity)
			{
				TranslateSkillCooldownTime(replay.controlEntity, delta);
				replay.controlEntity.data.controlMode = BaseData.ControlMode.NormalControl;
			}
		}
	}

	private void SampleRoute(bool replay, int id, AliveEntity hero, bool restart = false)
	{
	}

	private void DrawRoutes()
	{
	}

	public override void Initialize(Options options = null)
	{
		base.Initialize(options);
		if (AppConfigManager.IsPcPlatform)
		{
			fixedFrameCount = 60;
		}
		else
		{
			fixedFrameCount = 30;
		}
	}

	public bool StartRecord(PlayerEntity playerEntity, out int uniqueId)
	{
		uniqueId = 0;
		if (m_recording)
		{
			return false;
		}
		m_playerEntity = playerEntity;
		m_controlEntity = m_playerEntity.data.controllingEntity.GetEntity<AliveEntity>();
		m_controlMode = BaseData.ControlMode.RecordControl;
		m_playerEntity.data.controlMode = BaseData.ControlMode.RecordControl;
		m_controlEntity.data.controlMode = BaseData.ControlMode.RecordControl;
		recordGlobalTime = TimeManager.globalTime;
		m_Id++;
		uniqueId = m_Id;
		m_recordSystemInfos.Add(m_Id, ClassManager.Get<OperaRecordInfo>());
		m_recordSystemInfos.get_Item(m_Id).initialRecordGlobalTime = recordGlobalTime;
		m_controlEntity.state.ResetData();
		m_controlEntity.data.animator.OnReborn();
		m_controlEntity.state.ForceChangeState(EFsmStateType.Idle);
		m_controlEntity.data.animator.Play("Idle", -1, float.NegativeInfinity, enablePoseMatching: true, checkSameState: false);
		m_recordSystemInfos.get_Item(m_Id).useExecutionPoints = true;
		m_recordSystemInfos.get_Item(m_Id).initialRotation = m_controlEntity.transform.rotation;
		m_recordSystemInfos.get_Item(m_Id).initialOnWalk = m_playerEntity.data.onWalk;
		m_recordSystemInfos.get_Item(m_Id).initialJumpLateralSpeed = m_controlEntity.data.characterControlProperty.jumpLateralSpeed;
		ResetSkillCooldowns(m_controlEntity);
		m_recordExecutionPoint = default;
		m_recordPointOccurrences.Clear();
		m_recording = true;
		m_curRecordFrame = 0;
		m_startTime = TimeManager.localTime;
		Macro.OPEN_OBSTACLECROSSING = false;
		InputManager.RegisterKeyInputRecord(OnKeyInput);
		InputManager.RegisterAxisInputRecord(OnAxisInput);
		InputManager.RegisterSingleAxisInputRecord(OnSingleAxisInput);
		InputManager.RegisterCameraInputRecord(OnCameraPOVInput);
		SampleRoute(replay: false, m_Id, m_controlEntity, restart: true);
		return true;
	}

	public void StopRecord(bool isSave)
	{
		if (m_recording)
		{
			float delta = TimeManager.globalTime - recordGlobalTime;
			if (m_controlEntity.IsValid() && m_controlEntity != m_playerEntity)
			{
				TranslateSkillCooldownTime(m_controlEntity, delta);
			}
			if (m_playerEntity.IsValid())
			{
				TranslateSkillCooldownTime(m_playerEntity, delta);
				m_playerEntity.data.controlMode = BaseData.ControlMode.NormalControl;
				m_playerEntity.ResetUpdateTimer();
				m_playerEntity = null;
			}
			if (m_controlEntity.IsValid())
			{
				m_controlEntity.data.controlMode = BaseData.ControlMode.NormalControl;
				m_controlEntity.ResetUpdateTimer();
				m_controlEntity = null;
			}
			m_controlMode = BaseData.ControlMode.NormalControl;
			InputManager.UnRegisterKeyInputRecord(OnKeyInput);
			InputManager.UnRegisterAxisInputRecord(OnAxisInput);
			InputManager.UnRegisterSingleAxisInputRecord(OnSingleAxisInput);
			InputManager.UnRegisterCameraInputRecord(OnCameraPOVInput);
			if (isSave)
			{
				m_recordSystemInfos.get_Item(m_Id).totalFrame = m_curRecordFrame;
			}
			else
			{
				ClassManager.Free(m_recordSystemInfos.get_Item(m_Id));
				m_recordSystemInfos.Remove(m_Id);
			}
			Macro.OPEN_OBSTACLECROSSING = true;
			m_recording = false;
			m_remainTime = 0f;
			m_lastRecordTime = 0f;
			m_curRecordFrame = 0;
		}
	}

	public void InitReplayInfoDict(int replayId)
	{
		if (m_replayInfoDict.ContainsKey(replayId) || !m_recordSystemInfos.TryGetValue(replayId, out var value))
		{
			return;
		}
		OperaReplayInfo operaReplayInfo = ClassManager.Get<OperaReplayInfo>();
		operaReplayInfo.useExecutionPoints = value.useExecutionPoints;
		operaReplayInfo.initialRecordGlobalTime = value.initialRecordGlobalTime;
		operaReplayInfo.initialRotation = value.initialRotation;
		operaReplayInfo.initialOnWalk = value.initialOnWalk;
		operaReplayInfo.initialJumpLateralSpeed = value.initialJumpLateralSpeed;
		operaReplayInfo.totalFrame = value.totalFrame;
		foreach (FrameOperaRecordInfo item in value.recordOpera)
		{
			if (operaReplayInfo.replayOpera.TryGetValue(item.frameCount, out var value2))
			{
				value2.Add(item);
				continue;
			}
			operaReplayInfo.replayOpera.Add(item.frameCount, new List<FrameOperaRecordInfo> { item });
		}
		foreach (FrameOperaRecordInfo recordDatum in value.recordData)
		{
			if (operaReplayInfo.replayData.TryGetValue(recordDatum.frameCount, out var value3))
			{
				value3.Add(recordDatum);
				continue;
			}
			operaReplayInfo.replayData.Add(recordDatum.frameCount, new List<FrameOperaRecordInfo> { recordDatum });
		}
		m_replayInfoDict.Add(replayId, operaReplayInfo);
	}

	public void RemoveReplayInfoDict()
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, OperaReplayInfo> item in m_replayInfoDict)
		{
			bool flag = false;
			for (int num = m_replayInfoList.Count - 1; num >= 0; num--)
			{
				flag |= m_replayInfoList.get_Item(num).cooldownActive && m_replayInfoList.get_Item(num).replayId == item.Key;
			}
			int num2 = m_startReplayInfoList.Count - 1;
			while (!flag && num2 >= 0)
			{
				flag = m_startReplayInfoList.get_Item(num2).cooldownActive && m_startReplayInfoList.get_Item(num2).replayId == item.Key;
				num2--;
			}
			if (!flag)
			{
				list.Add(item.Key);
			}
		}
		foreach (int item2 in list)
		{
			ClassManager.Free(m_replayInfoDict.get_Item(item2));
			m_replayInfoDict.Remove(item2);
		}
	}

	public void StartReplay(int replayId, PlayerEntity playerEntity)
	{
		StartReplayCore(replayId, playerEntity, applyStartPosition: false, Vector3.zero, Quaternion.identity);
	}

	public void StartReplay(int replayId, PlayerEntity playerEntity, Vector3 startPosition, Quaternion startRotation)
	{
		StartReplayCore(replayId, playerEntity, applyStartPosition: true, startPosition, startRotation);
	}

	private void StartReplayCore(int replayId, PlayerEntity playerEntity, bool applyStartPosition, Vector3 startPosition, Quaternion startRotation)
	{
		m_controlMode = BaseData.ControlMode.ReplayControl;
		playerEntity.data.controlMode = BaseData.ControlMode.ReplayControl;
		AliveEntity entity = playerEntity.data.controllingEntity.GetEntity<AliveEntity>();
		entity.data.controlMode = BaseData.ControlMode.ReplayControl;
		InitReplayInfoDict(replayId);
		ReplayInfo replayInfo = new ReplayInfo(replayId, playerEntity, entity, m_replayInfoDict.get_Item(replayId).initialRecordGlobalTime);
		recordGlobalTime = replayInfo.recordGlobalTime;
		int count = m_startReplayInfoList.Count;
		m_startReplayInfoList.Add(replayInfo);
		float delta = replayInfo.recordGlobalTime - TimeManager.globalTime;
		TranslateSkillCooldownTime(playerEntity, delta);
		if (entity != playerEntity)
		{
			TranslateSkillCooldownTime(entity, delta);
		}
		entity.data.characterControlProperty.openObstacleCrossing = false;
		playerEntity.data.SetReplaying(isReplaying: true);
		playerEntity.data.SetPlayerMoveAxis(Vector2.zero);
		playerEntity.data.SetRecordSkillDirections(Vector2.zero);
		entity.data.SetIsMute(isMute: true);
		entity.data.controlProperty.SetMovementDirectionType(EMovementDirectionType.OperaReplay);
		entity.state.ResetData();
		entity.data.animator.OnReborn();
		entity.state.ForceChangeState(EFsmStateType.Idle);
		entity.data.animator.Play("Idle", -1, float.NegativeInfinity, enablePoseMatching: true, checkSameState: false);
		if (applyStartPosition)
		{
			entity.transform.position = startPosition;
			entity.transform.rotation = startRotation;
		}
		InitializeReplayState(ref replayInfo);
		if (count < m_startReplayInfoList.Count && m_startReplayInfoList.get_Item(count).cooldownActive)
		{
			m_startReplayInfoList.set_Item(count, replayInfo);
			if (entity is HeroEntity heroEntity && heroEntity.data.isPhantomHero)
			{
				ResetSkillCooldowns(entity);
			}
			SampleRoute(replay: true, playerEntity.data.entityId, entity, restart: true);
		}
	}

	private void ResetSkillCooldowns(AliveEntity hero)
	{
		foreach (SkillProperty.Skill skill in hero.data.skillProperty.skills)
		{
			skill.coolDown.lastCastTime = GetRecordGlobalTime(hero.data.entityId) - skill.coolDown.coolDownHintTime - 1f;
		}
		SkillCDManager.ClearAllSkillCoolDown(hero.data);
	}

	private void InitializeReplayState(ref ReplayInfo replayInfo)
	{
		if (m_replayInfoDict.TryGetValue(replayInfo.replayId, out var value) && value.useExecutionPoints)
		{
			replayInfo.replayRotation = replayInfo.controlEntity.transform.rotation * Quaternion.Inverse(value.initialRotation);
			WalkMoveUtility.ApplyWalkState(replayInfo.playerEntity, value.initialOnWalk);
			replayInfo.controlEntity.data.characterControlProperty.jumpLateralSpeed = value.initialJumpLateralSpeed;
		}
	}

	public void StopReplay(PlayerEntity playerEntity)
	{
		if (playerEntity == null)
		{
			return;
		}
		EndReplayCooldown(m_startReplayInfoList, playerEntity);
		EndReplayCooldown(m_replayInfoList, playerEntity);
		if (m_replayFrameActive && activeReplay.playerEntity == playerEntity)
		{
			EndReplayFrame();
		}
		if (playerEntity.IsValid())
		{
			playerEntity.data.SetPlayerMoveAxis(Vector2.zero);
			playerEntity.data.SetReplaying(isReplaying: false);
			playerEntity.data.controlMode = BaseData.ControlMode.NormalControl;
			AliveEntity aliveEntity = playerEntity.data.controllingEntity?.GetEntity<AliveEntity>();
			if (aliveEntity != null && aliveEntity.IsValid())
			{
				aliveEntity.data.SetIsMute(isMute: false);
				aliveEntity.data.characterControlProperty.openObstacleCrossing = true;
				aliveEntity.data.controlMode = BaseData.ControlMode.NormalControl;
				aliveEntity.state.globalData.recordCameraValue = Vector3.zero;
				aliveEntity.state.globalData.movementInput = Vector2.zero;
				aliveEntity.state.globalData.movementDirection = Vector3.zero;
				aliveEntity.data.controlProperty.SetMovementDirectionType(EMovementDirectionType.Rocker);
			}
		}
		for (int num = m_replayTempList.Count - 1; num >= 0; num--)
		{
			if (m_replayTempList.get_Item(num).playerEntity == playerEntity)
			{
				m_replayTempList.RemoveAt(num);
			}
		}
		RemoveReplayInfoDict();
	}

	private void OnKeyInput(EInputKeyType inputKeyType, bool isPress)
	{
		if (m_recording)
		{
			FrameInputKeyInfo frameInputKeyInfo = new FrameInputKeyInfo
			{
				frameCount = m_curRecordFrame,
				value = isPress,
				inputType = inputKeyType,
				type = EIRecordValueType.Bool
			};
			m_recordSystemInfos.get_Item(m_Id).recordData.Add(frameInputKeyInfo);
		}
	}

	private void OnAxisInput(InputManager.EInputAxisType inputKeyType, Vector2 value)
	{
		if (m_recording)
		{
			FrameInputAxisInfo frameInputAxisInfo = new FrameInputAxisInfo
			{
				frameCount = m_curRecordFrame,
				value = value,
				inputType = inputKeyType,
				type = EIRecordValueType.Axis
			};
			m_recordSystemInfos.get_Item(m_Id).recordData.Add(frameInputAxisInfo);
		}
	}

	private void OnSingleAxisInput(InputManager.EInputSingleAxisType inputKeyType, float value)
	{
		if (m_recording)
		{
			FrameInputSingleAxisInfo frameInputSingleAxisInfo = new FrameInputSingleAxisInfo
			{
				frameCount = m_curRecordFrame,
				value = value,
				inputType = inputKeyType,
				type = EIRecordValueType.SingleAxis
			};
			m_recordSystemInfos.get_Item(m_Id).recordData.Add(frameInputSingleAxisInfo);
		}
	}

	private void OnCameraPOVInput(Vector3 forward)
	{
		_ = m_recording;
	}

	private bool CanRecordSource(PlayerEntity sourcePlayer)
	{
		if (!m_recording)
		{
			return false;
		}
		if (sourcePlayer != null)
		{
			return sourcePlayer.data.controlMode == BaseData.ControlMode.RecordControl;
		}
		return false;
	}

	public void OnSkillCast(PlayerEntity sourcePlayer, int slot, Vector2 forward, int skillId)
	{
		if (CanRecordSource(sourcePlayer))
		{
			FrameInputSkillCastInfo frameInputSkillCastInfo = new FrameInputSkillCastInfo
			{
				executionPoint = m_recordExecutionPoint,
				sequence = m_recordSystemInfos.get_Item(m_Id).recordData.Count,
				frameCount = m_curRecordFrame,
				dir = forward,
				slot = slot,
				skillId = skillId,
				type = EIRecordValueType.SkillCast
			};
			AddPositionedRecord(frameInputSkillCastInfo);
		}
	}

	public void OnSkillInterrupt(PlayerEntity sourcePlayer, SkillEventTransmitArgs args)
	{
		if (CanRecordSource(sourcePlayer))
		{
			FrameInputSkillInterruptInfo frameInputSkillInterruptInfo = new FrameInputSkillInterruptInfo
			{
				executionPoint = m_recordExecutionPoint,
				sequence = m_recordSystemInfos.get_Item(m_Id).recordData.Count,
				frameCount = m_curRecordFrame,
				inputEventType = args.inputControlType,
				dir = args.direction,
				skillEventType = args.type,
				type = EIRecordValueType.SkillInterrupt
			};
			AddPositionedRecord(frameInputSkillInterruptInfo);
		}
	}

	public void OnSkillInterrupt(PlayerEntity sourcePlayer, EInputEventType inputEventType, ESkillEventType skillEventType, Vector2 dir)
	{
		if (CanRecordSource(sourcePlayer))
		{
			FrameInputSkillInterruptInfo frameInputSkillInterruptInfo = new FrameInputSkillInterruptInfo
			{
				executionPoint = m_recordExecutionPoint,
				sequence = m_recordSystemInfos.get_Item(m_Id).recordData.Count,
				frameCount = m_curRecordFrame,
				inputEventType = inputEventType,
				dir = dir,
				skillEventType = skillEventType,
				type = EIRecordValueType.SkillInterrupt
			};
			AddPositionedRecord(frameInputSkillInterruptInfo);
		}
	}

	public void OnJump(PlayerEntity sourcePlayer, bool isDouble)
	{
		if (CanRecordSource(sourcePlayer))
		{
			FrameInputJumpInfo frameInputJumpInfo = new FrameInputJumpInfo
			{
				executionPoint = m_recordExecutionPoint,
				sequence = m_recordSystemInfos.get_Item(m_Id).recordData.Count,
				frameCount = m_curRecordFrame,
				isDoubleJump = isDouble,
				jumpLateralSpeed = m_controlEntity.data.characterControlProperty.jumpLateralSpeed,
				type = EIRecordValueType.Jump
			};
			AddPositionedRecord(frameInputJumpInfo);
		}
	}

	public void OnWalkSwitch(PlayerEntity sourcePlayer, bool onWalk)
	{
		if (CanRecordSource(sourcePlayer))
		{
			FrameInputWalkInfo frameInputWalkInfo = new FrameInputWalkInfo
			{
				executionPoint = m_recordExecutionPoint,
				sequence = m_recordSystemInfos.get_Item(m_Id).recordData.Count,
				frameCount = m_curRecordFrame,
				onWalk = onWalk,
				type = EIRecordValueType.WalkSwitch
			};
			AddPositionedRecord(frameInputWalkInfo);
		}
	}

	public void OnStateUpdate(MyVector2 playerMoveAxis, Vector3 cameraForward)
	{
		if (m_recording)
		{
			FrameStateUpdateInfo frameStateUpdateInfo = new FrameStateUpdateInfo
			{
				executionPoint = new ReplayExecutionPoint
				{
					type = ReplayExecutionPointType.StateInput
				},
				sequence = m_recordSystemInfos.get_Item(m_Id).recordData.Count,
				frameCount = m_curRecordFrame,
				playerMoveAxis = playerMoveAxis,
				cameraForward = cameraForward,
				type = EIRecordValueType.StateUpdate
			};
			AddPositionedRecord(frameStateUpdateInfo);
		}
	}

	public void ClearRecordInfo(int id)
	{
		if ((!m_recording || m_Id != id) && m_recordSystemInfos.ContainsKey(id))
		{
			ClassManager.Free(m_recordSystemInfos.get_Item(id));
			m_recordSystemInfos.Remove(id);
		}
	}

	public override void Update()
	{
		if (m_controlMode == BaseData.ControlMode.RecordControl)
		{
			float num = 1f / (float)fixedFrameCount;
			m_remainTime += TimeManager.globalDeltaTime;
			int num2 = Mathf.FloorToInt(m_remainTime / num);
			CinemachineCore.UniformDeltaTimeOverride = (float)num2 * num;
			m_remainTime -= (float)num2 * num;
			for (int i = 0; i < num2; i++)
			{
				recordGlobalTime += num;
				if (m_playerEntity.IsValid())
				{
					m_playerEntity.data.controlDeltaTime = num;
					m_playerEntity.OnUpdate();
				}
				OnStateUpdate(m_playerEntity.data.playerMoveAxis, CameraManager.mainCamera.transform.forward);
				if (m_controlEntity.IsValid())
				{
					m_controlEntity.data.controlDeltaTime = num;
					m_controlEntity.OnUpdate();
					m_controlEntity.OnUpdateStateConditionsParallel();
					m_controlEntity.ForceChangeStateParallelWithCanTransition();
					m_controlEntity.OnLateUpdate();
				}
				SampleRoute(replay: false, m_Id, m_controlEntity);
				m_curRecordFrame++;
				m_recordPointOccurrences.Clear();
			}
		}
		if (m_controlMode == BaseData.ControlMode.ReplayControl)
		{
			float num3 = 1f / (float)fixedFrameCount;
			m_replayTime += TimeManager.globalDeltaTime;
			int num4 = Mathf.FloorToInt(m_replayTime / num3);
			m_replayTime -= (float)num4 * num3;
			int count = m_startReplayInfoList.Count;
			for (int j = 0; j < count; j++)
			{
				if (m_startReplayInfoList.get_Item(j).cooldownActive)
				{
					m_replayInfoList.Add(m_startReplayInfoList.get_Item(j));
				}
			}
			m_startReplayInfoList.Clear();
			for (int k = 0; k < num4; k++)
			{
				m_replayTempList.Clear();
				int count2 = m_replayInfoList.Count;
				for (int l = 0; l < count2 && l < m_replayInfoList.Count; l++)
				{
					ReplayInfo replay = m_replayInfoList.get_Item(l);
					if (!replay.cooldownActive || !m_replayInfoDict.TryGetValue(replay.replayId, out var value))
					{
						continue;
					}
					BeginReplayFrame(l, value);
					try
					{
						if (replay.playerEntity.IsValid())
						{
							replay.playerEntity.data.controlDeltaTime = num3;
							List<FrameOperaRecordInfo> value2;
							if (value.useExecutionPoints)
							{
								DispatchReplayPoint(default);
							}
							else if (value.replayData.TryGetValue(replay.currFrame, out value2))
							{
								foreach (FrameOperaRecordInfo item in value2)
								{
									switch (item.type)
									{
									case EIRecordValueType.SingleAxis:
									case EIRecordValueType.Axis:
									case EIRecordValueType.Bool:
									{
										ReplayInputKeyArgs replayInputKeyArgs = ClassManager.Get<ReplayInputKeyArgs>();
										replayInputKeyArgs.recordInfo = item;
										replay.playerEntity.Transmit(ETransmitType.ReplayInputKeyAction, replayInputKeyArgs);
										ClassManager.Free(replayInputKeyArgs);
										break;
									}
									case EIRecordValueType.SkillCast:
										PlaybackSkillCast(replay.playerEntity, replay.controlEntity, item);
										break;
									case EIRecordValueType.SkillInterrupt:
										PlaybackSkillInterrupt(replay.playerEntity, replay.controlEntity, item);
										break;
									case EIRecordValueType.Jump:
										PlaybackJump(replay.playerEntity, replay.controlEntity, item);
										break;
									case EIRecordValueType.WalkSwitch:
										PlaybackWalkSwitch(replay.playerEntity, replay.controlEntity, item);
										break;
									}
								}
							}
						}
						if (!activeReplay.cooldownActive)
						{
							continue;
						}
						replay.recordGlobalTime += num3;
						m_replayInfoList.set_Item(l, replay);
						recordGlobalTime = replay.recordGlobalTime;
						if (replay.playerEntity.IsValid())
						{
							replay.playerEntity.OnUpdate();
						}
						if (replay.controlEntity.IsValid())
						{
							replay.controlEntity.data.controlDeltaTime = num3;
							List<FrameOperaRecordInfo> value3;
							if (value.useExecutionPoints)
							{
								DispatchReplayPoint(new ReplayExecutionPoint
								{
									type = ReplayExecutionPointType.StateInput
								});
							}
							else if (value.replayData.TryGetValue(replay.currFrame, out value3))
							{
								foreach (FrameOperaRecordInfo item2 in value3)
								{
									if (item2.type == EIRecordValueType.StateUpdate)
									{
										PlaybackStateUpdateValue(replay.playerEntity, replay.controlEntity, item2);
									}
								}
							}
							replay.controlEntity.OnUpdate();
							replay.controlEntity.OnUpdateStateConditionsParallel();
							replay.controlEntity.ForceChangeStateParallelWithCanTransition();
							replay.controlEntity.OnLateUpdate();
						}
						SampleRoute(replay: true, replay.playerEntity.data.entityId, replay.controlEntity);
						if (!activeReplay.cooldownActive)
						{
							continue;
						}
						replay.currFrame++;
						m_replayInfoList.set_Item(l, replay);
						if (replay.currFrame >= value.totalFrame)
						{
							EndReplayCooldown(ref replay);
							m_replayInfoList.set_Item(l, replay);
							EndReplayFrame();
							if (replay.controlEntity != null && replay.controlEntity.handler != null)
							{
								replay.controlEntity.handler.onOperaReplayEndHandler?.Invoke();
							}
						}
						else
						{
							m_replayTempList.Add(replay);
						}
					}
					finally
					{
						EndReplayFrame();
					}
				}
				m_replayInfoList.Clear();
				foreach (ReplayInfo replayTemp in m_replayTempList)
				{
					if (replayTemp.cooldownActive)
					{
						m_replayInfoList.Add(replayTemp);
					}
				}
				m_replayTempList.Clear();
			}
		}
		DrawRoutes();
	}

	private void PlaybackSkillCast(PlayerEntity playerEntity, Entity controlEntity, FrameOperaRecordInfo info)
	{
		if (!(info is FrameInputSkillCastInfo frameInputSkillCastInfo))
		{
			return;
		}
		if (playerEntity == null || !playerEntity.IsValid() || controlEntity == null || !controlEntity.IsValid())
		{
			return;
		}
		using SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
		skillTransmitArgs.slot = frameInputSkillCastInfo.slot;
		skillTransmitArgs.direction = ReplayWorldDirection(controlEntity, frameInputSkillCastInfo.dir);
		skillTransmitArgs.skillId = frameInputSkillCastInfo.skillId;
		controlEntity.Transmit(ETransmitType.SkillStart, skillTransmitArgs);
	}

	private void PlaybackWalkSwitch(PlayerEntity playerEntity, Entity controlEntity, FrameOperaRecordInfo info)
	{
		if (info is FrameInputWalkInfo frameInputWalkInfo && playerEntity != null && playerEntity.IsValid() && controlEntity != null && controlEntity.IsValid())
		{
			playerEntity.Transmit(ETransmitType.CastInput, null);
			WalkMoveUtility.ApplyWalkState(playerEntity, frameInputWalkInfo.onWalk);
		}
	}

	private void PlaybackJump(PlayerEntity playerEntity, Entity controlEntity, FrameOperaRecordInfo info)
	{
		if (!(info is FrameInputJumpInfo frameInputJumpInfo))
		{
			return;
		}
		if (playerEntity != null && playerEntity.IsValid() && controlEntity is AliveEntity aliveEntity && aliveEntity.IsValid())
		{
			aliveEntity.data.characterControlProperty.jumpLateralSpeed = frameInputJumpInfo.jumpLateralSpeed;
			if (frameInputJumpInfo.isDoubleJump)
			{
				controlEntity.state.SetTrigger(controlEntity.state.globalData.DoubleJump);
				controlEntity.Transmit(ETransmitType.Jump, null);
			}
			else
			{
				controlEntity.state.SetTrigger(controlEntity.state.globalData.Jump);
				controlEntity.Transmit(ETransmitType.Jump, null);
			}
		}
	}

	private void PlaybackSkillInterrupt(PlayerEntity playerEntity, Entity controlEntity, FrameOperaRecordInfo info)
	{
		if (!(info is FrameInputSkillInterruptInfo frameInputSkillInterruptInfo))
		{
			return;
		}
		if (playerEntity == null || !playerEntity.IsValid() || controlEntity == null || !controlEntity.IsValid())
		{
			return;
		}
		using SkillEventTransmitArgs skillEventTransmitArgs = ClassManager.Get<SkillEventTransmitArgs>();
		skillEventTransmitArgs.inputControlType = frameInputSkillInterruptInfo.inputEventType;
		skillEventTransmitArgs.type = frameInputSkillInterruptInfo.skillEventType;
		skillEventTransmitArgs.direction = ReplayWorldDirection(controlEntity, frameInputSkillInterruptInfo.dir);
		controlEntity.Transmit(ETransmitType.SkillEvent, skillEventTransmitArgs);
	}

	private void PlaybackStateUpdateValue(PlayerEntity playerEntity, Entity controlEntity, FrameOperaRecordInfo info)
	{
		if (info is FrameStateUpdateInfo frameStateUpdateInfo)
		{
			if (playerEntity != null && playerEntity.IsValid() && controlEntity != null && controlEntity.IsValid())
			{
				playerEntity.data.SetPlayerMoveAxis(frameStateUpdateInfo.playerMoveAxis);
				controlEntity.state.globalData.recordCameraValue = ReplayWorldRotation(controlEntity) * frameStateUpdateInfo.cameraForward;
			}
		}
	}

	private Quaternion ReplayWorldRotation(Entity entity)
	{
		if (!m_replayFrameActive || entity != activeReplay.controlEntity)
		{
			return Quaternion.identity;
		}
		return activeReplay.replayRotation;
	}

	private Vector2 ReplayWorldDirection(Entity entity, Vector2 direction)
	{
		Vector3 vector = ReplayWorldRotation(entity) * new Vector3(direction.x, 0f, direction.y);
		return new Vector2(vector.x, vector.z);
	}

	public override void LateFixedUpdate()
	{
		if (m_updateCount <= 0)
		{
			return;
		}
		for (int i = 0; i < m_updateCount; i++)
		{
			if (m_playerEntity.IsValid())
			{
				m_playerEntity.OnLateFixedUpdate();
			}
			if (m_controlEntity.IsValid())
			{
				m_controlEntity.OnLateFixedUpdate();
			}
		}
	}

	public override void Reset()
	{
		if (m_recording)
		{
			StopRecord(isSave: false);
		}
		EndReplayCooldown(m_startReplayInfoList, null);
		EndReplayCooldown(m_replayInfoList, null);
		m_startReplayInfoList.Clear();
		m_replayInfoList.Clear();
		m_replayTempList.Clear();
		recordGlobalTime = 0f;
		m_controlMode = BaseData.ControlMode.NormalControl;
		base.Reset();
		m_remainTime = 0f;
		m_recording = false;
		m_lastRecordTime = 0f;
		m_startTime = 0f;
		m_Id = 0;
		m_recordExecutionPoint = default;
		m_recordPointOccurrences.Clear();
		EndReplayFrame();
		foreach (KeyValuePair<int, OperaRecordInfo> recordSystemInfo in m_recordSystemInfos)
		{
			ClassManager.Free(recordSystemInfo.Value);
		}
		m_recordSystemInfos.Clear();
	}
}
