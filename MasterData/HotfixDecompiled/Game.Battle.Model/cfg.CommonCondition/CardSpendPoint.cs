namespace cfg.CommonCondition
{
	[Serializable]
	[Name("商店升级心得卡花费PT", 0)]
	public sealed class CardSpendPoint : CultivationConditionBase
	{
		[fsSerializeAs("num")]
		[LubanName("num")]
		private int __num;

		public const int __ID__ = -477554560;

		public int Num
		{
			get
			{
				return __num;
			}
			set
			{
				__num = value;
			}
		}

		public CardSpendPoint(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.CardSpendPoint)(this)).Num = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.CardSpendPoint)(this)).Num = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CardSpendPoint DeserializeCardSpendPoint(ByteBuf _buf)
		{
			return new CardSpendPoint(_buf);
		}

		public override int GetTypeId()
		{
			return -477554560;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonCondition.CultivationConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonCondition.CultivationConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			return "{ Num:" + ((cfg.CommonCondition.CardSpendPoint)(this)).Num + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
