using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Animation;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class WorldItemEaseTranslateConfig : WorldItemPerformanceBase
{
	public WorldItemEaseTranslatePointSource pointSource;

	public string worldPointListName = string.Empty;

	public List<int> targetPointIndices = new List<int>();

	public WorldItemEaseTranslateParamType paramType;

	public float durationMs = 1000f;

	public float speed = 1f;

	public EaseType easeType;

	public bool loop;

	public bool needResume = true;
}
