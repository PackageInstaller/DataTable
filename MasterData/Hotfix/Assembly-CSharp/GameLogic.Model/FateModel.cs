using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.UI;

namespace GameLogic.Model;

public class FateModel : IDataModel
{
	private FateFilterData _filterData;

	private List<CompFate> _listFateData = new List<CompFate>();

	public CharacterAttribKey SortType { get; set; } = CharacterAttribKey.None;

	public SortOrder SortOrder { get; set; } = SortOrder.Ascend;

	public FateFilterData FilterData => _filterData;

	public List<CompFate> FateDataList => _listFateData;

	public void Init()
	{
		SortType = CharacterAttribKey.None;
		SortOrder = SortOrder.Ascend;
		UpdateFateDataList();
	}

	public void UpdateFateDataList()
	{
		_listFateData.Clear();
		List<CompFate> fateDataList = Singleton<PlayerManager>.Get().Master.FateSystem.FateDataList;
		Dictionary<FiltType, List<int>> filters = _filterData.Filters;
		for (int i = 0; i < fateDataList.Count; i++)
		{
			int num = _filterData.ListAttr.IndexOf(fateDataList.get_Item(i).attrType);
			if (!filters.ContainsKey(FiltType.Attr) || filters.get_Item(FiltType.Attr).Count <= 0 || filters.get_Item(FiltType.Attr).Contains(num + 1))
			{
				_listFateData.Add(fateDataList.get_Item(i));
			}
		}
		Sort();
	}

	public void Sort()
	{
		_listFateData.Sort((CompFate x, CompFate y) => ((SortOrder != SortOrder.Ascend) ? 1 : (-1)) * (y.ID - x.ID));
	}

	public void Reset()
	{
		SortType = CharacterAttribKey.None;
		SortOrder = SortOrder.Ascend;
		if (_filterData == null)
		{
			_filterData = new FateFilterData(new SortType[0], new FiltType[1] { FiltType.Attr }, () =>
			{
				Sort();
				Singleton<SignalManager>.Get().Find<Signal_Flush_Fate_RefreshFilter>()?.Invoke();
			}, () =>
			{
				UpdateFateDataList();
				Singleton<SignalManager>.Get().Find<Signal_Flush_Fate_RefreshFilter>()?.Invoke();
			});
		}
		_filterData.Reset();
	}

	public void Dispose()
	{
		_filterData.Dispose();
	}
}
