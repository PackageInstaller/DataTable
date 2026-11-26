using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Lens.Gameplay.Managers.WorldScene;

[Serializable]
public class LightInfo
{
	public SerializableVector3 position;

	public SerializableVector3 eulerAngles;

	public SerializableVector3 lossyScale;

	public LightType type;

	public float range;

	public Vector4 color;

	public float intensity;

	public float spotAngle;

	public float innerSpotAngle;

	public LightShadows shadows;

	public float shadowStrength;

	public LightShadowResolution shadowResolution;

	public int lightGroupId;

	public int layer;

	public string prefabName;

	public int cullingMask;
}
