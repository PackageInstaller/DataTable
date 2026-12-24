namespace cfg.CommonCondition
{
	[Serializable]
	[Name("参与日程", 0)]
	public sealed class ScheduleParticipation : CultivationStatusConditionBase
	{
		[fsSerializeAs("ScheduleType")]
		[LubanName("ScheduleType")]
		private cfg.Cultivation.ECharacterScheduleType __ScheduleType;

		[fsSerializeAs("ScheduleSubType")]
		[LubanName("ScheduleSubType")]
		private int __ScheduleSubType;

		[fsSerializeAs("Count")]
		[LubanName("Count")]
		private int __Count;

		[fsSerializeAs("RequirePerfect")]
		[LubanName("RequirePerfect")]
		private int __RequirePerfect;

		[fsSerializeAs("RequireJoin")]
		[LubanName("RequireJoin")]
		private int __RequireJoin;

		[fsSerializeAs("CompareLastSchedule")]
		[LubanName("CompareLastSchedule")]
		private EScheduleParticipationCompareLastSchedule __CompareLastSchedule;

		[fsSerializeAs("WatchScope")]
		[LubanName("WatchScope")]
		private int __WatchScope;

		public const int __ID__ = 862578604;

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

		public int RequirePerfect
		{
			get
			{
				return __RequirePerfect;
			}
			set
			{
				__RequirePerfect = value;
			}
		}

		public int RequireJoin
		{
			get
			{
				return __RequireJoin;
			}
			set
			{
				__RequireJoin = value;
			}
		}

		public EScheduleParticipationCompareLastSchedule CompareLastSchedule
		{
			get
			{
				return __CompareLastSchedule;
			}
			set
			{
				__CompareLastSchedule = value;
			}
		}

		public int WatchScope
		{
			get
			{
				return __WatchScope;
			}
			set
			{
				__WatchScope = value;
			}
		}

		public ScheduleParticipation(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.ScheduleParticipation)(this)).ScheduleType = (cfg.Cultivation.ECharacterScheduleType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.ScheduleParticipation)(this)).ScheduleSubType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.ScheduleParticipation)(this)).Count = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.ScheduleParticipation)(this)).RequirePerfect = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.ScheduleParticipation)(this)).RequireJoin = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.ScheduleParticipation)(this)).CompareLastSchedule = (cfg.CommonCondition.EScheduleParticipationCompareLastSchedule)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.ScheduleParticipation)(this)).WatchScope = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.ScheduleParticipation)(this)).ScheduleType = (cfg.Cultivation.ECharacterScheduleType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.ScheduleParticipation)(this)).ScheduleSubType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.ScheduleParticipation)(this)).Count = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.ScheduleParticipation)(this)).RequirePerfect = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.ScheduleParticipation)(this)).RequireJoin = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.ScheduleParticipation)(this)).CompareLastSchedule = (cfg.CommonCondition.EScheduleParticipationCompareLastSchedule)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.ScheduleParticipation)(this)).WatchScope = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ScheduleParticipation DeserializeScheduleParticipation(ByteBuf _buf)
		{
			return new ScheduleParticipation(_buf);
		}

		public override int GetTypeId()
		{
			return 862578604;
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
			string[] array = new string[0x7FE0CA88 ^ 2145438343];
			array[0] = "{ ScheduleType:";
			array[1] = ((cfg.CommonCondition.ScheduleParticipation)(this)).ScheduleType.ToString();
			array[2] = ",ScheduleSubType:";
			array[3] = ((cfg.CommonCondition.ScheduleParticipation)(this)).ScheduleSubType.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",Count:";
			array[5] = ((cfg.CommonCondition.ScheduleParticipation)(this)).Count.ToString();
			array[6] = ",RequirePerfect:";
			array[7] = ((cfg.CommonCondition.ScheduleParticipation)(this)).RequirePerfect.ToString();
			array[8] = ",RequireJoin:";
			array[9] = ((cfg.CommonCondition.ScheduleParticipation)(this)).RequireJoin.ToString();
			array[ExprUtility.Add((-201418147), (201418157))] = ",CompareLastSchedule:";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = ((cfg.CommonCondition.ScheduleParticipation)(this)).CompareLastSchedule.ToString();
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",WatchScope:";
			array[13] = ((cfg.CommonCondition.ScheduleParticipation)(this)).WatchScope.ToString();
			array[14] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
