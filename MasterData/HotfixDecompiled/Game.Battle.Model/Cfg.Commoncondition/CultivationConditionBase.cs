namespace Cfg.Commoncondition
{
	public sealed class CultivationConditionBase : IMessage<CultivationConditionBase>, IMessage, IEquatable<CultivationConditionBase>, IDeepCloneable<CultivationConditionBase>, IBufferMessage
	{
		public enum ValueOneofCase
		{
			None = 0,
			InquiryTaskProgress = 2,
			StatusCharacterPressure = 25,
			AttributeGrade = 5,
			GainPoint = 31,
			VtuberOutSiderFavorability = 26,
			CardFeatureActive = 35,
			CompleteDifficultyScript = 29,
			TeamNum = 21,
			LiveSuccess = 12,
			BoardStar = 34,
			CardSpendPoint = 30,
			ShopBuyCard = 7,
			VtuberOutSiderBattleStory = 27,
			CultivateRating = 23,
			UsedCardCommonBattle = 18,
			CompleteCumulativeCultivate = 17,
			BoardEquipVtype = 32,
			LeaderAttributeValue = 14,
			VtuberOutSiderBattleCondition = 28,
			ExperienceCard = 6,
			CellBoxActivation = 10,
			CompleteCultivate = 16,
			FansCount = 3,
			TeamScore = 22,
			CumulativeCoreBoxActivation = 20,
			BombPressure = 19,
			InquiryStoryProgress = 1,
			CompleteBattle = 15,
			Attribute = 4,
			UsedIPIDFinshScript = 24,
			ChessCardPercent = 13,
			ChessCardActivation = 11,
			BoardEquipCard = 33,
			CharacterSkillNum = 9,
			CellBoxUnlockCell = 8
		}

		private static readonly MessageParser<CultivationConditionBase> _parser = new MessageParser<CultivationConditionBase>(() => new CultivationConditionBase());

		private UnknownFieldSet _unknownFields;

		public const int InquiryTaskProgressFieldNumber = 2;

		public const int StatusCharacterPressureFieldNumber = 25;

		public const int AttributeGradeFieldNumber = 5;

		public const int GainPointFieldNumber = 31;

		public const int VtuberOutSiderFavorabilityFieldNumber = 26;

		public const int CardFeatureActiveFieldNumber = 35;

		public const int CompleteDifficultyScriptFieldNumber = 29;

		public const int TeamNumFieldNumber = 21;

		public const int LiveSuccessFieldNumber = 12;

		public const int BoardStarFieldNumber = 34;

		public const int CardSpendPointFieldNumber = 30;

		public const int ShopBuyCardFieldNumber = 7;

		public const int VtuberOutSiderBattleStoryFieldNumber = 27;

		public const int CultivateRatingFieldNumber = 23;

		public const int UsedCardCommonBattleFieldNumber = 18;

		public const int CompleteCumulativeCultivateFieldNumber = 17;

		public const int BoardEquipVtypeFieldNumber = 32;

		public const int LeaderAttributeValueFieldNumber = 14;

		public const int VtuberOutSiderBattleConditionFieldNumber = 28;

		public const int ExperienceCardFieldNumber = 6;

		public const int CellBoxActivationFieldNumber = 10;

		public const int CompleteCultivateFieldNumber = 16;

		public const int FansCountFieldNumber = 3;

		public const int TeamScoreFieldNumber = 22;

		public const int CumulativeCoreBoxActivationFieldNumber = 20;

		public const int BombPressureFieldNumber = 19;

		public const int InquiryStoryProgressFieldNumber = 1;

		public const int CompleteBattleFieldNumber = 15;

		public const int AttributeFieldNumber = 4;

		public const int UsedIPIDFinshScriptFieldNumber = 24;

		public const int ChessCardPercentFieldNumber = 13;

		public const int ChessCardActivationFieldNumber = 11;

		public const int BoardEquipCardFieldNumber = 33;

		public const int CharacterSkillNumFieldNumber = 9;

		public const int CellBoxUnlockCellFieldNumber = 8;

		private object value_;

		private ValueOneofCase valueCase_;

		[DebuggerNonUserCode]
		public static MessageParser<CultivationConditionBase> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.CultivationConditionBase.Descriptor;

		[DebuggerNonUserCode]
		public InquiryTaskProgress InquiryTaskProgress
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)2)
						{
							return null;
						}
						break;
					case 0:
						return (InquiryTaskProgress)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CultivationConditionBase cultivationConditionBase3 = default;
				CultivationConditionBase cultivationConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationConditionBase cultivationConditionBase2;
					int num3;
					switch (num)
					{
					case 1:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 2:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 2;
						goto IL_0064;
					case 0:
						{
							cultivationConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						cultivationConditionBase = cultivationConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationConditionBase3 = this;
						num = 2;
					}
					else
					{
						cultivationConditionBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public StatusCharacterPressure StatusCharacterPressure
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(25))
						{
							return null;
						}
						break;
					case 0:
						return (StatusCharacterPressure)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationConditionBase cultivationConditionBase3 = default;
				CultivationConditionBase cultivationConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationConditionBase cultivationConditionBase2;
					int num3;
					switch (num)
					{
					case 0:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 25;
						goto IL_0061;
					case 2:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 0;
						goto IL_0061;
					case 3:
						{
							cultivationConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationConditionBase = cultivationConditionBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationConditionBase3 = this;
						num = 0;
					}
					else
					{
						cultivationConditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public AttributeGrade AttributeGrade
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)5)
						{
							return null;
						}
						break;
					case 0:
						return (AttributeGrade)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CultivationConditionBase cultivationConditionBase3 = default;
				CultivationConditionBase cultivationConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationConditionBase cultivationConditionBase2;
					int num3;
					switch (num)
					{
					case 1:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 2:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 5;
						goto IL_0064;
					case 0:
						{
							cultivationConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						cultivationConditionBase = cultivationConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationConditionBase3 = this;
						num = 2;
					}
					else
					{
						cultivationConditionBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public GainPoint GainPoint
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(31))
						{
							return null;
						}
						break;
					case 0:
						return (GainPoint)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				CultivationConditionBase cultivationConditionBase3 = default;
				CultivationConditionBase cultivationConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationConditionBase cultivationConditionBase2;
					int num3;
					switch (num)
					{
					case 0:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = ExprUtility.Add((-883016648), (883016679));
						goto IL_006a;
					case 1:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 0;
						goto IL_006a;
					case 3:
						{
							cultivationConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cultivationConditionBase = cultivationConditionBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationConditionBase3 = this;
						num = 0;
					}
					else
					{
						cultivationConditionBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public VtuberOutSiderFavorability VtuberOutSiderFavorability
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Add((2138361805), (-2138361779)))
						{
							return null;
						}
						break;
					case 0:
						return (VtuberOutSiderFavorability)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationConditionBase cultivationConditionBase3 = default;
				CultivationConditionBase cultivationConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationConditionBase cultivationConditionBase2;
					int num3;
					switch (num)
					{
					case 3:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 26;
						goto IL_0061;
					case 2:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 0;
						goto IL_0061;
					case 0:
						{
							cultivationConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationConditionBase = cultivationConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationConditionBase3 = this;
						num = 3;
					}
					else
					{
						cultivationConditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CardFeatureActive CardFeatureActive
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(35))
						{
							return null;
						}
						break;
					case 0:
						return (CardFeatureActive)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				CultivationConditionBase cultivationConditionBase3 = default;
				CultivationConditionBase cultivationConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationConditionBase cultivationConditionBase2;
					int num3;
					switch (num)
					{
					case 1:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 35;
						goto IL_006a;
					case 3:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_006a;
					case 0:
						{
							cultivationConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cultivationConditionBase = cultivationConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationConditionBase3 = this;
						num = 1;
					}
					else
					{
						cultivationConditionBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CompleteDifficultyScript CompleteDifficultyScript
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(29))
						{
							return null;
						}
						break;
					case 0:
						return (CompleteDifficultyScript)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				CultivationConditionBase cultivationConditionBase3 = default;
				CultivationConditionBase cultivationConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationConditionBase cultivationConditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 29;
						goto IL_006a;
					case 3:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_006a;
					case 1:
						{
							cultivationConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cultivationConditionBase = cultivationConditionBase2;
						num = 1;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationConditionBase3 = this;
						num = 2;
					}
					else
					{
						cultivationConditionBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TeamNum TeamNum
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(21))
						{
							return null;
						}
						break;
					case 0:
						return (TeamNum)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationConditionBase cultivationConditionBase3 = default;
				CultivationConditionBase cultivationConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationConditionBase cultivationConditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 0;
						goto IL_0061;
					case 3:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 21;
						goto IL_0061;
					case 0:
						{
							cultivationConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationConditionBase = cultivationConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationConditionBase3 = this;
						num = 3;
					}
					else
					{
						cultivationConditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public LiveSuccess LiveSuccess
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(12))
						{
							return null;
						}
						break;
					case 0:
						return (LiveSuccess)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationConditionBase cultivationConditionBase3 = default;
				CultivationConditionBase cultivationConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationConditionBase cultivationConditionBase2;
					int num3;
					switch (num)
					{
					case 0:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = ExprUtility.Xor((-2121671537), (-2121671549));
						goto IL_0073;
					case 2:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0073;
					case 3:
						{
							cultivationConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0073:
						num2 = num3;
						cultivationConditionBase = cultivationConditionBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationConditionBase3 = this;
						num = 0;
					}
					else
					{
						cultivationConditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public BoardStar BoardStar
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)34)
						{
							return null;
						}
						break;
					case 0:
						return (BoardStar)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationConditionBase cultivationConditionBase3 = default;
				CultivationConditionBase cultivationConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationConditionBase cultivationConditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 0;
						goto IL_005b;
					case 3:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 34;
						goto IL_005b;
					case 0:
						{
							cultivationConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cultivationConditionBase = cultivationConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationConditionBase3 = this;
						num = 3;
					}
					else
					{
						cultivationConditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CardSpendPoint CardSpendPoint
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Xor((597055633), (597055631)))
						{
							return null;
						}
						break;
					case 0:
						return (CardSpendPoint)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				CultivationConditionBase cultivationConditionBase3 = default;
				CultivationConditionBase cultivationConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationConditionBase cultivationConditionBase2;
					int num3;
					switch (num)
					{
					case 0:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 0x23965891 ^ 597055631;
						goto IL_006a;
					case 1:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_006a;
					case 3:
						{
							cultivationConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cultivationConditionBase = cultivationConditionBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationConditionBase3 = this;
						num = 0;
					}
					else
					{
						cultivationConditionBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ShopBuyCard ShopBuyCard
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)7)
						{
							return null;
						}
						break;
					case 0:
						return (ShopBuyCard)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CultivationConditionBase cultivationConditionBase3 = default;
				CultivationConditionBase cultivationConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationConditionBase cultivationConditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 0;
						goto IL_005b;
					case 1:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 7;
						goto IL_005b;
					case 0:
						{
							cultivationConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cultivationConditionBase = cultivationConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationConditionBase3 = this;
						num = 1;
					}
					else
					{
						cultivationConditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public VtuberOutSiderBattleStory VtuberOutSiderBattleStory
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(0x663CB294 ^ 1715253903))
						{
							return null;
						}
						break;
					case 0:
						return (VtuberOutSiderBattleStory)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				CultivationConditionBase cultivationConditionBase3 = default;
				CultivationConditionBase cultivationConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationConditionBase cultivationConditionBase2;
					int num3;
					switch (num)
					{
					case 3:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0073;
					case 1:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = ExprUtility.Xor((1715253908), (1715253903));
						goto IL_0073;
					case 0:
						{
							cultivationConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0073:
						num2 = num3;
						cultivationConditionBase = cultivationConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationConditionBase3 = this;
						num = 1;
					}
					else
					{
						cultivationConditionBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CultivateRating CultivateRating
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)23)
						{
							return null;
						}
						break;
					case 0:
						return (CultivateRating)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationConditionBase cultivationConditionBase3 = default;
				CultivationConditionBase cultivationConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationConditionBase cultivationConditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 23;
						goto IL_0064;
					case 0:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 3:
						{
							cultivationConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						cultivationConditionBase = cultivationConditionBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationConditionBase3 = this;
						num = 2;
					}
					else
					{
						cultivationConditionBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public UsedCardCommonBattle UsedCardCommonBattle
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)18)
						{
							return null;
						}
						break;
					case 0:
						return (UsedCardCommonBattle)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CultivationConditionBase cultivationConditionBase3 = default;
				CultivationConditionBase cultivationConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationConditionBase cultivationConditionBase2;
					int num3;
					switch (num)
					{
					case 0:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 0;
						goto IL_005b;
					case 1:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 18;
						goto IL_005b;
					case 2:
						{
							cultivationConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cultivationConditionBase = cultivationConditionBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationConditionBase3 = this;
						num = 1;
					}
					else
					{
						cultivationConditionBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CompleteCumulativeCultivate CompleteCumulativeCultivate
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)17)
						{
							return null;
						}
						break;
					case 0:
						return (CompleteCumulativeCultivate)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationConditionBase cultivationConditionBase3 = default;
				CultivationConditionBase cultivationConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationConditionBase cultivationConditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 0;
						goto IL_005b;
					case 3:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 17;
						goto IL_005b;
					case 0:
						{
							cultivationConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cultivationConditionBase = cultivationConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationConditionBase3 = this;
						num = 3;
					}
					else
					{
						cultivationConditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public BoardEquipVtype BoardEquipVtype
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)32)
						{
							return null;
						}
						break;
					case 0:
						return (BoardEquipVtype)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				CultivationConditionBase cultivationConditionBase3 = default;
				CultivationConditionBase cultivationConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationConditionBase cultivationConditionBase2;
					int num3;
					switch (num)
					{
					case 0:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 32;
						goto IL_0064;
					case 1:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 3:
						{
							cultivationConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						cultivationConditionBase = cultivationConditionBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationConditionBase3 = this;
						num = 0;
					}
					else
					{
						cultivationConditionBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public LeaderAttributeValue LeaderAttributeValue
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Add((1343776737), (-1343776723)))
						{
							return null;
						}
						break;
					case 0:
						return (LeaderAttributeValue)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationConditionBase cultivationConditionBase3 = default;
				CultivationConditionBase cultivationConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationConditionBase cultivationConditionBase2;
					int num3;
					switch (num)
					{
					case 0:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 14;
						goto IL_0061;
					case 2:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 0;
						goto IL_0061;
					case 3:
						{
							cultivationConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationConditionBase = cultivationConditionBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationConditionBase3 = this;
						num = 0;
					}
					else
					{
						cultivationConditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public VtuberOutSiderBattleCondition VtuberOutSiderBattleCondition
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)28)
						{
							return null;
						}
						break;
					case 0:
						return (VtuberOutSiderBattleCondition)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationConditionBase cultivationConditionBase3 = default;
				CultivationConditionBase cultivationConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationConditionBase cultivationConditionBase2;
					int num3;
					switch (num)
					{
					case 3:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 28;
						goto IL_005b;
					case 2:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 0;
						goto IL_005b;
					case 0:
						{
							cultivationConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cultivationConditionBase = cultivationConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationConditionBase3 = this;
						num = 3;
					}
					else
					{
						cultivationConditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ExperienceCard ExperienceCard
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)6)
						{
							return null;
						}
						break;
					case 0:
						return (ExperienceCard)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				CultivationConditionBase cultivationConditionBase3 = default;
				CultivationConditionBase cultivationConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationConditionBase cultivationConditionBase2;
					int num3;
					switch (num)
					{
					case 1:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 6;
						goto IL_0064;
					case 3:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 2:
						{
							cultivationConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						cultivationConditionBase = cultivationConditionBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationConditionBase3 = this;
						num = 1;
					}
					else
					{
						cultivationConditionBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CellBoxActivation CellBoxActivation
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(10))
						{
							return null;
						}
						break;
					case 0:
						return (CellBoxActivation)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				CultivationConditionBase cultivationConditionBase3 = default;
				CultivationConditionBase cultivationConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationConditionBase cultivationConditionBase2;
					int num3;
					switch (num)
					{
					case 0:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 10;
						goto IL_0061;
					case 1:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 0;
						goto IL_0061;
					case 3:
						{
							cultivationConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationConditionBase = cultivationConditionBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationConditionBase3 = this;
						num = 0;
					}
					else
					{
						cultivationConditionBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CompleteCultivate CompleteCultivate
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)16)
						{
							return null;
						}
						break;
					case 0:
						return (CompleteCultivate)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				CultivationConditionBase cultivationConditionBase3 = default;
				CultivationConditionBase cultivationConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationConditionBase cultivationConditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 16;
						goto IL_005b;
					case 3:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 0;
						goto IL_005b;
					case 1:
						{
							cultivationConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cultivationConditionBase = cultivationConditionBase2;
						num = 1;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationConditionBase3 = this;
						num = 2;
					}
					else
					{
						cultivationConditionBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public FansCount FansCount
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)3)
						{
							return null;
						}
						break;
					case 0:
						return (FansCount)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationConditionBase cultivationConditionBase3 = default;
				CultivationConditionBase cultivationConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationConditionBase cultivationConditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 3;
						goto IL_005b;
					case 0:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 0;
						goto IL_005b;
					case 3:
						{
							cultivationConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cultivationConditionBase = cultivationConditionBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationConditionBase3 = this;
						num = 2;
					}
					else
					{
						cultivationConditionBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public TeamScore TeamScore
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(22))
						{
							return null;
						}
						break;
					case 0:
						return (TeamScore)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationConditionBase cultivationConditionBase3 = default;
				CultivationConditionBase cultivationConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationConditionBase cultivationConditionBase2;
					int num3;
					switch (num)
					{
					case 3:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 22;
						goto IL_0061;
					case 2:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 0;
						goto IL_0061;
					case 0:
						{
							cultivationConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationConditionBase = cultivationConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationConditionBase3 = this;
						num = 3;
					}
					else
					{
						cultivationConditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CumulativeCoreBoxActivation CumulativeCoreBoxActivation
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(20))
						{
							return null;
						}
						break;
					case 0:
						return (CumulativeCoreBoxActivation)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CultivationConditionBase cultivationConditionBase3 = default;
				CultivationConditionBase cultivationConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationConditionBase cultivationConditionBase2;
					int num3;
					switch (num)
					{
					case 0:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0073;
					case 1:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = ExprUtility.Multiply((-875938825), (1760768908));
						goto IL_0073;
					case 2:
						{
							cultivationConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0073:
						num2 = num3;
						cultivationConditionBase = cultivationConditionBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationConditionBase3 = this;
						num = 1;
					}
					else
					{
						cultivationConditionBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public BombPressure BombPressure
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(19))
						{
							return null;
						}
						break;
					case 0:
						return (BombPressure)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CultivationConditionBase cultivationConditionBase3 = default;
				CultivationConditionBase cultivationConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationConditionBase cultivationConditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 0;
						goto IL_006a;
					case 1:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = ExprUtility.Add((-603827156), (603827175));
						goto IL_006a;
					case 0:
						{
							cultivationConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cultivationConditionBase = cultivationConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationConditionBase3 = this;
						num = 1;
					}
					else
					{
						cultivationConditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public InquiryStoryProgress InquiryStoryProgress
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(1))
						{
							return null;
						}
						break;
					case 0:
						return (InquiryStoryProgress)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				CultivationConditionBase cultivationConditionBase3 = default;
				CultivationConditionBase cultivationConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationConditionBase cultivationConditionBase2;
					int num3;
					switch (num)
					{
					case 3:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 0;
						goto IL_0061;
					case 1:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 1;
						goto IL_0061;
					case 2:
						{
							cultivationConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationConditionBase = cultivationConditionBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationConditionBase3 = this;
						num = 1;
					}
					else
					{
						cultivationConditionBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CompleteBattle CompleteBattle
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Xor((2145438344), (2145438343)))
						{
							return null;
						}
						break;
					case 0:
						return (CompleteBattle)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				CultivationConditionBase cultivationConditionBase3 = default;
				CultivationConditionBase cultivationConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationConditionBase cultivationConditionBase2;
					int num3;
					switch (num)
					{
					case 3:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 0;
						goto IL_0061;
					case 1:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 0x7FE0CA88 ^ 2145438343;
						goto IL_0061;
					case 0:
						{
							cultivationConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationConditionBase = cultivationConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationConditionBase3 = this;
						num = 1;
					}
					else
					{
						cultivationConditionBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public Attribute Attribute
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Add((2018297415), (-2018297411)))
						{
							return null;
						}
						break;
					case 0:
						return (Attribute)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				CultivationConditionBase cultivationConditionBase3 = default;
				CultivationConditionBase cultivationConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationConditionBase cultivationConditionBase2;
					int num3;
					switch (num)
					{
					case 0:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = ExprUtility.Add((2018297415), (-2018297411));
						goto IL_006a;
					case 1:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 0;
						goto IL_006a;
					case 3:
						{
							cultivationConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cultivationConditionBase = cultivationConditionBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationConditionBase3 = this;
						num = 0;
					}
					else
					{
						cultivationConditionBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public UsedIPIDFinshScript UsedIPIDFinshScript
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(24))
						{
							return null;
						}
						break;
					case 0:
						return (UsedIPIDFinshScript)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationConditionBase cultivationConditionBase3 = default;
				CultivationConditionBase cultivationConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationConditionBase cultivationConditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 0;
						goto IL_006a;
					case 3:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = ExprUtility.Xor((-1461353317), (-1461353341));
						goto IL_006a;
					case 0:
						{
							cultivationConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						cultivationConditionBase = cultivationConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationConditionBase3 = this;
						num = 3;
					}
					else
					{
						cultivationConditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ChessCardPercent ChessCardPercent
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)13)
						{
							return null;
						}
						break;
					case 0:
						return (ChessCardPercent)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CultivationConditionBase cultivationConditionBase3 = default;
				CultivationConditionBase cultivationConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationConditionBase cultivationConditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 0;
						goto IL_005b;
					case 1:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 13;
						goto IL_005b;
					case 0:
						{
							cultivationConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cultivationConditionBase = cultivationConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationConditionBase3 = this;
						num = 1;
					}
					else
					{
						cultivationConditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ChessCardActivation ChessCardActivation
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(11))
						{
							return null;
						}
						break;
					case 0:
						return (ChessCardActivation)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				CultivationConditionBase cultivationConditionBase3 = default;
				CultivationConditionBase cultivationConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationConditionBase cultivationConditionBase2;
					int num3;
					switch (num)
					{
					case 1:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 0;
						goto IL_0061;
					case 2:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 11;
						goto IL_0061;
					case 0:
						{
							cultivationConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationConditionBase = cultivationConditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationConditionBase3 = this;
						num = 2;
					}
					else
					{
						cultivationConditionBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public BoardEquipCard BoardEquipCard
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(33))
						{
							return null;
						}
						break;
					case 0:
						return (BoardEquipCard)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				CultivationConditionBase cultivationConditionBase3 = default;
				CultivationConditionBase cultivationConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationConditionBase cultivationConditionBase2;
					int num3;
					switch (num)
					{
					case 1:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 33;
						goto IL_0061;
					case 3:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 0;
						goto IL_0061;
					case 2:
						{
							cultivationConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						cultivationConditionBase = cultivationConditionBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationConditionBase3 = this;
						num = 1;
					}
					else
					{
						cultivationConditionBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CharacterSkillNum CharacterSkillNum
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)9)
						{
							return null;
						}
						break;
					case 0:
						return (CharacterSkillNum)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				CultivationConditionBase cultivationConditionBase3 = default;
				CultivationConditionBase cultivationConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationConditionBase cultivationConditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 9;
						goto IL_005b;
					case 0:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 0;
						goto IL_005b;
					case 3:
						{
							cultivationConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cultivationConditionBase = cultivationConditionBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationConditionBase3 = this;
						num = 2;
					}
					else
					{
						cultivationConditionBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public CellBoxUnlockCell CellBoxUnlockCell
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)8)
						{
							return null;
						}
						break;
					case 0:
						return (CellBoxUnlockCell)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				CultivationConditionBase cultivationConditionBase3 = default;
				CultivationConditionBase cultivationConditionBase = default;
				int num2 = default;
				while (true)
				{
					CultivationConditionBase cultivationConditionBase2;
					int num3;
					switch (num)
					{
					case 3:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 0;
						goto IL_005b;
					case 1:
						cultivationConditionBase2 = cultivationConditionBase3;
						num3 = 8;
						goto IL_005b;
					case 2:
						{
							cultivationConditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						cultivationConditionBase = cultivationConditionBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						cultivationConditionBase3 = this;
						num = 1;
					}
					else
					{
						cultivationConditionBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ValueOneofCase ValueCase => valueCase_;

		[DebuggerNonUserCode]
		public CultivationConditionBase()
		{
		}

		[DebuggerNonUserCode]
		public CultivationConditionBase(CultivationConditionBase other)
		{
			int num = 34;
			while (true)
			{
				switch (num)
				{
				case 16:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).CompleteCultivate = (Cfg.Commoncondition.CompleteCultivate)(((Cfg.Commoncondition.CompleteCultivate)(((Cfg.Commoncondition.CultivationConditionBase)(other)).CompleteCultivate)).Clone());
					goto IL_0453;
				case 24:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).CharacterSkillNum = (Cfg.Commoncondition.CharacterSkillNum)(((Cfg.Commoncondition.CharacterSkillNum)(((Cfg.Commoncondition.CultivationConditionBase)(other)).CharacterSkillNum)).Clone());
					goto IL_0453;
				case 21:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).InquiryStoryProgress = (Cfg.Commoncondition.InquiryStoryProgress)(((Cfg.Commoncondition.InquiryStoryProgress)(((Cfg.Commoncondition.CultivationConditionBase)(other)).InquiryStoryProgress)).Clone());
					goto IL_0453;
				case 36:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).LeaderAttributeValue = (Cfg.Commoncondition.LeaderAttributeValue)(((Cfg.Commoncondition.LeaderAttributeValue)(((Cfg.Commoncondition.CultivationConditionBase)(other)).LeaderAttributeValue)).Clone());
					goto IL_0453;
				case 20:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).StatusCharacterPressure = (Cfg.Commoncondition.StatusCharacterPressure)(((Cfg.Commoncondition.StatusCharacterPressure)(((Cfg.Commoncondition.CultivationConditionBase)(other)).StatusCharacterPressure)).Clone());
					goto IL_0453;
				case 31:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).FansCount = (Cfg.Commoncondition.FansCount)(((Cfg.Commoncondition.FansCount)(((Cfg.Commoncondition.CultivationConditionBase)(other)).FansCount)).Clone());
					goto IL_0453;
				case 3:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).LiveSuccess = (Cfg.Commoncondition.LiveSuccess)(((Cfg.Commoncondition.LiveSuccess)(((Cfg.Commoncondition.CultivationConditionBase)(other)).LiveSuccess)).Clone());
					goto IL_0453;
				case 19:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).TeamScore = (Cfg.Commoncondition.TeamScore)(((Cfg.Commoncondition.TeamScore)(((Cfg.Commoncondition.CultivationConditionBase)(other)).TeamScore)).Clone());
					goto IL_0453;
				case 6:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).CardSpendPoint = (Cfg.Commoncondition.CardSpendPoint)(((Cfg.Commoncondition.CardSpendPoint)(((Cfg.Commoncondition.CultivationConditionBase)(other)).CardSpendPoint)).Clone());
					goto IL_0453;
				case 12:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).BombPressure = (Cfg.Commoncondition.BombPressure)(((Cfg.Commoncondition.BombPressure)(((Cfg.Commoncondition.CultivationConditionBase)(other)).BombPressure)).Clone());
					goto IL_0453;
				case 11:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).ChessCardActivation = (Cfg.Commoncondition.ChessCardActivation)(((Cfg.Commoncondition.ChessCardActivation)(((Cfg.Commoncondition.CultivationConditionBase)(other)).ChessCardActivation)).Clone());
					goto IL_0453;
				case 22:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).Attribute = (Cfg.Commoncondition.Attribute)(((Cfg.Commoncondition.Attribute)(((Cfg.Commoncondition.CultivationConditionBase)(other)).Attribute)).Clone());
					goto IL_0453;
				case 5:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).ExperienceCard = (Cfg.Commoncondition.ExperienceCard)(((Cfg.Commoncondition.ExperienceCard)(((Cfg.Commoncondition.CultivationConditionBase)(other)).ExperienceCard)).Clone());
					goto IL_0453;
				case 14:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).ShopBuyCard = (Cfg.Commoncondition.ShopBuyCard)(((Cfg.Commoncondition.ShopBuyCard)(((Cfg.Commoncondition.CultivationConditionBase)(other)).ShopBuyCard)).Clone());
					goto IL_0453;
				case 8:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).CultivateRating = (Cfg.Commoncondition.CultivateRating)(((Cfg.Commoncondition.CultivateRating)(((Cfg.Commoncondition.CultivationConditionBase)(other)).CultivateRating)).Clone());
					goto IL_0453;
				case 18:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).GainPoint = (Cfg.Commoncondition.GainPoint)(((Cfg.Commoncondition.GainPoint)(((Cfg.Commoncondition.CultivationConditionBase)(other)).GainPoint)).Clone());
					goto IL_0453;
				case 15:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).CellBoxActivation = (Cfg.Commoncondition.CellBoxActivation)(((Cfg.Commoncondition.CellBoxActivation)(((Cfg.Commoncondition.CultivationConditionBase)(other)).CellBoxActivation)).Clone());
					goto IL_0453;
				case 17:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).UsedIPIDFinshScript = (Cfg.Commoncondition.UsedIPIDFinshScript)(((Cfg.Commoncondition.UsedIPIDFinshScript)(((Cfg.Commoncondition.CultivationConditionBase)(other)).UsedIPIDFinshScript)).Clone());
					goto IL_0453;
				case 25:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).BoardEquipCard = (Cfg.Commoncondition.BoardEquipCard)(((Cfg.Commoncondition.BoardEquipCard)(((Cfg.Commoncondition.CultivationConditionBase)(other)).BoardEquipCard)).Clone());
					goto IL_0453;
				case 28:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).CompleteDifficultyScript = (Cfg.Commoncondition.CompleteDifficultyScript)(((Cfg.Commoncondition.CompleteDifficultyScript)(((Cfg.Commoncondition.CultivationConditionBase)(other)).CompleteDifficultyScript)).Clone());
					goto IL_0453;
				case 35:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).AttributeGrade = (Cfg.Commoncondition.AttributeGrade)(((Cfg.Commoncondition.AttributeGrade)(((Cfg.Commoncondition.CultivationConditionBase)(other)).AttributeGrade)).Clone());
					goto IL_0453;
				case 33:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).ChessCardPercent = (Cfg.Commoncondition.ChessCardPercent)(((Cfg.Commoncondition.ChessCardPercent)(((Cfg.Commoncondition.CultivationConditionBase)(other)).ChessCardPercent)).Clone());
					goto IL_0453;
				case 2:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).CompleteCumulativeCultivate = (Cfg.Commoncondition.CompleteCumulativeCultivate)(((Cfg.Commoncondition.CompleteCumulativeCultivate)(((Cfg.Commoncondition.CultivationConditionBase)(other)).CompleteCumulativeCultivate)).Clone());
					goto IL_0453;
				case 26:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).CellBoxUnlockCell = (Cfg.Commoncondition.CellBoxUnlockCell)(((Cfg.Commoncondition.CellBoxUnlockCell)(((Cfg.Commoncondition.CultivationConditionBase)(other)).CellBoxUnlockCell)).Clone());
					goto IL_0453;
				case 27:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).TeamNum = (Cfg.Commoncondition.TeamNum)(((Cfg.Commoncondition.TeamNum)(((Cfg.Commoncondition.CultivationConditionBase)(other)).TeamNum)).Clone());
					goto IL_0453;
				case 32:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).VtuberOutSiderBattleCondition = (Cfg.Commoncondition.VtuberOutSiderBattleCondition)(((Cfg.Commoncondition.VtuberOutSiderBattleCondition)(((Cfg.Commoncondition.CultivationConditionBase)(other)).VtuberOutSiderBattleCondition)).Clone());
					goto IL_0453;
				case 7:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).CardFeatureActive = (Cfg.Commoncondition.CardFeatureActive)(((Cfg.Commoncondition.CardFeatureActive)(((Cfg.Commoncondition.CultivationConditionBase)(other)).CardFeatureActive)).Clone());
					goto IL_0453;
				default:
				{
					this..ctor();
					ValueOneofCase valueOneofCase = ((Cfg.Commoncondition.CultivationConditionBase)(other)).ValueCase;
					switch (valueOneofCase - (1))
					{
					case ValueOneofCase.TeamScore:
						num = 8;
						goto end_IL_0007;
					case ValueOneofCase.StatusCharacterPressure:
						num = 9;
						goto end_IL_0007;
					case ValueOneofCase.LeaderAttributeValue:
						num = 13;
						goto end_IL_0007;
					case ValueOneofCase.UsedIPIDFinshScript:
						num = 20;
						goto end_IL_0007;
					case ValueOneofCase.AttributeGrade:
						num = 5;
						goto end_IL_0007;
					case ValueOneofCase.InquiryStoryProgress:
						num = 10;
						goto end_IL_0007;
					case ValueOneofCase.InquiryTaskProgress:
						num = 31;
						goto end_IL_0007;
					case ValueOneofCase.VtuberOutSiderBattleStory:
						num = 32;
						goto end_IL_0007;
					case ValueOneofCase.CellBoxUnlockCell:
						num = 24;
						goto end_IL_0007;
					case ValueOneofCase.ExperienceCard:
						num = 14;
						goto end_IL_0007;
					case ValueOneofCase.CumulativeCoreBoxActivation:
						num = 27;
						goto end_IL_0007;
					case ValueOneofCase.Attribute:
						num = 35;
						goto end_IL_0007;
					case ValueOneofCase.UsedCardCommonBattle:
						num = 12;
						goto end_IL_0007;
					case ValueOneofCase.CompleteBattle:
						num = 16;
						goto end_IL_0007;
					case ValueOneofCase.CompleteCultivate:
						num = 2;
						goto end_IL_0007;
					case ValueOneofCase.BoardEquipCard:
						num = 30;
						goto end_IL_0007;
					case ValueOneofCase.LiveSuccess:
						num = 33;
						goto end_IL_0007;
					case ValueOneofCase.CardSpendPoint:
						num = 18;
						goto end_IL_0007;
					case ValueOneofCase.ShopBuyCard:
						num = 26;
						goto end_IL_0007;
					case ValueOneofCase.ChessCardActivation:
						num = 3;
						goto end_IL_0007;
					case ValueOneofCase.CompleteDifficultyScript:
						num = 6;
						goto end_IL_0007;
					case ValueOneofCase.BoardEquipVtype:
						num = 25;
						goto end_IL_0007;
					case ValueOneofCase.TeamNum:
						num = 19;
						goto end_IL_0007;
					case ValueOneofCase.CellBoxActivation:
						num = 11;
						goto end_IL_0007;
					case ValueOneofCase.GainPoint:
						num = 4;
						goto end_IL_0007;
					case ValueOneofCase.FansCount:
						num = 22;
						goto end_IL_0007;
					case ValueOneofCase.CharacterSkillNum:
						num = 15;
						goto end_IL_0007;
					case ValueOneofCase.VtuberOutSiderBattleCondition:
						num = 28;
						goto end_IL_0007;
					case ValueOneofCase.VtuberOutSiderFavorability:
						num = 1;
						goto end_IL_0007;
					case ValueOneofCase.CultivateRating:
						num = 17;
						goto end_IL_0007;
					case ValueOneofCase.BoardStar:
						num = 7;
						goto end_IL_0007;
					case ValueOneofCase.CompleteCumulativeCultivate:
						num = 29;
						goto end_IL_0007;
					case ValueOneofCase.ChessCardPercent:
						num = 36;
						goto end_IL_0007;
					case ValueOneofCase.None:
						num = 21;
						goto end_IL_0007;
					case ValueOneofCase.BombPressure:
						num = 0;
						goto end_IL_0007;
					}
					goto IL_0453;
				}
				case 9:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).VtuberOutSiderFavorability = (Cfg.Commoncondition.VtuberOutSiderFavorability)(((Cfg.Commoncondition.VtuberOutSiderFavorability)(((Cfg.Commoncondition.CultivationConditionBase)(other)).VtuberOutSiderFavorability)).Clone());
					goto IL_0453;
				case 10:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).InquiryTaskProgress = (Cfg.Commoncondition.InquiryTaskProgress)(((Cfg.Commoncondition.InquiryTaskProgress)(((Cfg.Commoncondition.CultivationConditionBase)(other)).InquiryTaskProgress)).Clone());
					goto IL_0453;
				case 1:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).VtuberOutSiderBattleStory = (Cfg.Commoncondition.VtuberOutSiderBattleStory)(((Cfg.Commoncondition.VtuberOutSiderBattleStory)(((Cfg.Commoncondition.CultivationConditionBase)(other)).VtuberOutSiderBattleStory)).Clone());
					goto IL_0453;
				case 29:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).UsedCardCommonBattle = (Cfg.Commoncondition.UsedCardCommonBattle)(((Cfg.Commoncondition.UsedCardCommonBattle)(((Cfg.Commoncondition.CultivationConditionBase)(other)).UsedCardCommonBattle)).Clone());
					goto IL_0453;
				case 4:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).BoardEquipVtype = (Cfg.Commoncondition.BoardEquipVtype)(((Cfg.Commoncondition.BoardEquipVtype)(((Cfg.Commoncondition.CultivationConditionBase)(other)).BoardEquipVtype)).Clone());
					goto IL_0453;
				case 30:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).BoardStar = (Cfg.Commoncondition.BoardStar)(((Cfg.Commoncondition.BoardStar)(((Cfg.Commoncondition.CultivationConditionBase)(other)).BoardStar)).Clone());
					goto IL_0453;
				case 0:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).CumulativeCoreBoxActivation = (Cfg.Commoncondition.CumulativeCoreBoxActivation)(((Cfg.Commoncondition.CumulativeCoreBoxActivation)(((Cfg.Commoncondition.CultivationConditionBase)(other)).CumulativeCoreBoxActivation)).Clone());
					goto IL_0453;
				case 13:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).CompleteBattle = (Cfg.Commoncondition.CompleteBattle)(((Cfg.Commoncondition.CompleteBattle)(((Cfg.Commoncondition.CultivationConditionBase)(other)).CompleteBattle)).Clone());
					goto IL_0453;
				case 23:
					{
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0453:
					num = 23;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public CultivationConditionBase Clone()
		{
			return new CultivationConditionBase(this);
		}

		[DebuggerNonUserCode]
		public void ClearValue()
		{
			valueCase_ = (ValueOneofCase)(0);
			value_ = null;
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.CultivationConditionBase)(this)).Equals((Cfg.Commoncondition.CultivationConditionBase)(other as CultivationConditionBase));
		}

		[DebuggerNonUserCode]
		public bool Equals(CultivationConditionBase other)
		{
			int num = ((other != null) ? 0 : 62);
			while (true)
			{
				switch (num)
				{
				case 61:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 27:
					num = (object.Equals(((Cfg.Commoncondition.CultivationConditionBase)(this)).ExperienceCard, ((Cfg.Commoncondition.CultivationConditionBase)(other)).ExperienceCard) ? 44 : 11);
					break;
				case 48:
					num = ((!object.Equals(((Cfg.Commoncondition.CultivationConditionBase)(this)).BoardStar, ((Cfg.Commoncondition.CultivationConditionBase)(other)).BoardStar)) ? 52 : 1);
					break;
				case 74:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 23:
					return (byte)(0) != 0;
				case 28:
					return (byte)(0) != 0;
				case 41:
					num = (object.Equals(((Cfg.Commoncondition.CultivationConditionBase)(this)).GainPoint, ((Cfg.Commoncondition.CultivationConditionBase)(other)).GainPoint) ? 71 : 75);
					break;
				case 16:
					return (byte)(0) != 0;
				case 69:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 25:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 50:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 75:
					return (byte)(0) != 0;
				case 39:
					return (byte)(0) != 0;
				case 38:
					return (byte)(0) != 0;
				case 22:
					num = (object.Equals(((Cfg.Commoncondition.CultivationConditionBase)(this)).VtuberOutSiderBattleStory, ((Cfg.Commoncondition.CultivationConditionBase)(other)).VtuberOutSiderBattleStory) ? 37 : 29);
					break;
				case 66:
					num = ((!object.Equals(((Cfg.Commoncondition.CultivationConditionBase)(this)).CardFeatureActive, ((Cfg.Commoncondition.CultivationConditionBase)(other)).CardFeatureActive)) ? 56 : 13);
					break;
				case 5:
					num = (object.Equals(((Cfg.Commoncondition.CultivationConditionBase)(this)).BoardEquipVtype, ((Cfg.Commoncondition.CultivationConditionBase)(other)).BoardEquipVtype) ? 70 : 35);
					break;
				case 11:
					return (byte)(0) != 0;
				case 30:
					return (byte)(0) != 0;
				case 35:
					return (byte)(0) != 0;
				case 67:
					num = (object.Equals(((Cfg.Commoncondition.CultivationConditionBase)(this)).FansCount, ((Cfg.Commoncondition.CultivationConditionBase)(other)).FansCount) ? 12 : 74);
					break;
				case 29:
					return (byte)(0) != 0;
				case 14:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((!object.Equals(((Cfg.Commoncondition.CultivationConditionBase)(this)).CardSpendPoint, ((Cfg.Commoncondition.CultivationConditionBase)(other)).CardSpendPoint)) ? 24 : 72);
					break;
				case 58:
					num = (object.Equals(((Cfg.Commoncondition.CultivationConditionBase)(this)).CumulativeCoreBoxActivation, ((Cfg.Commoncondition.CultivationConditionBase)(other)).CumulativeCoreBoxActivation) ? 64 : 28);
					break;
				case 31:
					num = ((!object.Equals(((Cfg.Commoncondition.CultivationConditionBase)(this)).UsedCardCommonBattle, ((Cfg.Commoncondition.CultivationConditionBase)(other)).UsedCardCommonBattle)) ? 69 : 18);
					break;
				case 53:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					num = ((!object.Equals(((Cfg.Commoncondition.CultivationConditionBase)(this)).TeamScore, ((Cfg.Commoncondition.CultivationConditionBase)(other)).TeamScore)) ? 46 : 58);
					break;
				case 47:
					return (byte)(1) != 0;
				case 17:
					num = ((!object.Equals(((Cfg.Commoncondition.CultivationConditionBase)(this)).CompleteCultivate, ((Cfg.Commoncondition.CultivationConditionBase)(other)).CompleteCultivate)) ? 14 : 67);
					break;
				case 40:
					return (byte)(0) != 0;
				case 6:
					num = ((!object.Equals(((Cfg.Commoncondition.CultivationConditionBase)(this)).UsedIPIDFinshScript, ((Cfg.Commoncondition.CultivationConditionBase)(other)).UsedIPIDFinshScript)) ? 25 : 9);
					break;
				case 49:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(0) != 0;
				case 64:
					num = (object.Equals(((Cfg.Commoncondition.CultivationConditionBase)(this)).BombPressure, ((Cfg.Commoncondition.CultivationConditionBase)(other)).BombPressure) ? 51 : 21);
					break;
				case 42:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 32:
					num = ((!object.Equals(((Cfg.Commoncondition.CultivationConditionBase)(this)).TeamNum, ((Cfg.Commoncondition.CultivationConditionBase)(other)).TeamNum)) ? 43 : 33);
					break;
				case 34:
					return (byte)(0) != 0;
				case 18:
					num = (object.Equals(((Cfg.Commoncondition.CultivationConditionBase)(this)).CompleteCumulativeCultivate, ((Cfg.Commoncondition.CultivationConditionBase)(other)).CompleteCumulativeCultivate) ? 5 : 42);
					break;
				case 37:
					num = ((!object.Equals(((Cfg.Commoncondition.CultivationConditionBase)(this)).CultivateRating, ((Cfg.Commoncondition.CultivationConditionBase)(other)).CultivateRating)) ? 45 : 31);
					break;
				case 20:
					return (byte)(0) != 0;
				case 44:
					num = ((!object.Equals(((Cfg.Commoncondition.CultivationConditionBase)(this)).CellBoxActivation, ((Cfg.Commoncondition.CultivationConditionBase)(other)).CellBoxActivation)) ? 3 : 17);
					break;
				case 54:
					num = (object.Equals(((Cfg.Commoncondition.CultivationConditionBase)(this)).BoardEquipCard, ((Cfg.Commoncondition.CultivationConditionBase)(other)).BoardEquipCard) ? 68 : 23);
					break;
				case 55:
					num = (object.Equals(((Cfg.Commoncondition.CultivationConditionBase)(this)).InquiryTaskProgress, ((Cfg.Commoncondition.CultivationConditionBase)(other)).InquiryTaskProgress) ? 10 : 73);
					break;
				case 60:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 63:
					num = ((!object.Equals(((Cfg.Commoncondition.CultivationConditionBase)(this)).Attribute, ((Cfg.Commoncondition.CultivationConditionBase)(other)).Attribute)) ? 30 : 6);
					break;
				case 46:
					return (byte)(0) != 0;
				case 13:
					num = ((!object.Equals(((Cfg.Commoncondition.CultivationConditionBase)(this)).CompleteDifficultyScript, ((Cfg.Commoncondition.CultivationConditionBase)(other)).CompleteDifficultyScript)) ? 34 : 32);
					break;
				case 19:
					num = (object.Equals(((Cfg.Commoncondition.CultivationConditionBase)(this)).VtuberOutSiderBattleCondition, ((Cfg.Commoncondition.CultivationConditionBase)(other)).VtuberOutSiderBattleCondition) ? 27 : 40);
					break;
				case 59:
					num = ((((Cfg.Commoncondition.CultivationConditionBase)(this)).ValueCase != ((Cfg.Commoncondition.CultivationConditionBase)(other)).ValueCase) ? 20 : 57);
					break;
				case 43:
					return (byte)(0) != 0;
				case 10:
					num = (object.Equals(((Cfg.Commoncondition.CultivationConditionBase)(this)).StatusCharacterPressure, ((Cfg.Commoncondition.CultivationConditionBase)(other)).StatusCharacterPressure) ? 36 : 15);
					break;
				case 56:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 73:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 33:
					num = (object.Equals(((Cfg.Commoncondition.CultivationConditionBase)(this)).LiveSuccess, ((Cfg.Commoncondition.CultivationConditionBase)(other)).LiveSuccess) ? 48 : 61);
					break;
				case 72:
					num = (object.Equals(((Cfg.Commoncondition.CultivationConditionBase)(this)).ShopBuyCard, ((Cfg.Commoncondition.CultivationConditionBase)(other)).ShopBuyCard) ? 22 : 4);
					break;
				case 52:
					return (byte)(0) != 0;
				case 36:
					num = ((!object.Equals(((Cfg.Commoncondition.CultivationConditionBase)(this)).AttributeGrade, ((Cfg.Commoncondition.CultivationConditionBase)(other)).AttributeGrade)) ? 2 : 41);
					break;
				case 70:
					num = (object.Equals(((Cfg.Commoncondition.CultivationConditionBase)(this)).LeaderAttributeValue, ((Cfg.Commoncondition.CultivationConditionBase)(other)).LeaderAttributeValue) ? 19 : 49);
					break;
				case 8:
					return (byte)(0) != 0;
				case 51:
					num = (object.Equals(((Cfg.Commoncondition.CultivationConditionBase)(this)).InquiryStoryProgress, ((Cfg.Commoncondition.CultivationConditionBase)(other)).InquiryStoryProgress) ? 7 : 16);
					break;
				case 0:
					num = ((other == this) ? 47 : 55);
					break;
				case 15:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 21:
					return (byte)(0) != 0;
				case 24:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 45:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 26:
					num = (object.Equals(((Cfg.Commoncondition.CultivationConditionBase)(this)).ChessCardActivation, ((Cfg.Commoncondition.CultivationConditionBase)(other)).ChessCardActivation) ? 54 : 38);
					break;
				case 68:
					num = ((!object.Equals(((Cfg.Commoncondition.CultivationConditionBase)(this)).CharacterSkillNum, ((Cfg.Commoncondition.CultivationConditionBase)(other)).CharacterSkillNum)) ? 50 : 65);
					break;
				case 65:
					num = (object.Equals(((Cfg.Commoncondition.CultivationConditionBase)(this)).CellBoxUnlockCell, ((Cfg.Commoncondition.CultivationConditionBase)(other)).CellBoxUnlockCell) ? 59 : 8);
					break;
				case 7:
					num = ((!object.Equals(((Cfg.Commoncondition.CultivationConditionBase)(this)).CompleteBattle, ((Cfg.Commoncondition.CultivationConditionBase)(other)).CompleteBattle)) ? 53 : 63);
					break;
				case 9:
					num = ((!object.Equals(((Cfg.Commoncondition.CultivationConditionBase)(this)).ChessCardPercent, ((Cfg.Commoncondition.CultivationConditionBase)(other)).ChessCardPercent)) ? 60 : 26);
					break;
				case 71:
					num = (object.Equals(((Cfg.Commoncondition.CultivationConditionBase)(this)).VtuberOutSiderFavorability, ((Cfg.Commoncondition.CultivationConditionBase)(other)).VtuberOutSiderFavorability) ? 66 : 39);
					break;
				case 57:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 46;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 26:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.CultivationConditionBase)(this)).CellBoxUnlockCell.GetHashCode()));
					goto IL_0304;
				case 7:
					if (valueCase_ == (ValueOneofCase)(25))
					{
						num = 40;
						continue;
					}
					goto IL_0aee;
				case 66:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.CultivationConditionBase)(this)).ExperienceCard.GetHashCode()));
					goto IL_031a;
				case 2:
					if (valueCase_ == (ValueOneofCase)16)
					{
						num = 67;
						continue;
					}
					goto IL_0454;
				case 23:
					if (valueCase_ == (ValueOneofCase)17)
					{
						num = 70;
						continue;
					}
					goto IL_0131;
				case 27:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-1468429859), (1466438143)))
					{
						num = 48;
						continue;
					}
					goto IL_0590;
				case 24:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.CultivationConditionBase)(this)).CumulativeCoreBoxActivation.GetHashCode()));
					goto IL_09f3;
				case 14:
					if (valueCase_ == (ValueOneofCase)9)
					{
						num = 54;
						continue;
					}
					goto IL_0acd;
				case 20:
					num2 ^= ((Cfg.Commoncondition.CultivationConditionBase)(this)).VtuberOutSiderBattleCondition.GetHashCode();
					goto IL_0617;
				case 11:
					num2 ^= ((Cfg.Commoncondition.CultivationConditionBase)(this)).CardSpendPoint.GetHashCode();
					goto IL_024a;
				case 52:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.CultivationConditionBase)(this)).VtuberOutSiderBattleStory.GetHashCode()));
					goto IL_06ac;
				case 5:
					if (valueCase_ == (ValueOneofCase)28)
					{
						num = 20;
						continue;
					}
					goto IL_0617;
				case 9:
					num2 ^= ((Cfg.Commoncondition.CultivationConditionBase)(this)).UsedIPIDFinshScript.GetHashCode();
					goto IL_0561;
				case 36:
					num2 ^= ((Cfg.Commoncondition.CultivationConditionBase)(this)).ChessCardActivation.GetHashCode();
					goto IL_0b30;
				case 15:
					num2 ^= ((Cfg.Commoncondition.CultivationConditionBase)(this)).LeaderAttributeValue.GetHashCode();
					goto IL_0aa7;
				case 45:
					if (valueCase_ == (ValueOneofCase)(21))
					{
						num = 69;
						continue;
					}
					goto IL_040a;
				case 53:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-1461353317), (-1461353341)))
					{
						num = 9;
						continue;
					}
					goto IL_0561;
				case 21:
					num2 ^= ((Cfg.Commoncondition.CultivationConditionBase)(this)).Attribute.GetHashCode();
					goto IL_0b04;
				case 63:
					if (valueCase_ == (ValueOneofCase)(20))
					{
						num = 24;
						continue;
					}
					goto IL_09f3;
				case 28:
					num2 ^= ((Cfg.Commoncondition.CultivationConditionBase)(this)).GainPoint.GetHashCode();
					goto IL_02c3;
				case 3:
					num2 ^= (int)valueCase_;
					if (_unknownFields != null)
					{
						num = 33;
						continue;
					}
					break;
				case 0:
					if (valueCase_ == (ValueOneofCase)(19))
					{
						num = 30;
						continue;
					}
					goto IL_0520;
				case 64:
					if (valueCase_ == (ValueOneofCase)23)
					{
						num = 58;
						continue;
					}
					goto IL_0601;
				case 71:
					if (valueCase_ == (ValueOneofCase)3)
					{
						num = 59;
						continue;
					}
					goto IL_08db;
				case 48:
					num2 ^= ((Cfg.Commoncondition.CultivationConditionBase)(this)).CardFeatureActive.GetHashCode();
					goto IL_0590;
				case 17:
					if (valueCase_ == (ValueOneofCase)(31))
					{
						num = 28;
						continue;
					}
					goto IL_02c3;
				case 54:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.CultivationConditionBase)(this)).CharacterSkillNum.GetHashCode()));
					goto IL_0acd;
				case 51:
					num2 ^= ((Cfg.Commoncondition.CultivationConditionBase)(this)).AttributeGrade.GetHashCode();
					goto IL_04bc;
				case 56:
					num2 ^= ((Cfg.Commoncondition.CultivationConditionBase)(this)).VtuberOutSiderFavorability.GetHashCode();
					goto IL_0a84;
				case 38:
					if (valueCase_ == (ValueOneofCase)7)
					{
						num = 29;
						continue;
					}
					goto IL_08ba;
				case 12:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-2121671537), (-2121671549)))
					{
						num = 39;
						continue;
					}
					goto IL_081a;
				case 4:
					num2 ^= ((Cfg.Commoncondition.CultivationConditionBase)(this)).UsedCardCommonBattle.GetHashCode();
					goto IL_09a5;
				case 33:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 25:
					num2 ^= ((Cfg.Commoncondition.CultivationConditionBase)(this)).CompleteDifficultyScript.GetHashCode();
					goto IL_080f;
				case 59:
					num2 ^= ((Cfg.Commoncondition.CultivationConditionBase)(this)).FansCount.GetHashCode();
					goto IL_08db;
				case 8:
					if (valueCase_ == (ValueOneofCase)(26))
					{
						num = 56;
						continue;
					}
					goto IL_0a84;
				case 37:
					if (valueCase_ == (ValueOneofCase)(22))
					{
						num = 10;
						continue;
					}
					goto IL_0655;
				case 49:
					if (valueCase_ == (ValueOneofCase)(33))
					{
						num = 42;
						continue;
					}
					goto IL_0b1a;
				case 19:
					if (valueCase_ == (ValueOneofCase)(1))
					{
						num = 13;
						continue;
					}
					goto IL_0173;
				case 65:
					if (valueCase_ == (ValueOneofCase)(14))
					{
						num = 15;
						continue;
					}
					goto IL_0aa7;
				case 35:
					num2 ^= ((Cfg.Commoncondition.CultivationConditionBase)(this)).ChessCardPercent.GetHashCode();
					goto IL_026a;
				case 55:
					num2 ^= ((Cfg.Commoncondition.CultivationConditionBase)(this)).BoardEquipVtype.GetHashCode();
					goto IL_015d;
				case 57:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-201418147), (201418157)))
					{
						num = 32;
						continue;
					}
					goto IL_085b;
				case 70:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.CultivationConditionBase)(this)).CompleteCumulativeCultivate.GetHashCode()));
					goto IL_0131;
				case 50:
					if (valueCase_ == (ValueOneofCase)(11))
					{
						num = 36;
						continue;
					}
					goto IL_0b30;
				case 6:
					if (valueCase_ == (ValueOneofCase)(29))
					{
						num = 25;
						continue;
					}
					goto IL_080f;
				case 32:
					num2 ^= ((Cfg.Commoncondition.CultivationConditionBase)(this)).CellBoxActivation.GetHashCode();
					goto IL_085b;
				case 29:
					num2 ^= ((Cfg.Commoncondition.CultivationConditionBase)(this)).ShopBuyCard.GetHashCode();
					goto IL_08ba;
				case 42:
					num2 ^= ((Cfg.Commoncondition.CultivationConditionBase)(this)).BoardEquipCard.GetHashCode();
					goto IL_0b1a;
				case 39:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.CultivationConditionBase)(this)).LiveSuccess.GetHashCode()));
					goto IL_081a;
				case 58:
					num2 ^= ((Cfg.Commoncondition.CultivationConditionBase)(this)).CultivateRating.GetHashCode();
					goto IL_0601;
				default:
					num2 = 1;
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 60;
						continue;
					}
					goto IL_05de;
				case 61:
					if (valueCase_ == (ValueOneofCase)18)
					{
						num = 4;
						continue;
					}
					goto IL_09a5;
				case 30:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.CultivationConditionBase)(this)).BombPressure.GetHashCode()));
					goto IL_0520;
				case 34:
					if (valueCase_ == (ValueOneofCase)13)
					{
						num = 35;
						continue;
					}
					goto IL_026a;
				case 43:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 21;
						continue;
					}
					goto IL_0b04;
				case 16:
					if (valueCase_ == (ValueOneofCase)32)
					{
						num = 55;
						continue;
					}
					goto IL_015d;
				case 67:
					num2 ^= ((Cfg.Commoncondition.CultivationConditionBase)(this)).CompleteCultivate.GetHashCode();
					goto IL_0454;
				case 41:
					if (valueCase_ == (ValueOneofCase)(0x7FE0CA88 ^ 2145438343))
					{
						num = 18;
						continue;
					}
					goto IL_06a1;
				case 62:
					if (valueCase_ == (ValueOneofCase)(0x663CB294 ^ 1715253903))
					{
						num = 52;
						continue;
					}
					goto IL_06ac;
				case 69:
					num2 ^= ((Cfg.Commoncondition.CultivationConditionBase)(this)).TeamNum.GetHashCode();
					goto IL_040a;
				case 44:
					if (valueCase_ == (ValueOneofCase)34)
					{
						num = 68;
						continue;
					}
					goto IL_06ea;
				case 18:
					num2 ^= ((Cfg.Commoncondition.CultivationConditionBase)(this)).CompleteBattle.GetHashCode();
					goto IL_06a1;
				case 47:
					if (valueCase_ == (ValueOneofCase)6)
					{
						num = 66;
						continue;
					}
					goto IL_031a;
				case 68:
					num2 ^= ((Cfg.Commoncondition.CultivationConditionBase)(this)).BoardStar.GetHashCode();
					goto IL_06ea;
				case 1:
					if (valueCase_ == (ValueOneofCase)8)
					{
						num = 26;
						continue;
					}
					goto IL_0304;
				case 60:
					num2 ^= ((Cfg.Commoncondition.CultivationConditionBase)(this)).InquiryTaskProgress.GetHashCode();
					goto IL_05de;
				case 13:
					num2 ^= ((Cfg.Commoncondition.CultivationConditionBase)(this)).InquiryStoryProgress.GetHashCode();
					goto IL_0173;
				case 31:
					if (valueCase_ == (ValueOneofCase)(0x23965891 ^ 597055631))
					{
						num = 11;
						continue;
					}
					goto IL_024a;
				case 10:
					num2 ^= ((Cfg.Commoncondition.CultivationConditionBase)(this)).TeamScore.GetHashCode();
					goto IL_0655;
				case 22:
					if (valueCase_ == (ValueOneofCase)5)
					{
						num = 51;
						continue;
					}
					goto IL_04bc;
				case 40:
					{
						num2 ^= ((Cfg.Commoncondition.CultivationConditionBase)(this)).StatusCharacterPressure.GetHashCode();
						goto IL_0aee;
					}
					IL_040a:
					num = 12;
					continue;
					IL_0aa7:
					num = 5;
					continue;
					IL_0b30:
					num = 49;
					continue;
					IL_06ea:
					num = 31;
					continue;
					IL_0561:
					num = 34;
					continue;
					IL_06a1:
					num = 43;
					continue;
					IL_031a:
					num = 57;
					continue;
					IL_06ac:
					num = 64;
					continue;
					IL_05de:
					num = 7;
					continue;
					IL_024a:
					num = 38;
					continue;
					IL_0617:
					num = 47;
					continue;
					IL_085b:
					num = 2;
					continue;
					IL_015d:
					num = 65;
					continue;
					IL_026a:
					num = 50;
					continue;
					IL_0173:
					num = 41;
					continue;
					IL_0acd:
					num = 1;
					continue;
					IL_0b1a:
					num = 14;
					continue;
					IL_0655:
					num = 63;
					continue;
					IL_09f3:
					num = 0;
					continue;
					IL_080f:
					num = 45;
					continue;
					IL_09a5:
					num = 23;
					continue;
					IL_081a:
					num = 44;
					continue;
					IL_0304:
					num = 3;
					continue;
					IL_08ba:
					num = 62;
					continue;
					IL_0a84:
					num = 27;
					continue;
					IL_04bc:
					num = 17;
					continue;
					IL_0590:
					num = 6;
					continue;
					IL_08db:
					num = 37;
					continue;
					IL_0aee:
					num = 22;
					continue;
					IL_0601:
					num = 61;
					continue;
					IL_0131:
					num = 16;
					continue;
					IL_0520:
					num = 19;
					continue;
					IL_02c3:
					num = 8;
					continue;
					IL_0b04:
					num = 53;
					continue;
					IL_0454:
					num = 71;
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
						goto __obf_state_1178_default;
			__obf_state_1178_4:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-603827156), (603827175)))
				{
					goto __obf_state_1178_26;
				}
				goto IL_0e8d;
			__obf_state_1178_42:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)186)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).CultivateRating));
				goto IL_0759;
			__obf_state_1178_46:
				if (valueCase_ == (ValueOneofCase)8)
				{
					goto __obf_state_1178_38;
				}
				goto IL_0ce1;
			__obf_state_1178_10:
				if (valueCase_ == (ValueOneofCase)(24))
				{
					goto __obf_state_1178_36;
				}
				goto IL_0f6a;
			__obf_state_1178_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).Attribute));
				goto IL_0ca6;
			__obf_state_1178_70:
				if (valueCase_ == (ValueOneofCase)(20))
				{
					goto __obf_state_1178_6;
				}
				goto IL_01ca;
			__obf_state_1178_30:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-890109571), (890109613)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).AttributeGrade));
				goto IL_0764;
			__obf_state_1178_47:
				if (valueCase_ == (ValueOneofCase)(12))
				{
					goto __obf_state_1178_22;
				}
				goto IL_0be2;
			__obf_state_1178_default:
				if (valueCase_ == (ValueOneofCase)(1))
				{
					goto __obf_state_1178_53;
				}
				goto IL_0313;
			__obf_state_1178_60:
				if (valueCase_ == (ValueOneofCase)(35))
				{
					goto __obf_state_1178_5;
				}
				goto IL_0351;
			__obf_state_1178_7:
				if (valueCase_ == (ValueOneofCase)9)
				{
					goto __obf_state_1178_20;
				}
				goto IL_0382;
			__obf_state_1178_28:
				if (valueCase_ == (ValueOneofCase)(33))
				{
					goto __obf_state_1178_35;
				}
				goto IL_0ece;
			__obf_state_1178_64:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1178_35:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((399458781), (399458647)))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).BoardEquipCard));
				goto IL_0ece;
			__obf_state_1178_39:
				if (valueCase_ == (ValueOneofCase)(0x23965891 ^ 597055631))
				{
					goto __obf_state_1178_1;
				}
				goto IL_0c1e;
			__obf_state_1178_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(130))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).BoardEquipVtype));
				goto IL_0257;
			__obf_state_1178_54:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-1705688535), (-2088206810)))
				{
					goto __obf_state_1178_23;
				}
				goto IL_0ef9;
			__obf_state_1178_43:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).FansCount));
				goto IL_0cec;
			__obf_state_1178_13:
				if (valueCase_ == (ValueOneofCase)6)
				{
					goto __obf_state_1178_44;
				}
				goto IL_031e;
			__obf_state_1178_41:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)90)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).ChessCardActivation));
				goto IL_0908;
			__obf_state_1178_51:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)106)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).ChessCardPercent));
				goto IL_026d;
			__obf_state_1178_32:
				if (valueCase_ == (ValueOneofCase)(0x7FE0CA88 ^ 2145438343))
				{
					goto __obf_state_1178_52;
				}
				goto IL_0346;
			__obf_state_1178_23:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(178))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).TeamScore));
				goto IL_0ef9;
			__obf_state_1178_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)162)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).CumulativeCoreBoxActivation));
				goto IL_01ca;
			__obf_state_1178_26:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-481641651), (-481641513)))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).BombPressure));
				goto IL_0e8d;
			__obf_state_1178_24:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(218))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).VtuberOutSiderBattleStory));
				goto IL_0720;
			__obf_state_1178_22:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)98)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).LiveSuccess));
				goto IL_0be2;
			__obf_state_1178_31:
				if (valueCase_ == (ValueOneofCase)3)
				{
					goto __obf_state_1178_43;
				}
				goto IL_0cec;
			__obf_state_1178_63:
				if (valueCase_ == (ValueOneofCase)17)
				{
					goto __obf_state_1178_58;
				}
				goto IL_0e25;
			__obf_state_1178_19:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1493720069), (-1493719923)))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).BoardStar));
				goto IL_04d4;
			__obf_state_1178_59:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(58))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).ShopBuyCard));
				goto IL_07a1;
			__obf_state_1178_34:
				if (valueCase_ == (ValueOneofCase)7)
				{
					goto __obf_state_1178_59;
				}
				goto IL_07a1;
			__obf_state_1178_9:
				if (valueCase_ == (ValueOneofCase)32)
				{
					goto __obf_state_1178_2;
				}
				goto IL_0257;
			__obf_state_1178_18:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Add((1343776737), (-1343776723)))
				{
					goto __obf_state_1178_48;
				}
				goto IL_0631;
			__obf_state_1178_20:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(0x21E7AF9D ^ 568831959))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).CharacterSkillNum));
				goto IL_0382;
			__obf_state_1178_29:
				if (valueCase_ == (ValueOneofCase)(29))
				{
					goto __obf_state_1178_49;
				}
				goto IL_0413;
			__obf_state_1178_62:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((1470916642), (1470916667)))
				{
					goto __obf_state_1178_55;
				}
				goto IL_0329;
			__obf_state_1178_53:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).InquiryStoryProgress));
				goto IL_0313;
			__obf_state_1178_55:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)202)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).StatusCharacterPressure));
				goto IL_0329;
			__obf_state_1178_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-420831899), (-420831849)))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).CardSpendPoint));
				goto IL_0c1e;
			__obf_state_1178_52:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(122))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).CompleteBattle));
				goto IL_0346;
			__obf_state_1178_65:
				if (valueCase_ == (ValueOneofCase)13)
				{
					goto __obf_state_1178_51;
				}
				goto IL_026d;
			__obf_state_1178_17:
				if (valueCase_ == (ValueOneofCase)34)
				{
					goto __obf_state_1178_19;
				}
				goto IL_04d4;
			__obf_state_1178_49:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)234)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).CompleteDifficultyScript));
				goto IL_0413;
			__obf_state_1178_58:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((399458781), (399458647)))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).CompleteCumulativeCultivate));
				goto IL_0e25;
			__obf_state_1178_61:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Add((2018297415), (-2018297411)))
				{
					goto __obf_state_1178_15;
				}
				goto IL_0ca6;
			__obf_state_1178_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)170)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).TeamNum));
				goto IL_04a9;
			__obf_state_1178_25:
				if (valueCase_ == (ValueOneofCase)(26))
				{
					goto __obf_state_1178_67;
				}
				goto IL_0f04;
			__obf_state_1178_33:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)250)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).GainPoint));
				goto IL_063c;
			__obf_state_1178_36:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1014709461), (-1014709267)))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).UsedIPIDFinshScript));
				goto IL_0f6a;
			__obf_state_1178_56:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((1715253908), (1715253903)))
				{
					goto __obf_state_1178_24;
				}
				goto IL_0720;
			__obf_state_1178_57:
				if (valueCase_ == (ValueOneofCase)28)
				{
					goto __obf_state_1178_50;
				}
				goto IL_03ae;
			__obf_state_1178_67:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(210))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).VtuberOutSiderFavorability));
				goto IL_0f04;
			__obf_state_1178_12:
				if (valueCase_ == (ValueOneofCase)(11))
				{
					goto __obf_state_1178_41;
				}
				goto IL_0908;
			__obf_state_1178_3:
				if (valueCase_ == (ValueOneofCase)(10))
				{
					goto __obf_state_1178_21;
				}
				goto IL_0796;
			__obf_state_1178_38:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)66)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).CellBoxUnlockCell));
				goto IL_0ce1;
			__obf_state_1178_48:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1108619749), (-1108619635)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).LeaderAttributeValue));
				goto IL_0631;
			__obf_state_1178_14:
				if (valueCase_ == (ValueOneofCase)(31))
				{
					goto __obf_state_1178_33;
				}
				goto IL_063c;
			__obf_state_1178_45:
				if (valueCase_ == (ValueOneofCase)16)
				{
					goto __obf_state_1178_0;
				}
				goto IL_0231;
			__obf_state_1178_11:
				if (_unknownFields != null)
				{
					goto __obf_state_1178_64;
				}
				return;
			__obf_state_1178_27:
				if (valueCase_ == (ValueOneofCase)2)
				{
					goto __obf_state_1178_68;
				}
				goto IL_035c;
			__obf_state_1178_40:
				if (valueCase_ == (ValueOneofCase)5)
				{
					goto __obf_state_1178_30;
				}
				goto IL_0764;
			__obf_state_1178_16:
				if (valueCase_ == (ValueOneofCase)(21))
				{
					goto __obf_state_1178_8;
				}
				goto IL_04a9;
			__obf_state_1178_44:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(50))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).ExperienceCard));
				goto IL_031e;
			__obf_state_1178_50:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(226))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).VtuberOutSiderBattleCondition));
				goto IL_03ae;
			__obf_state_1178_66:
				if (valueCase_ == (ValueOneofCase)18)
				{
					goto __obf_state_1178_69;
				}
				goto IL_07cd;
			__obf_state_1178_68:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).InquiryTaskProgress));
				goto IL_035c;
			__obf_state_1178_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(130))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).CompleteCultivate));
				goto IL_0231;
			__obf_state_1178_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(154))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).CardFeatureActive));
				goto IL_0351;
			__obf_state_1178_71:
				if (valueCase_ == (ValueOneofCase)23)
				{
					goto __obf_state_1178_42;
				}
				goto IL_0759;
			__obf_state_1178_69:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(146))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).UsedCardCommonBattle));
				goto IL_07cd;
			__obf_state_1178_21:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)82)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).CellBoxActivation));
					goto IL_0796;
				}
			IL_0c1e:
				goto __obf_state_1178_14;
			IL_07cd:
				goto __obf_state_1178_4;
			IL_0f6a:
				goto __obf_state_1178_62;
			IL_035c:
				goto __obf_state_1178_31;
			IL_0ece:
				goto __obf_state_1178_17;
			IL_0231:
				goto __obf_state_1178_63;
			IL_0382:
				goto __obf_state_1178_3;
			IL_0796:
				goto __obf_state_1178_12;
			IL_0e8d:
				goto __obf_state_1178_70;
			IL_03ae:
				goto __obf_state_1178_29;
			IL_0351:
				goto __obf_state_1178_11;
			IL_063c:
				goto __obf_state_1178_9;
			IL_0f04:
				goto __obf_state_1178_56;
			IL_04a9:
				goto __obf_state_1178_54;
			IL_0ce1:
				goto __obf_state_1178_7;
			IL_0313:
				goto __obf_state_1178_27;
			IL_0329:
				goto __obf_state_1178_25;
			IL_0be2:
				goto __obf_state_1178_65;
			IL_0413:
				goto __obf_state_1178_39;
			IL_0631:
				goto __obf_state_1178_32;
			IL_0764:
				goto __obf_state_1178_13;
			IL_07a1:
				goto __obf_state_1178_46;
			IL_04d4:
				goto __obf_state_1178_60;
			IL_0759:
				goto __obf_state_1178_10;
			IL_0e25:
				goto __obf_state_1178_66;
			IL_01ca:
				goto __obf_state_1178_16;
			IL_0720:
				goto __obf_state_1178_57;
			IL_0346:
				goto __obf_state_1178_45;
			IL_026d:
				goto __obf_state_1178_18;
			IL_0908:
				goto __obf_state_1178_47;
			IL_0ca6:
				goto __obf_state_1178_40;
			IL_031e:
				goto __obf_state_1178_34;
			IL_0cec:
				goto __obf_state_1178_61;
			IL_0ef9:
				goto __obf_state_1178_71;
			IL_0257:
				goto __obf_state_1178_28;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 14;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 48:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).LeaderAttributeValue))));
					goto IL_0cb8;
				case 18:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).BombPressure));
					goto IL_0cfc;
				case 42:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).CellBoxUnlockCell))));
					goto IL_0793;
				case 46:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).CellBoxActivation))));
					goto IL_039f;
				case 58:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).GainPoint));
					goto IL_0571;
				case 67:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).ChessCardActivation));
					goto IL_0394;
				case 50:
					if (_unknownFields != null)
					{
						num = 30;
						continue;
					}
					break;
				case 6:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).CompleteCumulativeCultivate))));
					goto IL_077d;
				case 49:
					if (valueCase_ == (ValueOneofCase)(25))
					{
						num = 29;
						continue;
					}
					goto IL_0729;
				case 0:
					if (valueCase_ == (ValueOneofCase)(14))
					{
						num = 48;
						continue;
					}
					goto IL_0cb8;
				case 5:
					if (valueCase_ == (ValueOneofCase)(24))
					{
						num = 23;
						continue;
					}
					goto IL_05a2;
				case 2:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).VtuberOutSiderBattleStory));
					goto IL_01b0;
				case 62:
					if (valueCase_ == (ValueOneofCase)(26))
					{
						num = 25;
						continue;
					}
					goto IL_0550;
				case 33:
					if (valueCase_ == (ValueOneofCase)18)
					{
						num = 51;
						continue;
					}
					goto IL_0679;
				case 57:
					if (valueCase_ == (ValueOneofCase)(4))
					{
						num = 69;
						continue;
					}
					goto IL_0597;
				case 3:
					if (valueCase_ == (ValueOneofCase)7)
					{
						num = 12;
						continue;
					}
					goto IL_071e;
				case 44:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).FansCount));
					goto IL_034b;
				case 24:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).BoardEquipVtype));
					goto IL_0d73;
				case 40:
					if (valueCase_ == (ValueOneofCase)8)
					{
						num = 42;
						continue;
					}
					goto IL_0793;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).ExperienceCard));
					goto IL_07d0;
				case 56:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).CumulativeCoreBoxActivation));
					goto IL_03aa;
				case 7:
					if (valueCase_ == (ValueOneofCase)(31))
					{
						num = 58;
						continue;
					}
					goto IL_0571;
				case 38:
					if (valueCase_ == (ValueOneofCase)(1))
					{
						num = 20;
						continue;
					}
					goto IL_0566;
				case 19:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).LiveSuccess));
					goto IL_0708;
				case 30:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 22:
					if (valueCase_ == (ValueOneofCase)(35))
					{
						num = 68;
						continue;
					}
					goto IL_06dc;
				case 59:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).InquiryTaskProgress));
					goto IL_0b36;
				case 20:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).InquiryStoryProgress))));
					goto IL_0566;
				case 63:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).BoardEquipCard))));
					goto IL_0b41;
				case 8:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((2145438344), (2145438343)))
					{
						num = 28;
						continue;
					}
					goto IL_0a3c;
				case 11:
					if (valueCase_ == (ValueOneofCase)3)
					{
						num = 44;
						continue;
					}
					goto IL_034b;
				case 66:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).BoardStar));
					goto IL_096f;
				case 9:
					if (valueCase_ == (ValueOneofCase)28)
					{
						num = 43;
						continue;
					}
					goto IL_087b;
				case 37:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((1715253908), (1715253903)))
					{
						num = 2;
						continue;
					}
					goto IL_01b0;
				case 52:
					if (valueCase_ == (ValueOneofCase)6)
					{
						num = 4;
						continue;
					}
					goto IL_07d0;
				case 28:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).CompleteBattle))));
					goto IL_0a3c;
				case 70:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).TeamScore))));
					goto IL_04e1;
				case 41:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).CultivateRating))));
					goto IL_0da1;
				case 64:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 67;
						continue;
					}
					goto IL_0394;
				case 10:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-1712765078), (1712765111)))
					{
						num = 63;
						continue;
					}
					goto IL_0b41;
				case 55:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).AttributeGrade));
					goto IL_0d07;
				case 69:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).Attribute));
					goto IL_0597;
				case 54:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).ChessCardPercent))));
					goto IL_0b61;
				case 25:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).VtuberOutSiderFavorability));
					goto IL_0550;
				case 53:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).CardSpendPoint));
					goto IL_0d52;
				case 34:
					if (valueCase_ == (ValueOneofCase)(19))
					{
						num = 18;
						continue;
					}
					goto IL_0cfc;
				case 35:
					if (valueCase_ == (ValueOneofCase)32)
					{
						num = 24;
						continue;
					}
					goto IL_0d73;
				case 21:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).TeamNum));
					goto IL_0d12;
				case 29:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).StatusCharacterPressure));
					goto IL_0729;
				case 61:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-225272162), (225272183)))
					{
						num = 21;
						continue;
					}
					goto IL_0d12;
				case 47:
					if (valueCase_ == (ValueOneofCase)16)
					{
						num = 31;
						continue;
					}
					goto IL_0d5d;
				case 31:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).CompleteCultivate))))));
					goto IL_0d5d;
				default:
					num2 = 0;
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 59;
						continue;
					}
					goto IL_0b36;
				case 32:
					if (valueCase_ == (ValueOneofCase)(12))
					{
						num = 19;
						continue;
					}
					goto IL_0708;
				case 13:
					if (valueCase_ == (ValueOneofCase)(29))
					{
						num = 60;
						continue;
					}
					goto IL_0d47;
				case 65:
					if (valueCase_ == (ValueOneofCase)13)
					{
						num = 54;
						continue;
					}
					goto IL_0b61;
				case 1:
					if (valueCase_ == (ValueOneofCase)(22))
					{
						num = 70;
						continue;
					}
					goto IL_04e1;
				case 15:
					if (valueCase_ == (ValueOneofCase)17)
					{
						num = 6;
						continue;
					}
					goto IL_077d;
				case 17:
					if (valueCase_ == (ValueOneofCase)5)
					{
						num = 55;
						continue;
					}
					goto IL_0d07;
				case 45:
					if (valueCase_ == (ValueOneofCase)(0x23965891 ^ 597055631))
					{
						num = 53;
						continue;
					}
					goto IL_0d52;
				case 68:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).CardFeatureActive))))));
					goto IL_06dc;
				case 71:
					if (valueCase_ == (ValueOneofCase)(10))
					{
						num = 46;
						continue;
					}
					goto IL_039f;
				case 12:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).ShopBuyCard));
					goto IL_071e;
				case 39:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).CharacterSkillNum))))));
					goto IL_0af0;
				case 26:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-875938825), (1760768908)))
					{
						num = 56;
						continue;
					}
					goto IL_03aa;
				case 43:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).VtuberOutSiderBattleCondition));
					goto IL_087b;
				case 27:
					if (valueCase_ == (ValueOneofCase)23)
					{
						num = 41;
						continue;
					}
					goto IL_0da1;
				case 51:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).UsedCardCommonBattle));
					goto IL_0679;
				case 36:
					if (valueCase_ == (ValueOneofCase)9)
					{
						num = 39;
						continue;
					}
					goto IL_0af0;
				case 16:
					if (valueCase_ == (ValueOneofCase)34)
					{
						num = 66;
						continue;
					}
					goto IL_096f;
				case 23:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).UsedIPIDFinshScript));
					goto IL_05a2;
				case 60:
					{
						num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Commoncondition.CultivationConditionBase)(this)).CompleteDifficultyScript));
						goto IL_0d47;
					}
					IL_071e:
					num = 37;
					continue;
					IL_039f:
					num = 47;
					continue;
					IL_0597:
					num = 5;
					continue;
					IL_0af0:
					num = 40;
					continue;
					IL_0679:
					num = 15;
					continue;
					IL_0793:
					num = 50;
					continue;
					IL_0550:
					num = 22;
					continue;
					IL_0d47:
					num = 61;
					continue;
					IL_01b0:
					num = 27;
					continue;
					IL_0d5d:
					num = 11;
					continue;
					IL_05a2:
					num = 65;
					continue;
					IL_0d12:
					num = 32;
					continue;
					IL_0cfc:
					num = 38;
					continue;
					IL_0d52:
					num = 3;
					continue;
					IL_0b61:
					num = 64;
					continue;
					IL_0d07:
					num = 7;
					continue;
					IL_0da1:
					num = 33;
					continue;
					IL_04e1:
					num = 26;
					continue;
					IL_0729:
					num = 17;
					continue;
					IL_077d:
					num = 35;
					continue;
					IL_087b:
					num = 52;
					continue;
					IL_096f:
					num = 45;
					continue;
					IL_0cb8:
					num = 9;
					continue;
					IL_0a3c:
					num = 57;
					continue;
					IL_0b41:
					num = 36;
					continue;
					IL_0b36:
					num = 49;
					continue;
					IL_06dc:
					num = 13;
					continue;
					IL_0708:
					num = 16;
					continue;
					IL_0394:
					num = 10;
					continue;
					IL_0566:
					num = 8;
					continue;
					IL_03aa:
					num = 34;
					continue;
					IL_07d0:
					num = 71;
					continue;
					IL_0571:
					num = 62;
					continue;
					IL_0d73:
					num = 0;
					continue;
					IL_034b:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CultivationConditionBase other)
		{
			if (other == null)
			{
				return;
			}
			int num = 41;
			while (true)
			{
				switch (num)
				{
				case 76:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).LeaderAttributeValue = (Cfg.Commoncondition.LeaderAttributeValue)(new LeaderAttributeValue());
					goto IL_0a4c;
				case 5:
					((Cfg.Commoncondition.CharacterSkillNum)(((Cfg.Commoncondition.CultivationConditionBase)(this)).CharacterSkillNum)).MergeFrom((Cfg.Commoncondition.CharacterSkillNum)(((Cfg.Commoncondition.CultivationConditionBase)(other)).CharacterSkillNum));
					goto IL_0e00;
				case 91:
					((Cfg.Commoncondition.BoardEquipVtype)(((Cfg.Commoncondition.CultivationConditionBase)(this)).BoardEquipVtype)).MergeFrom((Cfg.Commoncondition.BoardEquipVtype)(((Cfg.Commoncondition.CultivationConditionBase)(other)).BoardEquipVtype));
					goto IL_0e00;
				case 11:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).TeamScore = (Cfg.Commoncondition.TeamScore)(new TeamScore());
					goto IL_0e77;
				case 93:
					if (((Cfg.Commoncondition.CultivationConditionBase)(this)).CompleteCultivate == null)
					{
						num = 97;
						break;
					}
					goto IL_1053;
				case 4:
					((Cfg.Commoncondition.CellBoxUnlockCell)(((Cfg.Commoncondition.CultivationConditionBase)(this)).CellBoxUnlockCell)).MergeFrom((Cfg.Commoncondition.CellBoxUnlockCell)(((Cfg.Commoncondition.CultivationConditionBase)(other)).CellBoxUnlockCell));
					goto IL_0e00;
				case 27:
					if (((Cfg.Commoncondition.CultivationConditionBase)(this)).Attribute == null)
					{
						num = 78;
						break;
					}
					goto IL_0ece;
				case 18:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).InquiryStoryProgress = (Cfg.Commoncondition.InquiryStoryProgress)(new InquiryStoryProgress());
					goto IL_01f8;
				case 77:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).ExperienceCard = (Cfg.Commoncondition.ExperienceCard)(new ExperienceCard());
					goto IL_0ae3;
				case 106:
					((Cfg.Commoncondition.VtuberOutSiderBattleStory)(((Cfg.Commoncondition.CultivationConditionBase)(this)).VtuberOutSiderBattleStory)).MergeFrom((Cfg.Commoncondition.VtuberOutSiderBattleStory)(((Cfg.Commoncondition.CultivationConditionBase)(other)).VtuberOutSiderBattleStory));
					goto IL_0e00;
				case 61:
					if (((Cfg.Commoncondition.CultivationConditionBase)(this)).LiveSuccess == null)
					{
						num = 98;
						break;
					}
					goto IL_083a;
				case 64:
					((Cfg.Commoncondition.BoardStar)(((Cfg.Commoncondition.CultivationConditionBase)(this)).BoardStar)).MergeFrom((Cfg.Commoncondition.BoardStar)(((Cfg.Commoncondition.CultivationConditionBase)(other)).BoardStar));
					goto IL_0e00;
				case 71:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).UsedCardCommonBattle = (Cfg.Commoncondition.UsedCardCommonBattle)(new UsedCardCommonBattle());
					goto IL_0a6d;
				case 10:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).StatusCharacterPressure = (Cfg.Commoncondition.StatusCharacterPressure)(new StatusCharacterPressure());
					goto IL_0e4b;
				case 3:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).ShopBuyCard = (Cfg.Commoncondition.ShopBuyCard)(new ShopBuyCard());
					goto IL_0fe9;
				case 8:
					if (((Cfg.Commoncondition.CultivationConditionBase)(this)).ChessCardPercent == null)
					{
						num = 12;
						break;
					}
					goto IL_10ca;
				case 9:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).BombPressure = (Cfg.Commoncondition.BombPressure)(new BombPressure());
					goto IL_0ed9;
				case 15:
					if (((Cfg.Commoncondition.CultivationConditionBase)(this)).BoardEquipVtype == null)
					{
						num = 29;
						break;
					}
					goto IL_0ca7;
				case 81:
					if (((Cfg.Commoncondition.CultivationConditionBase)(this)).CardSpendPoint == null)
					{
						num = 85;
						break;
					}
					goto IL_0573;
				case 89:
					((Cfg.Commoncondition.CompleteDifficultyScript)(((Cfg.Commoncondition.CultivationConditionBase)(this)).CompleteDifficultyScript)).MergeFrom((Cfg.Commoncondition.CompleteDifficultyScript)(((Cfg.Commoncondition.CultivationConditionBase)(other)).CompleteDifficultyScript));
					goto IL_0e00;
				case 26:
					((Cfg.Commoncondition.ShopBuyCard)(((Cfg.Commoncondition.CultivationConditionBase)(this)).ShopBuyCard)).MergeFrom((Cfg.Commoncondition.ShopBuyCard)(((Cfg.Commoncondition.CultivationConditionBase)(other)).ShopBuyCard));
					goto IL_0e00;
				case 2:
					((Cfg.Commoncondition.CellBoxActivation)(((Cfg.Commoncondition.CultivationConditionBase)(this)).CellBoxActivation)).MergeFrom((Cfg.Commoncondition.CellBoxActivation)(((Cfg.Commoncondition.CultivationConditionBase)(other)).CellBoxActivation));
					goto IL_0e00;
				case 103:
					((Cfg.Commoncondition.UsedCardCommonBattle)(((Cfg.Commoncondition.CultivationConditionBase)(this)).UsedCardCommonBattle)).MergeFrom((Cfg.Commoncondition.UsedCardCommonBattle)(((Cfg.Commoncondition.CultivationConditionBase)(other)).UsedCardCommonBattle));
					goto IL_0e00;
				case 92:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).VtuberOutSiderFavorability = (Cfg.Commoncondition.VtuberOutSiderFavorability)(new VtuberOutSiderFavorability());
					goto IL_0308;
				case 47:
					if (((Cfg.Commoncondition.CultivationConditionBase)(this)).StatusCharacterPressure == null)
					{
						num = 10;
						break;
					}
					goto IL_0e4b;
				case 87:
					if (((Cfg.Commoncondition.CultivationConditionBase)(this)).CellBoxUnlockCell == null)
					{
						num = 20;
						break;
					}
					goto IL_057e;
				case 104:
					((Cfg.Commoncondition.StatusCharacterPressure)(((Cfg.Commoncondition.CultivationConditionBase)(this)).StatusCharacterPressure)).MergeFrom((Cfg.Commoncondition.StatusCharacterPressure)(((Cfg.Commoncondition.CultivationConditionBase)(other)).StatusCharacterPressure));
					goto IL_0e00;
				case 94:
					if (((Cfg.Commoncondition.CultivationConditionBase)(this)).CardFeatureActive == null)
					{
						num = 99;
						break;
					}
					goto IL_0c27;
				case 42:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).ChessCardActivation = (Cfg.Commoncondition.ChessCardActivation)(new ChessCardActivation());
					goto IL_1149;
				case 100:
					if (((Cfg.Commoncondition.CultivationConditionBase)(this)).TeamNum == null)
					{
						num = 58;
						break;
					}
					goto IL_0fd3;
				case 60:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).CharacterSkillNum = (Cfg.Commoncondition.CharacterSkillNum)(new CharacterSkillNum());
					goto IL_0ec3;
				case 39:
					((Cfg.Commoncondition.TeamNum)(((Cfg.Commoncondition.CultivationConditionBase)(this)).TeamNum)).MergeFrom((Cfg.Commoncondition.TeamNum)(((Cfg.Commoncondition.CultivationConditionBase)(other)).TeamNum));
					goto IL_0e00;
				case 22:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).CultivateRating = (Cfg.Commoncondition.CultivateRating)(new CultivateRating());
					goto IL_0779;
				case 32:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).FansCount = (Cfg.Commoncondition.FansCount)(new FansCount());
					goto IL_0cb2;
				case 31:
					((Cfg.Commoncondition.FansCount)(((Cfg.Commoncondition.CultivationConditionBase)(this)).FansCount)).MergeFrom((Cfg.Commoncondition.FansCount)(((Cfg.Commoncondition.CultivationConditionBase)(other)).FansCount));
					goto IL_0e00;
				case 28:
					if (((Cfg.Commoncondition.CultivationConditionBase)(this)).ExperienceCard == null)
					{
						num = 77;
						break;
					}
					goto IL_0ae3;
				case 74:
					((Cfg.Commoncondition.CompleteCultivate)(((Cfg.Commoncondition.CultivationConditionBase)(this)).CompleteCultivate)).MergeFrom((Cfg.Commoncondition.CompleteCultivate)(((Cfg.Commoncondition.CultivationConditionBase)(other)).CompleteCultivate));
					goto IL_0e00;
				case 90:
					if (((Cfg.Commoncondition.CultivationConditionBase)(this)).UsedIPIDFinshScript == null)
					{
						num = 24;
						break;
					}
					goto IL_0328;
				case 35:
					((Cfg.Commoncondition.InquiryStoryProgress)(((Cfg.Commoncondition.CultivationConditionBase)(this)).InquiryStoryProgress)).MergeFrom((Cfg.Commoncondition.InquiryStoryProgress)(((Cfg.Commoncondition.CultivationConditionBase)(other)).InquiryStoryProgress));
					goto IL_0e00;
				case 12:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).ChessCardPercent = (Cfg.Commoncondition.ChessCardPercent)(new ChessCardPercent());
					goto IL_10ca;
				case 95:
					if (((Cfg.Commoncondition.CultivationConditionBase)(this)).AttributeGrade == null)
					{
						num = 1;
						break;
					}
					goto IL_05aa;
				case 24:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).UsedIPIDFinshScript = (Cfg.Commoncondition.UsedIPIDFinshScript)(new UsedIPIDFinshScript());
					goto IL_0328;
				case 98:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).LiveSuccess = (Cfg.Commoncondition.LiveSuccess)(new LiveSuccess());
					goto IL_083a;
				case 53:
					if (((Cfg.Commoncondition.CultivationConditionBase)(this)).BombPressure == null)
					{
						num = 9;
						break;
					}
					goto IL_0ed9;
				case 33:
					((Cfg.Commoncondition.LeaderAttributeValue)(((Cfg.Commoncondition.CultivationConditionBase)(this)).LeaderAttributeValue)).MergeFrom((Cfg.Commoncondition.LeaderAttributeValue)(((Cfg.Commoncondition.CultivationConditionBase)(other)).LeaderAttributeValue));
					goto IL_0e00;
				case 1:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).AttributeGrade = (Cfg.Commoncondition.AttributeGrade)(new AttributeGrade());
					goto IL_05aa;
				case 78:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).Attribute = (Cfg.Commoncondition.Attribute)(new Attribute());
					goto IL_0ece;
				case 62:
					if (((Cfg.Commoncondition.CultivationConditionBase)(this)).VtuberOutSiderBattleCondition == null)
					{
						num = 48;
						break;
					}
					goto IL_0277;
				case 82:
					if (((Cfg.Commoncondition.CultivationConditionBase)(this)).UsedCardCommonBattle == null)
					{
						num = 71;
						break;
					}
					goto IL_0a6d;
				case 69:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).CompleteDifficultyScript = (Cfg.Commoncondition.CompleteDifficultyScript)(new CompleteDifficultyScript());
					goto IL_0dcb;
				default:
				{
					ValueOneofCase valueOneofCase = ((Cfg.Commoncondition.CultivationConditionBase)(other)).ValueCase;
					switch (valueOneofCase - ExprUtility.Xor((-2097817526), (-2097817525)))
					{
					case ValueOneofCase.BoardEquipCard:
						num = 52;
						goto end_IL_000c;
					case ValueOneofCase.StatusCharacterPressure:
						num = 13;
						goto end_IL_000c;
					case ValueOneofCase.CardSpendPoint:
						num = 30;
						goto end_IL_000c;
					case ValueOneofCase.FansCount:
						num = 27;
						goto end_IL_000c;
					case ValueOneofCase.InquiryTaskProgress:
						num = 68;
						goto end_IL_000c;
					case ValueOneofCase.AttributeGrade:
						num = 28;
						goto end_IL_000c;
					case ValueOneofCase.CumulativeCoreBoxActivation:
						num = 100;
						goto end_IL_000c;
					case ValueOneofCase.ExperienceCard:
						num = 75;
						goto end_IL_000c;
					case ValueOneofCase.VtuberOutSiderBattleCondition:
						num = 45;
						goto end_IL_000c;
					case ValueOneofCase.ChessCardPercent:
						num = 50;
						goto end_IL_000c;
					case ValueOneofCase.VtuberOutSiderFavorability:
						num = 73;
						goto end_IL_000c;
					case ValueOneofCase.UsedIPIDFinshScript:
						num = 47;
						goto end_IL_000c;
					case ValueOneofCase.VtuberOutSiderBattleStory:
						num = 62;
						goto end_IL_000c;
					case ValueOneofCase.CompleteDifficultyScript:
						num = 81;
						goto end_IL_000c;
					case ValueOneofCase.CellBoxUnlockCell:
						num = 36;
						goto end_IL_000c;
					case ValueOneofCase.BombPressure:
						num = 105;
						goto end_IL_000c;
					case ValueOneofCase.LeaderAttributeValue:
						num = 55;
						goto end_IL_000c;
					case ValueOneofCase.BoardStar:
						num = 94;
						goto end_IL_000c;
					case ValueOneofCase.CompleteCumulativeCultivate:
						num = 82;
						goto end_IL_000c;
					case ValueOneofCase.LiveSuccess:
						num = 8;
						goto end_IL_000c;
					case ValueOneofCase.None:
						num = 19;
						goto end_IL_000c;
					case ValueOneofCase.GainPoint:
						num = 15;
						goto end_IL_000c;
					case ValueOneofCase.Attribute:
						num = 95;
						goto end_IL_000c;
					case ValueOneofCase.CharacterSkillNum:
						num = 16;
						goto end_IL_000c;
					case ValueOneofCase.CompleteCultivate:
						num = 86;
						goto end_IL_000c;
					case ValueOneofCase.InquiryStoryProgress:
						num = 80;
						goto end_IL_000c;
					case ValueOneofCase.CompleteBattle:
						num = 93;
						goto end_IL_000c;
					case ValueOneofCase.TeamScore:
						num = 21;
						goto end_IL_000c;
					case ValueOneofCase.TeamNum:
						num = 88;
						goto end_IL_000c;
					case ValueOneofCase.CultivateRating:
						num = 90;
						goto end_IL_000c;
					case ValueOneofCase.BoardEquipVtype:
						num = 38;
						goto end_IL_000c;
					case ValueOneofCase.ChessCardActivation:
						num = 61;
						goto end_IL_000c;
					case ValueOneofCase.ShopBuyCard:
						num = 87;
						goto end_IL_000c;
					case ValueOneofCase.CellBoxActivation:
						num = 40;
						goto end_IL_000c;
					case ValueOneofCase.UsedCardCommonBattle:
						num = 53;
						goto end_IL_000c;
					}
					goto IL_0e00;
				}
				case 80:
					if (((Cfg.Commoncondition.CultivationConditionBase)(this)).InquiryTaskProgress == null)
					{
						num = 66;
						break;
					}
					goto IL_10eb;
				case 73:
					if (((Cfg.Commoncondition.CultivationConditionBase)(this)).VtuberOutSiderBattleStory == null)
					{
						num = 23;
						break;
					}
					goto IL_0589;
				case 66:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).InquiryTaskProgress = (Cfg.Commoncondition.InquiryTaskProgress)(new InquiryTaskProgress());
					goto IL_10eb;
				case 70:
					((Cfg.Commoncondition.CompleteBattle)(((Cfg.Commoncondition.CultivationConditionBase)(this)).CompleteBattle)).MergeFrom((Cfg.Commoncondition.CompleteBattle)(((Cfg.Commoncondition.CultivationConditionBase)(other)).CompleteBattle));
					goto IL_0e00;
				case 72:
					((Cfg.Commoncondition.VtuberOutSiderFavorability)(((Cfg.Commoncondition.CultivationConditionBase)(this)).VtuberOutSiderFavorability)).MergeFrom((Cfg.Commoncondition.VtuberOutSiderFavorability)(((Cfg.Commoncondition.CultivationConditionBase)(other)).VtuberOutSiderFavorability));
					goto IL_0e00;
				case 63:
					((Cfg.Commoncondition.CardFeatureActive)(((Cfg.Commoncondition.CultivationConditionBase)(this)).CardFeatureActive)).MergeFrom((Cfg.Commoncondition.CardFeatureActive)(((Cfg.Commoncondition.CultivationConditionBase)(other)).CardFeatureActive));
					goto IL_0e00;
				case 97:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).CompleteCultivate = (Cfg.Commoncondition.CompleteCultivate)(new CompleteCultivate());
					goto IL_1053;
				case 45:
					if (((Cfg.Commoncondition.CultivationConditionBase)(this)).CompleteDifficultyScript == null)
					{
						num = 69;
						break;
					}
					goto IL_0dcb;
				case 7:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).CellBoxActivation = (Cfg.Commoncondition.CellBoxActivation)(new CellBoxActivation());
					goto IL_0fb3;
				case 56:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).CompleteCumulativeCultivate = (Cfg.Commoncondition.CompleteCumulativeCultivate)(new CompleteCumulativeCultivate());
					goto IL_097c;
				case 43:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).CumulativeCoreBoxActivation = (Cfg.Commoncondition.CumulativeCoreBoxActivation)(new CumulativeCoreBoxActivation());
					goto IL_0b8c;
				case 36:
					if (((Cfg.Commoncondition.CultivationConditionBase)(this)).CharacterSkillNum == null)
					{
						num = 60;
						break;
					}
					goto IL_0ec3;
				case 29:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).BoardEquipVtype = (Cfg.Commoncondition.BoardEquipVtype)(new BoardEquipVtype());
					goto IL_0ca7;
				case 6:
					((Cfg.Commoncondition.CumulativeCoreBoxActivation)(((Cfg.Commoncondition.CultivationConditionBase)(this)).CumulativeCoreBoxActivation)).MergeFrom((Cfg.Commoncondition.CumulativeCoreBoxActivation)(((Cfg.Commoncondition.CultivationConditionBase)(other)).CumulativeCoreBoxActivation));
					goto IL_0e00;
				case 83:
					((Cfg.Commoncondition.CardSpendPoint)(((Cfg.Commoncondition.CultivationConditionBase)(this)).CardSpendPoint)).MergeFrom((Cfg.Commoncondition.CardSpendPoint)(((Cfg.Commoncondition.CultivationConditionBase)(other)).CardSpendPoint));
					goto IL_0e00;
				case 19:
					if (((Cfg.Commoncondition.CultivationConditionBase)(this)).InquiryStoryProgress == null)
					{
						num = 18;
						break;
					}
					goto IL_01f8;
				case 96:
					((Cfg.Commoncondition.ChessCardActivation)(((Cfg.Commoncondition.CultivationConditionBase)(this)).ChessCardActivation)).MergeFrom((Cfg.Commoncondition.ChessCardActivation)(((Cfg.Commoncondition.CultivationConditionBase)(other)).ChessCardActivation));
					goto IL_0e00;
				case 44:
					((Cfg.Commoncondition.Attribute)(((Cfg.Commoncondition.CultivationConditionBase)(this)).Attribute)).MergeFrom((Cfg.Commoncondition.Attribute)(((Cfg.Commoncondition.CultivationConditionBase)(other)).Attribute));
					goto IL_0e00;
				case 46:
					((Cfg.Commoncondition.InquiryTaskProgress)(((Cfg.Commoncondition.CultivationConditionBase)(this)).InquiryTaskProgress)).MergeFrom((Cfg.Commoncondition.InquiryTaskProgress)(((Cfg.Commoncondition.CultivationConditionBase)(other)).InquiryTaskProgress));
					goto IL_0e00;
				case 58:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).TeamNum = (Cfg.Commoncondition.TeamNum)(new TeamNum());
					goto IL_0fd3;
				case 79:
					((Cfg.Commoncondition.AttributeGrade)(((Cfg.Commoncondition.CultivationConditionBase)(this)).AttributeGrade)).MergeFrom((Cfg.Commoncondition.AttributeGrade)(((Cfg.Commoncondition.CultivationConditionBase)(other)).AttributeGrade));
					goto IL_0e00;
				case 34:
					((Cfg.Commoncondition.VtuberOutSiderBattleCondition)(((Cfg.Commoncondition.CultivationConditionBase)(this)).VtuberOutSiderBattleCondition)).MergeFrom((Cfg.Commoncondition.VtuberOutSiderBattleCondition)(((Cfg.Commoncondition.CultivationConditionBase)(other)).VtuberOutSiderBattleCondition));
					goto IL_0e00;
				case 16:
					if (((Cfg.Commoncondition.CultivationConditionBase)(this)).CellBoxActivation == null)
					{
						num = 7;
						break;
					}
					goto IL_0fb3;
				case 65:
					((Cfg.Commoncondition.BombPressure)(((Cfg.Commoncondition.CultivationConditionBase)(this)).BombPressure)).MergeFrom((Cfg.Commoncondition.BombPressure)(((Cfg.Commoncondition.CultivationConditionBase)(other)).BombPressure));
					goto IL_0e00;
				case 59:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).GainPoint = (Cfg.Commoncondition.GainPoint)(new GainPoint());
					goto IL_0594;
				case 38:
					if (((Cfg.Commoncondition.CultivationConditionBase)(this)).BoardEquipCard == null)
					{
						num = 57;
						break;
					}
					goto IL_10f6;
				case 25:
					((Cfg.Commoncondition.UsedIPIDFinshScript)(((Cfg.Commoncondition.CultivationConditionBase)(this)).UsedIPIDFinshScript)).MergeFrom((Cfg.Commoncondition.UsedIPIDFinshScript)(((Cfg.Commoncondition.CultivationConditionBase)(other)).UsedIPIDFinshScript));
					goto IL_0e00;
				case 55:
					if (((Cfg.Commoncondition.CultivationConditionBase)(this)).CompleteBattle == null)
					{
						num = 51;
						break;
					}
					goto IL_01c2;
				case 84:
					((Cfg.Commoncondition.BoardEquipCard)(((Cfg.Commoncondition.CultivationConditionBase)(this)).BoardEquipCard)).MergeFrom((Cfg.Commoncondition.BoardEquipCard)(((Cfg.Commoncondition.CultivationConditionBase)(other)).BoardEquipCard));
					goto IL_0e00;
				case 0:
					((Cfg.Commoncondition.LiveSuccess)(((Cfg.Commoncondition.CultivationConditionBase)(this)).LiveSuccess)).MergeFrom((Cfg.Commoncondition.LiveSuccess)(((Cfg.Commoncondition.CultivationConditionBase)(other)).LiveSuccess));
					goto IL_0e00;
				case 52:
					if (((Cfg.Commoncondition.CultivationConditionBase)(this)).BoardStar == null)
					{
						num = 37;
						break;
					}
					goto IL_0eb8;
				case 37:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).BoardStar = (Cfg.Commoncondition.BoardStar)(new BoardStar());
					goto IL_0eb8;
				case 68:
					if (((Cfg.Commoncondition.CultivationConditionBase)(this)).FansCount == null)
					{
						num = 32;
						break;
					}
					goto IL_0cb2;
				case 21:
					if (((Cfg.Commoncondition.CultivationConditionBase)(this)).CultivateRating == null)
					{
						num = 22;
						break;
					}
					goto IL_0779;
				case 51:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).CompleteBattle = (Cfg.Commoncondition.CompleteBattle)(new CompleteBattle());
					goto IL_01c2;
				case 88:
					if (((Cfg.Commoncondition.CultivationConditionBase)(this)).TeamScore == null)
					{
						num = 11;
						break;
					}
					goto IL_0e77;
				case 50:
					if (((Cfg.Commoncondition.CultivationConditionBase)(this)).LeaderAttributeValue == null)
					{
						num = 76;
						break;
					}
					goto IL_0a4c;
				case 49:
					((Cfg.Commoncondition.TeamScore)(((Cfg.Commoncondition.CultivationConditionBase)(this)).TeamScore)).MergeFrom((Cfg.Commoncondition.TeamScore)(((Cfg.Commoncondition.CultivationConditionBase)(other)).TeamScore));
					goto IL_0e00;
				case 101:
					((Cfg.Commoncondition.CultivateRating)(((Cfg.Commoncondition.CultivationConditionBase)(this)).CultivateRating)).MergeFrom((Cfg.Commoncondition.CultivateRating)(((Cfg.Commoncondition.CultivationConditionBase)(other)).CultivateRating));
					goto IL_0e00;
				case 17:
					((Cfg.Commoncondition.GainPoint)(((Cfg.Commoncondition.CultivationConditionBase)(this)).GainPoint)).MergeFrom((Cfg.Commoncondition.GainPoint)(((Cfg.Commoncondition.CultivationConditionBase)(other)).GainPoint));
					goto IL_0e00;
				case 13:
					if (((Cfg.Commoncondition.CultivationConditionBase)(this)).VtuberOutSiderFavorability == null)
					{
						num = 92;
						break;
					}
					goto IL_0308;
				case 30:
					if (((Cfg.Commoncondition.CultivationConditionBase)(this)).GainPoint == null)
					{
						num = 59;
						break;
					}
					goto IL_0594;
				case 48:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).VtuberOutSiderBattleCondition = (Cfg.Commoncondition.VtuberOutSiderBattleCondition)(new VtuberOutSiderBattleCondition());
					goto IL_0277;
				case 20:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).CellBoxUnlockCell = (Cfg.Commoncondition.CellBoxUnlockCell)(new CellBoxUnlockCell());
					goto IL_057e;
				case 23:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).VtuberOutSiderBattleStory = (Cfg.Commoncondition.VtuberOutSiderBattleStory)(new VtuberOutSiderBattleStory());
					goto IL_0589;
				case 85:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).CardSpendPoint = (Cfg.Commoncondition.CardSpendPoint)(new CardSpendPoint());
					goto IL_0573;
				case 99:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).CardFeatureActive = (Cfg.Commoncondition.CardFeatureActive)(new CardFeatureActive());
					goto IL_0c27;
				case 105:
					if (((Cfg.Commoncondition.CultivationConditionBase)(this)).CumulativeCoreBoxActivation == null)
					{
						num = 43;
						break;
					}
					goto IL_0b8c;
				case 57:
					((Cfg.Commoncondition.CultivationConditionBase)(this)).BoardEquipCard = (Cfg.Commoncondition.BoardEquipCard)(new BoardEquipCard());
					goto IL_10f6;
				case 102:
					((Cfg.Commoncondition.ExperienceCard)(((Cfg.Commoncondition.CultivationConditionBase)(this)).ExperienceCard)).MergeFrom((Cfg.Commoncondition.ExperienceCard)(((Cfg.Commoncondition.CultivationConditionBase)(other)).ExperienceCard));
					goto IL_0e00;
				case 75:
					if (((Cfg.Commoncondition.CultivationConditionBase)(this)).ShopBuyCard == null)
					{
						num = 3;
						break;
					}
					goto IL_0fe9;
				case 40:
					if (((Cfg.Commoncondition.CultivationConditionBase)(this)).ChessCardActivation == null)
					{
						num = 42;
						break;
					}
					goto IL_1149;
				case 14:
					((Cfg.Commoncondition.CompleteCumulativeCultivate)(((Cfg.Commoncondition.CultivationConditionBase)(this)).CompleteCumulativeCultivate)).MergeFrom((Cfg.Commoncondition.CompleteCumulativeCultivate)(((Cfg.Commoncondition.CultivationConditionBase)(other)).CompleteCumulativeCultivate));
					goto IL_0e00;
				case 86:
					if (((Cfg.Commoncondition.CultivationConditionBase)(this)).CompleteCumulativeCultivate == null)
					{
						num = 56;
						break;
					}
					goto IL_097c;
				case 67:
					((Cfg.Commoncondition.ChessCardPercent)(((Cfg.Commoncondition.CultivationConditionBase)(this)).ChessCardPercent)).MergeFrom((Cfg.Commoncondition.ChessCardPercent)(((Cfg.Commoncondition.CultivationConditionBase)(other)).ChessCardPercent));
					goto IL_0e00;
				case 54:
					{
						_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0ca7:
					num = 91;
					break;
					IL_0ed9:
					num = 65;
					break;
					IL_10ca:
					num = 67;
					break;
					IL_0fe9:
					num = 26;
					break;
					IL_0e4b:
					num = 104;
					break;
					IL_0eb8:
					num = 64;
					break;
					IL_0a6d:
					num = 103;
					break;
					IL_01c2:
					num = 70;
					break;
					IL_10f6:
					num = 84;
					break;
					IL_0594:
					num = 17;
					break;
					IL_0e00:
					num = 54;
					break;
					IL_083a:
					num = 0;
					break;
					IL_0b8c:
					num = 6;
					break;
					IL_097c:
					num = 14;
					break;
					IL_0fb3:
					num = 2;
					break;
					IL_0589:
					num = 106;
					break;
					IL_0ae3:
					num = 102;
					break;
					IL_10eb:
					num = 46;
					break;
					IL_0dcb:
					num = 89;
					break;
					IL_01f8:
					num = 35;
					break;
					IL_0277:
					num = 34;
					break;
					IL_05aa:
					num = 79;
					break;
					IL_0ece:
					num = 44;
					break;
					IL_0328:
					num = 25;
					break;
					IL_0cb2:
					num = 31;
					break;
					IL_0779:
					num = 101;
					break;
					IL_0ec3:
					num = 5;
					break;
					IL_0fd3:
					num = 39;
					break;
					IL_1149:
					num = 96;
					break;
					IL_0a4c:
					num = 33;
					break;
					IL_0c27:
					num = 63;
					break;
					IL_1053:
					num = 74;
					break;
					IL_057e:
					num = 4;
					break;
					IL_0308:
					num = 72;
					break;
					IL_0e77:
					num = 49;
					break;
					IL_0573:
					num = 83;
					break;
					end_IL_000c:
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CodedInputStream input)
		{
			((CodedInputStream)(input)).ReadRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			UsedIPIDFinshScript usedIPIDFinshScript = default;
			CompleteCultivate completeCultivate = default;
			InquiryTaskProgress inquiryTaskProgress = default;
			ChessCardActivation chessCardActivation = default;
			uint num2 = default;
			VtuberOutSiderFavorability vtuberOutSiderFavorability = default;
			VtuberOutSiderBattleStory vtuberOutSiderBattleStory = default;
			TeamNum teamNum = default;
			ChessCardPercent chessCardPercent = default;
			BoardEquipCard boardEquipCard = default;
			CumulativeCoreBoxActivation cumulativeCoreBoxActivation = default;
			FansCount fansCount = default;
			BoardStar boardStar = default;
			VtuberOutSiderBattleCondition vtuberOutSiderBattleCondition = default;
			GainPoint gainPoint = default;
			CompleteBattle completeBattle = default;
			ExperienceCard experienceCard = default;
			BoardEquipVtype boardEquipVtype = default;
			CultivateRating cultivateRating = default;
			StatusCharacterPressure statusCharacterPressure = default;
			BombPressure bombPressure = default;
			AttributeGrade attributeGrade = default;
			TeamScore teamScore = default;
			Attribute attribute = default;
			UsedCardCommonBattle usedCardCommonBattle = default;
			CharacterSkillNum characterSkillNum = default;
			CompleteDifficultyScript completeDifficultyScript = default;
			LiveSuccess liveSuccess = default;
			CompleteCumulativeCultivate completeCumulativeCultivate = default;
			CellBoxUnlockCell cellBoxUnlockCell = default;
			ShopBuyCard shopBuyCard = default;
			CellBoxActivation cellBoxActivation = default;
			LeaderAttributeValue leaderAttributeValue = default;
			CardFeatureActive cardFeatureActive = default;
			InquiryStoryProgress inquiryStoryProgress = default;
			CardSpendPoint cardSpendPoint = default;
			while (true)
			{
				int num = 71;
				while (true)
				{
					switch (num)
					{
					case 142:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(usedIPIDFinshScript));
						((Cfg.Commoncondition.CultivationConditionBase)(this)).UsedIPIDFinshScript = (Cfg.Commoncondition.UsedIPIDFinshScript)(usedIPIDFinshScript);
						break;
					case 130:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(completeCultivate));
						((Cfg.Commoncondition.CultivationConditionBase)(this)).CompleteCultivate = (Cfg.Commoncondition.CompleteCultivate)(completeCultivate);
						break;
					case 135:
						((Cfg.Commoncondition.InquiryTaskProgress)(inquiryTaskProgress)).MergeFrom((Cfg.Commoncondition.InquiryTaskProgress)(((Cfg.Commoncondition.CultivationConditionBase)(this)).InquiryTaskProgress));
						goto IL_0bb8;
					case 133:
						((Cfg.Commoncondition.ChessCardActivation)(chessCardActivation)).MergeFrom((Cfg.Commoncondition.ChessCardActivation)(((Cfg.Commoncondition.CultivationConditionBase)(this)).ChessCardActivation));
						goto IL_0bec;
					case 104:
						if (num2 != (uint)18)
						{
							goto IL_0dea;
						}
						num = 24;
						continue;
					case 75:
						((Cfg.Commoncondition.VtuberOutSiderFavorability)(vtuberOutSiderFavorability)).MergeFrom((Cfg.Commoncondition.VtuberOutSiderFavorability)(((Cfg.Commoncondition.CultivationConditionBase)(this)).VtuberOutSiderFavorability));
						goto IL_16ad;
					case 0:
						num = ((num2 != (uint)90) ? 82 : 57);
						continue;
					case 14:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(vtuberOutSiderBattleStory));
						((Cfg.Commoncondition.CultivationConditionBase)(this)).VtuberOutSiderBattleStory = (Cfg.Commoncondition.VtuberOutSiderBattleStory)(vtuberOutSiderBattleStory);
						break;
					case 103:
						((Cfg.Commoncondition.TeamNum)(teamNum)).MergeFrom((Cfg.Commoncondition.TeamNum)(((Cfg.Commoncondition.CultivationConditionBase)(this)).TeamNum));
						goto IL_044e;
					case 54:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(chessCardPercent));
						((Cfg.Commoncondition.CultivationConditionBase)(this)).ChessCardPercent = (Cfg.Commoncondition.ChessCardPercent)(chessCardPercent);
						break;
					case 15:
						num = ((num2 != (uint)(146)) ? 78 : 77);
						continue;
					case 35:
						chessCardPercent = new ChessCardPercent();
						if (valueCase_ == (ValueOneofCase)13)
						{
							num = 68;
							continue;
						}
						goto IL_0d43;
					case 136:
						((Cfg.Commoncondition.BoardEquipCard)(boardEquipCard)).MergeFrom((Cfg.Commoncondition.BoardEquipCard)(((Cfg.Commoncondition.CultivationConditionBase)(this)).BoardEquipCard));
						goto IL_0eac;
					case 23:
						cumulativeCoreBoxActivation = new CumulativeCoreBoxActivation();
						if (valueCase_ == (ValueOneofCase)(20))
						{
							num = 121;
							continue;
						}
						goto IL_1159;
					case 92:
						num = ((num2 > (uint)ExprUtility.Xor((-481641651), (-481641513))) ? 34 : 15);
						continue;
					case 56:
						fansCount = new FansCount();
						if (valueCase_ == (ValueOneofCase)3)
						{
							num = 153;
							continue;
						}
						goto IL_0c5b;
					case 132:
						if (num2 == (uint)34)
						{
							num = 73;
							continue;
						}
						goto IL_0dea;
					case 83:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(boardStar));
						((Cfg.Commoncondition.CultivationConditionBase)(this)).BoardStar = (Cfg.Commoncondition.BoardStar)(boardStar);
						break;
					case 37:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(vtuberOutSiderFavorability));
						((Cfg.Commoncondition.CultivationConditionBase)(this)).VtuberOutSiderFavorability = (Cfg.Commoncondition.VtuberOutSiderFavorability)(vtuberOutSiderFavorability);
						break;
					case 86:
						num = ((num2 == (uint)(194)) ? 27 : 128);
						continue;
					case 21:
						((Cfg.Commoncondition.VtuberOutSiderBattleCondition)(vtuberOutSiderBattleCondition)).MergeFrom((Cfg.Commoncondition.VtuberOutSiderBattleCondition)(((Cfg.Commoncondition.CultivationConditionBase)(this)).VtuberOutSiderBattleCondition));
						goto IL_05dd;
					case 24:
						inquiryTaskProgress = new InquiryTaskProgress();
						if (valueCase_ == (ValueOneofCase)2)
						{
							num = 135;
							continue;
						}
						goto IL_0bb8;
					case 113:
						((Cfg.Commoncondition.VtuberOutSiderBattleStory)(vtuberOutSiderBattleStory)).MergeFrom((Cfg.Commoncondition.VtuberOutSiderBattleStory)(((Cfg.Commoncondition.CultivationConditionBase)(this)).VtuberOutSiderBattleStory));
						goto IL_0e81;
					case 29:
						num = ((num2 <= (uint)82) ? 22 : 0);
						continue;
					case 50:
						((Cfg.Commoncondition.GainPoint)(gainPoint)).MergeFrom((Cfg.Commoncondition.GainPoint)(((Cfg.Commoncondition.CultivationConditionBase)(this)).GainPoint));
						goto IL_0899;
					case 101:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(completeBattle));
						((Cfg.Commoncondition.CultivationConditionBase)(this)).CompleteBattle = (Cfg.Commoncondition.CompleteBattle)(completeBattle);
						break;
					case 13:
						if (num2 != (uint)66)
						{
							goto IL_0dea;
						}
						num = 100;
						continue;
					case 4:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(inquiryTaskProgress));
						((Cfg.Commoncondition.CultivationConditionBase)(this)).InquiryTaskProgress = (Cfg.Commoncondition.InquiryTaskProgress)(inquiryTaskProgress);
						break;
					case 31:
						((Cfg.Commoncondition.ExperienceCard)(experienceCard)).MergeFrom((Cfg.Commoncondition.ExperienceCard)(((Cfg.Commoncondition.CultivationConditionBase)(this)).ExperienceCard));
						goto IL_0a13;
					case 18:
						if (num2 != (uint)282)
						{
							goto IL_0dea;
						}
						num = 129;
						continue;
					case 139:
						num = ((num2 != (uint)(130)) ? 8 : 2);
						continue;
					case 146:
						num = ((num2 == (uint)(10)) ? 147 : 104);
						continue;
					case 53:
						num = ((num2 <= (uint)(242)) ? 32 : 12);
						continue;
					case 154:
						boardEquipVtype = new BoardEquipVtype();
						if (valueCase_ == (ValueOneofCase)32)
						{
							num = 67;
							continue;
						}
						goto IL_02cf;
					case 17:
						num = ((num2 == (uint)(58)) ? 143 : 13);
						continue;
					case 25:
						num = ((num2 <= (uint)34) ? 6 : 60);
						continue;
					case 114:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cultivateRating));
						((Cfg.Commoncondition.CultivationConditionBase)(this)).CultivateRating = (Cfg.Commoncondition.CultivateRating)(cultivateRating);
						break;
					case 42:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(statusCharacterPressure));
						((Cfg.Commoncondition.CultivationConditionBase)(this)).StatusCharacterPressure = (Cfg.Commoncondition.StatusCharacterPressure)(statusCharacterPressure);
						break;
					case 120:
						bombPressure = new BombPressure();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-603827156), (603827175)))
						{
							num = 85;
							continue;
						}
						goto IL_0d1b;
					case 151:
						((Cfg.Commoncondition.AttributeGrade)(attributeGrade)).MergeFrom((Cfg.Commoncondition.AttributeGrade)(((Cfg.Commoncondition.CultivationConditionBase)(this)).AttributeGrade));
						goto IL_171b;
					case 33:
						num = ((num2 == (uint)(42)) ? 122 : 102);
						continue;
					case 115:
						teamScore = new TeamScore();
						if (valueCase_ == (ValueOneofCase)(22))
						{
							num = 116;
							continue;
						}
						goto IL_1811;
					case 73:
						attribute = new Attribute();
						if (valueCase_ == (ValueOneofCase)(4))
						{
							num = 1;
							continue;
						}
						goto IL_08f2;
					default:
						num = ((num2 > (uint)(0x17CF41DD ^ 399458647)) ? 124 : 55);
						continue;
					case 3:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(attribute));
						((Cfg.Commoncondition.CultivationConditionBase)(this)).Attribute = (Cfg.Commoncondition.Attribute)(attribute);
						break;
					case 22:
						num = ((num2 == (uint)(0x21E7AF9D ^ 568831959)) ? 156 : 20);
						continue;
					case 111:
						num = ((num2 != (uint)106) ? 148 : 35);
						continue;
					case 134:
						((Cfg.Commoncondition.UsedCardCommonBattle)(usedCardCommonBattle)).MergeFrom((Cfg.Commoncondition.UsedCardCommonBattle)(((Cfg.Commoncondition.CultivationConditionBase)(this)).UsedCardCommonBattle));
						goto IL_1073;
					case 108:
						((Cfg.Commoncondition.CharacterSkillNum)(characterSkillNum)).MergeFrom((Cfg.Commoncondition.CharacterSkillNum)(((Cfg.Commoncondition.CultivationConditionBase)(this)).CharacterSkillNum));
						goto IL_1671;
					case 39:
						((Cfg.Commoncondition.BoardStar)(boardStar)).MergeFrom((Cfg.Commoncondition.BoardStar)(((Cfg.Commoncondition.CultivationConditionBase)(this)).BoardStar));
						goto IL_08a5;
					case 6:
						num = ((num2 > (uint)18) ? 10 : 146);
						continue;
					case 112:
						cultivateRating = new CultivateRating();
						if (valueCase_ == (ValueOneofCase)23)
						{
							num = 7;
							continue;
						}
						goto IL_13cd;
					case 74:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(attributeGrade));
						((Cfg.Commoncondition.CultivationConditionBase)(this)).AttributeGrade = (Cfg.Commoncondition.AttributeGrade)(attributeGrade);
						break;
					case 65:
						if (num2 != (uint)186)
						{
							goto IL_0dea;
						}
						num = 112;
						continue;
					case 12:
						num = ((num2 <= (uint)(258)) ? 125 : 107);
						continue;
					case 124:
						num = ((num2 <= (uint)(210)) ? 26 : 53);
						continue;
					case 150:
						completeDifficultyScript = new CompleteDifficultyScript();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((886044102), (886044123)))
						{
							num = 144;
							continue;
						}
						goto IL_1665;
					case 41:
						statusCharacterPressure = new StatusCharacterPressure();
						if (valueCase_ == (ValueOneofCase)(25))
						{
							num = 106;
							continue;
						}
						goto IL_0f02;
					case 94:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(bombPressure));
						((Cfg.Commoncondition.CultivationConditionBase)(this)).BombPressure = (Cfg.Commoncondition.BombPressure)(bombPressure);
						break;
					case 137:
						if (num2 == (uint)(210))
						{
							num = 149;
							continue;
						}
						goto IL_0dea;
					case 59:
						((Cfg.Commoncondition.CompleteCultivate)(completeCultivate)).MergeFrom((Cfg.Commoncondition.CompleteCultivate)(((Cfg.Commoncondition.CultivationConditionBase)(this)).CompleteCultivate));
						goto IL_06e7;
					case 144:
						((Cfg.Commoncondition.CompleteDifficultyScript)(completeDifficultyScript)).MergeFrom((Cfg.Commoncondition.CompleteDifficultyScript)(((Cfg.Commoncondition.CultivationConditionBase)(this)).CompleteDifficultyScript));
						goto IL_1665;
					case 52:
						((Cfg.Commoncondition.LiveSuccess)(liveSuccess)).MergeFrom((Cfg.Commoncondition.LiveSuccess)(((Cfg.Commoncondition.CultivationConditionBase)(this)).LiveSuccess));
						goto IL_098b;
					case 62:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(completeCumulativeCultivate));
						((Cfg.Commoncondition.CultivationConditionBase)(this)).CompleteCumulativeCultivate = (Cfg.Commoncondition.CompleteCumulativeCultivate)(completeCumulativeCultivate);
						break;
					case 55:
						num = ((num2 > (uint)66) ? 118 : 25);
						continue;
					case 153:
						((Cfg.Commoncondition.FansCount)(fansCount)).MergeFrom((Cfg.Commoncondition.FansCount)(((Cfg.Commoncondition.CultivationConditionBase)(this)).FansCount));
						goto IL_0c5b;
					case 127:
						((Cfg.Commoncondition.UsedIPIDFinshScript)(usedIPIDFinshScript)).MergeFrom((Cfg.Commoncondition.UsedIPIDFinshScript)(((Cfg.Commoncondition.CultivationConditionBase)(this)).UsedIPIDFinshScript));
						goto IL_0aa6;
					case 128:
						num = ((num2 == (uint)202) ? 41 : 137);
						continue;
					case 2:
						completeCultivate = new CompleteCultivate();
						if (valueCase_ == (ValueOneofCase)16)
						{
							num = 59;
							continue;
						}
						goto IL_06e7;
					case 30:
						num = ((num2 == (uint)(178)) ? 115 : 65);
						continue;
					case 100:
						cellBoxUnlockCell = new CellBoxUnlockCell();
						if (valueCase_ == (ValueOneofCase)8)
						{
							num = 84;
							continue;
						}
						goto IL_0a72;
					case 78:
						if (num2 == (uint)(154))
						{
							num = 120;
							continue;
						}
						goto IL_0dea;
					case 107:
						num = ((num2 != (uint)266) ? 5 : 141);
						continue;
					case 19:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(shopBuyCard));
						((Cfg.Commoncondition.CultivationConditionBase)(this)).ShopBuyCard = (Cfg.Commoncondition.ShopBuyCard)(shopBuyCard);
						break;
					case 148:
						if (num2 != (uint)(114))
						{
							goto IL_0dea;
						}
						num = 87;
						continue;
					case 138:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(boardEquipVtype));
						((Cfg.Commoncondition.CultivationConditionBase)(this)).BoardEquipVtype = (Cfg.Commoncondition.BoardEquipVtype)(boardEquipVtype);
						break;
					case 72:
						((Cfg.Commoncondition.ShopBuyCard)(shopBuyCard)).MergeFrom((Cfg.Commoncondition.ShopBuyCard)(((Cfg.Commoncondition.CultivationConditionBase)(this)).ShopBuyCard));
						goto IL_1275;
					case 102:
						if (num2 == (uint)ExprUtility.Multiply((204414885), (71198922)))
						{
							num = 48;
							continue;
						}
						goto IL_0dea;
					case 117:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(chessCardActivation));
						((Cfg.Commoncondition.CultivationConditionBase)(this)).ChessCardActivation = (Cfg.Commoncondition.ChessCardActivation)(chessCardActivation);
						break;
					case 88:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cumulativeCoreBoxActivation));
						((Cfg.Commoncondition.CultivationConditionBase)(this)).CumulativeCoreBoxActivation = (Cfg.Commoncondition.CumulativeCoreBoxActivation)(cumulativeCoreBoxActivation);
						break;
					case 105:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(boardEquipCard));
						((Cfg.Commoncondition.CultivationConditionBase)(this)).BoardEquipCard = (Cfg.Commoncondition.BoardEquipCard)(boardEquipCard);
						break;
					case 28:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(teamScore));
						((Cfg.Commoncondition.CultivationConditionBase)(this)).TeamScore = (Cfg.Commoncondition.TeamScore)(teamScore);
						break;
					case 51:
						cellBoxActivation = new CellBoxActivation();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-201418147), (201418157)))
						{
							num = 61;
							continue;
						}
						goto IL_1340;
					case 57:
						chessCardActivation = new ChessCardActivation();
						if (valueCase_ == (ValueOneofCase)(11))
						{
							num = 133;
							continue;
						}
						goto IL_0bec;
					case 77:
						usedCardCommonBattle = new UsedCardCommonBattle();
						if (valueCase_ == (ValueOneofCase)18)
						{
							num = 134;
							continue;
						}
						goto IL_1073;
					case 47:
						((Cfg.Commoncondition.LeaderAttributeValue)(leaderAttributeValue)).MergeFrom((Cfg.Commoncondition.LeaderAttributeValue)(((Cfg.Commoncondition.CultivationConditionBase)(this)).LeaderAttributeValue));
						goto IL_084e;
					case 11:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(characterSkillNum));
						((Cfg.Commoncondition.CultivationConditionBase)(this)).CharacterSkillNum = (Cfg.Commoncondition.CharacterSkillNum)(characterSkillNum);
						break;
					case 143:
						shopBuyCard = new ShopBuyCard();
						if (valueCase_ == (ValueOneofCase)7)
						{
							num = 72;
							continue;
						}
						goto IL_1275;
					case 123:
						if (num2 != (uint)(226))
						{
							goto IL_0dea;
						}
						num = 9;
						continue;
					case 44:
						num = ((num2 == (uint)234) ? 150 : 90);
						continue;
					case 109:
						if (num2 == (uint)170)
						{
							num = 119;
							continue;
						}
						goto IL_0dea;
					case 121:
						((Cfg.Commoncondition.CumulativeCoreBoxActivation)(cumulativeCoreBoxActivation)).MergeFrom((Cfg.Commoncondition.CumulativeCoreBoxActivation)(((Cfg.Commoncondition.CultivationConditionBase)(this)).CumulativeCoreBoxActivation));
						goto IL_1159;
					case 106:
						((Cfg.Commoncondition.StatusCharacterPressure)(statusCharacterPressure)).MergeFrom((Cfg.Commoncondition.StatusCharacterPressure)(((Cfg.Commoncondition.CultivationConditionBase)(this)).StatusCharacterPressure));
						goto IL_0f02;
					case 80:
						((Cfg.Commoncondition.CardFeatureActive)(cardFeatureActive)).MergeFrom((Cfg.Commoncondition.CardFeatureActive)(((Cfg.Commoncondition.CultivationConditionBase)(this)).CardFeatureActive));
						goto IL_13d9;
					case 61:
						((Cfg.Commoncondition.CellBoxActivation)(cellBoxActivation)).MergeFrom((Cfg.Commoncondition.CellBoxActivation)(((Cfg.Commoncondition.CultivationConditionBase)(this)).CellBoxActivation));
						goto IL_1340;
					case 85:
						((Cfg.Commoncondition.BombPressure)(bombPressure)).MergeFrom((Cfg.Commoncondition.BombPressure)(((Cfg.Commoncondition.CultivationConditionBase)(this)).BombPressure));
						goto IL_0d1b;
					case 87:
						leaderAttributeValue = new LeaderAttributeValue();
						if (valueCase_ == (ValueOneofCase)(14))
						{
							num = 47;
							continue;
						}
						goto IL_084e;
					case 152:
						if (num2 != (uint)(258))
						{
							goto IL_0dea;
						}
						num = 154;
						continue;
					case 93:
						completeBattle = new CompleteBattle();
						if (valueCase_ == (ValueOneofCase)(0x7FE0CA88 ^ 2145438343))
						{
							num = 79;
							continue;
						}
						goto IL_134c;
					case 7:
						((Cfg.Commoncondition.CultivateRating)(cultivateRating)).MergeFrom((Cfg.Commoncondition.CultivateRating)(((Cfg.Commoncondition.CultivationConditionBase)(this)).CultivateRating));
						goto IL_13cd;
					case 20:
						if (num2 != (uint)82)
						{
							goto IL_0dea;
						}
						num = 51;
						continue;
					case 95:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(gainPoint));
						((Cfg.Commoncondition.CultivationConditionBase)(this)).GainPoint = (Cfg.Commoncondition.GainPoint)(gainPoint);
						break;
					case 76:
						num = ((num2 != (uint)(122)) ? 139 : 93);
						continue;
					case 40:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(fansCount));
						((Cfg.Commoncondition.CultivationConditionBase)(this)).FansCount = (Cfg.Commoncondition.FansCount)(fansCount);
						break;
					case 140:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(completeDifficultyScript));
						((Cfg.Commoncondition.CultivationConditionBase)(this)).CompleteDifficultyScript = (Cfg.Commoncondition.CompleteDifficultyScript)(completeDifficultyScript);
						break;
					case 99:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(teamNum));
						((Cfg.Commoncondition.CultivationConditionBase)(this)).TeamNum = (Cfg.Commoncondition.TeamNum)(teamNum);
						break;
					case 98:
						((Cfg.Commoncondition.CompleteCumulativeCultivate)(completeCumulativeCultivate)).MergeFrom((Cfg.Commoncondition.CompleteCumulativeCultivate)(((Cfg.Commoncondition.CultivationConditionBase)(this)).CompleteCumulativeCultivate));
						goto IL_130c;
					case 66:
						num = ((num2 <= (uint)186) ? 30 : 86);
						continue;
					case 1:
						((Cfg.Commoncondition.Attribute)(attribute)).MergeFrom((Cfg.Commoncondition.Attribute)(((Cfg.Commoncondition.CultivationConditionBase)(this)).Attribute));
						goto IL_08f2;
					case 122:
						attributeGrade = new AttributeGrade();
						if (valueCase_ == (ValueOneofCase)5)
						{
							num = 151;
							continue;
						}
						goto IL_171b;
					case 129:
						cardFeatureActive = new CardFeatureActive();
						if (valueCase_ == (ValueOneofCase)(35))
						{
							num = 80;
							continue;
						}
						goto IL_13d9;
					case 141:
						boardEquipCard = new BoardEquipCard();
						if (valueCase_ == (ValueOneofCase)(33))
						{
							num = 136;
							continue;
						}
						goto IL_0eac;
					case 71:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 69;
							continue;
						}
						return;
					case 45:
						((Cfg.Commoncondition.InquiryStoryProgress)(inquiryStoryProgress)).MergeFrom((Cfg.Commoncondition.InquiryStoryProgress)(((Cfg.Commoncondition.CultivationConditionBase)(this)).InquiryStoryProgress));
						goto IL_155f;
					case 131:
						boardStar = new BoardStar();
						if (valueCase_ == (ValueOneofCase)34)
						{
							num = 39;
							continue;
						}
						goto IL_08a5;
					case 34:
						num = ((num2 == (uint)162) ? 23 : 109);
						continue;
					case 84:
						((Cfg.Commoncondition.CellBoxUnlockCell)(cellBoxUnlockCell)).MergeFrom((Cfg.Commoncondition.CellBoxUnlockCell)(((Cfg.Commoncondition.CultivationConditionBase)(this)).CellBoxUnlockCell));
						goto IL_0a72;
					case 147:
						inquiryStoryProgress = new InquiryStoryProgress();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							num = 45;
							continue;
						}
						goto IL_155f;
					case 110:
						gainPoint = new GainPoint();
						if (valueCase_ == (ValueOneofCase)(31))
						{
							num = 50;
							continue;
						}
						goto IL_0899;
					case 27:
						usedIPIDFinshScript = new UsedIPIDFinshScript();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-1461353317), (-1461353341)))
						{
							num = 127;
							continue;
						}
						goto IL_0aa6;
					case 118:
						num = ((num2 <= (uint)98) ? 29 : 49);
						continue;
					case 126:
						((Cfg.Commoncondition.CardSpendPoint)(cardSpendPoint)).MergeFrom((Cfg.Commoncondition.CardSpendPoint)(((Cfg.Commoncondition.CultivationConditionBase)(this)).CardSpendPoint));
						goto IL_14ad;
					case 155:
						liveSuccess = new LiveSuccess();
						if (valueCase_ == (ValueOneofCase)(12))
						{
							num = 52;
							continue;
						}
						goto IL_098b;
					case 26:
						num = ((num2 <= (uint)170) ? 92 : 66);
						continue;
					case 82:
						if (num2 != (uint)98)
						{
							goto IL_0dea;
						}
						num = 155;
						continue;
					case 43:
						cardSpendPoint = new CardSpendPoint();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((597055633), (597055631)))
						{
							num = 126;
							continue;
						}
						goto IL_14ad;
					case 156:
						characterSkillNum = new CharacterSkillNum();
						if (valueCase_ == (ValueOneofCase)9)
						{
							num = 108;
							continue;
						}
						goto IL_1671;
					case 67:
						((Cfg.Commoncondition.BoardEquipVtype)(boardEquipVtype)).MergeFrom((Cfg.Commoncondition.BoardEquipVtype)(((Cfg.Commoncondition.CultivationConditionBase)(this)).BoardEquipVtype));
						goto IL_02cf;
					case 96:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 81:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cardFeatureActive));
						((Cfg.Commoncondition.CultivationConditionBase)(this)).CardFeatureActive = (Cfg.Commoncondition.CardFeatureActive)(cardFeatureActive);
						break;
					case 49:
						num = ((num2 > (uint)ExprUtility.Add((1108619749), (-1108619635))) ? 76 : 111);
						continue;
					case 97:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cardSpendPoint));
						((Cfg.Commoncondition.CultivationConditionBase)(this)).CardSpendPoint = (Cfg.Commoncondition.CardSpendPoint)(cardSpendPoint);
						break;
					case 145:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(vtuberOutSiderBattleCondition));
						((Cfg.Commoncondition.CultivationConditionBase)(this)).VtuberOutSiderBattleCondition = (Cfg.Commoncondition.VtuberOutSiderBattleCondition)(vtuberOutSiderBattleCondition);
						break;
					case 36:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(liveSuccess));
						((Cfg.Commoncondition.CultivationConditionBase)(this)).LiveSuccess = (Cfg.Commoncondition.LiveSuccess)(liveSuccess);
						break;
					case 48:
						experienceCard = new ExperienceCard();
						if (valueCase_ == (ValueOneofCase)6)
						{
							num = 31;
							continue;
						}
						goto IL_0a13;
					case 125:
						num = ((num2 != (uint)250) ? 152 : 110);
						continue;
					case 70:
						num = ((num2 == (uint)ExprUtility.Xor((-785232755), (-785232809))) ? 46 : 123);
						continue;
					case 116:
						((Cfg.Commoncondition.TeamScore)(teamScore)).MergeFrom((Cfg.Commoncondition.TeamScore)(((Cfg.Commoncondition.CultivationConditionBase)(this)).TeamScore));
						goto IL_1811;
					case 89:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(experienceCard));
						((Cfg.Commoncondition.CultivationConditionBase)(this)).ExperienceCard = (Cfg.Commoncondition.ExperienceCard)(experienceCard);
						break;
					case 16:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cellBoxActivation));
						((Cfg.Commoncondition.CultivationConditionBase)(this)).CellBoxActivation = (Cfg.Commoncondition.CellBoxActivation)(cellBoxActivation);
						break;
					case 5:
						num = ((num2 != (uint)ExprUtility.Multiply((-35779707), (369167466))) ? 18 : 131);
						continue;
					case 46:
						vtuberOutSiderBattleStory = new VtuberOutSiderBattleStory();
						if (valueCase_ == (ValueOneofCase)(0x663CB294 ^ 1715253903))
						{
							num = 113;
							continue;
						}
						goto IL_0e81;
					case 63:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(leaderAttributeValue));
						((Cfg.Commoncondition.CultivationConditionBase)(this)).LeaderAttributeValue = (Cfg.Commoncondition.LeaderAttributeValue)(leaderAttributeValue);
						break;
					case 68:
						((Cfg.Commoncondition.ChessCardPercent)(chessCardPercent)).MergeFrom((Cfg.Commoncondition.ChessCardPercent)(((Cfg.Commoncondition.CultivationConditionBase)(this)).ChessCardPercent));
						goto IL_0d43;
					case 60:
						num = ((num2 <= (uint)(50)) ? 33 : 17);
						continue;
					case 91:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(usedCardCommonBattle));
						((Cfg.Commoncondition.CultivationConditionBase)(this)).UsedCardCommonBattle = (Cfg.Commoncondition.UsedCardCommonBattle)(usedCardCommonBattle);
						break;
					case 58:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(inquiryStoryProgress));
						((Cfg.Commoncondition.CultivationConditionBase)(this)).InquiryStoryProgress = (Cfg.Commoncondition.InquiryStoryProgress)(inquiryStoryProgress);
						break;
					case 10:
						num = ((num2 == (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 56 : 132);
						continue;
					case 64:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(cellBoxUnlockCell));
						((Cfg.Commoncondition.CultivationConditionBase)(this)).CellBoxUnlockCell = (Cfg.Commoncondition.CellBoxUnlockCell)(cellBoxUnlockCell);
						break;
					case 38:
						completeCumulativeCultivate = new CompleteCumulativeCultivate();
						if (valueCase_ == (ValueOneofCase)17)
						{
							num = 98;
							continue;
						}
						goto IL_130c;
					case 79:
						((Cfg.Commoncondition.CompleteBattle)(completeBattle)).MergeFrom((Cfg.Commoncondition.CompleteBattle)(((Cfg.Commoncondition.CultivationConditionBase)(this)).CompleteBattle));
						goto IL_134c;
					case 32:
						num = ((num2 <= (uint)ExprUtility.Add((460106741), (-460106515))) ? 70 : 44);
						continue;
					case 119:
						teamNum = new TeamNum();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-225272162), (225272183)))
						{
							num = 103;
							continue;
						}
						goto IL_044e;
					case 8:
						if (num2 != (uint)(0x17CF41DD ^ 399458647))
						{
							goto IL_0dea;
						}
						num = 38;
						continue;
					case 9:
						vtuberOutSiderBattleCondition = new VtuberOutSiderBattleCondition();
						if (valueCase_ == (ValueOneofCase)28)
						{
							num = 21;
							continue;
						}
						goto IL_05dd;
					case 149:
						vtuberOutSiderFavorability = new VtuberOutSiderFavorability();
						if (valueCase_ == (ValueOneofCase)(26))
						{
							num = 75;
							continue;
						}
						goto IL_16ad;
					case 90:
						{
							if (num2 == (uint)ExprUtility.Xor((-420831899), (-420831849)))
							{
								num = 43;
								continue;
							}
							goto IL_0dea;
						}
						IL_05dd:
						num = 145;
						continue;
						IL_13cd:
						num = 114;
						continue;
						IL_0bb8:
						num = 4;
						continue;
						IL_08a5:
						num = 83;
						continue;
						IL_1671:
						num = 11;
						continue;
						IL_1073:
						num = 91;
						continue;
						IL_16ad:
						num = 37;
						continue;
						IL_08f2:
						num = 3;
						continue;
						IL_14ad:
						num = 97;
						continue;
						IL_0c5b:
						num = 40;
						continue;
						IL_1811:
						num = 28;
						continue;
						IL_171b:
						num = 74;
						continue;
						IL_155f:
						num = 58;
						continue;
						IL_0dea:
						num = 96;
						continue;
						IL_0d1b:
						num = 94;
						continue;
						IL_130c:
						num = 62;
						continue;
						IL_1159:
						num = 88;
						continue;
						IL_134c:
						num = 101;
						continue;
						IL_13d9:
						num = 81;
						continue;
						IL_0eac:
						num = 105;
						continue;
						IL_02cf:
						num = 138;
						continue;
						IL_084e:
						num = 63;
						continue;
						IL_0d43:
						num = 54;
						continue;
						IL_1340:
						num = 16;
						continue;
						IL_1275:
						num = 19;
						continue;
						IL_0bec:
						num = 117;
						continue;
						IL_0a72:
						num = 64;
						continue;
						IL_0a13:
						num = 89;
						continue;
						IL_0aa6:
						num = 142;
						continue;
						IL_0899:
						num = 95;
						continue;
						IL_098b:
						num = 36;
						continue;
						IL_06e7:
						num = 130;
						continue;
						IL_044e:
						num = 99;
						continue;
						IL_0f02:
						num = 42;
						continue;
						IL_1665:
						num = 140;
						continue;
						IL_0e81:
						num = 14;
						continue;
					}
					break;
				}
			}
		}
	}
}
