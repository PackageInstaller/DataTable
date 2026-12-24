namespace cfg.Coach
{
	[Serializable]
	[Name("补给派送物品替换", 0)]
	public sealed class SupplyDeliveryItemReplacement : CoachEvaluationPrivilegeBase
	{
		[fsSerializeAs("AddPoint")]
		[LubanName("AddPoint")]
		private int __AddPoint;

		public const int __ID__ = 1838936552;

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

		public SupplyDeliveryItemReplacement(ByteBuf _buf)
			: base(_buf)
		{
			((SupplyDeliveryItemReplacement)(this)).AddPoint = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((SupplyDeliveryItemReplacement)(this)).AddPoint = (((ByteBuf)(_buf)).ReadInt());
		}

		public static SupplyDeliveryItemReplacement DeserializeSupplyDeliveryItemReplacement(ByteBuf _buf)
		{
			return new SupplyDeliveryItemReplacement(_buf);
		}

		public override int GetTypeId()
		{
			return 1838936552;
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
			return "{ AddPoint:" + ((SupplyDeliveryItemReplacement)(this)).AddPoint + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
