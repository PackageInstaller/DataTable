namespace cfg.StoryArchive
{
	[Serializable]
	[Name("", 0)]
	public sealed class BranchItem : BeanBase
	{
		[fsSerializeAs("BranchID")]
		[LubanName("BranchID")]
		private int __BranchID;

		[fsSerializeAs("NodeID")]
		[LubanName("NodeID")]
		private List<int> __NodeID;

		[fsSerializeAs("NodeTitle")]
		[LubanName("NodeTitle")]
		private int __NodeTitle;

		[fsSerializeAs("Icon")]
		[LubanName("Icon")]
		private string __Icon;

		[fsSerializeAs("Subtitle")]
		[LubanName("Subtitle")]
		private int __Subtitle;

		[fsSerializeAs("IpIds")]
		[LubanName("IpIds")]
		private List<cfg.ip_character.IPCharacterEnum> __IpIds;

		[fsSerializeAs("StoryTitle")]
		[LubanName("StoryTitle")]
		private int __StoryTitle;

		[fsSerializeAs("StoryDes")]
		[LubanName("StoryDes")]
		private int __StoryDes;

		[fsSerializeAs("LockedTitle")]
		[LubanName("LockedTitle")]
		private int __LockedTitle;

		[fsSerializeAs("LockedText")]
		[LubanName("LockedText")]
		private int __LockedText;

		public const int __ID__ = -1949042090;

		public int BranchID
		{
			get
			{
				return __BranchID;
			}
			set
			{
				__BranchID = value;
			}
		}

		public List<int> NodeID
		{
			get
			{
				return __NodeID;
			}
			set
			{
				__NodeID = value;
			}
		}

		public int NodeTitle
		{
			get
			{
				return __NodeTitle;
			}
			set
			{
				__NodeTitle = value;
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

		public int Subtitle
		{
			get
			{
				return __Subtitle;
			}
			set
			{
				__Subtitle = value;
			}
		}

		public List<cfg.ip_character.IPCharacterEnum> IpIds
		{
			get
			{
				return __IpIds;
			}
			set
			{
				__IpIds = value;
			}
		}

		public int StoryTitle
		{
			get
			{
				return __StoryTitle;
			}
			set
			{
				__StoryTitle = value;
			}
		}

		public int StoryDes
		{
			get
			{
				return __StoryDes;
			}
			set
			{
				__StoryDes = value;
			}
		}

		public int LockedTitle
		{
			get
			{
				return __LockedTitle;
			}
			set
			{
				__LockedTitle = value;
			}
		}

		public int LockedText
		{
			get
			{
				return __LockedText;
			}
			set
			{
				__LockedText = value;
			}
		}

		public BranchItem(ByteBuf _buf)
		{
			int num = 1;
			int num5 = default;
			int num3 = default;
			int num2 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.StoryArchive.BranchItem)(this)).NodeID.Add(item);
					num5 += 1;
					goto IL_00a6;
				}
				case 0:
					num = ((num3 < num2) ? 2 : 5);
					break;
				case 2:
				{
					cfg.ip_character.IPCharacterEnum item2 = (cfg.ip_character.IPCharacterEnum)((ByteBuf)(_buf)).ReadInt();
					((cfg.StoryArchive.BranchItem)(this)).IpIds.Add(item2);
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01c0;
				}
				case 4:
					num = ((num5 < num4) ? 3 : 6);
					break;
				default:
					base..ctor();
					((cfg.StoryArchive.BranchItem)(this)).BranchID = (((ByteBuf)(_buf)).ReadInt());
					num4 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.StoryArchive.BranchItem)(this)).NodeID = (List<int>)(new List<int>(num4));
					num5 = 0;
					goto IL_00a6;
				case 6:
					((cfg.StoryArchive.BranchItem)(this)).NodeTitle = (((ByteBuf)(_buf)).ReadInt());
					((cfg.StoryArchive.BranchItem)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.StoryArchive.BranchItem)(this)).Subtitle = (((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.StoryArchive.BranchItem)(this)).IpIds = (List<cfg.ip_character.IPCharacterEnum>)(new List<cfg.ip_character.IPCharacterEnum>(num2));
					num3 = 0;
					goto IL_01c0;
				case 5:
					{
						((cfg.StoryArchive.BranchItem)(this)).StoryTitle = (((ByteBuf)(_buf)).ReadInt());
						((cfg.StoryArchive.BranchItem)(this)).StoryDes = (((ByteBuf)(_buf)).ReadInt());
						((cfg.StoryArchive.BranchItem)(this)).LockedTitle = (((ByteBuf)(_buf)).ReadInt());
						((cfg.StoryArchive.BranchItem)(this)).LockedText = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_00a6:
					num = 4;
					break;
					IL_01c0:
					num = 0;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 6;
			int num4 = default;
			int num3 = default;
			int num5 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					int item2 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.StoryArchive.BranchItem)(this)).NodeID.Add(item2);
					num4 += 1;
					goto IL_00a5;
				}
				case 4:
				{
					cfg.ip_character.IPCharacterEnum item = (cfg.ip_character.IPCharacterEnum)((ByteBuf)(_buf)).ReadInt();
					((cfg.StoryArchive.BranchItem)(this)).IpIds.Add(item);
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_014b;
				}
				default:
					((cfg.StoryArchive.BranchItem)(this)).BranchID = (((ByteBuf)(_buf)).ReadInt());
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.StoryArchive.BranchItem)(this)).NodeID = (List<int>)(new List<int>(num5));
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00a5;
				case 0:
					num = ((num4 < num5) ? 3 : 5);
					break;
				case 2:
					num = ((num3 >= num2) ? 1 : 4);
					break;
				case 5:
					((cfg.StoryArchive.BranchItem)(this)).NodeTitle = (((ByteBuf)(_buf)).ReadInt());
					((cfg.StoryArchive.BranchItem)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.StoryArchive.BranchItem)(this)).Subtitle = (((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.StoryArchive.BranchItem)(this)).IpIds = (List<cfg.ip_character.IPCharacterEnum>)(new List<cfg.ip_character.IPCharacterEnum>(num2));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_014b;
				case 1:
					{
						((cfg.StoryArchive.BranchItem)(this)).StoryTitle = (((ByteBuf)(_buf)).ReadInt());
						((cfg.StoryArchive.BranchItem)(this)).StoryDes = (((ByteBuf)(_buf)).ReadInt());
						((cfg.StoryArchive.BranchItem)(this)).LockedTitle = (((ByteBuf)(_buf)).ReadInt());
						((cfg.StoryArchive.BranchItem)(this)).LockedText = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_014b:
					num = 2;
					break;
					IL_00a5:
					num = 0;
					break;
				}
			}
		}

		public static BranchItem DeserializeBranchItem(ByteBuf _buf)
		{
			return new BranchItem(_buf);
		}

		public override int GetTypeId()
		{
			return -1949042090;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[ExprUtility.Add((-225272162), (225272183))];
			array[0] = "{ BranchID:";
			array[1] = ((cfg.StoryArchive.BranchItem)(this)).BranchID.ToString();
			array[2] = ",NodeID:";
			array[3] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.StoryArchive.BranchItem)(this)).NodeID));
			array[4] = ",NodeTitle:";
			array[5] = ((cfg.StoryArchive.BranchItem)(this)).NodeTitle.ToString();
			array[6] = ",Icon:";
			array[7] = ((cfg.StoryArchive.BranchItem)(this)).Icon;
			array[8] = ",Subtitle:";
			array[9] = ((cfg.StoryArchive.BranchItem)(this)).Subtitle.ToString();
			array[10] = ",IpIds:";
			array[11] = StringUtil.CollectionToString((IEnumerable<cfg.ip_character.IPCharacterEnum>)(((cfg.StoryArchive.BranchItem)(this)).IpIds));
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",StoryTitle:";
			array[13] = ((cfg.StoryArchive.BranchItem)(this)).StoryTitle.ToString();
			array[14] = ",StoryDes:";
			array[ExprUtility.Xor((2145438344), (2145438343))] = ((cfg.StoryArchive.BranchItem)(this)).StoryDes.ToString();
			array[16] = ",LockedTitle:";
			array[17] = ((cfg.StoryArchive.BranchItem)(this)).LockedTitle.ToString();
			array[18] = ",LockedText:";
			array[ExprUtility.Add((-603827156), (603827175))] = ((cfg.StoryArchive.BranchItem)(this)).LockedText.ToString();
			array[ExprUtility.Multiply((-875938825), (1760768908))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
