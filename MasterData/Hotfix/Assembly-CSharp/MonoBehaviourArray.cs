using UnityEngine;

public abstract class MonoBehaviourArray<T> : MonoBehaviour where T : MonoBehaviour
{
	protected T[] array;

	private void Awake()
	{
		array = GetComponentsInChildren<T>(includeInactive: true);
		Init();
	}

	protected abstract void Init();

	protected abstract void Term();
}
