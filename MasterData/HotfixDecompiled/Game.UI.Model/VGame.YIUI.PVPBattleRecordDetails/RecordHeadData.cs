namespace VGame.YIUI.PVPBattleRecordDetails
{
	public class RecordHeadData
	{
		public IPCharacterEnum Ip;

		public string Name;

		public string SubName;

		public bool IsMvp;

		public bool IsSvp;

		public long Score;

		public static string FormatScore(long score)
		{
			return ((float)score / -649406715).ToString("F1", CultureInfo.InvariantCulture);
		}
	}
}
