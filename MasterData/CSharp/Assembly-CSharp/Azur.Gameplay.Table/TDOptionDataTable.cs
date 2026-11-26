using System.Collections.Generic;
using Azur.VersionCheck;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public class TDOptionDataTable : TDBaseTable<TDOptionDataTable, TDOptionData, int>
{
	protected override string tableName => "optionData";

	protected override string fingerprint => "15344fc2a9ca5d7d2c5751dff760b961";

	protected override void ClearExtend()
	{
	}

	public static List<LangString> GetOptionPara6ByPlatform(TDOptionData td)
	{
		_ = AppConfigManager.Platform;
		if (AppConfigManager.IsMobilePlatformForUI)
		{
			return td.optionPara6mobile;
		}
		return td.optionPara6;
	}

	public static int isActive(TDOptionData optionData)
	{
		if (!VersionCheckHelper.IsInLineReviewState())
		{
			return optionData.isActive;
		}
		return optionData.reviewModeActive_tishen;
	}

	public static int IsShow(TDOptionData optionData)
	{
		if (!VersionCheckHelper.IsInLineReviewState())
		{
			return optionData.isShow;
		}
		return optionData.reviewModeShow_tishen;
	}

	protected override TDOptionData OnGenData(TDOptionData data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(23)
		{
			{ "id", 0 },
			{ "functionId", 1 },
			{ "isActive", 2 },
			{ "isShow", 3 },
			{ "optionclassification1", 4 },
			{ "optionclassification2", 5 },
			{ "optionclassification2Name", 6 },
			{ "optionName", 7 },
			{ "optionType", 8 },
			{ "optionPara2", 9 },
			{ "optionPara4", 10 },
			{ "optionPara6", 11 },
			{ "optionPara6mobile", 12 },
			{ "postpone", 13 },
			{ "defaultPara", 14 },
			{ "longpress", 15 },
			{ "changeImmediately", 16 },
			{ "allowChange", 17 },
			{ "buttonbindid", 18 },
			{ "clientType", 19 },
			{ "orderId", 20 },
			{ "reviewModeActive_tishen", 21 },
			{ "reviewModeShow_tishen", 22 }
		};
	}
}
