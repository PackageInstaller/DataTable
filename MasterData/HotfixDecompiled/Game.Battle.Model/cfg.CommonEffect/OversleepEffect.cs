namespace cfg.CommonEffect
{
	[Serializable]
	[Name("压力大，睡过头", 0)]
	public sealed class OversleepEffect : CultivationEffectBase
	{
		[fsSerializeAs("PressureThreshold")]
		[LubanName("PressureThreshold")]
		private int __PressureThreshold;

		[fsSerializeAs("PressureDecrease")]
		[LubanName("PressureDecrease")]
		private int __PressureDecrease;

		[fsSerializeAs("StoryLogicId")]
		[LubanName("StoryLogicId")]
		private int __StoryLogicId;

		[fsSerializeAs("RewardModifyStatusId")]
		[LubanName("RewardModifyStatusId")]
		private int __RewardModifyStatusId;

		public const int __ID__ = 1389179746;

		public int PressureThreshold
		{
			get
			{
				return __PressureThreshold;
			}
			set
			{
				__PressureThreshold = value;
			}
		}

		public int PressureDecrease
		{
			get
			{
				return __PressureDecrease;
			}
			set
			{
				__PressureDecrease = value;
			}
		}

		public int StoryLogicId
		{
			get
			{
				return __StoryLogicId;
			}
			set
			{
				__StoryLogicId = value;
			}
		}

		public cfg.story.CTbStoryLogic StoryLogicId_Ref { get; private set; }

		public int RewardModifyStatusId
		{
			get
			{
				return __RewardModifyStatusId;
			}
			set
			{
				__RewardModifyStatusId = value;
			}
		}

		public cfg.Cultivation.CCultivationStatus RewardModifyStatusId_Ref { get; private set; }

		public OversleepEffect(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonEffect.OversleepEffect)(this)).PressureThreshold = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.OversleepEffect)(this)).PressureDecrease = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.OversleepEffect)(this)).StoryLogicId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.OversleepEffect)(this)).RewardModifyStatusId = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonEffect.OversleepEffect)(this)).PressureThreshold = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.OversleepEffect)(this)).PressureDecrease = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.OversleepEffect)(this)).StoryLogicId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.OversleepEffect)(this)).RewardModifyStatusId = (((ByteBuf)(_buf)).ReadInt());
		}

		public static OversleepEffect DeserializeOversleepEffect(ByteBuf _buf)
		{
			return new OversleepEffect(_buf);
		}

		public override int GetTypeId()
		{
			return 1725108597 ^ 0x341E2217;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).Resolve((Dictionary<string, object>)(_tables));
			((cfg.CommonEffect.OversleepEffect)(this)).StoryLogicId_Ref = (cfg.story.CTbStoryLogic)(((cfg.story.TbStoryLogic)(_tables["story.TbStoryLogic"] as cfg.story.TbStoryLogic)).GetOrDefault((((cfg.CommonEffect.OversleepEffect)(this)).StoryLogicId)));
			((cfg.CommonEffect.OversleepEffect)(this)).RewardModifyStatusId_Ref = (cfg.Cultivation.CCultivationStatus)(((cfg.Cultivation.TbCultivationStatus)(_tables["Cultivation.TbCultivationStatus"] as cfg.Cultivation.TbCultivationStatus)).GetOrDefault((((cfg.CommonEffect.OversleepEffect)(this)).RewardModifyStatusId)));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[9];
			array[0] = "{ PressureThreshold:";
			array[1] = ((cfg.CommonEffect.OversleepEffect)(this)).PressureThreshold.ToString();
			array[2] = ",PressureDecrease:";
			array[3] = ((cfg.CommonEffect.OversleepEffect)(this)).PressureDecrease.ToString();
			array[4] = ",StoryLogicId:";
			array[5] = ((cfg.CommonEffect.OversleepEffect)(this)).StoryLogicId.ToString();
			array[6] = ",RewardModifyStatusId:";
			array[7] = ((cfg.CommonEffect.OversleepEffect)(this)).RewardModifyStatusId.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
