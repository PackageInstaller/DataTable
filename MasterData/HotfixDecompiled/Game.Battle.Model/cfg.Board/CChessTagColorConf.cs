namespace cfg.Board
{
	[Serializable]
	[Name("", 0)]
	public sealed class CChessTagColorConf : BeanBase
	{
		[fsSerializeAs("Type")]
		[LubanName("Type")]
		private EChessTagColor __Type;

		[fsSerializeAs("Color")]
		[LubanName("Color")]
		private string __Color;

		public const int __ID__ = -1854537742;

		public EChessTagColor Type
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

		public CChessTagColorConf(ByteBuf _buf)
		{
			((CChessTagColorConf)(this)).Type = (cfg.Board.EChessTagColor)(((ByteBuf)(_buf)).ReadInt());
			((CChessTagColorConf)(this)).Color = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CChessTagColorConf)(this)).Type = (cfg.Board.EChessTagColor)(((ByteBuf)(_buf)).ReadInt());
			((CChessTagColorConf)(this)).Color = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CChessTagColorConf DeserializeCChessTagColorConf(ByteBuf _buf)
		{
			return new CChessTagColorConf(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Add((-1386460571), (-468077171));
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
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CChessTagColorConf)(this)).Type.ToString();
			array[2] = ",Color:";
			array[3] = ((CChessTagColorConf)(this)).Color;
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
