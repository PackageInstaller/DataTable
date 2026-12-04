using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client.Extension.V2;

[DisallowMultipleComponent]
[AddComponentMenu("VFX/Extensions/VFXViewCullNodeExtension")]
public class VFXViewCullNodeExtension : VFXExtensionBase, IVFXExtensionUpdate
{
	public enum NodeType
	{
		Circle,
		Plane
	}

	public ViewCullNodeItem[] items;

	public ViewCullNodeItem[] items_case2;

	public ParticleSystemRenderer opqaue_item;

	private VFXSpawnerTeamFlag SpawnerTeamFlag;

	public NodeType nodeType;

	public Transform assis_1;

	public Transform assis_2;

	public Transform assis_3;

	public Transform assis_4;

	public VFXTeamColorExtension planeModeRefColor;

	public override int Priority => -1000;

	public override void OnInit(VFXBase owner, VFXBaseSpawnParam spawnParam)
	{
		base.OnInit(owner, spawnParam);
		if (items.Length != 0)
		{
			ViewCullNodeItem[] array = items;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].OnInit(owner, spawnParam);
			}
		}
		SpawnerTeamFlag = VFXHelper.GetVFXSpawnerTeamFlag(owner.SpawnWorld, spawnParam);
	}

	public void OnUpdate(float delta)
	{
		uint cameraOwnerEntityID = CameraUtil.GetCameraOwnerEntityID(_owner.SpawnWorld);
		Entity entity = _owner.SpawnWorld.GetEntity(cameraOwnerEntityID);
		Vector3 vector = CameraUtil.GetWorldCameraPosition(_owner.SpawnWorld).ToVector3();
		if (entity == null)
		{
			return;
		}
		Vector3 vector2 = entity.GetComponent<TransformPositionComponent, Game>().LogicPosition.ToVector3() + Vector3.up * 0.6f;
		VFXSpawnerTeamFlag vFXSpawnerTeamFlag = VFXHelper.GetVFXSpawnerTeamFlag(_owner.SpawnWorld, entity);
		if (!ShouldCheckVisible(vFXSpawnerTeamFlag, SpawnerTeamFlag))
		{
			return;
		}
		bool flag = false;
		if (nodeType == NodeType.Circle)
		{
			if (items.Length != 0)
			{
				if (assis_1 == null || assis_2 == null)
				{
					return;
				}
				Vector3 position = assis_1.position;
				float magnitude = (vector2 - position).magnitude;
				float magnitude2 = (assis_1.position - assis_2.position).magnitude;
				bool flag2 = magnitude < magnitude2;
				Vector3 vector3 = vector;
				vector3.y = vector2.y;
				bool flag3 = (vector3 - position).magnitude < magnitude2;
				int num = 0;
				bool active = !flag2;
				ViewCullNodeItem[] array = items;
				foreach (ViewCullNodeItem viewCullNodeItem in array)
				{
					flag |= viewCullNodeItem.RingBack(active);
				}
				if (flag2 && !flag3)
				{
					num = 1;
				}
				bool num2 = !flag2 & flag3;
				if (num2)
				{
					num = 2;
				}
				bool active2 = !num2;
				array = items_case2;
				foreach (ViewCullNodeItem viewCullNodeItem2 in array)
				{
					flag |= viewCullNodeItem2.RingBack(active2);
				}
				if (opqaue_item != null)
				{
					opqaue_item.material.SetFloat("_CullMode", num);
				}
			}
			if (flag)
			{
				_owner.ReplayVFX_CatchingTime();
			}
		}
		else if (nodeType == NodeType.Plane && !(assis_1 == null) && !(assis_2 == null) && !(assis_3 == null) && !(assis_4 == null))
		{
			Vector3 position2 = assis_1.transform.position;
			Vector3 position3 = assis_2.transform.position;
			Vector3 position4 = assis_3.transform.position;
			Vector3 position5 = assis_4.transform.position;
			Vector3 p = vector;
			Vector3 q = vector2;
			bool sideViewCullEffect = SegmentCrossesRectFromOppositeSides(position2, position3, position4, position5, p, q);
			if (planeModeRefColor != null)
			{
				planeModeRefColor.SetSideViewCullEffect(sideViewCullEffect);
			}
		}
	}

	public static bool SegmentCrossesRectFromOppositeSides(Vector3 A, Vector3 B, Vector3 C, Vector3 D, Vector3 P, Vector3 Q, float epsilon = 1E-06f)
	{
		Plane plane = new Plane(A, B, D);
		Vector3 normal = plane.normal;
		float distanceToPoint = plane.GetDistanceToPoint(P);
		float distanceToPoint2 = plane.GetDistanceToPoint(Q);
		if (Mathf.Abs(distanceToPoint) <= epsilon || Mathf.Abs(distanceToPoint2) <= epsilon)
		{
			return false;
		}
		if (distanceToPoint * distanceToPoint2 > 0f)
		{
			return false;
		}
		Vector3 direction = Q - P;
		Ray ray = new Ray(P, direction);
		if (!plane.Raycast(ray, out var enter))
		{
			return false;
		}
		Vector3 point = ray.GetPoint(enter);
		return PointInConvexQuad(A, B, C, D, point, normal, epsilon);
	}

	private static bool PointInConvexQuad(Vector3 A, Vector3 B, Vector3 C, Vector3 D, Vector3 X, Vector3 n, float epsilon)
	{
		if (SameSideOnEdge(A, B, X, n, epsilon) && SameSideOnEdge(B, C, X, n, epsilon) && SameSideOnEdge(C, D, X, n, epsilon))
		{
			return SameSideOnEdge(D, A, X, n, epsilon);
		}
		return false;
	}

	private static bool SameSideOnEdge(Vector3 E0, Vector3 E1, Vector3 X, Vector3 n, float epsilon)
	{
		return Vector3.Dot(Vector3.Cross(E1 - E0, X - E0), n) >= 0f - epsilon;
	}

	private bool ShouldCheckVisible(VFXSpawnerTeamFlag viewerTeamFlag, VFXSpawnerTeamFlag spawnerTeamFlag)
	{
		if ((uint)(viewerTeamFlag - 1) <= 1u && (spawnerTeamFlag & VFXSpawnerTeamFlag.Enemy) != 0)
		{
			return true;
		}
		return false;
	}

	public override void OnDispose()
	{
	}
}
