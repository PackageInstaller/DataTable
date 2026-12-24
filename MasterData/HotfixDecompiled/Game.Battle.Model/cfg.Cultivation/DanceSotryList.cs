namespace cfg.Cultivation
{
	[Serializable]
	[Name("", 0)]
	public sealed class DanceSotryList : BeanBase
	{
		[fsSerializeAs("IpIdList")]
		[LubanName("IpIdList")]
		private List<cfg.ip_character.IPCharacterEnum> __IpIdList;

		[fsSerializeAs("PreLogicID")]
		[LubanName("PreLogicID")]
		private int __PreLogicID;

		[fsSerializeAs("StoryLogicID")]
		[LubanName("StoryLogicID")]
		private int __StoryLogicID;

		public const int __ID__ = -229102678;

		public List<cfg.ip_character.IPCharacterEnum> IpIdList
		{
			get
			{
				return __IpIdList;
			}
			set
			{
				__IpIdList = value;
			}
		}

		public int PreLogicID
		{
			get
			{
				return __PreLogicID;
			}
			set
			{
				__PreLogicID = value;
			}
		}

		public int StoryLogicID
		{
			get
			{
				return __StoryLogicID;
			}
			set
			{
				__StoryLogicID = value;
			}
		}

		public DanceSotryList(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					cfg.ip_character.IPCharacterEnum item = (cfg.ip_character.IPCharacterEnum)((ByteBuf)(_buf)).ReadInt();
					((cfg.Cultivation.DanceSotryList)(this)).IpIdList.Add(item);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00b9;
				}
				default:
					base..ctor();
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Cultivation.DanceSotryList)(this)).IpIdList = (List<cfg.ip_character.IPCharacterEnum>)(new List<cfg.ip_character.IPCharacterEnum>(num3));
					num2 = 0;
					goto IL_00b9;
				case 1:
					num = ((num2 >= num3) ? 3 : 0);
					break;
				case 3:
					{
						((cfg.Cultivation.DanceSotryList)(this)).PreLogicID = (((ByteBuf)(_buf)).ReadInt());
						((cfg.Cultivation.DanceSotryList)(this)).StoryLogicID = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_00b9:
					num = 1;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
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
					cfg.ip_character.IPCharacterEnum item = (cfg.ip_character.IPCharacterEnum)((ByteBuf)(_buf)).ReadInt();
					((cfg.Cultivation.DanceSotryList)(this)).IpIdList.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0054;
				}
				default:
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Cultivation.DanceSotryList)(this)).IpIdList = (List<cfg.ip_character.IPCharacterEnum>)(new List<cfg.ip_character.IPCharacterEnum>(num3));
					num2 = 0;
					goto IL_0054;
				case 2:
					num = ((num2 >= num3) ? 3 : 0);
					break;
				case 3:
					{
						((cfg.Cultivation.DanceSotryList)(this)).PreLogicID = (((ByteBuf)(_buf)).ReadInt());
						((cfg.Cultivation.DanceSotryList)(this)).StoryLogicID = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_0054:
					num = 2;
					break;
				}
			}
		}

		public static DanceSotryList DeserializeDanceSotryList(ByteBuf _buf)
		{
			return new DanceSotryList(_buf);
		}

		public override int GetTypeId()
		{
			return -229102678;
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
			array[0] = "{ IpIdList:";
			array[1] = StringUtil.CollectionToString((IEnumerable<cfg.ip_character.IPCharacterEnum>)(((cfg.Cultivation.DanceSotryList)(this)).IpIdList));
			array[2] = ",PreLogicID:";
			array[3] = ((cfg.Cultivation.DanceSotryList)(this)).PreLogicID.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",StoryLogicID:";
			array[5] = ((cfg.Cultivation.DanceSotryList)(this)).StoryLogicID.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
