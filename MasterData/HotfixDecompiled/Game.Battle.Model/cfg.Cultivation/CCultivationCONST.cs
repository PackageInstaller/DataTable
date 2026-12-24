namespace cfg.Cultivation
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCultivationCONST : BeanBase
	{
		[fsSerializeAs("BasicNightChatPressureDecrease")]
		[LubanName("BasicNightChatPressureDecrease")]
		private int __BasicNightChatPressureDecrease;

		[fsSerializeAs("StandbyStoryID")]
		[LubanName("StandbyStoryID")]
		private int __StandbyStoryID;

		[fsSerializeAs("PressureMaxAttentionTextID")]
		[LubanName("PressureMaxAttentionTextID")]
		private int __PressureMaxAttentionTextID;

		[fsSerializeAs("LiveCharacterCountLimit")]
		[LubanName("LiveCharacterCountLimit")]
		private int __LiveCharacterCountLimit;

		[fsSerializeAs("GoldCardInheritRequiredValue")]
		[LubanName("GoldCardInheritRequiredValue")]
		private int __GoldCardInheritRequiredValue;

		[fsSerializeAs("PurpleCardInheritRequiredValue")]
		[LubanName("PurpleCardInheritRequiredValue")]
		private int __PurpleCardInheritRequiredValue;

		[fsSerializeAs("BlueCardInheritRequiredValue")]
		[LubanName("BlueCardInheritRequiredValue")]
		private int __BlueCardInheritRequiredValue;

		[fsSerializeAs("GreenCardInheritRequiredValue")]
		[LubanName("GreenCardInheritRequiredValue")]
		private int __GreenCardInheritRequiredValue;

		[fsSerializeAs("MaxLiveCharacterCount")]
		[LubanName("MaxLiveCharacterCount")]
		private int __MaxLiveCharacterCount;

		[fsSerializeAs("MemoryCardMaximumValue")]
		[LubanName("MemoryCardMaximumValue")]
		private int __MemoryCardMaximumValue;

		[fsSerializeAs("GrandSlamScriptID")]
		[LubanName("GrandSlamScriptID")]
		private int __GrandSlamScriptID;

		[fsSerializeAs("Day1ArrangeScheduleId")]
		[LubanName("Day1ArrangeScheduleId")]
		private int __Day1ArrangeScheduleId;

		[fsSerializeAs("Day2ArrangeScheduleId")]
		[LubanName("Day2ArrangeScheduleId")]
		private int __Day2ArrangeScheduleId;

		[fsSerializeAs("Day3MatchDayScheduleId")]
		[LubanName("Day3MatchDayScheduleId")]
		private int __Day3MatchDayScheduleId;

		[fsSerializeAs("PrepareUnlockScheduleId")]
		[LubanName("PrepareUnlockScheduleId")]
		private int __PrepareUnlockScheduleId;

		[fsSerializeAs("InvestigateUnlockScheduleId")]
		[LubanName("InvestigateUnlockScheduleId")]
		private int __InvestigateUnlockScheduleId;

		[fsSerializeAs("IntelligenceMaxCount")]
		[LubanName("IntelligenceMaxCount")]
		private int __IntelligenceMaxCount;

		[fsSerializeAs("AssistCardEquipLevel")]
		[LubanName("AssistCardEquipLevel")]
		private int __AssistCardEquipLevel;

		[fsSerializeAs("MaxTrainRewardDeviation")]
		[LubanName("MaxTrainRewardDeviation")]
		private int __MaxTrainRewardDeviation;

		public const int __ID__ = 135187544;

		public int BasicNightChatPressureDecrease
		{
			get
			{
				return __BasicNightChatPressureDecrease;
			}
			set
			{
				__BasicNightChatPressureDecrease = value;
			}
		}

		public int StandbyStoryID
		{
			get
			{
				return __StandbyStoryID;
			}
			set
			{
				__StandbyStoryID = value;
			}
		}

		public int PressureMaxAttentionTextID
		{
			get
			{
				return __PressureMaxAttentionTextID;
			}
			set
			{
				__PressureMaxAttentionTextID = value;
			}
		}

		public Text PressureMaxAttentionTextID_Ref { get; private set; }

		public int LiveCharacterCountLimit
		{
			get
			{
				return __LiveCharacterCountLimit;
			}
			set
			{
				__LiveCharacterCountLimit = value;
			}
		}

		public int GoldCardInheritRequiredValue
		{
			get
			{
				return __GoldCardInheritRequiredValue;
			}
			set
			{
				__GoldCardInheritRequiredValue = value;
			}
		}

		public int PurpleCardInheritRequiredValue
		{
			get
			{
				return __PurpleCardInheritRequiredValue;
			}
			set
			{
				__PurpleCardInheritRequiredValue = value;
			}
		}

		public int BlueCardInheritRequiredValue
		{
			get
			{
				return __BlueCardInheritRequiredValue;
			}
			set
			{
				__BlueCardInheritRequiredValue = value;
			}
		}

		public int GreenCardInheritRequiredValue
		{
			get
			{
				return __GreenCardInheritRequiredValue;
			}
			set
			{
				__GreenCardInheritRequiredValue = value;
			}
		}

		public int MaxLiveCharacterCount
		{
			get
			{
				return __MaxLiveCharacterCount;
			}
			set
			{
				__MaxLiveCharacterCount = value;
			}
		}

		public int MemoryCardMaximumValue
		{
			get
			{
				return __MemoryCardMaximumValue;
			}
			set
			{
				__MemoryCardMaximumValue = value;
			}
		}

		public int GrandSlamScriptID
		{
			get
			{
				return __GrandSlamScriptID;
			}
			set
			{
				__GrandSlamScriptID = value;
			}
		}

		public CCultivationScript GrandSlamScriptID_Ref { get; private set; }

		public int Day1ArrangeScheduleId
		{
			get
			{
				return __Day1ArrangeScheduleId;
			}
			set
			{
				__Day1ArrangeScheduleId = value;
			}
		}

		public int Day2ArrangeScheduleId
		{
			get
			{
				return __Day2ArrangeScheduleId;
			}
			set
			{
				__Day2ArrangeScheduleId = value;
			}
		}

		public int Day3MatchDayScheduleId
		{
			get
			{
				return __Day3MatchDayScheduleId;
			}
			set
			{
				__Day3MatchDayScheduleId = value;
			}
		}

		public int PrepareUnlockScheduleId
		{
			get
			{
				return __PrepareUnlockScheduleId;
			}
			set
			{
				__PrepareUnlockScheduleId = value;
			}
		}

		public int InvestigateUnlockScheduleId
		{
			get
			{
				return __InvestigateUnlockScheduleId;
			}
			set
			{
				__InvestigateUnlockScheduleId = value;
			}
		}

		public int IntelligenceMaxCount
		{
			get
			{
				return __IntelligenceMaxCount;
			}
			set
			{
				__IntelligenceMaxCount = value;
			}
		}

		public int AssistCardEquipLevel
		{
			get
			{
				return __AssistCardEquipLevel;
			}
			set
			{
				__AssistCardEquipLevel = value;
			}
		}

		public int MaxTrainRewardDeviation
		{
			get
			{
				return __MaxTrainRewardDeviation;
			}
			set
			{
				__MaxTrainRewardDeviation = value;
			}
		}

		public CCultivationCONST(ByteBuf _buf)
		{
			((cfg.Cultivation.CCultivationCONST)(this)).BasicNightChatPressureDecrease = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationCONST)(this)).StandbyStoryID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationCONST)(this)).PressureMaxAttentionTextID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationCONST)(this)).LiveCharacterCountLimit = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationCONST)(this)).GoldCardInheritRequiredValue = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationCONST)(this)).PurpleCardInheritRequiredValue = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationCONST)(this)).BlueCardInheritRequiredValue = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationCONST)(this)).GreenCardInheritRequiredValue = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationCONST)(this)).MaxLiveCharacterCount = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationCONST)(this)).MemoryCardMaximumValue = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationCONST)(this)).GrandSlamScriptID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationCONST)(this)).Day1ArrangeScheduleId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationCONST)(this)).Day2ArrangeScheduleId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationCONST)(this)).Day3MatchDayScheduleId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationCONST)(this)).PrepareUnlockScheduleId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationCONST)(this)).InvestigateUnlockScheduleId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationCONST)(this)).IntelligenceMaxCount = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationCONST)(this)).AssistCardEquipLevel = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationCONST)(this)).MaxTrainRewardDeviation = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Cultivation.CCultivationCONST)(this)).BasicNightChatPressureDecrease = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationCONST)(this)).StandbyStoryID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationCONST)(this)).PressureMaxAttentionTextID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationCONST)(this)).LiveCharacterCountLimit = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationCONST)(this)).GoldCardInheritRequiredValue = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationCONST)(this)).PurpleCardInheritRequiredValue = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationCONST)(this)).BlueCardInheritRequiredValue = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationCONST)(this)).GreenCardInheritRequiredValue = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationCONST)(this)).MaxLiveCharacterCount = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationCONST)(this)).MemoryCardMaximumValue = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationCONST)(this)).GrandSlamScriptID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationCONST)(this)).Day1ArrangeScheduleId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationCONST)(this)).Day2ArrangeScheduleId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationCONST)(this)).Day3MatchDayScheduleId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationCONST)(this)).PrepareUnlockScheduleId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationCONST)(this)).InvestigateUnlockScheduleId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationCONST)(this)).IntelligenceMaxCount = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationCONST)(this)).AssistCardEquipLevel = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationCONST)(this)).MaxTrainRewardDeviation = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CCultivationCONST DeserializeCCultivationCONST(ByteBuf _buf)
		{
			return new CCultivationCONST(_buf);
		}

		public override int GetTypeId()
		{
			return 1505358555 ^ 0x51B73E83;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.Cultivation.CCultivationCONST)(this)).PressureMaxAttentionTextID_Ref = (Text)(((TbText)(_tables["common.TbText"] as TbText)).GetOrDefault((((cfg.Cultivation.CCultivationCONST)(this)).PressureMaxAttentionTextID)));
			((cfg.Cultivation.CCultivationCONST)(this)).GrandSlamScriptID_Ref = (cfg.Cultivation.CCultivationScript)(((cfg.Cultivation.TbCultivationScript)(_tables["Cultivation.TbCultivationScript"] as TbCultivationScript)).GetOrDefault((((cfg.Cultivation.CCultivationCONST)(this)).GrandSlamScriptID)));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[39];
			array[0] = "{ BasicNightChatPressureDecrease:";
			array[1] = ((cfg.Cultivation.CCultivationCONST)(this)).BasicNightChatPressureDecrease.ToString();
			array[2] = ",StandbyStoryID:";
			array[3] = ((cfg.Cultivation.CCultivationCONST)(this)).StandbyStoryID.ToString();
			array[4] = ",PressureMaxAttentionTextID:";
			array[5] = ((cfg.Cultivation.CCultivationCONST)(this)).PressureMaxAttentionTextID.ToString();
			array[6] = ",LiveCharacterCountLimit:";
			array[7] = ((cfg.Cultivation.CCultivationCONST)(this)).LiveCharacterCountLimit.ToString();
			array[8] = ",GoldCardInheritRequiredValue:";
			array[9] = ((cfg.Cultivation.CCultivationCONST)(this)).GoldCardInheritRequiredValue.ToString();
			array[ExprUtility.Add((-201418147), (201418157))] = ",PurpleCardInheritRequiredValue:";
			array[11] = ((cfg.Cultivation.CCultivationCONST)(this)).PurpleCardInheritRequiredValue.ToString();
			array[12] = ",BlueCardInheritRequiredValue:";
			array[13] = ((cfg.Cultivation.CCultivationCONST)(this)).BlueCardInheritRequiredValue.ToString();
			array[14] = ",GreenCardInheritRequiredValue:";
			array[ExprUtility.Xor((2145438344), (2145438343))] = ((cfg.Cultivation.CCultivationCONST)(this)).GreenCardInheritRequiredValue.ToString();
			array[16] = ",MaxLiveCharacterCount:";
			array[17] = ((cfg.Cultivation.CCultivationCONST)(this)).MaxLiveCharacterCount.ToString();
			array[18] = ",MemoryCardMaximumValue:";
			array[19] = ((cfg.Cultivation.CCultivationCONST)(this)).MemoryCardMaximumValue.ToString();
			array[20] = ",GrandSlamScriptID:";
			array[21] = ((cfg.Cultivation.CCultivationCONST)(this)).GrandSlamScriptID.ToString();
			array[22] = ",Day1ArrangeScheduleId:";
			array[23] = ((cfg.Cultivation.CCultivationCONST)(this)).Day1ArrangeScheduleId.ToString();
			array[24] = ",Day2ArrangeScheduleId:";
			array[25] = ((cfg.Cultivation.CCultivationCONST)(this)).Day2ArrangeScheduleId.ToString();
			array[26] = ",Day3MatchDayScheduleId:";
			array[0x663CB294 ^ 1715253903] = ((cfg.Cultivation.CCultivationCONST)(this)).Day3MatchDayScheduleId.ToString();
			array[28] = ",PrepareUnlockScheduleId:";
			array[29] = ((cfg.Cultivation.CCultivationCONST)(this)).PrepareUnlockScheduleId.ToString();
			array[0x23965891 ^ 597055631] = ",InvestigateUnlockScheduleId:";
			array[31] = ((cfg.Cultivation.CCultivationCONST)(this)).InvestigateUnlockScheduleId.ToString();
			array[32] = ",IntelligenceMaxCount:";
			array[ExprUtility.Add((-1712765078), (1712765111))] = ((cfg.Cultivation.CCultivationCONST)(this)).IntelligenceMaxCount.ToString();
			array[34] = ",AssistCardEquipLevel:";
			array[35] = ((cfg.Cultivation.CCultivationCONST)(this)).AssistCardEquipLevel.ToString();
			array[36] = ",MaxTrainRewardDeviation:";
			array[37] = ((cfg.Cultivation.CCultivationCONST)(this)).MaxTrainRewardDeviation.ToString();
			array[38] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
