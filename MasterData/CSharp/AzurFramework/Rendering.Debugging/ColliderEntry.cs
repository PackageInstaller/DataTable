using UnityEngine;

namespace Rendering.Debugging;

public class ColliderEntry
{
	public Mesh mesh;

	public int subMeshCount;

	public Collider source;

	public Matrix4x4 matrix
	{
		get
		{
			Transform transform = source.transform;
			Vector3 b = Vector3.one;
			Collider collider = source;
			if (!(collider is BoxCollider boxCollider))
			{
				if (!(collider is SphereCollider sphereCollider))
				{
					if (collider is CapsuleCollider capsuleCollider)
					{
						float num = capsuleCollider.radius * 2f;
						float height = capsuleCollider.height;
						b = capsuleCollider.direction switch
						{
							0 => new Vector3(height, num, num), 
							1 => new Vector3(num, height, num), 
							_ => new Vector3(num, num, height), 
						};
					}
				}
				else
				{
					b = Vector3.one * sphereCollider.radius * 2f;
				}
			}
			else
			{
				b = boxCollider.size;
			}
			return Matrix4x4.TRS(transform.position, transform.rotation, Vector3.Scale(transform.lossyScale, b));
		}
	}
}
