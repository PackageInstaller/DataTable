namespace cfg.LogicCondition
{
	[Serializable]
	[Name("永远无法达成的条件", 0)]
	public sealed class ConditionFailed : ConditionBase
	{
		public const int __ID__ = 864828583;

		public ConditionFailed(ByteBuf _buf)
			: base(_buf)
		{
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
		}

		public static ConditionFailed DeserializeConditionFailed(ByteBuf _buf)
		{
			return new ConditionFailed(_buf);
		}

		public override int GetTypeId()
		{
			return 864828583;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.LogicCondition.ConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.LogicCondition.ConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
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
