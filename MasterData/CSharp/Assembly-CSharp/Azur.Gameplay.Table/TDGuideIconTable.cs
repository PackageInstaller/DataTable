using System.Collections.Generic;
using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public class TDGuideIconTable : TDBaseTable<TDGuideIconTable, TDGuideIcon, int>
{
	private Dictionary<VString, int> m_keyCode2Id = new Dictionary<VString, int>();

	protected override string tableName => "guide_icon";

	protected override string fingerprint => "a6ee6bbc54eb45d15eead0414ca16ffa";

	protected override void ClearExtend()
	{
	}

	protected override void CompleteRowAdd(TDGuideIcon tdData)
	{
		if (!(tdData == null) && !m_keyCode2Id.ContainsKey(tdData.keycodeVStr))
		{
			m_keyCode2Id.set_Item(tdData.keycodeVStr, tdData.id);
		}
	}

	public TDGuideIcon GetDataByKeyCode(string keyCode)
	{
		EnsureDataParsed();
		keyCode = keyCode.Replace(" ", "");
		VString key = keyCode.ToVString();
		if (!m_keyCode2Id.ContainsKey(key))
		{
			return default;
		}
		return TDBaseTable<TDGuideIconTable, TDGuideIcon, int>.GetData(m_keyCode2Id.get_Item(key));
	}

	protected override TDGuideIcon OnGenData(TDGuideIcon data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "keycode", 1 },
			{ "disName", 2 },
			{ "icon", 3 },
			{ "holdIcon", 4 }
		};
	}
}
