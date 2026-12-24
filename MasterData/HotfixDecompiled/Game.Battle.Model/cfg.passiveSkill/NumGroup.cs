namespace cfg.passiveSkill
{
	[Serializable]
	public sealed class NumGroup : BeanBase
	{
		[fsSerializeAs("Type")]
		[LubanName("Type")]
		private cfg.Board.EChessNumericType __Type;

		[fsSerializeAs("Value")]
		[LubanName("Value")]
		private FP __Value;

		public const int __ID__ = -1542954819;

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

		public cfg.Board.CChessNumericConf Type_Ref { get; private set; }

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

		public NumGroup(ByteBuf _buf)
		{
			((cfg.passiveSkill.NumGroup)(this)).Type = (cfg.Board.EChessNumericType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.passiveSkill.NumGroup)(this)).Value = (((ByteBuf)(_buf)).ReadFP64());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.passiveSkill.NumGroup)(this)).Type = (cfg.Board.EChessNumericType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.passiveSkill.NumGroup)(this)).Value = (((ByteBuf)(_buf)).ReadFP64());
		}

		public static NumGroup DeserializeNumGroup(ByteBuf _buf)
		{
			return new NumGroup(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Add((1804512358), (947500119));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.passiveSkill.NumGroup)(this)).Type_Ref = (cfg.Board.CChessNumericConf)(((cfg.Board.TbChessNumericConf)(_tables["Board.TbChessNumericConf"] as cfg.Board.TbChessNumericConf)).GetOrDefault((cfg.Board.EChessNumericType)((int)((cfg.passiveSkill.NumGroup)(this)).Type)));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Type:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.passiveSkill.NumGroup)(this)).Type.ToString();
			array[2] = ",Value:";
			array[3] = ((cfg.passiveSkill.NumGroup)(this)).Value.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
