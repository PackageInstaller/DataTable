namespace Slate.ActionClips
{
	public interface IDialogueChoiceStep : IDialogueStep
	{
		bool HasChoice { get; }

		Dictionary<int, EReviewChoiceBlockReason> ReviewBlockReasons { get; set; }

		bool ReviewTimeoutBlocked { get; set; }

		List<int> SelectedIDs { get; set; }

		bool HideSelectedBtn { get; set; }

		DialogueText GetChoiceDialogueCfg();

		float GetChoiceStartTime();
	}
}
