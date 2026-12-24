namespace cfg.numeric
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCharacterNumeric : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("level")]
		[LubanName("level")]
		private int __level;

		[fsSerializeAs("numeric_map")]
		[LubanName("numeric_map")]
		private Dictionary<ENumericId, FP> __numeric_map;

		public const int __ID__ = 1801656678;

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

		public Dictionary<ENumericId, FP> NumericMap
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

		public CCharacterNumeric(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num3 < num2)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
				{
					ENumericId key = (ENumericId)((ByteBuf)(_buf)).ReadInt();
					FP value = ((ByteBuf)(_buf)).ReadFP64();
					((cfg.numeric.CCharacterNumeric)(this)).NumericMap.Add(key, value);
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				default:
					base..ctor();
					((cfg.numeric.CCharacterNumeric)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((cfg.numeric.CCharacterNumeric)(this)).Level = (((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.numeric.CCharacterNumeric)(this)).NumericMap = (Dictionary<cfg.numeric.ENumericId, FP>)(new Dictionary<ENumericId, FP>(num2 * 3 / 2));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					break;
				}
				num = 2;
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1591_default;
			__obf_state_1591_2:
				{
					ENumericId key = (ENumericId)((ByteBuf)(_buf)).ReadInt();
					FP value = ((ByteBuf)(_buf)).ReadFP64();
					((cfg.numeric.CCharacterNumeric)(this)).NumericMap.Add(key, value);
					num3 += 1;
					goto IL_0062;
				}
			__obf_state_1591_1:
				if (num3 >= num2)
				{
					return;
				}
				goto __obf_state_1591_2;
			__obf_state_1591_default:
				{
					((cfg.numeric.CCharacterNumeric)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((cfg.numeric.CCharacterNumeric)(this)).Level = (((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.numeric.CCharacterNumeric)(this)).NumericMap = (Dictionary<cfg.numeric.ENumericId, FP>)(new Dictionary<ENumericId, FP>(ExprUtility.Divide((num2 * 3), (2))));
					num3 = 0;
					goto IL_0062;
				}
			IL_0062:
				goto __obf_state_1591_1;


		}

		public static CCharacterNumeric DeserializeCCharacterNumeric(ByteBuf _buf)
		{
			return new CCharacterNumeric(_buf);
		}

		public override int GetTypeId()
		{
			return 1801656678;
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
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Id:";
			array[1] = ((cfg.numeric.CCharacterNumeric)(this)).Id.ToString();
			array[2] = ",Level:";
			array[3] = ((cfg.numeric.CCharacterNumeric)(this)).Level.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",NumericMap:";
			array[5] = StringUtil.CollectionToString((IDictionary<cfg.numeric.ENumericId, FP>)(((cfg.numeric.CCharacterNumeric)(this)).NumericMap));
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
