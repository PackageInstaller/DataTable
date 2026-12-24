namespace cfg.Cultivation
{
	[Serializable]
	[Name("", 0)]
	public sealed class CTbCharacterFavourSchedule : BeanBase
	{
		[fsSerializeAs("IP")]
		[LubanName("IP")]
		private cfg.ip_character.IPCharacterEnum __IP;

		[fsSerializeAs("ScheduleType")]
		[LubanName("ScheduleType")]
		private ECharacterScheduleType __ScheduleType;

		[fsSerializeAs("TextID")]
		[LubanName("TextID")]
		private int __TextID;

		public const int __ID__ = -842629856;

		public cfg.ip_character.IPCharacterEnum IP
		{
			get
			{
				return __IP;
			}
			set
			{
				__IP = value;
			}
		}

		public ECharacterScheduleType ScheduleType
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

		public CTbCharacterFavourSchedule(ByteBuf _buf)
		{
			((CTbCharacterFavourSchedule)(this)).IP = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((CTbCharacterFavourSchedule)(this)).ScheduleType = (cfg.Cultivation.ECharacterScheduleType)(((ByteBuf)(_buf)).ReadInt());
			((CTbCharacterFavourSchedule)(this)).TextID = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CTbCharacterFavourSchedule)(this)).IP = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((CTbCharacterFavourSchedule)(this)).ScheduleType = (cfg.Cultivation.ECharacterScheduleType)(((ByteBuf)(_buf)).ReadInt());
			((CTbCharacterFavourSchedule)(this)).TextID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CTbCharacterFavourSchedule DeserializeCTbCharacterFavourSchedule(ByteBuf _buf)
		{
			return new CTbCharacterFavourSchedule(_buf);
		}

		public override int GetTypeId()
		{
			return -842629856;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((CTbCharacterFavourSchedule)(this)).TextID_Ref = (Text)(((TbText)(_tables["common.TbText"] as TbText)).GetOrDefault((((CTbCharacterFavourSchedule)(this)).TextID)));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[0] = "{ IP:";
			array[1] = ((CTbCharacterFavourSchedule)(this)).IP.ToString();
			array[2] = ",ScheduleType:";
			array[3] = ((CTbCharacterFavourSchedule)(this)).ScheduleType.ToString();
			array[4] = ",TextID:";
			array[5] = ((CTbCharacterFavourSchedule)(this)).TextID.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
