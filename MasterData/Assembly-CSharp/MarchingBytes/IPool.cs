using UnityEngine;

namespace MarchingBytes;

public interface IPool
{
	GameObject GetObjectFromPool(string _1, Vector3 _1, Quaternion _1);

	GameObject GetObjectFromPool(string _1);

	void ReturnObjectToPool(GameObject _1, bool _1 = true);
}
