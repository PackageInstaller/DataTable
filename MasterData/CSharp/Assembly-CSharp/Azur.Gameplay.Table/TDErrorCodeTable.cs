using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDErrorCodeTable : TDBaseTable<TDErrorCodeTable, TDErrorCode, int>
{
	protected override string tableName => "errorCode";

	protected override string fingerprint => "8694908593e2da94fc7703e69a31361e";

	public static string GetNameByErrCode(int errCode)
	{
		if (TDBaseTable<TDErrorCodeTable, TDErrorCode, int>.GetInstance().HasKey(errCode))
		{
			string value = TDBaseTable<TDErrorCodeTable, TDErrorCode, int>.GetData(errCode, showErrorTips: false).name.value;
			if (!string.IsNullOrEmpty(value))
			{
				return value;
			}
			return TDWordsTable.Get("ui_errorCodeTpl", errCode);
		}
		if (errCode != 0 && errCode != -9999)
		{
			return TDWordsTable.GetValue("notice_noNameErrorCode") + TDWordsTable.Get("extend_error_code_no_name_1") + errCode;
		}
		return TDWordsTable.GetValue("notice_noNameErrorCode") + TDWordsTable.Get("extend_error_code_no_name_2");
	}

	public static string GetErrorCodeName(int errorCode)
	{
		return GetNameByErrCode(errorCode);
	}

	protected override void ClearExtend()
	{
	}

	protected override TDErrorCode OnGenData(TDErrorCode data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "_desc", 2 },
			{ "_en_desc", 3 },
			{ "type", 4 }
		};
	}
}
