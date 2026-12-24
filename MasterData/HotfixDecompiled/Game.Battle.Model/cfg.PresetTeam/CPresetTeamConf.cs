namespace cfg.PresetTeam
{
	[Serializable]
	public abstract class CPresetTeamConf : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("name")]
		[LubanName("name")]
		private string __name;

		[fsSerializeAs("boardFile")]
		[LubanName("boardFile")]
		private string __boardFile;

		[fsSerializeAs("TeamName")]
		[LubanName("TeamName")]
		private string __TeamName;

		[fsSerializeAs("FanNum")]
		[LubanName("FanNum")]
		private int __FanNum;

		[fsSerializeAs("WinRate")]
		[LubanName("WinRate")]
		private FP __WinRate;

		public int Id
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
				return __name;
			}
			set
			{
				__name = value;
			}
		}

		public string BoardFile
		{
			get
			{
				return __boardFile;
			}
			set
			{
				__boardFile = value;
			}
		}

		public string TeamName
		{
			get
			{
				return __TeamName;
			}
			set
			{
				__TeamName = value;
			}
		}

		public int FanNum
		{
			get
			{
				return __FanNum;
			}
			set
			{
				__FanNum = value;
			}
		}

		public FP WinRate
		{
			get
			{
				return __WinRate;
			}
			set
			{
				__WinRate = value;
			}
		}

		public CPresetTeamConf(ByteBuf _buf)
		{
			((cfg.PresetTeam.CPresetTeamConf)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((cfg.PresetTeam.CPresetTeamConf)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.PresetTeam.CPresetTeamConf)(this)).BoardFile = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.PresetTeam.CPresetTeamConf)(this)).TeamName = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.PresetTeam.CPresetTeamConf)(this)).FanNum = (((ByteBuf)(_buf)).ReadInt());
			((cfg.PresetTeam.CPresetTeamConf)(this)).WinRate = (((ByteBuf)(_buf)).ReadFP64());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.PresetTeam.CPresetTeamConf)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((cfg.PresetTeam.CPresetTeamConf)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.PresetTeam.CPresetTeamConf)(this)).BoardFile = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.PresetTeam.CPresetTeamConf)(this)).TeamName = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.PresetTeam.CPresetTeamConf)(this)).FanNum = (((ByteBuf)(_buf)).ReadInt());
			((cfg.PresetTeam.CPresetTeamConf)(this)).WinRate = (((ByteBuf)(_buf)).ReadFP64());
		}

		public static CPresetTeamConf DeserializeCPresetTeamConf(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return new CPlayerTeamConf(_buf);
				default:
					num2 = ((ByteBuf)(_buf)).ReadInt();
					num = ((num2 == -2034078637) ? 1 : 0);
					break;
				case 3:
					return new CChallengeTeamConf(_buf);
				case 0:
					if (num2 == 1209381843)
					{
						num = 3;
						break;
					}
					throw new Bright.Serialization.SerializationException();
				}
			}
		}

		public virtual void Resolve(Dictionary<string, object> _tables)
		{
		}

		public virtual void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[13];
			array[0] = "{ Id:";
			array[1] = ((cfg.PresetTeam.CPresetTeamConf)(this)).Id.ToString();
			array[2] = ",Name:";
			array[3] = ((cfg.PresetTeam.CPresetTeamConf)(this)).Name;
			array[4] = ",BoardFile:";
			array[5] = ((cfg.PresetTeam.CPresetTeamConf)(this)).BoardFile;
			array[6] = ",TeamName:";
			array[7] = ((cfg.PresetTeam.CPresetTeamConf)(this)).TeamName;
			array[8] = ",FanNum:";
			array[9] = ((cfg.PresetTeam.CPresetTeamConf)(this)).FanNum.ToString();
			array[10] = ",WinRate:";
			array[11] = ((cfg.PresetTeam.CPresetTeamConf)(this)).WinRate.ToString();
			array[12] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((cfg.PresetTeam.CPresetTeamConf)(this)).Name.ToString();
		}
	}
}
