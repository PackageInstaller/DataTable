namespace cfg.common
{
	[Serializable]
	[Name("", 0)]
	public sealed class TextStyle : BeanBase
	{
		[fsSerializeAs("styleType")]
		[LubanName("styleType")]
		private ETextStyle __styleType;

		[fsSerializeAs("defaultColor")]
		[LubanName("defaultColor")]
		private string __defaultColor;

		[fsSerializeAs("TextMapping")]
		[LubanName("TextMapping")]
		private Dictionary<string, string> __TextMapping;

		public const int __ID__ = 1496551457;

		public ETextStyle StyleType
		{
			get
			{
				return __styleType;
			}
			set
			{
				__styleType = value;
			}
		}

		public string DefaultColor
		{
			get
			{
				return __defaultColor;
			}
			set
			{
				__defaultColor = value;
			}
		}

		public Dictionary<string, string> TextMapping
		{
			get
			{
				return __TextMapping;
			}
			set
			{
				__TextMapping = value;
			}
		}

		public TextStyle(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1934_default;
			__obf_state_1934_0:
				{
					string key = ((ByteBuf)(_buf)).ReadString();
					string value = ((ByteBuf)(_buf)).ReadString();
					((TextStyle)(this)).TextMapping.Add(key, value);
					num3 += 1;
					goto IL_001c;
				}
			__obf_state_1934_2:
				if (num3 < num2)
				{
					goto __obf_state_1934_0;
				}
				return;
			__obf_state_1934_default:
				{
					base..ctor();
					((TextStyle)(this)).StyleType = (cfg.common.ETextStyle)(((ByteBuf)(_buf)).ReadInt());
					((TextStyle)(this)).DefaultColor = (string)(((ByteBuf)(_buf)).ReadString());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((TextStyle)(this)).TextMapping = (Dictionary<string, string>)(new Dictionary<string, string>(ExprUtility.Divide((num2 * 3), (2))));
					num3 = 0;
					goto IL_001c;
				}
			IL_001c:
				goto __obf_state_1934_2;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_1935_default;
			__obf_state_1935_0:
				{
					string key = ((ByteBuf)(_buf)).ReadString();
					string value = ((ByteBuf)(_buf)).ReadString();
					((TextStyle)(this)).TextMapping.Add(key, value);
					num2 += 1;
					goto IL_001c;
				}
			__obf_state_1935_default:
				((TextStyle)(this)).StyleType = (cfg.common.ETextStyle)(((ByteBuf)(_buf)).ReadInt());
				((TextStyle)(this)).DefaultColor = (string)(((ByteBuf)(_buf)).ReadString());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((TextStyle)(this)).TextMapping = (Dictionary<string, string>)(new Dictionary<string, string>(num3 * 3 / 2));
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_001c;
			__obf_state_1935_2:
				{
					if (num2 < num3)
					{
						goto __obf_state_1935_0;
					}
					return;
				}
			IL_001c:
				goto __obf_state_1935_2;


		}

		public static TextStyle DeserializeTextStyle(ByteBuf _buf)
		{
			return new TextStyle(_buf);
		}

		public override int GetTypeId()
		{
			return 1496551457;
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
			array[0] = "{ StyleType:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((TextStyle)(this)).StyleType.ToString();
			array[2] = ",DefaultColor:";
			array[3] = ((TextStyle)(this)).DefaultColor;
			array[4] = ",TextMapping:";
			array[5] = StringUtil.CollectionToString((IDictionary<string, string>)(((TextStyle)(this)).TextMapping));
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
