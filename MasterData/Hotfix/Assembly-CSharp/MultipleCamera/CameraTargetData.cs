using System;
using UnityEngine;
using UnityEngine.UI;

namespace MultipleCamera;

[Serializable]
public struct CameraTargetData
{
	public Camera camera;

	public RawImage uiRawImage;

	public Renderer renderer;
}
