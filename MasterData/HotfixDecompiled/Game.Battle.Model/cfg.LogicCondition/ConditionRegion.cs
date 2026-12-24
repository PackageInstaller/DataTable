namespace cfg.LogicCondition
{
	[Serializable]
	[Name("判断区域", 0)]
	public sealed class ConditionRegion : ConditionBase
	{
		[fsSerializeAs("region")]
		[LubanName("region")]
		private int __region;

		public const int __ID__ = 1212010334;

		public int Region
		{
			get
			{
				return __region;
			}
			set
			{
				__region = value;
			}
		}

		public ConditionRegion(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.LogicCondition.ConditionRegion)(this)).Region = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.LogicCondition.ConditionRegion)(this)).Region = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ConditionRegion DeserializeConditionRegion(ByteBuf _buf)
		{
			return new ConditionRegion(_buf);
		}

		public override int GetTypeId()
		{
			return 1212010334;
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
			return "{ Region:" + ((cfg.LogicCondition.ConditionRegion)(this)).Region + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
