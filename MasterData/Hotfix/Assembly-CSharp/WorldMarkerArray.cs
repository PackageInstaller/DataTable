using System.Collections.Generic;
using System.Linq;

public class WorldMarkerArray : MonoBehaviourArray<WorldMarker>
{
	private Dictionary<string, WorldMarker> _dict = new Dictionary<string, WorldMarker>();

	public WorldMarker this[string markerName]
	{
		get
		{
			_dict.TryGetValue(markerName, out var value);
			return value;
		}
	}

	public string[] GetAllKey()
	{
		return _dict.Keys.ToArray();
	}

	protected override void Init()
	{
		for (int i = 0; i < array.Length; i++)
		{
			_dict.set_Item(array[i].Name, array[i]);
		}
	}

	protected override void Term()
	{
	}
}
