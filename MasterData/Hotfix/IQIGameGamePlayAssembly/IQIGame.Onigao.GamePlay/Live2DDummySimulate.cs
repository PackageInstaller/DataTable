using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class Live2DDummySimulate : MonoBehaviour
{
	[SerializeField]
	private MeshFilter _filter;

	private void Update()
	{
		if ((bool)_filter && (bool)_filter.mesh)
		{
			Vector3 position = _filter.transform.TransformPoint(_filter.mesh.bounds.center);
			transform.position = position;
		}
	}

	public void SetFilter(MeshFilter filter)
	{
		_filter = filter;
	}
}
