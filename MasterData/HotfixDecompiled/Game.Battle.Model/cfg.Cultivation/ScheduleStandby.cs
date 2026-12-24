namespace cfg.Cultivation
{
	[Serializable]
	public sealed class ScheduleStandby : BeanBase
	{
		[fsSerializeAs("RegionID")]
		[LubanName("RegionID")]
		private int __RegionID;

		[fsSerializeAs("WeatherID")]
		[LubanName("WeatherID")]
		private int __WeatherID;

		[fsSerializeAs("DayStandbyID")]
		[LubanName("DayStandbyID")]
		private int __DayStandbyID;

		[fsSerializeAs("NightStandbyID")]
		[LubanName("NightStandbyID")]
		private int __NightStandbyID;

		public const int __ID__ = 1932734742;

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

		public int DayStandbyID
		{
			get
			{
				return __DayStandbyID;
			}
			set
			{
				__DayStandbyID = value;
			}
		}

		public int NightStandbyID
		{
			get
			{
				return __NightStandbyID;
			}
			set
			{
				__NightStandbyID = value;
			}
		}

		public ScheduleStandby(ByteBuf _buf)
		{
			((cfg.Cultivation.ScheduleStandby)(this)).RegionID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ScheduleStandby)(this)).WeatherID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ScheduleStandby)(this)).DayStandbyID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ScheduleStandby)(this)).NightStandbyID = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Cultivation.ScheduleStandby)(this)).RegionID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ScheduleStandby)(this)).WeatherID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ScheduleStandby)(this)).DayStandbyID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.ScheduleStandby)(this)).NightStandbyID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ScheduleStandby DeserializeScheduleStandby(ByteBuf _buf)
		{
			return new ScheduleStandby(_buf);
		}

		public override int GetTypeId()
		{
			return 1932734742;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[9];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ RegionID:";
			array[1] = ((cfg.Cultivation.ScheduleStandby)(this)).RegionID.ToString();
			array[2] = ",WeatherID:";
			array[3] = ((cfg.Cultivation.ScheduleStandby)(this)).WeatherID.ToString();
			array[4] = ",DayStandbyID:";
			array[5] = ((cfg.Cultivation.ScheduleStandby)(this)).DayStandbyID.ToString();
			array[6] = ",NightStandbyID:";
			array[7] = ((cfg.Cultivation.ScheduleStandby)(this)).NightStandbyID.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
