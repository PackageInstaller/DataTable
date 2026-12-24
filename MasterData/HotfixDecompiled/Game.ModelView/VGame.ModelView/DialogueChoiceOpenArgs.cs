namespace VGame.ModelView
{
	public class DialogueChoiceOpenArgs
	{
		public List<int> SelectIds;

		public Dictionary<int, EReviewChoiceBlockReason> ReviewBlockReasons;

		public bool ReviewTimeoutBlocked;

		public List<DynamicChoiceOptionData> DynamicOptions;
	}
}
