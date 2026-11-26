using System;
using UnityEngine;

namespace Lens.Gameplay.Tools;

[Serializable]
public class ScreenTouchCamera
{
	public Camera camera;

	public bool isUI;

	public ScreenTouchCamera(Camera cam, bool gui)
	{
		camera = cam;
		isUI = gui;
	}
}
