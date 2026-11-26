using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.I18NManager;

namespace Azur.Gameplay.Table;

public class TDLangCommonTable : TDBaseTable<TDLangCommonTable, TDLangCommon, long>
{
	private bool m_IsLoaded;

	public string customTableName;

	public static Dictionary<string, string> ReplaceDict = new Dictionary<string, string>
	{
		{ "\\n", "\n" },
		{ "\\t", "\t" },
		{ "\\r", "\r" }
	};

	private Dictionary<TDLangCommon, VString> m_ReplaceValues;

	protected override string tableName => customTableName;

	protected override string fingerprint => "4dc7fff98b60bb3dcfc81e21d2324a84";

	protected override void PrintErrorLog(ETableExceptionReason reason)
	{
		TableHelper.PrintTableException(reason, customTableName, m_DataR.GetFingerprint(), fingerprint);
	}

	public TDLangCommon GetLangData(long key)
	{
		return BaseGetData(key, TableConfig.showErrorTips);
	}

	public bool TryGetId(long key, out int value)
	{
		value = 0;
		TDLangCommon value2 = BaseGetData(key, TableConfig.showErrorTips);
		if (value2 == null)
		{
			return false;
		}
		value = GetInt(value2.rowOffset, 0);
		return true;
	}

	public void ReplaceValue(TDLangCommon data, VString valueVStr)
	{
		if (m_ReplaceValues == null)
		{
			m_ReplaceValues = new Dictionary<TDLangCommon, VString>();
		}
		m_ReplaceValues.set_Item(data, valueVStr);
	}

	public bool TryGetValue(long key, out string value)
	{
		value = null;
		TDLangCommon tDLangCommon = BaseGetData(key, TableConfig.showErrorTips);
		if (tDLangCommon == null)
		{
			return false;
		}
		if (m_ReplaceValues != null && m_ReplaceValues.TryGetValue(tDLangCommon, out var value2))
		{
			value = value2.value;
		}
		else
		{
			value = GetVString(tDLangCommon.rowOffset, 1).value;
		}
		return true;
	}

	public void Init()
	{
		m_IsLoaded = false;
	}

	public void StartRead(IDataStreamReader reader)
	{
		PreParse();
		Parse(reader);
	}

	protected override void PreParse()
	{
		ClearExtend();
		m_IsLoaded = false;
	}

	protected override void Parse(IDataStreamReader dataR)
	{
		base.Parse(dataR);
		m_IsLoaded = true;
	}

	protected override IDataStreamReader RefreshDataR(bool forceRead = false)
	{
		string lang = I18NConst.LanguageEnum2Tag.get_Item(I18NManager.CurLanguage);
		TableMgr.GetStreamReader(customTableName, lang, out var reader, out var isLoad);
		if (!m_IsLoaded | isLoad)
		{
			PreParse();
			Parse(reader);
		}
		return reader;
	}

	protected override TDLangCommon OnGenData(TDLangCommon data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(2)
		{
			{ "id", 0 },
			{ "value", 1 }
		};
	}
}
