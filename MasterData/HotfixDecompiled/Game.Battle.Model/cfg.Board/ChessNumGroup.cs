namespace cfg.Board
{
	[Serializable]
	public sealed class ChessNumGroup : BeanBase
	{
		[fsSerializeAs("Type")]
		[LubanName("Type")]
		private EChessNumericType __Type;

		[fsSerializeAs("BaseValue")]
		[LubanName("BaseValue")]
		private FP __BaseValue;

		[fsSerializeAs("AddValue")]
		[LubanName("AddValue")]
		private FP __AddValue;

		public const int __ID__ = 678363249;

		public EChessNumericType Type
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

		public CChessNumericConf Type_Ref { get; private set; }

		public FP BaseValue
		{
			get
			{
				return __BaseValue;
			}
			set
			{
				__BaseValue = value;
			}
		}

		public FP AddValue
		{
			get
			{
				return __AddValue;
			}
			set
			{
				__AddValue = value;
			}
		}

		public ChessNumGroup()
		{
		}

		public ChessNumGroup(ByteBuf _buf)
		{
			((cfg.Board.ChessNumGroup)(this)).Type = (cfg.Board.EChessNumericType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.Board.ChessNumGroup)(this)).BaseValue = (((ByteBuf)(_buf)).ReadFP64());
			((cfg.Board.ChessNumGroup)(this)).AddValue = (((ByteBuf)(_buf)).ReadFP64());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Board.ChessNumGroup)(this)).Type = (cfg.Board.EChessNumericType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.Board.ChessNumGroup)(this)).BaseValue = (((ByteBuf)(_buf)).ReadFP64());
			((cfg.Board.ChessNumGroup)(this)).AddValue = (((ByteBuf)(_buf)).ReadFP64());
		}

		public static ChessNumGroup DeserializeChessNumGroup(ByteBuf _buf)
		{
			return new ChessNumGroup(_buf);
		}

		public override int GetTypeId()
		{
			return 678363249;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.Board.ChessNumGroup)(this)).Type_Ref = (cfg.Board.CChessNumericConf)(((cfg.Board.TbChessNumericConf)(_tables["Board.TbChessNumericConf"] as TbChessNumericConf)).GetOrDefault((cfg.Board.EChessNumericType)((int)((cfg.Board.ChessNumGroup)(this)).Type)));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Type:";
			array[1] = ((cfg.Board.ChessNumGroup)(this)).Type.ToString();
			array[2] = ",BaseValue:";
			array[3] = ((cfg.Board.ChessNumGroup)(this)).BaseValue.ToString();
			array[4] = ",AddValue:";
			array[5] = ((cfg.Board.ChessNumGroup)(this)).AddValue.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
