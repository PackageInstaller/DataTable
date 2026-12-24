namespace cfg.LogicCondition
{
	[Serializable]
	[Name("判断天气", 0)]
	public sealed class ConditionWeather : ConditionBase
	{
		[fsSerializeAs("weather")]
		[LubanName("weather")]
		private cfg.Cultivation.EWeatherType __weather;

		public const int __ID__ = -945054518;

		public cfg.Cultivation.EWeatherType Weather
		{
			get
			{
				return __weather;
			}
			set
			{
				__weather = value;
			}
		}

		public ConditionWeather(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.LogicCondition.ConditionWeather)(this)).Weather = (cfg.Cultivation.EWeatherType)(((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.LogicCondition.ConditionWeather)(this)).Weather = (cfg.Cultivation.EWeatherType)(((ByteBuf)(_buf)).ReadInt());
		}

		public static ConditionWeather DeserializeConditionWeather(ByteBuf _buf)
		{
			return new ConditionWeather(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((-362930403), (492815314));
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.LogicCondition.ConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.LogicCondition.ConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			return "{ Weather:" + ((cfg.LogicCondition.ConditionWeather)(this)).Weather.ToString() + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
