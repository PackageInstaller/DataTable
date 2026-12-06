using UnityEngine;

public class WorldMarker : MonoBehaviour
{
	private Transform _cachedTransform;

	public Transform CachedTrans => _cachedTransform ?? (_cachedTransform = transform);

	public string Name => gameObject.name;

	public void Locate(Transform o)
	{
		if (o != null)
		{
			o.position = CachedTrans.position;
			o.rotation = CachedTrans.rotation;
		}
	}

	public void Locate(Character character)
	{
		character.SetLocation(CachedTrans.position, CachedTrans.rotation);
	}
}
