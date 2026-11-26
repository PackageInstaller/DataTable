using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDChatSettingTabTable : TDBaseTable<TDChatSettingTabTable, TDChatSettingTab, int>
{
	protected override string tableName => "chat_setting_tab";

	protected override string fingerprint => "6235218dc98d7b290dedeb0641abbbe5";

	protected override TDChatSettingTab OnGenData(TDChatSettingTab data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "sort", 2 }
		};
	}
}
