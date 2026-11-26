using System;
using Lens.Framework.Managers;

namespace Lens.Gameplay.Managers.Config;

[Serializable]
public class CameraCustomBlendData
{
	public ECameraType fromCameraType;

	public ECameraType toCameraType;

	public CameraBlendData blendData;
}
