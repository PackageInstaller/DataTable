using System;
using UnityEngine;

namespace Lens.Framework.UI;

internal class DestroyNotifier : MonoBehaviour
{
	public event Action<GameObject> OnDestroyed;

	private void OnDestroy()
	{
		OnDestroyed?.Invoke(gameObject);
	}
}
