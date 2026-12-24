namespace cfg.Board
{
	[Serializable]
	[Name("", 0)]
	public sealed class CChessCell : BeanBase
	{
		[fsSerializeAs("Type")]
		[LubanName("Type")]
		private ECellType __Type;

		[fsSerializeAs("Rarity")]
		[LubanName("Rarity")]
		private ERarityType __Rarity;

		[fsSerializeAs("name")]
		[LubanName("name")]
		private string __name;

		[fsSerializeAs("color")]
		[LubanName("color")]
		private string __color;

		[fsSerializeAs("BG")]
		[LubanName("BG")]
		private string __BG;

		[fsSerializeAs("BuffBG")]
		[LubanName("BuffBG")]
		private string __BuffBG;

		[fsSerializeAs("BackupBG")]
		[LubanName("BackupBG")]
		private string __BackupBG;

		public const int __ID__ = 1170237351;

		public ECellType Type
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

		public ERarityType Rarity
		{
			get
			{
				return __Rarity;
			}
			set
			{
				__Rarity = value;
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

		public string Color
		{
			get
			{
				return __color;
			}
			set
			{
				__color = value;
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

		public string BuffBG
		{
			get
			{
				return __BuffBG;
			}
			set
			{
				__BuffBG = value;
			}
		}

		public string BackupBG
		{
			get
			{
				return __BackupBG;
			}
			set
			{
				__BackupBG = value;
			}
		}

		public CChessCell(ByteBuf _buf)
		{
			((CChessCell)(this)).Type = (cfg.Board.ECellType)(((ByteBuf)(_buf)).ReadInt());
			((CChessCell)(this)).Rarity = (cfg.Board.ERarityType)(((ByteBuf)(_buf)).ReadInt());
			((CChessCell)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
			((CChessCell)(this)).Color = (string)(((ByteBuf)(_buf)).ReadString());
			((CChessCell)(this)).BG = (string)(((ByteBuf)(_buf)).ReadString());
			((CChessCell)(this)).BuffBG = (string)(((ByteBuf)(_buf)).ReadString());
			((CChessCell)(this)).BackupBG = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CChessCell)(this)).Type = (cfg.Board.ECellType)(((ByteBuf)(_buf)).ReadInt());
			((CChessCell)(this)).Rarity = (cfg.Board.ERarityType)(((ByteBuf)(_buf)).ReadInt());
			((CChessCell)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
			((CChessCell)(this)).Color = (string)(((ByteBuf)(_buf)).ReadString());
			((CChessCell)(this)).BG = (string)(((ByteBuf)(_buf)).ReadString());
			((CChessCell)(this)).BuffBG = (string)(((ByteBuf)(_buf)).ReadString());
			((CChessCell)(this)).BackupBG = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CChessCell DeserializeCChessCell(ByteBuf _buf)
		{
			return new CChessCell(_buf);
		}

		public override int GetTypeId()
		{
			return 1170237351;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[ExprUtility.Xor((2145438344), (2145438343))];
			array[0] = "{ Type:";
			array[1] = ((CChessCell)(this)).Type.ToString();
			array[2] = ",Rarity:";
			array[3] = ((CChessCell)(this)).Rarity.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",Name:";
			array[5] = ((CChessCell)(this)).Name;
			array[6] = ",Color:";
			array[7] = ((CChessCell)(this)).Color;
			array[8] = ",BG:";
			array[9] = ((CChessCell)(this)).BG;
			array[10] = ",BuffBG:";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = ((CChessCell)(this)).BuffBG;
			array[12] = ",BackupBG:";
			array[13] = ((CChessCell)(this)).BackupBG;
			array[14] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CChessCell)(this)).Name.ToString();
		}
	}
}
