namespace cfg.buff
{
	[Serializable]
	[Name("", 0)]
	public sealed class CBuffView : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("level")]
		[LubanName("level")]
		private int __level;

		[fsSerializeAs("name")]
		[LubanName("name")]
		private string __name;

		[fsSerializeAs("desc")]
		[LubanName("desc")]
		private string __desc;

		[fsSerializeAs("Icon")]
		[LubanName("Icon")]
		private string __Icon;

		[fsSerializeAs("Type")]
		[LubanName("Type")]
		private EBuffViewType __Type;

		[fsSerializeAs("token")]
		[LubanName("token")]
		private cfg.token.ETokenType __token;

		public const int __ID__ = 954640160;

		public int Id
		{
			get
			{
				return __id;
			}
			set
			{
				__id = value;
			}
		}

		public int Level
		{
			get
			{
				return __level;
			}
			set
			{
				__level = value;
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

		public string Desc
		{
			get
			{
				return __desc;
			}
			set
			{
				__desc = value;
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

		public EBuffViewType Type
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

		public cfg.token.ETokenType Token
		{
			get
			{
				return __token;
			}
			set
			{
				__token = value;
			}
		}

		public CBuffView(ByteBuf _buf)
		{
			((CBuffView)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((CBuffView)(this)).Level = (((ByteBuf)(_buf)).ReadInt());
			((CBuffView)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
			((CBuffView)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
			((CBuffView)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
			((CBuffView)(this)).Type = (cfg.buff.EBuffViewType)(((ByteBuf)(_buf)).ReadInt());
			((CBuffView)(this)).Token = (cfg.token.ETokenType)(((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CBuffView)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((CBuffView)(this)).Level = (((ByteBuf)(_buf)).ReadInt());
			((CBuffView)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
			((CBuffView)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
			((CBuffView)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
			((CBuffView)(this)).Type = (cfg.buff.EBuffViewType)(((ByteBuf)(_buf)).ReadInt());
			((CBuffView)(this)).Token = (cfg.token.ETokenType)(((ByteBuf)(_buf)).ReadInt());
		}

		public static CBuffView DeserializeCBuffView(ByteBuf _buf)
		{
			return new CBuffView(_buf);
		}

		public override int GetTypeId()
		{
			return 954640160;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[0x7FE0CA88 ^ 2145438343];
			array[0] = "{ Id:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CBuffView)(this)).Id.ToString();
			array[2] = ",Level:";
			array[3] = ((CBuffView)(this)).Level.ToString();
			array[4] = ",Name:";
			array[5] = ((CBuffView)(this)).Name;
			array[6] = ",Desc:";
			array[7] = ((CBuffView)(this)).Desc;
			array[8] = ",Icon:";
			array[9] = ((CBuffView)(this)).Icon;
			array[ExprUtility.Add((-201418147), (201418157))] = ",Type:";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = ((CBuffView)(this)).Type.ToString();
			array[12] = ",Token:";
			array[13] = ((CBuffView)(this)).Token.ToString();
			array[14] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CBuffView)(this)).Name.ToString();
		}
	}
}
