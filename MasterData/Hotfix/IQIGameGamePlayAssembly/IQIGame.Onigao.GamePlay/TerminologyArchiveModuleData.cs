using System.Collections.Generic;
using CfgTable;

namespace IQIGame.Onigao.GamePlay;

public class TerminologyArchiveModuleData
{
	public Dictionary<int, bool> keywords { get; set; }

	public static TerminologyArchiveModuleData Create(Dictionary<int, bool> keywords)
	{
		TerminologyArchiveModuleData terminologyArchiveModuleData = new TerminologyArchiveModuleData();
		terminologyArchiveModuleData.Init(keywords);
		return terminologyArchiveModuleData;
	}

	private void Init(Dictionary<int, bool> keywords)
	{
		this.keywords = ((keywords != null) ? new Dictionary<int, bool>(keywords) : new Dictionary<int, bool>());
		foreach (CfgTerminology data in TableCenter.terminology.DataList)
		{
			if (!data.IsHide && !data.IsLock && !this.keywords.ContainsKey(data.Id))
			{
				this.keywords.Add(data.Id, value: true);
			}
		}
	}

	public void Clear()
	{
		keywords?.Clear();
	}
}
