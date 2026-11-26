using System;
using Lens.Gameplay.World;
using UnityEngine;

namespace Gameplay.Tools.RailEditor;

[Serializable]
public class RailCameraBase
{
	public float time;

	public float cameraDistance;

	public float fov;

	public Vector3 followOffset;

	public GameObject configObject;

	public CameraTweenType inTweenType;

	public CameraTweenType outTweenType;
}
