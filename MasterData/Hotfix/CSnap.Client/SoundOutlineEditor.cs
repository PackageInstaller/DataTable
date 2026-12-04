using UnityEngine;

public class SoundOutlineEditor : MonoBehaviour
{
	public Color color = Color.yellow;

	private void OnDrawGizmos()
	{
		Gizmos.color = color;
		DrawCubeOutline(transform.position, gameObject.transform.localScale);
	}

	private void DrawCubeOutline(Vector3 center, Vector3 size)
	{
		Vector3 vector = size / 2f;
		DrawRectangle(center + new Vector3(0f - vector.x, 0f - vector.y, 0f - vector.z), center + new Vector3(vector.x, 0f - vector.y, vector.z));
		DrawRectangle(center + new Vector3(0f - vector.x, vector.y, 0f - vector.z), center + new Vector3(vector.x, vector.y, vector.z));
		Gizmos.DrawLine(center + new Vector3(0f - vector.x, 0f - vector.y, 0f - vector.z), center + new Vector3(0f - vector.x, vector.y, 0f - vector.z));
		Gizmos.DrawLine(center + new Vector3(vector.x, 0f - vector.y, 0f - vector.z), center + new Vector3(vector.x, vector.y, 0f - vector.z));
		Gizmos.DrawLine(center + new Vector3(0f - vector.x, 0f - vector.y, vector.z), center + new Vector3(0f - vector.x, vector.y, vector.z));
		Gizmos.DrawLine(center + new Vector3(vector.x, 0f - vector.y, vector.z), center + new Vector3(vector.x, vector.y, vector.z));
	}

	private void DrawRectangle(Vector3 min, Vector3 max)
	{
		Gizmos.DrawLine(new Vector3(min.x, min.y, min.z), new Vector3(max.x, min.y, min.z));
		Gizmos.DrawLine(new Vector3(max.x, min.y, min.z), new Vector3(max.x, min.y, max.z));
		Gizmos.DrawLine(new Vector3(max.x, min.y, max.z), new Vector3(min.x, min.y, max.z));
		Gizmos.DrawLine(new Vector3(min.x, min.y, max.z), new Vector3(min.x, min.y, min.z));
	}
}
