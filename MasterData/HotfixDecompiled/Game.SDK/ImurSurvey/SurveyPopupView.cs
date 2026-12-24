namespace ImurSurvey
{
	public class SurveyPopupView
	{
		[Serializable]
		public struct SurveyPopupConfig
		{
			public string primaryColor;

			public string bgColor;

			public string defaultTitle;

			public string loadingFailedText;

			public string closeText;

			public string loadingText;

			public string surveyEnv;

			public float popupHeightRatio;

			public bool mask;

			public string ToJson()
			{
				return JsonUtility.ToJson(this);
			}
		}

		public const string LibName = "SurveyPopupViewUnityAdapter";

		private static void ImurEnableLog(bool enable)
		{
		}

		private static void ImurOpenSurvey(string surveyId, string urlparams)
		{
			AndroidJavaObject androidJavaObject = new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity");
			new AndroidJavaClass("com.tencent.imur.survey.IMurSurveyAdapter").CallStatic("openSurvey", androidJavaObject, surveyId, urlparams);
		}

		private static void ImurCloseSurvey()
		{
			new AndroidJavaClass("com.tencent.imur.survey.IMurSurveyAdapter").CallStatic("closeSurvey");
		}

		private static void ImurSetSurveyPopupConfig(string configJson)
		{
			new AndroidJavaClass("com.tencent.imur.survey.IMurSurveyAdapter").CallStatic("setSurveyConfig", configJson);
		}

		public static void SetConfig(SurveyPopupConfig config)
		{
			ImurSetSurveyPopupConfig(config.ToJson());
		}

		public static void Open(string surveyId, string urlparams = "")
		{
			ImurOpenSurvey(surveyId, urlparams);
		}

		public static void Close()
		{
			ImurCloseSurvey();
		}

		public static void EnableLog()
		{
			ImurEnableLog(enable: true);
		}
	}
}
