using System;
using UnityEngine;

namespace Lens.Gameplay.Tools;

[ExecuteAlways]
public class TimelinePropHide : MonoBehaviour
{
	public static event Action HideProp = () =>
	{
	};

	public static event Action ShowProp = () =>
	{
	};

	private void OnEnable()
	{
		HideProp();
	}

	private void OnDisable()
	{
		ShowProp();
	}
}
