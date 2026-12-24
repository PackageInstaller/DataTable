namespace Cfg.Constant
{
	public sealed class CConstant : IMessage<CConstant>, IMessage, IEquatable<CConstant>, IDeepCloneable<CConstant>, IBufferMessage
	{
		private static readonly MessageParser<CConstant> _parser = new MessageParser<CConstant>(() => new CConstant());

		private UnknownFieldSet _unknownFields;

		public const int DELAYFINISHINSECONDSFieldNumber = 1;

		private int dELAYFINISHINSECONDS_;

		public const int ASSISTINITIALMAXSKILLENERGYFieldNumber = 2;

		private int aSSISTINITIALMAXSKILLENERGY_;

		public const int ASSISTINITIALCURRENTSKILLENERGYFieldNumber = 3;

		private int aSSISTINITIALCURRENTSKILLENERGY_;

		public const int ASSISTMAXSKILLENERGYFieldNumber = 4;

		private int aSSISTMAXSKILLENERGY_;

		public const int SC1FieldNumber = 5;

		private int sC1_;

		public const int SC2FieldNumber = 6;

		private int sC2_;

		public const int SC3FieldNumber = 7;

		private int sC3_;

		public const int SC4FieldNumber = 8;

		private int sC4_;

		public const int SC5FieldNumber = 9;

		private int sC5_;

		public const int SC6FieldNumber = 10;

		private int sC6_;

		public const int CHAP0SHOWUIFieldNumber = 11;

		private int cHAP0SHOWUI_;

		public const int CHAP0SHOWTIPSFieldNumber = 12;

		private int cHAP0SHOWTIPS_;

		public const int MAXMEMORYCARDCANSELECTFieldNumber = 13;

		private int mAXMEMORYCARDCANSELECT_;

		public const int MAXCHARACTERUNLOCKSFORBEGINNERSFieldNumber = 14;

		private int mAXCHARACTERUNLOCKSFORBEGINNERS_;

		public const int ASSISTCARDSTATUSIDFieldNumber = 15;

		private int aSSISTCARDSTATUSID_;

		public const int MEMORYCARDSTATUSIDFieldNumber = 16;

		private int mEMORYCARDSTATUSID_;

		public const int REJECTDELAYFieldNumber = 17;

		private int rEJECTDELAY_;

		public const int IAMFREERESUMINGWORKFieldNumber = 18;

		private int iAMFREERESUMINGWORK_;

		public const int CHAP0SelfTeamPresetIDFieldNumber = 19;

		private int cHAP0SelfTeamPresetID_;

		public const int CHAP0DungeonIDFieldNumber = 20;

		private int cHAP0DungeonID_;

		public const int CHAP0SpecialEndEffect1FieldNumber = 21;

		private string cHAP0SpecialEndEffect1_ = "";

		public const int CHAP0SpecialEndEffect2FieldNumber = 22;

		private string cHAP0SpecialEndEffect2_ = "";

		public const int CHAP0SpecialEndEffect3FieldNumber = 23;

		private string cHAP0SpecialEndEffect3_ = "";

		public const int CHAP0SpecialEndEffect4FieldNumber = 24;

		private string cHAP0SpecialEndEffect4_ = "";

		public const int CHAR0TeamTipsEffectFieldNumber = 25;

		private static readonly FieldCodec<bool> _repeated_cHAR0TeamTipsEffect_codec = FieldCodec.ForBool(((uint)202));

		private readonly RepeatedField<bool> cHAR0TeamTipsEffect_ = new RepeatedField<bool>();

		public const int CHAR0BoardTipsEffectFieldNumber = 26;

		private static readonly FieldCodec<bool> _repeated_cHAR0BoardTipsEffect_codec = FieldCodec.ForBool(((uint)(210)));

		private readonly RepeatedField<bool> cHAR0BoardTipsEffect_ = new RepeatedField<bool>();

		public const int CHAR0StartTipsEffectFieldNumber = 27;

		private bool cHAR0StartTipsEffect_;

		public const int CHAP0ForceStopRoundFieldNumber = 28;

		private int cHAP0ForceStopRound_;

		public const int DEFAULTSKIPTEXTIDFieldNumber = 29;

		private int dEFAULTSKIPTEXTID_;

		public const int CultivationSettlementDelayFieldNumber = 30;

		private int cultivationSettlementDelay_;

		public const int ROUNDAGAINSTSCRFieldNumber = 31;

		private static readonly FieldCodec<int> _repeated_rOUNDAGAINSTSCR_codec = FieldCodec.ForInt32(((uint)250));

		private readonly RepeatedField<int> rOUNDAGAINSTSCR_ = new RepeatedField<int>();

		public const int QTERoleStartFieldNumber = 32;

		private float qTERoleStart_;

		public const int QTERoleLoopFieldNumber = 33;

		private float qTERoleLoop_;

		public const int QTERoleEndFieldNumber = 34;

		private float qTERoleEnd_;

		public const int ChangeRoleEndFieldNumber = 35;

		private int changeRoleEnd_;

		public const int RoleSkillUnlockFieldNumber = 36;

		private int roleSkillUnlock_;

		public const int NormalStoryBaseIDFieldNumber = 37;

		private int normalStoryBaseID_;

		public const int BubbleStoryBaseIDFieldNumber = 38;

		private int bubbleStoryBaseID_;

		public const int PhoneStoryBaseIDFieldNumber = 39;

		private int phoneStoryBaseID_;

		public const int AttrOverrideFieldNumber = 40;

		private int attrOverride_;

		public const int MEMORYCARDREPAIRUNITVALUEFieldNumber = 41;

		private int mEMORYCARDREPAIRUNITVALUE_;

		public const int ROOMSVRROOMLASTFieldNumber = 42;

		private int rOOMSVRROOMLAST_;

		public const int ROOMSVRDUGEONIDFieldNumber = 43;

		private int rOOMSVRDUGEONID_;

		public const int QTERoleSpeedFieldNumber = 44;

		private float qTERoleSpeed_;

		public const int QTERoleTimelineFieldNumber = 45;

		private int qTERoleTimeline_;

		public const int DefaultUnlockGloryMemorySlotCountFieldNumber = 46;

		private int defaultUnlockGloryMemorySlotCount_;

		public const int RoundTableProbabilityKFieldNumber = 47;

		private int roundTableProbabilityK_;

		public const int RoundTableSpecialCapPermyriadFieldNumber = 48;

		private int roundTableSpecialCapPermyriad_;

		public const int RoundTableMinimumRetainedPermyriadFieldNumber = 49;

		private int roundTableMinimumRetainedPermyriad_;

		public const int RoundTableAdvantageWeightPermyriadFieldNumber = 50;

		private int roundTableAdvantageWeightPermyriad_;

		public const int RoundTableCounterGrowthThresholdFieldNumber = 51;

		private int roundTableCounterGrowthThreshold_;

		public const int RoundTableSuppressionSoftnessPermyriadFieldNumber = 52;

		private int roundTableSuppressionSoftnessPermyriad_;

		public const int RoundTableSpecialDebtStrengthPermyriadFieldNumber = 53;

		private int roundTableSpecialDebtStrengthPermyriad_;

		public const int AttrBoostGrowthRatioFieldNumber = 54;

		private int attrBoostGrowthRatio_;

		public const int CommissionMemoryCardGuaranteePointFieldNumber = 55;

		private int commissionMemoryCardGuaranteePoint_;

		public const int DormitoryInteractionWeightFieldNumber = 56;

		private int dormitoryInteractionWeight_;

		public const int PhoneScanRecognizeRatioFieldNumber = 57;

		private float phoneScanRecognizeRatio_;

		public const int PhoneScanPressTimeFieldNumber = 58;

		private int phoneScanPressTime_;

		public const int UnlockChessCardUpgradeShopLevelFieldNumber = 59;

		private int unlockChessCardUpgradeShopLevel_;

		public const int ChessCardUpgradeCostPTFieldNumber = 60;

		private static readonly FieldCodec<int> _repeated_chessCardUpgradeCostPT_codec = FieldCodec.ForInt32(((uint)(482)));

		private readonly RepeatedField<int> chessCardUpgradeCostPT_ = new RepeatedField<int>();

		public const int TeamAutoOpenFieldNumber = 61;

		private int teamAutoOpen_;

		public const int NewBieScriptIDFieldNumber = 62;

		private int newBieScriptID_;

		public const int NewBieScriptLockLiveScheduleIDFieldNumber = 63;

		private int newBieScriptLockLiveScheduleID_;

		public const int NewBieScriptPosGenLiveIDCfgFieldNumber = 64;

		private int newBieScriptPosGenLiveIDCfg_;

		public const int SkillTipsTimeFieldNumber = 65;

		private int skillTipsTime_;

		public const int FinalBossRewardThresholdFieldNumber = 66;

		private int finalBossRewardThreshold_;

		public const int UIMinAspectRatioNumFieldNumber = 67;

		private int uIMinAspectRatioNum_;

		public const int UIMinAspectRatioDenFieldNumber = 68;

		private int uIMinAspectRatioDen_;

		public const int UIMaxAspectRatioNumFieldNumber = 69;

		private int uIMaxAspectRatioNum_;

		public const int UIMaxAspectRatioDenFieldNumber = 70;

		private int uIMaxAspectRatioDen_;

		public const int VtuberChallengeLivePerformUrlFieldNumber = 71;

		private string vtuberChallengeLivePerformUrl_ = "";

		public const int VtuberChallengeQuestUrlFieldNumber = 72;

		private string vtuberChallengeQuestUrl_ = "";

		public const int GalgameRelationMaxValueFieldNumber = 73;

		private int galgameRelationMaxValue_;

		public const int NewBieMemoryCardScriptIDFieldNumber = 74;

		private int newBieMemoryCardScriptID_;

		public const int PhoneScanWaitGuideTimeFieldNumber = 75;

		private int phoneScanWaitGuideTime_;

		public const int DefaultTextIDPressureFieldNumber = 76;

		private int defaultTextIDPressure_;

		public const int DefaultTextIDRelationshipFieldNumber = 77;

		private int defaultTextIDRelationship_;

		public const int DefaultTextIDAddStatusFieldNumber = 78;

		private int defaultTextIDAddStatus_;

		public const int DefaultTextIDRemoveStatusFieldNumber = 79;

		private int defaultTextIDRemoveStatus_;

		public const int DefaultTextIDFansFieldNumber = 80;

		private int defaultTextIDFans_;

		public const int DefaultTextIDPTFieldNumber = 81;

		private int defaultTextIDPT_;

		public const int GalgameRelationchangeValueFieldNumber = 82;

		private string galgameRelationchangeValue_ = "";

		public const int CanIncreaseUnlockCountFieldNumber = 83;

		private int canIncreaseUnlockCount_;

		public const int NewbieLogic1FieldNumber = 84;

		private int newbieLogic1_;

		public const int NewbieLogic2FieldNumber = 85;

		private int newbieLogic2_;

		public const int NewbieLogic3FieldNumber = 86;

		private int newbieLogic3_;

		public const int UnbeatableAPCloseFieldNumber = 87;

		private int unbeatableAPClose_;

		public const int JumpTextAccumulateScaleStepFieldNumber = 88;

		private float jumpTextAccumulateScaleStep_;

		public const int JumpTextAccumulateScaleMaxFieldNumber = 89;

		private float jumpTextAccumulateScaleMax_;

		public const int ScriptUnlockRedPointFieldNumber = 90;

		private static readonly FieldCodec<int> _repeated_scriptUnlockRedPoint_codec = FieldCodec.ForInt32(((uint)ExprUtility.Add((406331461), (-406330739))));

		private readonly RepeatedField<int> scriptUnlockRedPoint_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<CConstant> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgConstantReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1691519837), (0))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Constant.CConstant.Descriptor;

		[DebuggerNonUserCode]
		public int DELAYFINISHINSECONDS
		{
			get
			{
				return dELAYFINISHINSECONDS_;
			}
			set
			{
				dELAYFINISHINSECONDS_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ASSISTINITIALMAXSKILLENERGY
		{
			get
			{
				return aSSISTINITIALMAXSKILLENERGY_;
			}
			set
			{
				aSSISTINITIALMAXSKILLENERGY_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ASSISTINITIALCURRENTSKILLENERGY
		{
			get
			{
				return aSSISTINITIALCURRENTSKILLENERGY_;
			}
			set
			{
				aSSISTINITIALCURRENTSKILLENERGY_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ASSISTMAXSKILLENERGY
		{
			get
			{
				return aSSISTMAXSKILLENERGY_;
			}
			set
			{
				aSSISTMAXSKILLENERGY_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SC1
		{
			get
			{
				return sC1_;
			}
			set
			{
				sC1_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SC2
		{
			get
			{
				return sC2_;
			}
			set
			{
				sC2_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SC3
		{
			get
			{
				return sC3_;
			}
			set
			{
				sC3_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SC4
		{
			get
			{
				return sC4_;
			}
			set
			{
				sC4_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SC5
		{
			get
			{
				return sC5_;
			}
			set
			{
				sC5_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SC6
		{
			get
			{
				return sC6_;
			}
			set
			{
				sC6_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CHAP0SHOWUI
		{
			get
			{
				return cHAP0SHOWUI_;
			}
			set
			{
				cHAP0SHOWUI_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CHAP0SHOWTIPS
		{
			get
			{
				return cHAP0SHOWTIPS_;
			}
			set
			{
				cHAP0SHOWTIPS_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MAXMEMORYCARDCANSELECT
		{
			get
			{
				return mAXMEMORYCARDCANSELECT_;
			}
			set
			{
				mAXMEMORYCARDCANSELECT_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MAXCHARACTERUNLOCKSFORBEGINNERS
		{
			get
			{
				return mAXCHARACTERUNLOCKSFORBEGINNERS_;
			}
			set
			{
				mAXCHARACTERUNLOCKSFORBEGINNERS_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ASSISTCARDSTATUSID
		{
			get
			{
				return aSSISTCARDSTATUSID_;
			}
			set
			{
				aSSISTCARDSTATUSID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MEMORYCARDSTATUSID
		{
			get
			{
				return mEMORYCARDSTATUSID_;
			}
			set
			{
				mEMORYCARDSTATUSID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int REJECTDELAY
		{
			get
			{
				return rEJECTDELAY_;
			}
			set
			{
				rEJECTDELAY_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int IAMFREERESUMINGWORK
		{
			get
			{
				return iAMFREERESUMINGWORK_;
			}
			set
			{
				iAMFREERESUMINGWORK_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CHAP0SelfTeamPresetID
		{
			get
			{
				return cHAP0SelfTeamPresetID_;
			}
			set
			{
				cHAP0SelfTeamPresetID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CHAP0DungeonID
		{
			get
			{
				return cHAP0DungeonID_;
			}
			set
			{
				cHAP0DungeonID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string CHAP0SpecialEndEffect1
		{
			get
			{
				return cHAP0SpecialEndEffect1_;
			}
			set
			{
				cHAP0SpecialEndEffect1_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string CHAP0SpecialEndEffect2
		{
			get
			{
				return cHAP0SpecialEndEffect2_;
			}
			set
			{
				cHAP0SpecialEndEffect2_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string CHAP0SpecialEndEffect3
		{
			get
			{
				return cHAP0SpecialEndEffect3_;
			}
			set
			{
				cHAP0SpecialEndEffect3_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string CHAP0SpecialEndEffect4
		{
			get
			{
				return cHAP0SpecialEndEffect4_;
			}
			set
			{
				cHAP0SpecialEndEffect4_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<bool> CHAR0TeamTipsEffect => cHAR0TeamTipsEffect_;

		[DebuggerNonUserCode]
		public RepeatedField<bool> CHAR0BoardTipsEffect => cHAR0BoardTipsEffect_;

		[DebuggerNonUserCode]
		public bool CHAR0StartTipsEffect
		{
			get
			{
				return cHAR0StartTipsEffect_;
			}
			set
			{
				cHAR0StartTipsEffect_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CHAP0ForceStopRound
		{
			get
			{
				return cHAP0ForceStopRound_;
			}
			set
			{
				cHAP0ForceStopRound_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DEFAULTSKIPTEXTID
		{
			get
			{
				return dEFAULTSKIPTEXTID_;
			}
			set
			{
				dEFAULTSKIPTEXTID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CultivationSettlementDelay
		{
			get
			{
				return cultivationSettlementDelay_;
			}
			set
			{
				cultivationSettlementDelay_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> ROUNDAGAINSTSCR => rOUNDAGAINSTSCR_;

		[DebuggerNonUserCode]
		public float QTERoleStart
		{
			get
			{
				return qTERoleStart_;
			}
			set
			{
				qTERoleStart_ = value;
			}
		}

		[DebuggerNonUserCode]
		public float QTERoleLoop
		{
			get
			{
				return qTERoleLoop_;
			}
			set
			{
				qTERoleLoop_ = value;
			}
		}

		[DebuggerNonUserCode]
		public float QTERoleEnd
		{
			get
			{
				return qTERoleEnd_;
			}
			set
			{
				qTERoleEnd_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ChangeRoleEnd
		{
			get
			{
				return changeRoleEnd_;
			}
			set
			{
				changeRoleEnd_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RoleSkillUnlock
		{
			get
			{
				return roleSkillUnlock_;
			}
			set
			{
				roleSkillUnlock_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int NormalStoryBaseID
		{
			get
			{
				return normalStoryBaseID_;
			}
			set
			{
				normalStoryBaseID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int BubbleStoryBaseID
		{
			get
			{
				return bubbleStoryBaseID_;
			}
			set
			{
				bubbleStoryBaseID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int PhoneStoryBaseID
		{
			get
			{
				return phoneStoryBaseID_;
			}
			set
			{
				phoneStoryBaseID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int AttrOverride
		{
			get
			{
				return attrOverride_;
			}
			set
			{
				attrOverride_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MEMORYCARDREPAIRUNITVALUE
		{
			get
			{
				return mEMORYCARDREPAIRUNITVALUE_;
			}
			set
			{
				mEMORYCARDREPAIRUNITVALUE_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ROOMSVRROOMLAST
		{
			get
			{
				return rOOMSVRROOMLAST_;
			}
			set
			{
				rOOMSVRROOMLAST_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ROOMSVRDUGEONID
		{
			get
			{
				return rOOMSVRDUGEONID_;
			}
			set
			{
				rOOMSVRDUGEONID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public float QTERoleSpeed
		{
			get
			{
				return qTERoleSpeed_;
			}
			set
			{
				qTERoleSpeed_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int QTERoleTimeline
		{
			get
			{
				return qTERoleTimeline_;
			}
			set
			{
				qTERoleTimeline_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DefaultUnlockGloryMemorySlotCount
		{
			get
			{
				return defaultUnlockGloryMemorySlotCount_;
			}
			set
			{
				defaultUnlockGloryMemorySlotCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RoundTableProbabilityK
		{
			get
			{
				return roundTableProbabilityK_;
			}
			set
			{
				roundTableProbabilityK_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RoundTableSpecialCapPermyriad
		{
			get
			{
				return roundTableSpecialCapPermyriad_;
			}
			set
			{
				roundTableSpecialCapPermyriad_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RoundTableMinimumRetainedPermyriad
		{
			get
			{
				return roundTableMinimumRetainedPermyriad_;
			}
			set
			{
				roundTableMinimumRetainedPermyriad_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RoundTableAdvantageWeightPermyriad
		{
			get
			{
				return roundTableAdvantageWeightPermyriad_;
			}
			set
			{
				roundTableAdvantageWeightPermyriad_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RoundTableCounterGrowthThreshold
		{
			get
			{
				return roundTableCounterGrowthThreshold_;
			}
			set
			{
				roundTableCounterGrowthThreshold_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RoundTableSuppressionSoftnessPermyriad
		{
			get
			{
				return roundTableSuppressionSoftnessPermyriad_;
			}
			set
			{
				roundTableSuppressionSoftnessPermyriad_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RoundTableSpecialDebtStrengthPermyriad
		{
			get
			{
				return roundTableSpecialDebtStrengthPermyriad_;
			}
			set
			{
				roundTableSpecialDebtStrengthPermyriad_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int AttrBoostGrowthRatio
		{
			get
			{
				return attrBoostGrowthRatio_;
			}
			set
			{
				attrBoostGrowthRatio_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CommissionMemoryCardGuaranteePoint
		{
			get
			{
				return commissionMemoryCardGuaranteePoint_;
			}
			set
			{
				commissionMemoryCardGuaranteePoint_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DormitoryInteractionWeight
		{
			get
			{
				return dormitoryInteractionWeight_;
			}
			set
			{
				dormitoryInteractionWeight_ = value;
			}
		}

		[DebuggerNonUserCode]
		public float PhoneScanRecognizeRatio
		{
			get
			{
				return phoneScanRecognizeRatio_;
			}
			set
			{
				phoneScanRecognizeRatio_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int PhoneScanPressTime
		{
			get
			{
				return phoneScanPressTime_;
			}
			set
			{
				phoneScanPressTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int UnlockChessCardUpgradeShopLevel
		{
			get
			{
				return unlockChessCardUpgradeShopLevel_;
			}
			set
			{
				unlockChessCardUpgradeShopLevel_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> ChessCardUpgradeCostPT => chessCardUpgradeCostPT_;

		[DebuggerNonUserCode]
		public int TeamAutoOpen
		{
			get
			{
				return teamAutoOpen_;
			}
			set
			{
				teamAutoOpen_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int NewBieScriptID
		{
			get
			{
				return newBieScriptID_;
			}
			set
			{
				newBieScriptID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int NewBieScriptLockLiveScheduleID
		{
			get
			{
				return newBieScriptLockLiveScheduleID_;
			}
			set
			{
				newBieScriptLockLiveScheduleID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int NewBieScriptPosGenLiveIDCfg
		{
			get
			{
				return newBieScriptPosGenLiveIDCfg_;
			}
			set
			{
				newBieScriptPosGenLiveIDCfg_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SkillTipsTime
		{
			get
			{
				return skillTipsTime_;
			}
			set
			{
				skillTipsTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int FinalBossRewardThreshold
		{
			get
			{
				return finalBossRewardThreshold_;
			}
			set
			{
				finalBossRewardThreshold_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int UIMinAspectRatioNum
		{
			get
			{
				return uIMinAspectRatioNum_;
			}
			set
			{
				uIMinAspectRatioNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int UIMinAspectRatioDen
		{
			get
			{
				return uIMinAspectRatioDen_;
			}
			set
			{
				uIMinAspectRatioDen_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int UIMaxAspectRatioNum
		{
			get
			{
				return uIMaxAspectRatioNum_;
			}
			set
			{
				uIMaxAspectRatioNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int UIMaxAspectRatioDen
		{
			get
			{
				return uIMaxAspectRatioDen_;
			}
			set
			{
				uIMaxAspectRatioDen_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string VtuberChallengeLivePerformUrl
		{
			get
			{
				return vtuberChallengeLivePerformUrl_;
			}
			set
			{
				vtuberChallengeLivePerformUrl_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string VtuberChallengeQuestUrl
		{
			get
			{
				return vtuberChallengeQuestUrl_;
			}
			set
			{
				vtuberChallengeQuestUrl_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int GalgameRelationMaxValue
		{
			get
			{
				return galgameRelationMaxValue_;
			}
			set
			{
				galgameRelationMaxValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int NewBieMemoryCardScriptID
		{
			get
			{
				return newBieMemoryCardScriptID_;
			}
			set
			{
				newBieMemoryCardScriptID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int PhoneScanWaitGuideTime
		{
			get
			{
				return phoneScanWaitGuideTime_;
			}
			set
			{
				phoneScanWaitGuideTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DefaultTextIDPressure
		{
			get
			{
				return defaultTextIDPressure_;
			}
			set
			{
				defaultTextIDPressure_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DefaultTextIDRelationship
		{
			get
			{
				return defaultTextIDRelationship_;
			}
			set
			{
				defaultTextIDRelationship_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DefaultTextIDAddStatus
		{
			get
			{
				return defaultTextIDAddStatus_;
			}
			set
			{
				defaultTextIDAddStatus_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DefaultTextIDRemoveStatus
		{
			get
			{
				return defaultTextIDRemoveStatus_;
			}
			set
			{
				defaultTextIDRemoveStatus_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DefaultTextIDFans
		{
			get
			{
				return defaultTextIDFans_;
			}
			set
			{
				defaultTextIDFans_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DefaultTextIDPT
		{
			get
			{
				return defaultTextIDPT_;
			}
			set
			{
				defaultTextIDPT_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string GalgameRelationchangeValue
		{
			get
			{
				return galgameRelationchangeValue_;
			}
			set
			{
				galgameRelationchangeValue_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int CanIncreaseUnlockCount
		{
			get
			{
				return canIncreaseUnlockCount_;
			}
			set
			{
				canIncreaseUnlockCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int NewbieLogic1
		{
			get
			{
				return newbieLogic1_;
			}
			set
			{
				newbieLogic1_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int NewbieLogic2
		{
			get
			{
				return newbieLogic2_;
			}
			set
			{
				newbieLogic2_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int NewbieLogic3
		{
			get
			{
				return newbieLogic3_;
			}
			set
			{
				newbieLogic3_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int UnbeatableAPClose
		{
			get
			{
				return unbeatableAPClose_;
			}
			set
			{
				unbeatableAPClose_ = value;
			}
		}

		[DebuggerNonUserCode]
		public float JumpTextAccumulateScaleStep
		{
			get
			{
				return jumpTextAccumulateScaleStep_;
			}
			set
			{
				jumpTextAccumulateScaleStep_ = value;
			}
		}

		[DebuggerNonUserCode]
		public float JumpTextAccumulateScaleMax
		{
			get
			{
				return jumpTextAccumulateScaleMax_;
			}
			set
			{
				jumpTextAccumulateScaleMax_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> ScriptUnlockRedPoint => scriptUnlockRedPoint_;

		[DebuggerNonUserCode]
		public CConstant()
		{
		}

		[DebuggerNonUserCode]
		public CConstant(CConstant other)
			: this()
		{
			dELAYFINISHINSECONDS_ = other.dELAYFINISHINSECONDS_;
			aSSISTINITIALMAXSKILLENERGY_ = other.aSSISTINITIALMAXSKILLENERGY_;
			aSSISTINITIALCURRENTSKILLENERGY_ = other.aSSISTINITIALCURRENTSKILLENERGY_;
			aSSISTMAXSKILLENERGY_ = other.aSSISTMAXSKILLENERGY_;
			sC1_ = other.sC1_;
			sC2_ = other.sC2_;
			sC3_ = other.sC3_;
			sC4_ = other.sC4_;
			sC5_ = other.sC5_;
			sC6_ = other.sC6_;
			cHAP0SHOWUI_ = other.cHAP0SHOWUI_;
			cHAP0SHOWTIPS_ = other.cHAP0SHOWTIPS_;
			mAXMEMORYCARDCANSELECT_ = other.mAXMEMORYCARDCANSELECT_;
			mAXCHARACTERUNLOCKSFORBEGINNERS_ = other.mAXCHARACTERUNLOCKSFORBEGINNERS_;
			aSSISTCARDSTATUSID_ = other.aSSISTCARDSTATUSID_;
			mEMORYCARDSTATUSID_ = other.mEMORYCARDSTATUSID_;
			rEJECTDELAY_ = other.rEJECTDELAY_;
			iAMFREERESUMINGWORK_ = other.iAMFREERESUMINGWORK_;
			cHAP0SelfTeamPresetID_ = other.cHAP0SelfTeamPresetID_;
			cHAP0DungeonID_ = other.cHAP0DungeonID_;
			cHAP0SpecialEndEffect1_ = other.cHAP0SpecialEndEffect1_;
			cHAP0SpecialEndEffect2_ = other.cHAP0SpecialEndEffect2_;
			cHAP0SpecialEndEffect3_ = other.cHAP0SpecialEndEffect3_;
			cHAP0SpecialEndEffect4_ = other.cHAP0SpecialEndEffect4_;
			cHAR0TeamTipsEffect_ = ((RepeatedField<bool>)(other.cHAR0TeamTipsEffect_)).Clone();
			cHAR0BoardTipsEffect_ = ((RepeatedField<bool>)(other.cHAR0BoardTipsEffect_)).Clone();
			cHAR0StartTipsEffect_ = other.cHAR0StartTipsEffect_;
			cHAP0ForceStopRound_ = other.cHAP0ForceStopRound_;
			dEFAULTSKIPTEXTID_ = other.dEFAULTSKIPTEXTID_;
			cultivationSettlementDelay_ = other.cultivationSettlementDelay_;
			rOUNDAGAINSTSCR_ = ((RepeatedField<int>)(other.rOUNDAGAINSTSCR_)).Clone();
			qTERoleStart_ = other.qTERoleStart_;
			qTERoleLoop_ = other.qTERoleLoop_;
			qTERoleEnd_ = other.qTERoleEnd_;
			changeRoleEnd_ = other.changeRoleEnd_;
			roleSkillUnlock_ = other.roleSkillUnlock_;
			normalStoryBaseID_ = other.normalStoryBaseID_;
			bubbleStoryBaseID_ = other.bubbleStoryBaseID_;
			phoneStoryBaseID_ = other.phoneStoryBaseID_;
			attrOverride_ = other.attrOverride_;
			mEMORYCARDREPAIRUNITVALUE_ = other.mEMORYCARDREPAIRUNITVALUE_;
			rOOMSVRROOMLAST_ = other.rOOMSVRROOMLAST_;
			rOOMSVRDUGEONID_ = other.rOOMSVRDUGEONID_;
			qTERoleSpeed_ = other.qTERoleSpeed_;
			qTERoleTimeline_ = other.qTERoleTimeline_;
			defaultUnlockGloryMemorySlotCount_ = other.defaultUnlockGloryMemorySlotCount_;
			roundTableProbabilityK_ = other.roundTableProbabilityK_;
			roundTableSpecialCapPermyriad_ = other.roundTableSpecialCapPermyriad_;
			roundTableMinimumRetainedPermyriad_ = other.roundTableMinimumRetainedPermyriad_;
			roundTableAdvantageWeightPermyriad_ = other.roundTableAdvantageWeightPermyriad_;
			roundTableCounterGrowthThreshold_ = other.roundTableCounterGrowthThreshold_;
			roundTableSuppressionSoftnessPermyriad_ = other.roundTableSuppressionSoftnessPermyriad_;
			roundTableSpecialDebtStrengthPermyriad_ = other.roundTableSpecialDebtStrengthPermyriad_;
			attrBoostGrowthRatio_ = other.attrBoostGrowthRatio_;
			commissionMemoryCardGuaranteePoint_ = other.commissionMemoryCardGuaranteePoint_;
			dormitoryInteractionWeight_ = other.dormitoryInteractionWeight_;
			phoneScanRecognizeRatio_ = other.phoneScanRecognizeRatio_;
			phoneScanPressTime_ = other.phoneScanPressTime_;
			unlockChessCardUpgradeShopLevel_ = other.unlockChessCardUpgradeShopLevel_;
			chessCardUpgradeCostPT_ = ((RepeatedField<int>)(other.chessCardUpgradeCostPT_)).Clone();
			teamAutoOpen_ = other.teamAutoOpen_;
			newBieScriptID_ = other.newBieScriptID_;
			newBieScriptLockLiveScheduleID_ = other.newBieScriptLockLiveScheduleID_;
			newBieScriptPosGenLiveIDCfg_ = other.newBieScriptPosGenLiveIDCfg_;
			skillTipsTime_ = other.skillTipsTime_;
			finalBossRewardThreshold_ = other.finalBossRewardThreshold_;
			uIMinAspectRatioNum_ = other.uIMinAspectRatioNum_;
			uIMinAspectRatioDen_ = other.uIMinAspectRatioDen_;
			uIMaxAspectRatioNum_ = other.uIMaxAspectRatioNum_;
			uIMaxAspectRatioDen_ = other.uIMaxAspectRatioDen_;
			vtuberChallengeLivePerformUrl_ = other.vtuberChallengeLivePerformUrl_;
			vtuberChallengeQuestUrl_ = other.vtuberChallengeQuestUrl_;
			galgameRelationMaxValue_ = other.galgameRelationMaxValue_;
			newBieMemoryCardScriptID_ = other.newBieMemoryCardScriptID_;
			phoneScanWaitGuideTime_ = other.phoneScanWaitGuideTime_;
			defaultTextIDPressure_ = other.defaultTextIDPressure_;
			defaultTextIDRelationship_ = other.defaultTextIDRelationship_;
			defaultTextIDAddStatus_ = other.defaultTextIDAddStatus_;
			defaultTextIDRemoveStatus_ = other.defaultTextIDRemoveStatus_;
			defaultTextIDFans_ = other.defaultTextIDFans_;
			defaultTextIDPT_ = other.defaultTextIDPT_;
			galgameRelationchangeValue_ = other.galgameRelationchangeValue_;
			canIncreaseUnlockCount_ = other.canIncreaseUnlockCount_;
			newbieLogic1_ = other.newbieLogic1_;
			newbieLogic2_ = other.newbieLogic2_;
			newbieLogic3_ = other.newbieLogic3_;
			unbeatableAPClose_ = other.unbeatableAPClose_;
			jumpTextAccumulateScaleStep_ = other.jumpTextAccumulateScaleStep_;
			jumpTextAccumulateScaleMax_ = other.jumpTextAccumulateScaleMax_;
			scriptUnlockRedPoint_ = ((RepeatedField<int>)(other.scriptUnlockRedPoint_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CConstant Clone()
		{
			return new CConstant(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Constant.CConstant)(this)).Equals((Cfg.Constant.CConstant)(other as CConstant));
		}

		[DebuggerNonUserCode]
		public bool Equals(CConstant other)
		{
			int num = ((other == null) ? 139 : 160);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((((Cfg.Constant.CConstant)(this)).SC4 == ((Cfg.Constant.CConstant)(other)).SC4) ? 142 : 177);
					break;
				case 170:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 82:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 176:
					num = ((!((RepeatedField<int>)(scriptUnlockRedPoint_)).Equals((RepeatedField<int>)(other.scriptUnlockRedPoint_))) ? 120 : 69);
					break;
				case 166:
					num = ((((Cfg.Constant.CConstant)(this)).MAXCHARACTERUNLOCKSFORBEGINNERS == ((Cfg.Constant.CConstant)(other)).MAXCHARACTERUNLOCKSFORBEGINNERS) ? 41 : 62);
					break;
				case 183:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 31:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 112:
					num = ((((Cfg.Constant.CConstant)(this)).SC2 == ((Cfg.Constant.CConstant)(other)).SC2) ? 1 : 82);
					break;
				case 171:
					num = ((((Cfg.Constant.CConstant)(this)).IAMFREERESUMINGWORK == ((Cfg.Constant.CConstant)(other)).IAMFREERESUMINGWORK) ? 9 : 31);
					break;
				case 75:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 137:
					num = ((((Cfg.Constant.CConstant)(this)).SC1 != ((Cfg.Constant.CConstant)(other)).SC1) ? 2 : 112);
					break;
				case 38:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					num = ((((Cfg.Constant.CConstant)(this)).RoundTableSpecialCapPermyriad != ((Cfg.Constant.CConstant)(other)).RoundTableSpecialCapPermyriad) ? 105 : 70);
					break;
				case 145:
					num = ((((Cfg.Constant.CConstant)(this)).ROOMSVRROOMLAST == ((Cfg.Constant.CConstant)(other)).ROOMSVRROOMLAST) ? 141 : 60);
					break;
				case 49:
					num = ((!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(((Cfg.Constant.CConstant)(this)).QTERoleEnd, ((Cfg.Constant.CConstant)(other)).QTERoleEnd)) ? 44 : 94);
					break;
				case 47:
					return (byte)(0) != 0;
				case 77:
					num = ((((Cfg.Constant.CConstant)(this)).BubbleStoryBaseID == ((Cfg.Constant.CConstant)(other)).BubbleStoryBaseID) ? 174 : 162);
					break;
				case 54:
					num = (ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(((Cfg.Constant.CConstant)(this)).JumpTextAccumulateScaleStep, ((Cfg.Constant.CConstant)(other)).JumpTextAccumulateScaleStep) ? 158 : 0);
					break;
				case 181:
					num = ((((Cfg.Constant.CConstant)(this)).MEMORYCARDSTATUSID != ((Cfg.Constant.CConstant)(other)).MEMORYCARDSTATUSID) ? 121 : 55);
					break;
				case 126:
					num = ((((Cfg.Constant.CConstant)(this)).NewbieLogic3 != ((Cfg.Constant.CConstant)(other)).NewbieLogic3) ? 14 : 90);
					break;
				case 86:
					return (byte)(0) != 0;
				case 129:
					num = ((!(((Cfg.Constant.CConstant)(this)).CHAP0SpecialEndEffect3 != ((Cfg.Constant.CConstant)(other)).CHAP0SpecialEndEffect3)) ? 156 : 180);
					break;
				case 76:
					return (byte)(0) != 0;
				case 23:
					num = ((((Cfg.Constant.CConstant)(this)).ASSISTINITIALCURRENTSKILLENERGY != ((Cfg.Constant.CConstant)(other)).ASSISTINITIALCURRENTSKILLENERGY) ? 34 : 169);
					break;
				case 106:
					num = ((((Cfg.Constant.CConstant)(this)).MEMORYCARDREPAIRUNITVALUE != ((Cfg.Constant.CConstant)(other)).MEMORYCARDREPAIRUNITVALUE) ? 167 : 145);
					break;
				case 16:
					num = ((((Cfg.Constant.CConstant)(this)).NormalStoryBaseID != ((Cfg.Constant.CConstant)(other)).NormalStoryBaseID) ? 133 : 77);
					break;
				case 25:
					num = ((((Cfg.Constant.CConstant)(this)).UIMinAspectRatioDen != ((Cfg.Constant.CConstant)(other)).UIMinAspectRatioDen) ? 21 : 13);
					break;
				case 122:
					num = ((((Cfg.Constant.CConstant)(this)).DefaultTextIDRemoveStatus != ((Cfg.Constant.CConstant)(other)).DefaultTextIDRemoveStatus) ? 136 : 43);
					break;
				case 144:
					return (byte)(0) != 0;
				case 125:
					num = ((((Cfg.Constant.CConstant)(this)).DormitoryInteractionWeight != ((Cfg.Constant.CConstant)(other)).DormitoryInteractionWeight) ? 172 : 175);
					break;
				case 48:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 123:
					return (byte)(0) != 0;
				case 52:
					num = ((((Cfg.Constant.CConstant)(this)).CHAP0SHOWUI != ((Cfg.Constant.CConstant)(other)).CHAP0SHOWUI) ? 73 : 148);
					break;
				case 79:
					num = ((((Cfg.Constant.CConstant)(this)).GalgameRelationMaxValue != ((Cfg.Constant.CConstant)(other)).GalgameRelationMaxValue) ? 115 : 119);
					break;
				case 20:
					num = ((((Cfg.Constant.CConstant)(this)).RoundTableSuppressionSoftnessPermyriad != ((Cfg.Constant.CConstant)(other)).RoundTableSuppressionSoftnessPermyriad) ? 132 : 78);
					break;
				case 14:
					return (byte)(0) != 0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 83:
					return (byte)(0) != 0;
				case 143:
					num = ((((Cfg.Constant.CConstant)(this)).AttrBoostGrowthRatio != ((Cfg.Constant.CConstant)(other)).AttrBoostGrowthRatio) ? 58 : 168);
					break;
				case 44:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 24:
					num = (((RepeatedField<bool>)(cHAR0TeamTipsEffect_)).Equals((RepeatedField<bool>)(other.cHAR0TeamTipsEffect_)) ? 178 : 123);
					break;
				case 21:
					return (byte)(0) != 0;
				case 117:
					num = ((((Cfg.Constant.CConstant)(this)).DELAYFINISHINSECONDS != ((Cfg.Constant.CConstant)(other)).DELAYFINISHINSECONDS) ? 102 : 118);
					break;
				case 34:
					return (byte)(0) != 0;
				case 177:
					return (byte)(0) != 0;
				case 133:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 68:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 169:
					num = ((((Cfg.Constant.CConstant)(this)).ASSISTMAXSKILLENERGY != ((Cfg.Constant.CConstant)(other)).ASSISTMAXSKILLENERGY) ? 80 : 137);
					break;
				case 141:
					num = ((((Cfg.Constant.CConstant)(this)).ROOMSVRDUGEONID != ((Cfg.Constant.CConstant)(other)).ROOMSVRDUGEONID) ? 114 : 33);
					break;
				case 6:
					return (byte)(0) != 0;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 156:
					num = ((((Cfg.Constant.CConstant)(this)).CHAP0SpecialEndEffect4 != ((Cfg.Constant.CConstant)(other)).CHAP0SpecialEndEffect4) ? 147 : 24);
					break;
				case 111:
					num = ((((Cfg.Constant.CConstant)(this)).NewbieLogic1 == ((Cfg.Constant.CConstant)(other)).NewbieLogic1) ? 182 : 8);
					break;
				case 84:
					return (byte)(0) != 0;
				case 61:
					return (byte)(0) != 0;
				case 65:
					num = ((((Cfg.Constant.CConstant)(this)).CHAP0SpecialEndEffect2 != ((Cfg.Constant.CConstant)(other)).CHAP0SpecialEndEffect2) ? 110 : 129);
					break;
				case 118:
					num = ((((Cfg.Constant.CConstant)(this)).ASSISTINITIALMAXSKILLENERGY == ((Cfg.Constant.CConstant)(other)).ASSISTINITIALMAXSKILLENERGY) ? 23 : 154);
					break;
				case 157:
					return (byte)(0) != 0;
				case 56:
					return (byte)(0) != 0;
				case 87:
					return (byte)(0) != 0;
				case 60:
					return (byte)(0) != 0;
				case 57:
					num = ((((Cfg.Constant.CConstant)(this)).DefaultTextIDPT == ((Cfg.Constant.CConstant)(other)).DefaultTextIDPT) ? 101 : 10);
					break;
				case 2:
					return (byte)(0) != 0;
				case 80:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 64:
					num = ((((Cfg.Constant.CConstant)(this)).RoundTableCounterGrowthThreshold == ((Cfg.Constant.CConstant)(other)).RoundTableCounterGrowthThreshold) ? 20 : 59);
					break;
				case 62:
					return (byte)(0) != 0;
				case 89:
					return (byte)(0) != 0;
				case 15:
					return (byte)(0) != 0;
				case 130:
					num = ((((Cfg.Constant.CConstant)(this)).UIMaxAspectRatioDen == ((Cfg.Constant.CConstant)(other)).UIMaxAspectRatioDen) ? 42 : 5);
					break;
				case 136:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 29:
					num = ((((Cfg.Constant.CConstant)(this)).CHAP0SpecialEndEffect1 != ((Cfg.Constant.CConstant)(other)).CHAP0SpecialEndEffect1) ? 56 : 65);
					break;
				case 81:
					return (byte)(0) != 0;
				case 151:
					num = ((((Cfg.Constant.CConstant)(this)).AttrOverride != ((Cfg.Constant.CConstant)(other)).AttrOverride) ? 11 : 106);
					break;
				case 105:
					return (byte)(0) != 0;
				case 116:
					num = ((((Cfg.Constant.CConstant)(this)).DEFAULTSKIPTEXTID == ((Cfg.Constant.CConstant)(other)).DEFAULTSKIPTEXTID) ? 39 : 152);
					break;
				case 147:
					return (byte)(0) != 0;
				case 159:
					num = ((((Cfg.Constant.CConstant)(this)).DefaultUnlockGloryMemorySlotCount == ((Cfg.Constant.CConstant)(other)).DefaultUnlockGloryMemorySlotCount) ? 97 : 104);
					break;
				case 101:
					num = ((!(((Cfg.Constant.CConstant)(this)).GalgameRelationchangeValue != ((Cfg.Constant.CConstant)(other)).GalgameRelationchangeValue)) ? 88 : 96);
					break;
				case 70:
					num = ((((Cfg.Constant.CConstant)(this)).RoundTableMinimumRetainedPermyriad != ((Cfg.Constant.CConstant)(other)).RoundTableMinimumRetainedPermyriad) ? 165 : 46);
					break;
				case 91:
					return (byte)(0) != 0;
				case 55:
					num = ((((Cfg.Constant.CConstant)(this)).REJECTDELAY == ((Cfg.Constant.CConstant)(other)).REJECTDELAY) ? 171 : 68);
					break;
				case 37:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 74:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 19:
					return (byte)(0) != 0;
				case 93:
					num = ((((Cfg.Constant.CConstant)(this)).RoleSkillUnlock == ((Cfg.Constant.CConstant)(other)).RoleSkillUnlock) ? 16 : 30);
					break;
				case 28:
					num = (((RepeatedField<int>)(chessCardUpgradeCostPT_)).Equals((RepeatedField<int>)(other.chessCardUpgradeCostPT_)) ? 109 : 37);
					break;
				case 58:
					return (byte)(0) != 0;
				case 107:
					return (byte)(0) != 0;
				case 113:
					num = ((((Cfg.Constant.CConstant)(this)).QTERoleTimeline == ((Cfg.Constant.CConstant)(other)).QTERoleTimeline) ? 159 : 85);
					break;
				case 175:
					num = ((!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(((Cfg.Constant.CConstant)(this)).PhoneScanRecognizeRatio, ((Cfg.Constant.CConstant)(other)).PhoneScanRecognizeRatio)) ? 107 : 18);
					break;
				case 127:
					num = ((((Cfg.Constant.CConstant)(this)).MAXMEMORYCARDCANSELECT == ((Cfg.Constant.CConstant)(other)).MAXMEMORYCARDCANSELECT) ? 166 : 100);
					break;
				case 128:
					num = ((((Cfg.Constant.CConstant)(this)).CHAP0DungeonID != ((Cfg.Constant.CConstant)(other)).CHAP0DungeonID) ? 95 : 29);
					break;
				case 39:
					num = ((((Cfg.Constant.CConstant)(this)).CultivationSettlementDelay != ((Cfg.Constant.CConstant)(other)).CultivationSettlementDelay) ? 61 : 36);
					break;
				case 27:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 164:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 98:
					num = ((((Cfg.Constant.CConstant)(this)).NewBieScriptPosGenLiveIDCfg == ((Cfg.Constant.CConstant)(other)).NewBieScriptPosGenLiveIDCfg) ? 32 : 6);
					break;
				case 72:
					return (byte)(0) != 0;
				case 66:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 90:
					num = ((((Cfg.Constant.CConstant)(this)).UnbeatableAPClose != ((Cfg.Constant.CConstant)(other)).UnbeatableAPClose) ? 48 : 54);
					break;
				case 97:
					num = ((((Cfg.Constant.CConstant)(this)).RoundTableProbabilityK != ((Cfg.Constant.CConstant)(other)).RoundTableProbabilityK) ? 140 : 12);
					break;
				case 138:
					return (byte)(0) != 0;
				case 132:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 85:
					return (byte)(0) != 0;
				case 135:
					num = ((((Cfg.Constant.CConstant)(this)).DefaultTextIDPressure != ((Cfg.Constant.CConstant)(other)).DefaultTextIDPressure) ? 35 : 92);
					break;
				case 165:
					return (byte)(0) != 0;
				case 32:
					num = ((((Cfg.Constant.CConstant)(this)).SkillTipsTime == ((Cfg.Constant.CConstant)(other)).SkillTipsTime) ? 22 : 183);
					break;
				case 160:
					num = ((other == this) ? 108 : 117);
					break;
				case 7:
					num = ((((Cfg.Constant.CConstant)(this)).SC6 == ((Cfg.Constant.CConstant)(other)).SC6) ? 52 : 170);
					break;
				case 131:
					return (byte)(0) != 0;
				case 45:
					num = ((((Cfg.Constant.CConstant)(this)).NewBieScriptLockLiveScheduleID == ((Cfg.Constant.CConstant)(other)).NewBieScriptLockLiveScheduleID) ? 98 : 89);
					break;
				case 167:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 67:
					return (byte)(0) != 0;
				case 41:
					num = ((((Cfg.Constant.CConstant)(this)).ASSISTCARDSTATUSID != ((Cfg.Constant.CConstant)(other)).ASSISTCARDSTATUSID) ? 47 : 181);
					break;
				case 149:
					return (byte)(0) != 0;
				case 158:
					num = ((!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(((Cfg.Constant.CConstant)(this)).JumpTextAccumulateScaleMax, ((Cfg.Constant.CConstant)(other)).JumpTextAccumulateScaleMax)) ? 26 : 176);
					break;
				case 119:
					num = ((((Cfg.Constant.CConstant)(this)).NewBieMemoryCardScriptID == ((Cfg.Constant.CConstant)(other)).NewBieMemoryCardScriptID) ? 146 : 163);
					break;
				case 22:
					num = ((((Cfg.Constant.CConstant)(this)).FinalBossRewardThreshold == ((Cfg.Constant.CConstant)(other)).FinalBossRewardThreshold) ? 50 : 87);
					break;
				case 92:
					num = ((((Cfg.Constant.CConstant)(this)).DefaultTextIDRelationship == ((Cfg.Constant.CConstant)(other)).DefaultTextIDRelationship) ? 103 : 72);
					break;
				case 96:
					return (byte)(0) != 0;
				case 46:
					num = ((((Cfg.Constant.CConstant)(this)).RoundTableAdvantageWeightPermyriad == ((Cfg.Constant.CConstant)(other)).RoundTableAdvantageWeightPermyriad) ? 64 : 66);
					break;
				case 103:
					num = ((((Cfg.Constant.CConstant)(this)).DefaultTextIDAddStatus != ((Cfg.Constant.CConstant)(other)).DefaultTextIDAddStatus) ? 53 : 122);
					break;
				case 121:
					return (byte)(0) != 0;
				case 99:
					return (byte)(0) != 0;
				case 36:
					num = ((!((RepeatedField<int>)(rOUNDAGAINSTSCR_)).Equals((RepeatedField<int>)(other.rOUNDAGAINSTSCR_))) ? 40 : 161);
					break;
				case 152:
					return (byte)(0) != 0;
				case 59:
					return (byte)(0) != 0;
				case 124:
					num = ((((Cfg.Constant.CConstant)(this)).VtuberChallengeQuestUrl != ((Cfg.Constant.CConstant)(other)).VtuberChallengeQuestUrl) ? 84 : 79);
					break;
				case 50:
					num = ((((Cfg.Constant.CConstant)(this)).UIMinAspectRatioNum == ((Cfg.Constant.CConstant)(other)).UIMinAspectRatioNum) ? 25 : 173);
					break;
				case 102:
					return (byte)(0) != 0;
				case 173:
					return (byte)(0) != 0;
				case 35:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 161:
					num = (ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(((Cfg.Constant.CConstant)(this)).QTERoleStart, ((Cfg.Constant.CConstant)(other)).QTERoleStart) ? 17 : 75);
					break;
				case 94:
					num = ((((Cfg.Constant.CConstant)(this)).ChangeRoleEnd == ((Cfg.Constant.CConstant)(other)).ChangeRoleEnd) ? 93 : 157);
					break;
				case 108:
					return (byte)(1) != 0;
				case 104:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((Cfg.Constant.CConstant)(this)).SC3 != ((Cfg.Constant.CConstant)(other)).SC3) ? 27 : 4);
					break;
				case 172:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 168:
					num = ((((Cfg.Constant.CConstant)(this)).CommissionMemoryCardGuaranteePoint != ((Cfg.Constant.CConstant)(other)).CommissionMemoryCardGuaranteePoint) ? 81 : 125);
					break;
				case 18:
					num = ((((Cfg.Constant.CConstant)(this)).PhoneScanPressTime != ((Cfg.Constant.CConstant)(other)).PhoneScanPressTime) ? 144 : 179);
					break;
				case 174:
					num = ((((Cfg.Constant.CConstant)(this)).PhoneStoryBaseID != ((Cfg.Constant.CConstant)(other)).PhoneStoryBaseID) ? 15 : 151);
					break;
				case 78:
					num = ((((Cfg.Constant.CConstant)(this)).RoundTableSpecialDebtStrengthPermyriad == ((Cfg.Constant.CConstant)(other)).RoundTableSpecialDebtStrengthPermyriad) ? 143 : 149);
					break;
				case 51:
					return (byte)(0) != 0;
				case 178:
					num = (((RepeatedField<bool>)(cHAR0BoardTipsEffect_)).Equals((RepeatedField<bool>)(other.cHAR0BoardTipsEffect_)) ? 134 : 86);
					break;
				case 30:
					return (byte)(0) != 0;
				case 9:
					num = ((((Cfg.Constant.CConstant)(this)).CHAP0SelfTeamPresetID != ((Cfg.Constant.CConstant)(other)).CHAP0SelfTeamPresetID) ? 99 : 128);
					break;
				case 88:
					num = ((((Cfg.Constant.CConstant)(this)).CanIncreaseUnlockCount != ((Cfg.Constant.CConstant)(other)).CanIncreaseUnlockCount) ? 38 : 111);
					break;
				case 43:
					num = ((((Cfg.Constant.CConstant)(this)).DefaultTextIDFans == ((Cfg.Constant.CConstant)(other)).DefaultTextIDFans) ? 57 : 91);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 182:
					num = ((((Cfg.Constant.CConstant)(this)).NewbieLogic2 == ((Cfg.Constant.CConstant)(other)).NewbieLogic2) ? 126 : 63);
					break;
				case 71:
					num = ((((Cfg.Constant.CConstant)(this)).CHAP0ForceStopRound == ((Cfg.Constant.CConstant)(other)).CHAP0ForceStopRound) ? 116 : 164);
					break;
				case 155:
					return (byte)(0) != 0;
				case 110:
					return (byte)(0) != 0;
				case 40:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					num = ((((Cfg.Constant.CConstant)(this)).UIMaxAspectRatioNum != ((Cfg.Constant.CConstant)(other)).UIMaxAspectRatioNum) ? 138 : 130);
					break;
				case 100:
					return (byte)(0) != 0;
				case 109:
					num = ((((Cfg.Constant.CConstant)(this)).TeamAutoOpen != ((Cfg.Constant.CConstant)(other)).TeamAutoOpen) ? 153 : 150);
					break;
				case 17:
					num = (ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(((Cfg.Constant.CConstant)(this)).QTERoleLoop, ((Cfg.Constant.CConstant)(other)).QTERoleLoop) ? 49 : 76);
					break;
				case 134:
					num = ((((Cfg.Constant.CConstant)(this)).CHAR0StartTipsEffect != ((Cfg.Constant.CConstant)(other)).CHAR0StartTipsEffect) ? 67 : 71);
					break;
				case 114:
					return (byte)(0) != 0;
				case 53:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 115:
					return (byte)(0) != 0;
				case 148:
					num = ((((Cfg.Constant.CConstant)(this)).CHAP0SHOWTIPS == ((Cfg.Constant.CConstant)(other)).CHAP0SHOWTIPS) ? 127 : 74);
					break;
				case 26:
					return (byte)(0) != 0;
				case 140:
					return (byte)(0) != 0;
				case 150:
					num = ((((Cfg.Constant.CConstant)(this)).NewBieScriptID == ((Cfg.Constant.CConstant)(other)).NewBieScriptID) ? 45 : 3);
					break;
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 162:
					return (byte)(0) != 0;
				case 180:
					return (byte)(0) != 0;
				case 146:
					num = ((((Cfg.Constant.CConstant)(this)).PhoneScanWaitGuideTime == ((Cfg.Constant.CConstant)(other)).PhoneScanWaitGuideTime) ? 135 : 155);
					break;
				case 154:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 179:
					num = ((((Cfg.Constant.CConstant)(this)).UnlockChessCardUpgradeShopLevel == ((Cfg.Constant.CConstant)(other)).UnlockChessCardUpgradeShopLevel) ? 28 : 83);
					break;
				case 73:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 95:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 120:
					return (byte)(0) != 0;
				case 153:
					return (byte)(0) != 0;
				case 163:
					return (byte)(0) != 0;
				case 63:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 142:
					num = ((((Cfg.Constant.CConstant)(this)).SC5 == ((Cfg.Constant.CConstant)(other)).SC5) ? 7 : 131);
					break;
				case 42:
					num = ((!(((Cfg.Constant.CConstant)(this)).VtuberChallengeLivePerformUrl != ((Cfg.Constant.CConstant)(other)).VtuberChallengeLivePerformUrl)) ? 124 : 51);
					break;
				case 33:
					num = ((!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(((Cfg.Constant.CConstant)(this)).QTERoleSpeed, ((Cfg.Constant.CConstant)(other)).QTERoleSpeed)) ? 19 : 113);
					break;
				case 69:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 12;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 14:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 135:
					num2 ^= ((Cfg.Constant.CConstant)(this)).DefaultUnlockGloryMemorySlotCount.GetHashCode();
					goto IL_0562;
				case 54:
					num2 ^= ((Cfg.Constant.CConstant)(this)).UnbeatableAPClose.GetHashCode();
					goto IL_13b9;
				case 21:
					if (((Cfg.Constant.CConstant)(this)).ROOMSVRROOMLAST != 0)
					{
						num = 154;
						continue;
					}
					goto IL_0c59;
				case 169:
					num2 ^= ((Cfg.Constant.CConstant)(this)).CHAP0SelfTeamPresetID.GetHashCode();
					goto IL_0e44;
				case 144:
					if (((Cfg.Constant.CConstant)(this)).SC1 != 0)
					{
						num = 136;
						continue;
					}
					goto IL_1957;
				case 119:
					if (((Cfg.Constant.CConstant)(this)).QTERoleEnd != 1913848805)
					{
						num = 106;
						continue;
					}
					goto IL_1519;
				case 27:
					num2 ^= ((Cfg.Constant.CConstant)(this)).NewBieScriptPosGenLiveIDCfg.GetHashCode();
					goto IL_0bbe;
				case 60:
					num2 = ExprUtility.Xor((num2), (((Cfg.Constant.CConstant)(this)).SC3.GetHashCode()));
					goto IL_1710;
				case 163:
					if (((Cfg.Constant.CConstant)(this)).CHAP0ForceStopRound != 0)
					{
						num = 133;
						continue;
					}
					goto IL_0e79;
				case 121:
					if (((Cfg.Constant.CConstant)(this)).RoundTableSuppressionSoftnessPermyriad != 0)
					{
						num = 112;
						continue;
					}
					goto IL_051d;
				case 2:
					if (((Cfg.Constant.CConstant)(this)).CHAP0SHOWUI != 0)
					{
						num = 125;
						continue;
					}
					goto IL_09fb;
				case 38:
					num2 ^= ((Cfg.Constant.CConstant)(this)).NewbieLogic2.GetHashCode();
					goto IL_13fc;
				case 13:
					if (((Cfg.Constant.CConstant)(this)).FinalBossRewardThreshold != 0)
					{
						num = 52;
						continue;
					}
					goto IL_0a97;
				case 164:
					num2 ^= ((Cfg.Constant.CConstant)(this)).GalgameRelationchangeValue.GetHashCode();
					goto IL_0627;
				case 92:
					if (((Cfg.Constant.CConstant)(this)).CHAP0SpecialEndEffect3.Length != 0)
					{
						num = 152;
						continue;
					}
					goto IL_183b;
				case 82:
					num2 = ExprUtility.Xor((num2), (((Cfg.Constant.CConstant)(this)).AttrOverride.GetHashCode()));
					goto IL_13ae;
				case 11:
					num2 = ExprUtility.Xor((num2), (((Cfg.Constant.CConstant)(this)).SkillTipsTime.GetHashCode()));
					goto IL_12a3;
				case 127:
					if (((Cfg.Constant.CConstant)(this)).CHAP0SpecialEndEffect2.Length != 0)
					{
						num = 167;
						continue;
					}
					goto IL_115d;
				case 96:
					num2 ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(((Cfg.Constant.CConstant)(this)).QTERoleStart);
					goto IL_0386;
				case 108:
					num2 = ExprUtility.Xor((num2), (((Cfg.Constant.CConstant)(this)).CultivationSettlementDelay.GetHashCode()));
					goto IL_07b0;
				case 47:
					if (((Cfg.Constant.CConstant)(this)).PhoneStoryBaseID != 0)
					{
						num = 62;
						continue;
					}
					goto IL_1b97;
				case 9:
					num2 = ExprUtility.Xor((num2), (((Cfg.Constant.CConstant)(this)).ROOMSVRDUGEONID.GetHashCode()));
					goto IL_155f;
				case 168:
					if (((Cfg.Constant.CConstant)(this)).SC4 != 0)
					{
						num = 51;
						continue;
					}
					goto IL_1a3d;
				case 66:
					if (((Cfg.Constant.CConstant)(this)).NewbieLogic1 != 0)
					{
						num = 122;
						continue;
					}
					goto IL_086b;
				case 154:
					num2 = ExprUtility.Xor((num2), (((Cfg.Constant.CConstant)(this)).ROOMSVRROOMLAST.GetHashCode()));
					goto IL_0c59;
				case 89:
					if (((Cfg.Constant.CConstant)(this)).UnbeatableAPClose != 0)
					{
						num = 54;
						continue;
					}
					goto IL_13b9;
				case 162:
					if (((Cfg.Constant.CConstant)(this)).UnlockChessCardUpgradeShopLevel != 0)
					{
						num = 170;
						continue;
					}
					goto IL_1705;
				case 98:
					if (((Cfg.Constant.CConstant)(this)).UIMaxAspectRatioNum != 0)
					{
						num = 59;
						continue;
					}
					goto IL_1ad3;
				case 120:
					if (((Cfg.Constant.CConstant)(this)).RoundTableAdvantageWeightPermyriad != 0)
					{
						num = 126;
						continue;
					}
					goto IL_0bf4;
				case 115:
					num2 ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(((Cfg.Constant.CConstant)(this)).QTERoleSpeed);
					goto IL_0df5;
				case 71:
					num2 ^= ((Cfg.Constant.CConstant)(this)).DefaultTextIDPT.GetHashCode();
					goto IL_02c1;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Constant.CConstant)(this)).CHAP0SpecialEndEffect1.GetHashCode()));
					goto IL_0f95;
				case 73:
					num2 ^= ((Cfg.Constant.CConstant)(this)).CommissionMemoryCardGuaranteePoint.GetHashCode();
					goto IL_03dc;
				case 10:
					num2 ^= ((Cfg.Constant.CConstant)(this)).DormitoryInteractionWeight.GetHashCode();
					goto IL_03b6;
				case 85:
					num2 ^= ((Cfg.Constant.CConstant)(this)).RoundTableSpecialDebtStrengthPermyriad.GetHashCode();
					goto IL_0d6b;
				case 87:
					if (((Cfg.Constant.CConstant)(this)).VtuberChallengeLivePerformUrl.Length != 0)
					{
						num = 153;
						continue;
					}
					goto IL_0aa2;
				case 76:
					num2 ^= ((Cfg.Constant.CConstant)(this)).ASSISTMAXSKILLENERGY.GetHashCode();
					goto IL_1101;
				case 15:
					num2 = ExprUtility.Xor((num2), (((Cfg.Constant.CConstant)(this)).PhoneScanWaitGuideTime.GetHashCode()));
					goto IL_07d6;
				case 37:
					if (((Cfg.Constant.CConstant)(this)).DEFAULTSKIPTEXTID != 0)
					{
						num = 23;
						continue;
					}
					goto IL_078f;
				case 45:
					num2 ^= ((Cfg.Constant.CConstant)(this)).CHAP0SpecialEndEffect4.GetHashCode();
					goto IL_0e0b;
				case 139:
					num2 = ExprUtility.Xor((num2), (((Cfg.Constant.CConstant)(this)).SC6.GetHashCode()));
					goto IL_065c;
				case 145:
					num2 = ExprUtility.Xor((num2), (((Cfg.Constant.CConstant)(this)).NewBieScriptLockLiveScheduleID.GetHashCode()));
					goto IL_0753;
				case 91:
					num2 ^= ((Cfg.Constant.CConstant)(this)).DefaultTextIDPressure.GetHashCode();
					goto IL_0e99;
				case 148:
					if (((Cfg.Constant.CConstant)(this)).VtuberChallengeQuestUrl.Length != 0)
					{
						num = 90;
						continue;
					}
					goto IL_06c0;
				case 36:
					if (((Cfg.Constant.CConstant)(this)).SC2 != 0)
					{
						num = 166;
						continue;
					}
					goto IL_094c;
				case 28:
					if (((Cfg.Constant.CConstant)(this)).CHAP0SpecialEndEffect4.Length != 0)
					{
						num = 45;
						continue;
					}
					goto IL_0e0b;
				case 77:
					if (((Cfg.Constant.CConstant)(this)).UIMinAspectRatioNum != 0)
					{
						num = 138;
						continue;
					}
					goto IL_0a56;
				case 0:
					num2 ^= ((Cfg.Constant.CConstant)(this)).RoleSkillUnlock.GetHashCode();
					goto IL_0bb3;
				case 151:
					if (((Cfg.Constant.CConstant)(this)).NewbieLogic2 != 0)
					{
						num = 38;
						continue;
					}
					goto IL_13fc;
				case 157:
					if (((Cfg.Constant.CConstant)(this)).DefaultUnlockGloryMemorySlotCount != 0)
					{
						num = 135;
						continue;
					}
					goto IL_0562;
				case 65:
					if (((Cfg.Constant.CConstant)(this)).MEMORYCARDREPAIRUNITVALUE != 0)
					{
						num = 32;
						continue;
					}
					goto IL_04c2;
				case 136:
					num2 ^= ((Cfg.Constant.CConstant)(this)).SC1.GetHashCode();
					goto IL_1957;
				case 33:
					if (((Cfg.Constant.CConstant)(this)).NewBieMemoryCardScriptID != 0)
					{
						num = 42;
						continue;
					}
					goto IL_0c23;
				case 134:
					if (((Cfg.Constant.CConstant)(this)).RoleSkillUnlock != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0bb3;
				case 150:
					if (((Cfg.Constant.CConstant)(this)).ROOMSVRDUGEONID != 0)
					{
						num = 9;
						continue;
					}
					goto IL_155f;
				case 61:
					num2 ^= ((Cfg.Constant.CConstant)(this)).UIMaxAspectRatioDen.GetHashCode();
					goto IL_10a4;
				case 34:
					num2 ^= ((Cfg.Constant.CConstant)(this)).IAMFREERESUMINGWORK.GetHashCode();
					goto IL_1b6c;
				case 48:
					num2 ^= ((Cfg.Constant.CConstant)(this)).DefaultTextIDRemoveStatus.GetHashCode();
					goto IL_0b10;
				case 132:
					num2 ^= ((Cfg.Constant.CConstant)(this)).RoundTableCounterGrowthThreshold.GetHashCode();
					goto IL_11c9;
				case 63:
					if (((Cfg.Constant.CConstant)(this)).REJECTDELAY != 0)
					{
						num = 142;
						continue;
					}
					goto IL_141d;
				case 153:
					num2 ^= ((Cfg.Constant.CConstant)(this)).VtuberChallengeLivePerformUrl.GetHashCode();
					goto IL_0aa2;
				case 64:
					num2 = ExprUtility.Xor((num2), (((Cfg.Constant.CConstant)(this)).NewBieScriptID.GetHashCode()));
					goto IL_1bbc;
				case 50:
					if (((Cfg.Constant.CConstant)(this)).CHAP0SHOWTIPS != 0)
					{
						num = 105;
						continue;
					}
					goto IL_14ba;
				case 81:
					num2 = ExprUtility.Xor((num2), (((Cfg.Constant.CConstant)(this)).MAXCHARACTERUNLOCKSFORBEGINNERS.GetHashCode()));
					goto IL_083c;
				case 106:
					num2 = ExprUtility.Xor((num2), (ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(((Cfg.Constant.CConstant)(this)).QTERoleEnd)));
					goto IL_1519;
				case 167:
					num2 ^= ((Cfg.Constant.CConstant)(this)).CHAP0SpecialEndEffect2.GetHashCode();
					goto IL_115d;
				case 16:
					num2 ^= ((Cfg.Constant.CConstant)(this)).ASSISTCARDSTATUSID.GetHashCode();
					goto IL_1641;
				case 55:
					if (((Cfg.Constant.CConstant)(this)).ASSISTMAXSKILLENERGY != 0)
					{
						num = 76;
						continue;
					}
					goto IL_1101;
				case 24:
					if (((Cfg.Constant.CConstant)(this)).CHAP0SpecialEndEffect1.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0f95;
				case 84:
					if (((Cfg.Constant.CConstant)(this)).RoundTableCounterGrowthThreshold != 0)
					{
						num = 132;
						continue;
					}
					goto IL_11c9;
				case 5:
					if (((Cfg.Constant.CConstant)(this)).CanIncreaseUnlockCount != 0)
					{
						num = 97;
						continue;
					}
					goto IL_0896;
				case 138:
					num2 ^= ((Cfg.Constant.CConstant)(this)).UIMinAspectRatioNum.GetHashCode();
					goto IL_0a56;
				case 160:
					num2 ^= ((Cfg.Constant.CConstant)(this)).DefaultTextIDFans.GetHashCode();
					goto IL_1885;
				case 125:
					num2 = ExprUtility.Xor((num2), (((Cfg.Constant.CConstant)(this)).CHAP0SHOWUI.GetHashCode()));
					goto IL_09fb;
				case 70:
					if (((Cfg.Constant.CConstant)(this)).GalgameRelationMaxValue != 0)
					{
						num = 31;
						continue;
					}
					goto IL_1a48;
				case 152:
					num2 ^= ((Cfg.Constant.CConstant)(this)).CHAP0SpecialEndEffect3.GetHashCode();
					goto IL_183b;
				case 112:
					num2 ^= ((Cfg.Constant.CConstant)(this)).RoundTableSuppressionSoftnessPermyriad.GetHashCode();
					goto IL_051d;
				case 83:
					num2 ^= chessCardUpgradeCostPT_.GetHashCode();
					if (((Cfg.Constant.CConstant)(this)).TeamAutoOpen != 0)
					{
						num = 99;
						continue;
					}
					goto IL_13da;
				case 58:
					if (((Cfg.Constant.CConstant)(this)).SkillTipsTime != 0)
					{
						num = 11;
						continue;
					}
					goto IL_12a3;
				case 117:
					if (((Cfg.Constant.CConstant)(this)).NewBieScriptLockLiveScheduleID != 0)
					{
						num = 145;
						continue;
					}
					goto IL_0753;
				case 129:
					if (((Cfg.Constant.CConstant)(this)).PhoneScanWaitGuideTime != 0)
					{
						num = 15;
						continue;
					}
					goto IL_07d6;
				case 74:
					if (((Cfg.Constant.CConstant)(this)).ASSISTCARDSTATUSID != 0)
					{
						num = 16;
						continue;
					}
					goto IL_1641;
				case 142:
					num2 ^= ((Cfg.Constant.CConstant)(this)).REJECTDELAY.GetHashCode();
					goto IL_141d;
				case 103:
					if (((Cfg.Constant.CConstant)(this)).SC3 != 0)
					{
						num = 60;
						continue;
					}
					goto IL_1710;
				case 165:
					if (((Cfg.Constant.CConstant)(this)).DefaultTextIDFans != 0)
					{
						num = 160;
						continue;
					}
					goto IL_1885;
				case 80:
					if (((Cfg.Constant.CConstant)(this)).NewBieScriptPosGenLiveIDCfg != 0)
					{
						num = 27;
						continue;
					}
					goto IL_0bbe;
				case 44:
					num2 = ExprUtility.Xor((num2), (ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(((Cfg.Constant.CConstant)(this)).PhoneScanRecognizeRatio)));
					goto IL_1147;
				case 114:
					if (((Cfg.Constant.CConstant)(this)).CommissionMemoryCardGuaranteePoint != 0)
					{
						num = 73;
						continue;
					}
					goto IL_03dc;
				case 17:
					num2 ^= ((Cfg.Constant.CConstant)(this)).NormalStoryBaseID.GetHashCode();
					goto IL_0b31;
				case 22:
					if (((Cfg.Constant.CConstant)(this)).JumpTextAccumulateScaleStep != 1913848805)
					{
						num = 109;
						continue;
					}
					goto IL_171b;
				case 116:
					num2 ^= ((Cfg.Constant.CConstant)(this)).CHAP0DungeonID.GetHashCode();
					goto IL_07fc;
				case 171:
					if (((Cfg.Constant.CConstant)(this)).DefaultTextIDAddStatus != 0)
					{
						num = 113;
						continue;
					}
					goto IL_0b1b;
				case 156:
					if (((Cfg.Constant.CConstant)(this)).DefaultTextIDRelationship != 0)
					{
						num = 123;
						continue;
					}
					goto IL_0a36;
				case 159:
					num2 ^= ((Cfg.Constant.CConstant)(this)).AttrBoostGrowthRatio.GetHashCode();
					goto IL_1469;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Constant.CConstant)(this)).DELAYFINISHINSECONDS != 0)
					{
						num = 68;
						continue;
					}
					goto IL_145e;
				case 75:
					num2 = ExprUtility.Xor((num2), (((Cfg.Constant.CConstant)(this)).RoundTableSpecialCapPermyriad.GetHashCode()));
					goto IL_0779;
				case 20:
					if (((Cfg.Constant.CConstant)(this)).RoundTableSpecialCapPermyriad != 0)
					{
						num = 75;
						continue;
					}
					goto IL_0779;
				case 105:
					num2 ^= ((Cfg.Constant.CConstant)(this)).CHAP0SHOWTIPS.GetHashCode();
					goto IL_14ba;
				case 109:
					num2 ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(((Cfg.Constant.CConstant)(this)).JumpTextAccumulateScaleStep);
					goto IL_171b;
				case 113:
					num2 ^= ((Cfg.Constant.CConstant)(this)).DefaultTextIDAddStatus.GetHashCode();
					goto IL_0b1b;
				case 67:
					if (((Cfg.Constant.CConstant)(this)).UIMaxAspectRatioDen != 0)
					{
						num = 61;
						continue;
					}
					goto IL_10a4;
				case 35:
					if (((Cfg.Constant.CConstant)(this)).BubbleStoryBaseID != 0)
					{
						num = 49;
						continue;
					}
					goto IL_0e00;
				case 110:
					num2 ^= ((Cfg.Constant.CConstant)(this)).SC5.GetHashCode();
					goto IL_110c;
				case 99:
					num2 ^= ((Cfg.Constant.CConstant)(this)).TeamAutoOpen.GetHashCode();
					goto IL_13da;
				case 42:
					num2 ^= ((Cfg.Constant.CConstant)(this)).NewBieMemoryCardScriptID.GetHashCode();
					goto IL_0c23;
				case 97:
					num2 ^= ((Cfg.Constant.CConstant)(this)).CanIncreaseUnlockCount.GetHashCode();
					goto IL_0896;
				case 130:
					num2 ^= rOUNDAGAINSTSCR_.GetHashCode();
					if (((Cfg.Constant.CConstant)(this)).QTERoleStart != 1913848805)
					{
						num = 96;
						continue;
					}
					goto IL_0386;
				case 23:
					num2 ^= ((Cfg.Constant.CConstant)(this)).DEFAULTSKIPTEXTID.GetHashCode();
					goto IL_078f;
				case 111:
					if (((Cfg.Constant.CConstant)(this)).CHAP0DungeonID != 0)
					{
						num = 116;
						continue;
					}
					goto IL_07fc;
				case 46:
					if (((Cfg.Constant.CConstant)(this)).PhoneScanPressTime != 0)
					{
						num = 101;
						continue;
					}
					goto IL_1412;
				case 94:
					if (((Cfg.Constant.CConstant)(this)).RoundTableSpecialDebtStrengthPermyriad != 0)
					{
						num = 85;
						continue;
					}
					goto IL_0d6b;
				case 29:
					if (((Cfg.Constant.CConstant)(this)).ChangeRoleEnd != 0)
					{
						num = 40;
						continue;
					}
					goto IL_1407;
				case 107:
					if (((Cfg.Constant.CConstant)(this)).UIMinAspectRatioDen != 0)
					{
						num = 41;
						continue;
					}
					goto IL_0310;
				case 56:
					if (((Cfg.Constant.CConstant)(this)).ASSISTINITIALMAXSKILLENERGY != 0)
					{
						num = 143;
						continue;
					}
					goto IL_1433;
				case 122:
					num2 ^= ((Cfg.Constant.CConstant)(this)).NewbieLogic1.GetHashCode();
					goto IL_086b;
				case 62:
					num2 ^= ((Cfg.Constant.CConstant)(this)).PhoneStoryBaseID.GetHashCode();
					goto IL_1b97;
				case 146:
					num2 ^= ((Cfg.Constant.CConstant)(this)).RoundTableMinimumRetainedPermyriad.GetHashCode();
					goto IL_1318;
				case 19:
					if (((Cfg.Constant.CConstant)(this)).AttrOverride != 0)
					{
						num = 82;
						continue;
					}
					goto IL_13ae;
				case 69:
					if (((Cfg.Constant.CConstant)(this)).MAXCHARACTERUNLOCKSFORBEGINNERS != 0)
					{
						num = 81;
						continue;
					}
					goto IL_083c;
				case 102:
					if (((Cfg.Constant.CConstant)(this)).PhoneScanRecognizeRatio != 1913848805)
					{
						num = 44;
						continue;
					}
					goto IL_1147;
				case 79:
					if (((Cfg.Constant.CConstant)(this)).RoundTableProbabilityK != 0)
					{
						num = 149;
						continue;
					}
					goto IL_0485;
				case 31:
					num2 ^= ((Cfg.Constant.CConstant)(this)).GalgameRelationMaxValue.GetHashCode();
					goto IL_1a48;
				case 86:
					if (((Cfg.Constant.CConstant)(this)).DefaultTextIDPT != 0)
					{
						num = 71;
						continue;
					}
					goto IL_02c1;
				case 26:
					num2 ^= scriptUnlockRedPoint_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 14;
						continue;
					}
					break;
				case 8:
					if (((Cfg.Constant.CConstant)(this)).CHAP0SelfTeamPresetID != 0)
					{
						num = 169;
						continue;
					}
					goto IL_0e44;
				case 39:
					if (((Cfg.Constant.CConstant)(this)).NormalStoryBaseID != 0)
					{
						num = 17;
						continue;
					}
					goto IL_0b31;
				case 126:
					num2 ^= ((Cfg.Constant.CConstant)(this)).RoundTableAdvantageWeightPermyriad.GetHashCode();
					goto IL_0bf4;
				case 133:
					num2 ^= ((Cfg.Constant.CConstant)(this)).CHAP0ForceStopRound.GetHashCode();
					goto IL_0e79;
				case 78:
					num2 ^= ((Cfg.Constant.CConstant)(this)).CHAR0StartTipsEffect.GetHashCode();
					goto IL_0512;
				case 57:
					num2 ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(((Cfg.Constant.CConstant)(this)).JumpTextAccumulateScaleMax);
					goto IL_1215;
				case 166:
					num2 = ExprUtility.Xor((num2), (((Cfg.Constant.CConstant)(this)).SC2.GetHashCode()));
					goto IL_094c;
				case 32:
					num2 ^= ((Cfg.Constant.CConstant)(this)).MEMORYCARDREPAIRUNITVALUE.GetHashCode();
					goto IL_04c2;
				case 18:
					if (((Cfg.Constant.CConstant)(this)).QTERoleLoop != 1913848805)
					{
						num = 30;
						continue;
					}
					goto IL_091c;
				case 53:
					num2 ^= ((Cfg.Constant.CConstant)(this)).ASSISTINITIALCURRENTSKILLENERGY.GetHashCode();
					goto IL_149a;
				case 123:
					num2 ^= ((Cfg.Constant.CConstant)(this)).DefaultTextIDRelationship.GetHashCode();
					goto IL_0a36;
				case 101:
					num2 = ExprUtility.Xor((num2), (((Cfg.Constant.CConstant)(this)).PhoneScanPressTime.GetHashCode()));
					goto IL_1412;
				case 25:
					num2 ^= ((Cfg.Constant.CConstant)(this)).QTERoleTimeline.GetHashCode();
					goto IL_040b;
				case 68:
					num2 = ExprUtility.Xor((num2), (((Cfg.Constant.CConstant)(this)).DELAYFINISHINSECONDS.GetHashCode()));
					goto IL_145e;
				case 88:
					if (((Cfg.Constant.CConstant)(this)).DormitoryInteractionWeight != 0)
					{
						num = 10;
						continue;
					}
					goto IL_03b6;
				case 52:
					num2 ^= ((Cfg.Constant.CConstant)(this)).FinalBossRewardThreshold.GetHashCode();
					goto IL_0a97;
				case 90:
					num2 ^= ((Cfg.Constant.CConstant)(this)).VtuberChallengeQuestUrl.GetHashCode();
					goto IL_06c0;
				case 104:
					if (((Cfg.Constant.CConstant)(this)).QTERoleTimeline != 0)
					{
						num = 25;
						continue;
					}
					goto IL_040b;
				case 72:
					if (((Cfg.Constant.CConstant)(this)).QTERoleSpeed != 1913848805)
					{
						num = 115;
						continue;
					}
					goto IL_0df5;
				case 140:
					if (((Cfg.Constant.CConstant)(this)).JumpTextAccumulateScaleMax != 1913848805)
					{
						num = 57;
						continue;
					}
					goto IL_1215;
				case 41:
					num2 = ExprUtility.Xor((num2), (((Cfg.Constant.CConstant)(this)).UIMinAspectRatioDen.GetHashCode()));
					goto IL_0310;
				case 43:
					if (((Cfg.Constant.CConstant)(this)).MEMORYCARDSTATUSID != 0)
					{
						num = 100;
						continue;
					}
					goto IL_079a;
				case 95:
					if (((Cfg.Constant.CConstant)(this)).ASSISTINITIALCURRENTSKILLENERGY != 0)
					{
						num = 53;
						continue;
					}
					goto IL_149a;
				case 51:
					num2 = ExprUtility.Xor((num2), (((Cfg.Constant.CConstant)(this)).SC4.GetHashCode()));
					goto IL_1a3d;
				case 143:
					num2 = ExprUtility.Xor((num2), (((Cfg.Constant.CConstant)(this)).ASSISTINITIALMAXSKILLENERGY.GetHashCode()));
					goto IL_1433;
				case 100:
					num2 ^= ((Cfg.Constant.CConstant)(this)).MEMORYCARDSTATUSID.GetHashCode();
					goto IL_079a;
				case 161:
					if (((Cfg.Constant.CConstant)(this)).CultivationSettlementDelay != 0)
					{
						num = 108;
						continue;
					}
					goto IL_07b0;
				case 118:
					if (((Cfg.Constant.CConstant)(this)).DefaultTextIDPressure != 0)
					{
						num = 91;
						continue;
					}
					goto IL_0e99;
				case 128:
					num2 = ExprUtility.Xor((num2), (cHAR0TeamTipsEffect_.GetHashCode()));
					num2 = ExprUtility.Xor((num2), (cHAR0BoardTipsEffect_.GetHashCode()));
					if (((Cfg.Constant.CConstant)(this)).CHAR0StartTipsEffect)
					{
						num = 78;
						continue;
					}
					goto IL_0512;
				case 170:
					num2 ^= ((Cfg.Constant.CConstant)(this)).UnlockChessCardUpgradeShopLevel.GetHashCode();
					goto IL_1705;
				case 4:
					if (((Cfg.Constant.CConstant)(this)).IAMFREERESUMINGWORK != 0)
					{
						num = 34;
						continue;
					}
					goto IL_1b6c;
				case 131:
					if (((Cfg.Constant.CConstant)(this)).AttrBoostGrowthRatio != 0)
					{
						num = 159;
						continue;
					}
					goto IL_1469;
				case 158:
					if (((Cfg.Constant.CConstant)(this)).SC6 != 0)
					{
						num = 139;
						continue;
					}
					goto IL_065c;
				case 141:
					if (((Cfg.Constant.CConstant)(this)).DefaultTextIDRemoveStatus != 0)
					{
						num = 48;
						continue;
					}
					goto IL_0b10;
				case 149:
					num2 ^= ((Cfg.Constant.CConstant)(this)).RoundTableProbabilityK.GetHashCode();
					goto IL_0485;
				case 30:
					num2 = ExprUtility.Xor((num2), (ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(((Cfg.Constant.CConstant)(this)).QTERoleLoop)));
					goto IL_091c;
				case 155:
					if (((Cfg.Constant.CConstant)(this)).NewbieLogic3 != 0)
					{
						num = 6;
						continue;
					}
					goto IL_106a;
				case 124:
					num2 = ExprUtility.Xor((num2), (((Cfg.Constant.CConstant)(this)).MAXMEMORYCARDCANSELECT.GetHashCode()));
					goto IL_12ce;
				case 7:
					if (((Cfg.Constant.CConstant)(this)).RoundTableMinimumRetainedPermyriad != 0)
					{
						num = 146;
						continue;
					}
					goto IL_1318;
				case 6:
					num2 ^= ((Cfg.Constant.CConstant)(this)).NewbieLogic3.GetHashCode();
					goto IL_106a;
				case 49:
					num2 ^= ((Cfg.Constant.CConstant)(this)).BubbleStoryBaseID.GetHashCode();
					goto IL_0e00;
				case 137:
					if (((Cfg.Constant.CConstant)(this)).MAXMEMORYCARDCANSELECT != 0)
					{
						num = 124;
						continue;
					}
					goto IL_12ce;
				case 40:
					num2 ^= ((Cfg.Constant.CConstant)(this)).ChangeRoleEnd.GetHashCode();
					goto IL_1407;
				case 59:
					num2 ^= ((Cfg.Constant.CConstant)(this)).UIMaxAspectRatioNum.GetHashCode();
					goto IL_1ad3;
				case 3:
					if (((Cfg.Constant.CConstant)(this)).NewBieScriptID != 0)
					{
						num = 64;
						continue;
					}
					goto IL_1bbc;
				case 147:
					if (((Cfg.Constant.CConstant)(this)).SC5 != 0)
					{
						num = 110;
						continue;
					}
					goto IL_110c;
				case 93:
					{
						if (((Cfg.Constant.CConstant)(this)).GalgameRelationchangeValue.Length != 0)
						{
							num = 164;
							continue;
						}
						goto IL_0627;
					}
					IL_0aa2:
					num = 148;
					continue;
					IL_0d6b:
					num = 131;
					continue;
					IL_03b6:
					num = 102;
					continue;
					IL_12ce:
					num = 69;
					continue;
					IL_106a:
					num = 89;
					continue;
					IL_03dc:
					num = 88;
					continue;
					IL_0f95:
					num = 127;
					continue;
					IL_02c1:
					num = 93;
					continue;
					IL_0df5:
					num = 104;
					continue;
					IL_079a:
					num = 63;
					continue;
					IL_0bf4:
					num = 84;
					continue;
					IL_1ad3:
					num = 67;
					continue;
					IL_040b:
					num = 157;
					continue;
					IL_149a:
					num = 55;
					continue;
					IL_091c:
					num = 119;
					continue;
					IL_1215:
					num = 26;
					continue;
					IL_0512:
					num = 163;
					continue;
					IL_1519:
					num = 29;
					continue;
					IL_1705:
					num = 83;
					continue;
					IL_0485:
					num = 20;
					continue;
					IL_0562:
					num = 79;
					continue;
					IL_086b:
					num = 151;
					continue;
					IL_1318:
					num = 120;
					continue;
					IL_1433:
					num = 95;
					continue;
					IL_1957:
					num = 36;
					continue;
					IL_0310:
					num = 98;
					continue;
					IL_1a3d:
					num = 147;
					continue;
					IL_1407:
					num = 134;
					continue;
					IL_155f:
					num = 72;
					continue;
					IL_1412:
					num = 162;
					continue;
					IL_110c:
					num = 158;
					continue;
					IL_1b97:
					num = 19;
					continue;
					IL_0e00:
					num = 47;
					continue;
					IL_07b0:
					num = 130;
					continue;
					IL_0779:
					num = 7;
					continue;
					IL_145e:
					num = 56;
					continue;
					IL_1469:
					num = 114;
					continue;
					IL_0386:
					num = 18;
					continue;
					IL_0a36:
					num = 171;
					continue;
					IL_0b1b:
					num = 141;
					continue;
					IL_07fc:
					num = 24;
					continue;
					IL_0e44:
					num = 111;
					continue;
					IL_171b:
					num = 140;
					continue;
					IL_0b31:
					num = 35;
					continue;
					IL_115d:
					num = 92;
					continue;
					IL_1147:
					num = 46;
					continue;
					IL_12a3:
					num = 13;
					continue;
					IL_13ae:
					num = 65;
					continue;
					IL_183b:
					num = 28;
					continue;
					IL_13da:
					num = 3;
					continue;
					IL_0627:
					num = 5;
					continue;
					IL_1a48:
					num = 33;
					continue;
					IL_1885:
					num = 86;
					continue;
					IL_0896:
					num = 66;
					continue;
					IL_0a97:
					num = 77;
					continue;
					IL_1641:
					num = 43;
					continue;
					IL_083c:
					num = 74;
					continue;
					IL_13fc:
					num = 155;
					continue;
					IL_14ba:
					num = 137;
					continue;
					IL_1bbc:
					num = 117;
					continue;
					IL_141d:
					num = 4;
					continue;
					IL_11c9:
					num = 121;
					continue;
					IL_0b10:
					num = 165;
					continue;
					IL_1b6c:
					num = 8;
					continue;
					IL_10a4:
					num = 87;
					continue;
					IL_0c59:
					num = 150;
					continue;
					IL_09fb:
					num = 50;
					continue;
					IL_0c23:
					num = 129;
					continue;
					IL_04c2:
					num = 21;
					continue;
					IL_051d:
					num = 94;
					continue;
					IL_0bb3:
					num = 39;
					continue;
					IL_13b9:
					num = 22;
					continue;
					IL_0a56:
					num = 107;
					continue;
					IL_0e79:
					num = 37;
					continue;
					IL_094c:
					num = 103;
					continue;
					IL_1710:
					num = 168;
					continue;
					IL_06c0:
					num = 70;
					continue;
					IL_0e99:
					num = 156;
					continue;
					IL_0753:
					num = 80;
					continue;
					IL_065c:
					num = 2;
					continue;
					IL_0e0b:
					num = 128;
					continue;
					IL_078f:
					num = 161;
					continue;
					IL_07d6:
					num = 118;
					continue;
					IL_1101:
					num = 144;
					continue;
					IL_0bbe:
					num = 58;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public override string ToString()
		{
			return JsonFormatter.ToDiagnosticString((IMessage)(this));
		}

		[DebuggerNonUserCode]
		public void WriteTo(CodedOutputStream output)
		{
			((CodedOutputStream)(output)).WriteRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
						goto __obf_state_1054_default;
			__obf_state_1054_117:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(168))), (((byte)(4))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).UIMaxAspectRatioNum));
				goto IL_1b2f;
			__obf_state_1054_136:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(112))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).MAXCHARACTERUNLOCKSFORBEGINNERS));
				goto IL_0e59;
			__obf_state_1054_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)184)), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).PhoneStoryBaseID));
				goto IL_0985;
			__obf_state_1054_default:
				if (((Cfg.Constant.CConstant)(this)).DELAYFINISHINSECONDS != 0)
				{
					goto __obf_state_1054_35;
				}
				goto IL_1180;
			__obf_state_1054_19:
				if (((Cfg.Constant.CConstant)(this)).CanIncreaseUnlockCount != 0)
				{
					goto __obf_state_1054_72;
				}
				goto IL_0374;
			__obf_state_1054_75:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(136))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).REJECTDELAY));
				goto IL_1faa;
			__obf_state_1054_76:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)152)), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).ChangeRoleEnd));
				goto IL_19b1;
			__obf_state_1054_107:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-1954998829), (1954998973)))), (((byte)ExprUtility.Add((2018297415), (-2018297411)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).FinalBossRewardThreshold));
				goto IL_0bb3;
			__obf_state_1054_118:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)192)), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).AttrOverride));
				goto IL_10e1;
			__obf_state_1054_52:
				if (((Cfg.Constant.CConstant)(this)).NewBieMemoryCardScriptID != 0)
				{
					goto __obf_state_1054_9;
				}
				goto IL_14dd;
			__obf_state_1054_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(208))), (((byte)(4))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).NewBieMemoryCardScriptID));
				goto IL_14dd;
			__obf_state_1054_30:
				((RepeatedField<int>)(rOUNDAGAINSTSCR_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_rOUNDAGAINSTSCR_codec));
				if (((Cfg.Constant.CConstant)(this)).QTERoleStart != 1913848805)
				{
					goto __obf_state_1054_32;
				}
				goto IL_21dc;
			__obf_state_1054_24:
				if (((Cfg.Constant.CConstant)(this)).QTERoleSpeed != 1913848805)
				{
					goto __obf_state_1054_125;
				}
				goto IL_07e7;
			__obf_state_1054_16:
				if (((Cfg.Constant.CConstant)(this)).NormalStoryBaseID != 0)
				{
					goto __obf_state_1054_56;
				}
				goto IL_0495;
			__obf_state_1054_22:
				if (((Cfg.Constant.CConstant)(this)).CHAP0DungeonID != 0)
				{
					goto __obf_state_1054_86;
				}
				goto IL_175b;
			__obf_state_1054_142:
				if (((Cfg.Constant.CConstant)(this)).IAMFREERESUMINGWORK != 0)
				{
					goto __obf_state_1054_91;
				}
				goto IL_0965;
			__obf_state_1054_111:
				if (((Cfg.Constant.CConstant)(this)).RoundTableProbabilityK != 0)
				{
					goto __obf_state_1054_67;
				}
				goto IL_232a;
			__obf_state_1054_110:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(0x30F0116 ^ 51315163))), (((byte)5)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteFloat((((Cfg.Constant.CConstant)(this)).JumpTextAccumulateScaleMax));
				goto IL_14e8;
			__obf_state_1054_97:
				if (((Cfg.Constant.CConstant)(this)).SC5 != 0)
				{
					goto __obf_state_1054_169;
				}
				goto IL_22e9;
			__obf_state_1054_145:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((2107430259), (2107430211)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).SC2));
				goto IL_04e6;
			__obf_state_1054_26:
				if (((Cfg.Constant.CConstant)(this)).CHAP0SpecialEndEffect4.Length != 0)
				{
					goto __obf_state_1054_158;
				}
				goto IL_1e8e;
			__obf_state_1054_70:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).ASSISTMAXSKILLENERGY));
				goto IL_182c;
			__obf_state_1054_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(136))), (((byte)ExprUtility.Add((2018297415), (-2018297411)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).SkillTipsTime));
				goto IL_0bc9;
			__obf_state_1054_147:
				if (((Cfg.Constant.CConstant)(this)).DefaultTextIDRemoveStatus != 0)
				{
					goto __obf_state_1054_47;
				}
				goto IL_09f1;
			__obf_state_1054_87:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(128))), (((byte)5)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).DefaultTextIDFans));
				goto IL_0f29;
			__obf_state_1054_130:
				if (((Cfg.Constant.CConstant)(this)).RoundTableSpecialCapPermyriad != 0)
				{
					goto __obf_state_1054_108;
				}
				goto IL_0d17;
			__obf_state_1054_74:
				if (((Cfg.Constant.CConstant)(this)).DEFAULTSKIPTEXTID != 0)
				{
					goto __obf_state_1054_34;
				}
				goto IL_0ba8;
			__obf_state_1054_36:
				if (((Cfg.Constant.CConstant)(this)).DefaultTextIDAddStatus != 0)
				{
					goto __obf_state_1054_106;
				}
				goto IL_1588;
			__obf_state_1054_71:
				if (((Cfg.Constant.CConstant)(this)).NewbieLogic3 != 0)
				{
					goto __obf_state_1054_61;
				}
				goto IL_1282;
			__obf_state_1054_17:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(216))), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).UnlockChessCardUpgradeShopLevel));
				goto IL_0cf7;
			__obf_state_1054_47:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(248))), (((byte)(4))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).DefaultTextIDRemoveStatus));
				goto IL_09f1;
			__obf_state_1054_7:
				if (((Cfg.Constant.CConstant)(this)).UIMaxAspectRatioDen != 0)
				{
					goto __obf_state_1054_168;
				}
				goto IL_1927;
			__obf_state_1054_49:
				if (((Cfg.Constant.CConstant)(this)).SC2 != 0)
				{
					goto __obf_state_1054_145;
				}
				goto IL_04e6;
			__obf_state_1054_28:
				if (((Cfg.Constant.CConstant)(this)).SC6 != 0)
				{
					goto __obf_state_1054_143;
				}
				goto IL_1862;
			__obf_state_1054_114:
				if (((Cfg.Constant.CConstant)(this)).SC3 != 0)
				{
					goto __obf_state_1054_109;
				}
				goto IL_1932;
			__obf_state_1054_84:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(208))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).ROOMSVRROOMLAST));
				goto IL_19bc;
			__obf_state_1054_43:
				if (((Cfg.Constant.CConstant)(this)).UIMaxAspectRatioNum != 0)
				{
					goto __obf_state_1054_117;
				}
				goto IL_1b2f;
			__obf_state_1054_131:
				if (((Cfg.Constant.CConstant)(this)).MAXMEMORYCARDCANSELECT != 0)
				{
					goto __obf_state_1054_123;
				}
				goto IL_1e78;
			__obf_state_1054_148:
				if (((Cfg.Constant.CConstant)(this)).QTERoleEnd != 1913848805)
				{
					goto __obf_state_1054_79;
				}
				goto IL_02fd;
			__obf_state_1054_88:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).SC1));
				goto IL_051c;
			__obf_state_1054_124:
				if (((Cfg.Constant.CConstant)(this)).UnlockChessCardUpgradeShopLevel != 0)
				{
					goto __obf_state_1054_17;
				}
				goto IL_0cf7;
			__obf_state_1054_129:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)184)), (((byte)5)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).UnbeatableAPClose));
				goto IL_0308;
			__obf_state_1054_125:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((-792309297), (-21105909)))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteFloat((((Cfg.Constant.CConstant)(this)).QTERoleSpeed));
				goto IL_07e7;
			__obf_state_1054_165:
				if (((Cfg.Constant.CConstant)(this)).RoundTableSpecialDebtStrengthPermyriad != 0)
				{
					goto __obf_state_1054_54;
				}
				goto IL_2444;
			__obf_state_1054_169:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).SC5));
				goto IL_22e9;
			__obf_state_1054_166:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1094467435), (-1094467299)))), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).RoundTableMinimumRetainedPermyriad));
				goto IL_0cd6;
			__obf_state_1054_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(232))), (((byte)(4))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).DefaultTextIDRelationship));
				goto IL_0d22;
			__obf_state_1054_79:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(149))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteFloat((((Cfg.Constant.CConstant)(this)).QTERoleEnd));
				goto IL_02fd;
			__obf_state_1054_140:
				if (((Cfg.Constant.CConstant)(this)).UIMinAspectRatioNum != 0)
				{
					goto __obf_state_1054_6;
				}
				goto IL_1298;
			__obf_state_1054_3:
				if (((Cfg.Constant.CConstant)(this)).GalgameRelationMaxValue != 0)
				{
					goto __obf_state_1054_85;
				}
				goto IL_08ce;
			__obf_state_1054_35:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).DELAYFINISHINSECONDS));
				goto IL_1180;
			__obf_state_1054_170:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(208))), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).PhoneScanPressTime));
				goto IL_0a57;
			__obf_state_1054_2:
				if (((Cfg.Constant.CConstant)(this)).ChangeRoleEnd != 0)
				{
					goto __obf_state_1054_76;
				}
				goto IL_19b1;
			__obf_state_1054_55:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(248))), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).NewBieScriptLockLiveScheduleID));
				goto IL_21fd;
			__obf_state_1054_37:
				if (((Cfg.Constant.CConstant)(this)).NewBieScriptID != 0)
				{
					goto __obf_state_1054_5;
				}
				goto IL_225d;
			__obf_state_1054_119:
				if (((Cfg.Constant.CConstant)(this)).ASSISTCARDSTATUSID != 0)
				{
					goto __obf_state_1054_77;
				}
				goto IL_0bd4;
			__obf_state_1054_29:
				if (((Cfg.Constant.CConstant)(this)).CommissionMemoryCardGuaranteePoint != 0)
				{
					goto __obf_state_1054_62;
				}
				goto IL_04db;
			__obf_state_1054_72:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)152)), (((byte)5)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).CanIncreaseUnlockCount));
				goto IL_0374;
			__obf_state_1054_152:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((44239451), (-44239235)))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Constant.CConstant)(this)).CHAR0StartTipsEffect ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0848;
			__obf_state_1054_66:
				if (((Cfg.Constant.CConstant)(this)).MEMORYCARDREPAIRUNITVALUE != 0)
				{
					goto __obf_state_1054_96;
				}
				goto IL_186d;
			__obf_state_1054_82:
				if (((Cfg.Constant.CConstant)(this)).ROOMSVRROOMLAST != 0)
				{
					goto __obf_state_1054_84;
				}
				goto IL_19bc;
			__obf_state_1054_50:
				if (((Cfg.Constant.CConstant)(this)).PhoneScanPressTime != 0)
				{
					goto __obf_state_1054_170;
				}
				goto IL_0a57;
			__obf_state_1054_25:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)141)), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteFloat((((Cfg.Constant.CConstant)(this)).QTERoleLoop));
				goto IL_1e83;
			__obf_state_1054_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((537900291), (537900387)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).CHAP0SHOWTIPS));
				goto IL_0394;
			__obf_state_1054_78:
				if (((Cfg.Constant.CConstant)(this)).CHAP0SpecialEndEffect1.Length != 0)
				{
					goto __obf_state_1054_94;
				}
				goto IL_1990;
			__obf_state_1054_32:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1947922066), (-1947921941)))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteFloat((((Cfg.Constant.CConstant)(this)).QTERoleStart));
				goto IL_21dc;
			__obf_state_1054_128:
				if (((Cfg.Constant.CConstant)(this)).NewbieLogic2 != 0)
				{
					goto __obf_state_1054_65;
				}
				goto IL_1175;
			__obf_state_1054_14:
				if (((Cfg.Constant.CConstant)(this)).SC4 != 0)
				{
					goto __obf_state_1054_51;
				}
				goto IL_0bbe;
			__obf_state_1054_127:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((44239451), (-44239235)))), (((byte)(4))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).PhoneScanWaitGuideTime));
				goto IL_0924;
			__obf_state_1054_154:
				if (((Cfg.Constant.CConstant)(this)).CHAP0SHOWUI != 0)
				{
					goto __obf_state_1054_57;
				}
				goto IL_0d83;
			__obf_state_1054_103:
				if (((Cfg.Constant.CConstant)(this)).DormitoryInteractionWeight != 0)
				{
					goto __obf_state_1054_115;
				}
				goto IL_0a11;
			__obf_state_1054_139:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).ASSISTINITIALMAXSKILLENERGY));
				goto IL_21c6;
			__obf_state_1054_21:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)160)), (((byte)(4))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).UIMinAspectRatioDen));
				goto IL_0d2d;
			__obf_state_1054_160:
				if (((Cfg.Constant.CConstant)(this)).ASSISTMAXSKILLENERGY != 0)
				{
					goto __obf_state_1054_70;
				}
				goto IL_182c;
			__obf_state_1054_135:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)152)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).CHAP0SelfTeamPresetID));
				goto IL_1e99;
			__obf_state_1054_115:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)192)), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).DormitoryInteractionWeight));
				goto IL_0a11;
			__obf_state_1054_141:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((-103667025), (1309956299)))), (((byte)5)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteFloat((((Cfg.Constant.CConstant)(this)).JumpTextAccumulateScaleStep));
				goto IL_1b19;
			__obf_state_1054_23:
				if (((Cfg.Constant.CConstant)(this)).CHAP0SpecialEndEffect2.Length != 0)
				{
					goto __obf_state_1054_100;
				}
				goto IL_19d2;
			__obf_state_1054_168:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)176)), (((byte)(4))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).UIMaxAspectRatioDen));
				goto IL_1927;
			__obf_state_1054_171:
				if (((Cfg.Constant.CConstant)(this)).CHAP0ForceStopRound != 0)
				{
					goto __obf_state_1054_48;
				}
				goto IL_1277;
			__obf_state_1054_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)240)), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).NewBieScriptID));
				goto IL_225d;
			__obf_state_1054_1:
				if (((Cfg.Constant.CConstant)(this)).JumpTextAccumulateScaleMax != 1913848805)
				{
					goto __obf_state_1054_110;
				}
				goto IL_14e8;
			__obf_state_1054_67:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(248))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).RoundTableProbabilityK));
				goto IL_232a;
			__obf_state_1054_94:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)170)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Constant.CConstant)(this)).CHAP0SpecialEndEffect1));
				goto IL_1990;
			__obf_state_1054_38:
				((RepeatedField<int>)(chessCardUpgradeCostPT_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_chessCardUpgradeCostPT_codec));
				if (((Cfg.Constant.CConstant)(this)).TeamAutoOpen != 0)
				{
					goto __obf_state_1054_11;
				}
				goto IL_16e0;
			__obf_state_1054_92:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(144))), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).RoundTableAdvantageWeightPermyriad));
				goto IL_0ea9;
			__obf_state_1054_39:
				if (((Cfg.Constant.CConstant)(this)).DefaultTextIDPT != 0)
				{
					goto __obf_state_1054_81;
				}
				goto IL_1f05;
			__obf_state_1054_106:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)240)), (((byte)(4))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).DefaultTextIDAddStatus));
				goto IL_1588;
			__obf_state_1054_46:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)176)), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).BubbleStoryBaseID));
				goto IL_0d58;
			__obf_state_1054_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1910931509), (-1910931677)))), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).TeamAutoOpen));
				goto IL_16e0;
			__obf_state_1054_44:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)186)), (((byte)(4))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Constant.CConstant)(this)).VtuberChallengeLivePerformUrl));
				goto IL_1f9f;
			__obf_state_1054_63:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)160)), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).RoleSkillUnlock));
				goto IL_0603;
			__obf_state_1054_126:
				if (((Cfg.Constant.CConstant)(this)).DefaultTextIDFans != 0)
				{
					goto __obf_state_1054_87;
				}
				goto IL_0f29;
			__obf_state_1054_60:
				if (((Cfg.Constant.CConstant)(this)).JumpTextAccumulateScaleStep != 1913848805)
				{
					goto __obf_state_1054_141;
				}
				goto IL_1b19;
			__obf_state_1054_149:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(0x30F0116 ^ 51315163))), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteFloat((((Cfg.Constant.CConstant)(this)).PhoneScanRecognizeRatio));
				goto IL_09e6;
			__obf_state_1054_73:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)160)), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).RoundTableSuppressionSoftnessPermyriad));
				goto IL_1261;
			__obf_state_1054_150:
				if (((Cfg.Constant.CConstant)(this)).AttrBoostGrowthRatio != 0)
				{
					goto __obf_state_1054_64;
				}
				goto IL_1b0e;
			__obf_state_1054_159:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)240)), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).DefaultUnlockGloryMemorySlotCount));
				goto IL_0579;
			__obf_state_1054_65:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(168))), (((byte)5)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).NewbieLogic2));
				goto IL_1175;
			__obf_state_1054_45:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(194))), (((byte)ExprUtility.Add((2018297415), (-2018297411)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Constant.CConstant)(this)).VtuberChallengeQuestUrl));
				goto IL_083d;
			__obf_state_1054_91:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(144))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).IAMFREERESUMINGWORK));
				goto IL_0965;
			__obf_state_1054_100:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-1325544667), (1325544845)))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Constant.CConstant)(this)).CHAP0SpecialEndEffect2));
				goto IL_19d2;
			__obf_state_1054_69:
				if (((Cfg.Constant.CConstant)(this)).MAXCHARACTERUNLOCKSFORBEGINNERS != 0)
				{
					goto __obf_state_1054_136;
				}
				goto IL_0e59;
			__obf_state_1054_153:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((1057169443), (1866974592)))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).MEMORYCARDSTATUSID));
				goto IL_0e0e;
			__obf_state_1054_122:
				if (((Cfg.Constant.CConstant)(this)).FinalBossRewardThreshold != 0)
				{
					goto __obf_state_1054_107;
				}
				goto IL_0bb3;
			__obf_state_1054_62:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)184)), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).CommissionMemoryCardGuaranteePoint));
				goto IL_04db;
			__obf_state_1054_81:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(136))), (((byte)5)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).DefaultTextIDPT));
				goto IL_1f05;
			__obf_state_1054_0:
				if (((Cfg.Constant.CConstant)(this)).UnbeatableAPClose != 0)
				{
					goto __obf_state_1054_129;
				}
				goto IL_0308;
			__obf_state_1054_121:
				if (((Cfg.Constant.CConstant)(this)).CHAP0SHOWTIPS != 0)
				{
					goto __obf_state_1054_10;
				}
				goto IL_0394;
			__obf_state_1054_157:
				if (((Cfg.Constant.CConstant)(this)).DefaultTextIDPressure != 0)
				{
					goto __obf_state_1054_116;
				}
				goto IL_0d78;
			__obf_state_1054_155:
				if (((Cfg.Constant.CConstant)(this)).QTERoleLoop != 1913848805)
				{
					goto __obf_state_1054_25;
				}
				goto IL_1e83;
			__obf_state_1054_102:
				if (((Cfg.Constant.CConstant)(this)).NewBieScriptLockLiveScheduleID != 0)
				{
					goto __obf_state_1054_55;
				}
				goto IL_21fd;
			__obf_state_1054_162:
				if (((Cfg.Constant.CConstant)(this)).UIMinAspectRatioDen != 0)
				{
					goto __obf_state_1054_21;
				}
				goto IL_0d2d;
			__obf_state_1054_42:
				if (((Cfg.Constant.CConstant)(this)).REJECTDELAY != 0)
				{
					goto __obf_state_1054_75;
				}
				goto IL_1faa;
			__obf_state_1054_163:
				if (((Cfg.Constant.CConstant)(this)).RoundTableCounterGrowthThreshold != 0)
				{
					goto __obf_state_1054_105;
				}
				goto IL_0cec;
			__obf_state_1054_156:
				if (((Cfg.Constant.CConstant)(this)).AttrOverride != 0)
				{
					goto __obf_state_1054_118;
				}
				goto IL_10e1;
			__obf_state_1054_89:
				if (((Cfg.Constant.CConstant)(this)).NewbieLogic1 != 0)
				{
					goto __obf_state_1054_134;
				}
				goto IL_1220;
			__obf_state_1054_68:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1054_51:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).SC4));
				goto IL_0bbe;
			__obf_state_1054_56:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1479648651), (-1479648483)))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).NormalStoryBaseID));
				goto IL_0495;
			__obf_state_1054_138:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)240)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).CultivationSettlementDelay));
				goto IL_14b2;
			__obf_state_1054_34:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(232))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).DEFAULTSKIPTEXTID));
				goto IL_0ba8;
			__obf_state_1054_33:
				if (((Cfg.Constant.CConstant)(this)).QTERoleTimeline != 0)
				{
					goto __obf_state_1054_101;
				}
				goto IL_1883;
			__obf_state_1054_64:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)176)), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).AttrBoostGrowthRatio));
				goto IL_1b0e;
			__obf_state_1054_113:
				if (((Cfg.Constant.CConstant)(this)).GalgameRelationchangeValue.Length != 0)
				{
					goto __obf_state_1054_167;
				}
				goto IL_1055;
			__obf_state_1054_134:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)160)), (((byte)5)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).NewbieLogic1));
				goto IL_1220;
			__obf_state_1054_167:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1493720069), (-1493719923)))), (((byte)5)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Constant.CConstant)(this)).GalgameRelationchangeValue));
				goto IL_1055;
			__obf_state_1054_27:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(216))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).ROOMSVRDUGEONID));
				goto IL_04d0;
			__obf_state_1054_112:
				if (((Cfg.Constant.CConstant)(this)).MEMORYCARDSTATUSID != 0)
				{
					goto __obf_state_1054_153;
				}
				goto IL_0e0e;
			__obf_state_1054_77:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-171522565), (171522685)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).ASSISTCARDSTATUSID));
				goto IL_0bd4;
			__obf_state_1054_104:
				if (((Cfg.Constant.CConstant)(this)).RoundTableAdvantageWeightPermyriad != 0)
				{
					goto __obf_state_1054_92;
				}
				goto IL_0ea9;
			__obf_state_1054_85:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((-1222258517), (-646131112)))), (((byte)(4))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).GalgameRelationMaxValue));
				goto IL_08ce;
			__obf_state_1054_98:
				if (((Cfg.Constant.CConstant)(this)).VtuberChallengeQuestUrl.Length != 0)
				{
					goto __obf_state_1054_45;
				}
				goto IL_083d;
			__obf_state_1054_105:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)152)), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).RoundTableCounterGrowthThreshold));
				goto IL_0cec;
			__obf_state_1054_120:
				if (((Cfg.Constant.CConstant)(this)).CHAP0SpecialEndEffect3.Length != 0)
				{
					goto __obf_state_1054_132;
				}
				goto IL_1a66;
			__obf_state_1054_95:
				if (((Cfg.Constant.CConstant)(this)).DefaultUnlockGloryMemorySlotCount != 0)
				{
					goto __obf_state_1054_159;
				}
				goto IL_0579;
			__obf_state_1054_57:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).CHAP0SHOWUI));
				goto IL_0d83;
			__obf_state_1054_161:
				((RepeatedField<bool>)(cHAR0TeamTipsEffect_)).WriteTo(ref output, (FieldCodec<bool>)(_repeated_cHAR0TeamTipsEffect_codec));
				((RepeatedField<bool>)(cHAR0BoardTipsEffect_)).WriteTo(ref output, (FieldCodec<bool>)(_repeated_cHAR0BoardTipsEffect_codec));
				if (((Cfg.Constant.CConstant)(this)).CHAR0StartTipsEffect)
				{
					goto __obf_state_1054_152;
				}
				goto IL_0848;
			__obf_state_1054_80:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).ASSISTINITIALCURRENTSKILLENERGY));
				goto IL_2387;
			__obf_state_1054_99:
				if (((Cfg.Constant.CConstant)(this)).ASSISTINITIALCURRENTSKILLENERGY != 0)
				{
					goto __obf_state_1054_80;
				}
				goto IL_2387;
			__obf_state_1054_48:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1155293315), (-1155293091)))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).CHAP0ForceStopRound));
				goto IL_1277;
			__obf_state_1054_31:
				if (((Cfg.Constant.CConstant)(this)).SC1 != 0)
				{
					goto __obf_state_1054_88;
				}
				goto IL_051c;
			__obf_state_1054_133:
				((RepeatedField<int>)(scriptUnlockRedPoint_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_scriptUnlockRedPoint_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_1054_68;
				}
				return;
			__obf_state_1054_144:
				if (((Cfg.Constant.CConstant)(this)).PhoneScanRecognizeRatio != 1913848805)
				{
					goto __obf_state_1054_149;
				}
				goto IL_09e6;
			__obf_state_1054_53:
				if (((Cfg.Constant.CConstant)(this)).PhoneStoryBaseID != 0)
				{
					goto __obf_state_1054_8;
				}
				goto IL_0985;
			__obf_state_1054_59:
				if (((Cfg.Constant.CConstant)(this)).ASSISTINITIALMAXSKILLENERGY != 0)
				{
					goto __obf_state_1054_139;
				}
				goto IL_21c6;
			__obf_state_1054_164:
				if (((Cfg.Constant.CConstant)(this)).NewBieScriptPosGenLiveIDCfg != 0)
				{
					goto __obf_state_1054_151;
				}
				goto IL_21f2;
			__obf_state_1054_158:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1014709461), (-1014709267)))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Constant.CConstant)(this)).CHAP0SpecialEndEffect4));
				goto IL_1e8e;
			__obf_state_1054_137:
				if (((Cfg.Constant.CConstant)(this)).RoundTableMinimumRetainedPermyriad != 0)
				{
					goto __obf_state_1054_166;
				}
				goto IL_0cd6;
			__obf_state_1054_86:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)160)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).CHAP0DungeonID));
				goto IL_175b;
			__obf_state_1054_146:
				if (((Cfg.Constant.CConstant)(this)).CHAP0SelfTeamPresetID != 0)
				{
					goto __obf_state_1054_135;
				}
				goto IL_1e99;
			__obf_state_1054_132:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)186)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Constant.CConstant)(this)).CHAP0SpecialEndEffect3));
				goto IL_1a66;
			__obf_state_1054_90:
				if (((Cfg.Constant.CConstant)(this)).CultivationSettlementDelay != 0)
				{
					goto __obf_state_1054_138;
				}
				goto IL_14b2;
			__obf_state_1054_96:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(200))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).MEMORYCARDREPAIRUNITVALUE));
				goto IL_186d;
			__obf_state_1054_151:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(128))), (((byte)(4))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).NewBieScriptPosGenLiveIDCfg));
				goto IL_21f2;
			__obf_state_1054_143:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).SC6));
				goto IL_1862;
			__obf_state_1054_12:
				if (((Cfg.Constant.CConstant)(this)).RoundTableSuppressionSoftnessPermyriad != 0)
				{
					goto __obf_state_1054_73;
				}
				goto IL_1261;
			__obf_state_1054_93:
				if (((Cfg.Constant.CConstant)(this)).VtuberChallengeLivePerformUrl.Length != 0)
				{
					goto __obf_state_1054_44;
				}
				goto IL_1f9f;
			__obf_state_1054_61:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)176)), (((byte)5)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).NewbieLogic3));
				goto IL_1282;
			__obf_state_1054_58:
				if (((Cfg.Constant.CConstant)(this)).DefaultTextIDRelationship != 0)
				{
					goto __obf_state_1054_13;
				}
				goto IL_0d22;
			__obf_state_1054_18:
				if (((Cfg.Constant.CConstant)(this)).ROOMSVRDUGEONID != 0)
				{
					goto __obf_state_1054_27;
				}
				goto IL_04d0;
			__obf_state_1054_40:
				if (((Cfg.Constant.CConstant)(this)).SkillTipsTime != 0)
				{
					goto __obf_state_1054_15;
				}
				goto IL_0bc9;
			__obf_state_1054_123:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)104)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).MAXMEMORYCARDCANSELECT));
				goto IL_1e78;
			__obf_state_1054_108:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(128))), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).RoundTableSpecialCapPermyriad));
				goto IL_0d17;
			__obf_state_1054_109:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).SC3));
				goto IL_1932;
			__obf_state_1054_83:
				if (((Cfg.Constant.CConstant)(this)).RoleSkillUnlock != 0)
				{
					goto __obf_state_1054_63;
				}
				goto IL_0603;
			__obf_state_1054_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)152)), (((byte)(4))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).UIMinAspectRatioNum));
				goto IL_1298;
			__obf_state_1054_116:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(224))), (((byte)(4))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).DefaultTextIDPressure));
				goto IL_0d78;
			__obf_state_1054_41:
				if (((Cfg.Constant.CConstant)(this)).BubbleStoryBaseID != 0)
				{
					goto __obf_state_1054_46;
				}
				goto IL_0d58;
			__obf_state_1054_4:
				if (((Cfg.Constant.CConstant)(this)).PhoneScanWaitGuideTime != 0)
				{
					goto __obf_state_1054_127;
				}
				goto IL_0924;
			__obf_state_1054_101:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(232))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).QTERoleTimeline));
				goto IL_1883;
			__obf_state_1054_54:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1479648651), (-1479648483)))), (((byte)3)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Constant.CConstant)(this)).RoundTableSpecialDebtStrengthPermyriad));
					goto IL_2444;
				}
			IL_1932:
				goto __obf_state_1054_14;
			IL_10e1:
				goto __obf_state_1054_66;
			IL_1862:
				goto __obf_state_1054_154;
			IL_0bb3:
				goto __obf_state_1054_140;
			IL_1927:
				goto __obf_state_1054_93;
			IL_21f2:
				goto __obf_state_1054_40;
			IL_0cf7:
				goto __obf_state_1054_38;
			IL_1282:
				goto __obf_state_1054_0;
			IL_19b1:
				goto __obf_state_1054_83;
			IL_2387:
				goto __obf_state_1054_160;
			IL_1588:
				goto __obf_state_1054_147;
			IL_1a66:
				goto __obf_state_1054_26;
			IL_0ba8:
				goto __obf_state_1054_90;
			IL_1faa:
				goto __obf_state_1054_142;
			IL_04d0:
				goto __obf_state_1054_24;
			IL_0d17:
				goto __obf_state_1054_137;
			IL_1055:
				goto __obf_state_1054_19;
			IL_1883:
				goto __obf_state_1054_95;
			IL_14b2:
				goto __obf_state_1054_30;
			IL_0f29:
				goto __obf_state_1054_39;
			IL_1220:
				goto __obf_state_1054_128;
			IL_0cec:
				goto __obf_state_1054_12;
			IL_09f1:
				goto __obf_state_1054_126;
			IL_0bc9:
				goto __obf_state_1054_122;
			IL_182c:
				goto __obf_state_1054_31;
			IL_0d78:
				goto __obf_state_1054_58;
			IL_1e8e:
				goto __obf_state_1054_161;
			IL_0e0e:
				goto __obf_state_1054_42;
			IL_083d:
				goto __obf_state_1054_3;
			IL_0579:
				goto __obf_state_1054_111;
			IL_04e6:
				goto __obf_state_1054_114;
			IL_1b0e:
				goto __obf_state_1054_29;
			IL_1261:
				goto __obf_state_1054_165;
			IL_09e6:
				goto __obf_state_1054_50;
			IL_0374:
				goto __obf_state_1054_89;
			IL_0603:
				goto __obf_state_1054_16;
			IL_1f9f:
				goto __obf_state_1054_98;
			IL_0d58:
				goto __obf_state_1054_53;
			IL_22e9:
				goto __obf_state_1054_28;
			IL_1f05:
				goto __obf_state_1054_113;
			IL_0ea9:
				goto __obf_state_1054_163;
			IL_16e0:
				goto __obf_state_1054_37;
			IL_14e8:
				goto __obf_state_1054_133;
			IL_1277:
				goto __obf_state_1054_74;
			IL_19d2:
				goto __obf_state_1054_120;
			IL_1b19:
				goto __obf_state_1054_1;
			IL_1e99:
				goto __obf_state_1054_22;
			IL_232a:
				goto __obf_state_1054_130;
			IL_0d2d:
				goto __obf_state_1054_43;
			IL_21c6:
				goto __obf_state_1054_99;
			IL_0a11:
				goto __obf_state_1054_144;
			IL_1b2f:
				goto __obf_state_1054_7;
			IL_0d83:
				goto __obf_state_1054_121;
			IL_0924:
				goto __obf_state_1054_157;
			IL_0965:
				goto __obf_state_1054_146;
			IL_0bbe:
				goto __obf_state_1054_97;
			IL_1175:
				goto __obf_state_1054_71;
			IL_1180:
				goto __obf_state_1054_59;
			IL_1990:
				goto __obf_state_1054_23;
			IL_0394:
				goto __obf_state_1054_131;
			IL_1e83:
				goto __obf_state_1054_148;
			IL_175b:
				goto __obf_state_1054_78;
			IL_186d:
				goto __obf_state_1054_82;
			IL_0848:
				goto __obf_state_1054_171;
			IL_0495:
				goto __obf_state_1054_41;
			IL_04db:
				goto __obf_state_1054_103;
			IL_0bd4:
				goto __obf_state_1054_112;
			IL_0985:
				goto __obf_state_1054_156;
			IL_225d:
				goto __obf_state_1054_102;
			IL_21fd:
				goto __obf_state_1054_164;
			IL_07e7:
				goto __obf_state_1054_33;
			IL_0a57:
				goto __obf_state_1054_124;
			IL_08ce:
				goto __obf_state_1054_52;
			IL_1298:
				goto __obf_state_1054_162;
			IL_0d22:
				goto __obf_state_1054_36;
			IL_0cd6:
				goto __obf_state_1054_104;
			IL_21dc:
				goto __obf_state_1054_155;
			IL_2444:
				goto __obf_state_1054_150;
			IL_0308:
				goto __obf_state_1054_60;
			IL_051c:
				goto __obf_state_1054_49;
			IL_02fd:
				goto __obf_state_1054_2;
			IL_0e59:
				goto __obf_state_1054_119;
			IL_1e78:
				goto __obf_state_1054_69;
			IL_14dd:
				goto __obf_state_1054_4;
			IL_19bc:
				goto __obf_state_1054_18;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 48:
					if (((Cfg.Constant.CConstant)(this)).MAXCHARACTERUNLOCKSFORBEGINNERS != 0)
					{
						num = 151;
						continue;
					}
					goto IL_07ae;
				case 57:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).RoundTableSpecialCapPermyriad))))));
					goto IL_1894;
				case 124:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).DefaultTextIDPT));
					goto IL_1610;
				case 54:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).CHAP0SHOWTIPS))));
					goto IL_07f1;
				case 65:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).DefaultTextIDAddStatus));
					goto IL_07a3;
				case 131:
					if (((Cfg.Constant.CConstant)(this)).RoundTableSuppressionSoftnessPermyriad != 0)
					{
						num = 159;
						continue;
					}
					goto IL_0aab;
				case 52:
					num2 += ((RepeatedField<bool>)(cHAR0TeamTipsEffect_)).CalculateSize((FieldCodec<bool>)(_repeated_cHAR0TeamTipsEffect_codec));
					num2 = ExprUtility.Add((num2), (((RepeatedField<bool>)(cHAR0BoardTipsEffect_)).CalculateSize((FieldCodec<bool>)(_repeated_cHAR0BoardTipsEffect_codec))));
					if (((Cfg.Constant.CConstant)(this)).CHAR0StartTipsEffect)
					{
						num = 31;
						continue;
					}
					goto IL_17a0;
				case 155:
					if (((Cfg.Constant.CConstant)(this)).FinalBossRewardThreshold != 0)
					{
						num = 39;
						continue;
					}
					goto IL_0bb8;
				case 8:
					if (((Cfg.Constant.CConstant)(this)).JumpTextAccumulateScaleMax != 1913848805)
					{
						num = 14;
						continue;
					}
					goto IL_032c;
				case 24:
					if (((Cfg.Constant.CConstant)(this)).SC3 != 0)
					{
						num = 115;
						continue;
					}
					goto IL_1720;
				case 62:
					if (((Cfg.Constant.CConstant)(this)).ASSISTCARDSTATUSID != 0)
					{
						num = 114;
						continue;
					}
					goto IL_1626;
				case 83:
					if (((Cfg.Constant.CConstant)(this)).QTERoleEnd != 1913848805)
					{
						num = 68;
						continue;
					}
					goto IL_0fed;
				case 30:
					if (((Cfg.Constant.CConstant)(this)).MEMORYCARDSTATUSID != 0)
					{
						num = 164;
						continue;
					}
					goto IL_173d;
				case 15:
					if (((Cfg.Constant.CConstant)(this)).UIMinAspectRatioNum != 0)
					{
						num = 59;
						continue;
					}
					goto IL_1c0e;
				case 100:
					if (((Cfg.Constant.CConstant)(this)).PhoneScanWaitGuideTime != 0)
					{
						num = 73;
						continue;
					}
					goto IL_1d4f;
				case 80:
					num2 = ExprUtility.Add((num2), (6));
					goto IL_1ef7;
				case 43:
					if (((Cfg.Constant.CConstant)(this)).SC4 != 0)
					{
						num = 156;
						continue;
					}
					goto IL_06a8;
				case 79:
					if (((Cfg.Constant.CConstant)(this)).VtuberChallengeLivePerformUrl.Length != 0)
					{
						num = 53;
						continue;
					}
					goto IL_0f4a;
				case 96:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).NewbieLogic1));
					goto IL_16a3;
				case 31:
					num2 += 3;
					goto IL_17a0;
				case 116:
					if (((Cfg.Constant.CConstant)(this)).SC1 != 0)
					{
						num = 140;
						continue;
					}
					goto IL_0f6b;
				case 20:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).RoundTableProbabilityK));
					goto IL_0aeb;
				case 163:
					if (((Cfg.Constant.CConstant)(this)).CHAP0DungeonID != 0)
					{
						num = 143;
						continue;
					}
					goto IL_0594;
				case 159:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).RoundTableSuppressionSoftnessPermyriad))));
					goto IL_0aab;
				case 103:
					if (((Cfg.Constant.CConstant)(this)).JumpTextAccumulateScaleStep != 1913848805)
					{
						num = 21;
						continue;
					}
					goto IL_0342;
				case 153:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).CHAP0SelfTeamPresetID));
					goto IL_02ec;
				case 26:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).UIMinAspectRatioDen));
					goto IL_1364;
				case 107:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).DEFAULTSKIPTEXTID))))));
					goto IL_181a;
				case 6:
					if (((Cfg.Constant.CConstant)(this)).RoundTableAdvantageWeightPermyriad != 0)
					{
						num = 105;
						continue;
					}
					goto IL_14e2;
				case 7:
					if (((Cfg.Constant.CConstant)(this)).MEMORYCARDREPAIRUNITVALUE != 0)
					{
						num = 50;
						continue;
					}
					goto IL_166a;
				case 75:
					if (((Cfg.Constant.CConstant)(this)).PhoneScanRecognizeRatio != 1913848805)
					{
						num = 12;
						continue;
					}
					goto IL_0759;
				case 22:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).RoleSkillUnlock));
					goto IL_02c1;
				case 95:
					if (((Cfg.Constant.CConstant)(this)).RoleSkillUnlock != 0)
					{
						num = 22;
						continue;
					}
					goto IL_02c1;
				case 68:
					num2 += 6;
					goto IL_0fed;
				case 74:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).PhoneScanPressTime))));
					goto IL_04ce;
				case 38:
					if (((Cfg.Constant.CConstant)(this)).CHAP0SpecialEndEffect4.Length != 0)
					{
						num = 45;
						continue;
					}
					goto IL_1154;
				case 134:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).CHAP0ForceStopRound))));
					goto IL_0d52;
				case 130:
					num2 += 6;
					goto IL_1e79;
				case 98:
					if (((Cfg.Constant.CConstant)(this)).REJECTDELAY != 0)
					{
						num = 135;
						continue;
					}
					goto IL_151b;
				case 99:
					if (((Cfg.Constant.CConstant)(this)).DefaultUnlockGloryMemorySlotCount != 0)
					{
						num = 69;
						continue;
					}
					goto IL_1774;
				case 123:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).BubbleStoryBaseID))));
					goto IL_03fb;
				case 147:
					if (((Cfg.Constant.CConstant)(this)).CHAP0SpecialEndEffect3.Length != 0)
					{
						num = 70;
						continue;
					}
					goto IL_145f;
				case 5:
					if (((Cfg.Constant.CConstant)(this)).QTERoleSpeed != 1913848805)
					{
						num = 92;
						continue;
					}
					goto IL_0d19;
				case 10:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).NormalStoryBaseID))));
					goto IL_0fab;
				case 51:
					if (((Cfg.Constant.CConstant)(this)).NewBieScriptPosGenLiveIDCfg != 0)
					{
						num = 168;
						continue;
					}
					goto IL_1b15;
				case 14:
					num2 += 6;
					goto IL_032c;
				case 34:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).IAMFREERESUMINGWORK));
					goto IL_069d;
				case 129:
					num2 += 2 + CodedOutputStream.ComputeStringSize((string)(((Cfg.Constant.CConstant)(this)).GalgameRelationchangeValue));
					goto IL_16e7;
				case 87:
					if (((Cfg.Constant.CConstant)(this)).MAXMEMORYCARDCANSELECT != 0)
					{
						num = 35;
						continue;
					}
					goto IL_115f;
				case 145:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).ROOMSVRROOMLAST));
					goto IL_0b98;
				case 89:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).ASSISTMAXSKILLENERGY));
					goto IL_153c;
				case 108:
					if (((Cfg.Constant.CConstant)(this)).DefaultTextIDPressure != 0)
					{
						num = 71;
						continue;
					}
					goto IL_0528;
				case 40:
					if (((Cfg.Constant.CConstant)(this)).SkillTipsTime != 0)
					{
						num = 11;
						continue;
					}
					goto IL_136f;
				case 47:
					if (((Cfg.Constant.CConstant)(this)).BubbleStoryBaseID != 0)
					{
						num = 123;
						continue;
					}
					goto IL_03fb;
				case 154:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).NewbieLogic2))));
					goto IL_163c;
				case 69:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).DefaultUnlockGloryMemorySlotCount))));
					goto IL_1774;
				case 133:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).DELAYFINISHINSECONDS));
					goto IL_1c3a;
				case 44:
					if (((Cfg.Constant.CConstant)(this)).UnbeatableAPClose != 0)
					{
						num = 90;
						continue;
					}
					goto IL_180f;
				case 110:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).RoundTableSpecialDebtStrengthPermyriad));
					goto IL_1b57;
				case 21:
					num2 = ExprUtility.Add((num2), (6));
					goto IL_0342;
				case 113:
					num2 += ((RepeatedField<int>)(rOUNDAGAINSTSCR_)).CalculateSize((FieldCodec<int>)(_repeated_rOUNDAGAINSTSCR_codec));
					if (((Cfg.Constant.CConstant)(this)).QTERoleStart != 1913848805)
					{
						num = 130;
						continue;
					}
					goto IL_1e79;
				case 161:
					if (((Cfg.Constant.CConstant)(this)).CommissionMemoryCardGuaranteePoint != 0)
					{
						num = 2;
						continue;
					}
					goto IL_059f;
				case 150:
					if (((Cfg.Constant.CConstant)(this)).ChangeRoleEnd != 0)
					{
						num = 167;
						continue;
					}
					goto IL_15dc;
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).SC5))));
					goto IL_1795;
				case 72:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).AttrOverride));
					goto IL_1f0d;
				case 120:
					if (((Cfg.Constant.CConstant)(this)).NewBieMemoryCardScriptID != 0)
					{
						num = 101;
						continue;
					}
					goto IL_14ed;
				case 25:
					if (((Cfg.Constant.CConstant)(this)).ROOMSVRROOMLAST != 0)
					{
						num = 145;
						continue;
					}
					goto IL_0b98;
				case 90:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).UnbeatableAPClose));
					goto IL_180f;
				case 158:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).DormitoryInteractionWeight));
					goto IL_1526;
				case 169:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).DefaultTextIDFans))))));
					goto IL_11dc;
				case 86:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).ASSISTINITIALCURRENTSKILLENERGY));
					goto IL_1531;
				case 115:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).SC3))));
					goto IL_1720;
				case 93:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).RoundTableMinimumRetainedPermyriad));
					goto IL_0474;
				case 88:
					if (((Cfg.Constant.CConstant)(this)).NormalStoryBaseID != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0fab;
				case 4:
					if (((Cfg.Constant.CConstant)(this)).ASSISTMAXSKILLENERGY != 0)
					{
						num = 89;
						continue;
					}
					goto IL_153c;
				case 165:
					if (((Cfg.Constant.CConstant)(this)).RoundTableProbabilityK != 0)
					{
						num = 20;
						continue;
					}
					goto IL_0aeb;
				case 142:
					if (((Cfg.Constant.CConstant)(this)).PhoneStoryBaseID != 0)
					{
						num = 33;
						continue;
					}
					goto IL_16dc;
				case 92:
					num2 += 6;
					goto IL_0d19;
				case 33:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).PhoneStoryBaseID))));
					goto IL_16dc;
				case 109:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).SC2));
					goto IL_192c;
				case 148:
					if (((Cfg.Constant.CConstant)(this)).UIMaxAspectRatioNum != 0)
					{
						num = 149;
						continue;
					}
					goto IL_0d0e;
				case 111:
					if (((Cfg.Constant.CConstant)(this)).RoundTableSpecialDebtStrengthPermyriad != 0)
					{
						num = 110;
						continue;
					}
					goto IL_1b57;
				case 101:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).NewBieMemoryCardScriptID))));
					goto IL_14ed;
				case 50:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).MEMORYCARDREPAIRUNITVALUE))));
					goto IL_166a;
				case 42:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).CHAP0SHOWUI))));
					goto IL_1f02;
				case 11:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).SkillTipsTime))));
					goto IL_136f;
				case 37:
					if (((Cfg.Constant.CConstant)(this)).QTERoleTimeline != 0)
					{
						num = 125;
						continue;
					}
					goto IL_1a23;
				case 58:
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(scriptUnlockRedPoint_)).CalculateSize((FieldCodec<int>)(_repeated_scriptUnlockRedPoint_codec))));
					if (_unknownFields != null)
					{
						num = 19;
						continue;
					}
					break;
				case 17:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).DefaultTextIDRelationship));
					goto IL_0c44;
				case 32:
					if (((Cfg.Constant.CConstant)(this)).RoundTableCounterGrowthThreshold != 0)
					{
						num = 162;
						continue;
					}
					goto IL_1122;
				case 121:
					if (((Cfg.Constant.CConstant)(this)).NewBieScriptLockLiveScheduleID != 0)
					{
						num = 60;
						continue;
					}
					goto IL_15d1;
				case 66:
					if (((Cfg.Constant.CConstant)(this)).CHAP0SHOWTIPS != 0)
					{
						num = 54;
						continue;
					}
					goto IL_07f1;
				case 127:
					if (((Cfg.Constant.CConstant)(this)).DefaultTextIDPT != 0)
					{
						num = 124;
						continue;
					}
					goto IL_1610;
				case 156:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).SC4))));
					goto IL_06a8;
				case 63:
					if (((Cfg.Constant.CConstant)(this)).DefaultTextIDAddStatus != 0)
					{
						num = 65;
						continue;
					}
					goto IL_07a3;
				case 76:
					if (((Cfg.Constant.CConstant)(this)).SC5 != 0)
					{
						num = 0;
						continue;
					}
					goto IL_1795;
				case 3:
					if (((Cfg.Constant.CConstant)(this)).ASSISTINITIALCURRENTSKILLENERGY != 0)
					{
						num = 86;
						continue;
					}
					goto IL_1531;
				case 82:
					if (((Cfg.Constant.CConstant)(this)).DefaultTextIDRelationship != 0)
					{
						num = 17;
						continue;
					}
					goto IL_0c44;
				case 114:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).ASSISTCARDSTATUSID))));
					goto IL_1626;
				case 53:
					num2 += 2 + CodedOutputStream.ComputeStringSize((string)(((Cfg.Constant.CConstant)(this)).VtuberChallengeLivePerformUrl));
					goto IL_0f4a;
				case 122:
					if (((Cfg.Constant.CConstant)(this)).RoundTableMinimumRetainedPermyriad != 0)
					{
						num = 93;
						continue;
					}
					goto IL_0474;
				case 9:
					if (((Cfg.Constant.CConstant)(this)).UIMinAspectRatioDen != 0)
					{
						num = 26;
						continue;
					}
					goto IL_1364;
				case 85:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).NewbieLogic3));
					goto IL_0fa0;
				case 162:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).RoundTableCounterGrowthThreshold));
					goto IL_1122;
				case 136:
					if (((Cfg.Constant.CConstant)(this)).DefaultTextIDRemoveStatus != 0)
					{
						num = 27;
						continue;
					}
					goto IL_0a62;
				case 18:
					if (((Cfg.Constant.CConstant)(this)).GalgameRelationMaxValue != 0)
					{
						num = 61;
						continue;
					}
					goto IL_0e9c;
				case 140:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).SC1));
					goto IL_0f6b;
				case 2:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).CommissionMemoryCardGuaranteePoint))));
					goto IL_059f;
				case 39:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).FinalBossRewardThreshold))));
					goto IL_0bb8;
				case 36:
					if (((Cfg.Constant.CConstant)(this)).UIMaxAspectRatioDen != 0)
					{
						num = 64;
						continue;
					}
					goto IL_0d47;
				case 105:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).RoundTableAdvantageWeightPermyriad));
					goto IL_14e2;
				default:
					num2 = 0;
					if (((Cfg.Constant.CConstant)(this)).DELAYFINISHINSECONDS != 0)
					{
						num = 133;
						continue;
					}
					goto IL_1c3a;
				case 126:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).ROOMSVRDUGEONID))));
					goto IL_0b64;
				case 157:
					if (((Cfg.Constant.CConstant)(this)).CultivationSettlementDelay != 0)
					{
						num = 91;
						continue;
					}
					goto IL_04ae;
				case 27:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).DefaultTextIDRemoveStatus));
					goto IL_0a62;
				case 55:
					if (((Cfg.Constant.CConstant)(this)).ASSISTINITIALMAXSKILLENERGY != 0)
					{
						num = 56;
						continue;
					}
					goto IL_0a14;
				case 118:
					if (((Cfg.Constant.CConstant)(this)).CanIncreaseUnlockCount != 0)
					{
						num = 16;
						continue;
					}
					goto IL_0997;
				case 84:
					if (((Cfg.Constant.CConstant)(this)).AttrOverride != 0)
					{
						num = 72;
						continue;
					}
					goto IL_1f0d;
				case 117:
					if (((Cfg.Constant.CConstant)(this)).NewbieLogic2 != 0)
					{
						num = 154;
						continue;
					}
					goto IL_163c;
				case 160:
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(chessCardUpgradeCostPT_)).CalculateSize((FieldCodec<int>)(_repeated_chessCardUpgradeCostPT_codec))));
					if (((Cfg.Constant.CConstant)(this)).TeamAutoOpen != 0)
					{
						num = 166;
						continue;
					}
					goto IL_09a2;
				case 94:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).SC6));
					goto IL_02cc;
				case 70:
					num2 += 2 + CodedOutputStream.ComputeStringSize((string)(((Cfg.Constant.CConstant)(this)).CHAP0SpecialEndEffect3));
					goto IL_145f;
				case 73:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).PhoneScanWaitGuideTime));
					goto IL_1d4f;
				case 91:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).CultivationSettlementDelay));
					goto IL_04ae;
				case 167:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).ChangeRoleEnd));
					goto IL_15dc;
				case 112:
					if (((Cfg.Constant.CConstant)(this)).SC2 != 0)
					{
						num = 109;
						continue;
					}
					goto IL_192c;
				case 135:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).REJECTDELAY))));
					goto IL_151b;
				case 71:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).DefaultTextIDPressure))));
					goto IL_0528;
				case 49:
					if (((Cfg.Constant.CConstant)(this)).DefaultTextIDFans != 0)
					{
						num = 169;
						continue;
					}
					goto IL_11dc;
				case 59:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).UIMinAspectRatioNum));
					goto IL_1c0e;
				case 139:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).NewBieScriptID));
					goto IL_1359;
				case 35:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).MAXMEMORYCARDCANSELECT));
					goto IL_115f;
				case 166:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).TeamAutoOpen));
					goto IL_09a2;
				case 64:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).UIMaxAspectRatioDen))))));
					goto IL_0d47;
				case 164:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).MEMORYCARDSTATUSID));
					goto IL_173d;
				case 61:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).GalgameRelationMaxValue))))));
					goto IL_0e9c;
				case 152:
					if (((Cfg.Constant.CConstant)(this)).UnlockChessCardUpgradeShopLevel != 0)
					{
						num = 29;
						continue;
					}
					goto IL_1a4f;
				case 137:
					if (((Cfg.Constant.CConstant)(this)).PhoneScanPressTime != 0)
					{
						num = 74;
						continue;
					}
					goto IL_04ce;
				case 41:
					if (((Cfg.Constant.CConstant)(this)).VtuberChallengeQuestUrl.Length != 0)
					{
						num = 106;
						continue;
					}
					goto IL_1a18;
				case 60:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).NewBieScriptLockLiveScheduleID))));
					goto IL_15d1;
				case 125:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).QTERoleTimeline));
					goto IL_1a23;
				case 102:
					if (((Cfg.Constant.CConstant)(this)).CHAP0SpecialEndEffect2.Length != 0)
					{
						num = 77;
						continue;
					}
					goto IL_1406;
				case 45:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeStringSize((string)(((Cfg.Constant.CConstant)(this)).CHAP0SpecialEndEffect4))));
					goto IL_1154;
				case 81:
					if (((Cfg.Constant.CConstant)(this)).NewbieLogic1 != 0)
					{
						num = 96;
						continue;
					}
					goto IL_16a3;
				case 78:
					if (((Cfg.Constant.CConstant)(this)).DormitoryInteractionWeight != 0)
					{
						num = 158;
						continue;
					}
					goto IL_1526;
				case 28:
					if (((Cfg.Constant.CConstant)(this)).CHAP0ForceStopRound != 0)
					{
						num = 134;
						continue;
					}
					goto IL_0d52;
				case 19:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 141:
					if (((Cfg.Constant.CConstant)(this)).SC6 != 0)
					{
						num = 94;
						continue;
					}
					goto IL_02cc;
				case 143:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).CHAP0DungeonID));
					goto IL_0594;
				case 138:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).AttrBoostGrowthRatio))));
					goto IL_0cd9;
				case 56:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).ASSISTINITIALMAXSKILLENERGY))))));
					goto IL_0a14;
				case 149:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).UIMaxAspectRatioNum));
					goto IL_0d0e;
				case 128:
					if (((Cfg.Constant.CConstant)(this)).DEFAULTSKIPTEXTID != 0)
					{
						num = 107;
						continue;
					}
					goto IL_181a;
				case 77:
					num2 += 2 + CodedOutputStream.ComputeStringSize((string)(((Cfg.Constant.CConstant)(this)).CHAP0SpecialEndEffect2));
					goto IL_1406;
				case 132:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeStringSize((string)(((Cfg.Constant.CConstant)(this)).CHAP0SpecialEndEffect1))))));
					goto IL_0a34;
				case 16:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).CanIncreaseUnlockCount))));
					goto IL_0997;
				case 29:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).UnlockChessCardUpgradeShopLevel));
					goto IL_1a4f;
				case 144:
					if (((Cfg.Constant.CConstant)(this)).IAMFREERESUMINGWORK != 0)
					{
						num = 34;
						continue;
					}
					goto IL_069d;
				case 170:
					if (((Cfg.Constant.CConstant)(this)).AttrBoostGrowthRatio != 0)
					{
						num = 138;
						continue;
					}
					goto IL_0cd9;
				case 12:
					num2 = ExprUtility.Add((num2), (6));
					goto IL_0759;
				case 23:
					if (((Cfg.Constant.CConstant)(this)).QTERoleLoop != 1913848805)
					{
						num = 80;
						continue;
					}
					goto IL_1ef7;
				case 46:
					if (((Cfg.Constant.CConstant)(this)).GalgameRelationchangeValue.Length != 0)
					{
						num = 129;
						continue;
					}
					goto IL_16e7;
				case 97:
					if (((Cfg.Constant.CConstant)(this)).CHAP0SelfTeamPresetID != 0)
					{
						num = 153;
						continue;
					}
					goto IL_02ec;
				case 146:
					if (((Cfg.Constant.CConstant)(this)).NewbieLogic3 != 0)
					{
						num = 85;
						continue;
					}
					goto IL_0fa0;
				case 151:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).MAXCHARACTERUNLOCKSFORBEGINNERS))));
					goto IL_07ae;
				case 13:
					if (((Cfg.Constant.CConstant)(this)).ROOMSVRDUGEONID != 0)
					{
						num = 126;
						continue;
					}
					goto IL_0b64;
				case 104:
					if (((Cfg.Constant.CConstant)(this)).RoundTableSpecialCapPermyriad != 0)
					{
						num = 57;
						continue;
					}
					goto IL_1894;
				case 106:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeStringSize((string)(((Cfg.Constant.CConstant)(this)).VtuberChallengeQuestUrl))))));
					goto IL_1a18;
				case 67:
					if (((Cfg.Constant.CConstant)(this)).CHAP0SHOWUI != 0)
					{
						num = 42;
						continue;
					}
					goto IL_1f02;
				case 168:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Constant.CConstant)(this)).NewBieScriptPosGenLiveIDCfg));
					goto IL_1b15;
				case 171:
					if (((Cfg.Constant.CConstant)(this)).NewBieScriptID != 0)
					{
						num = 139;
						continue;
					}
					goto IL_1359;
				case 119:
					{
						if (((Cfg.Constant.CConstant)(this)).CHAP0SpecialEndEffect1.Length != 0)
						{
							num = 132;
							continue;
						}
						goto IL_0a34;
					}
					IL_04ce:
					num = 152;
					continue;
					IL_02c1:
					num = 88;
					continue;
					IL_1894:
					num = 122;
					continue;
					IL_0759:
					num = 137;
					continue;
					IL_0a34:
					num = 102;
					continue;
					IL_0bb8:
					num = 15;
					continue;
					IL_0cd9:
					num = 161;
					continue;
					IL_166a:
					num = 25;
					continue;
					IL_14e2:
					num = 32;
					continue;
					IL_1406:
					num = 147;
					continue;
					IL_181a:
					num = 157;
					continue;
					IL_1a18:
					num = 18;
					continue;
					IL_1364:
					num = 148;
					continue;
					IL_1a4f:
					num = 160;
					continue;
					IL_1359:
					num = 121;
					continue;
					IL_02ec:
					num = 163;
					continue;
					IL_02cc:
					num = 67;
					continue;
					IL_09a2:
					num = 171;
					continue;
					IL_0342:
					num = 8;
					continue;
					IL_0997:
					num = 81;
					continue;
					IL_0a14:
					num = 3;
					continue;
					IL_17a0:
					num = 28;
					continue;
					IL_04ae:
					num = 113;
					continue;
					IL_0b64:
					num = 5;
					continue;
					IL_0594:
					num = 119;
					continue;
					IL_0d47:
					num = 79;
					continue;
					IL_0aeb:
					num = 104;
					continue;
					IL_0e9c:
					num = 120;
					continue;
					IL_0a62:
					num = 49;
					continue;
					IL_0fa0:
					num = 44;
					continue;
					IL_0f6b:
					num = 112;
					continue;
					IL_16a3:
					num = 117;
					continue;
					IL_07ae:
					num = 62;
					continue;
					IL_0f4a:
					num = 41;
					continue;
					IL_15d1:
					num = 51;
					continue;
					IL_0aab:
					num = 111;
					continue;
					IL_1122:
					num = 131;
					continue;
					IL_0c44:
					num = 63;
					continue;
					IL_06a8:
					num = 76;
					continue;
					IL_1a23:
					num = 99;
					continue;
					IL_1f02:
					num = 66;
					continue;
					IL_1ef7:
					num = 83;
					continue;
					IL_0d0e:
					num = 36;
					continue;
					IL_192c:
					num = 24;
					continue;
					IL_16dc:
					num = 84;
					continue;
					IL_1d4f:
					num = 108;
					continue;
					IL_07a3:
					num = 136;
					continue;
					IL_0474:
					num = 6;
					continue;
					IL_1531:
					num = 4;
					continue;
					IL_11dc:
					num = 127;
					continue;
					IL_1526:
					num = 75;
					continue;
					IL_1c0e:
					num = 9;
					continue;
					IL_14ed:
					num = 100;
					continue;
					IL_1f0d:
					num = 7;
					continue;
					IL_1795:
					num = 141;
					continue;
					IL_15dc:
					num = 95;
					continue;
					IL_173d:
					num = 98;
					continue;
					IL_059f:
					num = 78;
					continue;
					IL_1b57:
					num = 170;
					continue;
					IL_07f1:
					num = 87;
					continue;
					IL_180f:
					num = 103;
					continue;
					IL_1c3a:
					num = 55;
					continue;
					IL_163c:
					num = 146;
					continue;
					IL_0fed:
					num = 150;
					continue;
					IL_136f:
					num = 155;
					continue;
					IL_0528:
					num = 82;
					continue;
					IL_153c:
					num = 116;
					continue;
					IL_0b98:
					num = 13;
					continue;
					IL_1626:
					num = 30;
					continue;
					IL_115f:
					num = 48;
					continue;
					IL_16e7:
					num = 118;
					continue;
					IL_069d:
					num = 97;
					continue;
					IL_1b15:
					num = 40;
					continue;
					IL_0fab:
					num = 47;
					continue;
					IL_1610:
					num = 46;
					continue;
					IL_0d19:
					num = 37;
					continue;
					IL_1720:
					num = 43;
					continue;
					IL_145f:
					num = 38;
					continue;
					IL_03fb:
					num = 142;
					continue;
					IL_1774:
					num = 165;
					continue;
					IL_151b:
					num = 144;
					continue;
					IL_1e79:
					num = 23;
					continue;
					IL_0d52:
					num = 128;
					continue;
					IL_032c:
					num = 58;
					continue;
					IL_1154:
					num = 52;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CConstant other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1055_default;
			__obf_state_1055_22:
				((Cfg.Constant.CConstant)(this)).NewBieScriptID = (((Cfg.Constant.CConstant)(other)).NewBieScriptID);
				goto IL_1833;
			__obf_state_1055_134:
				if (((Cfg.Constant.CConstant)(other)).NewBieMemoryCardScriptID != 0)
				{
					goto __obf_state_1055_162;
				}
				goto IL_0a63;
			__obf_state_1055_103:
				((RepeatedField<bool>)(cHAR0TeamTipsEffect_)).Add((IEnumerable<bool>)(other.cHAR0TeamTipsEffect_));
				((RepeatedField<bool>)(cHAR0BoardTipsEffect_)).Add((IEnumerable<bool>)(other.cHAR0BoardTipsEffect_));
				if (((Cfg.Constant.CConstant)(other)).CHAR0StartTipsEffect)
				{
					goto __obf_state_1055_8;
				}
				goto IL_1864;
			__obf_state_1055_140:
				((Cfg.Constant.CConstant)(this)).GalgameRelationchangeValue = (string)(((Cfg.Constant.CConstant)(other)).GalgameRelationchangeValue);
				goto IL_083d;
			__obf_state_1055_121:
				((Cfg.Constant.CConstant)(this)).JumpTextAccumulateScaleStep = (((Cfg.Constant.CConstant)(other)).JumpTextAccumulateScaleStep);
				goto IL_1771;
			__obf_state_1055_149:
				if (((Cfg.Constant.CConstant)(other)).DefaultTextIDPressure != 0)
				{
					goto __obf_state_1055_62;
				}
				goto IL_19d8;
			__obf_state_1055_147:
				((Cfg.Constant.CConstant)(this)).DefaultTextIDRemoveStatus = (((Cfg.Constant.CConstant)(other)).DefaultTextIDRemoveStatus);
				goto IL_0a0c;
			__obf_state_1055_73:
				if (((Cfg.Constant.CConstant)(other)).MAXCHARACTERUNLOCKSFORBEGINNERS != 0)
				{
					goto __obf_state_1055_129;
				}
				goto IL_0cd4;
			__obf_state_1055_19:
				if (((Cfg.Constant.CConstant)(other)).RoundTableSuppressionSoftnessPermyriad != 0)
				{
					goto __obf_state_1055_117;
				}
				goto IL_0e40;
			__obf_state_1055_106:
				((Cfg.Constant.CConstant)(this)).SC5 = (((Cfg.Constant.CConstant)(other)).SC5);
				goto IL_15da;
			__obf_state_1055_97:
				((Cfg.Constant.CConstant)(this)).DefaultUnlockGloryMemorySlotCount = (((Cfg.Constant.CConstant)(other)).DefaultUnlockGloryMemorySlotCount);
				goto IL_1222;
			__obf_state_1055_101:
				((Cfg.Constant.CConstant)(this)).RoleSkillUnlock = (((Cfg.Constant.CConstant)(other)).RoleSkillUnlock);
				goto IL_1730;
			__obf_state_1055_146:
				((Cfg.Constant.CConstant)(this)).DefaultTextIDFans = (((Cfg.Constant.CConstant)(other)).DefaultTextIDFans);
				goto IL_1101;
			__obf_state_1055_80:
				if (((Cfg.Constant.CConstant)(other)).ASSISTINITIALCURRENTSKILLENERGY != 0)
				{
					goto __obf_state_1055_85;
				}
				goto IL_162b;
			__obf_state_1055_124:
				if (((Cfg.Constant.CConstant)(other)).PhoneScanRecognizeRatio != 1913848805)
				{
					goto __obf_state_1055_139;
				}
				goto IL_1167;
			__obf_state_1055_0:
				((Cfg.Constant.CConstant)(this)).GalgameRelationMaxValue = (((Cfg.Constant.CConstant)(other)).GalgameRelationMaxValue);
				goto IL_0d1b;
			__obf_state_1055_122:
				if (((Cfg.Constant.CConstant)(other)).SC5 != 0)
				{
					goto __obf_state_1055_106;
				}
				goto IL_15da;
			__obf_state_1055_166:
				((Cfg.Constant.CConstant)(this)).ChangeRoleEnd = (((Cfg.Constant.CConstant)(other)).ChangeRoleEnd);
				goto IL_1947;
			__obf_state_1055_30:
				if (((Cfg.Constant.CConstant)(other)).REJECTDELAY != 0)
				{
					goto __obf_state_1055_118;
				}
				goto IL_0c98;
			__obf_state_1055_21:
				if (((Cfg.Constant.CConstant)(other)).CHAP0ForceStopRound != 0)
				{
					goto __obf_state_1055_50;
				}
				goto IL_1217;
			__obf_state_1055_79:
				if (((Cfg.Constant.CConstant)(other)).RoundTableCounterGrowthThreshold != 0)
				{
					goto __obf_state_1055_78;
				}
				goto IL_093d;
			__obf_state_1055_56:
				((Cfg.Constant.CConstant)(this)).ASSISTCARDSTATUSID = (((Cfg.Constant.CConstant)(other)).ASSISTCARDSTATUSID);
				goto IL_139a;
			__obf_state_1055_119:
				if (((Cfg.Constant.CConstant)(other)).PhoneScanWaitGuideTime != 0)
				{
					goto __obf_state_1055_91;
				}
				goto IL_12f0;
			__obf_state_1055_104:
				if (((Cfg.Constant.CConstant)(other)).UIMinAspectRatioNum != 0)
				{
					goto __obf_state_1055_74;
				}
				goto IL_0b8a;
			__obf_state_1055_70:
				if (((Cfg.Constant.CConstant)(other)).RoleSkillUnlock != 0)
				{
					goto __obf_state_1055_101;
				}
				goto IL_1730;
			__obf_state_1055_31:
				if (((Cfg.Constant.CConstant)(other)).SC2 != 0)
				{
					goto __obf_state_1055_152;
				}
				goto IL_06b4;
			__obf_state_1055_54:
				if (((Cfg.Constant.CConstant)(other)).QTERoleEnd != 1913848805)
				{
					goto __obf_state_1055_163;
				}
				goto IL_1014;
			__obf_state_1055_17:
				if (((Cfg.Constant.CConstant)(other)).SC3 != 0)
				{
					goto __obf_state_1055_28;
				}
				goto IL_0f1c;
			__obf_state_1055_87:
				if (((Cfg.Constant.CConstant)(other)).CultivationSettlementDelay != 0)
				{
					goto __obf_state_1055_44;
				}
				goto IL_1151;
			__obf_state_1055_57:
				((Cfg.Constant.CConstant)(this)).NewBieScriptLockLiveScheduleID = (((Cfg.Constant.CConstant)(other)).NewBieScriptLockLiveScheduleID);
				goto IL_16c8;
			__obf_state_1055_68:
				if (((Cfg.Constant.CConstant)(other)).CHAP0SHOWTIPS != 0)
				{
					goto __obf_state_1055_23;
				}
				goto IL_1318;
			__obf_state_1055_7:
				if (((Cfg.Constant.CConstant)(other)).BubbleStoryBaseID != 0)
				{
					goto __obf_state_1055_39;
				}
				goto IL_13f6;
			__obf_state_1055_111:
				((Cfg.Constant.CConstant)(this)).QTERoleTimeline = (((Cfg.Constant.CConstant)(other)).QTERoleTimeline);
				goto IL_0b95;
			__obf_state_1055_64:
				if (((Cfg.Constant.CConstant)(other)).DefaultTextIDAddStatus != 0)
				{
					goto __obf_state_1055_169;
				}
				goto IL_0879;
			__obf_state_1055_59:
				if (((Cfg.Constant.CConstant)(other)).RoundTableSpecialDebtStrengthPermyriad != 0)
				{
					goto __obf_state_1055_15;
				}
				goto IL_0765;
			__obf_state_1055_6:
				((Cfg.Constant.CConstant)(this)).NewBieScriptPosGenLiveIDCfg = (((Cfg.Constant.CConstant)(other)).NewBieScriptPosGenLiveIDCfg);
				goto IL_064e;
			__obf_state_1055_12:
				if (((Cfg.Constant.CConstant)(other)).CHAP0SpecialEndEffect4.Length != 0)
				{
					goto __obf_state_1055_35;
				}
				goto IL_0608;
			__obf_state_1055_35:
				((Cfg.Constant.CConstant)(this)).CHAP0SpecialEndEffect4 = (string)(((Cfg.Constant.CConstant)(other)).CHAP0SpecialEndEffect4);
				goto IL_0608;
			__obf_state_1055_26:
				if (((Cfg.Constant.CConstant)(other)).JumpTextAccumulateScaleStep != 1913848805)
				{
					goto __obf_state_1055_121;
				}
				goto IL_1771;
			__obf_state_1055_156:
				if (((Cfg.Constant.CConstant)(other)).DEFAULTSKIPTEXTID != 0)
				{
					goto __obf_state_1055_161;
				}
				goto IL_0b2f;
			__obf_state_1055_144:
				if (((Cfg.Constant.CConstant)(other)).NewBieScriptPosGenLiveIDCfg != 0)
				{
					goto __obf_state_1055_6;
				}
				goto IL_064e;
			__obf_state_1055_76:
				if (((Cfg.Constant.CConstant)(other)).CHAP0SHOWUI != 0)
				{
					goto __obf_state_1055_109;
				}
				goto IL_08bc;
			__obf_state_1055_136:
				if (((Cfg.Constant.CConstant)(other)).DefaultTextIDRemoveStatus != 0)
				{
					goto __obf_state_1055_147;
				}
				goto IL_0a0c;
			__obf_state_1055_2:
				((Cfg.Constant.CConstant)(this)).SC4 = (((Cfg.Constant.CConstant)(other)).SC4);
				goto IL_138f;
			__obf_state_1055_36:
				((Cfg.Constant.CConstant)(this)).QTERoleSpeed = (((Cfg.Constant.CConstant)(other)).QTERoleSpeed);
				goto IL_08ed;
			__obf_state_1055_50:
				((Cfg.Constant.CConstant)(this)).CHAP0ForceStopRound = (((Cfg.Constant.CConstant)(other)).CHAP0ForceStopRound);
				goto IL_1217;
			__obf_state_1055_133:
				if (((Cfg.Constant.CConstant)(other)).ASSISTINITIALMAXSKILLENERGY != 0)
				{
					goto __obf_state_1055_168;
				}
				goto IL_0c2a;
			__obf_state_1055_109:
				((Cfg.Constant.CConstant)(this)).CHAP0SHOWUI = (((Cfg.Constant.CConstant)(other)).CHAP0SHOWUI);
				goto IL_08bc;
			__obf_state_1055_13:
				((Cfg.Constant.CConstant)(this)).FinalBossRewardThreshold = (((Cfg.Constant.CConstant)(other)).FinalBossRewardThreshold);
				goto IL_17d8;
			__obf_state_1055_123:
				if (((Cfg.Constant.CConstant)(other)).PhoneScanPressTime != 0)
				{
					goto __obf_state_1055_63;
				}
				goto IL_0c75;
			__obf_state_1055_151:
				if (((Cfg.Constant.CConstant)(other)).SC6 != 0)
				{
					goto __obf_state_1055_41;
				}
				goto IL_0fcf;
			__obf_state_1055_67:
				((Cfg.Constant.CConstant)(this)).IAMFREERESUMINGWORK = (((Cfg.Constant.CConstant)(other)).IAMFREERESUMINGWORK);
				goto IL_0a79;
			__obf_state_1055_51:
				if (((Cfg.Constant.CConstant)(other)).ROOMSVRROOMLAST != 0)
				{
					goto __obf_state_1055_20;
				}
				goto IL_0d31;
			__obf_state_1055_62:
				((Cfg.Constant.CConstant)(this)).DefaultTextIDPressure = (((Cfg.Constant.CConstant)(other)).DefaultTextIDPressure);
				goto IL_19d8;
			__obf_state_1055_69:
				if (((Cfg.Constant.CConstant)(other)).MAXMEMORYCARDCANSELECT != 0)
				{
					goto __obf_state_1055_3;
				}
				goto IL_098e;
			__obf_state_1055_159:
				((Cfg.Constant.CConstant)(this)).ASSISTMAXSKILLENERGY = (((Cfg.Constant.CConstant)(other)).ASSISTMAXSKILLENERGY);
				goto IL_075a;
			__obf_state_1055_137:
				if (((Cfg.Constant.CConstant)(other)).FinalBossRewardThreshold != 0)
				{
					goto __obf_state_1055_13;
				}
				goto IL_17d8;
			__obf_state_1055_52:
				((Cfg.Constant.CConstant)(this)).QTERoleLoop = (((Cfg.Constant.CConstant)(other)).QTERoleLoop);
				goto IL_0ed1;
			__obf_state_1055_169:
				((Cfg.Constant.CConstant)(this)).DefaultTextIDAddStatus = (((Cfg.Constant.CConstant)(other)).DefaultTextIDAddStatus);
				goto IL_0879;
			__obf_state_1055_118:
				((Cfg.Constant.CConstant)(this)).REJECTDELAY = (((Cfg.Constant.CConstant)(other)).REJECTDELAY);
				goto IL_0c98;
			__obf_state_1055_4:
				((Cfg.Constant.CConstant)(this)).CHAP0SelfTeamPresetID = (((Cfg.Constant.CConstant)(other)).CHAP0SelfTeamPresetID);
				goto IL_101f;
			__obf_state_1055_84:
				if (((Cfg.Constant.CConstant)(other)).VtuberChallengeLivePerformUrl.Length != 0)
				{
					goto __obf_state_1055_107;
				}
				goto IL_0a17;
			__obf_state_1055_9:
				((Cfg.Constant.CConstant)(this)).NewbieLogic2 = (((Cfg.Constant.CConstant)(other)).NewbieLogic2);
				goto IL_0ca3;
			__obf_state_1055_1:
				((Cfg.Constant.CConstant)(this)).NewbieLogic1 = (((Cfg.Constant.CConstant)(other)).NewbieLogic1);
				goto IL_08c7;
			__obf_state_1055_16:
				if (((Cfg.Constant.CConstant)(other)).ROOMSVRDUGEONID != 0)
				{
					goto __obf_state_1055_135;
				}
				goto IL_1593;
			__obf_state_1055_42:
				if (((Cfg.Constant.CConstant)(other)).CHAP0DungeonID != 0)
				{
					goto __obf_state_1055_96;
				}
				goto IL_0948;
			__obf_state_1055_142:
				if (((Cfg.Constant.CConstant)(other)).DefaultTextIDPT != 0)
				{
					goto __obf_state_1055_46;
				}
				goto IL_12c5;
			__obf_state_1055_113:
				if (((Cfg.Constant.CConstant)(other)).QTERoleLoop != 1913848805)
				{
					goto __obf_state_1055_52;
				}
				goto IL_0ed1;
			__obf_state_1055_120:
				((Cfg.Constant.CConstant)(this)).RoundTableSpecialCapPermyriad = (((Cfg.Constant.CConstant)(other)).RoundTableSpecialCapPermyriad);
				goto IL_0be9;
			__obf_state_1055_38:
				((Cfg.Constant.CConstant)(this)).DormitoryInteractionWeight = (((Cfg.Constant.CConstant)(other)).DormitoryInteractionWeight);
				goto IL_0d26;
			__obf_state_1055_78:
				((Cfg.Constant.CConstant)(this)).RoundTableCounterGrowthThreshold = (((Cfg.Constant.CConstant)(other)).RoundTableCounterGrowthThreshold);
				goto IL_093d;
			__obf_state_1055_110:
				((Cfg.Constant.CConstant)(this)).JumpTextAccumulateScaleMax = (((Cfg.Constant.CConstant)(other)).JumpTextAccumulateScaleMax);
				goto IL_1828;
			__obf_state_1055_138:
				if (((Cfg.Constant.CConstant)(other)).GalgameRelationchangeValue.Length != 0)
				{
					goto __obf_state_1055_140;
				}
				goto IL_083d;
			__obf_state_1055_66:
				((Cfg.Constant.CConstant)(this)).UIMaxAspectRatioNum = (((Cfg.Constant.CConstant)(other)).UIMaxAspectRatioNum);
				goto IL_0659;
			__obf_state_1055_71:
				((Cfg.Constant.CConstant)(this)).UnlockChessCardUpgradeShopLevel = (((Cfg.Constant.CConstant)(other)).UnlockChessCardUpgradeShopLevel);
				goto IL_0d05;
			__obf_state_1055_162:
				((Cfg.Constant.CConstant)(this)).NewBieMemoryCardScriptID = (((Cfg.Constant.CConstant)(other)).NewBieMemoryCardScriptID);
				goto IL_0a63;
			__obf_state_1055_107:
				((Cfg.Constant.CConstant)(this)).VtuberChallengeLivePerformUrl = (string)(((Cfg.Constant.CConstant)(other)).VtuberChallengeLivePerformUrl);
				goto IL_0a17;
			__obf_state_1055_126:
				if (((Cfg.Constant.CConstant)(other)).NewBieScriptID != 0)
				{
					goto __obf_state_1055_22;
				}
				goto IL_1833;
			__obf_state_1055_150:
				if (((Cfg.Constant.CConstant)(other)).SC4 != 0)
				{
					goto __obf_state_1055_2;
				}
				goto IL_138f;
			__obf_state_1055_33:
				((Cfg.Constant.CConstant)(this)).UIMaxAspectRatioDen = (((Cfg.Constant.CConstant)(other)).UIMaxAspectRatioDen);
				goto IL_03b5;
			__obf_state_1055_85:
				((Cfg.Constant.CConstant)(this)).ASSISTINITIALCURRENTSKILLENERGY = (((Cfg.Constant.CConstant)(other)).ASSISTINITIALCURRENTSKILLENERGY);
				goto IL_162b;
			__obf_state_1055_168:
				((Cfg.Constant.CConstant)(this)).ASSISTINITIALMAXSKILLENERGY = (((Cfg.Constant.CConstant)(other)).ASSISTINITIALMAXSKILLENERGY);
				goto IL_0c2a;
			__obf_state_1055_145:
				((Cfg.Constant.CConstant)(this)).RoundTableMinimumRetainedPermyriad = (((Cfg.Constant.CConstant)(other)).RoundTableMinimumRetainedPermyriad);
				goto IL_1201;
			__obf_state_1055_55:
				if (((Cfg.Constant.CConstant)(other)).CHAP0SpecialEndEffect3.Length != 0)
				{
					goto __obf_state_1055_58;
				}
				goto IL_19a3;
			__obf_state_1055_163:
				((Cfg.Constant.CConstant)(this)).QTERoleEnd = (((Cfg.Constant.CConstant)(other)).QTERoleEnd);
				goto IL_1014;
			__obf_state_1055_141:
				if (((Cfg.Constant.CConstant)(other)).PhoneStoryBaseID != 0)
				{
					goto __obf_state_1055_93;
				}
				goto IL_102a;
			__obf_state_1055_127:
				((Cfg.Constant.CConstant)(this)).SC1 = (((Cfg.Constant.CConstant)(other)).SC1);
				goto IL_183e;
			__obf_state_1055_53:
				((Cfg.Constant.CConstant)(this)).UIMinAspectRatioDen = (((Cfg.Constant.CConstant)(other)).UIMinAspectRatioDen);
				goto IL_132e;
			__obf_state_1055_102:
				if (((Cfg.Constant.CConstant)(other)).CHAP0SpecialEndEffect2.Length != 0)
				{
					goto __obf_state_1055_148;
				}
				goto IL_1931;
			__obf_state_1055_86:
				((Cfg.Constant.CConstant)(this)).NewbieLogic3 = (((Cfg.Constant.CConstant)(other)).NewbieLogic3);
				goto IL_143d;
			__obf_state_1055_18:
				if (((Cfg.Constant.CConstant)(other)).RoundTableSpecialCapPermyriad != 0)
				{
					goto __obf_state_1055_120;
				}
				goto IL_0be9;
			__obf_state_1055_167:
				if (((Cfg.Constant.CConstant)(other)).RoundTableProbabilityK != 0)
				{
					goto __obf_state_1055_95;
				}
				goto IL_0e96;
			__obf_state_1055_41:
				((Cfg.Constant.CConstant)(this)).SC6 = (((Cfg.Constant.CConstant)(other)).SC6);
				goto IL_0fcf;
			__obf_state_1055_75:
				((Cfg.Constant.CConstant)(this)).VtuberChallengeQuestUrl = (string)(((Cfg.Constant.CConstant)(other)).VtuberChallengeQuestUrl);
				goto IL_12ba;
			__obf_state_1055_25:
				if (((Cfg.Constant.CConstant)(other)).SC1 != 0)
				{
					goto __obf_state_1055_127;
				}
				goto IL_183e;
			__obf_state_1055_65:
				((Cfg.Constant.CConstant)(this)).RoundTableAdvantageWeightPermyriad = (((Cfg.Constant.CConstant)(other)).RoundTableAdvantageWeightPermyriad);
				goto IL_0584;
			__obf_state_1055_5:
				if (((Cfg.Constant.CConstant)(other)).VtuberChallengeQuestUrl.Length != 0)
				{
					goto __obf_state_1055_75;
				}
				goto IL_12ba;
			__obf_state_1055_170:
				if (((Cfg.Constant.CConstant)(other)).RoundTableMinimumRetainedPermyriad != 0)
				{
					goto __obf_state_1055_145;
				}
				goto IL_1201;
			__obf_state_1055_155:
				if (((Cfg.Constant.CConstant)(other)).JumpTextAccumulateScaleMax != 1913848805)
				{
					goto __obf_state_1055_110;
				}
				goto IL_1828;
			__obf_state_1055_23:
				((Cfg.Constant.CConstant)(this)).CHAP0SHOWTIPS = (((Cfg.Constant.CConstant)(other)).CHAP0SHOWTIPS);
				goto IL_1318;
			__obf_state_1055_117:
				((Cfg.Constant.CConstant)(this)).RoundTableSuppressionSoftnessPermyriad = (((Cfg.Constant.CConstant)(other)).RoundTableSuppressionSoftnessPermyriad);
				goto IL_0e40;
			__obf_state_1055_29:
				((Cfg.Constant.CConstant)(this)).CHAP0SpecialEndEffect1 = (string)(((Cfg.Constant.CConstant)(other)).CHAP0SpecialEndEffect1);
				goto IL_10c9;
			__obf_state_1055_94:
				if (((Cfg.Constant.CConstant)(other)).MEMORYCARDREPAIRUNITVALUE != 0)
				{
					goto __obf_state_1055_61;
				}
				goto IL_10b3;
			__obf_state_1055_152:
				((Cfg.Constant.CConstant)(this)).SC2 = (((Cfg.Constant.CConstant)(other)).SC2);
				goto IL_06b4;
			__obf_state_1055_160:
				if (((Cfg.Constant.CConstant)(other)).UIMaxAspectRatioDen != 0)
				{
					goto __obf_state_1055_33;
				}
				goto IL_03b5;
			__obf_state_1055_37:
				if (((Cfg.Constant.CConstant)(other)).UIMaxAspectRatioNum != 0)
				{
					goto __obf_state_1055_66;
				}
				goto IL_0659;
			__obf_state_1055_131:
				((Cfg.Constant.CConstant)(this)).CanIncreaseUnlockCount = (((Cfg.Constant.CConstant)(other)).CanIncreaseUnlockCount);
				goto IL_18bb;
			__obf_state_1055_92:
				if (((Cfg.Constant.CConstant)(other)).SkillTipsTime != 0)
				{
					goto __obf_state_1055_153;
				}
				goto IL_19f8;
			__obf_state_1055_20:
				((Cfg.Constant.CConstant)(this)).ROOMSVRROOMLAST = (((Cfg.Constant.CConstant)(other)).ROOMSVRROOMLAST);
				goto IL_0d31;
			__obf_state_1055_11:
				if (((Cfg.Constant.CConstant)(other)).QTERoleTimeline != 0)
				{
					goto __obf_state_1055_111;
				}
				goto IL_0b95;
			__obf_state_1055_28:
				((Cfg.Constant.CConstant)(this)).SC3 = (((Cfg.Constant.CConstant)(other)).SC3);
				goto IL_0f1c;
			__obf_state_1055_128:
				if (((Cfg.Constant.CConstant)(other)).AttrBoostGrowthRatio != 0)
				{
					goto __obf_state_1055_125;
				}
				goto IL_0308;
			__obf_state_1055_48:
				if (((Cfg.Constant.CConstant)(other)).QTERoleSpeed != 1913848805)
				{
					goto __obf_state_1055_36;
				}
				goto IL_08ed;
			__obf_state_1055_74:
				((Cfg.Constant.CConstant)(this)).UIMinAspectRatioNum = (((Cfg.Constant.CConstant)(other)).UIMinAspectRatioNum);
				goto IL_0b8a;
			__obf_state_1055_45:
				if (((Cfg.Constant.CConstant)(other)).ChangeRoleEnd != 0)
				{
					goto __obf_state_1055_166;
				}
				goto IL_1947;
			__obf_state_1055_34:
				((Cfg.Constant.CConstant)(this)).NormalStoryBaseID = (((Cfg.Constant.CConstant)(other)).NormalStoryBaseID);
				goto IL_071e;
			__obf_state_1055_130:
				if (((Cfg.Constant.CConstant)(other)).UnbeatableAPClose != 0)
				{
					goto __obf_state_1055_90;
				}
				goto IL_0e04;
			__obf_state_1055_98:
				if (((Cfg.Constant.CConstant)(other)).MEMORYCARDSTATUSID != 0)
				{
					goto __obf_state_1055_164;
				}
				goto IL_0734;
			__obf_state_1055_90:
				((Cfg.Constant.CConstant)(this)).UnbeatableAPClose = (((Cfg.Constant.CConstant)(other)).UnbeatableAPClose);
				goto IL_0e04;
			__obf_state_1055_32:
				if (((Cfg.Constant.CConstant)(other)).NewBieScriptLockLiveScheduleID != 0)
				{
					goto __obf_state_1055_57;
				}
				goto IL_16c8;
			__obf_state_1055_47:
				((Cfg.Constant.CConstant)(this)).QTERoleStart = (((Cfg.Constant.CConstant)(other)).QTERoleStart);
				goto IL_0dee;
			__obf_state_1055_112:
				((Cfg.Constant.CConstant)(this)).TeamAutoOpen = (((Cfg.Constant.CConstant)(other)).TeamAutoOpen);
				goto IL_080c;
			__obf_state_1055_3:
				((Cfg.Constant.CConstant)(this)).MAXMEMORYCARDCANSELECT = (((Cfg.Constant.CConstant)(other)).MAXMEMORYCARDCANSELECT);
				goto IL_098e;
			__obf_state_1055_15:
				((Cfg.Constant.CConstant)(this)).RoundTableSpecialDebtStrengthPermyriad = (((Cfg.Constant.CConstant)(other)).RoundTableSpecialDebtStrengthPermyriad);
				goto IL_0765;
			__obf_state_1055_164:
				((Cfg.Constant.CConstant)(this)).MEMORYCARDSTATUSID = (((Cfg.Constant.CConstant)(other)).MEMORYCARDSTATUSID);
				goto IL_0734;
			__obf_state_1055_83:
				if (((Cfg.Constant.CConstant)(other)).GalgameRelationMaxValue != 0)
				{
					goto __obf_state_1055_0;
				}
				goto IL_0d1b;
			__obf_state_1055_139:
				((Cfg.Constant.CConstant)(this)).PhoneScanRecognizeRatio = (((Cfg.Constant.CConstant)(other)).PhoneScanRecognizeRatio);
				goto IL_1167;
			__obf_state_1055_14:
				if (((Cfg.Constant.CConstant)(other)).IAMFREERESUMINGWORK != 0)
				{
					goto __obf_state_1055_67;
				}
				goto IL_0a79;
			__obf_state_1055_40:
				((Cfg.Constant.CConstant)(this)).AttrOverride = (((Cfg.Constant.CConstant)(other)).AttrOverride);
				goto IL_0729;
			__obf_state_1055_114:
				if (((Cfg.Constant.CConstant)(other)).NewbieLogic1 != 0)
				{
					goto __obf_state_1055_1;
				}
				goto IL_08c7;
			__obf_state_1055_135:
				((Cfg.Constant.CConstant)(this)).ROOMSVRDUGEONID = (((Cfg.Constant.CConstant)(other)).ROOMSVRDUGEONID);
				goto IL_1593;
			__obf_state_1055_43:
				if (((Cfg.Constant.CConstant)(other)).CHAP0SpecialEndEffect1.Length != 0)
				{
					goto __obf_state_1055_29;
				}
				goto IL_10c9;
			__obf_state_1055_93:
				((Cfg.Constant.CConstant)(this)).PhoneStoryBaseID = (((Cfg.Constant.CConstant)(other)).PhoneStoryBaseID);
				goto IL_102a;
			__obf_state_1055_95:
				((Cfg.Constant.CConstant)(this)).RoundTableProbabilityK = (((Cfg.Constant.CConstant)(other)).RoundTableProbabilityK);
				goto IL_0e96;
			__obf_state_1055_88:
				if (((Cfg.Constant.CConstant)(other)).AttrOverride != 0)
				{
					goto __obf_state_1055_40;
				}
				goto IL_0729;
			__obf_state_1055_99:
				if (((Cfg.Constant.CConstant)(other)).DefaultUnlockGloryMemorySlotCount != 0)
				{
					goto __obf_state_1055_97;
				}
				goto IL_1222;
			__obf_state_1055_49:
				if (((Cfg.Constant.CConstant)(other)).RoundTableAdvantageWeightPermyriad != 0)
				{
					goto __obf_state_1055_65;
				}
				goto IL_0584;
			__obf_state_1055_161:
				((Cfg.Constant.CConstant)(this)).DEFAULTSKIPTEXTID = (((Cfg.Constant.CConstant)(other)).DEFAULTSKIPTEXTID);
				goto IL_0b2f;
			__obf_state_1055_108:
				((Cfg.Constant.CConstant)(this)).DefaultTextIDRelationship = (((Cfg.Constant.CConstant)(other)).DefaultTextIDRelationship);
				goto IL_0e0f;
			__obf_state_1055_24:
				((RepeatedField<int>)(chessCardUpgradeCostPT_)).Add((IEnumerable<int>)(other.chessCardUpgradeCostPT_));
				if (((Cfg.Constant.CConstant)(other)).TeamAutoOpen != 0)
				{
					goto __obf_state_1055_112;
				}
				goto IL_080c;
			__obf_state_1055_158:
				if (((Cfg.Constant.CConstant)(other)).CommissionMemoryCardGuaranteePoint != 0)
				{
					goto __obf_state_1055_72;
				}
				goto IL_0ad4;
			__obf_state_1055_8:
				((Cfg.Constant.CConstant)(this)).CHAR0StartTipsEffect = ((((Cfg.Constant.CConstant)(other)).CHAR0StartTipsEffect ? ((byte)1) : ((byte)0))) != 0;
				goto IL_1864;
			__obf_state_1055_44:
				((Cfg.Constant.CConstant)(this)).CultivationSettlementDelay = (((Cfg.Constant.CConstant)(other)).CultivationSettlementDelay);
				goto IL_1151;
			__obf_state_1055_58:
				((Cfg.Constant.CConstant)(this)).CHAP0SpecialEndEffect3 = (string)(((Cfg.Constant.CConstant)(other)).CHAP0SpecialEndEffect3);
				goto IL_19a3;
			__obf_state_1055_77:
				((RepeatedField<int>)(rOUNDAGAINSTSCR_)).Add((IEnumerable<int>)(other.rOUNDAGAINSTSCR_));
				if (((Cfg.Constant.CConstant)(other)).QTERoleStart != 1913848805)
				{
					goto __obf_state_1055_47;
				}
				goto IL_0dee;
			__obf_state_1055_60:
				if (((Cfg.Constant.CConstant)(other)).NormalStoryBaseID != 0)
				{
					goto __obf_state_1055_34;
				}
				goto IL_071e;
			__obf_state_1055_96:
				((Cfg.Constant.CConstant)(this)).CHAP0DungeonID = (((Cfg.Constant.CConstant)(other)).CHAP0DungeonID);
				goto IL_0948;
			__obf_state_1055_129:
				((Cfg.Constant.CConstant)(this)).MAXCHARACTERUNLOCKSFORBEGINNERS = (((Cfg.Constant.CConstant)(other)).MAXCHARACTERUNLOCKSFORBEGINNERS);
				goto IL_0cd4;
			__obf_state_1055_148:
				((Cfg.Constant.CConstant)(this)).CHAP0SpecialEndEffect2 = (string)(((Cfg.Constant.CConstant)(other)).CHAP0SpecialEndEffect2);
				goto IL_1931;
			__obf_state_1055_157:
				if (((Cfg.Constant.CConstant)(other)).CanIncreaseUnlockCount != 0)
				{
					goto __obf_state_1055_131;
				}
				goto IL_18bb;
			__obf_state_1055_63:
				((Cfg.Constant.CConstant)(this)).PhoneScanPressTime = (((Cfg.Constant.CConstant)(other)).PhoneScanPressTime);
				goto IL_0c75;
			__obf_state_1055_115:
				if (((Cfg.Constant.CConstant)(other)).NewbieLogic3 != 0)
				{
					goto __obf_state_1055_86;
				}
				goto IL_143d;
			__obf_state_1055_143:
				if (((Cfg.Constant.CConstant)(other)).ASSISTMAXSKILLENERGY != 0)
				{
					goto __obf_state_1055_159;
				}
				goto IL_075a;
			__obf_state_1055_72:
				((Cfg.Constant.CConstant)(this)).CommissionMemoryCardGuaranteePoint = (((Cfg.Constant.CConstant)(other)).CommissionMemoryCardGuaranteePoint);
				goto IL_0ad4;
			__obf_state_1055_125:
				((Cfg.Constant.CConstant)(this)).AttrBoostGrowthRatio = (((Cfg.Constant.CConstant)(other)).AttrBoostGrowthRatio);
				goto IL_0308;
			__obf_state_1055_81:
				if (((Cfg.Constant.CConstant)(other)).DormitoryInteractionWeight != 0)
				{
					goto __obf_state_1055_38;
				}
				goto IL_0d26;
			__obf_state_1055_82:
				if (((Cfg.Constant.CConstant)(other)).ASSISTCARDSTATUSID != 0)
				{
					goto __obf_state_1055_56;
				}
				goto IL_139a;
			__obf_state_1055_39:
				((Cfg.Constant.CConstant)(this)).BubbleStoryBaseID = (((Cfg.Constant.CConstant)(other)).BubbleStoryBaseID);
				goto IL_13f6;
			__obf_state_1055_153:
				((Cfg.Constant.CConstant)(this)).SkillTipsTime = (((Cfg.Constant.CConstant)(other)).SkillTipsTime);
				goto IL_19f8;
			__obf_state_1055_154:
				if (((Cfg.Constant.CConstant)(other)).DefaultTextIDRelationship != 0)
				{
					goto __obf_state_1055_108;
				}
				goto IL_0e0f;
			__obf_state_1055_132:
				((Cfg.Constant.CConstant)(this)).DELAYFINISHINSECONDS = (((Cfg.Constant.CConstant)(other)).DELAYFINISHINSECONDS);
				goto IL_18a5;
			__obf_state_1055_10:
				if (((Cfg.Constant.CConstant)(other)).CHAP0SelfTeamPresetID != 0)
				{
					goto __obf_state_1055_4;
				}
				goto IL_101f;
			__obf_state_1055_default:
				if (((Cfg.Constant.CConstant)(other)).DELAYFINISHINSECONDS != 0)
				{
					goto __obf_state_1055_132;
				}
				goto IL_18a5;
			__obf_state_1055_165:
				if (((Cfg.Constant.CConstant)(other)).UIMinAspectRatioDen != 0)
				{
					goto __obf_state_1055_53;
				}
				goto IL_132e;
			__obf_state_1055_100:
				if (((Cfg.Constant.CConstant)(other)).NewbieLogic2 != 0)
				{
					goto __obf_state_1055_9;
				}
				goto IL_0ca3;
			__obf_state_1055_105:
				if (((Cfg.Constant.CConstant)(other)).DefaultTextIDFans != 0)
				{
					goto __obf_state_1055_146;
				}
				goto IL_1101;
			__obf_state_1055_46:
				((Cfg.Constant.CConstant)(this)).DefaultTextIDPT = (((Cfg.Constant.CConstant)(other)).DefaultTextIDPT);
				goto IL_12c5;
			__obf_state_1055_116:
				if (((Cfg.Constant.CConstant)(other)).UnlockChessCardUpgradeShopLevel != 0)
				{
					goto __obf_state_1055_71;
				}
				goto IL_0d05;
			__obf_state_1055_91:
				((Cfg.Constant.CConstant)(this)).PhoneScanWaitGuideTime = (((Cfg.Constant.CConstant)(other)).PhoneScanWaitGuideTime);
				goto IL_12f0;
			__obf_state_1055_61:
				((Cfg.Constant.CConstant)(this)).MEMORYCARDREPAIRUNITVALUE = (((Cfg.Constant.CConstant)(other)).MEMORYCARDREPAIRUNITVALUE);
				goto IL_10b3;
			__obf_state_1055_27:
				{
					((RepeatedField<int>)(scriptUnlockRedPoint_)).Add((IEnumerable<int>)(other.scriptUnlockRedPoint_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0879:
				goto __obf_state_1055_136;
			IL_0b95:
				goto __obf_state_1055_99;
			IL_13f6:
				goto __obf_state_1055_141;
			IL_18a5:
				goto __obf_state_1055_133;
			IL_1833:
				goto __obf_state_1055_32;
			IL_1318:
				goto __obf_state_1055_69;
			IL_16c8:
				goto __obf_state_1055_144;
			IL_0cd4:
				goto __obf_state_1055_82;
			IL_1151:
				goto __obf_state_1055_77;
			IL_0ad4:
				goto __obf_state_1055_81;
			IL_0e0f:
				goto __obf_state_1055_64;
			IL_0f1c:
				goto __obf_state_1055_150;
			IL_0a0c:
				goto __obf_state_1055_105;
			IL_1014:
				goto __obf_state_1055_45;
			IL_0729:
				goto __obf_state_1055_94;
			IL_06b4:
				goto __obf_state_1055_17;
			IL_080c:
				goto __obf_state_1055_126;
			IL_0dee:
				goto __obf_state_1055_113;
			IL_0a63:
				goto __obf_state_1055_119;
			IL_0734:
				goto __obf_state_1055_30;
			IL_0e04:
				goto __obf_state_1055_26;
			IL_071e:
				goto __obf_state_1055_7;
			IL_19d8:
				goto __obf_state_1055_154;
			IL_0b8a:
				goto __obf_state_1055_165;
			IL_0308:
				goto __obf_state_1055_158;
			IL_12f0:
				goto __obf_state_1055_149;
			IL_19f8:
				goto __obf_state_1055_137;
			IL_18bb:
				goto __obf_state_1055_114;
			IL_139a:
				goto __obf_state_1055_98;
			IL_10b3:
				goto __obf_state_1055_51;
			IL_10c9:
				goto __obf_state_1055_102;
			IL_1771:
				goto __obf_state_1055_155;
			IL_093d:
				goto __obf_state_1055_19;
			IL_0584:
				goto __obf_state_1055_79;
			IL_12ba:
				goto __obf_state_1055_83;
			IL_1217:
				goto __obf_state_1055_156;
			IL_0e96:
				goto __obf_state_1055_18;
			IL_143d:
				goto __obf_state_1055_130;
			IL_083d:
				goto __obf_state_1055_157;
			IL_1931:
				goto __obf_state_1055_55;
			IL_132e:
				goto __obf_state_1055_37;
			IL_183e:
				goto __obf_state_1055_31;
			IL_0c98:
				goto __obf_state_1055_14;
			IL_102a:
				goto __obf_state_1055_88;
			IL_19a3:
				goto __obf_state_1055_12;
			IL_1201:
				goto __obf_state_1055_49;
			IL_03b5:
				goto __obf_state_1055_84;
			IL_1947:
				goto __obf_state_1055_70;
			IL_0d05:
				goto __obf_state_1055_24;
			IL_0659:
				goto __obf_state_1055_160;
			IL_1828:
				goto __obf_state_1055_27;
			IL_0d26:
				goto __obf_state_1055_124;
			IL_0be9:
				goto __obf_state_1055_170;
			IL_0d1b:
				goto __obf_state_1055_134;
			IL_12c5:
				goto __obf_state_1055_138;
			IL_0948:
				goto __obf_state_1055_43;
			IL_1593:
				goto __obf_state_1055_48;
			IL_08c7:
				goto __obf_state_1055_100;
			IL_0ca3:
				goto __obf_state_1055_115;
			IL_1167:
				goto __obf_state_1055_123;
			IL_0a17:
				goto __obf_state_1055_5;
			IL_101f:
				goto __obf_state_1055_42;
			IL_0ed1:
				goto __obf_state_1055_54;
			IL_075a:
				goto __obf_state_1055_25;
			IL_1864:
				goto __obf_state_1055_21;
			IL_098e:
				goto __obf_state_1055_73;
			IL_162b:
				goto __obf_state_1055_143;
			IL_0d31:
				goto __obf_state_1055_16;
			IL_0a79:
				goto __obf_state_1055_10;
			IL_0fcf:
				goto __obf_state_1055_76;
			IL_1101:
				goto __obf_state_1055_142;
			IL_0c75:
				goto __obf_state_1055_116;
			IL_17d8:
				goto __obf_state_1055_104;
			IL_0c2a:
				goto __obf_state_1055_80;
			IL_08ed:
				goto __obf_state_1055_11;
			IL_138f:
				goto __obf_state_1055_122;
			IL_1730:
				goto __obf_state_1055_60;
			IL_08bc:
				goto __obf_state_1055_68;
			IL_1222:
				goto __obf_state_1055_167;
			IL_0b2f:
				goto __obf_state_1055_87;
			IL_15da:
				goto __obf_state_1055_151;
			IL_0608:
				goto __obf_state_1055_103;
			IL_064e:
				goto __obf_state_1055_92;
			IL_0765:
				goto __obf_state_1055_128;
			IL_0e40:
				goto __obf_state_1055_59;


		}

		[DebuggerNonUserCode]
		public void MergeFrom(CodedInputStream input)
		{
			((CodedInputStream)(input)).ReadRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			uint num2 = default;
			while (true)
			{
				int num = 99;
				while (true)
				{
					switch (num)
					{
					case 170:
						num = ((num2 != (uint)ExprUtility.Multiply((-1728123597), (624858704))) ? 120 : 61);
						continue;
					case 57:
						((Cfg.Constant.CConstant)(this)).BubbleStoryBaseID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 17:
						num = ((num2 != (uint)ExprUtility.Xor((-1849777693), (-1849778013))) ? 202 : 54);
						continue;
					case 19:
						((Cfg.Constant.CConstant)(this)).NewbieLogic3 = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 165:
						((Cfg.Constant.CConstant)(this)).PhoneScanPressTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 158:
						((Cfg.Constant.CConstant)(this)).ChangeRoleEnd = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 73:
						((Cfg.Constant.CConstant)(this)).ASSISTINITIALCURRENTSKILLENERGY = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 43:
						((Cfg.Constant.CConstant)(this)).JumpTextAccumulateScaleMax = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadFloat());
						break;
					case 50:
						((Cfg.Constant.CConstant)(this)).FinalBossRewardThreshold = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 140:
						num = ((num2 == (uint)384) ? 40 : 186);
						continue;
					case 85:
						if (num2 == (uint)(424))
						{
							num = 72;
							continue;
						}
						goto IL_1612;
					case 71:
						num = ((num2 != (uint)432) ? 88 : 161);
						continue;
					case 74:
						num = ((num2 == (uint)464) ? 165 : 1);
						continue;
					case 125:
						((Cfg.Constant.CConstant)(this)).CHAP0ForceStopRound = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						num = ((num2 > (uint)240) ? 216 : 149);
						continue;
					case 152:
						num = ((num2 != (uint)ExprUtility.Add((-560208317), (560208733))) ? 85 : 83);
						continue;
					case 214:
						((Cfg.Constant.CConstant)(this)).QTERoleSpeed = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadFloat());
						break;
					case 59:
						((Cfg.Constant.CConstant)(this)).RoundTableCounterGrowthThreshold = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 129:
						num = ((num2 <= (uint)(472)) ? 169 : 84);
						continue;
					case 121:
						num = ((num2 != (uint)(592)) ? 133 : 181);
						continue;
					case 108:
						((Cfg.Constant.CConstant)(this)).CHAP0SpecialEndEffect2 = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 203:
						num = ((num2 > (uint)(40)) ? 8 : 166);
						continue;
					case 15:
						num = ((num2 > (uint)186) ? 123 : 86);
						continue;
					case 95:
						num = ((num2 > (uint)(376)) ? 140 : 178);
						continue;
					case 110:
						num = ((num2 != (uint)ExprUtility.Add((1576870427), (-1576869763))) ? 185 : 215);
						continue;
					case 58:
						num = ((num2 <= (uint)608) ? 121 : 16);
						continue;
					case 168:
						num = ((num2 != (uint)570) ? 26 : 13);
						continue;
					case 182:
						((Cfg.Constant.CConstant)(this)).CommissionMemoryCardGuaranteePoint = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 39:
						num = ((num2 <= (uint)280) ? 18 : 34);
						continue;
					case 31:
						((Cfg.Constant.CConstant)(this)).CultivationSettlementDelay = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 187:
						num = ((num2 > (uint)304) ? 51 : 39);
						continue;
					case 142:
						num = ((num2 != (uint)408) ? 152 : 59);
						continue;
					case 188:
						((Cfg.Constant.CConstant)(this)).CHAR0StartTipsEffect = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 82:
						num = ((num2 != (uint)ExprUtility.Multiply((1924428531), (-1277837680))) ? 194 : 19);
						continue;
					case 159:
						((Cfg.Constant.CConstant)(this)).ROOMSVRROOMLAST = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 76:
						num = ((num2 <= (uint)(400)) ? 95 : 145);
						continue;
					case 53:
						((Cfg.Constant.CConstant)(this)).UnlockChessCardUpgradeShopLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 97:
						if (num2 != (uint)280)
						{
							goto IL_1612;
						}
						num = 158;
						continue;
					case 16:
						num = ((num2 == (uint)(616)) ? 177 : 113);
						continue;
					case 123:
						num = ((num2 > (uint)ExprUtility.Multiply((800849135), (25135435))) ? 187 : 175);
						continue;
					case 215:
						((Cfg.Constant.CConstant)(this)).CanIncreaseUnlockCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 150:
						((Cfg.Constant.CConstant)(this)).NewbieLogic1 = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 196:
						if (num2 == (uint)(680))
						{
							num = 217;
							continue;
						}
						goto IL_1612;
					case 122:
						if (num2 != (uint)16)
						{
							goto IL_1612;
						}
						num = 174;
						continue;
					case 137:
						((Cfg.Constant.CConstant)(this)).UIMinAspectRatioDen = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 84:
						if (num2 != (uint)(480))
						{
							num = 206;
							continue;
						}
						goto IL_1a9f;
					case 40:
						((Cfg.Constant.CConstant)(this)).RoundTableSpecialCapPermyriad = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 138:
						if (num2 != (uint)720)
						{
							num = 157;
							continue;
						}
						goto IL_08b2;
					case 0:
						((Cfg.Constant.CConstant)(this)).CHAP0SelfTeamPresetID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 174:
						((Cfg.Constant.CConstant)(this)).ASSISTINITIALMAXSKILLENERGY = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 171:
						num = ((num2 <= (uint)202) ? 63 : 91);
						continue;
					case 78:
						num = ((num2 <= (uint)(136)) ? 48 : 189);
						continue;
					case 46:
						if (num2 != (uint)64)
						{
							goto IL_1612;
						}
						num = 9;
						continue;
					case 32:
						((Cfg.Constant.CConstant)(this)).GalgameRelationchangeValue = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 80:
						num = ((num2 == (uint)170) ? 38 : 210);
						continue;
					case 55:
						if (num2 != (uint)512)
						{
							goto IL_1612;
						}
						num = 49;
						continue;
					case 180:
						num = ((num2 != (uint)296) ? 6 : 14);
						continue;
					case 68:
						num = ((num2 == (uint)ExprUtility.Xor((537900291), (537900387))) ? 45 : 172);
						continue;
					case 6:
						if (num2 == (uint)304)
						{
							num = 57;
							continue;
						}
						goto IL_1612;
					case 167:
						((Cfg.Constant.CConstant)(this)).GalgameRelationMaxValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 124:
						num = ((num2 == (uint)ExprUtility.Xor((-1485704741), (-1485705085))) ? 77 : 162);
						continue;
					case 45:
						((Cfg.Constant.CConstant)(this)).CHAP0SHOWTIPS = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 44:
						num = ((num2 != (uint)(717)) ? 138 : 43);
						continue;
					case 181:
						((Cfg.Constant.CConstant)(this)).NewBieMemoryCardScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 54:
						((Cfg.Constant.CConstant)(this)).AttrOverride = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 147:
						if (num2 != (uint)536)
						{
							goto IL_1612;
						}
						num = 135;
						continue;
					case 185:
						num = ((num2 != (uint)(672)) ? 196 : 150);
						continue;
					case 96:
						if (num2 != (uint)ExprUtility.Multiply((-1283068237), (-1515113008)))
						{
							goto IL_1612;
						}
						num = 42;
						continue;
					case 136:
						num = ((num2 != (uint)(24)) ? 94 : 73);
						continue;
					case 1:
						if (num2 == (uint)ExprUtility.Add((-884581029), (884581501)))
						{
							num = 53;
							continue;
						}
						goto IL_1612;
					case 100:
						num = ((num2 > (uint)(584)) ? 58 : 163);
						continue;
					case 207:
						num = ((num2 > (uint)512) ? 56 : 170);
						continue;
					case 48:
						num = ((num2 > (uint)(112)) ? 107 : 68);
						continue;
					case 47:
						((Cfg.Constant.CConstant)(this)).QTERoleLoop = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadFloat());
						break;
					case 66:
						num = ((num2 != (uint)(312)) ? 17 : 117);
						continue;
					case 70:
						((Cfg.Constant.CConstant)(this)).DefaultUnlockGloryMemorySlotCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 113:
						num = ((num2 != (uint)(0x3CCF58B3 ^ 1020222147)) ? 69 : 2);
						continue;
					case 117:
						((Cfg.Constant.CConstant)(this)).PhoneStoryBaseID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 164:
						((Cfg.Constant.CConstant)(this)).ASSISTCARDSTATUSID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 131:
						if (num2 == (uint)ExprUtility.Add((-476129493), (476130077)))
						{
							num = 167;
							continue;
						}
						goto IL_1612;
					case 26:
						num = ((num2 != (uint)(578)) ? 131 : 12);
						continue;
					case 194:
						num = ((num2 != (uint)(696)) ? 92 : 209);
						continue;
					case 20:
						((Cfg.Constant.CConstant)(this)).MAXMEMORYCARDCANSELECT = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 91:
						if (num2 != (uint)(208))
						{
							num = 197;
							continue;
						}
						goto IL_1932;
					case 144:
						if (num2 != (uint)186)
						{
							goto IL_1612;
						}
						num = 4;
						continue;
					case 205:
						num = ((num2 > (uint)(709)) ? 44 : 82);
						continue;
					case 210:
						num = ((num2 != (uint)ExprUtility.Add((-1325544667), (1325544845))) ? 144 : 108);
						continue;
					case 89:
						if (num2 != (uint)(216))
						{
							goto IL_1612;
						}
						num = 188;
						continue;
					case 190:
						num = ((num2 > (uint)658) ? 110 : 90);
						continue;
					case 199:
						((Cfg.Constant.CConstant)(this)).SC5 = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 29:
						if (num2 != (uint)658)
						{
							goto IL_1612;
						}
						num = 32;
						continue;
					case 34:
						num = ((num2 != (uint)ExprUtility.Add((-1161479485), (1161479773))) ? 180 : 93);
						continue;
					case 160:
						((Cfg.Constant.CConstant)(this)).SkillTipsTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((Cfg.Constant.CConstant)(this)).CHAP0SpecialEndEffect3 = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 202:
						if (num2 == (uint)328)
						{
							num = 151;
							continue;
						}
						goto IL_1612;
					case 69:
						if (num2 != (uint)632)
						{
							goto IL_1612;
						}
						num = 60;
						continue;
					case 169:
						num = ((num2 == (uint)ExprUtility.Multiply((-877504489), (1389641659))) ? 191 : 74);
						continue;
					case 155:
						if (num2 != (uint)560)
						{
							goto IL_1612;
						}
						num = 201;
						continue;
					case 64:
						num = ((num2 != (uint)ExprUtility.Multiply((-1154403937), (-1464772405))) ? 97 : 105);
						continue;
					case 191:
						((Cfg.Constant.CConstant)(this)).PhoneScanRecognizeRatio = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadFloat());
						break;
					case 13:
						((Cfg.Constant.CConstant)(this)).VtuberChallengeLivePerformUrl = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 201:
						((Cfg.Constant.CConstant)(this)).UIMaxAspectRatioDen = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 146:
						num = ((num2 == (uint)(368)) ? 70 : 81);
						continue;
					case 183:
						((RepeatedField<int>)(scriptUnlockRedPoint_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_scriptUnlockRedPoint_codec));
						break;
					case 38:
						((Cfg.Constant.CConstant)(this)).CHAP0SpecialEndEffect1 = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 154:
						if (num2 != (uint)488)
						{
							goto IL_1612;
						}
						num = 119;
						continue;
					case 206:
						if (num2 != (uint)(482))
						{
							num = 154;
							continue;
						}
						goto IL_1a9f;
					case 176:
						num = ((num2 != (uint)(336)) ? 124 : 159);
						continue;
					case 200:
						((Cfg.Constant.CConstant)(this)).IAMFREERESUMINGWORK = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 30:
						((RepeatedField<int>)(rOUNDAGAINSTSCR_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_rOUNDAGAINSTSCR_codec));
						break;
					case 77:
						((Cfg.Constant.CConstant)(this)).ROOMSVRDUGEONID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 107:
						num = ((num2 == (uint)ExprUtility.Add((-171522565), (171522685))) ? 164 : 130);
						continue;
					case 12:
						((Cfg.Constant.CConstant)(this)).VtuberChallengeQuestUrl = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 134:
						((Cfg.Constant.CConstant)(this)).CHAP0SpecialEndEffect4 = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 3:
						((Cfg.Constant.CConstant)(this)).JumpTextAccumulateScaleStep = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadFloat());
						break;
					case 36:
						((Cfg.Constant.CConstant)(this)).RoundTableMinimumRetainedPermyriad = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 63:
						num = ((num2 != (uint)(194)) ? 156 : 134);
						continue;
					case 198:
						num = ((num2 > (uint)488) ? 207 : 129);
						continue;
					case 5:
						if (num2 == (uint)(136))
						{
							num = 25;
							continue;
						}
						goto IL_1612;
					case 172:
						num = ((num2 != (uint)104) ? 96 : 20);
						continue;
					case 161:
						((Cfg.Constant.CConstant)(this)).AttrBoostGrowthRatio = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						num = ((num2 > (uint)64) ? 62 : 65);
						continue;
					case 184:
						num = ((num2 <= (uint)536) ? 173 : 37);
						continue;
					case 115:
						if (num2 != (uint)202)
						{
							goto IL_1612;
						}
						goto IL_1ae0;
					case 209:
						((Cfg.Constant.CConstant)(this)).UnbeatableAPClose = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 133:
						num = ((num2 == (uint)ExprUtility.Add((1863583963), (-1863583363))) ? 21 : 109);
						continue;
					case 33:
						num = ((num2 != (uint)(528)) ? 147 : 50);
						continue;
					case 60:
						((Cfg.Constant.CConstant)(this)).DefaultTextIDRemoveStatus = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 86:
						num = ((num2 > (uint)(88)) ? 78 : 203);
						continue;
					case 2:
						((Cfg.Constant.CConstant)(this)).DefaultTextIDAddStatus = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 72:
						((Cfg.Constant.CConstant)(this)).RoundTableSpecialDebtStrengthPermyriad = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						num = ((num2 == (uint)(232)) ? 193 : 10);
						continue;
					case 42:
						((Cfg.Constant.CConstant)(this)).MAXCHARACTERUNLOCKSFORBEGINNERS = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 217:
						((Cfg.Constant.CConstant)(this)).NewbieLogic2 = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 51:
						num = ((num2 > (uint)328) ? 176 : 66);
						continue;
					case 14:
						((Cfg.Constant.CConstant)(this)).NormalStoryBaseID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 149:
						num = ((num2 == (uint)ExprUtility.Add((1155293315), (-1155293091))) ? 125 : 11);
						continue;
					case 126:
						num = ((num2 <= (uint)(680)) ? 190 : 205);
						continue;
					case 212:
						num = ((num2 == (uint)544) ? 137 : 104);
						continue;
					case 52:
						if (num2 == (uint)ExprUtility.Multiply((1394453715), (-196493776)))
						{
							num = 41;
							continue;
						}
						goto IL_1612;
					case 162:
						if (num2 == (uint)ExprUtility.Add((1955872078), (-1955871721)))
						{
							num = 214;
							continue;
						}
						goto IL_1612;
					case 130:
						num = ((num2 != (uint)ExprUtility.Multiply((1057169443), (1866974592))) ? 5 : 192);
						continue;
					case 75:
						((Cfg.Constant.CConstant)(this)).UIMaxAspectRatioNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 197:
						if (num2 != (uint)(210))
						{
							num = 89;
							continue;
						}
						goto IL_1932;
					case 163:
						num = ((num2 <= (uint)560) ? 212 : 168);
						continue;
					case 79:
						if (num2 != (uint)160)
						{
							goto IL_1612;
						}
						num = 116;
						continue;
					case 105:
						((Cfg.Constant.CConstant)(this)).QTERoleEnd = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadFloat());
						break;
					case 81:
						if (num2 == (uint)(376))
						{
							num = 35;
							continue;
						}
						goto IL_1612;
					case 93:
						((Cfg.Constant.CConstant)(this)).RoleSkillUnlock = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 104:
						num = ((num2 != (uint)(552)) ? 155 : 75);
						continue;
					case 41:
						((Cfg.Constant.CConstant)(this)).RoundTableAdvantageWeightPermyriad = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 178:
						num = ((num2 != (uint)360) ? 146 : 148);
						continue;
					case 156:
						if (num2 != (uint)(200))
						{
							num = 115;
							continue;
						}
						goto IL_1ae0;
					case 99:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 111;
							continue;
						}
						return;
					case 18:
						num = ((num2 != (uint)269) ? 64 : 47);
						continue;
					case 143:
						((Cfg.Constant.CConstant)(this)).DELAYFINISHINSECONDS = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 112:
						if (num2 != (uint)(261))
						{
							goto IL_1612;
						}
						num = 132;
						continue;
					case 135:
						((Cfg.Constant.CConstant)(this)).UIMinAspectRatioNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 25:
						((Cfg.Constant.CConstant)(this)).REJECTDELAY = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 21:
						((Cfg.Constant.CConstant)(this)).PhoneScanWaitGuideTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 103:
						num = ((num2 != (uint)56) ? 46 : 22);
						continue;
					case 175:
						num = ((num2 > (uint)(216)) ? 7 : 171);
						continue;
					case 208:
						((Cfg.Constant.CConstant)(this)).DefaultTextIDFans = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 139:
						((RepeatedField<bool>)(cHAR0BoardTipsEffect_)).AddEntriesFrom(ref input, (FieldCodec<bool>)(_repeated_cHAR0BoardTipsEffect_codec));
						break;
					case 166:
						num = ((num2 > (uint)16) ? 136 : 98);
						continue;
					default:
						num = ((num2 <= (uint)(357)) ? 15 : 184);
						continue;
					case 132:
						((Cfg.Constant.CConstant)(this)).QTERoleStart = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadFloat());
						break;
					case 23:
						num = ((num2 != (uint)80) ? 213 : 128);
						continue;
					case 9:
						((Cfg.Constant.CConstant)(this)).SC4 = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 195:
						if (num2 != (uint)250)
						{
							num = 112;
							continue;
						}
						goto IL_1fd0;
					case 101:
						((Cfg.Constant.CConstant)(this)).NewBieScriptLockLiveScheduleID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 189:
						num = ((num2 > (uint)160) ? 80 : 102);
						continue;
					case 151:
						((Cfg.Constant.CConstant)(this)).MEMORYCARDREPAIRUNITVALUE = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 141:
						((Cfg.Constant.CConstant)(this)).DefaultTextIDPT = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 90:
						num = ((num2 == (uint)(640)) ? 208 : 127);
						continue;
					case 27:
						((RepeatedField<int>)(chessCardUpgradeCostPT_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_chessCardUpgradeCostPT_codec));
						break;
					case 22:
						((Cfg.Constant.CConstant)(this)).SC3 = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 28:
						((Cfg.Constant.CConstant)(this)).DormitoryInteractionWeight = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 213:
						if (num2 == (uint)(88))
						{
							num = 211;
							continue;
						}
						goto IL_1612;
					case 211:
						((Cfg.Constant.CConstant)(this)).CHAP0SHOWUI = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 109:
						if (num2 != (uint)608)
						{
							goto IL_1612;
						}
						num = 67;
						continue;
					case 98:
						num = ((num2 == (uint)8) ? 143 : 122);
						continue;
					case 116:
						((Cfg.Constant.CConstant)(this)).CHAP0DungeonID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 177:
						((Cfg.Constant.CConstant)(this)).DefaultTextIDRelationship = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 88:
						num = ((num2 == (uint)440) ? 182 : 106);
						continue;
					case 87:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 192:
						((Cfg.Constant.CConstant)(this)).MEMORYCARDSTATUSID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 118:
						((Cfg.Constant.CConstant)(this)).ASSISTMAXSKILLENERGY = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 127:
						num = ((num2 != (uint)(648)) ? 29 : 141);
						continue;
					case 157:
						if (num2 == (uint)(722))
						{
							goto IL_08b2;
						}
						goto IL_1612;
					case 35:
						((Cfg.Constant.CConstant)(this)).RoundTableProbabilityK = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 145:
						num = ((num2 > (uint)(424)) ? 71 : 142);
						continue;
					case 61:
						((Cfg.Constant.CConstant)(this)).NewBieScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 67:
						((Cfg.Constant.CConstant)(this)).DefaultTextIDPressure = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 37:
						num = ((num2 <= (uint)632) ? 100 : 126);
						continue;
					case 204:
						if (num2 != (uint)(40))
						{
							goto IL_1612;
						}
						num = 153;
						continue;
					case 148:
						((Cfg.Constant.CConstant)(this)).QTERoleTimeline = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 49:
						((Cfg.Constant.CConstant)(this)).NewBieScriptPosGenLiveIDCfg = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 62:
						num = ((num2 != (uint)72) ? 23 : 199);
						continue;
					case 193:
						((Cfg.Constant.CConstant)(this)).DEFAULTSKIPTEXTID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						if (num2 != (uint)240)
						{
							goto IL_1612;
						}
						num = 31;
						continue;
					case 65:
						num = ((num2 != (uint)(2107430259 ^ 0x7D9CD543)) ? 103 : 114);
						continue;
					case 186:
						num = ((num2 == (uint)(392)) ? 36 : 52);
						continue;
					case 92:
						if (num2 != (uint)(709))
						{
							goto IL_1612;
						}
						num = 3;
						continue;
					case 94:
						num = ((num2 == (uint)32) ? 118 : 204);
						continue;
					case 120:
						num = ((num2 != (uint)(504)) ? 55 : 101);
						continue;
					case 173:
						num = ((num2 <= (uint)ExprUtility.Add((898567523), (-898567075))) ? 76 : 198);
						continue;
					case 119:
						((Cfg.Constant.CConstant)(this)).TeamAutoOpen = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 179:
						((RepeatedField<bool>)(cHAR0TeamTipsEffect_)).AddEntriesFrom(ref input, (FieldCodec<bool>)(_repeated_cHAR0TeamTipsEffect_codec));
						break;
					case 24:
						num = ((num2 != (uint)152) ? 79 : 0);
						continue;
					case 128:
						((Cfg.Constant.CConstant)(this)).SC6 = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 56:
						num = ((num2 == (uint)520) ? 160 : 33);
						continue;
					case 114:
						((Cfg.Constant.CConstant)(this)).SC2 = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 153:
						((Cfg.Constant.CConstant)(this)).SC1 = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 106:
						if (num2 != (uint)(448))
						{
							goto IL_1612;
						}
						num = 28;
						continue;
					case 83:
						((Cfg.Constant.CConstant)(this)).RoundTableSuppressionSoftnessPermyriad = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 216:
						if (num2 != (uint)(248))
						{
							num = 195;
							continue;
						}
						goto IL_1fd0;
					case 102:
						{
							num = ((num2 == (uint)(144)) ? 200 : 24);
							continue;
						}
						IL_08b2:
						num = 183;
						continue;
						IL_1a9f:
						num = 27;
						continue;
						IL_1932:
						num = 139;
						continue;
						IL_1fd0:
						num = 30;
						continue;
						IL_1612:
						num = 87;
						continue;
						IL_1ae0:
						num = 179;
						continue;
					}
					break;
				}
			}
		}
	}
}
