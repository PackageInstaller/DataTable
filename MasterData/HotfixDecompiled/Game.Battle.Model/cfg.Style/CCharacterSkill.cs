namespace cfg.Style
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCharacterSkill : BeanBase
	{
		[fsSerializeAs("configID")]
		[LubanName("configID")]
		private int __configID;

		[fsSerializeAs("SkillID")]
		[LubanName("SkillID")]
		private int __SkillID;

		[fsSerializeAs("name")]
		[LubanName("name")]
		private string __name;

		[fsSerializeAs("Icon")]
		[LubanName("Icon")]
		private string __Icon;

		[fsSerializeAs("ConditionStyleIDs")]
		[LubanName("ConditionStyleIDs")]
		private int[] __ConditionStyleIDs;

		[fsSerializeAs("UnlockShowValue")]
		[LubanName("UnlockShowValue")]
		private int __UnlockShowValue;

		[fsSerializeAs("Desc")]
		[LubanName("Desc")]
		private string __Desc;

		[fsSerializeAs("VideoPath")]
		[LubanName("VideoPath")]
		private string __VideoPath;

		[fsSerializeAs("WWiseID")]
		[LubanName("WWiseID")]
		private int __WWiseID;

		public const int __ID__ = -427158162;

		public int ConfigID
		{
			get
			{
				return __configID;
			}
			set
			{
				__configID = value;
			}
		}

		public int SkillID
		{
			get
			{
				return __SkillID;
			}
			set
			{
				__SkillID = value;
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

		public int[] ConditionStyleIDs
		{
			get
			{
				return __ConditionStyleIDs;
			}
			set
			{
				__ConditionStyleIDs = value;
			}
		}

		public int UnlockShowValue
		{
			get
			{
				return __UnlockShowValue;
			}
			set
			{
				__UnlockShowValue = value;
			}
		}

		public string Desc
		{
			get
			{
				return __Desc;
			}
			set
			{
				__Desc = value;
			}
		}

		public string VideoPath
		{
			get
			{
				return __VideoPath;
			}
			set
			{
				__VideoPath = value;
			}
		}

		public int WWiseID
		{
			get
			{
				return __WWiseID;
			}
			set
			{
				__WWiseID = value;
			}
		}

		public CCharacterSkill(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					int num4 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.Style.CCharacterSkill)(this)).ConditionStyleIDs[num2] = num4;
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00f6;
				}
				default:
					base..ctor();
					((cfg.Style.CCharacterSkill)(this)).ConfigID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Style.CCharacterSkill)(this)).SkillID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Style.CCharacterSkill)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Style.CCharacterSkill)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Style.CCharacterSkill)(this)).ConditionStyleIDs = (new int[num3]);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00f6;
				case 2:
					num = ((num2 < num3) ? 0 : 3);
					break;
				case 3:
					{
						((cfg.Style.CCharacterSkill)(this)).UnlockShowValue = (((ByteBuf)(_buf)).ReadInt());
						((cfg.Style.CCharacterSkill)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
						((cfg.Style.CCharacterSkill)(this)).VideoPath = (string)(((ByteBuf)(_buf)).ReadString());
						((cfg.Style.CCharacterSkill)(this)).WWiseID = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_00f6:
					num = 2;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 1;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((num3 >= num2) ? 3 : 2);
					break;
				case 2:
				{
					int num4 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.Style.CCharacterSkill)(this)).ConditionStyleIDs[num3] = num4;
					num3 += 1;
					goto IL_00fd;
				}
				default:
					((cfg.Style.CCharacterSkill)(this)).ConfigID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Style.CCharacterSkill)(this)).SkillID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Style.CCharacterSkill)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Style.CCharacterSkill)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Style.CCharacterSkill)(this)).ConditionStyleIDs = (new int[num2]);
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00fd;
				case 3:
					{
						((cfg.Style.CCharacterSkill)(this)).UnlockShowValue = (((ByteBuf)(_buf)).ReadInt());
						((cfg.Style.CCharacterSkill)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
						((cfg.Style.CCharacterSkill)(this)).VideoPath = (string)(((ByteBuf)(_buf)).ReadString());
						((cfg.Style.CCharacterSkill)(this)).WWiseID = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_00fd:
					num = 0;
					break;
				}
			}
		}

		public static CCharacterSkill DeserializeCCharacterSkill(ByteBuf _buf)
		{
			return new CCharacterSkill(_buf);
		}

		public override int GetTypeId()
		{
			return -427158162;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[19];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ ConfigID:";
			array[1] = ((cfg.Style.CCharacterSkill)(this)).ConfigID.ToString();
			array[2] = ",SkillID:";
			array[3] = ((cfg.Style.CCharacterSkill)(this)).SkillID.ToString();
			array[4] = ",Name:";
			array[5] = ((cfg.Style.CCharacterSkill)(this)).Name;
			array[6] = ",Icon:";
			array[7] = ((cfg.Style.CCharacterSkill)(this)).Icon;
			array[8] = ",ConditionStyleIDs:";
			array[9] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.Style.CCharacterSkill)(this)).ConditionStyleIDs));
			array[ExprUtility.Add((-201418147), (201418157))] = ",UnlockShowValue:";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = ((cfg.Style.CCharacterSkill)(this)).UnlockShowValue.ToString();
			array[12] = ",Desc:";
			array[13] = ((cfg.Style.CCharacterSkill)(this)).Desc;
			array[14] = ",VideoPath:";
			array[0x7FE0CA88 ^ 2145438343] = ((cfg.Style.CCharacterSkill)(this)).VideoPath;
			array[16] = ",WWiseID:";
			array[17] = ((cfg.Style.CCharacterSkill)(this)).WWiseID.ToString();
			array[18] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((cfg.Style.CCharacterSkill)(this)).Name.ToString();
		}
	}
}
