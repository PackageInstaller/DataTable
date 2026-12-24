namespace cfg.Cultivation
{
	public class TbCultivationCONST : TableBase<CCultivationCONST>
	{
		private readonly CCultivationCONST _data;

		public override string NameSpace => "Cultivation";

		public int BasicNightChatPressureDecrease => ((cfg.Cultivation.CCultivationCONST)(_data)).BasicNightChatPressureDecrease;

		public int StandbyStoryID => ((cfg.Cultivation.CCultivationCONST)(_data)).StandbyStoryID;

		public int PressureMaxAttentionTextID => ((cfg.Cultivation.CCultivationCONST)(_data)).PressureMaxAttentionTextID;

		public int LiveCharacterCountLimit => ((cfg.Cultivation.CCultivationCONST)(_data)).LiveCharacterCountLimit;

		public int GoldCardInheritRequiredValue => ((cfg.Cultivation.CCultivationCONST)(_data)).GoldCardInheritRequiredValue;

		public int PurpleCardInheritRequiredValue => ((cfg.Cultivation.CCultivationCONST)(_data)).PurpleCardInheritRequiredValue;

		public int BlueCardInheritRequiredValue => ((cfg.Cultivation.CCultivationCONST)(_data)).BlueCardInheritRequiredValue;

		public int GreenCardInheritRequiredValue => ((cfg.Cultivation.CCultivationCONST)(_data)).GreenCardInheritRequiredValue;

		public int MaxLiveCharacterCount => ((cfg.Cultivation.CCultivationCONST)(_data)).MaxLiveCharacterCount;

		public int MemoryCardMaximumValue => ((cfg.Cultivation.CCultivationCONST)(_data)).MemoryCardMaximumValue;

		public int GrandSlamScriptID => ((cfg.Cultivation.CCultivationCONST)(_data)).GrandSlamScriptID;

		public int Day1ArrangeScheduleId => ((cfg.Cultivation.CCultivationCONST)(_data)).Day1ArrangeScheduleId;

		public int Day2ArrangeScheduleId => ((cfg.Cultivation.CCultivationCONST)(_data)).Day2ArrangeScheduleId;

		public int Day3MatchDayScheduleId => ((cfg.Cultivation.CCultivationCONST)(_data)).Day3MatchDayScheduleId;

		public int PrepareUnlockScheduleId => ((cfg.Cultivation.CCultivationCONST)(_data)).PrepareUnlockScheduleId;

		public int InvestigateUnlockScheduleId => ((cfg.Cultivation.CCultivationCONST)(_data)).InvestigateUnlockScheduleId;

		public int IntelligenceMaxCount => ((cfg.Cultivation.CCultivationCONST)(_data)).IntelligenceMaxCount;

		public int AssistCardEquipLevel => ((cfg.Cultivation.CCultivationCONST)(_data)).AssistCardEquipLevel;

		public int MaxTrainRewardDeviation => ((cfg.Cultivation.CCultivationCONST)(_data)).MaxTrainRewardDeviation;

		public TbCultivationCONST(ByteBuf _buf)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					throw new Bright.Serialization.SerializationException("table mode=one, but size != 1");
				default:
					base..ctor();
					num = ((((ByteBuf)(_buf)).ReadSize() != ExprUtility.Xor((-2097817526), (-2097817525))) ? 0 : 1);
					break;
				case 1:
					_data = cfg.Cultivation.CCultivationCONST.DeserializeCCultivationCONST((ByteBuf)(_buf));
					return;
				}
			}
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.Cultivation.CCultivationCONST)(_data)).Resolve((Dictionary<string, object>)(_tables));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			((cfg.Cultivation.CCultivationCONST)(_data)).TranslateText((Func<string, string, string>)(translator));
		}
	}
}
