using Azur.Gameplay.Core.Asset;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class SimpleAO : MonoBehaviour
{
	public int layerMask;

	private RaycastHit hit;

	private Material mat;

	private void Awake()
	{
		layerMask = LayerMask.GetMask("Default", "Terrain");
		if (TryGetComponent<MeshRenderer>(out var component))
		{
			mat = AssetManager.Instance.Instantiate("SimpleAO", component.sharedMaterial);
			component.sharedMaterial = mat;
		}
	}

	private void OnDestroy()
	{
		AssetManager.Instance.DestroyInstantiatedObj(mat);
	}
}
