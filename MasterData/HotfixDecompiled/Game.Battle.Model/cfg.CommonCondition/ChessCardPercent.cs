namespace cfg.CommonCondition
{
	[Serializable]
	[Name("心得卡发挥度", 0)]
	public sealed class ChessCardPercent : CultivationConditionBase
	{
		[fsSerializeAs("Num")]
		[LubanName("Num")]
		private int __Num;

		[fsSerializeAs("Percent")]
		[LubanName("Percent")]
		private int __Percent;

		public const int __ID__ = 1432710899;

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

		public int Percent
		{
			get
			{
				return __Percent;
			}
			set
			{
				__Percent = value;
			}
		}

		public ChessCardPercent(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.ChessCardPercent)(this)).Num = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.ChessCardPercent)(this)).Percent = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.ChessCardPercent)(this)).Num = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.ChessCardPercent)(this)).Percent = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ChessCardPercent DeserializeChessCardPercent(ByteBuf _buf)
		{
			return new ChessCardPercent(_buf);
		}

		public override int GetTypeId()
		{
			return 1432710899;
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
			string[] array = new string[5];
			array[0] = "{ Num:";
			array[1] = ((cfg.CommonCondition.ChessCardPercent)(this)).Num.ToString();
			array[2] = ",Percent:";
			array[3] = ((cfg.CommonCondition.ChessCardPercent)(this)).Percent.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
