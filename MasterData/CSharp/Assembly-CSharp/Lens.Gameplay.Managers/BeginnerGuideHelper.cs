using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;

namespace Lens.Gameplay.Managers;

public static class BeginnerGuideHelper
{
	public static void OpenBeginnerGuide(int subGuideId = 0, bool showBackButton = false)
	{
		UIManager.Open<PageBeginnerGuide>(new BeginnerGuideParam
		{
			subGuideId = subGuideId,
			showTopBarBackButton = showBackButton
		});
	}

	public static void LinkToBeginnerGuide(string link)
	{
		GameUtil.ShowCommonTip(new PageCommonTipParams
		{
			txtContent = TDWordsTable.Get("beginner_guide_go_to_collection"),
			confirmCallback = () =>
			{
				if (int.TryParse(link, out var result))
				{
					OpenBeginnerGuide(result, showBackButton: true);
				}
				else
				{
					MJLog.LogError("跳转新手指引链接配置无效，link:{0}", link);
				}
			}
		});
	}

	public static bool CheckGuideUnlockStatus(int subGuideId)
	{
		TDJourneyGuidesSubCategory data = TDBaseTable<TDJourneyGuidesSubCategoryTable, TDJourneyGuidesSubCategory, int>.GetData(subGuideId);
		if (data == null)
		{
			return false;
		}
		TDJourneyGuidesCategory data2 = TDBaseTable<TDJourneyGuidesCategoryTable, TDJourneyGuidesCategory, int>.GetData(data.groupId);
		if (data2 == null)
		{
			return WorldAdapter.CheckConditionIsComplete(data.condition, isGroup: true);
		}
		if (WorldAdapter.CheckConditionIsComplete(data.condition, isGroup: true))
		{
			return WorldAdapter.CheckConditionIsComplete(data2.condition, isGroup: true);
		}
		return false;
	}
}
