using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Common;

public class ObstacleCrossingDetector
{
	public struct ObstacleDetectionResult
	{
		public bool isValid;

		public Vector3 obstacleTopPosition;

		public string failureReason;

		public Vector3 pos;
	}

	private const float DEBUG_DRAW_DURATION = 2f;

	private EntityHandle m_entity;

	private FsmGlobalData m_blackBoard;

	private readonly Collider[] m_overlapping = new Collider[10];

	public void Initialize(EntityHandle entity, FsmGlobalData blackBoard)
	{
		m_entity = entity;
		m_blackBoard = blackBoard;
	}

	public void OnReset()
	{
		m_entity = null;
		m_blackBoard = null;
	}

	public void TryObstacleCrossing()
	{
		if (!Macro.OPEN_OBSTACLECROSSING)
		{
			return;
		}
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity.data.characterControlProperty.openObstacleCrossing)
		{
			PlayerEntity playerEntity = entity.GetPlayer()?.GetEntity<PlayerEntity>();
			if (playerEntity == null || playerEntity.data.characterControlProperty.openObstacleCrossing)
			{
				StartAsyncObstacleDetection();
			}
		}
	}

	public void StartAsyncObstacleDetection()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (Macro.OPEN_OBSTACLECROSSING_SYNC)
		{
			ObstacleDetectionResult result = CheckForwardObstacle();
			FinishAsyncObstacleDetection(result);
			return;
		}
		entity.data.characterControlProperty.obstacleCrossingHeightScale = 1f;
		if (!CheckInputDirection(out var failureReason))
		{
			ObstacleDetectionResult result2 = new ObstacleDetectionResult
			{
				isValid = false,
				failureReason = failureReason
			};
			FinishAsyncObstacleDetection(result2);
			return;
		}
		if (!CheckForwardObstacleRaycast(out var _, out var failureReason2))
		{
			ObstacleDetectionResult result3 = new ObstacleDetectionResult
			{
				isValid = false,
				failureReason = failureReason2
			};
			FinishAsyncObstacleDetection(result3);
			return;
		}
		if (!CheckObstacleTop(out var topPosition, out var failureReason3))
		{
			ObstacleDetectionResult result4 = new ObstacleDetectionResult
			{
				isValid = false,
				failureReason = failureReason3
			};
			FinishAsyncObstacleDetection(result4);
			return;
		}
		RelativeTransform transform = entity.transform;
		Vector3 forward = transform.forward;
		GetHeroHeadPosition();
		int obstacleLayerMask = GetObstacleLayerMask();
		_ = entity.characterMovement.radius;
		AsyncPhysicsQueryAbility asyncPhysicsQueryAbility = entity.asyncPhysicsQueryAbility;
		AsyncPhysicsQueryAbility.FrameData orCreateFrameData = asyncPhysicsQueryAbility.GetOrCreateFrameData(TimeManager.frameCount);
		orCreateFrameData.position = transform.position;
		orCreateFrameData.topHitPoint = topPosition;
		float num = entity.characterMovement.radius * 0.5f;
		Vector3 right = transform.right;
		Vector3 origin = topPosition + forward * num + Vector3.up * 0.1f;
		Vector3 origin2 = topPosition - forward * num + Vector3.up * 0.1f;
		Vector3 origin3 = topPosition + right * num + Vector3.up * 0.1f;
		Vector3 origin4 = topPosition - right * num + Vector3.up * 0.1f;
		asyncPhysicsQueryAbility.AddRaycastQuery(origin, Vector3.down, entity.characterMovement.height, obstacleLayerMask);
		asyncPhysicsQueryAbility.AddRaycastQuery(origin2, Vector3.down, entity.characterMovement.height, obstacleLayerMask, 1);
		asyncPhysicsQueryAbility.AddRaycastQuery(origin3, Vector3.down, entity.characterMovement.height, obstacleLayerMask, 2);
		asyncPhysicsQueryAbility.AddRaycastQuery(origin4, Vector3.down, entity.characterMovement.height, obstacleLayerMask, 3);
		orCreateFrameData.OnFrameCompleted.Add(OnObstacleDetectionFrameCompleted);
	}

	private void FinishAsyncObstacleDetection(ObstacleDetectionResult result)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (EntityManager.GetAliveEntity(entity.data.playerId).GetEntity<PlayerEntity>().data.obstacleCrossingCount <= 0 && !entity.data.characterControlProperty.IsGrounded() && result.isValid)
		{
			entity.state.SetBool(entity.state.globalData.ObstacleCrossing, v: true);
			m_blackBoard.obstacleTargetPos = result.obstacleTopPosition;
			m_blackBoard.obstacleStartPos = result.pos;
		}
	}

	public ObstacleDetectionResult CheckForwardObstacle()
	{
		ObstacleDetectionResult result = new ObstacleDetectionResult
		{
			isValid = false
		};
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		entity.data.characterControlProperty.obstacleCrossingHeightScale = 1f;
		if (!CheckInputDirection(out var failureReason))
		{
			result.failureReason = failureReason;
			return result;
		}
		if (!CheckForwardObstacleRaycast(out var _, out var failureReason2))
		{
			result.failureReason = failureReason2;
			return result;
		}
		if (!CheckObstacleTop(out var topPosition, out var failureReason3))
		{
			result.failureReason = failureReason3;
			return result;
		}
		if (!CheckObstacleSpaceValidity(topPosition, out var failureReason4))
		{
			result.failureReason = failureReason4;
			return result;
		}
		result.isValid = true;
		result.obstacleTopPosition = topPosition;
		result.pos = entity.transform.position;
		Vector3 position = entity.transform.position;
		float num = topPosition.y - position.y;
		float baseObstacleHeight = entity.data.characterControlProperty.baseObstacleHeight;
		if (baseObstacleHeight > 0.001f)
		{
			float num2 = num / baseObstacleHeight;
			entity.data.characterControlProperty.obstacleCrossingHighGround = num2 > entity.data.characterControlProperty.obstacleCrossingMaxScale;
			entity.data.characterControlProperty.obstacleCrossingHeightScale = Mathf.Clamp(num2, entity.data.characterControlProperty.obstacleCrossingMinScale, entity.data.characterControlProperty.obstacleCrossingMaxScale);
		}
		else
		{
			entity.data.characterControlProperty.obstacleCrossingHeightScale = 1f;
		}
		return result;
	}

	private bool CheckInputDirection(out string failureReason)
	{
		failureReason = string.Empty;
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		Vector2 inputVector = entity.data.inputVector;
		Vector3 position = entity.transform.position;
		if (inputVector.sqrMagnitude < 0.001f)
		{
			failureReason = "玩家无输入";
			Debug.DrawLine(position, position + Vector3.up * 2f, Color.red, 2f);
			return false;
		}
		Vector3 normalized = new Vector3(inputVector.x, 0f, inputVector.y).normalized;
		Vector3 forward = entity.transform.forward;
		forward.y = 0f;
		forward = forward.normalized;
		float num = Vector3.Angle(normalized, forward);
		float obstacleCrossMaxInputAngle = entity.data.characterControlProperty.obstacleCrossMaxInputAngle;
		Vector3 vector = position + Vector3.up * 0.1f;
		Debug.DrawLine(vector, vector + forward * 2f, Color.blue, 2f);
		Debug.DrawLine(vector, vector + normalized * 2f, Color.cyan, 2f);
		if (num > obstacleCrossMaxInputAngle)
		{
			failureReason = $"输入方向夹角过大: {num}° > {obstacleCrossMaxInputAngle}°";
			Debug.DrawLine(vector, vector + normalized * 2f, Color.red, 2f);
			return false;
		}
		Debug.DrawLine(vector, vector + normalized * 2f, Color.green, 2f);
		return true;
	}

	private bool CheckForwardObstacleRaycast(out Vector3 obstaclePoint, out string failureReason)
	{
		obstaclePoint = Vector3.zero;
		failureReason = string.Empty;
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		Vector3 forward = entity.transform.forward;
		Vector3 heroHeadPosition = GetHeroHeadPosition();
		float num = entity.characterMovement.radius * 3f;
		int obstacleLayerMask = GetObstacleLayerMask();
		DrawDebugSphere(heroHeadPosition, 0.05f, Color.yellow, 2f);
		if (entity.characterMovement.Raycast(heroHeadPosition, forward, num, obstacleLayerMask, out var hitResult))
		{
			obstaclePoint = hitResult.point;
			Debug.DrawLine(heroHeadPosition, obstaclePoint, Color.green, 2f);
			DrawDebugSphere(obstaclePoint, 0.1f, Color.red, 2f);
			Vector3 obstacleSurfaceNormal = CalculateObstacleSurfaceNormal(hitResult, heroHeadPosition, obstacleLayerMask);
			if (m_blackBoard != null)
			{
				m_blackBoard.obstacleSurfaceNormal = obstacleSurfaceNormal;
			}
			return true;
		}
		Vector3 end = heroHeadPosition + forward * num;
		Debug.DrawLine(heroHeadPosition, end, Color.gray, 2f);
		failureReason = "前方未检测到障碍物";
		return false;
	}

	private Vector3 CalculateObstacleSurfaceNormal(RaycastHit hitResult, Vector3 heroHeadPosition, int layerMask)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		Vector3 point = hitResult.point;
		float num = 0.2f;
		Vector3 up = Vector3.up;
		Vector3 vector = Vector3.Cross(up, (heroHeadPosition - point).normalized);
		if (vector.sqrMagnitude < 0.001f)
		{
			vector = Vector3.right;
		}
		vector.Normalize();
		up = Vector3.Cross(vector, (heroHeadPosition - point).normalized).normalized;
		Vector3[] array = new Vector3[6];
		for (int i = 0; i < 6; i++)
		{
			float f = (float)i * 60f * (MathF.PI / 180f);
			Vector3 vector2 = vector * Mathf.Cos(f) * num + up * Mathf.Sin(f) * num;
			array[i] = point + vector2;
			DrawDebugSphere(array[i], 0.03f, Color.cyan, 2f);
		}
		Vector3[] array2 = new Vector3[6];
		int num2 = 0;
		for (int j = 0; j < 6; j++)
		{
			Vector3 normalized = (array[j] - heroHeadPosition).normalized;
			float distance = Vector3.Distance(heroHeadPosition, array[j]) + 0.5f;
			if (entity.characterMovement.Raycast(heroHeadPosition, normalized, distance, layerMask, out var hitResult2))
			{
				array2[num2] = hitResult2.point;
				num2++;
				Debug.DrawLine(heroHeadPosition, hitResult2.point, Color.blue, 2f);
				DrawDebugSphere(hitResult2.point, 0.04f, Color.blue, 2f);
			}
			else
			{
				Debug.DrawLine(heroHeadPosition, array[j], Color.gray, 2f);
			}
		}
		if (num2 < 3)
		{
			return hitResult.normal * -1f;
		}
		Vector3 zero = Vector3.zero;
		int num3 = 0;
		for (int k = 0; k < num2 - 2; k++)
		{
			Vector3 lhs = array2[k + 1] - array2[k];
			Vector3 rhs = array2[k + 2] - array2[k];
			Vector3 vector3 = Vector3.Cross(lhs, rhs).normalized;
			if (Vector3.Dot(vector3, heroHeadPosition - array2[k]) < 0f)
			{
				vector3 = -vector3;
			}
			zero += vector3;
			num3++;
			Vector3 vector4 = (array2[k] + array2[k + 1] + array2[k + 2]) / 3f;
			Debug.DrawLine(vector4, vector4 + vector3 * 0.3f, Color.magenta, 2f);
			Debug.DrawLine(array2[k], array2[k + 1], Color.yellow, 2f);
			Debug.DrawLine(array2[k + 1], array2[k + 2], Color.yellow, 2f);
			Debug.DrawLine(array2[k + 2], array2[k], Color.yellow, 2f);
		}
		Vector3 vector5 = zero.normalized * -1f;
		Debug.DrawLine(point, point + vector5 * 0.5f, Color.white, 2f);
		return Vector3.ProjectOnPlane(vector5, Vector3.up);
	}

	private bool CheckObstacleTop(out Vector3 topPosition, out string failureReason)
	{
		topPosition = Vector3.zero;
		failureReason = string.Empty;
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		RelativeTransform transform = entity.transform;
		Vector3 heroHeadPosition = GetHeroHeadPosition();
		Vector3 vector = heroHeadPosition + Vector3.up * entity.data.characterControlProperty.maxObstacleHeight;
		Vector3 vector2 = m_blackBoard.obstacleSurfaceNormal * entity.data.characterControlProperty.obstacleCheckForwardDistance;
		DrawDebugSphere(vector, 0.05f, Color.magenta, 2f);
		float maxObstacleHeight = entity.data.characterControlProperty.maxObstacleHeight;
		int obstacleLayerMask = GetObstacleLayerMask();
		Vector3 vector3 = vector2 / 3f;
		string failureReason2 = string.Empty;
		for (int i = 0; i < 3; i++)
		{
			vector += vector3;
			Vector3 end = vector + Vector3.down * maxObstacleHeight;
			if (entity.characterMovement.Raycast(vector, Vector3.down, maxObstacleHeight, obstacleLayerMask, out var hitResult))
			{
				CollisionSoundTag soundTagComponent = WorldSceneManager.GetSoundTagComponent(hitResult.collider);
				if ((bool)soundTagComponent && soundTagComponent.collisionForceBehavior == ECollisionForceBehavior.NotWalkable)
				{
					return false;
				}
				Vector3 direction = new Vector3(heroHeadPosition.x, hitResult.point.y, heroHeadPosition.z) - hitResult.point;
				if (entity.characterMovement.Raycast(hitResult.point + new Vector3(0f, 0.3f, 0f), direction, 2f, obstacleLayerMask, out var _))
				{
					return false;
				}
				topPosition = hitResult.point;
				float num = entity.characterMovement.height * 0.5f;
				float num2 = transform.position.y + num;
				float num3 = topPosition.y - num2;
				if (num3 >= entity.data.characterControlProperty.minObstacleHeight && num3 <= entity.data.characterControlProperty.maxObstacleHeight)
				{
					Debug.DrawLine(vector, topPosition, Color.green, 2f);
					DrawDebugSphere(topPosition, 0.08f, Color.yellow, 2f);
					Vector3 vector4 = transform.position + Vector3.up * num;
					Debug.DrawLine(vector4 + Vector3.left * 0.5f, vector4 + Vector3.right * 0.5f, Color.white, 2f);
					if (CheckObstacleSurfaceValidity(topPosition, out failureReason2))
					{
						return true;
					}
				}
				else
				{
					Debug.DrawLine(vector, topPosition, Color.red, 2f);
					DrawDebugSphere(topPosition, 0.08f, Color.red, 2f);
					failureReason = $"障碍物高度不在允许范围内: {num3} (范围: {entity.data.characterControlProperty.minObstacleHeight} ~ {entity.data.characterControlProperty.maxObstacleHeight})";
				}
			}
			else
			{
				Debug.DrawLine(vector, end, Color.gray, 2f);
			}
		}
		if (string.IsNullOrEmpty(failureReason))
		{
			failureReason = (string.IsNullOrEmpty(failureReason2) ? "检测不到障碍物顶部" : failureReason2);
		}
		return false;
	}

	private bool CheckObstacleSurfaceValidity(Vector3 topPosition, out string failureReason)
	{
		failureReason = string.Empty;
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		RelativeTransform transform = entity.transform;
		Vector3 forward = transform.forward;
		Vector3 right = transform.right;
		float num = entity.characterMovement.radius * 0.5f;
		Vector3 vector = topPosition + forward * num;
		Vector3 vector2 = topPosition - forward * num;
		Vector3 vector3 = topPosition + right * num;
		Vector3 vector4 = topPosition - right * num;
		DrawDebugSphere(topPosition, 0.05f, Color.yellow, 2f);
		DrawDebugSphere(vector, 0.04f, Color.cyan, 2f);
		DrawDebugSphere(vector2, 0.04f, Color.cyan, 2f);
		DrawDebugSphere(vector3, 0.04f, Color.cyan, 2f);
		DrawDebugSphere(vector4, 0.04f, Color.cyan, 2f);
		float height = entity.characterMovement.height;
		int obstacleLayerMask = GetObstacleLayerMask();
		Vector3 vector5 = vector + Vector3.up * 0.1f;
		Vector3 vector6 = vector2 + Vector3.up * 0.1f;
		Vector3 vector7 = vector3 + Vector3.up * 0.1f;
		Vector3 vector8 = vector4 + Vector3.up * 0.1f;
		Vector3 end = vector5 + Vector3.down * height;
		Vector3 end2 = vector6 + Vector3.down * height;
		Vector3 end3 = vector7 + Vector3.down * height;
		Vector3 end4 = vector8 + Vector3.down * height;
		bool flag = entity.characterMovement.Raycast(vector5, Vector3.down, height, obstacleLayerMask, out var hitResult);
		bool flag2 = entity.characterMovement.Raycast(vector6, Vector3.down, height, obstacleLayerMask, out var hitResult2);
		bool flag3 = entity.characterMovement.Raycast(vector7, Vector3.down, height, obstacleLayerMask, out var hitResult3);
		bool flag4 = entity.characterMovement.Raycast(vector8, Vector3.down, height, obstacleLayerMask, out var hitResult4);
		float maxSurfaceHeightDifference = entity.data.characterControlProperty.maxSurfaceHeightDifference;
		int num2 = 0;
		if (flag)
		{
			if (Mathf.Abs(hitResult.point.y - topPosition.y) <= maxSurfaceHeightDifference)
			{
				num2++;
				Debug.DrawLine(vector5, hitResult.point, Color.green, 2f);
				DrawDebugSphere(hitResult.point, 0.06f, Color.green, 2f);
			}
			else
			{
				Debug.DrawLine(vector5, hitResult.point, Color.red, 2f);
				DrawDebugSphere(hitResult.point, 0.06f, Color.red, 2f);
			}
		}
		else
		{
			Debug.DrawLine(vector5, end, Color.gray, 2f);
		}
		if (flag2)
		{
			if (Mathf.Abs(hitResult2.point.y - topPosition.y) <= maxSurfaceHeightDifference)
			{
				num2++;
				Debug.DrawLine(vector6, hitResult2.point, Color.green, 2f);
				DrawDebugSphere(hitResult2.point, 0.06f, Color.green, 2f);
			}
			else
			{
				Debug.DrawLine(vector6, hitResult2.point, Color.red, 2f);
				DrawDebugSphere(hitResult2.point, 0.06f, Color.red, 2f);
			}
		}
		else
		{
			Debug.DrawLine(vector6, end2, Color.gray, 2f);
		}
		if (flag3)
		{
			if (Mathf.Abs(hitResult3.point.y - topPosition.y) <= maxSurfaceHeightDifference)
			{
				num2++;
				Debug.DrawLine(vector7, hitResult3.point, Color.green, 2f);
				DrawDebugSphere(hitResult3.point, 0.06f, Color.green, 2f);
			}
			else
			{
				Debug.DrawLine(vector7, hitResult3.point, Color.red, 2f);
				DrawDebugSphere(hitResult3.point, 0.06f, Color.red, 2f);
			}
		}
		else
		{
			Debug.DrawLine(vector7, end3, Color.gray, 2f);
		}
		if (flag4)
		{
			if (Mathf.Abs(hitResult4.point.y - topPosition.y) <= maxSurfaceHeightDifference)
			{
				num2++;
				Debug.DrawLine(vector8, hitResult4.point, Color.green, 2f);
				DrawDebugSphere(hitResult4.point, 0.06f, Color.green, 2f);
			}
			else
			{
				Debug.DrawLine(vector8, hitResult4.point, Color.red, 2f);
				DrawDebugSphere(hitResult4.point, 0.06f, Color.red, 2f);
			}
		}
		else
		{
			Debug.DrawLine(vector8, end4, Color.gray, 2f);
		}
		if (num2 >= 3)
		{
			return true;
		}
		if (!flag || !flag2 || !flag3 || !flag4)
		{
			failureReason = $"障碍物表面积过小，部分检测点未命中，符合点数量为{num2}";
		}
		else
		{
			failureReason = "障碍物表面不够平整，高度差超出允许范围";
		}
		return false;
	}

	private bool CheckObstacleSpaceValidity(Vector3 topPosition, out string failureReason)
	{
		failureReason = string.Empty;
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		RelativeTransform transform = entity.transform;
		Vector3 vector = topPosition + Vector3.up * entity.characterMovement.height * 0.75f;
		Vector3 vector2 = new Vector3(entity.characterMovement.radius * 2f, entity.characterMovement.height * 0.25f, entity.characterMovement.radius * 2f);
		Quaternion rotation = transform.rotation;
		int obstacleLayerMask = GetObstacleLayerMask();
		Vector3 vector3 = vector2 * 0.5f;
		Vector3[] array = new Vector3[8]
		{
			vector + rotation * new Vector3(0f - vector3.x, 0f - vector3.y, 0f - vector3.z),
			vector + rotation * new Vector3(vector3.x, 0f - vector3.y, 0f - vector3.z),
			vector + rotation * new Vector3(vector3.x, 0f - vector3.y, vector3.z),
			vector + rotation * new Vector3(0f - vector3.x, 0f - vector3.y, vector3.z),
			vector + rotation * new Vector3(0f - vector3.x, vector3.y, 0f - vector3.z),
			vector + rotation * new Vector3(vector3.x, vector3.y, 0f - vector3.z),
			vector + rotation * new Vector3(vector3.x, vector3.y, vector3.z),
			vector + rotation * new Vector3(0f - vector3.x, vector3.y, vector3.z)
		};
		Debug.DrawLine(array[0], array[1], Color.yellow, 2f);
		Debug.DrawLine(array[1], array[2], Color.yellow, 2f);
		Debug.DrawLine(array[2], array[3], Color.yellow, 2f);
		Debug.DrawLine(array[3], array[0], Color.yellow, 2f);
		Debug.DrawLine(array[4], array[5], Color.yellow, 2f);
		Debug.DrawLine(array[5], array[6], Color.yellow, 2f);
		Debug.DrawLine(array[6], array[7], Color.yellow, 2f);
		Debug.DrawLine(array[7], array[4], Color.yellow, 2f);
		Debug.DrawLine(array[0], array[4], Color.yellow, 2f);
		Debug.DrawLine(array[1], array[5], Color.yellow, 2f);
		Debug.DrawLine(array[2], array[6], Color.yellow, 2f);
		Debug.DrawLine(array[3], array[7], Color.yellow, 2f);
		DrawDebugSphere(vector, 0.05f, Color.yellow, 2f);
		if (Physics.OverlapBoxNonAlloc(vector, vector2 * 0.5f, m_overlapping, rotation, obstacleLayerMask, QueryTriggerInteraction.Ignore) > 0)
		{
			failureReason = "障碍物上方空间不足以容纳英雄";
			Debug.DrawLine(array[0], array[1], Color.red, 2f);
			Debug.DrawLine(array[1], array[2], Color.red, 2f);
			Debug.DrawLine(array[2], array[3], Color.red, 2f);
			Debug.DrawLine(array[3], array[0], Color.red, 2f);
			Debug.DrawLine(array[4], array[5], Color.red, 2f);
			Debug.DrawLine(array[5], array[6], Color.red, 2f);
			Debug.DrawLine(array[6], array[7], Color.red, 2f);
			Debug.DrawLine(array[7], array[4], Color.red, 2f);
			Debug.DrawLine(array[0], array[4], Color.red, 2f);
			Debug.DrawLine(array[1], array[5], Color.red, 2f);
			Debug.DrawLine(array[2], array[6], Color.red, 2f);
			Debug.DrawLine(array[3], array[7], Color.red, 2f);
			return false;
		}
		Debug.DrawLine(array[0], array[1], Color.green, 2f);
		Debug.DrawLine(array[1], array[2], Color.green, 2f);
		Debug.DrawLine(array[2], array[3], Color.green, 2f);
		Debug.DrawLine(array[3], array[0], Color.green, 2f);
		Debug.DrawLine(array[4], array[5], Color.green, 2f);
		Debug.DrawLine(array[5], array[6], Color.green, 2f);
		Debug.DrawLine(array[6], array[7], Color.green, 2f);
		Debug.DrawLine(array[7], array[4], Color.green, 2f);
		Debug.DrawLine(array[0], array[4], Color.green, 2f);
		Debug.DrawLine(array[1], array[5], Color.green, 2f);
		Debug.DrawLine(array[2], array[6], Color.green, 2f);
		Debug.DrawLine(array[3], array[7], Color.green, 2f);
		return true;
	}

	private Vector3 GetHeroHeadPosition()
	{
		RelativeTransform transform = m_entity.GetEntity<AliveEntity>().transform;
		StateBakeAnimationConfig bakeAnimationConfig = m_entity.GetEntity<AliveEntity>().data.characterControlProperty.bakeAnimationConfig;
		if (bakeAnimationConfig != null && bakeAnimationConfig.headHeight > 0f)
		{
			return transform.position + Vector3.up * bakeAnimationConfig.headHeight;
		}
		return transform.position + Vector3.up * m_entity.GetEntity<AliveEntity>().characterMovement.height * 0.8f;
	}

	private int GetObstacleLayerMask()
	{
		return (1 << LayerMask.NameToLayer("Default")) | (1 << LayerMask.NameToLayer("Terrain")) | (1 << LayerMask.NameToLayer("WorldUnit"));
	}

	private void OnObstacleDetectionFrameCompleted(AsyncPhysicsQueryAbility.FrameData frameData)
	{
		try
		{
			ObstacleDetectionResult result = ProcessObstacleDetectionResults(frameData);
			CompleteObstacleDetection(result, frameData);
		}
		catch (Exception ex)
		{
			MJLog.LogError("异步障碍物检测帧处理时出错: {0}", ex, ELogModule.EntityMove);
			ObstacleDetectionResult result2 = new ObstacleDetectionResult
			{
				isValid = false,
				failureReason = "检测处理时发生异常: " + ex.Message
			};
			CompleteObstacleDetection(result2, frameData);
		}
	}

	private ObstacleDetectionResult ProcessObstacleDetectionResults(AsyncPhysicsQueryAbility.FrameData frameData)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		ObstacleDetectionResult result = new ObstacleDetectionResult
		{
			isValid = false
		};
		Dictionary<int, AsyncPhysicsQueryAbility.PhysicsQueryResult> dictionary = new Dictionary<int, AsyncPhysicsQueryAbility.PhysicsQueryResult>();
		foreach (KeyValuePair<int, AsyncPhysicsQueryAbility.PhysicsQueryResult> frameResult in frameData.m_frameResults)
		{
			AsyncPhysicsQueryAbility.PhysicsQueryResult value = frameResult.Value;
			dictionary.set_Item(value.tag, value);
		}
		if (!CheckBatchSurfaceValidity(dictionary, frameData.topHitPoint, out var failureReason))
		{
			result.failureReason = failureReason;
			return result;
		}
		if (!CheckObstacleSpaceValidity(frameData.topHitPoint, out var failureReason2))
		{
			result.failureReason = failureReason2;
			return result;
		}
		result.isValid = true;
		result.obstacleTopPosition = frameData.topHitPoint;
		result.pos = frameData.position;
		Vector3 position = entity.transform.position;
		float num = frameData.topHitPoint.y - position.y;
		float baseObstacleHeight = entity.data.characterControlProperty.baseObstacleHeight;
		if (baseObstacleHeight > 0.001f)
		{
			float num2 = num / baseObstacleHeight;
			entity.data.characterControlProperty.obstacleCrossingHighGround = num2 > entity.data.characterControlProperty.obstacleCrossingMaxScale;
			entity.data.characterControlProperty.obstacleCrossingHeightScale = Mathf.Clamp(num2, entity.data.characterControlProperty.obstacleCrossingMinScale, entity.data.characterControlProperty.obstacleCrossingMaxScale);
		}
		else
		{
			entity.data.characterControlProperty.obstacleCrossingHeightScale = 1f;
		}
		return result;
	}

	private bool CheckBatchSurfaceValidity(Dictionary<int, AsyncPhysicsQueryAbility.PhysicsQueryResult> resultsByType, Vector3 topPosition, out string failureReason)
	{
		failureReason = string.Empty;
		float maxSurfaceHeightDifference = m_entity.GetEntity<AliveEntity>().data.characterControlProperty.maxSurfaceHeightDifference;
		int num = 0;
		if (CheckBatchSurfacePoint(topPosition, resultsByType, 0, maxSurfaceHeightDifference))
		{
			num++;
		}
		if (CheckBatchSurfacePoint(topPosition, resultsByType, 1, maxSurfaceHeightDifference))
		{
			num++;
		}
		if (CheckBatchSurfacePoint(topPosition, resultsByType, 2, maxSurfaceHeightDifference))
		{
			num++;
		}
		if (CheckBatchSurfacePoint(topPosition, resultsByType, 3, maxSurfaceHeightDifference))
		{
			num++;
		}
		if (num >= 3)
		{
			return true;
		}
		failureReason = "障碍物表面积过小，部分检测点未命中或高度差过大";
		return false;
	}

	private bool CheckBatchSurfacePoint(Vector3 topPosition, Dictionary<int, AsyncPhysicsQueryAbility.PhysicsQueryResult> resultsByType, int surfaceType, float maxHeightDifference)
	{
		if (!resultsByType.TryGetValue(surfaceType, out var value))
		{
			return false;
		}
		if (!value.hasHit)
		{
			return false;
		}
		return Mathf.Abs(value.hitInfo.point.y - topPosition.y) <= maxHeightDifference;
	}

	private void CompleteObstacleDetection(ObstacleDetectionResult result, AsyncPhysicsQueryAbility.FrameData frameData)
	{
		frameData?.OnFrameCompleted.Remove(OnObstacleDetectionFrameCompleted);
		FinishAsyncObstacleDetection(result);
	}

	private void DrawDebugSphere(Vector3 center, float radius, Color color, float duration)
	{
		int num = 16;
		float num2 = MathF.PI * 2f / (float)num;
		for (int i = 0; i < num; i++)
		{
			float f = (float)i * num2;
			float f2 = (float)(i + 1) * num2;
			Vector3 start = center + new Vector3(Mathf.Cos(f) * radius, Mathf.Sin(f) * radius, 0f);
			Vector3 end = center + new Vector3(Mathf.Cos(f2) * radius, Mathf.Sin(f2) * radius, 0f);
			Debug.DrawLine(start, end, color, duration);
		}
		for (int j = 0; j < num; j++)
		{
			float f3 = (float)j * num2;
			float f4 = (float)(j + 1) * num2;
			Vector3 start2 = center + new Vector3(Mathf.Cos(f3) * radius, 0f, Mathf.Sin(f3) * radius);
			Vector3 end2 = center + new Vector3(Mathf.Cos(f4) * radius, 0f, Mathf.Sin(f4) * radius);
			Debug.DrawLine(start2, end2, color, duration);
		}
		for (int k = 0; k < num; k++)
		{
			float f5 = (float)k * num2;
			float f6 = (float)(k + 1) * num2;
			Vector3 start3 = center + new Vector3(0f, Mathf.Cos(f5) * radius, Mathf.Sin(f5) * radius);
			Vector3 end3 = center + new Vector3(0f, Mathf.Cos(f6) * radius, Mathf.Sin(f6) * radius);
			Debug.DrawLine(start3, end3, color, duration);
		}
	}
}
