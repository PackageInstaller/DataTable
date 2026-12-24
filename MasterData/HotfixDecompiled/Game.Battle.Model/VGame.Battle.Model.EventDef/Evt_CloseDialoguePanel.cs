namespace VGame.Battle.Model.EventDef
{
	public struct Evt_CloseDialoguePanel
	{
		public int DialogueID;

		public cfg.dialogue.UIType UIType;

		public EDialogueSubtitleLayer? SubtitleLayer;
	}
}
