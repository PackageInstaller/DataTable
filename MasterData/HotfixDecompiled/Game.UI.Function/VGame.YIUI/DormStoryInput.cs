namespace VGame.YIUI
{
	public sealed class DormStoryInput
	{
		public cfg.ip_character.IPCharacterEnum HostIP;

		public int HostCharacterID;

		public EDormRoute Route;

		public cfg.Cultivation.EScheduleMomentType Moment = (cfg.Cultivation.EScheduleMomentType)2;

		public cfg.ip_character.IPCharacterEnum VisitorIP;

		public int VisitorCharacterID;
	}
}
