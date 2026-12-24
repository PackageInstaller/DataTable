namespace cfg.NewbieGuideConf
{
	[Serializable]
	[Name("指定触发", 0)]
	public sealed class GuideNotifyTrigger : GuideTriggerBase
	{
		public const int __ID__ = 2007907263;

		public GuideNotifyTrigger(ByteBuf _buf)
			: base(_buf)
		{
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
		}

		public static GuideNotifyTrigger DeserializeGuideNotifyTrigger(ByteBuf _buf)
		{
			return new GuideNotifyTrigger(_buf);
		}

		public override int GetTypeId()
		{
			return 2007907263;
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
			return "{ }";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
