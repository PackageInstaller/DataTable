namespace cfg.StoryArchive
{
	[Serializable]
	[Name("", 0)]
	public sealed class CBasic : BeanBase
	{
		[fsSerializeAs("StoryID")]
		[LubanName("StoryID")]
		private int __StoryID;

		[fsSerializeAs("IpIds")]
		[LubanName("IpIds")]
		private List<cfg.ip_character.IPCharacterEnum> __IpIds;

		[fsSerializeAs("IpInTeamStates")]
		[LubanName("IpInTeamStates")]
		private List<cfg.Cultivation.EFormInTeam> __IpInTeamStates;

		[fsSerializeAs("ScriptID")]
		[LubanName("ScriptID")]
		private int __ScriptID;

		[fsSerializeAs("TagList")]
		[LubanName("TagList")]
		private List<TagType> __TagList;

		[fsSerializeAs("UnCheckNodeReaded")]
		[LubanName("UnCheckNodeReaded")]
		private bool __UnCheckNodeReaded;

		[fsSerializeAs("StoryTitle")]
		[LubanName("StoryTitle")]
		private int __StoryTitle;

		[fsSerializeAs("StoryDes")]
		[LubanName("StoryDes")]
		private int __StoryDes;

		[fsSerializeAs("Icon")]
		[LubanName("Icon")]
		private string __Icon;

		[fsSerializeAs("LockedTitle")]
		[LubanName("LockedTitle")]
		private int __LockedTitle;

		[fsSerializeAs("LockedText")]
		[LubanName("LockedText")]
		private int __LockedText;

		[fsSerializeAs("SubscriptTextID")]
		[LubanName("SubscriptTextID")]
		private int __SubscriptTextID;

		[fsSerializeAs("AdditionStoryId")]
		[LubanName("AdditionStoryId")]
		private int __AdditionStoryId;

		[fsSerializeAs("ScheduleID")]
		[LubanName("ScheduleID")]
		private int __ScheduleID;

		[fsSerializeAs("ScheduleType")]
		[LubanName("ScheduleType")]
		private cfg.Cultivation.EScheduleStageType __ScheduleType;

		[fsSerializeAs("RegionID")]
		[LubanName("RegionID")]
		private int __RegionID;

		[fsSerializeAs("WeatherID")]
		[LubanName("WeatherID")]
		private int __WeatherID;

		public const int __ID__ = 686987404;

		public int StoryID
		{
			get
			{
				return __StoryID;
			}
			set
			{
				__StoryID = value;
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

		public List<cfg.Cultivation.EFormInTeam> IpInTeamStates
		{
			get
			{
				return __IpInTeamStates;
			}
			set
			{
				__IpInTeamStates = value;
			}
		}

		public int ScriptID
		{
			get
			{
				return __ScriptID;
			}
			set
			{
				__ScriptID = value;
			}
		}

		public List<TagType> TagList
		{
			get
			{
				return __TagList;
			}
			set
			{
				__TagList = value;
			}
		}

		public bool UnCheckNodeReaded
		{
			get
			{
				return __UnCheckNodeReaded;
			}
			set
			{
				__UnCheckNodeReaded = value;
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

		public int SubscriptTextID
		{
			get
			{
				return __SubscriptTextID;
			}
			set
			{
				__SubscriptTextID = value;
			}
		}

		public int AdditionStoryId
		{
			get
			{
				return __AdditionStoryId;
			}
			set
			{
				__AdditionStoryId = value;
			}
		}

		public int ScheduleID
		{
			get
			{
				return __ScheduleID;
			}
			set
			{
				__ScheduleID = value;
			}
		}

		public cfg.Cultivation.EScheduleStageType ScheduleType
		{
			get
			{
				return __ScheduleType;
			}
			set
			{
				__ScheduleType = value;
			}
		}

		public int RegionID
		{
			get
			{
				return __RegionID;
			}
			set
			{
				__RegionID = value;
			}
		}

		public int WeatherID
		{
			get
			{
				return __WeatherID;
			}
			set
			{
				__WeatherID = value;
			}
		}

		public CBasic(ByteBuf _buf)
		{
			int num = 6;
			int num5 = default;
			int num7 = default;
			int num2 = default;
			int num4 = default;
			int num6 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
				{
					cfg.Cultivation.EFormInTeam item3 = (cfg.Cultivation.EFormInTeam)((ByteBuf)(_buf)).ReadInt();
					((cfg.StoryArchive.CBasic)(this)).IpInTeamStates.Add(item3);
					num5 = ExprUtility.Add((num5), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0259;
				}
				default:
					base..ctor();
					((cfg.StoryArchive.CBasic)(this)).StoryID = (((ByteBuf)(_buf)).ReadInt());
					num7 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.StoryArchive.CBasic)(this)).IpIds = (List<cfg.ip_character.IPCharacterEnum>)(new List<cfg.ip_character.IPCharacterEnum>(num7));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_024d;
				case 7:
				{
					TagType item2 = (TagType)((ByteBuf)(_buf)).ReadInt();
					((cfg.StoryArchive.CBasic)(this)).TagList.Add(item2);
					num4 += 1;
					goto IL_0127;
				}
				case 8:
					num6 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.StoryArchive.CBasic)(this)).IpInTeamStates = (List<cfg.Cultivation.EFormInTeam>)(new List<cfg.Cultivation.EFormInTeam>(num6));
					num5 = 0;
					goto IL_0259;
				case 1:
					num = ((num4 >= num3) ? 3 : 7);
					break;
				case 2:
					num = ((num2 >= num7) ? 8 : 4);
					break;
				case 0:
					num = ((num5 >= num6) ? 9 : 5);
					break;
				case 9:
					((cfg.StoryArchive.CBasic)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.StoryArchive.CBasic)(this)).TagList = (List<cfg.StoryArchive.TagType>)(new List<TagType>(num3));
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0127;
				case 4:
				{
					cfg.ip_character.IPCharacterEnum item = (cfg.ip_character.IPCharacterEnum)((ByteBuf)(_buf)).ReadInt();
					((cfg.StoryArchive.CBasic)(this)).IpIds.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_024d;
				}
				case 3:
					{
						((cfg.StoryArchive.CBasic)(this)).UnCheckNodeReaded = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						((cfg.StoryArchive.CBasic)(this)).StoryTitle = (((ByteBuf)(_buf)).ReadInt());
						((cfg.StoryArchive.CBasic)(this)).StoryDes = (((ByteBuf)(_buf)).ReadInt());
						((cfg.StoryArchive.CBasic)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
						((cfg.StoryArchive.CBasic)(this)).LockedTitle = (((ByteBuf)(_buf)).ReadInt());
						((cfg.StoryArchive.CBasic)(this)).LockedText = (((ByteBuf)(_buf)).ReadInt());
						((cfg.StoryArchive.CBasic)(this)).SubscriptTextID = (((ByteBuf)(_buf)).ReadInt());
						((cfg.StoryArchive.CBasic)(this)).AdditionStoryId = (((ByteBuf)(_buf)).ReadInt());
						((cfg.StoryArchive.CBasic)(this)).ScheduleID = (((ByteBuf)(_buf)).ReadInt());
						((cfg.StoryArchive.CBasic)(this)).ScheduleType = (cfg.Cultivation.EScheduleStageType)(((ByteBuf)(_buf)).ReadInt());
						((cfg.StoryArchive.CBasic)(this)).RegionID = (((ByteBuf)(_buf)).ReadInt());
						((cfg.StoryArchive.CBasic)(this)).WeatherID = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_0127:
					num = 1;
					break;
					IL_024d:
					num = 2;
					break;
					IL_0259:
					num = 0;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 3;
			int num7 = default;
			int num4 = default;
			int num3 = default;
			int num2 = default;
			int num6 = default;
			int num5 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					((cfg.StoryArchive.CBasic)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
					num7 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.StoryArchive.CBasic)(this)).TagList = (List<cfg.StoryArchive.TagType>)(new List<TagType>(num7));
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_009e;
				default:
					((cfg.StoryArchive.CBasic)(this)).StoryID = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.StoryArchive.CBasic)(this)).IpIds = (List<cfg.ip_character.IPCharacterEnum>)(new List<cfg.ip_character.IPCharacterEnum>(num3));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_021a;
				case 7:
				{
					TagType item2 = (TagType)((ByteBuf)(_buf)).ReadInt();
					((cfg.StoryArchive.CBasic)(this)).TagList.Add(item2);
					num4 = ExprUtility.Add((num4), (1));
					goto IL_009e;
				}
				case 0:
					num = ((num4 < num7) ? 7 : 4);
					break;
				case 1:
					num6 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.StoryArchive.CBasic)(this)).IpInTeamStates = (List<cfg.Cultivation.EFormInTeam>)(new List<cfg.Cultivation.EFormInTeam>(num6));
					num5 = 0;
					goto IL_0150;
				case 9:
				{
					cfg.Cultivation.EFormInTeam item3 = (cfg.Cultivation.EFormInTeam)((ByteBuf)(_buf)).ReadInt();
					((cfg.StoryArchive.CBasic)(this)).IpInTeamStates.Add(item3);
					num5 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0150;
				}
				case 8:
					num = ((num5 >= num6) ? 6 : 9);
					break;
				case 5:
					num = ((num2 >= num3) ? 1 : 2);
					break;
				case 2:
				{
					cfg.ip_character.IPCharacterEnum item = (cfg.ip_character.IPCharacterEnum)((ByteBuf)(_buf)).ReadInt();
					((cfg.StoryArchive.CBasic)(this)).IpIds.Add(item);
					num2 += 1;
					goto IL_021a;
				}
				case 4:
					{
						((cfg.StoryArchive.CBasic)(this)).UnCheckNodeReaded = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						((cfg.StoryArchive.CBasic)(this)).StoryTitle = (((ByteBuf)(_buf)).ReadInt());
						((cfg.StoryArchive.CBasic)(this)).StoryDes = (((ByteBuf)(_buf)).ReadInt());
						((cfg.StoryArchive.CBasic)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
						((cfg.StoryArchive.CBasic)(this)).LockedTitle = (((ByteBuf)(_buf)).ReadInt());
						((cfg.StoryArchive.CBasic)(this)).LockedText = (((ByteBuf)(_buf)).ReadInt());
						((cfg.StoryArchive.CBasic)(this)).SubscriptTextID = (((ByteBuf)(_buf)).ReadInt());
						((cfg.StoryArchive.CBasic)(this)).AdditionStoryId = (((ByteBuf)(_buf)).ReadInt());
						((cfg.StoryArchive.CBasic)(this)).ScheduleID = (((ByteBuf)(_buf)).ReadInt());
						((cfg.StoryArchive.CBasic)(this)).ScheduleType = (cfg.Cultivation.EScheduleStageType)(((ByteBuf)(_buf)).ReadInt());
						((cfg.StoryArchive.CBasic)(this)).RegionID = (((ByteBuf)(_buf)).ReadInt());
						((cfg.StoryArchive.CBasic)(this)).WeatherID = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_009e:
					num = 0;
					break;
					IL_021a:
					num = 5;
					break;
					IL_0150:
					num = 8;
					break;
				}
			}
		}

		public static CBasic DeserializeCBasic(ByteBuf _buf)
		{
			return new CBasic(_buf);
		}

		public override int GetTypeId()
		{
			return 686987404;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[35];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ StoryID:";
			array[1] = ((cfg.StoryArchive.CBasic)(this)).StoryID.ToString();
			array[2] = ",IpIds:";
			array[3] = StringUtil.CollectionToString((IEnumerable<cfg.ip_character.IPCharacterEnum>)(((cfg.StoryArchive.CBasic)(this)).IpIds));
			array[4] = ",IpInTeamStates:";
			array[5] = StringUtil.CollectionToString((IEnumerable<cfg.Cultivation.EFormInTeam>)(((cfg.StoryArchive.CBasic)(this)).IpInTeamStates));
			array[6] = ",ScriptID:";
			array[7] = ((cfg.StoryArchive.CBasic)(this)).ScriptID.ToString();
			array[8] = ",TagList:";
			array[9] = StringUtil.CollectionToString((IEnumerable<cfg.StoryArchive.TagType>)(((cfg.StoryArchive.CBasic)(this)).TagList));
			array[10] = ",UnCheckNodeReaded:";
			array[11] = ((cfg.StoryArchive.CBasic)(this)).UnCheckNodeReaded.ToString();
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",StoryTitle:";
			array[13] = ((cfg.StoryArchive.CBasic)(this)).StoryTitle.ToString();
			array[14] = ",StoryDes:";
			array[0x7FE0CA88 ^ 2145438343] = ((cfg.StoryArchive.CBasic)(this)).StoryDes.ToString();
			array[16] = ",Icon:";
			array[17] = ((cfg.StoryArchive.CBasic)(this)).Icon;
			array[18] = ",LockedTitle:";
			array[19] = ((cfg.StoryArchive.CBasic)(this)).LockedTitle.ToString();
			array[ExprUtility.Multiply((-875938825), (1760768908))] = ",LockedText:";
			array[21] = ((cfg.StoryArchive.CBasic)(this)).LockedText.ToString();
			array[22] = ",SubscriptTextID:";
			array[23] = ((cfg.StoryArchive.CBasic)(this)).SubscriptTextID.ToString();
			array[24] = ",AdditionStoryId:";
			array[ExprUtility.Xor((1470916642), (1470916667))] = ((cfg.StoryArchive.CBasic)(this)).AdditionStoryId.ToString();
			array[26] = ",ScheduleID:";
			array[ExprUtility.Xor((1715253908), (1715253903))] = ((cfg.StoryArchive.CBasic)(this)).ScheduleID.ToString();
			array[28] = ",ScheduleType:";
			array[29] = ((cfg.StoryArchive.CBasic)(this)).ScheduleType.ToString();
			array[0x23965891 ^ 597055631] = ",RegionID:";
			array[31] = ((cfg.StoryArchive.CBasic)(this)).RegionID.ToString();
			array[32] = ",WeatherID:";
			array[33] = ((cfg.StoryArchive.CBasic)(this)).WeatherID.ToString();
			array[34] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
