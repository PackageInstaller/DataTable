using UnityEngine;

namespace Gameplay.Manager.WorldScene.Sound.Runtime;

[ExecuteAlways]
public class BlockGridGizmos : MonoBehaviour
{
	public Vector2Int blockSize = new Vector2Int(64, 64);

	public int range = 10;

	private void OnDrawGizmos()
	{
		Gizmos.color = new Color(0f, 1f, 1f, 1f);
		for (int i = -range; i <= range; i++)
		{
			for (int j = -range; j <= range; j++)
			{
				Vector3 center = new Vector3(i * blockSize.x, 0f, j * blockSize.y) + new Vector3((float)blockSize.x * 0.5f, 0f, (float)blockSize.y * 0.5f);
				Vector3 size = new Vector3(blockSize.x, 0f, blockSize.y);
				Gizmos.DrawWireCube(center, size);
			}
		}
	}
}
