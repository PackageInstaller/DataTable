using System.Collections.Generic;
using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public class TDUiViewTable : TDBaseTable<TDUiViewTable, TDUiView, int>
{
	private Dictionary<VString, TDUiView> m_AllDataDict;

	protected override string tableName => "ui_view";

	protected override string fingerprint => "2bcc95898682f44046e30f9136bed5f9";

	public bool TryGetByName(string name, out TDUiView uiView)
	{
		if (m_AllDataDict == null)
		{
			TDBaseTable<TDUiViewTable, TDUiView, int>.GetInstance().EnsureDataParsed();
			m_AllDataDict = new Dictionary<VString, TDUiView>(TDBaseTable<TDUiViewTable, TDUiView, int>.GetInstance().count);
			foreach (KeyValuePair<int, TDUiView> item in TDBaseTable<TDUiViewTable, TDUiView, int>.GetInstance())
			{
				m_AllDataDict.set_Item(item.Value.viewNameVStr, item.Value);
			}
		}
		return m_AllDataDict.TryGetValue(name.ToVString(), out uiView);
	}

	protected override void ClearExtend()
	{
		base.ClearExtend();
		m_AllDataDict?.Clear();
		m_AllDataDict = null;
	}

	protected override TDUiView OnGenData(TDUiView data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(12)
		{
			{ "id", 0 },
			{ "viewName", 1 },
			{ "panelType", 2 },
			{ "queue", 3 },
			{ "position", 4 },
			{ "flyMsgType", 5 },
			{ "priority", 6 },
			{ "replay", 7 },
			{ "checkshowfun", 8 },
			{ "queueType", 9 },
			{ "guide", 10 },
			{ "blockIgnore", 11 }
		};
	}
}
