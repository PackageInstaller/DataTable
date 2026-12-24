namespace VGame.Model.SDK
{
	[Serializable]
	public sealed class NoticeData
	{
		public string Title { get; set; } = string.Empty;

		public string Content { get; set; } = string.Empty;

		public string ImageName { get; set; } = string.Empty;

		public string IconImageName { get; set; } = string.Empty;

		public string NoticePicUrl { get; set; } = string.Empty;

		public List<string> NoticePicUrls { get; set; } = new List<string>();

		public int Weight { get; set; }

		public NoticeDisplayCategory DisplayCategory { get; set; }

		public int NoticeId { get; set; }

		public int RawNoticeType { get; set; }

		public int NoticeType { get; set; }

		public string Branch { get; set; } = string.Empty;

		public override string ToString()
		{
			object[] array = new object[7];
			array[0] = ((NoticeData)(this)).NoticeId;
			array[1] = ((NoticeData)(this)).RawNoticeType;
			array[2] = ((NoticeData)(this)).NoticeType;
			array[3] = ((NoticeData)(this)).DisplayCategory;
			array[4] = ((NoticeData)(this)).Weight;
			array[5] = ((NoticeData)(this)).Branch;
			array[6] = ((NoticeData)(this)).Title;
			return string.Format("[NoticeData] Id:{0} RawType:{1} Type:{2} Category:{3} Weight:{4} Branch:{5} Title:{6}", array);
		}
	}
}
