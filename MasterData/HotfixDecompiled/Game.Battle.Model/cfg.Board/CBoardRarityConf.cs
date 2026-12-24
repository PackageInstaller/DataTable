namespace cfg.Board
{
	[Serializable]
	[Name("", 0)]
	public sealed class CBoardRarityConf : BeanBase
	{
		[fsSerializeAs("Rarity")]
		[LubanName("Rarity")]
		private EBoardRarityType __Rarity;

		[fsSerializeAs("icon")]
		[LubanName("icon")]
		private string __icon;

		[fsSerializeAs("bgIcon")]
		[LubanName("bgIcon")]
		private string __bgIcon;

		[fsSerializeAs("color")]
		[LubanName("color")]
		private string __color;

		[fsSerializeAs("textColor")]
		[LubanName("textColor")]
		private string __textColor;

		public const int __ID__ = 241456730;

		public EBoardRarityType Rarity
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

		public string Icon
		{
			get
			{
				return __icon;
			}
			set
			{
				__icon = value;
			}
		}

		public string BgIcon
		{
			get
			{
				return __bgIcon;
			}
			set
			{
				__bgIcon = value;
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

		public string TextColor
		{
			get
			{
				return __textColor;
			}
			set
			{
				__textColor = value;
			}
		}

		public CBoardRarityConf(ByteBuf _buf)
		{
			((CBoardRarityConf)(this)).Rarity = (cfg.Board.EBoardRarityType)(((ByteBuf)(_buf)).ReadInt());
			((CBoardRarityConf)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
			((CBoardRarityConf)(this)).BgIcon = (string)(((ByteBuf)(_buf)).ReadString());
			((CBoardRarityConf)(this)).Color = (string)(((ByteBuf)(_buf)).ReadString());
			((CBoardRarityConf)(this)).TextColor = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CBoardRarityConf)(this)).Rarity = (cfg.Board.EBoardRarityType)(((ByteBuf)(_buf)).ReadInt());
			((CBoardRarityConf)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
			((CBoardRarityConf)(this)).BgIcon = (string)(((ByteBuf)(_buf)).ReadString());
			((CBoardRarityConf)(this)).Color = (string)(((ByteBuf)(_buf)).ReadString());
			((CBoardRarityConf)(this)).TextColor = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CBoardRarityConf DeserializeCBoardRarityConf(ByteBuf _buf)
		{
			return new CBoardRarityConf(_buf);
		}

		public override int GetTypeId()
		{
			return 0xC38DF0D ^ 39618903;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[11];
			array[0] = "{ Rarity:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CBoardRarityConf)(this)).Rarity.ToString();
			array[2] = ",Icon:";
			array[3] = ((CBoardRarityConf)(this)).Icon;
			array[4] = ",BgIcon:";
			array[5] = ((CBoardRarityConf)(this)).BgIcon;
			array[6] = ",Color:";
			array[7] = ((CBoardRarityConf)(this)).Color;
			array[8] = ",TextColor:";
			array[9] = ((CBoardRarityConf)(this)).TextColor;
			array[10] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
