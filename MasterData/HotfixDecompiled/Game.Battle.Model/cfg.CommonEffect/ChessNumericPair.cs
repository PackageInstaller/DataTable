namespace cfg.CommonEffect
{
	[Serializable]
	[Name("棋子数值二元组", 0)]
	public sealed class ChessNumericPair : BeanBase
	{
		[fsSerializeAs("Type")]
		[LubanName("Type")]
		private cfg.Board.EChessNumericType __Type;

		[fsSerializeAs("Value")]
		[LubanName("Value")]
		private FP __Value;

		public const int __ID__ = -953561927;

		public cfg.Board.EChessNumericType Type
		{
			get
			{
				return __Type;
			}
			set
			{
				__Type = value;
			}
		}

		public FP Value
		{
			get
			{
				return __Value;
			}
			set
			{
				__Value = value;
			}
		}

		public ChessNumericPair(ByteBuf _buf)
		{
			((cfg.CommonEffect.ChessNumericPair)(this)).Type = (cfg.Board.EChessNumericType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.ChessNumericPair)(this)).Value = (((ByteBuf)(_buf)).ReadFP64());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonEffect.ChessNumericPair)(this)).Type = (cfg.Board.EChessNumericType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.ChessNumericPair)(this)).Value = (((ByteBuf)(_buf)).ReadFP64());
		}

		public static ChessNumericPair DeserializeChessNumericPair(ByteBuf _buf)
		{
			return new ChessNumericPair(_buf);
		}

		public override int GetTypeId()
		{
			return -953561927;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ Type:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.CommonEffect.ChessNumericPair)(this)).Type.ToString();
			array[2] = ",Value:";
			array[3] = ((cfg.CommonEffect.ChessNumericPair)(this)).Value.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
