using UnityEngine;
using UnityEngine.Rendering.Azur;

public class CustomCapsuleGizmoDrawer : MonoBehaviour
{
	private void OnDrawGizmos()
	{
		CapsuleRD[] array = Object.FindObjectsOfType<CapsuleRD>();
		foreach (CapsuleRD capsuleRD in array)
		{
			if (capsuleRD == null)
			{
				Debug.Log("No Custum Capsule");
			}
			else
			{
				DrawCapsuleGizmo(capsuleRD);
			}
		}
	}

	private void DrawCapsuleGizmo(CapsuleRD capsule)
	{
		Vector3 start = capsule.GetStart();
		Vector3 end = capsule.GetEnd();
		float radius = capsule.GetRadius();
		Gizmos.color = Color.green;
		Gizmos.DrawWireSphere(start, radius);
		Gizmos.DrawWireSphere(end, radius);
		Vector3 normalized = (end - start).normalized;
		Vector3 normalized2 = Vector3.Cross(normalized, Vector3.forward).normalized;
		Vector3 normalized3 = Vector3.Cross(normalized2, normalized).normalized;
		DrawCylinderEdge(start, end, normalized2, radius);
		DrawCylinderEdge(start, end, -normalized2, radius);
		DrawCylinderEdge(start, end, normalized3, radius);
		DrawCylinderEdge(start, end, -normalized3, radius);
	}

	private void DrawCylinderEdge(Vector3 start, Vector3 end, Vector3 direction, float radius)
	{
		Vector3 vector = direction * radius;
		Gizmos.DrawLine(start + vector, end + vector);
	}
}
