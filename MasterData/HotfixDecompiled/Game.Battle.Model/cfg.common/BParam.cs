namespace cfg.common
{
	[Serializable]
	[DeepCloneRoot]
	public abstract class BParam : BeanBase
	{
		[ExcelCellOrder(-10)]
		[fsSerializeAs("name")]
		[LubanName("name")]
		private string __name;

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

		public BParam(string name)
		{
			__name = name;
		}

		public static BParam Get(System.Type t, string name)
		{
			int num = 13;
			while (true)
			{
				switch (num)
				{
				case 11:
					num = ((t == typeof(BFP)) ? 2 : 5);
					break;
				case 9:
					return new BString(name, "");
				case 2:
					return new BFP(name, (FP)(0));
				case 4:
					return new BInt(name, 0);
				case 6:
					if (t == typeof(BListSkillID))
					{
						num = 0;
						break;
					}
					return null;
				case 5:
					num = ((t == typeof(BInt)) ? 4 : 10);
					break;
				case 0:
					return new BListSkillID(name, new List<int>());
				case 8:
					return new BListInt(name, new List<int>());
				case 3:
					return new BBool(name, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
				case 12:
					num = ((!(t == typeof(BListInt))) ? 6 : 8);
					break;
				case 10:
					num = ((!(t == typeof(BSkillID))) ? 7 : 1);
					break;
				default:
					num = ((t == typeof(BBool)) ? 3 : 11);
					break;
				case 1:
					return new BSkillID(name, ExprUtility.Multiply((-1691519837), (0)));
				case 7:
					num = ((t == typeof(BString)) ? 9 : 12);
					break;
				}
			}
		}

		public BParam(ByteBuf _buf)
		{
			((cfg.common.BParam)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.common.BParam)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static BParam DeserializeBParam(ByteBuf _buf)
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((num2 > -128180689) ? 18 : 11);
					continue;
				case 2:
					if (num2 != ExprUtility.Xor((448309810), (-542256453)))
					{
						break;
					}
					num = 6;
					continue;
				case 0:
					return new BListInt(_buf);
				case 1:
					num = ((num2 <= (0x1AB8AA32 ^ -542256453)) ? 9 : 13);
					continue;
				case 17:
					if (num2 == (1505324333))
					{
						num = 15;
						continue;
					}
					break;
				case 16:
					return new BInt(_buf);
				case 9:
					num = ((num2 == (0x521B0B3 ^ -1889723709)) ? 16 : 2);
					continue;
				case 7:
					return new BSingle(_buf);
				default:
					num2 = ((ByteBuf)(_buf)).ReadInt();
					num = ((num2 <= -230238681) ? 1 : 4);
					continue;
				case 14:
					return new BFP(_buf);
				case 6:
					return new BBool(_buf);
				case 3:
					if (num2 == -230238681)
					{
						num = 7;
						continue;
					}
					break;
				case 10:
					return new BString(_buf);
				case 13:
					num = ((num2 == (-460051342)) ? 0 : 3);
					continue;
				case 11:
					num = ((num2 != -219958800) ? 12 : 10);
					continue;
				case 5:
					return new BListSkillID(_buf);
				case 12:
					if (num2 == ExprUtility.Multiply((-163731543), (-1401790953)))
					{
						num = 5;
						continue;
					}
					break;
				case 18:
					num = ((num2 != ExprUtility.Xor((967433394), (2132933307))) ? 17 : 14);
					continue;
				case 15:
					return new BSkillID(_buf);
				}
				break;
			}
			throw new Bright.Serialization.SerializationException();
		}

		public virtual void Resolve(Dictionary<string, object> _tables)
		{
		}

		public virtual void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			return "{ Name:" + ((cfg.common.BParam)(this)).Name + ",}";
		}

		public string DisplayName()
		{
			return ((cfg.common.BParam)(this)).Name.ToString();
		}

		public abstract BParam DeepClone();
	}
}
