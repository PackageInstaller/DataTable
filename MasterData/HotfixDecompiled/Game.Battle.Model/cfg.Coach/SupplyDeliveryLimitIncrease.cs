namespace cfg.Coach
{
	[Serializable]
	[Name("补给派送上限提升", 0)]
	public sealed class SupplyDeliveryLimitIncrease : CoachEvaluationPrivilegeBase
	{
		[fsSerializeAs("AddPoint")]
		[LubanName("AddPoint")]
		private int __AddPoint;

		public const int __ID__ = 2001697350;

		public int AddPoint
		{
			get
			{
				return __AddPoint;
			}
			set
			{
				__AddPoint = value;
			}
		}

		public SupplyDeliveryLimitIncrease(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.Coach.SupplyDeliveryLimitIncrease)(this)).AddPoint = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Coach.SupplyDeliveryLimitIncrease)(this)).AddPoint = (((ByteBuf)(_buf)).ReadInt());
		}

		public static SupplyDeliveryLimitIncrease DeserializeSupplyDeliveryLimitIncrease(ByteBuf _buf)
		{
			return new SupplyDeliveryLimitIncrease(_buf);
		}

		public override int GetTypeId()
		{
			return 2001697350;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.Coach.CoachEvaluationPrivilegeBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.Coach.CoachEvaluationPrivilegeBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			return "{ AddPoint:" + ((cfg.Coach.SupplyDeliveryLimitIncrease)(this)).AddPoint + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
