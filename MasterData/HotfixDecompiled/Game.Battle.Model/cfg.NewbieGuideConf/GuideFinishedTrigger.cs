namespace cfg.NewbieGuideConf
{
	[Serializable]
	[Name("引导结束触发", 0)]
	public sealed class GuideFinishedTrigger : GuideTriggerBase
	{
		[fsSerializeAs("GuideId")]
		[LubanName("GuideId")]
		private int __GuideId;

		public const int __ID__ = -790299018;

		public int GuideId
		{
			get
			{
				return __GuideId;
			}
			set
			{
				__GuideId = value;
			}
		}

		public GuideFinishedTrigger(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.NewbieGuideConf.GuideFinishedTrigger)(this)).GuideId = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.NewbieGuideConf.GuideFinishedTrigger)(this)).GuideId = (((ByteBuf)(_buf)).ReadInt());
		}

		public static GuideFinishedTrigger DeserializeGuideFinishedTrigger(ByteBuf _buf)
		{
			return new GuideFinishedTrigger(_buf);
		}

		public override int GetTypeId()
		{
			return -790299018;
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
			return "{ GuideId:" + ((cfg.NewbieGuideConf.GuideFinishedTrigger)(this)).GuideId + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
