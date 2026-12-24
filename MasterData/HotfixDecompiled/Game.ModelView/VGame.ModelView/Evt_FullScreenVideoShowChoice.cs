namespace VGame.ModelView
{
	public struct Evt_FullScreenVideoShowChoice
	{
		public DialogueText Cfg;

		public DialogueChoiceOpenArgs ChoiceArgs;

		public bool HideSelectedBtn;

		public Action<int, CDialogueChoice> OnChoiceSelected;
	}
}
