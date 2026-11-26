using System.Collections.Generic;
using Lens.Framework;

namespace Azur.Gameplay.Filter;

public class FilterRulesCreateData : IClass
{
	uint IClass.objIndex { get; set; }

	int IClass.version { get; set; }

	public List<FilterCreateData> filterCreateDataList { get; set; } = new List<FilterCreateData>();

	void IClass.OnReset()
	{
		foreach (FilterCreateData filterCreateData in filterCreateDataList)
		{
			ClassManager.Free(filterCreateData);
		}
		filterCreateDataList.Clear();
	}

	public FilterRulesLogic CreateLogic()
	{
		FilterRulesLogic filterRulesLogic = ClassManager.Get<FilterRulesLogic>();
		foreach (FilterCreateData filterCreateData in filterCreateDataList)
		{
			filterRulesLogic.filterLogicList.Add(filterCreateData.CreateLogic());
		}
		return filterRulesLogic;
	}
}
