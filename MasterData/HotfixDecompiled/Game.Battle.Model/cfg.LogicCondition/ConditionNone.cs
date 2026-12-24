namespace cfg.LogicCondition
{
	[Serializable]
	[Name("无", 0)]
	public sealed class ConditionNone : ConditionBase
	{
		public const int __ID__ = 1802267170;

		public ConditionNone(ByteBuf _buf)
			: base(_buf)
		{
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
		}

		public static ConditionNone DeserializeConditionNone(ByteBuf _buf)
		{
			return new ConditionNone(_buf);
		}

		public override int GetTypeId()
		{
			return 1802267170;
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
