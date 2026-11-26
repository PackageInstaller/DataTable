using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Asset;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.Bowling;

internal sealed class BowlingTrajectoryPreview_MineDungeon
{
	private const string LinePrefabPath = "Effect/World/Puzzle/pre_500084_sighting_line.prefab";

	private const float NormalWidthScale = 0.5f;

	private const float ChargeDuration = 1f;

	private const int DefaultLaunchSkillId = 31005650;

	private readonly List<GameObject> m_LineRoots = new List<GameObject>(2);

	private readonly List<Vector3> m_LineBaseScales = new List<Vector3>(2);

	private readonly List<(Vector3 start, Vector3 end)> m_SegmentBuffer = new List<(Vector3, Vector3)>(2);

	private float m_InitialLength = 10f;

	private float m_TotalLength = 20f;

	private int m_ReboundCount = 1;

	private int m_LaunchSkillId = 31005650;

	private bool m_HasMoveConfig;

	private float m_MaxMoveDistance;

	private float m_MoveSpeed;

	private float m_ReboundLossMoveDistance;

	private float m_ReboundLossSpeed;

	private int m_MaxReboundCount;

	private int m_MoveFrameCount;

	private float m_ChargeElapsed;

	private bool m_IsCharging;

	private bool m_IsVisible;

	private AssetOperation m_AssetOperation;

	private GameObject m_Prefab;

	private Transform m_Parent;

	public void SetConfig(int initialLength, int totalLength, int reboundCount, int launchSkillId = 31005650)
	{
		m_InitialLength = Mathf.Max(0, initialLength);
		m_TotalLength = Mathf.Max(0, totalLength);
		m_ReboundCount = Mathf.Max(0, reboundCount);
		m_LaunchSkillId = launchSkillId;
		m_HasMoveConfig = false;
	}

	public void Start(bool visible = true)
	{
		Dispose();
		m_IsVisible = visible;
		AliveEntity aliveEntity = EntityManager.ControllingEntity?.entity as AliveEntity;
		if (!(aliveEntity?.characterMovement == null))
		{
			m_HasMoveConfig = TryGetMoveConfig();
			if (m_HasMoveConfig)
			{
				m_Parent = aliveEntity.data.transform.GetRawTransform();
				m_AssetOperation = AssetManager.Instance.LoadAssetAsync<GameObject>("Effect/World/Puzzle/pre_500084_sighting_line.prefab", EAssetOperationModule.World, OnPrefabLoaded);
			}
		}
	}

	public void Show()
	{
		m_IsVisible = true;
		m_ChargeElapsed = 0f;
		for (int i = 0; i < m_LineRoots.Count; i++)
		{
			GameObject gameObject = m_LineRoots.get_Item(i);
			if (gameObject != null)
			{
				gameObject.SetActive(value: true);
			}
		}
		UpdatePreview();
	}

	public void Hide()
	{
		m_IsVisible = false;
		for (int i = 0; i < m_LineRoots.Count; i++)
		{
			GameObject gameObject = m_LineRoots.get_Item(i);
			if (gameObject != null)
			{
				gameObject.SetActive(value: false);
			}
		}
	}

	public void SetCharging(bool isCharging)
	{
		m_IsCharging = isCharging;
		m_ChargeElapsed = 0f;
	}

	public void Update(float deltaTime)
	{
		if (m_IsVisible)
		{
			if (m_IsCharging)
			{
				m_ChargeElapsed = Mathf.Min(m_ChargeElapsed + deltaTime, 1f);
			}
			UpdatePreview();
		}
	}

	public void Dispose()
	{
		m_IsVisible = false;
		m_IsCharging = false;
		m_ChargeElapsed = 0f;
		m_Prefab = null;
		m_Parent = null;
		m_HasMoveConfig = false;
		for (int i = 0; i < m_LineRoots.Count; i++)
		{
			GameObject gameObject = m_LineRoots.get_Item(i);
			if (!(gameObject == null))
			{
				if (Application.isPlaying)
				{
					Object.Destroy(gameObject);
				}
				else
				{
					Object.DestroyImmediate(gameObject);
				}
			}
		}
		m_LineRoots.Clear();
		m_LineBaseScales.Clear();
		m_SegmentBuffer.Clear();
		if (m_AssetOperation.IsValid)
		{
			m_AssetOperation.Dispose();
		}
		m_AssetOperation = default;
	}

	private void OnPrefabLoaded(AssetOperation operation)
	{
		if (operation.Success)
		{
			m_Prefab = operation.GetAsset<GameObject>();
			if (m_Prefab != null)
			{
				UpdatePreview();
			}
		}
	}

	private void UpdatePreview()
	{
		if (!m_IsVisible || m_Prefab == null || !m_HasMoveConfig)
		{
			return;
		}
		AliveEntity aliveEntity = EntityManager.ControllingEntity?.entity as AliveEntity;
		CharacterMovement characterMovement = aliveEntity?.characterMovement;
		if (characterMovement == null)
		{
			return;
		}
		float num = characterMovement.height * 0.5f;
		float radius = characterMovement.radius;
		float capsuleOffset = num - radius;
		float num2 = (m_IsCharging ? ((float)aliveEntity.data.skillSyncInfo.chargingValue) : 1f);
		SimulateTrajectorySegments(characterMovement.worldCenter, aliveEntity.transform.forward, capsuleOffset, radius, m_MaxMoveDistance * num2, m_SegmentBuffer);
		Transform rawTransform = aliveEntity.data.transform.GetRawTransform();
		if (rawTransform != m_Parent)
		{
			m_Parent = rawTransform;
			for (int i = 0; i < m_LineRoots.Count; i++)
			{
				GameObject gameObject = m_LineRoots.get_Item(i);
				if (gameObject != null)
				{
					gameObject.transform.SetParent(rawTransform);
				}
			}
		}
		int count = m_SegmentBuffer.Count;
		while (m_LineRoots.Count < count && rawTransform != null)
		{
			(Vector3, Vector3) tuple = m_SegmentBuffer.get_Item(m_LineRoots.Count);
			CreateLine(rawTransform, count, m_LineRoots.Count, tuple.Item1, tuple.Item2);
		}
		while (m_LineRoots.Count > count)
		{
			int index = m_LineRoots.Count - 1;
			GameObject gameObject2 = m_LineRoots.get_Item(index);
			if (gameObject2 != null)
			{
				Object.Destroy(gameObject2);
			}
			m_LineRoots.RemoveAt(index);
			m_LineBaseScales.RemoveAt(index);
		}
		float widthScale = GetWidthScale();
		for (int j = 0; j < count; j++)
		{
			GameObject gameObject3 = m_LineRoots.get_Item(j);
			if (!(gameObject3 == null))
			{
				(Vector3, Vector3) tuple2 = m_SegmentBuffer.get_Item(j);
				ApplyTransform(gameObject3.transform, m_LineBaseScales.get_Item(j), tuple2.Item1, tuple2.Item2, widthScale);
			}
		}
	}

	private float GetWidthScale()
	{
		if (!m_IsCharging)
		{
			return 0.5f;
		}
		float t = Mathf.Clamp01(m_ChargeElapsed / 1f);
		return Mathf.Lerp(0.5f, 1f, t);
	}

	private void CreateLine(Transform parent, int segmentCount, int index, Vector3 start, Vector3 end)
	{
		GameObject gameObject = Object.Instantiate(m_Prefab, parent);
		string name;
		if (segmentCount == 1)
		{
			name = "BowlingTrajectoryPreview_MineDungeon_Line_1";
		}
		else
		{
			name = ((index == 0) ? "BowlingTrajectoryPreview_MineDungeon_Line_1" : "BowlingTrajectoryPreview_MineDungeon_Line_2");
		}
		gameObject.name = name;
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localRotation = Quaternion.identity;
		gameObject.transform.localScale = Vector3.one;
		gameObject.SetActive(value: true);
		Vector3 localScale = gameObject.transform.localScale;
		ApplyTransform(gameObject.transform, localScale, start, end, GetWidthScale());
		m_LineRoots.Add(gameObject);
		m_LineBaseScales.Add(localScale);
	}

	private void ApplyTransform(Transform target, Vector3 baseScale, Vector3 start, Vector3 end, float widthScale)
	{
		if (!(target == null))
		{
			Vector3 vector = end - start;
			if (vector.sqrMagnitude <= 0.0001f)
			{
				target.position = start;
				target.localScale = baseScale;
				return;
			}
			target.position = start;
			target.rotation = Quaternion.LookRotation(vector.normalized, Vector3.up);
			Vector3 localScale = baseScale;
			localScale.x *= widthScale;
			localScale.z = Mathf.Max(0.001f, vector.magnitude);
			target.localScale = localScale;
		}
	}

	private bool TryGetMoveConfig()
	{
		ConfigSkillControlConfig skillControlConfig = SkillConfigManager.GetSkillControlConfig(m_LaunchSkillId);
		if (!skillControlConfig.isValidConfig)
		{
			return false;
		}
		foreach (ConfigSkillPlayerData skillPlayer in skillControlConfig.skillControlData.skillPlayers)
		{
			foreach (ConfigBehaviorlineTrackControlData item in skillPlayer.skillTrackDatas.AsRealConfigArray<ConfigBehaviorlineTrackControlData>())
			{
				if (item == null || item.mute || (item.multiplayerDisabled && AzurWorld.Instance.IsMulitPlayerOnlineMode))
				{
					continue;
				}
				foreach (ConfigBehaviorlineControlData item2 in item.behaviorlineControl)
				{
					foreach (IConfigSkillBehaviorData item3 in item2.behaviorList.AsInterfaceArray<IConfigSkillBehaviorData>())
					{
						if (item3 is ConfigTranslateBehaviorV2Data { type: TranslateBehaviorV2Data.ETranslateType.DuangDuangDuangMove } configTranslateBehaviorV2Data)
						{
							m_MaxMoveDistance = configTranslateBehaviorV2Data.maxDistance;
							m_MoveSpeed = configTranslateBehaviorV2Data.moveSpeed;
							m_ReboundLossMoveDistance = configTranslateBehaviorV2Data.reboundLossMoveDistance;
							m_ReboundLossSpeed = configTranslateBehaviorV2Data.reboundLossSpeed;
							m_MaxReboundCount = configTranslateBehaviorV2Data.maxReboundCount;
							m_MoveFrameCount = configTranslateBehaviorV2Data.frameCount;
							return true;
						}
					}
				}
			}
		}
		return false;
	}

	private void SimulateTrajectorySegments(Vector3 startPosition, Vector3 startDirection, float capsuleOffset, float radius, float moveDistance, List<(Vector3 start, Vector3 end)> segments)
	{
		segments.Clear();
		Vector3 vector = startPosition;
		Vector3 normalized = startDirection.normalized;
		float num = moveDistance;
		float num2 = m_MoveSpeed;
		int num3 = m_MaxReboundCount;
		int num4 = m_MoveFrameCount;
		CapsuleRaycast capsuleRaycast = new CapsuleRaycast
		{
			radius = radius
		};
		float fixedDeltaTime = TimeManager.fixedDeltaTime;
		int num5 = 0;
		Vector3 item = vector;
		float num6 = 0f;
		float num7 = 0f;
		if (fixedDeltaTime <= 0f || m_InitialLength <= 0f || m_TotalLength <= 0f)
		{
			return;
		}
		while (num4 > 1 && num > 0f && num2 > 0f && (num3 == -1 || num3 > 0))
		{
			num4--;
			float num8 = Mathf.Min(num2 * fixedDeltaTime, num);
			num -= num8;
			capsuleRaycast.center = vector;
			capsuleRaycast.point1 = vector + capsuleOffset * Vector3.down;
			capsuleRaycast.point2 = vector + capsuleOffset * Vector3.up;
			List<CollisionInfo> list = CollisionManager.CapsuleCast(capsuleRaycast, CollisionFilter.DEFAULT, normalized, num8, 512);
			bool flag = false;
			Vector3 zero = Vector3.zero;
			for (int num9 = list.Count - 1; num9 >= 0; num9--)
			{
				CollisionInfo collisionInfo = list.get_Item(num9);
				if (collisionInfo.entity.entity is AliveEntity aliveEntity)
				{
					CollisionSoundTag collisionSoundTag = aliveEntity.model.Get<CollisionSoundTag>();
					if (!(collisionSoundTag == null) && collisionSoundTag.colliderType == EColliderDefinitionType.ReboundObstacle)
					{
						flag = true;
						zero += Vector3.ProjectOnPlane(collisionInfo.normal, Vector3.up);
					}
				}
			}
			if (flag)
			{
				if (num6 > 0f)
				{
					segments.Add((item, vector));
				}
				if (num5 >= m_ReboundCount)
				{
					return;
				}
				num5++;
				item = vector;
				num6 = 0f;
				if (zero.sqrMagnitude > 0.001f)
				{
					normalized = Vector3.Reflect(normalized, zero.normalized).normalized;
				}
				num -= m_ReboundLossMoveDistance;
				num2 -= m_ReboundLossSpeed;
				if (num3 > 0)
				{
					num3--;
				}
			}
			float num10 = Mathf.Min(num8, Mathf.Min(m_InitialLength - num6, m_TotalLength - num7));
			vector += normalized * num10;
			num6 += num10;
			num7 += num10;
			if (num10 < num8 || num6 >= m_InitialLength || num7 >= m_TotalLength || num <= 0f || num2 <= 0f || (m_MaxReboundCount > 0 && num3 <= 0) || num4 <= 1)
			{
				break;
			}
		}
		if (num6 > 0f)
		{
			segments.Add((item, vector));
		}
	}
}
