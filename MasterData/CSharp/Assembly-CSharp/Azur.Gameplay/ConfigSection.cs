using System;

namespace Azur.Gameplay;

[Serializable]
public struct ConfigSection
{
	public int cullingMask { get; set; }

	public float fieldOfView { get; set; }

	public bool orthographic { get; set; }

	public float orthographicSize { get; set; }

	public int volumeMask { get; set; }
}
