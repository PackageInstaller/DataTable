using System;
using UnityEngine;

namespace Gameplay.Tools.RailEditor;

[Serializable]
public class RailLookAtCameraConfig : RailCameraBase
{
	public Vector3 lookAtOffset;

	public ERailCameraLookAtType lookAtType;

	public int monsterId;

	public Transform lookAtTargetTransform;

	public CameraAimComposerConfig aimConfig;
}
