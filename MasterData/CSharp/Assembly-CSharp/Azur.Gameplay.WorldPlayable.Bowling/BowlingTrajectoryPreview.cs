using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.Bowling;

internal sealed class BowlingTrajectoryPreview
{
	private const string LinePrefabPath = "Effect/World/Puzzle/pre_500084_sighting_line.prefab";

	private const float NormalWidthScale = 0.5f;

	private const float ChargeDuration = 1f;

	private const float MoveSpeed = 15f;

	private readonly List<GameObject> m_LineRoots = new List<GameObject>(2);

	private readonly List<Vector3> m_LineBaseScales = new List<Vector3>(2);

	private readonly List<(Vector3 start, Vector3 end)> m_SegmentBuffer = new List<(Vector3, Vector3)>(2);

	private float m_InitialLength = 10f;

	private float m_TotalLength = 20f;

	private int m_ReboundCount = 1;

	private float m_ChargeElapsed;

	private bool m_IsCharging;

	private bool m_IsVisible;

	private AssetOperation m_AssetOperation;

	private GameObject m_Prefab;

	private Transform m_Parent;

	public void SetConfig(int initialLength, int totalLength, int reboundCount)
	{
		m_InitialLength = Mathf.Max(0, initialLength);
		m_TotalLength = Mathf.Max(0, totalLength);
		m_ReboundCount = Mathf.Max(0, reboundCount);
	}

	public void Start(bool visible = true)
	{
		Dispose();
		m_IsVisible = visible;
		AliveEntity aliveEntity = EntityManager.ControllingEntity?.entity as AliveEntity;
		if (!(aliveEntity?.characterMovement == null))
		{
			m_Parent = aliveEntity.data.transform.GetRawTransform();
			m_AssetOperation = AssetManager.Instance.LoadAssetAsync<GameObject>("Effect/World/Puzzle/pre_500084_sighting_line.prefab", EAssetOperationModule.World, OnPrefabLoaded);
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
		if (!m_IsVisible || m_Prefab == null)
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
		SimulateTrajectorySegments(aliveEntity, characterMovement.worldCenter, aliveEntity.transform.forward, capsuleOffset, radius, m_InitialLength, m_TotalLength, m_ReboundCount, m_SegmentBuffer);
		if (m_SegmentBuffer.Count == 0)
		{
			return;
		}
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
			name = "BowlingTrajectoryPreview_Line_1";
		}
		else
		{
			name = ((index == 0) ? "BowlingTrajectoryPreview_Line_1" : "BowlingTrajectoryPreview_Line_2");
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

	private static void ApplyTransform(Transform target, Vector3 baseScale, Vector3 start, Vector3 end, float widthScale)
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

	private static void SimulateTrajectorySegments(AliveEntity alive, Vector3 startPosition, Vector3 startDirection, float capsuleOffset, float radius, float initialLength, float totalDistance, int previewReboundCount, List<(Vector3 start, Vector3 end)> segments)
	{
		segments.Clear();
		Vector3 vector = startPosition;
		Vector3 normalized = startDirection.normalized;
		float num = Mathf.Min(initialLength, totalDistance);
		float num2 = 0f;
		float num3 = 15f;
		CapsuleRaycast capsuleRaycast = new CapsuleRaycast
		{
			radius = radius
		};
		float num4 = ((TimeManager.fixedDeltaTime > 0.001f) ? TimeManager.fixedDeltaTime : 0.02f);
		int num5 = 0;
		Vector3 vector2 = startPosition;
		while (num5 < previewReboundCount && num > 0.001f && num3 > 0.001f)
		{
			bool flag = false;
			Vector3 vector3 = vector + normalized * 0.01f;
			Vector3 zero = Vector3.zero;
			while (num > 0.001f && num3 > 0.001f)
			{
				flag = false;
				float num6 = Mathf.Min(num3 * num4, num);
				if (num6 <= 0.001f)
				{
					break;
				}
				capsuleRaycast.center = vector;
				capsuleRaycast.point1 = vector + capsuleOffset * Vector3.down;
				capsuleRaycast.point2 = vector + capsuleOffset * Vector3.up;
				List<CollisionInfo> list = CollisionManager.CapsuleCast(capsuleRaycast, CollisionFilter.DEFAULT, normalized, num6, 512);
				float num7 = float.MaxValue;
				vector3 = vector + normalized * num6;
				zero = Vector3.zero;
				for (int num8 = list.Count - 1; num8 >= 0; num8--)
				{
					CollisionInfo collisionInfo = list.get_Item(num8);
					if (collisionInfo.entity?.entity is AliveEntity aliveEntity && aliveEntity != alive)
					{
						CollisionSoundTag collisionSoundTag = aliveEntity.model.Get<CollisionSoundTag>();
						if (!(collisionSoundTag == null) && collisionSoundTag.colliderType == EColliderDefinitionType.ReboundObstacle)
						{
							float num9 = Vector3.Dot(collisionInfo.point - vector, normalized);
							if (!float.IsNaN(num9) && !float.IsInfinity(num9) && !(num9 <= 0f))
							{
								num9 = Mathf.Min(num9, num6);
								if (num9 > 0f && num9 < num7)
								{
									num7 = num9;
									vector3 = vector + normalized * num9;
									flag = true;
								}
								zero += Vector3.ProjectOnPlane(collisionInfo.normal, Vector3.up);
							}
						}
					}
				}
				if (flag && zero.sqrMagnitude > 0.001f)
				{
					break;
				}
				num -= num6;
				vector += normalized * num6;
			}
			if (!flag || zero.sqrMagnitude <= 0.001f)
			{
				break;
			}
			segments.Add((vector2, vector3));
			num2 += Vector3.Distance(vector2, vector3);
			num5++;
			num = Mathf.Max(0f, totalDistance - num2);
			vector = vector3;
			normalized = Vector3.Reflect(normalized, zero.normalized).normalized;
			vector2 = vector3;
		}
		float num10 = Mathf.Min(initialLength, Mathf.Max(0f, totalDistance - num2));
		if (num10 > 0.001f)
		{
			segments.Add((vector2, vector2 + normalized * num10));
		}
	}
}
