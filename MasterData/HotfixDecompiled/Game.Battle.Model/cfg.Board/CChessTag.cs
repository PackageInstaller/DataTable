namespace cfg.Board
{
	[Serializable]
	public sealed class CChessTag : BeanBase
	{
		[fsSerializeAs("Tag")]
		[LubanName("Tag")]
		private EChessTag __Tag;

		[fsSerializeAs("TagColor")]
		[LubanName("TagColor")]
		private EChessTagColor __TagColor;

		public const int __ID__ = 591955125;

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

		public CChessTag()
		{
		}

		public CChessTag(ByteBuf _buf)
		{
			((cfg.Board.CChessTag)(this)).Tag = (cfg.Board.EChessTag)(((ByteBuf)(_buf)).ReadInt());
			((cfg.Board.CChessTag)(this)).TagColor = (cfg.Board.EChessTagColor)(((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Board.CChessTag)(this)).Tag = (cfg.Board.EChessTag)(((ByteBuf)(_buf)).ReadInt());
			((cfg.Board.CChessTag)(this)).TagColor = (cfg.Board.EChessTagColor)(((ByteBuf)(_buf)).ReadInt());
		}

		public static CChessTag DeserializeCChessTag(ByteBuf _buf)
		{
			return new CChessTag(_buf);
		}

		public override int GetTypeId()
		{
			return 591955125;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.Board.CChessTag)(this)).Tag_Ref = (cfg.Board.CChessTagConf)(((cfg.Board.TbChessTagConf)(_tables["Board.TbChessTagConf"] as TbChessTagConf)).GetOrDefault((cfg.Board.EChessTag)((int)((cfg.Board.CChessTag)(this)).Tag)));
			((cfg.Board.CChessTag)(this)).TagColor_Ref = (CChessTagColorConf)(((TbChessTagColorConf)(_tables["Board.TbChessTagColorConf"] as TbChessTagColorConf)).GetOrDefault((cfg.Board.EChessTagColor)((int)((cfg.Board.CChessTag)(this)).TagColor)));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ Tag:";
			array[1] = ((cfg.Board.CChessTag)(this)).Tag.ToString();
			array[2] = ",TagColor:";
			array[3] = ((cfg.Board.CChessTag)(this)).TagColor.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
