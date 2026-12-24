namespace VGame.Battle.Model.EventDef
{
	public struct Evt_ChangeCommunicationStatus
	{
		public Dictionary<cfg.dialogue.SpeakerPosition, cfg.dialogue.CommuStatus> status;
	}
}
