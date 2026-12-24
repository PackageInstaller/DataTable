namespace cfg.CommonEffect
{
	[Serializable]
	[Name("日程获得心得卡", 0)]
	public sealed class ScheduleAddCard : CultivationEffectBase
	{
		[fsSerializeAs("ScheduleType")]
		[LubanName("ScheduleType")]
		private cfg.Cultivation.ECharacterScheduleType __ScheduleType;

		[fsSerializeAs("ScheduleSubType")]
		[LubanName("ScheduleSubType")]
		private int __ScheduleSubType;

		[fsSerializeAs("RewardId")]
		[LubanName("RewardId")]
		private int __RewardId;

		public const int __ID__ = -942976472;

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

		public int RewardId
		{
			get
			{
				return __RewardId;
			}
			set
			{
				__RewardId = value;
			}
		}

		public ScheduleAddCard(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonEffect.ScheduleAddCard)(this)).ScheduleType = (cfg.Cultivation.ECharacterScheduleType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.ScheduleAddCard)(this)).ScheduleSubType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.ScheduleAddCard)(this)).RewardId = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonEffect.ScheduleAddCard)(this)).ScheduleType = (cfg.Cultivation.ECharacterScheduleType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.ScheduleAddCard)(this)).ScheduleSubType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.ScheduleAddCard)(this)).RewardId = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ScheduleAddCard DeserializeScheduleAddCard(ByteBuf _buf)
		{
			return new ScheduleAddCard(_buf);
		}

		public override int GetTypeId()
		{
			return -942976472;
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
			string[] array = new string[7];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ ScheduleType:";
			array[1] = ((cfg.CommonEffect.ScheduleAddCard)(this)).ScheduleType.ToString();
			array[2] = ",ScheduleSubType:";
			array[3] = ((cfg.CommonEffect.ScheduleAddCard)(this)).ScheduleSubType.ToString();
			array[4] = ",RewardId:";
			array[5] = ((cfg.CommonEffect.ScheduleAddCard)(this)).RewardId.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
