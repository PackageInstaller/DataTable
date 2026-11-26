using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDTaskTargetTable : TDBaseTable<TDTaskTargetTable, TDTaskTarget, long>
{
	protected override string tableName => "task_target";

	protected override string fingerprint => "049f7e121f9fcb5f0c142ce57889df41";

	public static string GetDataBtnText(long conditionInfoId)
	{
		TDTaskTarget data = TDBaseTable<TDTaskTargetTable, TDTaskTarget, long>.GetData(conditionInfoId);
		if (data == null)
		{
			data = TDBaseTable<TDTaskTargetTable, TDTaskTarget, long>.GetData(1L);
			if (data == null)
			{
				return string.Empty;
			}
			return data.btnDesc.value;
		}
		if (string.IsNullOrEmpty(data.btnDesc.value))
		{
			data = TDBaseTable<TDTaskTargetTable, TDTaskTarget, long>.GetData(1L);
			if (data == null)
			{
				return string.Empty;
			}
			return data.btnDesc.value;
		}
		return data.btnDesc.value;
	}

	protected override void ClearExtend()
	{
	}

	protected override TDTaskTarget OnGenData(TDTaskTarget data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(9)
		{
			{ "id", 0 },
			{ "stepId", 1 },
			{ "desc", 2 },
			{ "param", 3 },
			{ "descCount", 4 },
			{ "journeyJump", 5 },
			{ "btnDesc", 6 },
			{ "shortLockText", 7 },
			{ "deliverText", 8 }
		};
	}
}
