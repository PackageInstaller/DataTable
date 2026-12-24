namespace cfg.Board
{
	[Serializable]
	public sealed class CChessTagNum : BeanBase
	{
		[fsSerializeAs("Tag")]
		[LubanName("Tag")]
		private EChessTag __Tag;

		[fsSerializeAs("TagColor")]
		[LubanName("TagColor")]
		private EChessTagColor __TagColor;

		[fsSerializeAs("Num")]
		[LubanName("Num")]
		private int __Num;

		public const int __ID__ = -200509807;

		public EChessTag Tag
		{
			get
			{
				return __Tag;
			}
			set
			{
				__Tag = value;
			}
		}

		public CChessTagConf Tag_Ref { get; private set; }

		public EChessTagColor TagColor
		{
			get
			{
				return __TagColor;
			}
			set
			{
				__TagColor = value;
			}
		}

		public CChessTagColorConf TagColor_Ref { get; private set; }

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

		public CChessTagNum(ByteBuf _buf)
		{
			((cfg.Board.CChessTagNum)(this)).Tag = (cfg.Board.EChessTag)(((ByteBuf)(_buf)).ReadInt());
			((cfg.Board.CChessTagNum)(this)).TagColor = (cfg.Board.EChessTagColor)(((ByteBuf)(_buf)).ReadInt());
			((cfg.Board.CChessTagNum)(this)).Num = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Board.CChessTagNum)(this)).Tag = (cfg.Board.EChessTag)(((ByteBuf)(_buf)).ReadInt());
			((cfg.Board.CChessTagNum)(this)).TagColor = (cfg.Board.EChessTagColor)(((ByteBuf)(_buf)).ReadInt());
			((cfg.Board.CChessTagNum)(this)).Num = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CChessTagNum DeserializeCChessTagNum(ByteBuf _buf)
		{
			return new CChessTagNum(_buf);
		}

		public override int GetTypeId()
		{
			return 0x8A3D77A ^ -55598613;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.Board.CChessTagNum)(this)).Tag_Ref = (cfg.Board.CChessTagConf)(((cfg.Board.TbChessTagConf)(_tables["Board.TbChessTagConf"] as TbChessTagConf)).GetOrDefault((cfg.Board.EChessTag)((int)((cfg.Board.CChessTagNum)(this)).Tag)));
			((cfg.Board.CChessTagNum)(this)).TagColor_Ref = (CChessTagColorConf)(((TbChessTagColorConf)(_tables["Board.TbChessTagColorConf"] as TbChessTagColorConf)).GetOrDefault((cfg.Board.EChessTagColor)((int)((cfg.Board.CChessTagNum)(this)).TagColor)));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Tag:";
			array[1] = ((cfg.Board.CChessTagNum)(this)).Tag.ToString();
			array[2] = ",TagColor:";
			array[3] = ((cfg.Board.CChessTagNum)(this)).TagColor.ToString();
			array[4] = ",Num:";
			array[5] = ((cfg.Board.CChessTagNum)(this)).Num.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
