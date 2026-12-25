using UnityEngine;

namespace MarchingBytes;

public interface IPool
{
	GameObject GetObjectFromPool(string p1, Vector3 p2, Quaternion p3);

	GameObject GetObjectFromPool(string p1);

	void ReturnObjectToPool(GameObject p1, bool p2 = true);
}
