namespace cfg.vkey
{
	[Serializable]
	[Name("", 0)]
	public sealed class CVKeyTemplate : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("name")]
		[LubanName("name")]
		private string __name;

		[fsSerializeAs("vkey_elements")]
		[LubanName("vkey_elements")]
		private EInputKey[] __vkey_elements;

		[fsSerializeAs("and")]
		[LubanName("and")]
		private bool __and;

		public const int __ID__ = 716827265;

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

		public EInputKey[] VkeyElements
		{
			get
			{
				return __vkey_elements;
			}
			set
			{
				__vkey_elements = value;
			}
		}

		public bool And
		{
			get
			{
				return __and;
			}
			set
			{
				__and = value;
			}
		}

		public CVKeyTemplate(ByteBuf _buf)
		{
			int num = 3;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					EInputKey eInputKey = (EInputKey)((ByteBuf)(_buf)).ReadInt();
					((CVKeyTemplate)(this)).VkeyElements[num2] = eInputKey;
					num2 += 1;
					goto IL_0060;
				}
				default:
					base..ctor();
					((CVKeyTemplate)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((CVKeyTemplate)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CVKeyTemplate)(this)).VkeyElements = (new EInputKey[num3]);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0060;
				case 2:
					num = ((num2 >= num3) ? 0 : 1);
					break;
				case 0:
					{
						((CVKeyTemplate)(this)).And = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						return;
					}
					IL_0060:
					num = 2;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 3;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					EInputKey eInputKey = (EInputKey)((ByteBuf)(_buf)).ReadInt();
					((CVKeyTemplate)(this)).VkeyElements[num3] = eInputKey;
					num3 += 1;
					goto IL_0050;
				}
				case 2:
					num = ((num3 >= num2) ? 0 : 1);
					break;
				default:
					((CVKeyTemplate)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((CVKeyTemplate)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CVKeyTemplate)(this)).VkeyElements = (new EInputKey[num2]);
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0050;
				case 0:
					{
						((CVKeyTemplate)(this)).And = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						return;
					}
					IL_0050:
					num = 2;
					break;
				}
			}
		}

		public static CVKeyTemplate DeserializeCVKeyTemplate(ByteBuf _buf)
		{
			return new CVKeyTemplate(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((-201913909), (2143503203));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[9];
			array[0] = "{ Id:";
			array[1] = ((CVKeyTemplate)(this)).Id.ToString();
			array[2] = ",Name:";
			array[3] = ((CVKeyTemplate)(this)).Name;
			array[4] = ",VkeyElements:";
			array[5] = StringUtil.CollectionToString((IEnumerable<EInputKey>)(((CVKeyTemplate)(this)).VkeyElements));
			array[6] = ",And:";
			array[7] = ((CVKeyTemplate)(this)).And.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CVKeyTemplate)(this)).Name.ToString();
		}
	}
}
