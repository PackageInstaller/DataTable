using System;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class PCInputManager : Singleton<PCInputManager>
{
	public static event Action<Vector2, float> OnMouseScroll;

	private PCInputManager()
	{
	}

	public void Init()
	{
	}

	private void Update(float deltaTime, float unscaledDeltaTimeTime)
	{
		float axis = Input.GetAxis("Mouse ScrollWheel");
		if (axis != 0f)
		{
			OnMouseScroll?.Invoke(Input.mousePosition, axis);
		}
	}
}
