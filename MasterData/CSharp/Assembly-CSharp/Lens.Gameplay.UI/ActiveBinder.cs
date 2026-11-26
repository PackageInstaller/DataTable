using System;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ActiveBinder : MonoBehaviour
{
	public Action DisableCall;

	public Action EnableCall;

	private void OnDisable()
	{
		DisableCall?.Invoke();
	}

	private void OnEnable()
	{
		EnableCall?.Invoke();
	}
}
