using UnityEngine;
using UnityEngine.AI;

namespace GF.DarKov.ECS;

public class DkElevatorConfig : MonoBehaviour
{
	public bool AllowInput = true;

	public bool CarryEnemies = true;

	[Min(0f)]
	public float CloseDuration = 0.5f;

	[Min(0f)]
	public float OpenDuration = 0.5f;

	[Tooltip("矩形中心相对 prefab 根节点的本地偏移，只用 X/Z。轿厢原点不在轿厢中心时靠它对齐。")]
	public Vector3 CarryCenter = Vector3.zero;

	[Tooltip("电梯运行时被携带实体在电梯本地空间可活动的矩形半长，也是轿厢可走面的范围。为(0,0)时锁定到中心(仅交互玩家跟随、原地不动)。")]
	public Vector2 CarryHalfExtents = new Vector2(1f, 1f);

	[Tooltip("被携带实体脚底相对 prefab 根原点的 Y 偏移。电梯原点不在地板面时用它校正。")]
	public float FloorYOffset;

	[Tooltip("轿厢本地坐标哪几条边是门。停靠时只有勾选的边会生成门口链接，并且只有两端都贴到网格的门才会打开。")]
	public BLCMKMIGPLB Doors = BLCMKMIGPLB.All;

	[Tooltip("按携带矩形生成的轿厢地板 NavMeshData（相对 prefab 根原点）。点下面的按钮生成；为空时停靠点没有可走面，人会站不上去。")]
	public NavMeshData CarrierNavData;

	[HideInInspector]
	public Vector3[] WalkableVertices;

	[HideInInspector]
	public int[] WalkableIndices;

	[JDIMOFDFJIA]
	public Bounds WalkableBounds;

	private Transform MEEDMDMIPFM => transform.root;

	private void MMGEMLGOCKE()
	{
		DkElevatorBlock[] componentsInChildren = GetComponentsInChildren<DkElevatorBlock>(includeInactive: true);
		if (componentsInChildren == null || componentsInChildren.Length == 0)
		{
			componentsInChildren = MEEDMDMIPFM.GetComponentsInChildren<DkElevatorBlock>(includeInactive: true);
		}
		if (componentsInChildren == null || componentsInChildren.Length == 0)
		{
			Debug.LogWarning("[DkElevatorConfig] 未找到任何 DkElevatorBlock，无法自动计算范围。");
			return;
		}
		float num = float.MaxValue;
		float num2 = float.MaxValue;
		float num3 = float.MinValue;
		float num4 = float.MinValue;
		Transform transform = MEEDMDMIPFM;
		DkElevatorBlock[] array = componentsInChildren;
		foreach (DkElevatorBlock dkElevatorBlock in array)
		{
			if (dkElevatorBlock == null)
			{
				continue;
			}
			Vector3 center = dkElevatorBlock.Center;
			Vector3 vector = dkElevatorBlock.Size * 0.5f;
			for (int j = -1; j <= 1; j += 2)
			{
				for (int k = -1; k <= 1; k += 2)
				{
					for (int l = -1; l <= 1; l += 2)
					{
						Vector3 position = center + new Vector3((float)j * vector.x, (float)k * vector.y, (float)l * vector.z);
						Vector3 position2 = dkElevatorBlock.transform.TransformPoint(position);
						Vector3 vector2 = transform.InverseTransformPoint(position2);
						if (vector2.x < num)
						{
							num = vector2.x;
						}
						if (vector2.x > num3)
						{
							num3 = vector2.x;
						}
						if (vector2.z < num2)
						{
							num2 = vector2.z;
						}
						if (vector2.z > num4)
						{
							num4 = vector2.z;
						}
					}
				}
			}
		}
		CarryCenter = new Vector3((num + num3) * 0.5f, 0f, (num2 + num4) * 0.5f);
		CarryHalfExtents = new Vector2((num3 - num) * 0.5f, (num4 - num2) * 0.5f);
	}
}
