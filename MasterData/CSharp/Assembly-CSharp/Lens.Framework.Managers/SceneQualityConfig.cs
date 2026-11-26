using System.Collections.Generic;
using UnityEngine;

namespace Lens.Framework.Managers;

[CreateAssetMenu(fileName = "SceneQualitySettings", menuName = "CreateCustomAsset/WorldScene/Scene Quality Config", order = 0)]
public class SceneQualityConfig : ScriptableObject
{
	public List<SceneQualityData> sceneQualities;
}
