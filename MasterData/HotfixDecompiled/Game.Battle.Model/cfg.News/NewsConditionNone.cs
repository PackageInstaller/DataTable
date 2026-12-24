namespace cfg.News
{
	[Serializable]
	[Name("无", 0)]
	public sealed class NewsConditionNone : NewsConditionBase
	{
		public const int __ID__ = -1502820219;

		public NewsConditionNone(ByteBuf _buf)
			: base(_buf)
		{
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
		}

		public static NewsConditionNone DeserializeNewsConditionNone(ByteBuf _buf)
		{
			return new NewsConditionNone(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((-785053329), (-988230837));
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((NewsConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((NewsConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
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
