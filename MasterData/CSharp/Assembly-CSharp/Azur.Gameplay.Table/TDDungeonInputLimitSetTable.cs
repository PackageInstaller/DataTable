using System.Collections.Generic;
using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public class TDDungeonInputLimitSetTable : TDBaseTable<TDDungeonInputLimitSetTable, TDDungeonInputLimitSet, int>
{
	private Dictionary<VString, VString> m_actionKeyToNotice;

	private Dictionary<int, List<string>> m_limitgroupToActions;

	private Dictionary<int, VString> m_idToActionKey;

	protected override string tableName => "dungeon_input_limit_set";

	protected override string fingerprint => "da2071d9e0fab181282a6f45d1b438f3";

	protected override void ClearExtend()
	{
		m_actionKeyToNotice?.Clear();
		m_actionKeyToNotice = null;
		m_limitgroupToActions?.Clear();
		m_limitgroupToActions = null;
		m_idToActionKey?.Clear();
		m_idToActionKey = null;
	}

	private void _TryInit()
	{
		if (m_limitgroupToActions != null)
		{
			return;
		}
		EnsureDataParsed();
		m_actionKeyToNotice = new Dictionary<VString, VString>();
		m_limitgroupToActions = new Dictionary<int, List<string>>();
		m_idToActionKey = new Dictionary<int, VString>();
		foreach (KeyValuePair<int, TDDungeonInputLimitSet> item in TDBaseTable<TDDungeonInputLimitSetTable, TDDungeonInputLimitSet, int>.GetInstance())
		{
			TDDungeonInputLimitSet value = item.Value;
			int key = item.Key;
			m_actionKeyToNotice.TryAdd(value.inputActionsVStr, value.noticeWordVStr);
			m_idToActionKey.TryAdd(key, value.inputActionsVStr);
			if (!m_limitgroupToActions.TryGetValue(item.Value.group, out var value2))
			{
				value2 = new List<string>();
				m_limitgroupToActions.Add(item.Value.group, value2);
			}
			value2.Add(value.inputActions);
		}
	}

	public static List<string> GetActionKeysByGrounpId(int grounpId)
	{
		TDBaseTable<TDDungeonInputLimitSetTable, TDDungeonInputLimitSet, int>.GetInstance()._TryInit();
		return TDBaseTable<TDDungeonInputLimitSetTable, TDDungeonInputLimitSet, int>.GetInstance().m_limitgroupToActions.GetValueOrDefault(grounpId, null);
	}

	public static string GetNoticeByActionKey(string actionKey)
	{
		TDBaseTable<TDDungeonInputLimitSetTable, TDDungeonInputLimitSet, int>.GetInstance()._TryInit();
		return TDBaseTable<TDDungeonInputLimitSetTable, TDDungeonInputLimitSet, int>.GetInstance().m_actionKeyToNotice.GetValueOrDefault(actionKey.ToVString(), VString.Invalid).value;
	}

	public static string GetActionKeyById(int id)
	{
		TDBaseTable<TDDungeonInputLimitSetTable, TDDungeonInputLimitSet, int>.GetInstance()._TryInit();
		return TDBaseTable<TDDungeonInputLimitSetTable, TDDungeonInputLimitSet, int>.GetInstance().m_idToActionKey.GetValueOrDefault(id, VString.Invalid).value;
	}

	protected override TDDungeonInputLimitSet OnGenData(TDDungeonInputLimitSet data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "group", 1 },
			{ "inputActions", 2 },
			{ "noticeWord", 3 }
		};
	}
}
