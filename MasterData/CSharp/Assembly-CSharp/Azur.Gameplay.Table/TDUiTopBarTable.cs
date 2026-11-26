using System.Collections.Generic;
using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public class TDUiTopBarTable : TDBaseTable<TDUiTopBarTable, TDUiTopBar, int>
{
	private Dictionary<VString, TDUiTopBar> m_DataDic = new Dictionary<VString, TDUiTopBar>();

	protected override string tableName => "ui_top_bar";

	protected override string fingerprint => "1cccaaab44146bb812d4990b308865ab";

	protected override void ClearExtend()
	{
	}

	protected override void CompleteRowAdd(TDUiTopBar tdData)
	{
		m_DataDic.set_Item(tdData.viewNameVStr, tdData);
	}

	public static bool TryGetDataByPageName(string pageName, out TDUiTopBar cfgData)
	{
		TDBaseTable<TDUiTopBarTable, TDUiTopBar, int>.GetInstance().EnsureDataParsed();
		Dictionary<VString, TDUiTopBar> dataDic = TDBaseTable<TDUiTopBarTable, TDUiTopBar, int>.GetInstance().m_DataDic;
		cfgData = default;
		if (dataDic == null)
		{
			return false;
		}
		if (dataDic.TryGetValue(pageName.ToVString(), out var value))
		{
			cfgData = value;
			return true;
		}
		return false;
	}

	protected override TDUiTopBar OnGenData(TDUiTopBar data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(11)
		{
			{ "id", 0 },
			{ "viewName", 1 },
			{ "backButton", 2 },
			{ "backTxt", 3 },
			{ "param", 4 },
			{ "resourceBar", 5 },
			{ "navigationButton", 6 },
			{ "helpButton", 7 },
			{ "introductionGroupId", 8 },
			{ "titleBarColorStyle", 9 },
			{ "icon", 10 }
		};
	}
}
