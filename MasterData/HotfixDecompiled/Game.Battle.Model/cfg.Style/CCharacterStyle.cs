namespace cfg.Style
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCharacterStyle : BeanBase
	{
		[fsSerializeAs("configID")]
		[LubanName("configID")]
		private int __configID;

		[fsSerializeAs("StyleID")]
		[LubanName("StyleID")]
		private int __StyleID;

		[fsSerializeAs("name")]
		[LubanName("name")]
		private string __name;

		[fsSerializeAs("Icon")]
		[LubanName("Icon")]
		private string __Icon;

		[fsSerializeAs("DefaultPSkillID")]
		[LubanName("DefaultPSkillID")]
		private int[] __DefaultPSkillID;

		[fsSerializeAs("ChangeType")]
		[LubanName("ChangeType")]
		private EStyleChangeType __ChangeType;

		[fsSerializeAs("Desc")]
		[LubanName("Desc")]
		private string __Desc;

		[fsSerializeAs("StyleToken")]
		[LubanName("StyleToken")]
		private List<cfg.token.ETokenType> __StyleToken;

		[fsSerializeAs("VideoPath")]
		[LubanName("VideoPath")]
		private string __VideoPath;

		[fsSerializeAs("WWiseID")]
		[LubanName("WWiseID")]
		private int __WWiseID;

		[fsSerializeAs("SkillIDs")]
		[LubanName("SkillIDs")]
		private int[] __SkillIDs;

		[fsSerializeAs("Tag")]
		[LubanName("Tag")]
		private EStyleTag __Tag;

		[fsSerializeAs("ExtraProfessionTags")]
		[LubanName("ExtraProfessionTags")]
		private EStyleTag[] __ExtraProfessionTags;

		public const int __ID__ = -426874674;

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

		public int StyleID
		{
			get
			{
				return __StyleID;
			}
			set
			{
				__StyleID = value;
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

		public int[] DefaultPSkillID
		{
			get
			{
				return __DefaultPSkillID;
			}
			set
			{
				__DefaultPSkillID = value;
			}
		}

		public EStyleChangeType ChangeType
		{
			get
			{
				return __ChangeType;
			}
			set
			{
				__ChangeType = value;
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

		public List<cfg.token.ETokenType> StyleToken
		{
			get
			{
				return __StyleToken;
			}
			set
			{
				__StyleToken = value;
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

		public int[] SkillIDs
		{
			get
			{
				return __SkillIDs;
			}
			set
			{
				__SkillIDs = value;
			}
		}

		public EStyleTag Tag
		{
			get
			{
				return __Tag;
			}
			set
			{
				__Tag = value;
			}
		}

		public EStyleTag[] ExtraProfessionTags
		{
			get
			{
				return __ExtraProfessionTags;
			}
			set
			{
				__ExtraProfessionTags = value;
			}
		}

		public CCharacterStyle(ByteBuf _buf)
		{
			int num = 3;
			int num5 = default;
			int num4 = default;
			int num10 = default;
			int num3 = default;
			int num9 = default;
			int num7 = default;
			int num6 = default;
			int num8 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((num5 < num4) ? 7 : 6);
					break;
				case 7:
				{
					int num11 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.Style.CCharacterStyle)(this)).SkillIDs[num5] = num11;
					num5 += 1;
					goto IL_0178;
				}
				default:
					base..ctor();
					((cfg.Style.CCharacterStyle)(this)).ConfigID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Style.CCharacterStyle)(this)).StyleID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Style.CCharacterStyle)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Style.CCharacterStyle)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
					num10 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Style.CCharacterStyle)(this)).DefaultPSkillID = (new int[num10]);
					num3 = 0;
					goto IL_037a;
				case 11:
				{
					EStyleTag eStyleTag = (EStyleTag)((ByteBuf)(_buf)).ReadInt();
					((cfg.Style.CCharacterStyle)(this)).ExtraProfessionTags[num9] = eStyleTag;
					num9 = ExprUtility.Add((num9), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0203;
				}
				case 10:
					num = ((num7 >= num6) ? 1 : 8);
					break;
				case 8:
				{
					cfg.token.ETokenType item = (cfg.token.ETokenType)((ByteBuf)(_buf)).ReadInt();
					((cfg.Style.CCharacterStyle)(this)).StyleToken.Add(item);
					num7 += 1;
					goto IL_0080;
				}
				case 4:
					if (num9 < num8)
					{
						num = 11;
						break;
					}
					return;
				case 9:
					num = ((num3 >= num10) ? 5 : 2);
					break;
				case 6:
					((cfg.Style.CCharacterStyle)(this)).Tag = (cfg.Style.EStyleTag)(((ByteBuf)(_buf)).ReadInt());
					num8 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Style.CCharacterStyle)(this)).ExtraProfessionTags = (new EStyleTag[num8]);
					num9 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0203;
				case 5:
					((cfg.Style.CCharacterStyle)(this)).ChangeType = (cfg.Style.EStyleChangeType)(((ByteBuf)(_buf)).ReadInt());
					((cfg.Style.CCharacterStyle)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
					num6 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Style.CCharacterStyle)(this)).StyleToken = (List<cfg.token.ETokenType>)(new List<cfg.token.ETokenType>(num6));
					num7 = 0;
					goto IL_0080;
				case 1:
					((cfg.Style.CCharacterStyle)(this)).VideoPath = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Style.CCharacterStyle)(this)).WWiseID = (((ByteBuf)(_buf)).ReadInt());
					num4 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Style.CCharacterStyle)(this)).SkillIDs = (new int[num4]);
					num5 = 0;
					goto IL_0178;
				case 2:
					{
						int num2 = ((ByteBuf)(_buf)).ReadInt();
						((cfg.Style.CCharacterStyle)(this)).DefaultPSkillID[num3] = num2;
						num3 += 1;
						goto IL_037a;
					}
					IL_037a:
					num = 9;
					break;
					IL_0080:
					num = 10;
					break;
					IL_0178:
					num = 0;
					break;
					IL_0203:
					num = 4;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 6;
			int num10 = default;
			int num9 = default;
			int num3 = default;
			int num5 = default;
			int num2 = default;
			int num6 = default;
			int num4 = default;
			int num8 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					((cfg.Style.CCharacterStyle)(this)).Tag = (cfg.Style.EStyleTag)(((ByteBuf)(_buf)).ReadInt());
					num10 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Style.CCharacterStyle)(this)).ExtraProfessionTags = (new EStyleTag[num10]);
					num9 = 0;
					goto IL_0142;
				case 8:
				{
					int num11 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.Style.CCharacterStyle)(this)).SkillIDs[num3] = num11;
					num3 += 1;
					break;
				}
				case 10:
					if (num9 >= num10)
					{
						return;
					}
					num = 11;
					continue;
				case 1:
				{
					int num7 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.Style.CCharacterStyle)(this)).DefaultPSkillID[num5] = num7;
					num5 += 1;
					goto IL_00f0;
				}
				case 9:
					num = ((num3 >= num2) ? 7 : 8);
					continue;
				default:
					((cfg.Style.CCharacterStyle)(this)).ConfigID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Style.CCharacterStyle)(this)).StyleID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Style.CCharacterStyle)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Style.CCharacterStyle)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
					num6 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Style.CCharacterStyle)(this)).DefaultPSkillID = (new int[num6]);
					num5 = 0;
					goto IL_00f0;
				case 2:
					num = ((num4 >= num8) ? 3 : 4);
					continue;
				case 11:
				{
					EStyleTag eStyleTag = (EStyleTag)((ByteBuf)(_buf)).ReadInt();
					((cfg.Style.CCharacterStyle)(this)).ExtraProfessionTags[num9] = eStyleTag;
					num9 = ExprUtility.Add((num9), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0142;
				}
				case 5:
					((cfg.Style.CCharacterStyle)(this)).ChangeType = (cfg.Style.EStyleChangeType)(((ByteBuf)(_buf)).ReadInt());
					((cfg.Style.CCharacterStyle)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
					num8 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Style.CCharacterStyle)(this)).StyleToken = (List<cfg.token.ETokenType>)(new List<cfg.token.ETokenType>(num8));
					num4 = 0;
					goto IL_00d8;
				case 0:
					num = ((num5 >= num6) ? 5 : 1);
					continue;
				case 4:
				{
					cfg.token.ETokenType item = (cfg.token.ETokenType)((ByteBuf)(_buf)).ReadInt();
					((cfg.Style.CCharacterStyle)(this)).StyleToken.Add(item);
					num4 += 1;
					goto IL_00d8;
				}
				case 3:
					{
						((cfg.Style.CCharacterStyle)(this)).VideoPath = (string)(((ByteBuf)(_buf)).ReadString());
						((cfg.Style.CCharacterStyle)(this)).WWiseID = (((ByteBuf)(_buf)).ReadInt());
						num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
						((cfg.Style.CCharacterStyle)(this)).SkillIDs = (new int[num2]);
						num3 = 0;
						break;
					}
					IL_00f0:
					num = 0;
					continue;
					IL_00d8:
					num = 2;
					continue;
					IL_0142:
					num = 10;
					continue;
				}
				num = 9;
			}
		}

		public static CCharacterStyle DeserializeCCharacterStyle(ByteBuf _buf)
		{
			return new CCharacterStyle(_buf);
		}

		public override int GetTypeId()
		{
			return -426874674;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[0x663CB294 ^ 1715253903];
			array[0] = "{ ConfigID:";
			array[1] = ((cfg.Style.CCharacterStyle)(this)).ConfigID.ToString();
			array[2] = ",StyleID:";
			array[3] = ((cfg.Style.CCharacterStyle)(this)).StyleID.ToString();
			array[4] = ",Name:";
			array[5] = ((cfg.Style.CCharacterStyle)(this)).Name;
			array[6] = ",Icon:";
			array[7] = ((cfg.Style.CCharacterStyle)(this)).Icon;
			array[8] = ",DefaultPSkillID:";
			array[9] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.Style.CCharacterStyle)(this)).DefaultPSkillID));
			array[10] = ",ChangeType:";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = ((cfg.Style.CCharacterStyle)(this)).ChangeType.ToString();
			array[12] = ",Desc:";
			array[13] = ((cfg.Style.CCharacterStyle)(this)).Desc;
			array[14] = ",StyleToken:";
			array[ExprUtility.Xor((2145438344), (2145438343))] = StringUtil.CollectionToString((IEnumerable<cfg.token.ETokenType>)(((cfg.Style.CCharacterStyle)(this)).StyleToken));
			array[16] = ",VideoPath:";
			array[17] = ((cfg.Style.CCharacterStyle)(this)).VideoPath;
			array[18] = ",WWiseID:";
			array[ExprUtility.Add((-603827156), (603827175))] = ((cfg.Style.CCharacterStyle)(this)).WWiseID.ToString();
			array[20] = ",SkillIDs:";
			array[ExprUtility.Add((-225272162), (225272183))] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.Style.CCharacterStyle)(this)).SkillIDs));
			array[ExprUtility.Multiply((-1705688535), (-2088206810))] = ",Tag:";
			array[23] = ((cfg.Style.CCharacterStyle)(this)).Tag.ToString();
			array[24] = ",ExtraProfessionTags:";
			array[25] = StringUtil.CollectionToString((IEnumerable<cfg.Style.EStyleTag>)(((cfg.Style.CCharacterStyle)(this)).ExtraProfessionTags));
			array[ExprUtility.Add((2138361805), (-2138361779))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((cfg.Style.CCharacterStyle)(this)).Name.ToString();
		}
	}
}
