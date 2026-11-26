using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

[Serializable]
public class LODInfo
{
	public bool isLOD;

	public int sourceId;

	public string name;

	public int lodRenderIndex;

	public List<GameObject> gameObjects = new List<GameObject>();

	public List<int> prefabBlockIndexes = new List<int>();

	public List<ScreenRelative> screenRelatives = new List<ScreenRelative>();

	public int maxSameScreenTriangleCount;
}
