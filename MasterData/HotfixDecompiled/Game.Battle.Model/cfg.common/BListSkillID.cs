namespace cfg.common
{
	[Serializable]
	[Name("list_skillID", 0)]
	public sealed class BListSkillID : BParam
	{
		[ExcelInLine(";")]
		[fsSerializeAs("value")]
		[LubanName("value")]
		private List<int> __value;

		public const int __ID__ = -128180689;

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

		public BListSkillID(string name, List<int> value)
			: base(name)
		{
			__value = value;
		}

		public BListSkillID(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1925_default;
			__obf_state_1925_0:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.common.BListSkillID)(this)).Value.Add(item);
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0060;
				}
			__obf_state_1925_2:
				if (num3 < num2)
				{
					goto __obf_state_1925_0;
				}
				return;
			__obf_state_1925_default:
				{
					base..ctor(_buf);
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.common.BListSkillID)(this)).Value = (List<int>)(new List<int>(num2));
					num3 = 0;
					goto IL_0060;
				}
			IL_0060:
				goto __obf_state_1925_2;


		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_1926_default;
			__obf_state_1926_0:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.common.BListSkillID)(this)).Value.Add(item);
					num2 += 1;
					goto IL_0092;
				}
			__obf_state_1926_default:
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.common.BListSkillID)(this)).Value = (List<int>)(new List<int>(num3));
				num2 = 0;
				goto IL_0092;
			__obf_state_1926_1:
				{
					if (num2 < num3)
					{
						goto __obf_state_1926_0;
					}
					return;
				}
			IL_0092:
				goto __obf_state_1926_1;


		}

		public static BListSkillID DeserializeBListSkillID(ByteBuf _buf)
		{
			return new BListSkillID(_buf);
		}

		public override int GetTypeId()
		{
			return -128180689;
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
			array[3] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.common.BListSkillID)(this)).Value));
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ((cfg.common.BParam)(this)).Name.ToString();
		}

		public override BParam DeepClone()
		{
			int num = 0;
			BListSkillID bListSkillID = default;
			while (true)
			{
				switch (num)
				{
				default:
					bListSkillID = (BListSkillID)MemberwiseClone();
					if (((cfg.common.BListSkillID)(this)).Value != null)
					{
						goto IL_001e;
					}
					break;
				case 1:
					((cfg.common.BListSkillID)(bListSkillID)).Value = (List<int>)(new List<int>(((cfg.common.BListSkillID)(this)).Value));
					break;
				}
				break;
				IL_001e:
				num = 1;
			}
			return bListSkillID;
		}
	}
}
