namespace cfg.PresetTeam
{
	[Serializable]
	[Name("", 0)]
	public sealed class CTeamsNameConf : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private cfg.TeamName.TeamID __id;

		[fsSerializeAs("Name")]
		[LubanName("Name")]
		private string __Name;

		[fsSerializeAs("TeamMember")]
		[LubanName("TeamMember")]
		private cfg.ip_character.IPCharacterEnum[] __TeamMember;

		[fsSerializeAs("selfTeamCheckType")]
		[LubanName("selfTeamCheckType")]
		private cfg.action.CheckTeamType __selfTeamCheckType;

		[fsSerializeAs("Icon")]
		[LubanName("Icon")]
		private string __Icon;

		[fsSerializeAs("IconSmall")]
		[LubanName("IconSmall")]
		private string __IconSmall;

		[fsSerializeAs("NarrateOnly")]
		[LubanName("NarrateOnly")]
		private bool __NarrateOnly;

		[fsSerializeAs("IsStoryScriptOnly")]
		[LubanName("IsStoryScriptOnly")]
		private int __IsStoryScriptOnly;

		[fsSerializeAs("DescriptionTextID")]
		[LubanName("DescriptionTextID")]
		private int __DescriptionTextID;

		public const int __ID__ = -691364140;

		public cfg.TeamName.TeamID Id
		{
			get
			{
				return __id;
			}
			set
			{
				__id = value;
			}
		}

		public string Name
		{
			get
			{
				return __Name;
			}
			set
			{
				__Name = value;
			}
		}

		public cfg.ip_character.IPCharacterEnum[] TeamMember
		{
			get
			{
				return __TeamMember;
			}
			set
			{
				__TeamMember = value;
			}
		}

		public cfg.action.CheckTeamType SelfTeamCheckType
		{
			get
			{
				return __selfTeamCheckType;
			}
			set
			{
				__selfTeamCheckType = value;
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

		public string IconSmall
		{
			get
			{
				return __IconSmall;
			}
			set
			{
				__IconSmall = value;
			}
		}

		public bool NarrateOnly
		{
			get
			{
				return __NarrateOnly;
			}
			set
			{
				__NarrateOnly = value;
			}
		}

		public int IsStoryScriptOnly
		{
			get
			{
				return __IsStoryScriptOnly;
			}
			set
			{
				__IsStoryScriptOnly = value;
			}
		}

		public int DescriptionTextID
		{
			get
			{
				return __DescriptionTextID;
			}
			set
			{
				__DescriptionTextID = value;
			}
		}

		public CTeamsNameConf(ByteBuf _buf)
		{
			int num = 1;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					cfg.ip_character.IPCharacterEnum iPCharacterEnum = (cfg.ip_character.IPCharacterEnum)((ByteBuf)(_buf)).ReadInt();
					((cfg.PresetTeam.CTeamsNameConf)(this)).TeamMember[num3] = iPCharacterEnum;
					num3 = ExprUtility.Add((num3), (1));
					goto IL_00eb;
				}
				case 0:
					num = ((num3 >= num2) ? 3 : 2);
					break;
				default:
					base..ctor();
					((cfg.PresetTeam.CTeamsNameConf)(this)).Id = (cfg.TeamName.TeamID)(((ByteBuf)(_buf)).ReadInt());
					((cfg.PresetTeam.CTeamsNameConf)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.PresetTeam.CTeamsNameConf)(this)).TeamMember = (new cfg.ip_character.IPCharacterEnum[num2]);
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00eb;
				case 3:
					{
						((cfg.PresetTeam.CTeamsNameConf)(this)).SelfTeamCheckType = (cfg.action.CheckTeamType)(((ByteBuf)(_buf)).ReadInt());
						((cfg.PresetTeam.CTeamsNameConf)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
						((cfg.PresetTeam.CTeamsNameConf)(this)).IconSmall = (string)(((ByteBuf)(_buf)).ReadString());
						((cfg.PresetTeam.CTeamsNameConf)(this)).NarrateOnly = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						((cfg.PresetTeam.CTeamsNameConf)(this)).IsStoryScriptOnly = (((ByteBuf)(_buf)).ReadInt());
						((cfg.PresetTeam.CTeamsNameConf)(this)).DescriptionTextID = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_00eb:
					num = 0;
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
				default:
					((cfg.PresetTeam.CTeamsNameConf)(this)).Id = (cfg.TeamName.TeamID)(((ByteBuf)(_buf)).ReadInt());
					((cfg.PresetTeam.CTeamsNameConf)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.PresetTeam.CTeamsNameConf)(this)).TeamMember = (new cfg.ip_character.IPCharacterEnum[num3]);
					num2 = 0;
					goto IL_00d6;
				case 2:
				{
					cfg.ip_character.IPCharacterEnum iPCharacterEnum = (cfg.ip_character.IPCharacterEnum)((ByteBuf)(_buf)).ReadInt();
					((cfg.PresetTeam.CTeamsNameConf)(this)).TeamMember[num2] = iPCharacterEnum;
					num2 += 1;
					goto IL_00d6;
				}
				case 0:
					num = ((num2 >= num3) ? 3 : 2);
					break;
				case 3:
					{
						((cfg.PresetTeam.CTeamsNameConf)(this)).SelfTeamCheckType = (cfg.action.CheckTeamType)(((ByteBuf)(_buf)).ReadInt());
						((cfg.PresetTeam.CTeamsNameConf)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
						((cfg.PresetTeam.CTeamsNameConf)(this)).IconSmall = (string)(((ByteBuf)(_buf)).ReadString());
						((cfg.PresetTeam.CTeamsNameConf)(this)).NarrateOnly = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						((cfg.PresetTeam.CTeamsNameConf)(this)).IsStoryScriptOnly = (((ByteBuf)(_buf)).ReadInt());
						((cfg.PresetTeam.CTeamsNameConf)(this)).DescriptionTextID = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_00d6:
					num = 0;
					break;
				}
			}
		}

		public static CTeamsNameConf DeserializeCTeamsNameConf(ByteBuf _buf)
		{
			return new CTeamsNameConf(_buf);
		}

		public override int GetTypeId()
		{
			return -691364140;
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
			array[0] = "{ Id:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.PresetTeam.CTeamsNameConf)(this)).Id.ToString();
			array[2] = ",Name:";
			array[3] = ((cfg.PresetTeam.CTeamsNameConf)(this)).Name;
			array[4] = ",TeamMember:";
			array[5] = StringUtil.CollectionToString((IEnumerable<cfg.ip_character.IPCharacterEnum>)(((cfg.PresetTeam.CTeamsNameConf)(this)).TeamMember));
			array[6] = ",SelfTeamCheckType:";
			array[7] = ((cfg.PresetTeam.CTeamsNameConf)(this)).SelfTeamCheckType.ToString();
			array[8] = ",Icon:";
			array[9] = ((cfg.PresetTeam.CTeamsNameConf)(this)).Icon;
			array[10] = ",IconSmall:";
			array[11] = ((cfg.PresetTeam.CTeamsNameConf)(this)).IconSmall;
			array[12] = ",NarrateOnly:";
			array[13] = ((cfg.PresetTeam.CTeamsNameConf)(this)).NarrateOnly.ToString();
			array[ExprUtility.Add((1343776737), (-1343776723))] = ",IsStoryScriptOnly:";
			array[0x7FE0CA88 ^ 2145438343] = ((cfg.PresetTeam.CTeamsNameConf)(this)).IsStoryScriptOnly.ToString();
			array[16] = ",DescriptionTextID:";
			array[17] = ((cfg.PresetTeam.CTeamsNameConf)(this)).DescriptionTextID.ToString();
			array[18] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((cfg.PresetTeam.CTeamsNameConf)(this)).Name.ToString();
		}
	}
}
