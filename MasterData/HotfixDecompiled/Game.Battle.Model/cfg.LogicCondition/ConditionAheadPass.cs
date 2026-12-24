namespace cfg.LogicCondition
{
	[Serializable]
	[Name("提前通关", 0)]
	public sealed class ConditionAheadPass : ConditionBase
	{
		public const int __ID__ = -1209774904;

		public ConditionAheadPass(ByteBuf _buf)
			: base(_buf)
		{
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
		}

		public static ConditionAheadPass DeserializeConditionAheadPass(ByteBuf _buf)
		{
			return new ConditionAheadPass(_buf);
		}

		public override int GetTypeId()
		{
			return -1209774904;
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
