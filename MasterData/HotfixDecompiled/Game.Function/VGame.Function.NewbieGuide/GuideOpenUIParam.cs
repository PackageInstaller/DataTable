namespace VGame.Function.NewbieGuide
{
	public sealed class GuideOpenUIParam
	{
		public EGuideOpenUIType UIType;

		public int GuideId;

		public int StepKey;

		public int ParamId;

		public string PanelName;

		public GuideOpenUIParam()
		{
		}

		public GuideOpenUIParam(EGuideOpenUIType uiType, int guideId, int stepKey, int paramId = 0, string panelName = null)
		{
			UIType = uiType;
			GuideId = guideId;
			StepKey = stepKey;
			ParamId = paramId;
			PanelName = panelName;
		}
	}
}
