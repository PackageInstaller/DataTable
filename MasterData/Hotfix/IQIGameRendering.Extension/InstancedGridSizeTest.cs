using UnityEngine;

[DisallowMultipleComponent]
[AddComponentMenu("IQIGame/Tests/Instanced Grid Size Test")]
public sealed class InstancedGridSizeTest : MonoBehaviour
{
	[InspectorName("占用格子数量")]
	[Tooltip("X 表示世界 X 方向占格数，Y 表示世界 Z 方向占格数。Prefab 根节点约定为占用范围左下角。")]
	public Vector2Int GridSize = Vector2Int.one;

	private void OnValidate()
	{
		GridSize.x = Mathf.Max(1, GridSize.x);
		GridSize.y = Mathf.Max(1, GridSize.y);
	}
}
