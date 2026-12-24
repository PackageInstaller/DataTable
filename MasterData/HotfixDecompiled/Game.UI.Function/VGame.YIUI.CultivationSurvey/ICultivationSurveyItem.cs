namespace VGame.YIUI.CultivationSurvey
{
	internal interface ICultivationSurveyItem
	{
		void UpdateData(CultivationSurveyItemData data, CultivationCycleScriptDetailData detailData, System.Action receiveRewardCallback);
	}
}
