namespace cfg.ChessBagConf
{
	[Serializable]
	public sealed class ChessInfo : BeanBase
	{
		[fsSerializeAs("ChessId")]
		[LubanName("ChessId")]
		private int __ChessId;

		[fsSerializeAs("chessUnlockPrice")]
		[LubanName("chessUnlockPrice")]
		private int __chessUnlockPrice;

		public const int __ID__ = -1948826484;

		public int ChessId
		{
			get
			{
				return __ChessId;
			}
			set
			{
				__ChessId = value;
			}
		}

		public int ChessUnlockPrice
		{
			get
			{
				return __chessUnlockPrice;
			}
			set
			{
				__chessUnlockPrice = value;
			}
		}

		public ChessInfo(ByteBuf _buf)
		{
			((cfg.ChessBagConf.ChessInfo)(this)).ChessId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.ChessBagConf.ChessInfo)(this)).ChessUnlockPrice = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.ChessBagConf.ChessInfo)(this)).ChessId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.ChessBagConf.ChessInfo)(this)).ChessUnlockPrice = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ChessInfo DeserializeChessInfo(ByteBuf _buf)
		{
			return new ChessInfo(_buf);
		}

		public override int GetTypeId()
		{
			return -1948826484;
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
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ ChessId:";
			array[1] = ((cfg.ChessBagConf.ChessInfo)(this)).ChessId.ToString();
			array[2] = ",ChessUnlockPrice:";
			array[3] = ((cfg.ChessBagConf.ChessInfo)(this)).ChessUnlockPrice.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
