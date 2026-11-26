using System.Collections.Generic;
using Azur.Gameplay.Table;

namespace Gameplay.UI.Page.Map.BigMap.Module;

public sealed class ExploreGroupContentData
{
	public int category;

	public int sceneId;

	public string name = string.Empty;

	public string module = string.Empty;

	public List<TDExplore> groupData = new List<TDExplore>();
}
