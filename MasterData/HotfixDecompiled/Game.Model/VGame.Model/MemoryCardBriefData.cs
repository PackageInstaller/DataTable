namespace VGame.Model
{
	public class MemoryCardBriefData
	{
		public int CardID { get; set; }

		public int ScriptID { get; set; }

		public int Point { get; set; }

		public CultivationRatingData Rating { get; set; }

		public bool FinalSuccess { get; set; }

		public int TeamID { get; set; }

		public int ResultName { get; set; }

		public List<MemoryCardStatusData> Statuses { get; set; }

		public string PictureUrl { get; set; }

		public string PictureMd5 { get; set; }

		public int PictureFileSize { get; set; }

		public long Timestamp { get; set; }

		public int Fans { get; set; }

		public int Durability { get; set; }

		public int MaxDurability { get; set; }

		public int IsFavorited { get; set; }

		public string CustomName { get; set; }

		public List<int> IpIdList { get; set; }
	}
}
