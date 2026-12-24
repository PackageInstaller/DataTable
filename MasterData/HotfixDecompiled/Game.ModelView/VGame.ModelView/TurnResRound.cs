namespace VGame.ModelView
{
	public sealed class TurnResRound
	{
		public ALoader Loader;

		public long LeaseId;

		public readonly HashSet<string> Seen = new HashSet<string>();

		public readonly HashSet<string> Pins = new HashSet<string>();
	}
}
