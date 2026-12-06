using System;
using System.Collections.Generic;
using UnityEngine;

namespace EditorPlugins.GFAutoBuild;

[Serializable]
public struct TemplateLevelData
{
	public UnityEngine.Object edit;

	public UnityEngine.Object pc;

	public UnityEngine.Object mb;

	public List<TerrainData> templateTerrainDatas;

	public List<TemplateLevelWeatherData> weather;
}
