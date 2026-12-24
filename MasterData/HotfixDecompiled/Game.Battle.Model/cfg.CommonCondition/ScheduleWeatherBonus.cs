namespace cfg.CommonCondition
{
	[Serializable]
	[Name("日程天气加成", 0)]
	public sealed class ScheduleWeatherBonus : CultivationStatusConditionBase
	{
		[fsSerializeAs("WeatherID")]
		[LubanName("WeatherID")]
		private int __WeatherID;

		public const int __ID__ = -1282409280;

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

		public ScheduleWeatherBonus(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.ScheduleWeatherBonus)(this)).WeatherID = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.ScheduleWeatherBonus)(this)).WeatherID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ScheduleWeatherBonus DeserializeScheduleWeatherBonus(ByteBuf _buf)
		{
			return new ScheduleWeatherBonus(_buf);
		}

		public override int GetTypeId()
		{
			return -1282409280;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonCondition.CultivationStatusConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonCondition.CultivationStatusConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			return "{ WeatherID:" + ((cfg.CommonCondition.ScheduleWeatherBonus)(this)).WeatherID + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
