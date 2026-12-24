namespace cfg.character
{
	[Serializable]
	[Name("", 0)]
	public sealed class CRelation : BeanBase
	{
		[fsSerializeAs("configId")]
		[LubanName("configId")]
		private int __configId;

		[fsSerializeAs("numeric_map")]
		[LubanName("numeric_map")]
		private Dictionary<int, FP> __numeric_map;

		public const int __ID__ = -862430502;

		public int ConfigId
		{
			get
			{
				return __configId;
			}
			set
			{
				__configId = value;
			}
		}

		public Dictionary<int, FP> NumericMap
		{
			get
			{
				return __numeric_map;
			}
			set
			{
				__numeric_map = value;
			}
		}

		public CRelation(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					((CRelation)(this)).ConfigId = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CRelation)(this)).NumericMap = (Dictionary<int, FP>)(new Dictionary<int, FP>(ExprUtility.Divide((ExprUtility.Multiply((num3), (3))), (2))));
					num2 = 0;
					break;
				case 2:
					if (num2 >= num3)
					{
						return;
					}
					num = 1;
					continue;
				case 1:
				{
					int key = ((ByteBuf)(_buf)).ReadInt();
					FP value = ((ByteBuf)(_buf)).ReadFP64();
					((CRelation)(this)).NumericMap.Add(key, value);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				}
				num = 2;
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1914_default;
			__obf_state_1914_default:
				((CRelation)(this)).ConfigId = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((CRelation)(this)).NumericMap = (Dictionary<int, FP>)(new Dictionary<int, FP>(ExprUtility.Multiply((num3), (3)) / 2));
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_001c;
			__obf_state_1914_2:
				{
					int key = ((ByteBuf)(_buf)).ReadInt();
					FP value = ((ByteBuf)(_buf)).ReadFP64();
					((CRelation)(this)).NumericMap.Add(key, value);
					num2 += 1;
					goto IL_001c;
				}
			__obf_state_1914_1:
				{
					if (num2 >= num3)
					{
						return;
					}
					goto __obf_state_1914_2;
				}
			IL_001c:
				goto __obf_state_1914_1;


		}

		public static CRelation DeserializeCRelation(ByteBuf _buf)
		{
			return new CRelation(_buf);
		}

		public override int GetTypeId()
		{
			return -862430502;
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
			array[0] = "{ ConfigId:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CRelation)(this)).ConfigId.ToString();
			array[2] = ",NumericMap:";
			array[3] = StringUtil.CollectionToString((IDictionary<int, FP>)(((CRelation)(this)).NumericMap));
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
