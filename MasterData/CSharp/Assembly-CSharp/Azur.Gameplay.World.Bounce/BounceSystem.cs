using System;
using System.Collections.Generic;
using Azur.Gameplay.FunctionModuleForbid;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Args;
using Runtime.Collision;
using UnityEngine;
using UnityEngine.Playables;

namespace Azur.Gameplay.World.Bounce;

public class BounceSystem : ISystem, IClass, IUpdate
{
	private const float DEFAULT_BOUNCE_HEIGHT = 1f;

	private const float DEFAULT_BOUNCE_GRAVITY = 1f;

	private const float DEFAULT_COOLDOWN_TIME = 1f;

	private const float BOUNCE_DELAY_SECONDS = 0.25f;

	private const string PLAYABLE_NAME = "[Playable0]";

	private EntityHandle m_EntityHandle;

	private float m_BounceHeight = 1f;

	private float m_BounceGravity = 1f;

	private float m_CooldownTime = 1f;

	private Vector3 m_EndPos;

	private bool m_IsRelativeEndPos;

	private bool m_IsProcessing;

	private float m_CurrentCooldown;

	private Action<ICollisionProbe> m_OnCollisionProbeEnter;

	private ICollider m_RegisteredICollider;

	private readonly List<PlayableDirector> m_PlayableDirectors = new List<PlayableDirector>();

	private bool m_PendingBounce;

	private float m_PendingDelay;

	private EntityHandle m_PendingTarget;

	private Vector3 m_PendingEndPos;

	private bool m_JumpFinished;

	private const int JUMP_ELEMENT_ID = 50025;

	public string className { get; set; } = "BounceSystem";

	public bool isUpdateFrameAble { get; } = true;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public bool staticBeforeUpdateCondition => false;

	public bool staticLateUpdateCondition => false;

	public async UniTask Initialize(EntityHandle entity)
	{
		m_EntityHandle = entity;
		if (m_EntityHandle == null || !m_EntityHandle.IsValid())
		{
			MJLog.LogError("[BounceSystem] 初始化失败, 传入了一个 InvalidEntityHandle");
			return;
		}
		if (!TryGetWorldItemEntity(out var worldItemEntity))
		{
			MJLog.LogError("[BounceSystem] 初始化失败, 并非 WorldItemEntity");
			return;
		}
		ReadSpawnerParams(worldItemEntity);
		AlignToEndPos(worldItemEntity);
		if (m_OnCollisionProbeEnter == null)
		{
			m_OnCollisionProbeEnter = OnHeroEnterRange;
		}
		if (worldItemEntity.model is ICollider collider)
		{
			m_RegisteredICollider = collider;
			collider.AddCollisionProbeEnterHandler(null, isTrigger: true, ECollisionMask.Hero, m_OnCollisionProbeEnter);
			collider.AddCollisionProbeStayHandler(null, isTrigger: true, ECollisionMask.Hero, m_OnCollisionProbeEnter);
		}
	}

	public void OnReset()
	{
		if (m_RegisteredICollider != null && m_OnCollisionProbeEnter != null)
		{
			m_RegisteredICollider.RemoveCollisionProbeEnterHandler(null, ECollisionMask.Hero, m_OnCollisionProbeEnter);
			m_RegisteredICollider.RemoveCollisionProbeStayHandler(null, ECollisionMask.Hero, m_OnCollisionProbeEnter);
		}
		m_EntityHandle = null;
		m_RegisteredICollider = null;
		m_OnCollisionProbeEnter = null;
		m_IsProcessing = false;
		m_CurrentCooldown = 0f;
		m_PendingBounce = false;
		m_PendingDelay = 0f;
		m_PendingTarget = null;
		m_PendingEndPos = Vector3.zero;
		if (!m_JumpFinished)
		{
			EntityHandle pendingTarget = m_PendingTarget;
			pendingTarget.entity.state.ForceChangeState(EFsmStateType.Idle);
			AliveElementSystem.FreeElement(50025uL, pendingTarget.entity.data.entityId);
			AzurWorld.FunctionModuleForbidMgr.EndForbid(EForbidModuleType.SwitchHero);
		}
	}

	public void OnBeforeUpdate()
	{
	}

	public void OnUpdateDeltaTime(float deltaTime)
	{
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

	public void OnLateUpdate()
	{
	}

	private void ReadSpawnerParams(WorldItemEntity worldItemEntity)
	{
		TDWorldmap? mapData = null;
		if (worldItemEntity.data.worldMapId > 0)
		{
			mapData = TDWorldmapTable.GetData(worldItemEntity.data.worldMapId, worldItemEntity.data.worldId);
		}
		TDWorldSpawner spawnerData = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(worldItemEntity.data.spawnerId);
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
		MJLog.LogError("[BounceSystem] 解析 endPos 失败，格式应为 x|y|z，实际值: {0}", str);
		return Vector3.zero;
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
		if (targetEntity != null && targetEntity.IsValid() && TryGetWorldItemEntity(out var worldItemEntity) && !IsRiding(targetEntity))
		{
			AliveData data = targetEntity.GetData<AliveData>();
			if (data == null || !(data.skillSyncInfo?.curSkillId > 0))
			{
				Vector3 pendingEndPos = (m_IsRelativeEndPos ? (worldItemEntity.data.transform.position + m_EndPos) : m_EndPos);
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
				guideJumpStateArgs.callback = OnEndJump;
				pendingTarget.entity.state.globalData.SetGuideJumpStateArgs(guideJumpStateArgs);
				ClassManager.Free(guideJumpStateArgs);
				pendingTarget.entity.state.ForceChangeState(EFsmStateType.GuideJump);
				m_JumpFinished = false;
				AzurWorld.FunctionModuleForbidMgr.Forbid(EForbidModuleType.SwitchHero);
			}
		}
	}

	private void OnEndJump()
	{
		m_JumpFinished = true;
		AliveEntity aliveEntity = m_PendingTarget?.GetEntity<AliveEntity>();
		if (aliveEntity != null)
		{
			AliveElementSystem.FreeElement(50025uL, aliveEntity.data.entityId);
			AzurWorld.FunctionModuleForbidMgr.EndForbid(EForbidModuleType.SwitchHero);
		}
	}

	private bool TryGetWorldItemEntity(out WorldItemEntity worldItemEntity)
	{
		worldItemEntity = null;
		if (m_EntityHandle == null || !m_EntityHandle.IsValid())
		{
			return false;
		}
		worldItemEntity = m_EntityHandle.GetEntity<WorldItemEntity>();
		return worldItemEntity != null;
	}

	private void AlignToEndPos(WorldItemEntity worldItemEntity)
	{
		Vector3 vector = (m_IsRelativeEndPos ? (worldItemEntity.data.transform.position + m_EndPos) : m_EndPos) - worldItemEntity.data.transform.position;
		vector.y = 0f;
		if (vector.sqrMagnitude > 0.001f)
		{
			worldItemEntity.data.transform.rotation = Quaternion.LookRotation(vector.normalized);
		}
	}

	private void PlayTimeline()
	{
		if (m_EntityHandle != null && m_EntityHandle.IsValid() && m_EntityHandle.entity?.transform != null)
		{
			PlayableDirector playableDirector = null;
			if (GraphHelper.GetTimeLineDirector(m_EntityHandle, "[Playable0]", m_PlayableDirectors, ref playableDirector) && playableDirector != null)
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
}
