using UnityEngine;

[ExecuteInEditMode]
public class CityMeshHole : MonoBehaviour
{
	private RaycastHit _rayCastHit;

	private float _lastUpdateTime;

	private void Update()
	{
		if (!(Time.realtimeSinceStartup - _lastUpdateTime < 0.5f))
		{
			_lastUpdateTime = Time.realtimeSinceStartup;
			float num = (Physics.Raycast(transform.position + Vector3.up, layerMask: 1 << LayerMask.NameToLayer("Terrain"), direction: Vector3.down, hitInfo: out _rayCastHit, maxDistance: 5000f) ? _rayCastHit.point.y : 0f);
			num += transform.localScale.y / 2f + 0.1f;
			if (num != transform.position.y)
			{
				transform.position = new Vector3(transform.position.x, num, transform.position.z);
			}
		}
	}
}
