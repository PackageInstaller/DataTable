namespace cfg.ip_character
{
	[Serializable]
	[Name("剧情", 0)]
	public sealed class CCharacterPersonalStory : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("StoryID")]
		[LubanName("StoryID")]
		private int __StoryID;

		[fsSerializeAs("IPID")]
		[LubanName("IPID")]
		private IPCharacterEnum __IPID;

		[fsSerializeAs("TaskID")]
		[LubanName("TaskID")]
		private int __TaskID;

		[fsSerializeAs("AvatarPerformID")]
		[LubanName("AvatarPerformID")]
		private int __AvatarPerformID;

		[fsSerializeAs("AvatarGuideIcon")]
		[LubanName("AvatarGuideIcon")]
		private string __AvatarGuideIcon;

		[fsSerializeAs("TaskIDs")]
		[LubanName("TaskIDs")]
		private List<int> __TaskIDs;

		[fsSerializeAs("Sequence")]
		[LubanName("Sequence")]
		private int __Sequence;

		[fsSerializeAs("AvatarTransitionLogicID")]
		[LubanName("AvatarTransitionLogicID")]
		private int __AvatarTransitionLogicID;

		public const int __ID__ = -1990543054;

		public int ID
		{
			get
			{
				return __ID;
			}
			set
			{
				__ID = value;
			}
		}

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

		public IPCharacterEnum IPID
		{
			get
			{
				return __IPID;
			}
			set
			{
				__IPID = value;
			}
		}

		public int TaskID
		{
			get
			{
				return __TaskID;
			}
			set
			{
				__TaskID = value;
			}
		}

		public int AvatarPerformID
		{
			get
			{
				return __AvatarPerformID;
			}
			set
			{
				__AvatarPerformID = value;
			}
		}

		public CStoryAvatarPerformance AvatarPerformID_Ref { get; private set; }

		public string AvatarGuideIcon
		{
			get
			{
				return __AvatarGuideIcon;
			}
			set
			{
				__AvatarGuideIcon = value;
			}
		}

		public List<int> TaskIDs
		{
			get
			{
				return __TaskIDs;
			}
			set
			{
				__TaskIDs = value;
			}
		}

		public int Sequence
		{
			get
			{
				return __Sequence;
			}
			set
			{
				__Sequence = value;
			}
		}

		public int AvatarTransitionLogicID
		{
			get
			{
				return __AvatarTransitionLogicID;
			}
			set
			{
				__AvatarTransitionLogicID = value;
			}
		}

		public CCharacterPersonalStory(ByteBuf _buf)
		{
			int num = 2;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.ip_character.CCharacterPersonalStory)(this)).TaskIDs.Add(item);
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_005d;
				}
				case 1:
					num = ((num3 < num2) ? 3 : 0);
					break;
				default:
					base..ctor();
					((cfg.ip_character.CCharacterPersonalStory)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.ip_character.CCharacterPersonalStory)(this)).StoryID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.ip_character.CCharacterPersonalStory)(this)).IPID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
					((cfg.ip_character.CCharacterPersonalStory)(this)).TaskID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.ip_character.CCharacterPersonalStory)(this)).AvatarPerformID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.ip_character.CCharacterPersonalStory)(this)).AvatarGuideIcon = (string)(((ByteBuf)(_buf)).ReadString());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.ip_character.CCharacterPersonalStory)(this)).TaskIDs = (List<int>)(new List<int>(num2));
					num3 = 0;
					goto IL_005d;
				case 0:
					{
						((cfg.ip_character.CCharacterPersonalStory)(this)).Sequence = (((ByteBuf)(_buf)).ReadInt());
						((cfg.ip_character.CCharacterPersonalStory)(this)).AvatarTransitionLogicID = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_005d:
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
				case 3:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.ip_character.CCharacterPersonalStory)(this)).TaskIDs.Add(item);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_011c;
				}
				default:
					((cfg.ip_character.CCharacterPersonalStory)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.ip_character.CCharacterPersonalStory)(this)).StoryID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.ip_character.CCharacterPersonalStory)(this)).IPID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
					((cfg.ip_character.CCharacterPersonalStory)(this)).TaskID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.ip_character.CCharacterPersonalStory)(this)).AvatarPerformID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.ip_character.CCharacterPersonalStory)(this)).AvatarGuideIcon = (string)(((ByteBuf)(_buf)).ReadString());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.ip_character.CCharacterPersonalStory)(this)).TaskIDs = (List<int>)(new List<int>(num3));
					num2 = 0;
					goto IL_011c;
				case 2:
					num = ((num2 < num3) ? 3 : 0);
					break;
				case 0:
					{
						((cfg.ip_character.CCharacterPersonalStory)(this)).Sequence = (((ByteBuf)(_buf)).ReadInt());
						((cfg.ip_character.CCharacterPersonalStory)(this)).AvatarTransitionLogicID = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_011c:
					num = 2;
					break;
				}
			}
		}

		public static CCharacterPersonalStory DeserializeCCharacterPersonalStory(ByteBuf _buf)
		{
			return new CCharacterPersonalStory(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((1406090917), (1217867722));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.ip_character.CCharacterPersonalStory)(this)).AvatarPerformID_Ref = (CStoryAvatarPerformance)(((TbStoryAvatarPerformance)(_tables["MainInterface.TbStoryAvatarPerformance"] as TbStoryAvatarPerformance)).GetOrDefault((((cfg.ip_character.CCharacterPersonalStory)(this)).AvatarPerformID)));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[19];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ ID:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.ip_character.CCharacterPersonalStory)(this)).ID.ToString();
			array[2] = ",StoryID:";
			array[3] = ((cfg.ip_character.CCharacterPersonalStory)(this)).StoryID.ToString();
			array[4] = ",IPID:";
			array[5] = ((cfg.ip_character.CCharacterPersonalStory)(this)).IPID.ToString();
			array[6] = ",TaskID:";
			array[7] = ((cfg.ip_character.CCharacterPersonalStory)(this)).TaskID.ToString();
			array[8] = ",AvatarPerformID:";
			array[9] = ((cfg.ip_character.CCharacterPersonalStory)(this)).AvatarPerformID.ToString();
			array[10] = ",AvatarGuideIcon:";
			array[11] = ((cfg.ip_character.CCharacterPersonalStory)(this)).AvatarGuideIcon;
			array[12] = ",TaskIDs:";
			array[13] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.ip_character.CCharacterPersonalStory)(this)).TaskIDs));
			array[14] = ",Sequence:";
			array[0x7FE0CA88 ^ 2145438343] = ((cfg.ip_character.CCharacterPersonalStory)(this)).Sequence.ToString();
			array[16] = ",AvatarTransitionLogicID:";
			array[17] = ((cfg.ip_character.CCharacterPersonalStory)(this)).AvatarTransitionLogicID.ToString();
			array[18] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
