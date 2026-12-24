namespace cfg.CommonEffect
{
	[Serializable]
	[Name("必选行程项", 0)]
	public sealed class MustSchedule : CultivationEffectBase
	{
		[fsSerializeAs("ScheduleType")]
		[LubanName("ScheduleType")]
		private cfg.Cultivation.ECharacterScheduleType __ScheduleType;

		[fsSerializeAs("ScheduleSubType")]
		[LubanName("ScheduleSubType")]
		private int __ScheduleSubType;

		public const int __ID__ = -1281494766;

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

		public int ScheduleSubType
		{
			get
			{
				return __ScheduleSubType;
			}
			set
			{
				__ScheduleSubType = value;
			}
		}

		public MustSchedule(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonEffect.MustSchedule)(this)).ScheduleType = (cfg.Cultivation.ECharacterScheduleType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.MustSchedule)(this)).ScheduleSubType = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonEffect.MustSchedule)(this)).ScheduleType = (cfg.Cultivation.ECharacterScheduleType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.MustSchedule)(this)).ScheduleSubType = (((ByteBuf)(_buf)).ReadInt());
		}

		public static MustSchedule DeserializeMustSchedule(ByteBuf _buf)
		{
			return new MustSchedule(_buf);
		}

		public override int GetTypeId()
		{
			return -1281494766;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ ScheduleType:";
			array[1] = ((cfg.CommonEffect.MustSchedule)(this)).ScheduleType.ToString();
			array[2] = ",ScheduleSubType:";
			array[3] = ((cfg.CommonEffect.MustSchedule)(this)).ScheduleSubType.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
