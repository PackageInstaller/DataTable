namespace cfg.Cultivation
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCultivationScheduleTypeCategory : BeanBase
	{
		[fsSerializeAs("ScheduleTypeCategoryID")]
		[LubanName("ScheduleTypeCategoryID")]
		private int __ScheduleTypeCategoryID;

		[fsSerializeAs("ScheduleTypes")]
		[LubanName("ScheduleTypes")]
		private List<ECharacterScheduleType> __ScheduleTypes;

		[fsSerializeAs("TextID")]
		[LubanName("TextID")]
		private int __TextID;

		[fsSerializeAs("DefaultText")]
		[LubanName("DefaultText")]
		private string __DefaultText;

		public const int __ID__ = -379794182;

		public int ScheduleTypeCategoryID
		{
			get
			{
				return __ScheduleTypeCategoryID;
			}
			set
			{
				__ScheduleTypeCategoryID = value;
			}
		}

		public List<ECharacterScheduleType> ScheduleTypes
		{
			get
			{
				return __ScheduleTypes;
			}
			set
			{
				__ScheduleTypes = value;
			}
		}

		public int TextID
		{
			get
			{
				return __TextID;
			}
			set
			{
				__TextID = value;
			}
		}

		public Text TextID_Ref { get; private set; }

		public string DefaultText
		{
			get
			{
				return __DefaultText;
			}
			set
			{
				__DefaultText = value;
			}
		}

		public CCultivationScheduleTypeCategory(ByteBuf _buf)
		{
			int num = 1;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					ECharacterScheduleType item = (ECharacterScheduleType)((ByteBuf)(_buf)).ReadInt();
					((CCultivationScheduleTypeCategory)(this)).ScheduleTypes.Add(item);
					num3 += 1;
					goto IL_0069;
				}
				case 2:
					num = ((num3 < num2) ? 0 : 3);
					break;
				default:
					base..ctor();
					((CCultivationScheduleTypeCategory)(this)).ScheduleTypeCategoryID = (((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CCultivationScheduleTypeCategory)(this)).ScheduleTypes = (List<cfg.Cultivation.ECharacterScheduleType>)(new List<ECharacterScheduleType>(num2));
					num3 = 0;
					goto IL_0069;
				case 3:
					{
						((CCultivationScheduleTypeCategory)(this)).TextID = (((ByteBuf)(_buf)).ReadInt());
						((CCultivationScheduleTypeCategory)(this)).DefaultText = (string)(((ByteBuf)(_buf)).ReadString());
						return;
					}
					IL_0069:
					num = 2;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 2;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					((CCultivationScheduleTypeCategory)(this)).ScheduleTypeCategoryID = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CCultivationScheduleTypeCategory)(this)).ScheduleTypes = (List<cfg.Cultivation.ECharacterScheduleType>)(new List<ECharacterScheduleType>(num3));
					num2 = 0;
					goto IL_001e;
				case 1:
					num = ((num2 >= num3) ? 3 : 0);
					break;
				case 0:
				{
					ECharacterScheduleType item = (ECharacterScheduleType)((ByteBuf)(_buf)).ReadInt();
					((CCultivationScheduleTypeCategory)(this)).ScheduleTypes.Add(item);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_001e;
				}
				case 3:
					{
						((CCultivationScheduleTypeCategory)(this)).TextID = (((ByteBuf)(_buf)).ReadInt());
						((CCultivationScheduleTypeCategory)(this)).DefaultText = (string)(((ByteBuf)(_buf)).ReadString());
						return;
					}
					IL_001e:
					num = 1;
					break;
				}
			}
		}

		public static CCultivationScheduleTypeCategory DeserializeCCultivationScheduleTypeCategory(ByteBuf _buf)
		{
			return new CCultivationScheduleTypeCategory(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((663752621), (-825441449));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((CCultivationScheduleTypeCategory)(this)).TextID_Ref = (Text)(((TbText)(_tables["common.TbText"] as TbText)).GetOrDefault((((CCultivationScheduleTypeCategory)(this)).TextID)));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[9];
			array[0] = "{ ScheduleTypeCategoryID:";
			array[1] = ((CCultivationScheduleTypeCategory)(this)).ScheduleTypeCategoryID.ToString();
			array[2] = ",ScheduleTypes:";
			array[3] = StringUtil.CollectionToString((IEnumerable<cfg.Cultivation.ECharacterScheduleType>)(((CCultivationScheduleTypeCategory)(this)).ScheduleTypes));
			array[4] = ",TextID:";
			array[5] = ((CCultivationScheduleTypeCategory)(this)).TextID.ToString();
			array[6] = ",DefaultText:";
			array[7] = ((CCultivationScheduleTypeCategory)(this)).DefaultText;
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
