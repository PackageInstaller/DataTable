using System.Collections.Generic;

namespace Lens.Gameplay.Managers.WorldScene;

public class SceneStatistics
{
	public List<LODInfo> lodInfos = new List<LODInfo>();

	public List<TriangleInfo> triangleInfos = new List<TriangleInfo>();

	public List<string> tips = new List<string>();
}
