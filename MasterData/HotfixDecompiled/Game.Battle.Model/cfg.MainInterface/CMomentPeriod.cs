namespace cfg.MainInterface
{
	[Serializable]
	[Name("", 0)]
	public sealed class CMomentPeriod : BeanBase
	{
		[fsSerializeAs("start_time")]
		[LubanName("start_time")]
		private string __start_time;

		[fsSerializeAs("end_time")]
		[LubanName("end_time")]
		private string __end_time;

		[fsSerializeAs("moment")]
		[LubanName("moment")]
		private cfg.Cultivation.EScheduleMomentType __moment;

		public const int __ID__ = 867063222;

		public string StartTime
		{
			get
			{
				return __start_time;
			}
			set
			{
				__start_time = value;
			}
		}

		public string EndTime
		{
			get
			{
				return __end_time;
			}
			set
			{
				__end_time = value;
			}
		}

		public cfg.Cultivation.EScheduleMomentType Moment
		{
			get
			{
				return __moment;
			}
			set
			{
				__moment = value;
			}
		}

		public CMomentPeriod(ByteBuf _buf)
		{
			((CMomentPeriod)(this)).StartTime = (string)(((ByteBuf)(_buf)).ReadString());
			((CMomentPeriod)(this)).EndTime = (string)(((ByteBuf)(_buf)).ReadString());
			((CMomentPeriod)(this)).Moment = (cfg.Cultivation.EScheduleMomentType)(((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CMomentPeriod)(this)).StartTime = (string)(((ByteBuf)(_buf)).ReadString());
			((CMomentPeriod)(this)).EndTime = (string)(((ByteBuf)(_buf)).ReadString());
			((CMomentPeriod)(this)).Moment = (cfg.Cultivation.EScheduleMomentType)(((ByteBuf)(_buf)).ReadInt());
		}

		public static CMomentPeriod DeserializeCMomentPeriod(ByteBuf _buf)
		{
			return new CMomentPeriod(_buf);
		}

		public override int GetTypeId()
		{
			return 867063222;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[0] = "{ StartTime:";
			array[1] = ((CMomentPeriod)(this)).StartTime;
			array[2] = ",EndTime:";
			array[3] = ((CMomentPeriod)(this)).EndTime;
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",Moment:";
			array[5] = ((CMomentPeriod)(this)).Moment.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
