using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.Config;

[Serializable]
[CreateAssetMenu(fileName = "CameraConfig", menuName = "My Assets/CameraConfig")]
public class CameraConfigScriptableObject : ScriptableObject
{
	public List<CameraConfig> cameraConfigs = new List<CameraConfig>();

	public List<CameraCustomBlendData> customBlend = new List<CameraCustomBlendData>();
}
