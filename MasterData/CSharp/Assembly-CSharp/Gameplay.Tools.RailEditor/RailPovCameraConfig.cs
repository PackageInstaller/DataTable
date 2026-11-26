using System;

namespace Gameplay.Tools.RailEditor;

[Serializable]
public class RailPovCameraConfig : RailCameraBase
{
	public float horizonMax;

	public float horizonMin;

	public float verticalMax;

	public float verticalMin;
}
