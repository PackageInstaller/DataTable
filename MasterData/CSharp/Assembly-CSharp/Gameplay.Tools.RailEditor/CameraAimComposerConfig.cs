using System;
using UnityEngine;

namespace Gameplay.Tools.RailEditor;

[Serializable]
public struct CameraAimComposerConfig
{
	public Vector3 aimTrackedObjectOffset;

	public float deadZoneWidth;

	public float deadZoneHeight;

	public float softZoneWidth;

	public float softZoneHeight;

	public float horizontalDamping;

	public float verticalDamping;

	public float screenX;

	public float screenY;
}
