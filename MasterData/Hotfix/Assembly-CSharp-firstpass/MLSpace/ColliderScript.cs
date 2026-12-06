using UnityEngine;

namespace MLSpace;

public class ColliderScript : MonoBehaviour
{
	public GameObject ParentObject;

	private Collider ALGHKBGKLIB;

	public Collider HJOOGFPJGEP => ALGHKBGKLIB;

	private void Start()
	{
		NPDMGKJOMDO();
	}

	public bool NPDMGKJOMDO()
	{
		if (!ALGHKBGKLIB)
		{
			ALGHKBGKLIB = GetComponent<Collider>();
			if (!ALGHKBGKLIB)
			{
				Debug.LogWarning("Collider scipt cannot find 'Collider' component. " + name);
				return false;
			}
		}
		return true;
	}
}
