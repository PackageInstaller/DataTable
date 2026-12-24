namespace cfg.CommonEffect
{
	[Serializable]
	[Name("修改日程收益", 0)]
	public sealed class ModifyScheduleReward : CultivationEffectBase
	{
		[fsSerializeAs("ScheduleType")]
		[LubanName("ScheduleType")]
		private cfg.Cultivation.ECharacterScheduleType __ScheduleType;

		[fsSerializeAs("ScheduleSubType")]
		[LubanName("ScheduleSubType")]
		private int __ScheduleSubType;

		[fsSerializeAs("RewardType")]
		[LubanName("RewardType")]
		private cfg.Cultivation.ERewardType __RewardType;

		[fsSerializeAs("RewardMode")]
		[LubanName("RewardMode")]
		private int __RewardMode;

		public const int __ID__ = -1702099118;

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

		public cfg.Cultivation.ERewardType RewardType
		{
			get
			{
				return __RewardType;
			}
			set
			{
				__RewardType = value;
			}
		}

		public int RewardMode
		{
			get
			{
				return __RewardMode;
			}
			set
			{
				__RewardMode = value;
			}
		}

		public ModifyScheduleReward(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonEffect.ModifyScheduleReward)(this)).ScheduleType = (cfg.Cultivation.ECharacterScheduleType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.ModifyScheduleReward)(this)).ScheduleSubType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.ModifyScheduleReward)(this)).RewardType = (cfg.Cultivation.ERewardType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.ModifyScheduleReward)(this)).RewardMode = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonEffect.ModifyScheduleReward)(this)).ScheduleType = (cfg.Cultivation.ECharacterScheduleType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.ModifyScheduleReward)(this)).ScheduleSubType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.ModifyScheduleReward)(this)).RewardType = (cfg.Cultivation.ERewardType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.ModifyScheduleReward)(this)).RewardMode = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ModifyScheduleReward DeserializeModifyScheduleReward(ByteBuf _buf)
		{
			return new ModifyScheduleReward(_buf);
		}

		public override int GetTypeId()
		{
			return -1702099118;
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
			string[] array = new string[9];
			array[0] = "{ ScheduleType:";
			array[1] = ((cfg.CommonEffect.ModifyScheduleReward)(this)).ScheduleType.ToString();
			array[2] = ",ScheduleSubType:";
			array[3] = ((cfg.CommonEffect.ModifyScheduleReward)(this)).ScheduleSubType.ToString();
			array[4] = ",RewardType:";
			array[5] = ((cfg.CommonEffect.ModifyScheduleReward)(this)).RewardType.ToString();
			array[6] = ",RewardMode:";
			array[7] = ((cfg.CommonEffect.ModifyScheduleReward)(this)).RewardMode.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
