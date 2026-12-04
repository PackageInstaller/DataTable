using UnityEngine;

namespace CSnap.Client;

[DisallowMultipleComponent]
[ExecuteInEditMode]
public class BoundingSphere : MonoBehaviour
{
	public Vector3 center;

	public float radius;
}
