namespace VGame.Model.NewbieGuide
{
	public struct GuideTriggerArgs
	{
		public int StoryId;

		public string PanelOrViewName;

		public string UIPkgName;

		public int GuideId;

		public int NotifyKey;

		public List<ESystemType> eSystemType;

		public static GuideTriggerArgs ForStoryFinished(int storyId)
		{
			return new GuideTriggerArgs
			{
				StoryId = storyId
			};
		}

		public static GuideTriggerArgs ForUIOpenTweenFinished(string panelOrViewName, string uiPkgName)
		{
			return new GuideTriggerArgs
			{
				PanelOrViewName = panelOrViewName,
				UIPkgName = uiPkgName
			};
		}

		public static GuideTriggerArgs ForGuideFinished(int guideId)
		{
			return new GuideTriggerArgs
			{
				GuideId = guideId
			};
		}

		public static GuideTriggerArgs ForGuideNotify(int guideId, int notifyKey = 0)
		{
			return new GuideTriggerArgs
			{
				GuideId = guideId,
				NotifyKey = notifyKey
			};
		}

		public static GuideTriggerArgs ForUICloseTweenFinished(string panelOrViewName, string uiPkgName)
		{
			return new GuideTriggerArgs
			{
				PanelOrViewName = panelOrViewName,
				UIPkgName = uiPkgName
			};
		}

		public static GuideTriggerArgs ForFunctionUnlock(List<ESystemType> functionType)
		{
			return new GuideTriggerArgs
			{
				eSystemType = functionType
			};
		}
	}
}
