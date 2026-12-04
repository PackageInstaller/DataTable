using UnityEngine;

namespace IQIGame.Collections;

public abstract class NativeColliderBase : MonoBehaviour
{
	public abstract dynamic Collider { get; }

	private void Start()
	{
	}
}
