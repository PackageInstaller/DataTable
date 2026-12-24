namespace cfg.CommonCondition
{
	[Serializable]
	[Name("每周期养成日第n天", 0)]
	public sealed class CycleScheduleDay : CultivationStatusConditionBase
	{
		[fsSerializeAs("DayType")]
		[LubanName("DayType")]
		private cfg.Cultivation.EScheduleType __DayType;

		[fsSerializeAs("DayIndex")]
		[LubanName("DayIndex")]
		private int __DayIndex;

		public const int __ID__ = -1460101187;

		public cfg.Cultivation.EScheduleType DayType
		{
			get
			{
				return __DayType;
			}
			set
			{
				__DayType = value;
			}
		}

		public int DayIndex
		{
			get
			{
				return __DayIndex;
			}
			set
			{
				__DayIndex = value;
			}
		}

		public CycleScheduleDay(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.CycleScheduleDay)(this)).DayType = (cfg.Cultivation.EScheduleType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CycleScheduleDay)(this)).DayIndex = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.CycleScheduleDay)(this)).DayType = (cfg.Cultivation.EScheduleType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CycleScheduleDay)(this)).DayIndex = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CycleScheduleDay DeserializeCycleScheduleDay(ByteBuf _buf)
		{
			return new CycleScheduleDay(_buf);
		}

		public override int GetTypeId()
		{
			return -1460101187;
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
			string[] array = new string[5];
			array[0] = "{ DayType:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.CommonCondition.CycleScheduleDay)(this)).DayType.ToString();
			array[2] = ",DayIndex:";
			array[3] = ((cfg.CommonCondition.CycleScheduleDay)(this)).DayIndex.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
