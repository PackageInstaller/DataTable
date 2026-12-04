using System.Collections.Generic;

namespace CSnap.Client;

public class ComFilterCellData
{
	public int id;

	private Dictionary<int, HashSet<int>> _filterData = new Dictionary<int, HashSet<int>>();

	public ComFilterCellData(int id)
	{
		this.id = id;
	}

	public void AddFilterProperty(int l1, int l2)
	{
		if (!_filterData.ContainsKey(l1))
		{
			_filterData.Add(l1, new HashSet<int>());
		}
		_filterData.get_Item(l1).Add(l2);
	}

	public bool CheckProperty(int l1, int l2)
	{
		if (!_filterData.ContainsKey(l1))
		{
			return false;
		}
		if (!_filterData.get_Item(l1).Contains(l2))
		{
			return false;
		}
		return true;
	}
}
