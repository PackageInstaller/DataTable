using System;
using UnityEngine;

namespace Gameplay.Tools.RailEditor;

[Serializable]
public class RailTrackCameraConfig : RailCameraBase
{
	public Vector3 bodyPathOffset;

	public CameraAimComposerConfig aimConfig;
}
