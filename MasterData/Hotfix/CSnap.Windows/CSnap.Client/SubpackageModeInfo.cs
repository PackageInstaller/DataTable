using System.Collections.Generic;

namespace CSnap.Client;

public class SubpackageModeInfo
{
	public int ModId;

	public List<int> AllMaps = new List<int>();

	public List<int> NecessaryMaps = new List<int>();

	public HashSet<string> NecessaryMapsTag = new HashSet<string>();

	public HashSet<string> AllMapsTag = new HashSet<string>();
}
