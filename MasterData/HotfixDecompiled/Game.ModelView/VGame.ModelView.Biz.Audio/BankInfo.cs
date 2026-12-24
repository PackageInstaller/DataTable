namespace VGame.ModelView.Biz.Audio
{
	public class BankInfo
	{
		public ulong Id;

		public string ShortName;

		public string Path;

		public Dictionary<ulong, Media> MediaMap;

		public Dictionary<string, EventInfo> EventMap;
	}
}
