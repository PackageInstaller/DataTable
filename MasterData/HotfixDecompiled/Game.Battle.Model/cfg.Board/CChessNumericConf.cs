namespace cfg.Board
{
	[Serializable]
	[Name("", 0)]
	public sealed class CChessNumericConf : BeanBase
	{
		[fsSerializeAs("tag")]
		[LubanName("tag")]
		private EChessNumericType __tag;

		[fsSerializeAs("name")]
		[LubanName("name")]
		private string __name;

		[fsSerializeAs("NumericId")]
		[LubanName("NumericId")]
		private cfg.numeric.ENumericId __NumericId;

		[fsSerializeAs("NumericPart")]
		[LubanName("NumericPart")]
		private cfg.numeric.ENumericPart __NumericPart;

		[fsSerializeAs("Desc")]
		[LubanName("Desc")]
		private string __Desc;

		public const int __ID__ = -838899220;

		public EChessNumericType Tag
		{
			get
			{
				return __tag;
			}
			set
			{
				__tag = value;
			}
		}

		public string Name
		{
			get
			{
				return __name;
			}
			set
			{
				__name = value;
			}
		}

		public cfg.numeric.ENumericId NumericId
		{
			get
			{
				return __NumericId;
			}
			set
			{
				__NumericId = value;
			}
		}

		public cfg.numeric.ENumericPart NumericPart
		{
			get
			{
				return __NumericPart;
			}
			set
			{
				__NumericPart = value;
			}
		}

		public string Desc
		{
			get
			{
				return __Desc;
			}
			set
			{
				__Desc = value;
			}
		}

		public CChessNumericConf(ByteBuf _buf)
		{
			((cfg.Board.CChessNumericConf)(this)).Tag = (cfg.Board.EChessNumericType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.Board.CChessNumericConf)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.Board.CChessNumericConf)(this)).NumericId = (cfg.numeric.ENumericId)(((ByteBuf)(_buf)).ReadInt());
			((cfg.Board.CChessNumericConf)(this)).NumericPart = (cfg.numeric.ENumericPart)(((ByteBuf)(_buf)).ReadInt());
			((cfg.Board.CChessNumericConf)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Board.CChessNumericConf)(this)).Tag = (cfg.Board.EChessNumericType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.Board.CChessNumericConf)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.Board.CChessNumericConf)(this)).NumericId = (cfg.numeric.ENumericId)(((ByteBuf)(_buf)).ReadInt());
			((cfg.Board.CChessNumericConf)(this)).NumericPart = (cfg.numeric.ENumericPart)(((ByteBuf)(_buf)).ReadInt());
			((cfg.Board.CChessNumericConf)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CChessNumericConf DeserializeCChessNumericConf(ByteBuf _buf)
		{
			return new CChessNumericConf(_buf);
		}

		public override int GetTypeId()
		{
			return -838899220;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[ExprUtility.Multiply((-1698596379), (-1555418321))];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Tag:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.Board.CChessNumericConf)(this)).Tag.ToString();
			array[2] = ",Name:";
			array[3] = ((cfg.Board.CChessNumericConf)(this)).Name;
			array[4] = ",NumericId:";
			array[5] = ((cfg.Board.CChessNumericConf)(this)).NumericId.ToString();
			array[6] = ",NumericPart:";
			array[7] = ((cfg.Board.CChessNumericConf)(this)).NumericPart.ToString();
			array[8] = ",Desc:";
			array[9] = ((cfg.Board.CChessNumericConf)(this)).Desc;
			array[ExprUtility.Add((-201418147), (201418157))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((cfg.Board.CChessNumericConf)(this)).Name.ToString();
		}
	}
}
