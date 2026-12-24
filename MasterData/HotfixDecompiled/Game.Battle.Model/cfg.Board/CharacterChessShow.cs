namespace cfg.Board
{
	[Serializable]
	[Name("", 0)]
	public sealed class CharacterChessShow : BeanBase
	{
		[fsSerializeAs("idx")]
		[LubanName("idx")]
		private int __idx;

		[fsSerializeAs("BG")]
		[LubanName("BG")]
		private string __BG;

		[fsSerializeAs("Icon")]
		[LubanName("Icon")]
		private string __Icon;

		public const int __ID__ = 1539700028;

		public int Idx
		{
			get
			{
				return __idx;
			}
			set
			{
				__idx = value;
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

		public string Icon
		{
			get
			{
				return __Icon;
			}
			set
			{
				__Icon = value;
			}
		}

		public CharacterChessShow(ByteBuf _buf)
		{
			((CharacterChessShow)(this)).Idx = (((ByteBuf)(_buf)).ReadInt());
			((CharacterChessShow)(this)).BG = (string)(((ByteBuf)(_buf)).ReadString());
			((CharacterChessShow)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CharacterChessShow)(this)).Idx = (((ByteBuf)(_buf)).ReadInt());
			((CharacterChessShow)(this)).BG = (string)(((ByteBuf)(_buf)).ReadString());
			((CharacterChessShow)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CharacterChessShow DeserializeCharacterChessShow(ByteBuf _buf)
		{
			return new CharacterChessShow(_buf);
		}

		public override int GetTypeId()
		{
			return 1539700028;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[0] = "{ Idx:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CharacterChessShow)(this)).Idx.ToString();
			array[2] = ",BG:";
			array[3] = ((CharacterChessShow)(this)).BG;
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",Icon:";
			array[5] = ((CharacterChessShow)(this)).Icon;
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
