namespace cfg.Cultivation
{
	[Serializable]
	[Name("", 0)]
	public sealed class CWeather : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("Text")]
		[LubanName("Text")]
		private string __Text;

		[fsSerializeAs("HeaderIcon")]
		[LubanName("HeaderIcon")]
		private string __HeaderIcon;

		[fsSerializeAs("Icon")]
		[LubanName("Icon")]
		private string __Icon;

		[fsSerializeAs("WeatherType")]
		[LubanName("WeatherType")]
		private EWeatherType __WeatherType;

		public const int __ID__ = -535721711;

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

		public string Text
		{
			get
			{
				return __Text;
			}
			set
			{
				__Text = value;
			}
		}

		public string HeaderIcon
		{
			get
			{
				return __HeaderIcon;
			}
			set
			{
				__HeaderIcon = value;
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

		public EWeatherType WeatherType
		{
			get
			{
				return __WeatherType;
			}
			set
			{
				__WeatherType = value;
			}
		}

		public CWeather(ByteBuf _buf)
		{
			((cfg.Cultivation.CWeather)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CWeather)(this)).Text = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.Cultivation.CWeather)(this)).HeaderIcon = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.Cultivation.CWeather)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.Cultivation.CWeather)(this)).WeatherType = (cfg.Cultivation.EWeatherType)(((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Cultivation.CWeather)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CWeather)(this)).Text = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.Cultivation.CWeather)(this)).HeaderIcon = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.Cultivation.CWeather)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.Cultivation.CWeather)(this)).WeatherType = (cfg.Cultivation.EWeatherType)(((ByteBuf)(_buf)).ReadInt());
		}

		public static CWeather DeserializeCWeather(ByteBuf _buf)
		{
			return new CWeather(_buf);
		}

		public override int GetTypeId()
		{
			return -535721711;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[11];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ ID:";
			array[1] = ((cfg.Cultivation.CWeather)(this)).ID.ToString();
			array[2] = ",Text:";
			array[3] = ((cfg.Cultivation.CWeather)(this)).Text;
			array[4] = ",HeaderIcon:";
			array[5] = ((cfg.Cultivation.CWeather)(this)).HeaderIcon;
			array[6] = ",Icon:";
			array[7] = ((cfg.Cultivation.CWeather)(this)).Icon;
			array[8] = ",WeatherType:";
			array[9] = ((cfg.Cultivation.CWeather)(this)).WeatherType.ToString();
			array[10] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
