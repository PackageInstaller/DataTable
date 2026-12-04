#define LOG_PUBLISH
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;

namespace CSnap.Client;

public class ComFilterController
{
	public Dictionary<int, ComFilterL1Data> _l1Datas = new Dictionary<int, ComFilterL1Data>();

	private List<ComFilterCellData> _cellData = new List<ComFilterCellData>();

	public List<int> GetFilterList()
	{
		IEnumerable<ComFilterCellData> source = _cellData.AsEnumerable();
		foreach (ComFilterL1Data item in _l1Datas.Values)
		{
			List<ComFilterL2Data> activeL2Items = item.L2Datas.Values.Where((ComFilterL2Data l2) => l2.isOn).ToList();
			if (!activeL2Items.Any())
			{
				continue;
			}
			source = source.Where((ComFilterCellData cell) => activeL2Items.Any((ComFilterL2Data l2) => cell.CheckProperty(item.id, l2.id)));
		}
		return source.Select((ComFilterCellData cell) => cell.id).ToList();
	}

	public void AddFilterL1Data(int id, ulong Title)
	{
		if (!_l1Datas.TryAdd(id, new ComFilterL1Data(id, Title)))
		{
			CSnapLogInstance.Error($"L1 ID {id} already exists.");
		}
	}

	public void AddFilterL2Data(int id, int L1Id, ulong Title)
	{
		if (!_l1Datas.TryGetValue(L1Id, out var value))
		{
			CSnapLogInstance.Error($"L1 ID {L1Id} not found.");
		}
		else if (!value.L2Datas.TryAdd(id, new ComFilterL2Data(id, Title)))
		{
			CSnapLogInstance.Error($"L2 ID {id} already exists in L1 ID {L1Id}.");
		}
	}

	public void AddCell(ComFilterCellData data)
	{
		_cellData.Add(data);
	}

	public void ResetFilter()
	{
		foreach (ComFilterL1Data value in _l1Datas.Values)
		{
			foreach (ComFilterL2Data value2 in value.L2Datas.Values)
			{
				value2.SetIsOn(isOn: false);
			}
		}
	}

	public void ClearCell()
	{
		_cellData.Clear();
	}
}
