using System;
using UnityEngine;

namespace IQIGame.Onigao.Framework;

public class PCInputFrameworkManager : Singleton<PCInputFrameworkManager>
{
	public static Action OnKeyCodeF11 = () =>
	{
		if (Screen.fullScreenMode == FullScreenMode.Windowed)
		{
			Screen.SetResolution(Screen.currentResolution.width, Screen.currentResolution.height, FullScreenMode.FullScreenWindow);
		}
		else
		{
			Screen.SetResolution(1280, 720, FullScreenMode.Windowed);
		}
	};

	private PCInputFrameworkManager()
	{
	}

	public void Init()
	{
	}

	private void OnUpdate(float deltaTime, float unScaledDeltaTime)
	{
		if (Input.GetKeyDown(KeyCode.F11))
		{
			OnKeyCodeF11();
		}
	}
}
