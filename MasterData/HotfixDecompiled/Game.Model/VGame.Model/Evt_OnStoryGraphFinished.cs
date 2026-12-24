namespace VGame.Model
{
	public struct Evt_OnStoryGraphFinished
	{
		public bool Success;

		public int StoryID;

		public ESystemType SystemType;

		public StoryOssReportData OssReportData;

		public bool IsReviewing;

		public bool IsGMPlayback;
	}
}
