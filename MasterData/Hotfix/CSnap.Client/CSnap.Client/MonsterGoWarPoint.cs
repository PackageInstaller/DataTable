using UnityEngine;

namespace CSnap.Client;

[ExecuteInEditMode]
public class MonsterGoWarPoint : MonoBehaviour
{
	private void Update()
	{
	}

	private void DrawToward()
	{
		Vector3 dir = transform.TransformDirection(Vector3.forward) * 3f;
		Debug.DrawRay(transform.position, dir, Color.green);
	}
}
