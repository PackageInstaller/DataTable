namespace cfg.CommonCondition
{
	[Serializable]
	[Name("日初始积分", 0)]
	public sealed class DayInitPoint : CultivationStatusConditionBase
	{
		[fsSerializeAs("CompareType")]
		[LubanName("CompareType")]
		private int __CompareType;

		[fsSerializeAs("Count")]
		[LubanName("Count")]
		private int __Count;

		[fsSerializeAs("Day")]
		[LubanName("Day")]
		private int __Day;

		[fsSerializeAs("CountType")]
		[LubanName("CountType")]
		private int __CountType;

		public const int __ID__ = -2033720286;

		public int CompareType
		{
			get
			{
				return __CompareType;
			}
			set
			{
				__CompareType = value;
			}
		}

		public int Count
		{
			get
			{
				return __Count;
			}
			set
			{
				__Count = value;
			}
		}

		public int Day
		{
			get
			{
				return __Day;
			}
			set
			{
				__Day = value;
			}
		}

		public int CountType
		{
			get
			{
				return __CountType;
			}
			set
			{
				__CountType = value;
			}
		}

		public DayInitPoint(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.DayInitPoint)(this)).CompareType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.DayInitPoint)(this)).Count = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.DayInitPoint)(this)).Day = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.DayInitPoint)(this)).CountType = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.DayInitPoint)(this)).CompareType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.DayInitPoint)(this)).Count = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.DayInitPoint)(this)).Day = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.DayInitPoint)(this)).CountType = (((ByteBuf)(_buf)).ReadInt());
		}

		public static DayInitPoint DeserializeDayInitPoint(ByteBuf _buf)
		{
			return new DayInitPoint(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Add((-791894475), (-1241825811));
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
			string[] array = new string[9];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ CompareType:";
			array[1] = ((cfg.CommonCondition.DayInitPoint)(this)).CompareType.ToString();
			array[2] = ",Count:";
			array[3] = ((cfg.CommonCondition.DayInitPoint)(this)).Count.ToString();
			array[4] = ",Day:";
			array[5] = ((cfg.CommonCondition.DayInitPoint)(this)).Day.ToString();
			array[6] = ",CountType:";
			array[7] = ((cfg.CommonCondition.DayInitPoint)(this)).CountType.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
