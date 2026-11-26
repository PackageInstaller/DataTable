using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Plant;

public class PlantPrefabData
{
	public int version;

	public string cellDataPath;

	public string mobileDataPath;

	public List<string> groupDataPaths;

	public Matrix4x4 localToWorldMatrix;

	public PlantAdditionalSource additionalSource;
}
