namespace cfg.Constant
{
	public class TbConstant : TableBase<CConstant>
	{
		private readonly CConstant _data;

		public override string NameSpace => "Constant";

		public int DELAYFINISHINSECONDS => ((cfg.Constant.CConstant)(_data)).DELAYFINISHINSECONDS;

		public int ASSISTMAXSKILLENERGY => ((cfg.Constant.CConstant)(_data)).ASSISTMAXSKILLENERGY;

		public int SC1 => ((cfg.Constant.CConstant)(_data)).SC1;

		public int SC2 => ((cfg.Constant.CConstant)(_data)).SC2;

		public int SC3 => ((cfg.Constant.CConstant)(_data)).SC3;

		public int SC4 => ((cfg.Constant.CConstant)(_data)).SC4;

		public int SC5 => ((cfg.Constant.CConstant)(_data)).SC5;

		public int CHAP0SHOWUI => ((cfg.Constant.CConstant)(_data)).CHAP0SHOWUI;

		public int CHAP0SHOWTIPS => ((cfg.Constant.CConstant)(_data)).CHAP0SHOWTIPS;

		public int MAXCHARACTERUNLOCKSFORBEGINNERS => ((cfg.Constant.CConstant)(_data)).MAXCHARACTERUNLOCKSFORBEGINNERS;

		public int MEMORYCARDSTATUSID => ((cfg.Constant.CConstant)(_data)).MEMORYCARDSTATUSID;

		public int REJECTDELAY => ((cfg.Constant.CConstant)(_data)).REJECTDELAY;

		public int CHAP0DungeonID => ((cfg.Constant.CConstant)(_data)).CHAP0DungeonID;

		public string CHAP0SpecialEndEffect1 => ((cfg.Constant.CConstant)(_data)).CHAP0SpecialEndEffect1;

		public string CHAP0SpecialEndEffect2 => ((cfg.Constant.CConstant)(_data)).CHAP0SpecialEndEffect2;

		public string CHAP0SpecialEndEffect3 => ((cfg.Constant.CConstant)(_data)).CHAP0SpecialEndEffect3;

		public string CHAP0SpecialEndEffect4 => ((cfg.Constant.CConstant)(_data)).CHAP0SpecialEndEffect4;

		public List<bool> CHAR0TeamTipsEffect => ((cfg.Constant.CConstant)(_data)).CHAR0TeamTipsEffect;

		public List<bool> CHAR0BoardTipsEffect => ((cfg.Constant.CConstant)(_data)).CHAR0BoardTipsEffect;

		public bool CHAR0StartTipsEffect => ((cfg.Constant.CConstant)(_data)).CHAR0StartTipsEffect;

		public int CHAP0ForceStopRound => ((cfg.Constant.CConstant)(_data)).CHAP0ForceStopRound;

		public int DEFAULTSKIPTEXTID => ((cfg.Constant.CConstant)(_data)).DEFAULTSKIPTEXTID;

		public int CultivationSettlementDelay => ((cfg.Constant.CConstant)(_data)).CultivationSettlementDelay;

		public List<int> ROUNDAGAINSTSCR => ((cfg.Constant.CConstant)(_data)).ROUNDAGAINSTSCR;

		public float QTERoleStart => ((cfg.Constant.CConstant)(_data)).QTERoleStart;

		public float QTERoleLoop => ((cfg.Constant.CConstant)(_data)).QTERoleLoop;

		public float QTERoleEnd => ((cfg.Constant.CConstant)(_data)).QTERoleEnd;

		public int RoleSkillUnlock => ((cfg.Constant.CConstant)(_data)).RoleSkillUnlock;

		public int NormalStoryBaseID => ((cfg.Constant.CConstant)(_data)).NormalStoryBaseID;

		public int BubbleStoryBaseID => ((cfg.Constant.CConstant)(_data)).BubbleStoryBaseID;

		public int PhoneStoryBaseID => ((cfg.Constant.CConstant)(_data)).PhoneStoryBaseID;

		public int AttrOverride => ((cfg.Constant.CConstant)(_data)).AttrOverride;

		public int MEMORYCARDREPAIRUNITVALUE => ((cfg.Constant.CConstant)(_data)).MEMORYCARDREPAIRUNITVALUE;

		public float QTERoleSpeed => ((cfg.Constant.CConstant)(_data)).QTERoleSpeed;

		public int QTERoleTimeline => ((cfg.Constant.CConstant)(_data)).QTERoleTimeline;

		public int RoundTableProbabilityK => ((cfg.Constant.CConstant)(_data)).RoundTableProbabilityK;

		public int RoundTableSpecialCapPermyriad => ((cfg.Constant.CConstant)(_data)).RoundTableSpecialCapPermyriad;

		public int RoundTableMinimumRetainedPermyriad => ((cfg.Constant.CConstant)(_data)).RoundTableMinimumRetainedPermyriad;

		public int RoundTableAdvantageWeightPermyriad => ((cfg.Constant.CConstant)(_data)).RoundTableAdvantageWeightPermyriad;

		public int RoundTableCounterGrowthThreshold => ((cfg.Constant.CConstant)(_data)).RoundTableCounterGrowthThreshold;

		public int RoundTableSuppressionSoftnessPermyriad => ((cfg.Constant.CConstant)(_data)).RoundTableSuppressionSoftnessPermyriad;

		public int RoundTableSpecialDebtStrengthPermyriad => ((cfg.Constant.CConstant)(_data)).RoundTableSpecialDebtStrengthPermyriad;

		public int AttrBoostGrowthRatio => ((cfg.Constant.CConstant)(_data)).AttrBoostGrowthRatio;

		public int DormitoryInteractionWeight => ((cfg.Constant.CConstant)(_data)).DormitoryInteractionWeight;

		public float PhoneScanRecognizeRatio => ((cfg.Constant.CConstant)(_data)).PhoneScanRecognizeRatio;

		public int PhoneScanPressTime => ((cfg.Constant.CConstant)(_data)).PhoneScanPressTime;

		public int UnlockChessCardUpgradeShopLevel => ((cfg.Constant.CConstant)(_data)).UnlockChessCardUpgradeShopLevel;

		public List<int> ChessCardUpgradeCostPT => ((cfg.Constant.CConstant)(_data)).ChessCardUpgradeCostPT;

		public int TeamAutoOpen => ((cfg.Constant.CConstant)(_data)).TeamAutoOpen;

		public int NewBieScriptID => ((cfg.Constant.CConstant)(_data)).NewBieScriptID;

		public int NewBieScriptLockLiveScheduleID => ((cfg.Constant.CConstant)(_data)).NewBieScriptLockLiveScheduleID;

		public int SkillTipsTime => ((cfg.Constant.CConstant)(_data)).SkillTipsTime;

		public int UIMinAspectRatioNum => ((cfg.Constant.CConstant)(_data)).UIMinAspectRatioNum;

		public int UIMinAspectRatioDen => ((cfg.Constant.CConstant)(_data)).UIMinAspectRatioDen;

		public int UIMaxAspectRatioNum => ((cfg.Constant.CConstant)(_data)).UIMaxAspectRatioNum;

		public int UIMaxAspectRatioDen => ((cfg.Constant.CConstant)(_data)).UIMaxAspectRatioDen;

		public int GalgameRelationMaxValue => ((cfg.Constant.CConstant)(_data)).GalgameRelationMaxValue;

		public int PhoneScanWaitGuideTime => ((cfg.Constant.CConstant)(_data)).PhoneScanWaitGuideTime;

		public int DefaultTextIDPressure => ((cfg.Constant.CConstant)(_data)).DefaultTextIDPressure;

		public int DefaultTextIDRelationship => ((cfg.Constant.CConstant)(_data)).DefaultTextIDRelationship;

		public int DefaultTextIDAddStatus => ((cfg.Constant.CConstant)(_data)).DefaultTextIDAddStatus;

		public int DefaultTextIDRemoveStatus => ((cfg.Constant.CConstant)(_data)).DefaultTextIDRemoveStatus;

		public int DefaultTextIDFans => ((cfg.Constant.CConstant)(_data)).DefaultTextIDFans;

		public int DefaultTextIDPT => ((cfg.Constant.CConstant)(_data)).DefaultTextIDPT;

		public string GalgameRelationchangeValue => ((cfg.Constant.CConstant)(_data)).GalgameRelationchangeValue;

		public int CanIncreaseUnlockCount => ((cfg.Constant.CConstant)(_data)).CanIncreaseUnlockCount;

		public int NewbieLogic1 => ((cfg.Constant.CConstant)(_data)).NewbieLogic1;

		public int NewbieLogic2 => ((cfg.Constant.CConstant)(_data)).NewbieLogic2;

		public int NewbieLogic3 => ((cfg.Constant.CConstant)(_data)).NewbieLogic3;

		public int UnbeatableAPClose => ((cfg.Constant.CConstant)(_data)).UnbeatableAPClose;

		public float JumpTextAccumulateScaleStep => ((cfg.Constant.CConstant)(_data)).JumpTextAccumulateScaleStep;

		public float JumpTextAccumulateScaleMax => ((cfg.Constant.CConstant)(_data)).JumpTextAccumulateScaleMax;

		public List<int> ScriptUnlockRedPoint => ((cfg.Constant.CConstant)(_data)).ScriptUnlockRedPoint;

		public TbConstant(ByteBuf _buf)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					throw new Bright.Serialization.SerializationException("table mode=one, but size != 1");
				default:
					base..ctor();
					num = ((((ByteBuf)(_buf)).ReadSize() == ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 2);
					break;
				case 1:
					_data = cfg.Constant.CConstant.DeserializeCConstant((ByteBuf)(_buf));
					return;
				}
			}
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.Constant.CConstant)(_data)).Resolve((Dictionary<string, object>)(_tables));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			((cfg.Constant.CConstant)(_data)).TranslateText((Func<string, string, string>)(translator));
		}
	}
}
