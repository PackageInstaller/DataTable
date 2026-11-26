using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGuideGroupTable : TDBaseTable<TDGuideGroupTable, TDGuideGroup, int>
{
	protected override string tableName => "guide_group";

	protected override string fingerprint => "67369e4b557cbc6b3e8a6137a6d52304";

	protected override TDGuideGroup OnGenData(TDGuideGroup data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(22)
		{
			{ "id", 0 },
			{ "bavTreePath", 1 },
			{ "isWorking", 2 },
			{ "guideType", 3 },
			{ "guidePriority", 4 },
			{ "isBreak", 5 },
			{ "triggerSource", 6 },
			{ "guideAndCondition", 7 },
			{ "guideOrCondition", 8 },
			{ "triggerScene", 9 },
			{ "isRepeat", 10 },
			{ "guideAndDisableCondition", 11 },
			{ "guideOrDisableCondition", 12 },
			{ "isBattle", 13 },
			{ "isNoBattle", 14 },
			{ "tutorialId", 15 },
			{ "mutualExclusion", 16 },
			{ "playableId", 17 },
			{ "isHome", 18 },
			{ "isBattleGuide", 19 },
			{ "reviewModeIsWorking_tishen", 20 },
			{ "isGuideFallbackSkipEnabled", 21 }
		};
	}
}
