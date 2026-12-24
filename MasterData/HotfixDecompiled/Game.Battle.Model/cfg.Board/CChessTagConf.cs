namespace cfg.Board
{
	[Serializable]
	[Name("", 0)]
	public sealed class CChessTagConf : BeanBase
	{
		[fsSerializeAs("tag")]
		[LubanName("tag")]
		private EChessTag __tag;

		[fsSerializeAs("name")]
		[LubanName("name")]
		private string __name;

		[fsSerializeAs("BG")]
		[LubanName("BG")]
		private string __BG;

		[fsSerializeAs("Color")]
		[LubanName("Color")]
		private string __Color;

		[fsSerializeAs("Numeric")]
		[LubanName("Numeric")]
		private cfg.numeric.ENumericId __Numeric;

		[fsSerializeAs("Desc")]
		[LubanName("Desc")]
		private string __Desc;

		public const int __ID__ = -1921170055;

		public EChessTag Tag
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

		public string BG
		{
			get
			{
				return __BG;
			}
			set
			{
				__BG = value;
			}
		}

		public string Color
		{
			get
			{
				return __Color;
			}
			set
			{
				__Color = value;
			}
		}

		public cfg.numeric.ENumericId Numeric
		{
			get
			{
				return __Numeric;
			}
			set
			{
				__Numeric = value;
			}
		}

		public cfg.numeric.Numeric Numeric_Ref { get; private set; }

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

		public CChessTagConf(ByteBuf _buf)
		{
			((cfg.Board.CChessTagConf)(this)).Tag = (cfg.Board.EChessTag)(((ByteBuf)(_buf)).ReadInt());
			((cfg.Board.CChessTagConf)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.Board.CChessTagConf)(this)).BG = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.Board.CChessTagConf)(this)).Color = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.Board.CChessTagConf)(this)).Numeric = (cfg.numeric.ENumericId)(((ByteBuf)(_buf)).ReadInt());
			((cfg.Board.CChessTagConf)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Board.CChessTagConf)(this)).Tag = (cfg.Board.EChessTag)(((ByteBuf)(_buf)).ReadInt());
			((cfg.Board.CChessTagConf)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.Board.CChessTagConf)(this)).BG = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.Board.CChessTagConf)(this)).Color = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.Board.CChessTagConf)(this)).Numeric = (cfg.numeric.ENumericId)(((ByteBuf)(_buf)).ReadInt());
			((cfg.Board.CChessTagConf)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CChessTagConf DeserializeCChessTagConf(ByteBuf _buf)
		{
			return new CChessTagConf(_buf);
		}

		public override int GetTypeId()
		{
			return -1921170055;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.Board.CChessTagConf)(this)).Numeric_Ref = (cfg.numeric.Numeric)(((cfg.numeric.TbNumeric)(_tables["numeric.TbNumeric"] as cfg.numeric.TbNumeric)).GetOrDefault((cfg.numeric.ENumericId)((int)((cfg.Board.CChessTagConf)(this)).Numeric)));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[13];
			array[0] = "{ Tag:";
			array[1] = ((cfg.Board.CChessTagConf)(this)).Tag.ToString();
			array[2] = ",Name:";
			array[3] = ((cfg.Board.CChessTagConf)(this)).Name;
			array[4] = ",BG:";
			array[5] = ((cfg.Board.CChessTagConf)(this)).BG;
			array[6] = ",Color:";
			array[7] = ((cfg.Board.CChessTagConf)(this)).Color;
			array[8] = ",Numeric:";
			array[9] = ((cfg.Board.CChessTagConf)(this)).Numeric.ToString();
			array[10] = ",Desc:";
			array[11] = ((cfg.Board.CChessTagConf)(this)).Desc;
			array[12] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((cfg.Board.CChessTagConf)(this)).Name.ToString();
		}
	}
}
