namespace cfg.CommonCondition
{
	[Serializable]
	[Name("参与日程天数", 0)]
	public sealed class ScheduleDayCnt : CultivationStatusConditionBase
	{
		[fsSerializeAs("ScheduleType")]
		[LubanName("ScheduleType")]
		private cfg.Cultivation.ECharacterScheduleType __ScheduleType;

		[fsSerializeAs("ScheduleSubType")]
		[LubanName("ScheduleSubType")]
		private int __ScheduleSubType;

		[fsSerializeAs("DayCnt")]
		[LubanName("DayCnt")]
		private int __DayCnt;

		[fsSerializeAs("IsContinuous")]
		[LubanName("IsContinuous")]
		private int __IsContinuous;

		public const int __ID__ = 167725090;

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

		public int DayCnt
		{
			get
			{
				return __DayCnt;
			}
			set
			{
				__DayCnt = value;
			}
		}

		public int IsContinuous
		{
			get
			{
				return __IsContinuous;
			}
			set
			{
				__IsContinuous = value;
			}
		}

		public ScheduleDayCnt(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.ScheduleDayCnt)(this)).ScheduleType = (cfg.Cultivation.ECharacterScheduleType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.ScheduleDayCnt)(this)).ScheduleSubType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.ScheduleDayCnt)(this)).DayCnt = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.ScheduleDayCnt)(this)).IsContinuous = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.ScheduleDayCnt)(this)).ScheduleType = (cfg.Cultivation.ECharacterScheduleType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.ScheduleDayCnt)(this)).ScheduleSubType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.ScheduleDayCnt)(this)).DayCnt = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.ScheduleDayCnt)(this)).IsContinuous = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ScheduleDayCnt DeserializeScheduleDayCnt(ByteBuf _buf)
		{
			return new ScheduleDayCnt(_buf);
		}

		public override int GetTypeId()
		{
			return 167725090;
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
			array[0] = "{ ScheduleType:";
			array[1] = ((cfg.CommonCondition.ScheduleDayCnt)(this)).ScheduleType.ToString();
			array[2] = ",ScheduleSubType:";
			array[3] = ((cfg.CommonCondition.ScheduleDayCnt)(this)).ScheduleSubType.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",DayCnt:";
			array[5] = ((cfg.CommonCondition.ScheduleDayCnt)(this)).DayCnt.ToString();
			array[6] = ",IsContinuous:";
			array[7] = ((cfg.CommonCondition.ScheduleDayCnt)(this)).IsContinuous.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
