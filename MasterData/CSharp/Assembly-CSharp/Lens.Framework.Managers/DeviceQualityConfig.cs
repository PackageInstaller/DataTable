using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Framework.Managers;

public class DeviceQualityConfig : ScriptableObject
{
	public AzurQualityOverride qualityOverride;

	public SceneQualityConfig sceneQuality;
}
