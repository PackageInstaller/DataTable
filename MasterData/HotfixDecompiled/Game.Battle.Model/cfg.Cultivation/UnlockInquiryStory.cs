namespace cfg.Cultivation
{
	[Serializable]
	[Name("解锁调查剧情", 0)]
	public sealed class UnlockInquiryStory : InquiryRewardBase
	{
		[fsSerializeAs("InquiryStoryID")]
		[LubanName("InquiryStoryID")]
		private int __InquiryStoryID;

		public const int __ID__ = 1640992722;

		public int InquiryStoryID
		{
			get
			{
				return __InquiryStoryID;
			}
			set
			{
				__InquiryStoryID = value;
			}
		}

		public UnlockInquiryStory(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.Cultivation.UnlockInquiryStory)(this)).InquiryStoryID = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Cultivation.UnlockInquiryStory)(this)).InquiryStoryID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static UnlockInquiryStory DeserializeUnlockInquiryStory(ByteBuf _buf)
		{
			return new UnlockInquiryStory(_buf);
		}

		public override int GetTypeId()
		{
			return 0x1888CF45 ^ 2034712727;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.Cultivation.InquiryRewardBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.Cultivation.InquiryRewardBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			return "{ InquiryStoryID:" + ((cfg.Cultivation.UnlockInquiryStory)(this)).InquiryStoryID + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
