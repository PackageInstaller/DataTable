namespace cfg.NewbieGuideConf
{
	[Serializable]
	[Name("剧情播放结束触发", 0)]
	public sealed class StoryFinishedTrigger : GuideTriggerBase
	{
		[fsSerializeAs("StoryId")]
		[LubanName("StoryId")]
		private int __StoryId;

		public const int __ID__ = -2098499747;

		public int StoryId
		{
			get
			{
				return __StoryId;
			}
			set
			{
				__StoryId = value;
			}
		}

		public StoryFinishedTrigger(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.NewbieGuideConf.StoryFinishedTrigger)(this)).StoryId = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.NewbieGuideConf.StoryFinishedTrigger)(this)).StoryId = (((ByteBuf)(_buf)).ReadInt());
		}

		public static StoryFinishedTrigger DeserializeStoryFinishedTrigger(ByteBuf _buf)
		{
			return new StoryFinishedTrigger(_buf);
		}

		public override int GetTypeId()
		{
			return -2098499747;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.NewbieGuideConf.GuideTriggerBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.NewbieGuideConf.GuideTriggerBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			return "{ StoryId:" + ((cfg.NewbieGuideConf.StoryFinishedTrigger)(this)).StoryId + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
