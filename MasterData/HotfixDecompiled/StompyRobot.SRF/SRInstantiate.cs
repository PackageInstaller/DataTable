public static class SRInstantiate
{
	public static T Instantiate<T>(T prefab) where T : UnityEngine.Component
	{
		return UnityEngine.Object.Instantiate(prefab);
	}

	public static GameObject Instantiate(GameObject prefab)
	{
		return UnityEngine.Object.Instantiate(prefab);
	}

	public static T Instantiate<T>(T prefab, Vector3 position, Quaternion rotation) where T : UnityEngine.Component
	{
		return UnityEngine.Object.Instantiate(prefab, position, rotation);
	}
}
