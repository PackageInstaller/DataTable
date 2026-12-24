namespace cfg.CommonCondition
{
	[Serializable]
	[Name("激活心得卡加成", 0)]
	public sealed class ChessCardActivation : CultivationConditionBase
	{
		[fsSerializeAs("Num")]
		[LubanName("Num")]
		private int __Num;

		public const int __ID__ = 1468551080;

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

		public ChessCardActivation(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.ChessCardActivation)(this)).Num = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.ChessCardActivation)(this)).Num = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ChessCardActivation DeserializeChessCardActivation(ByteBuf _buf)
		{
			return new ChessCardActivation(_buf);
		}

		public override int GetTypeId()
		{
			return 1468551080;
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
			return "{ Num:" + ((cfg.CommonCondition.ChessCardActivation)(this)).Num + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
