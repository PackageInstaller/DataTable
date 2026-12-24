namespace cfg.common
{
	[Serializable]
	[Name("list_int", 0)]
	public sealed class BListInt : BParam
	{
		[ExcelInLine(";")]
		[fsSerializeAs("value")]
		[LubanName("value")]
		private List<int> __value;

		public const int __ID__ = -460051342;

		public List<int> Value
		{
			get
			{
				return __value;
			}
			set
			{
				__value = value;
			}
		}

		public BListInt(string name, List<int> value)
			: base(name)
		{
			__value = value;
		}

		public BListInt(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1924_default;
			__obf_state_1924_default:
				base..ctor(_buf);
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.common.BListInt)(this)).Value = (List<int>)(new List<int>(num3));
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_006d;
			__obf_state_1924_1:
				if (num2 < num3)
				{
					goto __obf_state_1924_2;
				}
				return;
			__obf_state_1924_2:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.common.BListInt)(this)).Value.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_006d;
				}
			IL_006d:
				goto __obf_state_1924_1;


		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 >= num3)
					{
						return;
					}
					num = 1;
					continue;
				default:
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.common.BListInt)(this)).Value = (List<int>)(new List<int>(num3));
					num2 = 0;
					break;
				case 1:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.common.BListInt)(this)).Value.Add(item);
					num2 += 1;
					break;
				}
				}
				num = 0;
			}
		}

		public static BListInt DeserializeBListInt(ByteBuf _buf)
		{
			return new BListInt(_buf);
		}

		public override int GetTypeId()
		{
			return -460051342;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.common.BParam)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.common.BParam)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ Name:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.common.BParam)(this)).Name;
			array[2] = ",Value:";
			array[3] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.common.BListInt)(this)).Value));
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ((cfg.common.BParam)(this)).Name.ToString();
		}

		public override BParam DeepClone()
		{
			int num = 1;
			BListInt bListInt = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((cfg.common.BListInt)(bListInt)).Value = (List<int>)(new List<int>(((cfg.common.BListInt)(this)).Value));
					break;
				default:
					bListInt = (BListInt)MemberwiseClone();
					if (((cfg.common.BListInt)(this)).Value != null)
					{
						goto IL_0056;
					}
					break;
				}
				break;
				IL_0056:
				num = 0;
			}
			return bListInt;
		}
	}
}
