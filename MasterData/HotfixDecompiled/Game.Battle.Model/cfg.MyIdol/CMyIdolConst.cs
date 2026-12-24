namespace cfg.MyIdol
{
	[Serializable]
	[Name("我推模块常量", 0)]
	public sealed class CMyIdolConst : BeanBase
	{
		[fsSerializeAs("ExpPerLetter")]
		[LubanName("ExpPerLetter")]
		private int __ExpPerLetter;

		[fsSerializeAs("ExpPerLevel")]
		[LubanName("ExpPerLevel")]
		private int __ExpPerLevel;

		[fsSerializeAs("RedPointThreshold")]
		[LubanName("RedPointThreshold")]
		private int __RedPointThreshold;

		[fsSerializeAs("RedPointHourThreshold")]
		[LubanName("RedPointHourThreshold")]
		private int __RedPointHourThreshold;

		[fsSerializeAs("OptLetterNum")]
		[LubanName("OptLetterNum")]
		private List<int> __OptLetterNum;

		public const int __ID__ = -933717242;

		public int ExpPerLetter
		{
			get
			{
				return __ExpPerLetter;
			}
			set
			{
				__ExpPerLetter = value;
			}
		}

		public int ExpPerLevel
		{
			get
			{
				return __ExpPerLevel;
			}
			set
			{
				__ExpPerLevel = value;
			}
		}

		public int RedPointThreshold
		{
			get
			{
				return __RedPointThreshold;
			}
			set
			{
				__RedPointThreshold = value;
			}
		}

		public int RedPointHourThreshold
		{
			get
			{
				return __RedPointHourThreshold;
			}
			set
			{
				__RedPointHourThreshold = value;
			}
		}

		public List<int> OptLetterNum
		{
			get
			{
				return __OptLetterNum;
			}
			set
			{
				__OptLetterNum = value;
			}
		}

		public CMyIdolConst(ByteBuf _buf)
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
					((cfg.MyIdol.CMyIdolConst)(this)).ExpPerLetter = (((ByteBuf)(_buf)).ReadInt());
					((cfg.MyIdol.CMyIdolConst)(this)).ExpPerLevel = (((ByteBuf)(_buf)).ReadInt());
					((cfg.MyIdol.CMyIdolConst)(this)).RedPointThreshold = (((ByteBuf)(_buf)).ReadInt());
					((cfg.MyIdol.CMyIdolConst)(this)).RedPointHourThreshold = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.MyIdol.CMyIdolConst)(this)).OptLetterNum = (List<int>)(new List<int>(num3));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 1:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.MyIdol.CMyIdolConst)(this)).OptLetterNum.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				case 2:
					if (num2 < num3)
					{
						num = 1;
						continue;
					}
					return;
				}
				num = 2;
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.MyIdol.CMyIdolConst)(this)).OptLetterNum.Add(item);
					num3 = ExprUtility.Add((num3), (1));
					break;
				}
				case 2:
					if (num3 >= num2)
					{
						return;
					}
					num = 1;
					continue;
				default:
					((cfg.MyIdol.CMyIdolConst)(this)).ExpPerLetter = (((ByteBuf)(_buf)).ReadInt());
					((cfg.MyIdol.CMyIdolConst)(this)).ExpPerLevel = (((ByteBuf)(_buf)).ReadInt());
					((cfg.MyIdol.CMyIdolConst)(this)).RedPointThreshold = (((ByteBuf)(_buf)).ReadInt());
					((cfg.MyIdol.CMyIdolConst)(this)).RedPointHourThreshold = (((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.MyIdol.CMyIdolConst)(this)).OptLetterNum = (List<int>)(new List<int>(num2));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					break;
				}
				num = 2;
			}
		}

		public static CMyIdolConst DeserializeCMyIdolConst(ByteBuf _buf)
		{
			return new CMyIdolConst(_buf);
		}

		public override int GetTypeId()
		{
			return -933717242;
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
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ ExpPerLetter:";
			array[1] = ((cfg.MyIdol.CMyIdolConst)(this)).ExpPerLetter.ToString();
			array[2] = ",ExpPerLevel:";
			array[3] = ((cfg.MyIdol.CMyIdolConst)(this)).ExpPerLevel.ToString();
			array[4] = ",RedPointThreshold:";
			array[5] = ((cfg.MyIdol.CMyIdolConst)(this)).RedPointThreshold.ToString();
			array[6] = ",RedPointHourThreshold:";
			array[7] = ((cfg.MyIdol.CMyIdolConst)(this)).RedPointHourThreshold.ToString();
			array[8] = ",OptLetterNum:";
			array[9] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.MyIdol.CMyIdolConst)(this)).OptLetterNum));
			array[ExprUtility.Add((-201418147), (201418157))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
