using UnityEngine;

namespace Azur.Gameplay.Core.Asset;

public class PrefabInstance : MonoBehaviour
{
	public uint instanceId { get; private set; }

	public string loaderName { get; private set; }

	public string address { get; private set; }

	public bool isDestroy { get; private set; }

	internal void InitInstance(uint id, string path, string loader)
	{
		instanceId = id;
		address = path;
		loaderName = loader;
		isDestroy = false;
	}

	private void OnDestroy()
	{
		isDestroy = true;
		if (instanceId != 0)
		{
			PrefabManager.Instance?.OnDestroyInternal(this);
		}
	}
}
