namespace cfg.CommonCondition
{
	[Serializable]
	[Name("芯盒星星数量", 0)]
	public sealed class BoardStar : CultivationConditionBase
	{
		[fsSerializeAs("Num")]
		[LubanName("Num")]
		private int __Num;

		public const int __ID__ = -495245030;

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

		public BoardStar(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.BoardStar)(this)).Num = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.BoardStar)(this)).Num = (((ByteBuf)(_buf)).ReadInt());
		}

		public static BoardStar DeserializeBoardStar(ByteBuf _buf)
		{
			return new BoardStar(_buf);
		}

		public override int GetTypeId()
		{
			return -1116799283 ^ 0x5F15D7D7;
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
			return "{ Num:" + ((cfg.CommonCondition.BoardStar)(this)).Num + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
