using System.Collections.Generic;

namespace Lens.Gameplay.UI.Home;

public class HomeBuffData
{
	public int buffId;

	public Dictionary<int, int> conditions = new Dictionary<int, int>();

	public float buffValue;

	public List<List<int>> buffParams = new List<List<int>>();

	public List<HomeBuffSource> buffSource = new List<HomeBuffSource>();

	public string desc = string.Empty;
}
