namespace cfg.CommonCondition
{
	[Serializable]
	[Name("激活特定心得卡特性", 0)]
	public sealed class CardFeatureActive : CultivationConditionBase
	{
		[fsSerializeAs("Num")]
		[LubanName("Num")]
		private int __Num;

		public const int __ID__ = -764394194;

		public int Num
		{
			get
			{
				return __Num;
			}
			set
			{
				__Num = value;
			}
		}

		public CardFeatureActive(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.CardFeatureActive)(this)).Num = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.CardFeatureActive)(this)).Num = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CardFeatureActive DeserializeCardFeatureActive(ByteBuf _buf)
		{
			return new CardFeatureActive(_buf);
		}

		public override int GetTypeId()
		{
			return -764394194;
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
			return "{ Num:" + ((cfg.CommonCondition.CardFeatureActive)(this)).Num + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
