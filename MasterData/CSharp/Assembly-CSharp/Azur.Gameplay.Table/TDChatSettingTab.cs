using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDChatSettingTab
{
	public int rowOffset;

	public int id => TDBaseTable<TDChatSettingTabTable, TDChatSettingTab, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("chat_setting_tab", TDBaseTable<TDChatSettingTabTable, TDChatSettingTab, int>.GetInstance().GetVString(rowOffset, 1));

	public int sort => TDBaseTable<TDChatSettingTabTable, TDChatSettingTab, int>.GetInstance().GetInt(rowOffset, 2);

	public static bool operator ==(TDChatSettingTab left, TDChatSettingTab right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDChatSettingTab left, TDChatSettingTab right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDChatSettingTab? left, TDChatSettingTab? right)
	{
		if (left.HasValue ^ right.HasValue)
		{
			if (!left.HasValue)
			{
				return right.Value.rowOffset == 0;
			}
			return left.Value.rowOffset == 0;
		}
		return left.GetValueOrDefault() == right.GetValueOrDefault();
	}

	public static bool operator !=(TDChatSettingTab? left, TDChatSettingTab? right)
	{
		return !(left == right);
	}
}
