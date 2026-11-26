using System.Collections.Generic;
using Azur.Gameplay.FunctionModuleForbid;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Args;
using Runtime.Collision;
using UnityEngine;
using UnityEngine.Playables;

namespace Azur.Gameplay.Units.World;

public class BounceComponent : AzurUnitComponent, IWorldUnitInstanceLifeCycle, IUnitComponentWorldUpdate, IUnitBaseUpdate<IUnitComponentWorldUpdate>, IWorldUnitUpdateOwner
{
	private const float DEFAULT_BOUNCE_HEIGHT = 1f;

	private const float DEFAULT_BOUNCE_GRAVITY = 1f;

	private const float DEFAULT_COOLDOWN_TIME = 1f;

	private const float BOUNCE_DELAY_SECONDS = 0.25f;

	private const string PLAYABLE_NAME = "[Playable0]";

	private const int JUMP_ELEMENT_ID = 50025;

	private float m_BounceHeight = 1f;

	private float m_BounceGravity = 1f;

	private float m_CooldownTime = 1f;

	private Vector3 m_EndPos;

	private bool m_IsRelativeEndPos;

	private bool m_HasInstance;

	private bool m_Initialized;

	private bool m_IsProcessing;

	private float m_CurrentCooldown;

	private TriggerCallback m_RegisteredTriggerCallback;

	private readonly List<PlayableDirector> m_PlayableDirectors = new List<PlayableDirector>();

	private bool m_PendingBounce;

	private float m_PendingDelay;

	private EntityHandle m_PendingTarget;

	private Vector3 m_PendingEndPos;

	private EntityHandle m_JumpingTarget;

	private bool m_JumpFinished;

	public WorldUnit TargetUnit { get; private set; }

	bool IUnitComponentWorldUpdate.FollowOwnerUpdateLod => true;

	bool IUnitBaseUpdate<IUnitComponentWorldUpdate>.IsDirty
	{
		get
		{
			if (m_HasInstance)
			{
				if (m_Initialized && !m_PendingBounce)
				{
					return m_IsProcessing;
				}
				return true;
			}
			return false;
		}
	}

	protected override void OnCreate()
	{
		TargetUnit = m_Target as WorldUnit;
		m_HasInstance = false;
		ReadSpawnerParams();
	}

	protected override void OnDispose()
	{
		UnregisterDetector();
		TargetUnit = null;
		m_HasInstance = false;
		m_Initialized = false;
		m_IsProcessing = false;
		m_CurrentCooldown = 0f;
		m_RegisteredTriggerCallback = null;
		m_EndPos = Vector3.zero;
		m_IsRelativeEndPos = false;
		m_PendingBounce = false;
		m_PendingDelay = 0f;
		m_PendingTarget = null;
		m_PendingEndPos = Vector3.zero;
		if (!m_JumpFinished)
		{
			EntityHandle pendingTarget = m_PendingTarget;
			if (pendingTarget != null && pendingTarget.IsValid())
			{
				pendingTarget.entity.state.ForceChangeState(EFsmStateType.Idle);
				AliveElementSystem.FreeElement(50025uL, pendingTarget.entity.data.entityId);
			}
			AzurWorld.FunctionModuleForbidMgr.EndForbid(EForbidModuleType.SwitchHero);
		}
	}

	public void OnInstanceCreated(IWorldInstance instance)
	{
		m_HasInstance = true;
	}

	public void OnInstanceDestroy()
	{
		m_HasInstance = false;
		UnregisterDetector();
		m_Initialized = false;
		m_IsProcessing = false;
		m_CurrentCooldown = 0f;
		m_PendingBounce = false;
		m_PendingDelay = 0f;
		m_PendingTarget = null;
		m_PendingEndPos = Vector3.zero;
	}

	protected override void OnWorldUpdate(float deltaTime)
	{
		if (!m_Initialized)
		{
			TryInit();
		}
		if (m_PendingBounce)
		{
			m_PendingDelay -= deltaTime;
			if (m_PendingDelay <= 0f)
			{
				ExecutePendingBounce();
			}
		}
		if (m_IsProcessing)
		{
			m_CurrentCooldown -= deltaTime;
			if (m_CurrentCooldown <= 0f)
			{
				m_IsProcessing = false;
			}
		}
	}

	private void ReadSpawnerParams()
	{
		TDWorldmap? mapData;
		TDWorldSpawner spawnerData;
		if (TargetUnit != null)
		{
			mapData = null;
			if (TargetUnit.WorldMapId > 0)
			{
				mapData = TDWorldmapTable.GetData(TargetUnit.WorldMapId, AzurWorld.Instance.CurWorldId);
			}
			spawnerData = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(TargetUnit.SpawnerId);
			string text = GetExpandParam("endPos");
			if (!string.IsNullOrEmpty(text))
			{
				m_EndPos = ParseVector3(text);
			}
			string text2 = GetExpandParam("isRelative");
			m_IsRelativeEndPos = text2 == "1";
			string text3 = GetExpandParam("height");
			if (!string.IsNullOrEmpty(text3) && float.TryParse(text3, out var result))
			{
				m_BounceHeight = result;
			}
			string text4 = GetExpandParam("g");
			if (!string.IsNullOrEmpty(text4) && float.TryParse(text4, out var result2))
			{
				m_BounceGravity = result2;
			}
			string text5 = GetExpandParam("cooldown");
			if (!string.IsNullOrEmpty(text5) && float.TryParse(text5, out var result3))
			{
				m_CooldownTime = Mathf.Max(0.1f, result3);
			}
		}
		string GetExpandParam(string key)
		{
			if (mapData.HasValue)
			{
				TDWorldmap value = mapData.Value;
				if (value.expandParams != null && value.expandParams.TryGetValue(key, out var value2) && !string.IsNullOrEmpty(value2))
				{
					return value2;
				}
			}
			if (!(spawnerData == null))
			{
				return spawnerData.GetExpandParam(key);
			}
			return string.Empty;
		}
	}

	private static Vector3 ParseVector3(string str)
	{
		string[] array = str.Split(',');
		if (array.Length >= 3 && float.TryParse(array[0], out var result) && float.TryParse(array[1], out var result2) && float.TryParse(array[2], out var result3))
		{
			return new Vector3(result, result2, result3);
		}
		MJLog.LogError("[BounceComponent] 解析 endPos 失败，格式应为 x,y,z，实际值: {0}", str);
		return Vector3.zero;
	}

	private void TryInit()
	{
		if (m_Initialized || TargetUnit == null)
		{
			return;
		}
		IWorldInstance worldInstance = TargetUnit.WorldInstance;
		if (worldInstance == null)
		{
			return;
		}
		ItemModelControl itemModelControl = null;
		if (worldInstance is WorldInstance worldInstance2)
		{
			itemModelControl = worldInstance2.GetComponent<ItemModelControl>();
		}
		else if (worldInstance is WorldItemEntity worldItemEntity)
		{
			itemModelControl = worldItemEntity.model as ItemModelControl;
		}
		if (itemModelControl == null)
		{
			return;
		}
		foreach (TriggerCallback triggerCallback in itemModelControl.triggerCallbacks)
		{
			if (!(triggerCallback == null) && !(triggerCallback.collider == null) && triggerCallback.collider.isTrigger)
			{
				m_RegisteredTriggerCallback = triggerCallback;
				triggerCallback.AddCollisionProbeEnter(ECollisionMask.Hero, isTrigger: true, OnHeroEnterRange);
				triggerCallback.AddCollisionProbeStay(ECollisionMask.Hero, isTrigger: true, OnHeroEnterRange);
				m_Initialized = true;
				AlignToEndPos();
				break;
			}
		}
	}

	private void UnregisterDetector()
	{
		if (m_RegisteredTriggerCallback != null)
		{
			m_RegisteredTriggerCallback.RemoveCollisionProbeEnter(ECollisionMask.Hero, OnHeroEnterRange);
			m_RegisteredTriggerCallback.RemoveCollisionProbeStay(ECollisionMask.Hero, OnHeroEnterRange);
			m_RegisteredTriggerCallback = null;
		}
	}

	private void AlignToEndPos()
	{
		if (TargetUnit != null)
		{
			Vector3 currentPos = TargetUnit.GetCurrentPos();
			Vector3 vector = (m_IsRelativeEndPos ? (currentPos + m_EndPos) : m_EndPos) - currentPos;
			vector.y = 0f;
			if (vector.sqrMagnitude > 0.001f)
			{
				TargetUnit.SetCurrentRot(Quaternion.LookRotation(vector.normalized));
			}
		}
	}

	private void OnHeroEnterRange(ICollisionProbe probe)
	{
		if (m_IsProcessing || (probe.kMask & (ECollisionMask)0xC) == 0 || !(probe is IEntityCollisionProbe { entityHandle: { } entityHandle }) || !entityHandle.IsValid())
		{
			return;
		}
		EFsmStateType? eFsmStateType = entityHandle.entity.state?.GetCurrentStateType();
		if (eFsmStateType != EFsmStateType.GuideJump && !IsRidingState(eFsmStateType))
		{
			AliveData data = entityHandle.GetData<AliveData>();
			if (data == null || !(data.skillSyncInfo?.curSkillId > 0))
			{
				TriggerBounce(entityHandle);
			}
		}
	}

	private void TriggerBounce(EntityHandle targetEntity)
	{
		if (targetEntity != null && targetEntity.IsValid() && TargetUnit != null && !IsRiding(targetEntity))
		{
			AliveData data = targetEntity.GetData<AliveData>();
			if (data == null || !(data.skillSyncInfo?.curSkillId > 0))
			{
				Vector3 currentPos = TargetUnit.GetCurrentPos();
				Vector3 pendingEndPos = (m_IsRelativeEndPos ? (currentPos + m_EndPos) : m_EndPos);
				PlayTimeline();
				m_IsProcessing = true;
				m_CurrentCooldown = m_CooldownTime;
				m_PendingBounce = true;
				m_PendingDelay = 0.25f;
				m_PendingTarget = targetEntity;
				m_PendingEndPos = pendingEndPos;
			}
		}
	}

	private void ExecutePendingBounce()
	{
		EntityHandle pendingTarget = m_PendingTarget;
		Vector3 pendingEndPos = m_PendingEndPos;
		m_PendingBounce = false;
		m_PendingDelay = 0f;
		m_PendingTarget = null;
		m_PendingEndPos = Vector3.zero;
		if (pendingTarget == null || !pendingTarget.IsValid() || pendingTarget.entity?.state == null)
		{
			return;
		}
		EFsmStateType currentStateType = pendingTarget.entity.state.GetCurrentStateType();
		if (currentStateType != EFsmStateType.GuideJump && !IsRidingState(currentStateType))
		{
			AliveData data = pendingTarget.GetData<AliveData>();
			if (data == null || !(data.skillSyncInfo?.curSkillId > 0))
			{
				GuideJumpStateArgs guideJumpStateArgs = ClassManager.Get<GuideJumpStateArgs>();
				guideJumpStateArgs.startPos = pendingTarget.entity.transform.position;
				guideJumpStateArgs.endPos = pendingEndPos;
				guideJumpStateArgs.landHeight = m_BounceHeight;
				guideJumpStateArgs.gravity = m_BounceGravity;
				guideJumpStateArgs.callback = OnJumpFinish;
				pendingTarget.entity.state.globalData.SetGuideJumpStateArgs(guideJumpStateArgs);
				ClassManager.Free(guideJumpStateArgs);
				pendingTarget.entity.state.ForceChangeState(EFsmStateType.GuideJump);
				m_JumpingTarget = pendingTarget;
				AzurWorld.FunctionModuleForbidMgr.Forbid(EForbidModuleType.SwitchHero);
			}
		}
	}

	private void OnJumpFinish()
	{
		AliveEntity aliveEntity = m_JumpingTarget?.GetEntity<AliveEntity>();
		if (aliveEntity != null)
		{
			AliveElementSystem.FreeElement(50025uL, aliveEntity.data.entityId);
			m_JumpingTarget = null;
			AzurWorld.FunctionModuleForbidMgr.EndForbid(EForbidModuleType.SwitchHero);
		}
	}

	public void PlayTimeline()
	{
		if (TargetUnit == null)
		{
			return;
		}
		int num = TargetUnit.TryGetEntityId();
		if (num <= 0)
		{
			return;
		}
		EntityHandle entity = EntityManager.GetEntity(num);
		if (entity != null && entity.IsValid() && entity.entity?.transform != null)
		{
			PlayableDirector playableDirector = null;
			if (GraphHelper.GetTimeLineDirector(entity, "[Playable0]", m_PlayableDirectors, ref playableDirector) && playableDirector != null)
			{
				playableDirector.Stop();
				playableDirector.time = 0.0;
				playableDirector.Play();
			}
		}
	}

	private static bool IsRiding(EntityHandle entity)
	{
		if (entity == null || !entity.IsValid())
		{
			return false;
		}
		return IsRidingState(entity.entity?.state?.GetCurrentStateType());
	}

	private static bool IsRidingState(EFsmStateType? state)
	{
		if (!state.HasValue)
		{
			return false;
		}
		EFsmStateType value = state.Value;
		if (value == EFsmStateType.Ride || (uint)(value - 68) <= 3u || value == EFsmStateType.RideOnW)
		{
			return true;
		}
		return false;
	}

	UnitUpdateBucketConfig IUnitBaseUpdate<IUnitComponentWorldUpdate>.GetUpdateBucketConfig()
	{
		return UnitUpdateBucketConfig.CreateEveryFrame(shouldCheckDirty: true, accumulateDeltaTimeWhenLodSkipped: true);
	}

	void IUnitBaseUpdate<IUnitComponentWorldUpdate>.Update(in UpdateContext context)
	{
		OnWorldUpdate(context.deltaTime);
	}
}
