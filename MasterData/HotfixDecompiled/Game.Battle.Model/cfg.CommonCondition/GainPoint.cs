namespace cfg.CommonCondition
{
	[Serializable]
	[Name("累计获得PT", 0)]
	public sealed class GainPoint : CultivationConditionBase
	{
		[fsSerializeAs("num")]
		[LubanName("num")]
		private int __num;

		public const int __ID__ = -1194191853;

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

		public GainPoint(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.GainPoint)(this)).Num = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.GainPoint)(this)).Num = (((ByteBuf)(_buf)).ReadInt());
		}

		public static GainPoint DeserializeGainPoint(ByteBuf _buf)
		{
			return new GainPoint(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((1042505772), (-2030996417));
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
			return "{ Num:" + ((cfg.CommonCondition.GainPoint)(this)).Num + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
