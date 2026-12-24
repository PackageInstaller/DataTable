namespace cfg.CommonCondition
{
	[Serializable]
	[Name("与施术者同日程", 0)]
	public sealed class SameScheduleAsSrc : CultivationStatusConditionBase
	{
		[fsSerializeAs("ScheduleType")]
		[LubanName("ScheduleType")]
		private cfg.Cultivation.ECharacterScheduleType __ScheduleType;

		public const int __ID__ = -640909833;

		public cfg.Cultivation.ECharacterScheduleType ScheduleType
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

		public SameScheduleAsSrc(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.SameScheduleAsSrc)(this)).ScheduleType = (cfg.Cultivation.ECharacterScheduleType)(((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.SameScheduleAsSrc)(this)).ScheduleType = (cfg.Cultivation.ECharacterScheduleType)(((ByteBuf)(_buf)).ReadInt());
		}

		public static SameScheduleAsSrc DeserializeSameScheduleAsSrc(ByteBuf _buf)
		{
			return new SameScheduleAsSrc(_buf);
		}

		public override int GetTypeId()
		{
			return -640909833;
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
			return "{ ScheduleType:" + ((cfg.CommonCondition.SameScheduleAsSrc)(this)).ScheduleType.ToString() + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
