namespace Cfg.Logiccondition
{
	public sealed class ConditionBase : IMessage<ConditionBase>, IMessage, IEquatable<ConditionBase>, IDeepCloneable<ConditionBase>, IBufferMessage
	{
		public enum ValueOneofCase
		{
			None = 0,
			ConditionCharacterRelationByIpId = 14,
			ConditionScriptResult = 5,
			ConditionScheduleId = 7,
			ConditionPlayMovieStoryID = 29,
			ConditionTeamIpidNum = 11,
			ConditionAheadPass = 30,
			ConditionMustInScheduleList = 20,
			ConditionWeather = 25,
			ConditionLogicFirstIpId = 19,
			ConditionInMessageGroup = 34,
			ConditionCharacterShowPos = 6,
			ConditionCharacterForm = 9,
			ConditionFishingSC = 31,
			ConditionCultivateDifficulty = 21,
			ConditionBattleMvpIpId = 33,
			ConditionAccountGender = 22,
			ConditionCharacterPressureByShowOrder = 13,
			ConditionBattleLastBattleResult = 35,
			ConditionVtuberUnlockRP = 28,
			ConditionDateCharacter = 18,
			ConditionCharacterSpecialHealth = 27,
			ConditionCompleteStoryIDInScript = 32,
			ConditionCharacterScheduleNum = 10,
			ConditionFailed = 24,
			ConditionCharacterArrange = 8,
			ConditionRegion = 26,
			ConditionCharacterRelationByShowOrder = 15,
			ConditionBattleAppear = 4,
			ConditionRelationBestCharacter = 23,
			ConditionGlobalValue = 2,
			ConditionCharacterHealth = 17,
			ConditionNone = 1,
			ConditionBattleResult = 3,
			ConditionCharacterStatus = 16,
			ConditionCharacterPressureByIpId = 12
		}

		private static readonly MessageParser<ConditionBase> _parser = new MessageParser<ConditionBase>(() => new ConditionBase());

		private UnknownFieldSet _unknownFields;

		public const int ConditionCharacterRelationByIpIdFieldNumber = 14;

		public const int ConditionScriptResultFieldNumber = 5;

		public const int ConditionScheduleIdFieldNumber = 7;

		public const int ConditionPlayMovieStoryIDFieldNumber = 29;

		public const int ConditionTeamIpidNumFieldNumber = 11;

		public const int ConditionAheadPassFieldNumber = 30;

		public const int ConditionMustInScheduleListFieldNumber = 20;

		public const int ConditionWeatherFieldNumber = 25;

		public const int ConditionLogicFirstIpIdFieldNumber = 19;

		public const int ConditionInMessageGroupFieldNumber = 34;

		public const int ConditionCharacterShowPosFieldNumber = 6;

		public const int ConditionCharacterFormFieldNumber = 9;

		public const int ConditionFishingSCFieldNumber = 31;

		public const int ConditionCultivateDifficultyFieldNumber = 21;

		public const int ConditionBattleMvpIpIdFieldNumber = 33;

		public const int ConditionAccountGenderFieldNumber = 22;

		public const int ConditionCharacterPressureByShowOrderFieldNumber = 13;

		public const int ConditionBattleLastBattleResultFieldNumber = 35;

		public const int ConditionVtuberUnlockRPFieldNumber = 28;

		public const int ConditionDateCharacterFieldNumber = 18;

		public const int ConditionCharacterSpecialHealthFieldNumber = 27;

		public const int ConditionCompleteStoryIDInScriptFieldNumber = 32;

		public const int ConditionCharacterScheduleNumFieldNumber = 10;

		public const int ConditionFailedFieldNumber = 24;

		public const int ConditionCharacterArrangeFieldNumber = 8;

		public const int ConditionRegionFieldNumber = 26;

		public const int ConditionCharacterRelationByShowOrderFieldNumber = 15;

		public const int ConditionBattleAppearFieldNumber = 4;

		public const int ConditionRelationBestCharacterFieldNumber = 23;

		public const int ConditionGlobalValueFieldNumber = 2;

		public const int ConditionCharacterHealthFieldNumber = 17;

		public const int ConditionNoneFieldNumber = 1;

		public const int ConditionBattleResultFieldNumber = 3;

		public const int ConditionCharacterStatusFieldNumber = 16;

		public const int ConditionCharacterPressureByIpIdFieldNumber = 12;

		private object value_;

		private ValueOneofCase valueCase_;

		[DebuggerNonUserCode]
		public static MessageParser<ConditionBase> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgLogicconditionReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Logiccondition.ConditionBase.Descriptor;

		[DebuggerNonUserCode]
		public ConditionCharacterRelationByIpId ConditionCharacterRelationByIpId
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
						return (ConditionCharacterRelationByIpId)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				ConditionBase conditionBase3 = default;
				ConditionBase conditionBase = default;
				int num2 = default;
				while (true)
				{
					ConditionBase conditionBase2;
					int num3;
					switch (num)
					{
					case 1:
						conditionBase2 = conditionBase3;
						num3 = 0;
						goto IL_0061;
					case 3:
						conditionBase2 = conditionBase3;
						num3 = 14;
						goto IL_0061;
					case 0:
						{
							conditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						conditionBase = conditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						conditionBase3 = this;
						num = 3;
					}
					else
					{
						conditionBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ConditionScriptResult ConditionScriptResult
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
						return (ConditionScriptResult)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				ConditionBase conditionBase3 = default;
				ConditionBase conditionBase = default;
				int num2 = default;
				while (true)
				{
					ConditionBase conditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						conditionBase2 = conditionBase3;
						num3 = 5;
						goto IL_0064;
					case 3:
						conditionBase2 = conditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 1:
						{
							conditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						conditionBase = conditionBase2;
						num = 1;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						conditionBase3 = this;
						num = 2;
					}
					else
					{
						conditionBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ConditionScheduleId ConditionScheduleId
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
						return (ConditionScheduleId)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				ConditionBase conditionBase3 = default;
				ConditionBase conditionBase = default;
				int num2 = default;
				while (true)
				{
					ConditionBase conditionBase2;
					int num3;
					switch (num)
					{
					case 0:
						conditionBase2 = conditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 1:
						conditionBase2 = conditionBase3;
						num3 = 7;
						goto IL_0064;
					case 2:
						{
							conditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						conditionBase = conditionBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						conditionBase3 = this;
						num = 1;
					}
					else
					{
						conditionBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ConditionPlayMovieStoryID ConditionPlayMovieStoryID
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Xor((886044102), (886044123)))
						{
							return null;
						}
						break;
					case 0:
						return (ConditionPlayMovieStoryID)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				ConditionBase conditionBase3 = default;
				ConditionBase conditionBase = default;
				int num2 = default;
				while (true)
				{
					ConditionBase conditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						conditionBase2 = conditionBase3;
						num3 = 29;
						goto IL_0061;
					case 0:
						conditionBase2 = conditionBase3;
						num3 = 0;
						goto IL_0061;
					case 3:
						{
							conditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						conditionBase = conditionBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						conditionBase3 = this;
						num = 2;
					}
					else
					{
						conditionBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ConditionTeamIpidNum ConditionTeamIpidNum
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
						return (ConditionTeamIpidNum)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				ConditionBase conditionBase3 = default;
				ConditionBase conditionBase = default;
				int num2 = default;
				while (true)
				{
					ConditionBase conditionBase2;
					int num3;
					switch (num)
					{
					case 0:
						conditionBase2 = conditionBase3;
						num3 = 0;
						goto IL_0061;
					case 1:
						conditionBase2 = conditionBase3;
						num3 = 11;
						goto IL_0061;
					case 2:
						{
							conditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						conditionBase = conditionBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						conditionBase3 = this;
						num = 1;
					}
					else
					{
						conditionBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ConditionAheadPass ConditionAheadPass
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(0x23965891 ^ 597055631))
						{
							return null;
						}
						break;
					case 0:
						return (ConditionAheadPass)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				ConditionBase conditionBase3 = default;
				ConditionBase conditionBase = default;
				int num2 = default;
				while (true)
				{
					ConditionBase conditionBase2;
					int num3;
					switch (num)
					{
					case 3:
						conditionBase2 = conditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_006a;
					case 1:
						conditionBase2 = conditionBase3;
						num3 = 0x23965891 ^ 597055631;
						goto IL_006a;
					case 0:
						{
							conditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						conditionBase = conditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						conditionBase3 = this;
						num = 1;
					}
					else
					{
						conditionBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ConditionMustInScheduleList ConditionMustInScheduleList
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Multiply((-875938825), (1760768908)))
						{
							return null;
						}
						break;
					case 0:
						return (ConditionMustInScheduleList)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				ConditionBase conditionBase3 = default;
				ConditionBase conditionBase = default;
				int num2 = default;
				while (true)
				{
					ConditionBase conditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						conditionBase2 = conditionBase3;
						num3 = 0;
						goto IL_006a;
					case 1:
						conditionBase2 = conditionBase3;
						num3 = ExprUtility.Multiply((-875938825), (1760768908));
						goto IL_006a;
					case 0:
						{
							conditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						conditionBase = conditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						conditionBase3 = this;
						num = 1;
					}
					else
					{
						conditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ConditionWeather ConditionWeather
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
						return (ConditionWeather)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				ConditionBase conditionBase3 = default;
				ConditionBase conditionBase = default;
				int num2 = default;
				while (true)
				{
					ConditionBase conditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						conditionBase2 = conditionBase3;
						num3 = 0;
						goto IL_0061;
					case 1:
						conditionBase2 = conditionBase3;
						num3 = 25;
						goto IL_0061;
					case 0:
						{
							conditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						conditionBase = conditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						conditionBase3 = this;
						num = 1;
					}
					else
					{
						conditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ConditionLogicFirstIpId ConditionLogicFirstIpId
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Add((-603827156), (603827175)))
						{
							return null;
						}
						break;
					case 0:
						return (ConditionLogicFirstIpId)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				ConditionBase conditionBase3 = default;
				ConditionBase conditionBase = default;
				int num2 = default;
				while (true)
				{
					ConditionBase conditionBase2;
					int num3;
					switch (num)
					{
					case 1:
						conditionBase2 = conditionBase3;
						num3 = 19;
						goto IL_006a;
					case 3:
						conditionBase2 = conditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_006a;
					case 0:
						{
							conditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						conditionBase = conditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						conditionBase3 = this;
						num = 1;
					}
					else
					{
						conditionBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ConditionInMessageGroup ConditionInMessageGroup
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
						return (ConditionInMessageGroup)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				ConditionBase conditionBase3 = default;
				ConditionBase conditionBase = default;
				int num2 = default;
				while (true)
				{
					ConditionBase conditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						conditionBase2 = conditionBase3;
						num3 = 34;
						goto IL_005b;
					case 3:
						conditionBase2 = conditionBase3;
						num3 = 0;
						goto IL_005b;
					case 1:
						{
							conditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						conditionBase = conditionBase2;
						num = 1;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						conditionBase3 = this;
						num = 2;
					}
					else
					{
						conditionBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ConditionCharacterShowPos ConditionCharacterShowPos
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
						return (ConditionCharacterShowPos)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				ConditionBase conditionBase3 = default;
				ConditionBase conditionBase = default;
				int num2 = default;
				while (true)
				{
					ConditionBase conditionBase2;
					int num3;
					switch (num)
					{
					case 0:
						conditionBase2 = conditionBase3;
						num3 = 6;
						goto IL_0064;
					case 1:
						conditionBase2 = conditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 3:
						{
							conditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						conditionBase = conditionBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						conditionBase3 = this;
						num = 0;
					}
					else
					{
						conditionBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ConditionCharacterForm ConditionCharacterForm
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
						return (ConditionCharacterForm)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				ConditionBase conditionBase3 = default;
				ConditionBase conditionBase = default;
				int num2 = default;
				while (true)
				{
					ConditionBase conditionBase2;
					int num3;
					switch (num)
					{
					case 3:
						conditionBase2 = conditionBase3;
						num3 = 9;
						goto IL_005b;
					case 2:
						conditionBase2 = conditionBase3;
						num3 = 0;
						goto IL_005b;
					case 0:
						{
							conditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						conditionBase = conditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						conditionBase3 = this;
						num = 3;
					}
					else
					{
						conditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ConditionFishingSC ConditionFishingSC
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
						return (ConditionFishingSC)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				ConditionBase conditionBase3 = default;
				ConditionBase conditionBase = default;
				int num2 = default;
				while (true)
				{
					ConditionBase conditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						conditionBase2 = conditionBase3;
						num3 = 31;
						goto IL_006a;
					case 0:
						conditionBase2 = conditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_006a;
					case 3:
						{
							conditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						conditionBase = conditionBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						conditionBase3 = this;
						num = 2;
					}
					else
					{
						conditionBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ConditionCultivateDifficulty ConditionCultivateDifficulty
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
						return (ConditionCultivateDifficulty)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				ConditionBase conditionBase3 = default;
				ConditionBase conditionBase = default;
				int num2 = default;
				while (true)
				{
					ConditionBase conditionBase2;
					int num3;
					switch (num)
					{
					case 1:
						conditionBase2 = conditionBase3;
						num3 = 0;
						goto IL_006a;
					case 2:
						conditionBase2 = conditionBase3;
						num3 = ExprUtility.Add((-225272162), (225272183));
						goto IL_006a;
					case 0:
						{
							conditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						conditionBase = conditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						conditionBase3 = this;
						num = 2;
					}
					else
					{
						conditionBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ConditionBattleMvpIpId ConditionBattleMvpIpId
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Add((-1712765078), (1712765111)))
						{
							return null;
						}
						break;
					case 0:
						return (ConditionBattleMvpIpId)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				ConditionBase conditionBase3 = default;
				ConditionBase conditionBase = default;
				int num2 = default;
				while (true)
				{
					ConditionBase conditionBase2;
					int num3;
					switch (num)
					{
					case 0:
						conditionBase2 = conditionBase3;
						num3 = 0;
						goto IL_0061;
					case 1:
						conditionBase2 = conditionBase3;
						num3 = 33;
						goto IL_0061;
					case 2:
						{
							conditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						conditionBase = conditionBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						conditionBase3 = this;
						num = 1;
					}
					else
					{
						conditionBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ConditionAccountGender ConditionAccountGender
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Multiply((-1705688535), (-2088206810)))
						{
							return null;
						}
						break;
					case 0:
						return (ConditionAccountGender)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				ConditionBase conditionBase3 = default;
				ConditionBase conditionBase = default;
				int num2 = default;
				while (true)
				{
					ConditionBase conditionBase2;
					int num3;
					switch (num)
					{
					case 1:
						conditionBase2 = conditionBase3;
						num3 = 22;
						goto IL_0061;
					case 3:
						conditionBase2 = conditionBase3;
						num3 = 0;
						goto IL_0061;
					case 0:
						{
							conditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						conditionBase = conditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						conditionBase3 = this;
						num = 1;
					}
					else
					{
						conditionBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ConditionCharacterPressureByShowOrder ConditionCharacterPressureByShowOrder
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
						return (ConditionCharacterPressureByShowOrder)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				ConditionBase conditionBase3 = default;
				ConditionBase conditionBase = default;
				int num2 = default;
				while (true)
				{
					ConditionBase conditionBase2;
					int num3;
					switch (num)
					{
					case 0:
						conditionBase2 = conditionBase3;
						num3 = 13;
						goto IL_005b;
					case 1:
						conditionBase2 = conditionBase3;
						num3 = 0;
						goto IL_005b;
					case 3:
						{
							conditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						conditionBase = conditionBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						conditionBase3 = this;
						num = 0;
					}
					else
					{
						conditionBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ConditionBattleLastBattleResult ConditionBattleLastBattleResult
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Multiply((-1468429859), (1466438143)))
						{
							return null;
						}
						break;
					case 0:
						return (ConditionBattleLastBattleResult)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				ConditionBase conditionBase3 = default;
				ConditionBase conditionBase = default;
				int num2 = default;
				while (true)
				{
					ConditionBase conditionBase2;
					int num3;
					switch (num)
					{
					case 1:
						conditionBase2 = conditionBase3;
						num3 = 0;
						goto IL_0061;
					case 2:
						conditionBase2 = conditionBase3;
						num3 = 35;
						goto IL_0061;
					case 0:
						{
							conditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						conditionBase = conditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						conditionBase3 = this;
						num = 2;
					}
					else
					{
						conditionBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ConditionVtuberUnlockRP ConditionVtuberUnlockRP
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
						return (ConditionVtuberUnlockRP)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				ConditionBase conditionBase3 = default;
				ConditionBase conditionBase = default;
				int num2 = default;
				while (true)
				{
					ConditionBase conditionBase2;
					int num3;
					switch (num)
					{
					case 3:
						conditionBase2 = conditionBase3;
						num3 = 28;
						goto IL_005b;
					case 2:
						conditionBase2 = conditionBase3;
						num3 = 0;
						goto IL_005b;
					case 0:
						{
							conditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						conditionBase = conditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						conditionBase3 = this;
						num = 3;
					}
					else
					{
						conditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ConditionDateCharacter ConditionDateCharacter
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
						return (ConditionDateCharacter)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				ConditionBase conditionBase3 = default;
				ConditionBase conditionBase = default;
				int num2 = default;
				while (true)
				{
					ConditionBase conditionBase2;
					int num3;
					switch (num)
					{
					case 3:
						conditionBase2 = conditionBase3;
						num3 = 18;
						goto IL_005b;
					case 1:
						conditionBase2 = conditionBase3;
						num3 = 0;
						goto IL_005b;
					case 0:
						{
							conditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						conditionBase = conditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						conditionBase3 = this;
						num = 3;
					}
					else
					{
						conditionBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ConditionCharacterSpecialHealth ConditionCharacterSpecialHealth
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
						return (ConditionCharacterSpecialHealth)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				ConditionBase conditionBase3 = default;
				ConditionBase conditionBase = default;
				int num2 = default;
				while (true)
				{
					ConditionBase conditionBase2;
					int num3;
					switch (num)
					{
					case 1:
						conditionBase2 = conditionBase3;
						num3 = 0x663CB294 ^ 1715253903;
						goto IL_0061;
					case 3:
						conditionBase2 = conditionBase3;
						num3 = 0;
						goto IL_0061;
					case 2:
						{
							conditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						conditionBase = conditionBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						conditionBase3 = this;
						num = 1;
					}
					else
					{
						conditionBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ConditionCompleteStoryIDInScript ConditionCompleteStoryIDInScript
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
						return (ConditionCompleteStoryIDInScript)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				ConditionBase conditionBase3 = default;
				ConditionBase conditionBase = default;
				int num2 = default;
				while (true)
				{
					ConditionBase conditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						conditionBase2 = conditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 1:
						conditionBase2 = conditionBase3;
						num3 = 32;
						goto IL_0064;
					case 0:
						{
							conditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						conditionBase = conditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						conditionBase3 = this;
						num = 1;
					}
					else
					{
						conditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ConditionCharacterScheduleNum ConditionCharacterScheduleNum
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
						return (ConditionCharacterScheduleNum)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				ConditionBase conditionBase3 = default;
				ConditionBase conditionBase = default;
				int num2 = default;
				while (true)
				{
					ConditionBase conditionBase2;
					int num3;
					switch (num)
					{
					case 3:
						conditionBase2 = conditionBase3;
						num3 = ExprUtility.Add((-201418147), (201418157));
						goto IL_006a;
					case 2:
						conditionBase2 = conditionBase3;
						num3 = 0;
						goto IL_006a;
					case 0:
						{
							conditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						conditionBase = conditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						conditionBase3 = this;
						num = 3;
					}
					else
					{
						conditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ConditionFailed ConditionFailed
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
						return (ConditionFailed)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				ConditionBase conditionBase3 = default;
				ConditionBase conditionBase = default;
				int num2 = default;
				while (true)
				{
					ConditionBase conditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						conditionBase2 = conditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0073;
					case 1:
						conditionBase2 = conditionBase3;
						num3 = ExprUtility.Xor((-1461353317), (-1461353341));
						goto IL_0073;
					case 0:
						{
							conditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0073:
						num2 = num3;
						conditionBase = conditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						conditionBase3 = this;
						num = 1;
					}
					else
					{
						conditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ConditionCharacterArrange ConditionCharacterArrange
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
						return (ConditionCharacterArrange)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				ConditionBase conditionBase3 = default;
				ConditionBase conditionBase = default;
				int num2 = default;
				while (true)
				{
					ConditionBase conditionBase2;
					int num3;
					switch (num)
					{
					case 1:
						conditionBase2 = conditionBase3;
						num3 = 0;
						goto IL_005b;
					case 2:
						conditionBase2 = conditionBase3;
						num3 = 8;
						goto IL_005b;
					case 0:
						{
							conditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						conditionBase = conditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						conditionBase3 = this;
						num = 2;
					}
					else
					{
						conditionBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ConditionRegion ConditionRegion
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(26))
						{
							return null;
						}
						break;
					case 0:
						return (ConditionRegion)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				ConditionBase conditionBase3 = default;
				ConditionBase conditionBase = default;
				int num2 = default;
				while (true)
				{
					ConditionBase conditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						conditionBase2 = conditionBase3;
						num3 = ExprUtility.Add((2138361805), (-2138361779));
						goto IL_006a;
					case 3:
						conditionBase2 = conditionBase3;
						num3 = 0;
						goto IL_006a;
					case 1:
						{
							conditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						conditionBase = conditionBase2;
						num = 1;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						conditionBase3 = this;
						num = 2;
					}
					else
					{
						conditionBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ConditionCharacterRelationByShowOrder ConditionCharacterRelationByShowOrder
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(0x7FE0CA88 ^ 2145438343))
						{
							return null;
						}
						break;
					case 0:
						return (ConditionCharacterRelationByShowOrder)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				ConditionBase conditionBase3 = default;
				ConditionBase conditionBase = default;
				int num2 = default;
				while (true)
				{
					ConditionBase conditionBase2;
					int num3;
					switch (num)
					{
					case 1:
						conditionBase2 = conditionBase3;
						num3 = 0x7FE0CA88 ^ 2145438343;
						goto IL_0061;
					case 3:
						conditionBase2 = conditionBase3;
						num3 = 0;
						goto IL_0061;
					case 0:
						{
							conditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						conditionBase = conditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						conditionBase3 = this;
						num = 1;
					}
					else
					{
						conditionBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ConditionBattleAppear ConditionBattleAppear
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(4))
						{
							return null;
						}
						break;
					case 0:
						return (ConditionBattleAppear)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				ConditionBase conditionBase3 = default;
				ConditionBase conditionBase = default;
				int num2 = default;
				while (true)
				{
					ConditionBase conditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						conditionBase2 = conditionBase3;
						num3 = 0;
						goto IL_0061;
					case 1:
						conditionBase2 = conditionBase3;
						num3 = 4;
						goto IL_0061;
					case 0:
						{
							conditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						conditionBase = conditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						conditionBase3 = this;
						num = 1;
					}
					else
					{
						conditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ConditionRelationBestCharacter ConditionRelationBestCharacter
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
						return (ConditionRelationBestCharacter)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				ConditionBase conditionBase3 = default;
				ConditionBase conditionBase = default;
				int num2 = default;
				while (true)
				{
					ConditionBase conditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						conditionBase2 = conditionBase3;
						num3 = 23;
						goto IL_0064;
					case 3:
						conditionBase2 = conditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 1:
						{
							conditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						conditionBase = conditionBase2;
						num = 1;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						conditionBase3 = this;
						num = 2;
					}
					else
					{
						conditionBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ConditionGlobalValue ConditionGlobalValue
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
						return (ConditionGlobalValue)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				ConditionBase conditionBase3 = default;
				ConditionBase conditionBase = default;
				int num2 = default;
				while (true)
				{
					ConditionBase conditionBase2;
					int num3;
					switch (num)
					{
					case 0:
						conditionBase2 = conditionBase3;
						num3 = 2;
						goto IL_0064;
					case 2:
						conditionBase2 = conditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 3:
						{
							conditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						conditionBase = conditionBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						conditionBase3 = this;
						num = 0;
					}
					else
					{
						conditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ConditionCharacterHealth ConditionCharacterHealth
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
						return (ConditionCharacterHealth)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 1;
				ConditionBase conditionBase3 = default;
				ConditionBase conditionBase = default;
				int num2 = default;
				while (true)
				{
					ConditionBase conditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						conditionBase2 = conditionBase3;
						num3 = 17;
						goto IL_0064;
					case 0:
						conditionBase2 = conditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 3:
						{
							conditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						conditionBase = conditionBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						conditionBase3 = this;
						num = 2;
					}
					else
					{
						conditionBase3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ConditionNone ConditionNone
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							return null;
						}
						break;
					case 0:
						return (ConditionNone)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 2;
				ConditionBase conditionBase3 = default;
				ConditionBase conditionBase = default;
				int num2 = default;
				while (true)
				{
					ConditionBase conditionBase2;
					int num3;
					switch (num)
					{
					case 0:
						conditionBase2 = conditionBase3;
						num3 = 1;
						goto IL_0061;
					case 1:
						conditionBase2 = conditionBase3;
						num3 = 0;
						goto IL_0061;
					case 3:
						{
							conditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						conditionBase = conditionBase2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						conditionBase3 = this;
						num = 0;
					}
					else
					{
						conditionBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ConditionBattleResult ConditionBattleResult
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
						return (ConditionBattleResult)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				ConditionBase conditionBase3 = default;
				ConditionBase conditionBase = default;
				int num2 = default;
				while (true)
				{
					ConditionBase conditionBase2;
					int num3;
					switch (num)
					{
					case 1:
						conditionBase2 = conditionBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 2:
						conditionBase2 = conditionBase3;
						num3 = 3;
						goto IL_0064;
					case 0:
						{
							conditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						conditionBase = conditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						conditionBase3 = this;
						num = 2;
					}
					else
					{
						conditionBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ConditionCharacterStatus ConditionCharacterStatus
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
						return (ConditionCharacterStatus)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 3;
				ConditionBase conditionBase3 = default;
				ConditionBase conditionBase = default;
				int num2 = default;
				while (true)
				{
					ConditionBase conditionBase2;
					int num3;
					switch (num)
					{
					case 2:
						conditionBase2 = conditionBase3;
						num3 = 0;
						goto IL_005b;
					case 1:
						conditionBase2 = conditionBase3;
						num3 = 16;
						goto IL_005b;
					case 0:
						{
							conditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						conditionBase = conditionBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						conditionBase3 = this;
						num = 1;
					}
					else
					{
						conditionBase3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ConditionCharacterPressureByIpId ConditionCharacterPressureByIpId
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
						return (ConditionCharacterPressureByIpId)value_;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				ConditionBase conditionBase3 = default;
				ConditionBase conditionBase = default;
				int num2 = default;
				while (true)
				{
					ConditionBase conditionBase2;
					int num3;
					switch (num)
					{
					case 1:
						conditionBase2 = conditionBase3;
						num3 = ExprUtility.Xor((-2121671537), (-2121671549));
						goto IL_006a;
					case 3:
						conditionBase2 = conditionBase3;
						num3 = 0;
						goto IL_006a;
					case 2:
						{
							conditionBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						conditionBase = conditionBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						conditionBase3 = this;
						num = 1;
					}
					else
					{
						conditionBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ValueOneofCase ValueCase => valueCase_;

		[DebuggerNonUserCode]
		public ConditionBase()
		{
		}

		[DebuggerNonUserCode]
		public ConditionBase(ConditionBase other)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 5:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionMustInScheduleList = (Cfg.Logiccondition.ConditionMustInScheduleList)(((Cfg.Logiccondition.ConditionMustInScheduleList)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionMustInScheduleList)).Clone());
					goto IL_02a6;
				case 7:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionScriptResult = (Cfg.Logiccondition.ConditionScriptResult)(((Cfg.Logiccondition.ConditionScriptResult)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionScriptResult)).Clone());
					goto IL_02a6;
				case 32:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterScheduleNum = (Cfg.Logiccondition.ConditionCharacterScheduleNum)(((Cfg.Logiccondition.ConditionCharacterScheduleNum)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionCharacterScheduleNum)).Clone());
					goto IL_02a6;
				case 26:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionPlayMovieStoryID = (Cfg.Logiccondition.ConditionPlayMovieStoryID)(((Cfg.Logiccondition.ConditionPlayMovieStoryID)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionPlayMovieStoryID)).Clone());
					goto IL_02a6;
				case 20:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterPressureByIpId = (Cfg.Logiccondition.ConditionCharacterPressureByIpId)(((Cfg.Logiccondition.ConditionCharacterPressureByIpId)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionCharacterPressureByIpId)).Clone());
					goto IL_02a6;
				case 31:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionBattleResult = (Cfg.Logiccondition.ConditionBattleResult)(((Cfg.Logiccondition.ConditionBattleResult)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionBattleResult)).Clone());
					goto IL_02a6;
				case 16:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionBattleLastBattleResult = (Cfg.Logiccondition.ConditionBattleLastBattleResult)(((Cfg.Logiccondition.ConditionBattleLastBattleResult)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionBattleLastBattleResult)).Clone());
					goto IL_02a6;
				case 2:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionScheduleId = (Cfg.Logiccondition.ConditionScheduleId)(((Cfg.Logiccondition.ConditionScheduleId)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionScheduleId)).Clone());
					goto IL_02a6;
				case 28:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionGlobalValue = (Cfg.Logiccondition.ConditionGlobalValue)(((Cfg.Logiccondition.ConditionGlobalValue)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionGlobalValue)).Clone());
					goto IL_02a6;
				case 35:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionVtuberUnlockRP = (Cfg.Logiccondition.ConditionVtuberUnlockRP)(((Cfg.Logiccondition.ConditionVtuberUnlockRP)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionVtuberUnlockRP)).Clone());
					goto IL_02a6;
				case 33:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterShowPos = (Cfg.Logiccondition.ConditionCharacterShowPos)(((Cfg.Logiccondition.ConditionCharacterShowPos)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionCharacterShowPos)).Clone());
					goto IL_02a6;
				case 3:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionTeamIpidNum = (Cfg.Logiccondition.ConditionTeamIpidNum)(((Cfg.Logiccondition.ConditionTeamIpidNum)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionTeamIpidNum)).Clone());
					goto IL_02a6;
				case 6:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionAheadPass = (Cfg.Logiccondition.ConditionAheadPass)(((Cfg.Logiccondition.ConditionAheadPass)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionAheadPass)).Clone());
					goto IL_02a6;
				case 14:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionNone = (Cfg.Logiccondition.ConditionNone)(((Cfg.Logiccondition.ConditionNone)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionNone)).Clone());
					goto IL_02a6;
				case 30:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionRelationBestCharacter = (Cfg.Logiccondition.ConditionRelationBestCharacter)(((Cfg.Logiccondition.ConditionRelationBestCharacter)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionRelationBestCharacter)).Clone());
					goto IL_02a6;
				case 23:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionCompleteStoryIDInScript = (Cfg.Logiccondition.ConditionCompleteStoryIDInScript)(((Cfg.Logiccondition.ConditionCompleteStoryIDInScript)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionCompleteStoryIDInScript)).Clone());
					goto IL_02a6;
				case 21:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionRegion = (Cfg.Logiccondition.ConditionRegion)(((Cfg.Logiccondition.ConditionRegion)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionRegion)).Clone());
					goto IL_02a6;
				case 36:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionBattleAppear = (Cfg.Logiccondition.ConditionBattleAppear)(((Cfg.Logiccondition.ConditionBattleAppear)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionBattleAppear)).Clone());
					goto IL_02a6;
				case 17:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionCultivateDifficulty = (Cfg.Logiccondition.ConditionCultivateDifficulty)(((Cfg.Logiccondition.ConditionCultivateDifficulty)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionCultivateDifficulty)).Clone());
					goto IL_02a6;
				case 34:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionFishingSC = (Cfg.Logiccondition.ConditionFishingSC)(((Cfg.Logiccondition.ConditionFishingSC)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionFishingSC)).Clone());
					goto IL_02a6;
				case 0:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterHealth = (Cfg.Logiccondition.ConditionCharacterHealth)(((Cfg.Logiccondition.ConditionCharacterHealth)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionCharacterHealth)).Clone());
					goto IL_02a6;
				case 12:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterPressureByShowOrder = (Cfg.Logiccondition.ConditionCharacterPressureByShowOrder)(((Cfg.Logiccondition.ConditionCharacterPressureByShowOrder)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionCharacterPressureByShowOrder)).Clone());
					goto IL_02a6;
				case 29:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionLogicFirstIpId = (Cfg.Logiccondition.ConditionLogicFirstIpId)(((Cfg.Logiccondition.ConditionLogicFirstIpId)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionLogicFirstIpId)).Clone());
					goto IL_02a6;
				case 4:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionBattleMvpIpId = (Cfg.Logiccondition.ConditionBattleMvpIpId)(((Cfg.Logiccondition.ConditionBattleMvpIpId)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionBattleMvpIpId)).Clone());
					goto IL_02a6;
				case 8:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterForm = (Cfg.Logiccondition.ConditionCharacterForm)(((Cfg.Logiccondition.ConditionCharacterForm)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionCharacterForm)).Clone());
					goto IL_02a6;
				case 9:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionAccountGender = (Cfg.Logiccondition.ConditionAccountGender)(((Cfg.Logiccondition.ConditionAccountGender)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionAccountGender)).Clone());
					goto IL_02a6;
				case 24:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterRelationByIpId = (Cfg.Logiccondition.ConditionCharacterRelationByIpId)(((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionCharacterRelationByIpId)).Clone());
					goto IL_02a6;
				case 10:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterStatus = (Cfg.Logiccondition.ConditionCharacterStatus)(((Cfg.Logiccondition.ConditionCharacterStatus)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionCharacterStatus)).Clone());
					goto IL_02a6;
				case 18:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionInMessageGroup = (Cfg.Logiccondition.ConditionInMessageGroup)(((Cfg.Logiccondition.ConditionInMessageGroup)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionInMessageGroup)).Clone());
					goto IL_02a6;
				case 11:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionWeather = (Cfg.Logiccondition.ConditionWeather)(((Cfg.Logiccondition.ConditionWeather)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionWeather)).Clone());
					goto IL_02a6;
				default:
				{
					this..ctor();
					ValueOneofCase valueOneofCase = ((Cfg.Logiccondition.ConditionBase)(other)).ValueCase;
					switch (valueOneofCase - (1))
					{
					case ValueOneofCase.ConditionScheduleId:
						num = 19;
						goto end_IL_0007;
					case ValueOneofCase.ConditionPlayMovieStoryID:
						num = 6;
						goto end_IL_0007;
					case ValueOneofCase.ConditionWeather:
						num = 21;
						goto end_IL_0007;
					case ValueOneofCase.ConditionCompleteStoryIDInScript:
						num = 4;
						goto end_IL_0007;
					case ValueOneofCase.ConditionCharacterRelationByIpId:
						num = 22;
						goto end_IL_0007;
					case ValueOneofCase.ConditionAccountGender:
						num = 30;
						goto end_IL_0007;
					case ValueOneofCase.ConditionCharacterPressureByIpId:
						num = 12;
						goto end_IL_0007;
					case ValueOneofCase.ConditionCharacterPressureByShowOrder:
						num = 24;
						goto end_IL_0007;
					case ValueOneofCase.ConditionBattleMvpIpId:
						num = 18;
						goto end_IL_0007;
					case ValueOneofCase.ConditionLogicFirstIpId:
						num = 5;
						goto end_IL_0007;
					case ValueOneofCase.ConditionCharacterSpecialHealth:
						num = 35;
						goto end_IL_0007;
					case ValueOneofCase.ConditionCharacterArrange:
						num = 8;
						goto end_IL_0007;
					case ValueOneofCase.ConditionCultivateDifficulty:
						num = 9;
						goto end_IL_0007;
					case ValueOneofCase.ConditionCharacterShowPos:
						num = 2;
						goto end_IL_0007;
					case ValueOneofCase.ConditionFishingSC:
						num = 23;
						goto end_IL_0007;
					case ValueOneofCase.ConditionCharacterHealth:
						num = 15;
						goto end_IL_0007;
					case ValueOneofCase.ConditionTeamIpidNum:
						num = 20;
						goto end_IL_0007;
					case ValueOneofCase.ConditionNone:
						num = 28;
						goto end_IL_0007;
					case ValueOneofCase.ConditionMustInScheduleList:
						num = 17;
						goto end_IL_0007;
					case ValueOneofCase.ConditionGlobalValue:
						num = 31;
						goto end_IL_0007;
					case ValueOneofCase.ConditionCharacterForm:
						num = 32;
						goto end_IL_0007;
					case ValueOneofCase.ConditionRelationBestCharacter:
						num = 27;
						goto end_IL_0007;
					case ValueOneofCase.ConditionCharacterRelationByShowOrder:
						num = 10;
						goto end_IL_0007;
					case ValueOneofCase.ConditionBattleAppear:
						num = 7;
						goto end_IL_0007;
					case ValueOneofCase.None:
						num = 14;
						goto end_IL_0007;
					case ValueOneofCase.ConditionDateCharacter:
						num = 29;
						goto end_IL_0007;
					case ValueOneofCase.ConditionScriptResult:
						num = 33;
						goto end_IL_0007;
					case ValueOneofCase.ConditionBattleResult:
						num = 36;
						goto end_IL_0007;
					case ValueOneofCase.ConditionAheadPass:
						num = 34;
						goto end_IL_0007;
					case ValueOneofCase.ConditionInMessageGroup:
						num = 16;
						goto end_IL_0007;
					case ValueOneofCase.ConditionVtuberUnlockRP:
						num = 26;
						goto end_IL_0007;
					case ValueOneofCase.ConditionRegion:
						num = 25;
						goto end_IL_0007;
					case ValueOneofCase.ConditionFailed:
						num = 11;
						goto end_IL_0007;
					case ValueOneofCase.ConditionCharacterStatus:
						num = 0;
						goto end_IL_0007;
					case ValueOneofCase.ConditionCharacterScheduleNum:
						num = 3;
						goto end_IL_0007;
					}
					goto IL_02a6;
				}
				case 27:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionFailed = (Cfg.Logiccondition.ConditionFailed)(((Cfg.Logiccondition.ConditionFailed)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionFailed)).Clone());
					goto IL_02a6;
				case 25:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterSpecialHealth = (Cfg.Logiccondition.ConditionCharacterSpecialHealth)(((Cfg.Logiccondition.ConditionCharacterSpecialHealth)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionCharacterSpecialHealth)).Clone());
					goto IL_02a6;
				case 22:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterRelationByShowOrder = (Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionCharacterRelationByShowOrder)).Clone());
					goto IL_02a6;
				case 15:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionDateCharacter = (Cfg.Logiccondition.ConditionDateCharacter)(((Cfg.Logiccondition.ConditionDateCharacter)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionDateCharacter)).Clone());
					goto IL_02a6;
				case 19:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterArrange = (Cfg.Logiccondition.ConditionCharacterArrange)(((Cfg.Logiccondition.ConditionCharacterArrange)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionCharacterArrange)).Clone());
					goto IL_02a6;
				case 13:
					{
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_02a6:
					num = 13;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ConditionBase Clone()
		{
			return new ConditionBase(this);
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
			return ((Cfg.Logiccondition.ConditionBase)(this)).Equals((Cfg.Logiccondition.ConditionBase)(other as ConditionBase));
		}

		[DebuggerNonUserCode]
		public bool Equals(ConditionBase other)
		{
			int num = ((other != null) ? 11 : 32);
			while (true)
			{
				switch (num)
				{
				case 62:
					num = ((((Cfg.Logiccondition.ConditionBase)(this)).ValueCase == ((Cfg.Logiccondition.ConditionBase)(other)).ValueCase) ? 36 : 47);
					break;
				case 57:
					return (byte)(0) != 0;
				case 50:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 25:
					return (byte)(0) != 0;
				case 4:
					num = ((!object.Equals(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterScheduleNum, ((Cfg.Logiccondition.ConditionBase)(other)).ConditionCharacterScheduleNum)) ? 16 : 39);
					break;
				case 29:
					return (byte)(0) != 0;
				case 16:
					return (byte)(0) != 0;
				case 66:
					num = ((!object.Equals(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterPressureByIpId, ((Cfg.Logiccondition.ConditionBase)(other)).ConditionCharacterPressureByIpId)) ? 24 : 62);
					break;
				case 75:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 21:
					return (byte)(0) != 0;
				case 7:
					num = ((!object.Equals(((Cfg.Logiccondition.ConditionBase)(this)).ConditionTeamIpidNum, ((Cfg.Logiccondition.ConditionBase)(other)).ConditionTeamIpidNum)) ? 19 : 46);
					break;
				case 34:
					return (byte)(0) != 0;
				case 48:
					num = ((!object.Equals(((Cfg.Logiccondition.ConditionBase)(this)).ConditionBattleResult, ((Cfg.Logiccondition.ConditionBase)(other)).ConditionBattleResult)) ? 15 : 59);
					break;
				case 72:
					num = ((!object.Equals(((Cfg.Logiccondition.ConditionBase)(this)).ConditionVtuberUnlockRP, ((Cfg.Logiccondition.ConditionBase)(other)).ConditionVtuberUnlockRP)) ? 9 : 6);
					break;
				case 0:
					num = ((!object.Equals(((Cfg.Logiccondition.ConditionBase)(this)).ConditionScheduleId, ((Cfg.Logiccondition.ConditionBase)(other)).ConditionScheduleId)) ? 42 : 22);
					break;
				case 42:
					return (byte)(0) != 0;
				case 24:
					return (byte)(0) != 0;
				case 71:
					num = (object.Equals(((Cfg.Logiccondition.ConditionBase)(this)).ConditionBattleMvpIpId, ((Cfg.Logiccondition.ConditionBase)(other)).ConditionBattleMvpIpId) ? 37 : 56);
					break;
				case 61:
					return (byte)(0) != 0;
				case 6:
					num = (object.Equals(((Cfg.Logiccondition.ConditionBase)(this)).ConditionDateCharacter, ((Cfg.Logiccondition.ConditionBase)(other)).ConditionDateCharacter) ? 67 : 34);
					break;
				case 58:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 39:
					num = ((!object.Equals(((Cfg.Logiccondition.ConditionBase)(this)).ConditionFailed, ((Cfg.Logiccondition.ConditionBase)(other)).ConditionFailed)) ? 43 : 26);
					break;
				case 35:
					num = (object.Equals(((Cfg.Logiccondition.ConditionBase)(this)).ConditionNone, ((Cfg.Logiccondition.ConditionBase)(other)).ConditionNone) ? 48 : 28);
					break;
				case 28:
					return (byte)(0) != 0;
				case 37:
					num = (object.Equals(((Cfg.Logiccondition.ConditionBase)(this)).ConditionAccountGender, ((Cfg.Logiccondition.ConditionBase)(other)).ConditionAccountGender) ? 52 : 5);
					break;
				case 51:
					num = (object.Equals(((Cfg.Logiccondition.ConditionBase)(this)).ConditionMustInScheduleList, ((Cfg.Logiccondition.ConditionBase)(other)).ConditionMustInScheduleList) ? 44 : 49);
					break;
				case 46:
					num = (object.Equals(((Cfg.Logiccondition.ConditionBase)(this)).ConditionAheadPass, ((Cfg.Logiccondition.ConditionBase)(other)).ConditionAheadPass) ? 51 : 74);
					break;
				case 74:
					return (byte)(0) != 0;
				case 13:
					num = (object.Equals(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterHealth, ((Cfg.Logiccondition.ConditionBase)(other)).ConditionCharacterHealth) ? 35 : 38);
					break;
				case 17:
					num = (object.Equals(((Cfg.Logiccondition.ConditionBase)(this)).ConditionGlobalValue, ((Cfg.Logiccondition.ConditionBase)(other)).ConditionGlobalValue) ? 13 : 20);
					break;
				case 33:
					num = (object.Equals(((Cfg.Logiccondition.ConditionBase)(this)).ConditionLogicFirstIpId, ((Cfg.Logiccondition.ConditionBase)(other)).ConditionLogicFirstIpId) ? 54 : 21);
					break;
				case 63:
					num = (object.Equals(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterRelationByShowOrder, ((Cfg.Logiccondition.ConditionBase)(other)).ConditionCharacterRelationByShowOrder) ? 8 : 18);
					break;
				case 43:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 56:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 69:
					return (byte)(0) != 0;
				case 11:
					num = ((other != this) ? 10 : 58);
					break;
				case 9:
					return (byte)(0) != 0;
				case 40:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(0) != 0;
				case 49:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 18:
					return (byte)(0) != 0;
				case 55:
					num = ((!object.Equals(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterShowPos, ((Cfg.Logiccondition.ConditionBase)(other)).ConditionCharacterShowPos)) ? 68 : 14);
					break;
				case 26:
					num = (object.Equals(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterArrange, ((Cfg.Logiccondition.ConditionBase)(other)).ConditionCharacterArrange) ? 41 : 69);
					break;
				case 27:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 67:
					num = (object.Equals(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterSpecialHealth, ((Cfg.Logiccondition.ConditionBase)(other)).ConditionCharacterSpecialHealth) ? 60 : 61);
					break;
				case 38:
					return (byte)(0) != 0;
				case 52:
					num = (object.Equals(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterPressureByShowOrder, ((Cfg.Logiccondition.ConditionBase)(other)).ConditionCharacterPressureByShowOrder) ? 64 : 3);
					break;
				case 23:
					num = ((!object.Equals(((Cfg.Logiccondition.ConditionBase)(this)).ConditionFishingSC, ((Cfg.Logiccondition.ConditionBase)(other)).ConditionFishingSC)) ? 12 : 2);
					break;
				case 73:
					return (byte)(0) != 0;
				case 53:
					num = (object.Equals(((Cfg.Logiccondition.ConditionBase)(this)).ConditionScriptResult, ((Cfg.Logiccondition.ConditionBase)(other)).ConditionScriptResult) ? 0 : 1);
					break;
				case 60:
					num = ((!object.Equals(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCompleteStoryIDInScript, ((Cfg.Logiccondition.ConditionBase)(other)).ConditionCompleteStoryIDInScript)) ? 40 : 4);
					break;
				case 45:
					return (byte)(0) != 0;
				case 14:
					num = (object.Equals(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterForm, ((Cfg.Logiccondition.ConditionBase)(other)).ConditionCharacterForm) ? 23 : 57);
					break;
				case 65:
					num = ((!object.Equals(((Cfg.Logiccondition.ConditionBase)(this)).ConditionRelationBestCharacter, ((Cfg.Logiccondition.ConditionBase)(other)).ConditionRelationBestCharacter)) ? 29 : 17);
					break;
				case 12:
					return (byte)(0) != 0;
				case 64:
					num = ((!object.Equals(((Cfg.Logiccondition.ConditionBase)(this)).ConditionBattleLastBattleResult, ((Cfg.Logiccondition.ConditionBase)(other)).ConditionBattleLastBattleResult)) ? 31 : 72);
					break;
				case 41:
					num = ((!object.Equals(((Cfg.Logiccondition.ConditionBase)(this)).ConditionRegion, ((Cfg.Logiccondition.ConditionBase)(other)).ConditionRegion)) ? 27 : 63);
					break;
				case 3:
					return (byte)(0) != 0;
				case 10:
					num = (object.Equals(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterRelationByIpId, ((Cfg.Logiccondition.ConditionBase)(other)).ConditionCharacterRelationByIpId) ? 53 : 73);
					break;
				case 44:
					num = ((!object.Equals(((Cfg.Logiccondition.ConditionBase)(this)).ConditionWeather, ((Cfg.Logiccondition.ConditionBase)(other)).ConditionWeather)) ? 25 : 33);
					break;
				case 20:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 54:
					num = ((!object.Equals(((Cfg.Logiccondition.ConditionBase)(this)).ConditionInMessageGroup, ((Cfg.Logiccondition.ConditionBase)(other)).ConditionInMessageGroup)) ? 30 : 55);
					break;
				case 31:
					return (byte)(0) != 0;
				case 19:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 70:
					return (byte)(0) != 0;
				case 22:
					num = ((!object.Equals(((Cfg.Logiccondition.ConditionBase)(this)).ConditionPlayMovieStoryID, ((Cfg.Logiccondition.ConditionBase)(other)).ConditionPlayMovieStoryID)) ? 50 : 7);
					break;
				case 30:
					return (byte)(0) != 0;
				case 47:
					return (byte)(0) != 0;
				case 68:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 59:
					num = ((!object.Equals(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterStatus, ((Cfg.Logiccondition.ConditionBase)(other)).ConditionCharacterStatus)) ? 70 : 66);
					break;
				case 8:
					num = (object.Equals(((Cfg.Logiccondition.ConditionBase)(this)).ConditionBattleAppear, ((Cfg.Logiccondition.ConditionBase)(other)).ConditionBattleAppear) ? 65 : 75);
					break;
				case 15:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((!object.Equals(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCultivateDifficulty, ((Cfg.Logiccondition.ConditionBase)(other)).ConditionCultivateDifficulty)) ? 45 : 71);
					break;
				case 36:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 59;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (valueCase_ == (ValueOneofCase)(25))
					{
						num = 27;
						continue;
					}
					goto IL_0928;
				case 4:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-1705688535), (-2088206810)))
					{
						num = 64;
						continue;
					}
					goto IL_0381;
				case 40:
					num2 = ExprUtility.Xor((num2), (((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterSpecialHealth.GetHashCode()));
					goto IL_0bc0;
				case 44:
					if (valueCase_ == (ValueOneofCase)(31))
					{
						num = 71;
						continue;
					}
					goto IL_04fd;
				case 50:
					num2 ^= ((Cfg.Logiccondition.ConditionBase)(this)).ConditionFailed.GetHashCode();
					goto IL_03c5;
				case 18:
					num2 ^= ((Cfg.Logiccondition.ConditionBase)(this)).ConditionInMessageGroup.GetHashCode();
					goto IL_02d5;
				case 6:
					num2 ^= ((Cfg.Logiccondition.ConditionBase)(this)).ConditionBattleMvpIpId.GetHashCode();
					goto IL_066f;
				case 55:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-1712765078), (1712765111)))
					{
						num = 6;
						continue;
					}
					goto IL_066f;
				case 20:
					num2 = ExprUtility.Xor((num2), (((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterStatus.GetHashCode()));
					goto IL_07de;
				case 68:
					if (valueCase_ == (ValueOneofCase)(10))
					{
						num = 61;
						continue;
					}
					goto IL_059a;
				case 30:
					num2 ^= ((Cfg.Logiccondition.ConditionBase)(this)).ConditionCultivateDifficulty.GetHashCode();
					goto IL_0208;
				case 41:
					if (valueCase_ == (ValueOneofCase)(35))
					{
						num = 24;
						continue;
					}
					goto IL_0456;
				case 21:
					if (valueCase_ == (ValueOneofCase)5)
					{
						num = 45;
						continue;
					}
					goto IL_06e5;
				case 39:
					if (valueCase_ == (ValueOneofCase)6)
					{
						num = 42;
						continue;
					}
					goto IL_026d;
				case 71:
					num2 ^= ((Cfg.Logiccondition.ConditionBase)(this)).ConditionFishingSC.GetHashCode();
					goto IL_04fd;
				case 49:
					num2 ^= ((Cfg.Logiccondition.ConditionBase)(this)).ConditionTeamIpidNum.GetHashCode();
					goto IL_02ca;
				case 32:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((2145438344), (2145438343)))
					{
						num = 51;
						continue;
					}
					goto IL_0a67;
				case 46:
					if (valueCase_ == (ValueOneofCase)3)
					{
						num = 57;
						continue;
					}
					goto IL_05a5;
				case 22:
					num2 = ExprUtility.Xor((num2), (((Cfg.Logiccondition.ConditionBase)(this)).ConditionVtuberUnlockRP.GetHashCode()));
					goto IL_01b7;
				case 42:
					num2 ^= ((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterShowPos.GetHashCode();
					goto IL_026d;
				case 43:
					if (valueCase_ == (ValueOneofCase)23)
					{
						num = 34;
						continue;
					}
					goto IL_067a;
				case 64:
					num2 ^= ((Cfg.Logiccondition.ConditionBase)(this)).ConditionAccountGender.GetHashCode();
					goto IL_0381;
				case 2:
					num2 ^= ((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterHealth.GetHashCode();
					goto IL_04c6;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Logiccondition.ConditionBase)(this)).ConditionGlobalValue.GetHashCode()));
					goto IL_02bf;
				case 12:
					num2 ^= ((Cfg.Logiccondition.ConditionBase)(this)).ConditionScheduleId.GetHashCode();
					goto IL_04a6;
				case 61:
					num2 ^= ((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterScheduleNum.GetHashCode();
					goto IL_059a;
				case 47:
					num2 ^= ((Cfg.Logiccondition.ConditionBase)(this)).ConditionAheadPass.GetHashCode();
					goto IL_0b72;
				case 37:
					num2 ^= ((Cfg.Logiccondition.ConditionBase)(this)).ConditionLogicFirstIpId.GetHashCode();
					goto IL_0b92;
				case 66:
					num2 = ExprUtility.Xor((num2), (((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterRelationByIpId.GetHashCode()));
					goto IL_02e0;
				case 14:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 49;
						continue;
					}
					goto IL_02ca;
				case 25:
					if (valueCase_ == (ValueOneofCase)9)
					{
						num = 26;
						continue;
					}
					goto IL_08d1;
				case 60:
					num2 = ExprUtility.Xor((num2), (((Cfg.Logiccondition.ConditionBase)(this)).ConditionBattleAppear.GetHashCode()));
					goto IL_01e5;
				case 70:
					if (valueCase_ == (ValueOneofCase)18)
					{
						num = 36;
						continue;
					}
					goto IL_0353;
				case 1:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 60;
						continue;
					}
					goto IL_01e5;
				default:
					num2 = 1;
					if (valueCase_ == (ValueOneofCase)(14))
					{
						num = 66;
						continue;
					}
					goto IL_02e0;
				case 8:
					if (valueCase_ == (ValueOneofCase)(24))
					{
						num = 50;
						continue;
					}
					goto IL_03c5;
				case 24:
					num2 ^= ((Cfg.Logiccondition.ConditionBase)(this)).ConditionBattleLastBattleResult.GetHashCode();
					goto IL_0456;
				case 52:
					num2 ^= (int)valueCase_;
					if (_unknownFields != null)
					{
						num = 65;
						continue;
					}
					break;
				case 58:
					num2 ^= ((Cfg.Logiccondition.ConditionBase)(this)).ConditionRegion.GetHashCode();
					goto IL_0805;
				case 26:
					num2 ^= ((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterForm.GetHashCode();
					goto IL_08d1;
				case 9:
					num2 ^= ((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterPressureByShowOrder.GetHashCode();
					goto IL_096c;
				case 67:
					if (valueCase_ == (ValueOneofCase)(29))
					{
						num = 17;
						continue;
					}
					goto IL_03f4;
				case 35:
					num2 = ExprUtility.Xor((num2), (((Cfg.Logiccondition.ConditionBase)(this)).ConditionNone.GetHashCode()));
					goto IL_0664;
				case 65:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 29:
					if (valueCase_ == (ValueOneofCase)28)
					{
						num = 22;
						continue;
					}
					goto IL_01b7;
				case 31:
					num2 = ExprUtility.Xor((num2), (((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterArrange.GetHashCode()));
					goto IL_084e;
				case 51:
					num2 ^= ((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterRelationByShowOrder.GetHashCode();
					goto IL_0a67;
				case 38:
					num2 ^= ((Cfg.Logiccondition.ConditionBase)(this)).ConditionCompleteStoryIDInScript.GetHashCode();
					goto IL_041f;
				case 23:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-603827156), (603827175)))
					{
						num = 37;
						continue;
					}
					goto IL_0b92;
				case 28:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-875938825), (1760768908)))
					{
						num = 63;
						continue;
					}
					goto IL_0a5c;
				case 56:
					num2 = ExprUtility.Xor((num2), (((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterPressureByIpId.GetHashCode()));
					goto IL_05c8;
				case 54:
					if (valueCase_ == (ValueOneofCase)34)
					{
						num = 18;
						continue;
					}
					goto IL_02d5;
				case 16:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-225272162), (225272183)))
					{
						num = 30;
						continue;
					}
					goto IL_0208;
				case 33:
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 0;
						continue;
					}
					goto IL_02bf;
				case 57:
					num2 = ExprUtility.Xor((num2), (((Cfg.Logiccondition.ConditionBase)(this)).ConditionBattleResult.GetHashCode()));
					goto IL_05a5;
				case 11:
					if (valueCase_ == (ValueOneofCase)(1))
					{
						num = 35;
						continue;
					}
					goto IL_0664;
				case 5:
					if (valueCase_ == (ValueOneofCase)13)
					{
						num = 9;
						continue;
					}
					goto IL_096c;
				case 69:
					if (valueCase_ == (ValueOneofCase)(12))
					{
						num = 56;
						continue;
					}
					goto IL_05c8;
				case 17:
					num2 ^= ((Cfg.Logiccondition.ConditionBase)(this)).ConditionPlayMovieStoryID.GetHashCode();
					goto IL_03f4;
				case 3:
					if (valueCase_ == (ValueOneofCase)7)
					{
						num = 12;
						continue;
					}
					goto IL_04a6;
				case 53:
					if (valueCase_ == (ValueOneofCase)(0x663CB294 ^ 1715253903))
					{
						num = 40;
						continue;
					}
					goto IL_0bc0;
				case 45:
					num2 ^= ((Cfg.Logiccondition.ConditionBase)(this)).ConditionScriptResult.GetHashCode();
					goto IL_06e5;
				case 63:
					num2 ^= ((Cfg.Logiccondition.ConditionBase)(this)).ConditionMustInScheduleList.GetHashCode();
					goto IL_0a5c;
				case 34:
					num2 = ExprUtility.Xor((num2), (((Cfg.Logiccondition.ConditionBase)(this)).ConditionRelationBestCharacter.GetHashCode()));
					goto IL_067a;
				case 27:
					num2 ^= ((Cfg.Logiccondition.ConditionBase)(this)).ConditionWeather.GetHashCode();
					goto IL_0928;
				case 10:
					if (valueCase_ == (ValueOneofCase)16)
					{
						num = 20;
						continue;
					}
					goto IL_07de;
				case 62:
					if (valueCase_ == (ValueOneofCase)8)
					{
						num = 31;
						continue;
					}
					goto IL_084e;
				case 48:
					if (valueCase_ == (ValueOneofCase)32)
					{
						num = 38;
						continue;
					}
					goto IL_041f;
				case 15:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((597055633), (597055631)))
					{
						num = 47;
						continue;
					}
					goto IL_0b72;
				case 13:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((2138361805), (-2138361779)))
					{
						num = 58;
						continue;
					}
					goto IL_0805;
				case 19:
					if (valueCase_ == (ValueOneofCase)17)
					{
						num = 2;
						continue;
					}
					goto IL_04c6;
				case 36:
					{
						num2 ^= ((Cfg.Logiccondition.ConditionBase)(this)).ConditionDateCharacter.GetHashCode();
						goto IL_0353;
					}
					IL_026d:
					num = 25;
					continue;
					IL_0bc0:
					num = 48;
					continue;
					IL_06e5:
					num = 3;
					continue;
					IL_0456:
					num = 29;
					continue;
					IL_0208:
					num = 55;
					continue;
					IL_0928:
					num = 23;
					continue;
					IL_05c8:
					num = 52;
					continue;
					IL_059a:
					num = 8;
					continue;
					IL_0a5c:
					num = 7;
					continue;
					IL_041f:
					num = 68;
					continue;
					IL_084e:
					num = 13;
					continue;
					IL_07de:
					num = 69;
					continue;
					IL_0664:
					num = 46;
					continue;
					IL_03f4:
					num = 14;
					continue;
					IL_096c:
					num = 41;
					continue;
					IL_0805:
					num = 32;
					continue;
					IL_0381:
					num = 5;
					continue;
					IL_066f:
					num = 4;
					continue;
					IL_02d5:
					num = 39;
					continue;
					IL_0353:
					num = 53;
					continue;
					IL_01e5:
					num = 43;
					continue;
					IL_08d1:
					num = 44;
					continue;
					IL_03c5:
					num = 62;
					continue;
					IL_02e0:
					num = 21;
					continue;
					IL_0b92:
					num = 54;
					continue;
					IL_0b72:
					num = 28;
					continue;
					IL_04a6:
					num = 67;
					continue;
					IL_02bf:
					num = 19;
					continue;
					IL_04c6:
					num = 11;
					continue;
					IL_067a:
					num = 33;
					continue;
					IL_01b7:
					num = 70;
					continue;
					IL_05a5:
					num = 10;
					continue;
					IL_04fd:
					num = 16;
					continue;
					IL_0a67:
					num = 1;
					continue;
					IL_02ca:
					num = 15;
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
						goto __obf_state_730_default;
			__obf_state_730_17:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(58))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionScheduleId));
				goto IL_0745;
			__obf_state_730_56:
				if (valueCase_ == (ValueOneofCase)(19))
				{
					goto __obf_state_730_27;
				}
				goto IL_0f5c;
			__obf_state_730_59:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((2145438344), (2145438343)))
				{
					goto __obf_state_730_34;
				}
				goto IL_02a9;
			__obf_state_730_54:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionNone));
				goto IL_06c9;
			__obf_state_730_4:
				if (valueCase_ == (ValueOneofCase)16)
				{
					goto __obf_state_730_15;
				}
				goto IL_0b63;
			__obf_state_730_61:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)186)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionRelationBestCharacter));
				goto IL_0a49;
			__obf_state_730_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(194))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionFailed));
				goto IL_07c7;
			__obf_state_730_31:
				if (valueCase_ == (ValueOneofCase)23)
				{
					goto __obf_state_730_61;
				}
				goto IL_0a49;
			__obf_state_730_7:
				if (valueCase_ == (ValueOneofCase)8)
				{
					goto __obf_state_730_14;
				}
				goto IL_0dba;
			__obf_state_730_42:
				if (valueCase_ == (ValueOneofCase)(31))
				{
					goto __obf_state_730_63;
				}
				goto IL_0452;
			__obf_state_730_35:
				if (valueCase_ == (ValueOneofCase)28)
				{
					goto __obf_state_730_65;
				}
				goto IL_0c7a;
			__obf_state_730_67:
				if (valueCase_ == (ValueOneofCase)(20))
				{
					goto __obf_state_730_45;
				}
				goto IL_0e25;
			__obf_state_730_18:
				if (valueCase_ == (ValueOneofCase)6)
				{
					goto __obf_state_730_13;
				}
				goto IL_0c64;
			__obf_state_730_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)66)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterArrange));
				goto IL_0dba;
			__obf_state_730_48:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)98)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterPressureByIpId));
				goto IL_05d1;
			__obf_state_730_40:
				if (valueCase_ == (ValueOneofCase)34)
				{
					goto __obf_state_730_36;
				}
				goto IL_045d;
			__obf_state_730_36:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1493720069), (-1493719923)))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionInMessageGroup));
				goto IL_045d;
			__obf_state_730_47:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(178))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionAccountGender));
				goto IL_0e9c;
			__obf_state_730_25:
				if (valueCase_ == (ValueOneofCase)(29))
				{
					goto __obf_state_730_30;
				}
				goto IL_05dc;
			__obf_state_730_70:
				if (valueCase_ == (ValueOneofCase)(25))
				{
					goto __obf_state_730_44;
				}
				goto IL_05b0;
			__obf_state_730_66:
				if (_unknownFields != null)
				{
					goto __obf_state_730_49;
				}
				return;
			__obf_state_730_10:
				if (valueCase_ == (ValueOneofCase)(26))
				{
					goto __obf_state_730_58;
				}
				goto IL_0f67;
			__obf_state_730_22:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(114))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterRelationByIpId));
				goto IL_06d4;
			__obf_state_730_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((-846042475), (-2037088262)))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterStatus));
				goto IL_0b63;
			__obf_state_730_24:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)170)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCultivateDifficulty));
				goto IL_034a;
			__obf_state_730_43:
				if (valueCase_ == (ValueOneofCase)(24))
				{
					goto __obf_state_730_6;
				}
				goto IL_07c7;
			__obf_state_730_39:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(0x17CF41DD ^ 399458647))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionBattleMvpIpId));
				goto IL_0add;
			__obf_state_730_44:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)202)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionWeather));
				goto IL_05b0;
			__obf_state_730_45:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)162)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionMustInScheduleList));
				goto IL_0e25;
			__obf_state_730_49:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_730_19:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(218))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterSpecialHealth));
				goto IL_09e1;
			__obf_state_730_26:
				if (valueCase_ == (ValueOneofCase)(12))
				{
					goto __obf_state_730_48;
				}
				goto IL_05d1;
			__obf_state_730_1:
				if (valueCase_ == (ValueOneofCase)(0x23965891 ^ 597055631))
				{
					goto __obf_state_730_28;
				}
				goto IL_06df;
			__obf_state_730_50:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(130))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCompleteStoryIDInScript));
				goto IL_0c9b;
			__obf_state_730_52:
				if (valueCase_ == (ValueOneofCase)(33))
				{
					goto __obf_state_730_39;
				}
				goto IL_0add;
			__obf_state_730_64:
				if (valueCase_ == (ValueOneofCase)17)
				{
					goto __obf_state_730_20;
				}
				goto IL_0f7d;
			__obf_state_730_37:
				if (valueCase_ == (ValueOneofCase)(35))
				{
					goto __obf_state_730_12;
				}
				goto IL_0a3e;
			__obf_state_730_62:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-225272162), (225272183)))
				{
					goto __obf_state_730_24;
				}
				goto IL_034a;
			__obf_state_730_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-890109571), (890109613)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionScriptResult));
				goto IL_0daf;
			__obf_state_730_32:
				if (valueCase_ == (ValueOneofCase)(4))
				{
					goto __obf_state_730_33;
				}
				goto IL_0e5b;
			__obf_state_730_58:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(210))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionRegion));
				goto IL_0f67;
			__obf_state_730_33:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionBattleAppear));
				goto IL_0e5b;
			__obf_state_730_68:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionGlobalValue));
				goto IL_01a1;
			__obf_state_730_57:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(0x21E7AF9D ^ 568831959))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterForm));
				goto IL_05bb;
			__obf_state_730_34:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(122))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterRelationByShowOrder));
				goto IL_02a9;
			__obf_state_730_53:
				if (valueCase_ == (ValueOneofCase)32)
				{
					goto __obf_state_730_50;
				}
				goto IL_0c9b;
			__obf_state_730_65:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(226))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionVtuberUnlockRP));
				goto IL_0c7a;
			__obf_state_730_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(154))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionBattleLastBattleResult));
				goto IL_0a3e;
			__obf_state_730_71:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)106)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterPressureByShowOrder));
				goto IL_038b;
			__obf_state_730_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)90)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionTeamIpidNum));
				goto IL_054b;
			__obf_state_730_9:
				if (valueCase_ == (ValueOneofCase)9)
				{
					goto __obf_state_730_57;
				}
				goto IL_05bb;
			__obf_state_730_23:
				if (valueCase_ == (ValueOneofCase)5)
				{
					goto __obf_state_730_8;
				}
				goto IL_0daf;
			__obf_state_730_30:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)234)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionPlayMovieStoryID));
				goto IL_05dc;
			__obf_state_730_16:
				if (valueCase_ == (ValueOneofCase)(14))
				{
					goto __obf_state_730_22;
				}
				goto IL_06d4;
			__obf_state_730_20:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((399458781), (399458647)))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterHealth));
				goto IL_0f7d;
			__obf_state_730_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionBattleResult));
				goto IL_04f2;
			__obf_state_730_27:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(154))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionLogicFirstIpId));
				goto IL_0f5c;
			__obf_state_730_default:
				if (valueCase_ == (ValueOneofCase)(1))
				{
					goto __obf_state_730_54;
				}
				goto IL_06c9;
			__obf_state_730_60:
				if (valueCase_ == (ValueOneofCase)(22))
				{
					goto __obf_state_730_47;
				}
				goto IL_0e9c;
			__obf_state_730_38:
				if (valueCase_ == (ValueOneofCase)(10))
				{
					goto __obf_state_730_2;
				}
				goto IL_09d6;
			__obf_state_730_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((204414885), (71198922)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterShowPos));
				goto IL_0c64;
			__obf_state_730_46:
				if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((1715253908), (1715253903)))
				{
					goto __obf_state_730_19;
				}
				goto IL_09e1;
			__obf_state_730_21:
				if (valueCase_ == (ValueOneofCase)18)
				{
					goto __obf_state_730_3;
				}
				goto IL_0802;
			__obf_state_730_55:
				if (valueCase_ == (ValueOneofCase)(11))
				{
					goto __obf_state_730_11;
				}
				goto IL_054b;
			__obf_state_730_28:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(242))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionAheadPass));
				goto IL_06df;
			__obf_state_730_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)82)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterScheduleNum));
				goto IL_09d6;
			__obf_state_730_63:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)250)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionFishingSC));
				goto IL_0452;
			__obf_state_730_69:
				if (valueCase_ == (ValueOneofCase)13)
				{
					goto __obf_state_730_71;
				}
				goto IL_038b;
			__obf_state_730_29:
				if (valueCase_ == (ValueOneofCase)2)
				{
					goto __obf_state_730_68;
				}
				goto IL_01a1;
			__obf_state_730_51:
				if (valueCase_ == (ValueOneofCase)7)
				{
					goto __obf_state_730_17;
				}
				goto IL_0745;
			__obf_state_730_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1493720069), (-1493719923)))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionDateCharacter));
				goto IL_0802;
			__obf_state_730_41:
				{
					if (valueCase_ == (ValueOneofCase)3)
					{
						goto __obf_state_730_0;
					}
					goto IL_04f2;
				}
			IL_05d1:
				goto __obf_state_730_69;
			IL_06c9:
				goto __obf_state_730_29;
			IL_0c64:
				goto __obf_state_730_51;
			IL_0802:
				goto __obf_state_730_56;
			IL_0e25:
				goto __obf_state_730_62;
			IL_09d6:
				goto __obf_state_730_55;
			IL_04f2:
				goto __obf_state_730_32;
			IL_0c7a:
				goto __obf_state_730_25;
			IL_02a9:
				goto __obf_state_730_4;
			IL_054b:
				goto __obf_state_730_26;
			IL_038b:
				goto __obf_state_730_16;
			IL_0452:
				goto __obf_state_730_53;
			IL_05bb:
				goto __obf_state_730_38;
			IL_01a1:
				goto __obf_state_730_41;
			IL_0e5b:
				goto __obf_state_730_23;
			IL_0daf:
				goto __obf_state_730_18;
			IL_0dba:
				goto __obf_state_730_9;
			IL_0a3e:
				goto __obf_state_730_66;
			IL_0f7d:
				goto __obf_state_730_21;
			IL_0745:
				goto __obf_state_730_7;
			IL_0c9b:
				goto __obf_state_730_52;
			IL_06df:
				goto __obf_state_730_42;
			IL_07c7:
				goto __obf_state_730_70;
			IL_09e1:
				goto __obf_state_730_35;
			IL_0add:
				goto __obf_state_730_40;
			IL_034a:
				goto __obf_state_730_60;
			IL_06d4:
				goto __obf_state_730_59;
			IL_0a49:
				goto __obf_state_730_43;
			IL_0f67:
				goto __obf_state_730_46;
			IL_0f5c:
				goto __obf_state_730_67;
			IL_05b0:
				goto __obf_state_730_10;
			IL_0b63:
				goto __obf_state_730_64;
			IL_05dc:
				goto __obf_state_730_1;
			IL_0e9c:
				goto __obf_state_730_31;
			IL_045d:
				goto __obf_state_730_37;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 25;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionBattleLastBattleResult));
					goto IL_04f3;
				case 55:
					if (valueCase_ == (ValueOneofCase)(19))
					{
						num = 45;
						continue;
					}
					goto IL_08b5;
				case 38:
					if (valueCase_ == (ValueOneofCase)13)
					{
						num = 32;
						continue;
					}
					goto IL_0e0a;
				case 47:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionFailed))))));
					goto IL_01d7;
				case 16:
					if (valueCase_ == (ValueOneofCase)(20))
					{
						num = 71;
						continue;
					}
					goto IL_082b;
				case 58:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionDateCharacter))));
					goto IL_0bec;
				case 51:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterRelationByShowOrder))))));
					goto IL_0548;
				case 69:
					if (valueCase_ == (ValueOneofCase)7)
					{
						num = 49;
						continue;
					}
					goto IL_053d;
				case 56:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionBattleAppear));
					goto IL_05a7;
				case 49:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionScheduleId));
					goto IL_053d;
				case 54:
					if (valueCase_ == (ValueOneofCase)(0x7FE0CA88 ^ 2145438343))
					{
						num = 51;
						continue;
					}
					goto IL_0548;
				case 17:
					if (valueCase_ == (ValueOneofCase)34)
					{
						num = 0;
						continue;
					}
					goto IL_07da;
				case 15:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterSpecialHealth));
					goto IL_036e;
				case 64:
					if (valueCase_ == (ValueOneofCase)5)
					{
						num = 7;
						continue;
					}
					goto IL_0be1;
				case 60:
					if (valueCase_ == (ValueOneofCase)6)
					{
						num = 40;
						continue;
					}
					goto IL_0632;
				case 1:
					if (valueCase_ == (ValueOneofCase)23)
					{
						num = 70;
						continue;
					}
					goto IL_017a;
				case 70:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionRelationBestCharacter))));
					goto IL_017a;
				case 11:
					if (valueCase_ == (ValueOneofCase)(21))
					{
						num = 36;
						continue;
					}
					goto IL_0e15;
				case 57:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionWeather))))));
					goto IL_07b9;
				case 32:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterPressureByShowOrder))));
					goto IL_0e0a;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterRelationByIpId));
					goto IL_09c6;
				case 42:
					if (valueCase_ == (ValueOneofCase)3)
					{
						num = 37;
						continue;
					}
					goto IL_02a3;
				case 0:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionInMessageGroup))));
					goto IL_07da;
				case 41:
					if (valueCase_ == (ValueOneofCase)(4))
					{
						num = 56;
						continue;
					}
					goto IL_05a7;
				case 19:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionFishingSC))));
					goto IL_0871;
				case 6:
					if (valueCase_ == (ValueOneofCase)(0x23965891 ^ 597055631))
					{
						num = 28;
						continue;
					}
					goto IL_0185;
				case 30:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCompleteStoryIDInScript))));
					goto IL_0208;
				case 40:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterShowPos));
					goto IL_0632;
				case 20:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-1468429859), (1466438143)))
					{
						num = 12;
						continue;
					}
					goto IL_04f3;
				case 37:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionBattleResult));
					goto IL_02a3;
				case 45:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionLogicFirstIpId));
					goto IL_08b5;
				case 53:
					if (valueCase_ == (ValueOneofCase)(0x663CB294 ^ 1715253903))
					{
						num = 15;
						continue;
					}
					goto IL_036e;
				case 63:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionTeamIpidNum))))));
					goto IL_03a9;
				default:
					num2 = 0;
					if (valueCase_ == (ValueOneofCase)(14))
					{
						num = 3;
						continue;
					}
					goto IL_09c6;
				case 50:
					if (valueCase_ == (ValueOneofCase)9)
					{
						num = 33;
						continue;
					}
					goto IL_0b01;
				case 8:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterPressureByIpId))));
					goto IL_0c02;
				case 14:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterScheduleNum))));
					goto IL_09b0;
				case 36:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCultivateDifficulty));
					goto IL_0e15;
				case 23:
					if (valueCase_ == (ValueOneofCase)17)
					{
						num = 24;
						continue;
					}
					goto IL_07cf;
				case 5:
					if (valueCase_ == (ValueOneofCase)(29))
					{
						num = 9;
						continue;
					}
					goto IL_059c;
				case 7:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionScriptResult))));
					goto IL_0be1;
				case 21:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionBattleMvpIpId));
					goto IL_05e0;
				case 34:
					if (valueCase_ == (ValueOneofCase)8)
					{
						num = 65;
						continue;
					}
					goto IL_0820;
				case 27:
					if (valueCase_ == (ValueOneofCase)(33))
					{
						num = 21;
						continue;
					}
					goto IL_05e0;
				case 22:
					if (valueCase_ == (ValueOneofCase)18)
					{
						num = 58;
						continue;
					}
					goto IL_0bec;
				case 33:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterForm));
					goto IL_0b01;
				case 13:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionAccountGender))))));
					goto IL_08aa;
				case 28:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionAheadPass));
					goto IL_0185;
				case 46:
					if (valueCase_ == (ValueOneofCase)(12))
					{
						num = 8;
						continue;
					}
					goto IL_0c02;
				case 62:
					if (valueCase_ == (ValueOneofCase)16)
					{
						num = 44;
						continue;
					}
					goto IL_0cab;
				case 43:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionRegion))));
					goto IL_0411;
				case 67:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((1470916642), (1470916667)))
					{
						num = 57;
						continue;
					}
					goto IL_07b9;
				case 66:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionNone));
					goto IL_02b9;
				case 61:
					if (valueCase_ == (ValueOneofCase)(1))
					{
						num = 66;
						continue;
					}
					goto IL_02b9;
				case 26:
					if (valueCase_ == (ValueOneofCase)32)
					{
						num = 30;
						continue;
					}
					goto IL_0208;
				case 2:
					if (_unknownFields != null)
					{
						num = 31;
						continue;
					}
					break;
				case 52:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((-201418147), (201418157)))
					{
						num = 14;
						continue;
					}
					goto IL_09b0;
				case 29:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((2138361805), (-2138361779)))
					{
						num = 43;
						continue;
					}
					goto IL_0411;
				case 59:
					if (valueCase_ == (ValueOneofCase)(31))
					{
						num = 19;
						continue;
					}
					goto IL_0871;
				case 48:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-1461353317), (-1461353341)))
					{
						num = 47;
						continue;
					}
					goto IL_01d7;
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionGlobalValue))));
					goto IL_0d69;
				case 68:
					if (valueCase_ == (ValueOneofCase)28)
					{
						num = 35;
						continue;
					}
					goto IL_09bb;
				case 35:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionVtuberUnlockRP))));
					goto IL_09bb;
				case 10:
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 4;
						continue;
					}
					goto IL_0d69;
				case 65:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterArrange));
					goto IL_0820;
				case 18:
					if (valueCase_ == (ValueOneofCase)(22))
					{
						num = 13;
						continue;
					}
					goto IL_08aa;
				case 31:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 71:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionMustInScheduleList));
					goto IL_082b;
				case 9:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionPlayMovieStoryID));
					goto IL_059c;
				case 24:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterHealth));
					goto IL_07cf;
				case 44:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterStatus));
					goto IL_0cab;
				case 39:
					{
						if (valueCase_ == (ValueOneofCase)ExprUtility.Multiply((-1698596379), (-1555418321)))
						{
							num = 63;
							continue;
						}
						goto IL_03a9;
					}
					IL_0632:
					num = 50;
					continue;
					IL_09bb:
					num = 22;
					continue;
					IL_0d69:
					num = 23;
					continue;
					IL_0be1:
					num = 69;
					continue;
					IL_036e:
					num = 26;
					continue;
					IL_0e0a:
					num = 20;
					continue;
					IL_07da:
					num = 60;
					continue;
					IL_02b9:
					num = 42;
					continue;
					IL_0411:
					num = 54;
					continue;
					IL_0cab:
					num = 46;
					continue;
					IL_08aa:
					num = 38;
					continue;
					IL_05a7:
					num = 1;
					continue;
					IL_0820:
					num = 29;
					continue;
					IL_05e0:
					num = 18;
					continue;
					IL_04f3:
					num = 68;
					continue;
					IL_059c:
					num = 39;
					continue;
					IL_053d:
					num = 5;
					continue;
					IL_07cf:
					num = 61;
					continue;
					IL_09b0:
					num = 48;
					continue;
					IL_0c02:
					num = 2;
					continue;
					IL_0b01:
					num = 59;
					continue;
					IL_0548:
					num = 41;
					continue;
					IL_03a9:
					num = 6;
					continue;
					IL_0bec:
					num = 53;
					continue;
					IL_0208:
					num = 52;
					continue;
					IL_0185:
					num = 16;
					continue;
					IL_0871:
					num = 11;
					continue;
					IL_08b5:
					num = 17;
					continue;
					IL_082b:
					num = 67;
					continue;
					IL_02a3:
					num = 62;
					continue;
					IL_09c6:
					num = 64;
					continue;
					IL_07b9:
					num = 55;
					continue;
					IL_0e15:
					num = 27;
					continue;
					IL_01d7:
					num = 34;
					continue;
					IL_017a:
					num = 10;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ConditionBase other)
		{
			if (other == null)
			{
				return;
			}
			int num = 71;
			while (true)
			{
				switch (num)
				{
				case 69:
					if (((Cfg.Logiccondition.ConditionBase)(this)).ConditionCultivateDifficulty == null)
					{
						num = 76;
						break;
					}
					goto IL_1109;
				case 25:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionBattleLastBattleResult = (Cfg.Logiccondition.ConditionBattleLastBattleResult)(new ConditionBattleLastBattleResult());
					goto IL_07b5;
				case 84:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionScheduleId = (Cfg.Logiccondition.ConditionScheduleId)(new ConditionScheduleId());
					goto IL_04b2;
				case 70:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterArrange = (Cfg.Logiccondition.ConditionCharacterArrange)(new ConditionCharacterArrange());
					goto IL_070f;
				case 53:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterRelationByShowOrder = (Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(new ConditionCharacterRelationByShowOrder());
					goto IL_0cbd;
				case 3:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionFailed = (Cfg.Logiccondition.ConditionFailed)(new ConditionFailed());
					goto IL_07aa;
				default:
				{
					ValueOneofCase valueOneofCase = ((Cfg.Logiccondition.ConditionBase)(other)).ValueCase;
					switch (ExprUtility.Subtract(((int)valueOneofCase), (ExprUtility.Xor((-2097817526), (-2097817525)))))
					{
					case 12:
						num = 90;
						goto end_IL_000c;
					case 8:
						num = 92;
						goto end_IL_000c;
					case 34:
						num = 56;
						goto end_IL_000c;
					case 20:
						num = 69;
						goto end_IL_000c;
					case 27:
						num = 55;
						goto end_IL_000c;
					case 28:
						num = 21;
						goto end_IL_000c;
					case 10:
						num = 12;
						goto end_IL_000c;
					case 3:
						num = 18;
						goto end_IL_000c;
					case 13:
						num = 104;
						goto end_IL_000c;
					case 31:
						num = 50;
						goto end_IL_000c;
					case 0:
						num = 41;
						goto end_IL_000c;
					case 26:
						num = 5;
						goto end_IL_000c;
					case 11:
						num = 86;
						goto end_IL_000c;
					case 6:
						num = 73;
						goto end_IL_000c;
					case 16:
						num = 95;
						goto end_IL_000c;
					case 18:
						num = 40;
						goto end_IL_000c;
					case 32:
						num = 97;
						goto end_IL_000c;
					case 29:
						num = 67;
						goto end_IL_000c;
					case 22:
						num = 96;
						goto end_IL_000c;
					case 15:
						num = 27;
						goto end_IL_000c;
					case 33:
						num = 38;
						goto end_IL_000c;
					case 19:
						num = 34;
						goto end_IL_000c;
					case 2:
						num = 48;
						goto end_IL_000c;
					case 17:
						num = 43;
						goto end_IL_000c;
					case 5:
						num = 28;
						goto end_IL_000c;
					case 25:
						num = 62;
						goto end_IL_000c;
					case 9:
						num = 29;
						goto end_IL_000c;
					case 1:
						num = 65;
						goto end_IL_000c;
					case 30:
						num = 20;
						goto end_IL_000c;
					case 14:
						num = 9;
						goto end_IL_000c;
					case 21:
						num = 63;
						goto end_IL_000c;
					case 23:
						num = 74;
						goto end_IL_000c;
					case 24:
						num = 2;
						goto end_IL_000c;
					case 4:
						num = 17;
						goto end_IL_000c;
					case 7:
						num = 45;
						goto end_IL_000c;
					}
					goto IL_04dd;
				}
				case 39:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionMustInScheduleList = (Cfg.Logiccondition.ConditionMustInScheduleList)(new ConditionMustInScheduleList());
					goto IL_0491;
				case 92:
					if (((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterForm == null)
					{
						num = 0;
						break;
					}
					goto IL_0c9c;
				case 15:
					((Cfg.Logiccondition.ConditionVtuberUnlockRP)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionVtuberUnlockRP)).MergeFrom((Cfg.Logiccondition.ConditionVtuberUnlockRP)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionVtuberUnlockRP));
					goto IL_04dd;
				case 87:
					((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterRelationByShowOrder)).MergeFrom((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionCharacterRelationByShowOrder));
					goto IL_04dd;
				case 32:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionBattleAppear = (Cfg.Logiccondition.ConditionBattleAppear)(new ConditionBattleAppear());
					goto IL_0269;
				case 30:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterHealth = (Cfg.Logiccondition.ConditionCharacterHealth)(new ConditionCharacterHealth());
					goto IL_0cdd;
				case 67:
					if (((Cfg.Logiccondition.ConditionBase)(this)).ConditionAheadPass == null)
					{
						num = 52;
						break;
					}
					goto IL_0663;
				case 21:
					if (((Cfg.Logiccondition.ConditionBase)(this)).ConditionPlayMovieStoryID == null)
					{
						num = 78;
						break;
					}
					goto IL_0e18;
				case 74:
					if (((Cfg.Logiccondition.ConditionBase)(this)).ConditionFailed == null)
					{
						num = 3;
						break;
					}
					goto IL_07aa;
				case 1:
					((Cfg.Logiccondition.ConditionInMessageGroup)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionInMessageGroup)).MergeFrom((Cfg.Logiccondition.ConditionInMessageGroup)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionInMessageGroup));
					goto IL_04dd;
				case 97:
					if (((Cfg.Logiccondition.ConditionBase)(this)).ConditionBattleMvpIpId == null)
					{
						num = 101;
						break;
					}
					goto IL_0428;
				case 95:
					if (((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterHealth == null)
					{
						num = 30;
						break;
					}
					goto IL_0cdd;
				case 63:
					if (((Cfg.Logiccondition.ConditionBase)(this)).ConditionAccountGender == null)
					{
						num = 31;
						break;
					}
					goto IL_0c50;
				case 38:
					if (((Cfg.Logiccondition.ConditionBase)(this)).ConditionInMessageGroup == null)
					{
						num = 14;
						break;
					}
					goto IL_0508;
				case 88:
					((Cfg.Logiccondition.ConditionCharacterStatus)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterStatus)).MergeFrom((Cfg.Logiccondition.ConditionCharacterStatus)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionCharacterStatus));
					goto IL_04dd;
				case 31:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionAccountGender = (Cfg.Logiccondition.ConditionAccountGender)(new ConditionAccountGender());
					goto IL_0c50;
				case 93:
					((Cfg.Logiccondition.ConditionWeather)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionWeather)).MergeFrom((Cfg.Logiccondition.ConditionWeather)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionWeather));
					goto IL_04dd;
				case 35:
					((Cfg.Logiccondition.ConditionLogicFirstIpId)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionLogicFirstIpId)).MergeFrom((Cfg.Logiccondition.ConditionLogicFirstIpId)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionLogicFirstIpId));
					goto IL_04dd;
				case 100:
					((Cfg.Logiccondition.ConditionCultivateDifficulty)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCultivateDifficulty)).MergeFrom((Cfg.Logiccondition.ConditionCultivateDifficulty)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionCultivateDifficulty));
					goto IL_04dd;
				case 104:
					if (((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterRelationByIpId == null)
					{
						num = 75;
						break;
					}
					goto IL_0600;
				case 41:
					if (((Cfg.Logiccondition.ConditionBase)(this)).ConditionNone == null)
					{
						num = 36;
						break;
					}
					goto IL_0de8;
				case 0:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterForm = (Cfg.Logiccondition.ConditionCharacterForm)(new ConditionCharacterForm());
					goto IL_0c9c;
				case 33:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionTeamIpidNum = (Cfg.Logiccondition.ConditionTeamIpidNum)(new ConditionTeamIpidNum());
					goto IL_0372;
				case 9:
					if (((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterRelationByShowOrder == null)
					{
						num = 53;
						break;
					}
					goto IL_0cbd;
				case 28:
					if (((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterShowPos == null)
					{
						num = 64;
						break;
					}
					goto IL_01c2;
				case 75:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterRelationByIpId = (Cfg.Logiccondition.ConditionCharacterRelationByIpId)(new ConditionCharacterRelationByIpId());
					goto IL_0600;
				case 68:
					((Cfg.Logiccondition.ConditionCharacterArrange)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterArrange)).MergeFrom((Cfg.Logiccondition.ConditionCharacterArrange)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionCharacterArrange));
					goto IL_04dd;
				case 20:
					if (((Cfg.Logiccondition.ConditionBase)(this)).ConditionFishingSC == null)
					{
						num = 82;
						break;
					}
					goto IL_0cf3;
				case 43:
					if (((Cfg.Logiccondition.ConditionBase)(this)).ConditionDateCharacter == null)
					{
						num = 42;
						break;
					}
					goto IL_1197;
				case 61:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionRelationBestCharacter = (Cfg.Logiccondition.ConditionRelationBestCharacter)(new ConditionRelationBestCharacter());
					goto IL_0a81;
				case 18:
					if (((Cfg.Logiccondition.ConditionBase)(this)).ConditionBattleAppear == null)
					{
						num = 32;
						break;
					}
					goto IL_0269;
				case 5:
					if (((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterSpecialHealth == null)
					{
						num = 72;
						break;
					}
					goto IL_0ca7;
				case 44:
					((Cfg.Logiccondition.ConditionAheadPass)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionAheadPass)).MergeFrom((Cfg.Logiccondition.ConditionAheadPass)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionAheadPass));
					goto IL_04dd;
				case 45:
					if (((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterArrange == null)
					{
						num = 70;
						break;
					}
					goto IL_070f;
				case 62:
					if (((Cfg.Logiccondition.ConditionBase)(this)).ConditionRegion == null)
					{
						num = 10;
						break;
					}
					goto IL_0e8d;
				case 98:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionLogicFirstIpId = (Cfg.Logiccondition.ConditionLogicFirstIpId)(new ConditionLogicFirstIpId());
					goto IL_0335;
				case 58:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterScheduleNum = (Cfg.Logiccondition.ConditionCharacterScheduleNum)(new ConditionCharacterScheduleNum());
					goto IL_05a0;
				case 54:
					((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterRelationByIpId)).MergeFrom((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionCharacterRelationByIpId));
					goto IL_04dd;
				case 27:
					if (((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterStatus == null)
					{
						num = 6;
						break;
					}
					goto IL_03f2;
				case 51:
					((Cfg.Logiccondition.ConditionCharacterPressureByIpId)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterPressureByIpId)).MergeFrom((Cfg.Logiccondition.ConditionCharacterPressureByIpId)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionCharacterPressureByIpId));
					goto IL_04dd;
				case 66:
					((Cfg.Logiccondition.ConditionAccountGender)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionAccountGender)).MergeFrom((Cfg.Logiccondition.ConditionAccountGender)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionAccountGender));
					goto IL_04dd;
				case 50:
					if (((Cfg.Logiccondition.ConditionBase)(this)).ConditionCompleteStoryIDInScript == null)
					{
						num = 103;
						break;
					}
					goto IL_0c66;
				case 106:
					((Cfg.Logiccondition.ConditionPlayMovieStoryID)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionPlayMovieStoryID)).MergeFrom((Cfg.Logiccondition.ConditionPlayMovieStoryID)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionPlayMovieStoryID));
					goto IL_04dd;
				case 80:
					((Cfg.Logiccondition.ConditionGlobalValue)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionGlobalValue)).MergeFrom((Cfg.Logiccondition.ConditionGlobalValue)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionGlobalValue));
					goto IL_04dd;
				case 19:
					((Cfg.Logiccondition.ConditionCharacterForm)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterForm)).MergeFrom((Cfg.Logiccondition.ConditionCharacterForm)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionCharacterForm));
					goto IL_04dd;
				case 77:
					((Cfg.Logiccondition.ConditionMustInScheduleList)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionMustInScheduleList)).MergeFrom((Cfg.Logiccondition.ConditionMustInScheduleList)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionMustInScheduleList));
					goto IL_04dd;
				case 101:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionBattleMvpIpId = (Cfg.Logiccondition.ConditionBattleMvpIpId)(new ConditionBattleMvpIpId());
					goto IL_0428;
				case 6:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterStatus = (Cfg.Logiccondition.ConditionCharacterStatus)(new ConditionCharacterStatus());
					goto IL_03f2;
				case 49:
					((Cfg.Logiccondition.ConditionRelationBestCharacter)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionRelationBestCharacter)).MergeFrom((Cfg.Logiccondition.ConditionRelationBestCharacter)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionRelationBestCharacter));
					goto IL_04dd;
				case 52:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionAheadPass = (Cfg.Logiccondition.ConditionAheadPass)(new ConditionAheadPass());
					goto IL_0663;
				case 40:
					if (((Cfg.Logiccondition.ConditionBase)(this)).ConditionLogicFirstIpId == null)
					{
						num = 98;
						break;
					}
					goto IL_0335;
				case 16:
					((Cfg.Logiccondition.ConditionNone)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionNone)).MergeFrom((Cfg.Logiccondition.ConditionNone)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionNone));
					goto IL_04dd;
				case 34:
					if (((Cfg.Logiccondition.ConditionBase)(this)).ConditionMustInScheduleList == null)
					{
						num = 39;
						break;
					}
					goto IL_0491;
				case 82:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionFishingSC = (Cfg.Logiccondition.ConditionFishingSC)(new ConditionFishingSC());
					goto IL_0cf3;
				case 22:
					((Cfg.Logiccondition.ConditionFishingSC)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionFishingSC)).MergeFrom((Cfg.Logiccondition.ConditionFishingSC)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionFishingSC));
					goto IL_04dd;
				case 91:
					((Cfg.Logiccondition.ConditionCharacterSpecialHealth)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterSpecialHealth)).MergeFrom((Cfg.Logiccondition.ConditionCharacterSpecialHealth)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionCharacterSpecialHealth));
					goto IL_04dd;
				case 42:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionDateCharacter = (Cfg.Logiccondition.ConditionDateCharacter)(new ConditionDateCharacter());
					goto IL_1197;
				case 2:
					if (((Cfg.Logiccondition.ConditionBase)(this)).ConditionWeather == null)
					{
						num = 81;
						break;
					}
					goto IL_03fd;
				case 57:
					((Cfg.Logiccondition.ConditionBattleLastBattleResult)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionBattleLastBattleResult)).MergeFrom((Cfg.Logiccondition.ConditionBattleLastBattleResult)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionBattleLastBattleResult));
					goto IL_04dd;
				case 23:
					((Cfg.Logiccondition.ConditionTeamIpidNum)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionTeamIpidNum)).MergeFrom((Cfg.Logiccondition.ConditionTeamIpidNum)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionTeamIpidNum));
					goto IL_04dd;
				case 60:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionBattleResult = (Cfg.Logiccondition.ConditionBattleResult)(new ConditionBattleResult());
					goto IL_084f;
				case 94:
					((Cfg.Logiccondition.ConditionCompleteStoryIDInScript)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCompleteStoryIDInScript)).MergeFrom((Cfg.Logiccondition.ConditionCompleteStoryIDInScript)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionCompleteStoryIDInScript));
					goto IL_04dd;
				case 89:
					((Cfg.Logiccondition.ConditionScheduleId)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionScheduleId)).MergeFrom((Cfg.Logiccondition.ConditionScheduleId)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionScheduleId));
					goto IL_04dd;
				case 29:
					if (((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterScheduleNum == null)
					{
						num = 58;
						break;
					}
					goto IL_05a0;
				case 36:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionNone = (Cfg.Logiccondition.ConditionNone)(new ConditionNone());
					goto IL_0de8;
				case 59:
					((Cfg.Logiccondition.ConditionCharacterPressureByShowOrder)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterPressureByShowOrder)).MergeFrom((Cfg.Logiccondition.ConditionCharacterPressureByShowOrder)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionCharacterPressureByShowOrder));
					goto IL_04dd;
				case 90:
					if (((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterPressureByShowOrder == null)
					{
						num = 85;
						break;
					}
					goto IL_0a3c;
				case 13:
					((Cfg.Logiccondition.ConditionRegion)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionRegion)).MergeFrom((Cfg.Logiccondition.ConditionRegion)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionRegion));
					goto IL_04dd;
				case 55:
					if (((Cfg.Logiccondition.ConditionBase)(this)).ConditionVtuberUnlockRP == null)
					{
						num = 37;
						break;
					}
					goto IL_0b66;
				case 7:
					((Cfg.Logiccondition.ConditionScriptResult)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionScriptResult)).MergeFrom((Cfg.Logiccondition.ConditionScriptResult)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionScriptResult));
					goto IL_04dd;
				case 26:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionGlobalValue = (Cfg.Logiccondition.ConditionGlobalValue)(new ConditionGlobalValue());
					goto IL_060b;
				case 8:
					((Cfg.Logiccondition.ConditionBattleResult)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionBattleResult)).MergeFrom((Cfg.Logiccondition.ConditionBattleResult)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionBattleResult));
					goto IL_04dd;
				case 83:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterPressureByIpId = (Cfg.Logiccondition.ConditionCharacterPressureByIpId)(new ConditionCharacterPressureByIpId());
					goto IL_08de;
				case 86:
					if (((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterPressureByIpId == null)
					{
						num = 83;
						break;
					}
					goto IL_08de;
				case 48:
					if (((Cfg.Logiccondition.ConditionBase)(this)).ConditionBattleResult == null)
					{
						num = 60;
						break;
					}
					goto IL_084f;
				case 12:
					if (((Cfg.Logiccondition.ConditionBase)(this)).ConditionTeamIpidNum == null)
					{
						num = 33;
						break;
					}
					goto IL_0372;
				case 56:
					if (((Cfg.Logiccondition.ConditionBase)(this)).ConditionBattleLastBattleResult == null)
					{
						num = 25;
						break;
					}
					goto IL_07b5;
				case 37:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionVtuberUnlockRP = (Cfg.Logiccondition.ConditionVtuberUnlockRP)(new ConditionVtuberUnlockRP());
					goto IL_0b66;
				case 99:
					((Cfg.Logiccondition.ConditionBattleMvpIpId)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionBattleMvpIpId)).MergeFrom((Cfg.Logiccondition.ConditionBattleMvpIpId)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionBattleMvpIpId));
					goto IL_04dd;
				case 14:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionInMessageGroup = (Cfg.Logiccondition.ConditionInMessageGroup)(new ConditionInMessageGroup());
					goto IL_0508;
				case 11:
					((Cfg.Logiccondition.ConditionDateCharacter)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionDateCharacter)).MergeFrom((Cfg.Logiccondition.ConditionDateCharacter)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionDateCharacter));
					goto IL_04dd;
				case 64:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterShowPos = (Cfg.Logiccondition.ConditionCharacterShowPos)(new ConditionCharacterShowPos());
					goto IL_01c2;
				case 65:
					if (((Cfg.Logiccondition.ConditionBase)(this)).ConditionGlobalValue == null)
					{
						num = 26;
						break;
					}
					goto IL_060b;
				case 102:
					((Cfg.Logiccondition.ConditionFailed)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionFailed)).MergeFrom((Cfg.Logiccondition.ConditionFailed)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionFailed));
					goto IL_04dd;
				case 72:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterSpecialHealth = (Cfg.Logiccondition.ConditionCharacterSpecialHealth)(new ConditionCharacterSpecialHealth());
					goto IL_0ca7;
				case 4:
					((Cfg.Logiccondition.ConditionCharacterHealth)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterHealth)).MergeFrom((Cfg.Logiccondition.ConditionCharacterHealth)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionCharacterHealth));
					goto IL_04dd;
				case 47:
					((Cfg.Logiccondition.ConditionBattleAppear)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionBattleAppear)).MergeFrom((Cfg.Logiccondition.ConditionBattleAppear)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionBattleAppear));
					goto IL_04dd;
				case 73:
					if (((Cfg.Logiccondition.ConditionBase)(this)).ConditionScheduleId == null)
					{
						num = 84;
						break;
					}
					goto IL_04b2;
				case 85:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterPressureByShowOrder = (Cfg.Logiccondition.ConditionCharacterPressureByShowOrder)(new ConditionCharacterPressureByShowOrder());
					goto IL_0a3c;
				case 81:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionWeather = (Cfg.Logiccondition.ConditionWeather)(new ConditionWeather());
					goto IL_03fd;
				case 79:
					((Cfg.Logiccondition.ConditionCharacterScheduleNum)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterScheduleNum)).MergeFrom((Cfg.Logiccondition.ConditionCharacterScheduleNum)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionCharacterScheduleNum));
					goto IL_04dd;
				case 10:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionRegion = (Cfg.Logiccondition.ConditionRegion)(new ConditionRegion());
					goto IL_0e8d;
				case 103:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionCompleteStoryIDInScript = (Cfg.Logiccondition.ConditionCompleteStoryIDInScript)(new ConditionCompleteStoryIDInScript());
					goto IL_0c66;
				case 46:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionScriptResult = (Cfg.Logiccondition.ConditionScriptResult)(new ConditionScriptResult());
					goto IL_0b7c;
				case 105:
					((Cfg.Logiccondition.ConditionCharacterShowPos)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterShowPos)).MergeFrom((Cfg.Logiccondition.ConditionCharacterShowPos)(((Cfg.Logiccondition.ConditionBase)(other)).ConditionCharacterShowPos));
					goto IL_04dd;
				case 17:
					if (((Cfg.Logiccondition.ConditionBase)(this)).ConditionScriptResult == null)
					{
						num = 46;
						break;
					}
					goto IL_0b7c;
				case 76:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionCultivateDifficulty = (Cfg.Logiccondition.ConditionCultivateDifficulty)(new ConditionCultivateDifficulty());
					goto IL_1109;
				case 78:
					((Cfg.Logiccondition.ConditionBase)(this)).ConditionPlayMovieStoryID = (Cfg.Logiccondition.ConditionPlayMovieStoryID)(new ConditionPlayMovieStoryID());
					goto IL_0e18;
				case 96:
					if (((Cfg.Logiccondition.ConditionBase)(this)).ConditionRelationBestCharacter == null)
					{
						num = 61;
						break;
					}
					goto IL_0a81;
				case 24:
					{
						_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0b7c:
					num = 7;
					break;
					IL_07b5:
					num = 57;
					break;
					IL_0e18:
					num = 106;
					break;
					IL_08de:
					num = 51;
					break;
					IL_060b:
					num = 80;
					break;
					IL_0663:
					num = 44;
					break;
					IL_0b66:
					num = 15;
					break;
					IL_0a3c:
					num = 59;
					break;
					IL_0cdd:
					num = 4;
					break;
					IL_084f:
					num = 8;
					break;
					IL_03fd:
					num = 93;
					break;
					IL_0269:
					num = 47;
					break;
					IL_0c66:
					num = 94;
					break;
					IL_03f2:
					num = 88;
					break;
					IL_05a0:
					num = 79;
					break;
					IL_0335:
					num = 35;
					break;
					IL_1109:
					num = 100;
					break;
					IL_0e8d:
					num = 13;
					break;
					IL_0c9c:
					num = 19;
					break;
					IL_0ca7:
					num = 91;
					break;
					IL_0491:
					num = 77;
					break;
					IL_0a81:
					num = 49;
					break;
					IL_1197:
					num = 11;
					break;
					IL_04dd:
					num = 24;
					break;
					IL_0cf3:
					num = 22;
					break;
					IL_01c2:
					num = 105;
					break;
					IL_07aa:
					num = 102;
					break;
					IL_0372:
					num = 23;
					break;
					IL_0de8:
					num = 16;
					break;
					IL_0cbd:
					num = 87;
					break;
					IL_0600:
					num = 54;
					break;
					IL_0508:
					num = 1;
					break;
					IL_070f:
					num = 68;
					break;
					IL_0c50:
					num = 66;
					break;
					IL_04b2:
					num = 89;
					break;
					IL_0428:
					num = 99;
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
			uint num2 = default;
			ConditionFailed conditionFailed = default;
			ConditionCharacterRelationByIpId conditionCharacterRelationByIpId = default;
			ConditionCharacterSpecialHealth conditionCharacterSpecialHealth = default;
			ConditionBattleLastBattleResult conditionBattleLastBattleResult = default;
			ConditionScheduleId conditionScheduleId = default;
			ConditionInMessageGroup conditionInMessageGroup = default;
			ConditionMustInScheduleList conditionMustInScheduleList = default;
			ConditionScriptResult conditionScriptResult = default;
			ConditionCharacterStatus conditionCharacterStatus = default;
			ConditionCharacterHealth conditionCharacterHealth = default;
			ConditionCharacterForm conditionCharacterForm = default;
			ConditionFishingSC conditionFishingSC = default;
			ConditionPlayMovieStoryID conditionPlayMovieStoryID = default;
			ConditionGlobalValue conditionGlobalValue = default;
			ConditionCharacterArrange conditionCharacterArrange = default;
			ConditionDateCharacter conditionDateCharacter = default;
			ConditionNone conditionNone = default;
			ConditionWeather conditionWeather = default;
			ConditionAheadPass conditionAheadPass = default;
			ConditionBattleAppear conditionBattleAppear = default;
			ConditionCompleteStoryIDInScript conditionCompleteStoryIDInScript = default;
			ConditionCharacterPressureByIpId conditionCharacterPressureByIpId = default;
			ConditionRegion conditionRegion = default;
			ConditionBattleResult conditionBattleResult = default;
			ConditionBattleMvpIpId conditionBattleMvpIpId = default;
			ConditionTeamIpidNum conditionTeamIpidNum = default;
			ConditionAccountGender conditionAccountGender = default;
			ConditionCultivateDifficulty conditionCultivateDifficulty = default;
			ConditionVtuberUnlockRP conditionVtuberUnlockRP = default;
			ConditionCharacterRelationByShowOrder conditionCharacterRelationByShowOrder = default;
			ConditionCharacterScheduleNum conditionCharacterScheduleNum = default;
			ConditionCharacterPressureByShowOrder conditionCharacterPressureByShowOrder = default;
			ConditionRelationBestCharacter conditionRelationBestCharacter = default;
			ConditionCharacterShowPos conditionCharacterShowPos = default;
			ConditionLogicFirstIpId conditionLogicFirstIpId = default;
			while (true)
			{
				int num = 141;
				while (true)
				{
					switch (num)
					{
					case 92:
						num = ((num2 != (uint)106) ? 84 : 78);
						continue;
					case 8:
						((Cfg.Logiccondition.ConditionFailed)(conditionFailed)).MergeFrom((Cfg.Logiccondition.ConditionFailed)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionFailed));
						goto IL_130a;
					case 12:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(conditionCharacterRelationByIpId));
						((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterRelationByIpId = (Cfg.Logiccondition.ConditionCharacterRelationByIpId)(conditionCharacterRelationByIpId);
						break;
					case 81:
						num = ((num2 <= (uint)82) ? 44 : 39);
						continue;
					case 147:
						num = ((num2 == (uint)(10)) ? 80 : 56);
						continue;
					case 82:
						conditionCharacterSpecialHealth = new ConditionCharacterSpecialHealth();
						if (valueCase_ == (ValueOneofCase)(0x663CB294 ^ 1715253903))
						{
							num = 118;
							continue;
						}
						goto IL_115c;
					case 65:
						conditionBattleLastBattleResult = new ConditionBattleLastBattleResult();
						if (valueCase_ == (ValueOneofCase)(35))
						{
							num = 109;
							continue;
						}
						goto IL_1989;
					case 86:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(conditionScheduleId));
						((Cfg.Logiccondition.ConditionBase)(this)).ConditionScheduleId = (Cfg.Logiccondition.ConditionScheduleId)(conditionScheduleId);
						break;
					case 55:
						conditionInMessageGroup = new ConditionInMessageGroup();
						if (valueCase_ == (ValueOneofCase)34)
						{
							num = 68;
							continue;
						}
						goto IL_03fc;
					case 69:
						((Cfg.Logiccondition.ConditionMustInScheduleList)(conditionMustInScheduleList)).MergeFrom((Cfg.Logiccondition.ConditionMustInScheduleList)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionMustInScheduleList));
						goto IL_1843;
					case 32:
						conditionScriptResult = new ConditionScriptResult();
						if (valueCase_ == (ValueOneofCase)5)
						{
							num = 63;
							continue;
						}
						goto IL_1190;
					case 114:
						((Cfg.Logiccondition.ConditionCharacterStatus)(conditionCharacterStatus)).MergeFrom((Cfg.Logiccondition.ConditionCharacterStatus)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterStatus));
						goto IL_12b1;
					case 60:
						((Cfg.Logiccondition.ConditionCharacterHealth)(conditionCharacterHealth)).MergeFrom((Cfg.Logiccondition.ConditionCharacterHealth)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterHealth));
						goto IL_09b3;
					case 43:
						conditionCharacterForm = new ConditionCharacterForm();
						if (valueCase_ == (ValueOneofCase)9)
						{
							num = 152;
							continue;
						}
						goto IL_0806;
					case 33:
						conditionFishingSC = new ConditionFishingSC();
						if (valueCase_ == (ValueOneofCase)(31))
						{
							num = 142;
							continue;
						}
						goto IL_16b3;
					case 27:
						conditionPlayMovieStoryID = new ConditionPlayMovieStoryID();
						if (valueCase_ == (ValueOneofCase)(29))
						{
							num = 93;
							continue;
						}
						goto IL_032b;
					case 73:
						((Cfg.Logiccondition.ConditionGlobalValue)(conditionGlobalValue)).MergeFrom((Cfg.Logiccondition.ConditionGlobalValue)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionGlobalValue));
						goto IL_1995;
					case 129:
						num = ((num2 != (uint)ExprUtility.Multiply((-846042475), (-2037088262))) ? 105 : 64);
						continue;
					case 153:
						if (num2 != (uint)(242))
						{
							goto IL_0ef8;
						}
						num = 6;
						continue;
					case 144:
						conditionCharacterArrange = new ConditionCharacterArrange();
						if (valueCase_ == (ValueOneofCase)8)
						{
							num = 38;
							continue;
						}
						goto IL_10bc;
					case 113:
						((Cfg.Logiccondition.ConditionDateCharacter)(conditionDateCharacter)).MergeFrom((Cfg.Logiccondition.ConditionDateCharacter)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionDateCharacter));
						goto IL_029c;
					case 125:
						((Cfg.Logiccondition.ConditionNone)(conditionNone)).MergeFrom((Cfg.Logiccondition.ConditionNone)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionNone));
						goto IL_06ff;
					case 48:
						num = ((num2 <= (uint)(226)) ? 5 : 24);
						continue;
					case 71:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(conditionWeather));
						((Cfg.Logiccondition.ConditionBase)(this)).ConditionWeather = (Cfg.Logiccondition.ConditionWeather)(conditionWeather);
						break;
					case 115:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(conditionAheadPass));
						((Cfg.Logiccondition.ConditionBase)(this)).ConditionAheadPass = (Cfg.Logiccondition.ConditionAheadPass)(conditionAheadPass);
						break;
					case 139:
						num = ((num2 == (uint)(274)) ? 55 : 133);
						continue;
					case 40:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(conditionBattleAppear));
						((Cfg.Logiccondition.ConditionBase)(this)).ConditionBattleAppear = (Cfg.Logiccondition.ConditionBattleAppear)(conditionBattleAppear);
						break;
					case 22:
						num = ((num2 != (uint)(42)) ? 124 : 32);
						continue;
					case 68:
						((Cfg.Logiccondition.ConditionInMessageGroup)(conditionInMessageGroup)).MergeFrom((Cfg.Logiccondition.ConditionInMessageGroup)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionInMessageGroup));
						goto IL_03fc;
					case 45:
						if (num2 != (uint)186)
						{
							goto IL_0ef8;
						}
						num = 90;
						continue;
					case 98:
						num = ((num2 <= (uint)98) ? 81 : 20);
						continue;
					case 131:
						conditionMustInScheduleList = new ConditionMustInScheduleList();
						if (valueCase_ == (ValueOneofCase)(20))
						{
							num = 69;
							continue;
						}
						goto IL_1843;
					case 128:
						((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(conditionCharacterRelationByIpId)).MergeFrom((Cfg.Logiccondition.ConditionCharacterRelationByIpId)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterRelationByIpId));
						goto IL_13d4;
					case 117:
						conditionCompleteStoryIDInScript = new ConditionCompleteStoryIDInScript();
						if (valueCase_ == (ValueOneofCase)32)
						{
							num = 57;
							continue;
						}
						goto IL_0fc8;
					case 122:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(conditionCharacterPressureByIpId));
						((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterPressureByIpId = (Cfg.Logiccondition.ConditionCharacterPressureByIpId)(conditionCharacterPressureByIpId);
						break;
					case 108:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(conditionRegion));
						((Cfg.Logiccondition.ConditionBase)(this)).ConditionRegion = (Cfg.Logiccondition.ConditionRegion)(conditionRegion);
						break;
					case 148:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(conditionBattleResult));
						((Cfg.Logiccondition.ConditionBase)(this)).ConditionBattleResult = (Cfg.Logiccondition.ConditionBattleResult)(conditionBattleResult);
						break;
					case 28:
						num = ((num2 != (uint)(122)) ? 129 : 94);
						continue;
					case 41:
						num = ((num2 == (uint)250) ? 33 : 136);
						continue;
					case 110:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(conditionScriptResult));
						((Cfg.Logiccondition.ConditionBase)(this)).ConditionScriptResult = (Cfg.Logiccondition.ConditionScriptResult)(conditionScriptResult);
						break;
					case 100:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(conditionBattleMvpIpId));
						((Cfg.Logiccondition.ConditionBase)(this)).ConditionBattleMvpIpId = (Cfg.Logiccondition.ConditionBattleMvpIpId)(conditionBattleMvpIpId);
						break;
					case 126:
						num = ((num2 > (uint)186) ? 149 : 17);
						continue;
					case 134:
						conditionBattleResult = new ConditionBattleResult();
						if (valueCase_ == (ValueOneofCase)3)
						{
							num = 37;
							continue;
						}
						goto IL_0c9f;
					case 106:
						conditionCharacterPressureByIpId = new ConditionCharacterPressureByIpId();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-2121671537), (-2121671549)))
						{
							num = 51;
							continue;
						}
						goto IL_152f;
					case 84:
						if (num2 != (uint)ExprUtility.Add((1108619749), (-1108619635)))
						{
							goto IL_0ef8;
						}
						num = 85;
						continue;
					case 61:
						conditionBattleAppear = new ConditionBattleAppear();
						if (valueCase_ == (ValueOneofCase)(4))
						{
							num = 35;
							continue;
						}
						goto IL_086c;
					case 142:
						((Cfg.Logiccondition.ConditionFishingSC)(conditionFishingSC)).MergeFrom((Cfg.Logiccondition.ConditionFishingSC)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionFishingSC));
						goto IL_16b3;
					case 51:
						((Cfg.Logiccondition.ConditionCharacterPressureByIpId)(conditionCharacterPressureByIpId)).MergeFrom((Cfg.Logiccondition.ConditionCharacterPressureByIpId)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterPressureByIpId));
						goto IL_152f;
					case 77:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(conditionTeamIpidNum));
						((Cfg.Logiccondition.ConditionBase)(this)).ConditionTeamIpidNum = (Cfg.Logiccondition.ConditionTeamIpidNum)(conditionTeamIpidNum);
						break;
					case 52:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(conditionCharacterForm));
						((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterForm = (Cfg.Logiccondition.ConditionCharacterForm)(conditionCharacterForm);
						break;
					case 116:
						((Cfg.Logiccondition.ConditionAccountGender)(conditionAccountGender)).MergeFrom((Cfg.Logiccondition.ConditionAccountGender)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionAccountGender));
						goto IL_0884;
					case 132:
						num = ((num2 != (uint)(26)) ? 58 : 134);
						continue;
					case 59:
						num = ((num2 > (uint)170) ? 126 : 145);
						continue;
					case 18:
						if (num2 != (uint)(226))
						{
							goto IL_0ef8;
						}
						num = 14;
						continue;
					case 105:
						if (num2 == (uint)(0x17CF41DD ^ 399458647))
						{
							num = 151;
							continue;
						}
						goto IL_0ef8;
					case 24:
						num = ((num2 == (uint)234) ? 27 : 153);
						continue;
					case 7:
						num = ((num2 != (uint)202) ? 140 : 42);
						continue;
					case 146:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(conditionCultivateDifficulty));
						((Cfg.Logiccondition.ConditionBase)(this)).ConditionCultivateDifficulty = (Cfg.Logiccondition.ConditionCultivateDifficulty)(conditionCultivateDifficulty);
						break;
					case 83:
						num = ((num2 <= (uint)(210)) ? 59 : 54);
						continue;
					case 2:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(conditionVtuberUnlockRP));
						((Cfg.Logiccondition.ConditionBase)(this)).ConditionVtuberUnlockRP = (Cfg.Logiccondition.ConditionVtuberUnlockRP)(conditionVtuberUnlockRP);
						break;
					case 133:
						if (num2 != (uint)282)
						{
							goto IL_0ef8;
						}
						num = 65;
						continue;
					case 97:
						((Cfg.Logiccondition.ConditionScheduleId)(conditionScheduleId)).MergeFrom((Cfg.Logiccondition.ConditionScheduleId)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionScheduleId));
						goto IL_1928;
					case 30:
						if (num2 != (uint)82)
						{
							goto IL_0ef8;
						}
						num = 49;
						continue;
					case 143:
						((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(conditionCharacterRelationByShowOrder)).MergeFrom((Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterRelationByShowOrder));
						goto IL_11b2;
					case 80:
						conditionNone = new ConditionNone();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							num = 125;
							continue;
						}
						goto IL_06ff;
					case 0:
						if (num2 != (uint)66)
						{
							goto IL_0ef8;
						}
						num = 144;
						continue;
					case 130:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(conditionInMessageGroup));
						((Cfg.Logiccondition.ConditionBase)(this)).ConditionInMessageGroup = (Cfg.Logiccondition.ConditionInMessageGroup)(conditionInMessageGroup);
						break;
					case 119:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(conditionCharacterSpecialHealth));
						((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterSpecialHealth = (Cfg.Logiccondition.ConditionCharacterSpecialHealth)(conditionCharacterSpecialHealth);
						break;
					case 31:
						conditionAccountGender = new ConditionAccountGender();
						if (valueCase_ == (ValueOneofCase)(22))
						{
							num = 116;
							continue;
						}
						goto IL_0884;
					case 54:
						num = ((num2 <= (uint)(242)) ? 48 : 75);
						continue;
					case 74:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(conditionDateCharacter));
						((Cfg.Logiccondition.ConditionBase)(this)).ConditionDateCharacter = (Cfg.Logiccondition.ConditionDateCharacter)(conditionDateCharacter);
						break;
					case 76:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(conditionFishingSC));
						((Cfg.Logiccondition.ConditionBase)(this)).ConditionFishingSC = (Cfg.Logiccondition.ConditionFishingSC)(conditionFishingSC);
						break;
					case 46:
						((Cfg.Logiccondition.ConditionCharacterScheduleNum)(conditionCharacterScheduleNum)).MergeFrom((Cfg.Logiccondition.ConditionCharacterScheduleNum)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterScheduleNum));
						goto IL_02fb;
					case 88:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(conditionCharacterPressureByShowOrder));
						((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterPressureByShowOrder = (Cfg.Logiccondition.ConditionCharacterPressureByShowOrder)(conditionCharacterPressureByShowOrder);
						break;
					case 13:
						conditionScheduleId = new ConditionScheduleId();
						if (valueCase_ == (ValueOneofCase)7)
						{
							num = 97;
							continue;
						}
						goto IL_1928;
					case 64:
						conditionCharacterStatus = new ConditionCharacterStatus();
						if (valueCase_ == (ValueOneofCase)16)
						{
							num = 114;
							continue;
						}
						goto IL_12b1;
					case 63:
						((Cfg.Logiccondition.ConditionScriptResult)(conditionScriptResult)).MergeFrom((Cfg.Logiccondition.ConditionScriptResult)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionScriptResult));
						goto IL_1190;
					case 36:
						((Cfg.Logiccondition.ConditionRelationBestCharacter)(conditionRelationBestCharacter)).MergeFrom((Cfg.Logiccondition.ConditionRelationBestCharacter)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionRelationBestCharacter));
						goto IL_1103;
					case 145:
						num = ((num2 <= (uint)ExprUtility.Xor((-481641651), (-481641513))) ? 50 : 102);
						continue;
					case 135:
						conditionBattleMvpIpId = new ConditionBattleMvpIpId();
						if (valueCase_ == (ValueOneofCase)(33))
						{
							num = 4;
							continue;
						}
						goto IL_1295;
					case 85:
						conditionCharacterRelationByIpId = new ConditionCharacterRelationByIpId();
						if (valueCase_ == (ValueOneofCase)(14))
						{
							num = 128;
							continue;
						}
						goto IL_13d4;
					case 138:
						((Cfg.Logiccondition.ConditionAheadPass)(conditionAheadPass)).MergeFrom((Cfg.Logiccondition.ConditionAheadPass)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionAheadPass));
						goto IL_0f84;
					case 103:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(conditionGlobalValue));
						((Cfg.Logiccondition.ConditionBase)(this)).ConditionGlobalValue = (Cfg.Logiccondition.ConditionGlobalValue)(conditionGlobalValue);
						break;
					case 79:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(conditionCharacterShowPos));
						((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterShowPos = (Cfg.Logiccondition.ConditionCharacterShowPos)(conditionCharacterShowPos);
						break;
					case 57:
						((Cfg.Logiccondition.ConditionCompleteStoryIDInScript)(conditionCompleteStoryIDInScript)).MergeFrom((Cfg.Logiccondition.ConditionCompleteStoryIDInScript)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCompleteStoryIDInScript));
						goto IL_0fc8;
					case 16:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(conditionRelationBestCharacter));
						((Cfg.Logiccondition.ConditionBase)(this)).ConditionRelationBestCharacter = (Cfg.Logiccondition.ConditionRelationBestCharacter)(conditionRelationBestCharacter);
						break;
					case 53:
						((Cfg.Logiccondition.ConditionTeamIpidNum)(conditionTeamIpidNum)).MergeFrom((Cfg.Logiccondition.ConditionTeamIpidNum)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionTeamIpidNum));
						goto IL_0b7a;
					case 151:
						conditionCharacterHealth = new ConditionCharacterHealth();
						if (valueCase_ == (ValueOneofCase)17)
						{
							num = 60;
							continue;
						}
						goto IL_09b3;
					case 96:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(conditionBattleLastBattleResult));
						((Cfg.Logiccondition.ConditionBase)(this)).ConditionBattleLastBattleResult = (Cfg.Logiccondition.ConditionBattleLastBattleResult)(conditionBattleLastBattleResult);
						break;
					case 93:
						((Cfg.Logiccondition.ConditionPlayMovieStoryID)(conditionPlayMovieStoryID)).MergeFrom((Cfg.Logiccondition.ConditionPlayMovieStoryID)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionPlayMovieStoryID));
						goto IL_032b;
					case 102:
						num = ((num2 != (uint)162) ? 70 : 131);
						continue;
					case 156:
						conditionGlobalValue = new ConditionGlobalValue();
						if (valueCase_ == (ValueOneofCase)2)
						{
							num = 73;
							continue;
						}
						goto IL_1995;
					case 72:
						if (num2 != (uint)98)
						{
							goto IL_0ef8;
						}
						num = 106;
						continue;
					case 121:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(conditionAccountGender));
						((Cfg.Logiccondition.ConditionBase)(this)).ConditionAccountGender = (Cfg.Logiccondition.ConditionAccountGender)(conditionAccountGender);
						break;
					case 39:
						num = ((num2 == (uint)90) ? 112 : 72);
						continue;
					case 19:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(conditionCharacterHealth));
						((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterHealth = (Cfg.Logiccondition.ConditionCharacterHealth)(conditionCharacterHealth);
						break;
					case 6:
						conditionAheadPass = new ConditionAheadPass();
						if (valueCase_ == (ValueOneofCase)(0x23965891 ^ 597055631))
						{
							num = 138;
							continue;
						}
						goto IL_0f84;
					case 152:
						((Cfg.Logiccondition.ConditionCharacterForm)(conditionCharacterForm)).MergeFrom((Cfg.Logiccondition.ConditionCharacterForm)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterForm));
						goto IL_0806;
					case 44:
						num = ((num2 == (uint)(0x21E7AF9D ^ 568831959)) ? 43 : 30);
						continue;
					case 87:
						conditionRegion = new ConditionRegion();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Add((2138361805), (-2138361779)))
						{
							num = 154;
							continue;
						}
						goto IL_14ca;
					case 104:
						((Cfg.Logiccondition.ConditionCultivateDifficulty)(conditionCultivateDifficulty)).MergeFrom((Cfg.Logiccondition.ConditionCultivateDifficulty)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCultivateDifficulty));
						goto IL_07a8;
					case 38:
						((Cfg.Logiccondition.ConditionCharacterArrange)(conditionCharacterArrange)).MergeFrom((Cfg.Logiccondition.ConditionCharacterArrange)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterArrange));
						goto IL_10bc;
					case 35:
						((Cfg.Logiccondition.ConditionBattleAppear)(conditionBattleAppear)).MergeFrom((Cfg.Logiccondition.ConditionBattleAppear)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionBattleAppear));
						goto IL_086c;
					case 70:
						if (num2 != (uint)170)
						{
							goto IL_0ef8;
						}
						num = 111;
						continue;
					case 136:
						if (num2 != (uint)ExprUtility.Add((1918948885), (-1918948627)))
						{
							goto IL_0ef8;
						}
						num = 117;
						continue;
					case 29:
						num = ((num2 > (uint)18) ? 132 : 147);
						continue;
					case 42:
						conditionWeather = new ConditionWeather();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((1470916642), (1470916667)))
						{
							num = 150;
							continue;
						}
						goto IL_05fb;
					case 124:
						if (num2 != (uint)(50))
						{
							goto IL_0ef8;
						}
						num = 3;
						continue;
					case 101:
						((Cfg.Logiccondition.ConditionCharacterPressureByShowOrder)(conditionCharacterPressureByShowOrder)).MergeFrom((Cfg.Logiccondition.ConditionCharacterPressureByShowOrder)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterPressureByShowOrder));
						goto IL_15de;
					case 26:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(conditionCharacterScheduleNum));
						((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterScheduleNum = (Cfg.Logiccondition.ConditionCharacterScheduleNum)(conditionCharacterScheduleNum);
						break;
					case 58:
						if (num2 != (uint)34)
						{
							goto IL_0ef8;
						}
						num = 61;
						continue;
					case 89:
						num = ((num2 != (uint)(58)) ? 0 : 13);
						continue;
					case 3:
						conditionCharacterShowPos = new ConditionCharacterShowPos();
						if (valueCase_ == (ValueOneofCase)6)
						{
							num = 15;
							continue;
						}
						goto IL_03d1;
					case 127:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(conditionCharacterStatus));
						((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterStatus = (Cfg.Logiccondition.ConditionCharacterStatus)(conditionCharacterStatus);
						break;
					case 75:
						num = ((num2 > (uint)ExprUtility.Add((1918948885), (-1918948627))) ? 1 : 41);
						continue;
					case 99:
						num = ((num2 <= (uint)66) ? 10 : 98);
						continue;
					case 47:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(conditionCharacterRelationByShowOrder));
						((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterRelationByShowOrder = (Cfg.Logiccondition.ConditionCharacterRelationByShowOrder)(conditionCharacterRelationByShowOrder);
						break;
					case 14:
						conditionVtuberUnlockRP = new ConditionVtuberUnlockRP();
						if (valueCase_ == (ValueOneofCase)28)
						{
							num = 34;
							continue;
						}
						goto IL_125a;
					case 109:
						((Cfg.Logiccondition.ConditionBattleLastBattleResult)(conditionBattleLastBattleResult)).MergeFrom((Cfg.Logiccondition.ConditionBattleLastBattleResult)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionBattleLastBattleResult));
						goto IL_1989;
					case 118:
						((Cfg.Logiccondition.ConditionCharacterSpecialHealth)(conditionCharacterSpecialHealth)).MergeFrom((Cfg.Logiccondition.ConditionCharacterSpecialHealth)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterSpecialHealth));
						goto IL_115c;
					case 49:
						conditionCharacterScheduleNum = new ConditionCharacterScheduleNum();
						if (valueCase_ == (ValueOneofCase)(10))
						{
							num = 46;
							continue;
						}
						goto IL_02fb;
					case 23:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(conditionFailed));
						((Cfg.Logiccondition.ConditionBase)(this)).ConditionFailed = (Cfg.Logiccondition.ConditionFailed)(conditionFailed);
						break;
					case 90:
						conditionRelationBestCharacter = new ConditionRelationBestCharacter();
						if (valueCase_ == (ValueOneofCase)23)
						{
							num = 36;
							continue;
						}
						goto IL_1103;
					case 112:
						conditionTeamIpidNum = new ConditionTeamIpidNum();
						if (valueCase_ == (ValueOneofCase)(11))
						{
							num = 53;
							continue;
						}
						goto IL_0b7a;
					case 111:
						conditionCultivateDifficulty = new ConditionCultivateDifficulty();
						if (valueCase_ == (ValueOneofCase)(21))
						{
							num = 104;
							continue;
						}
						goto IL_07a8;
					case 120:
						conditionFailed = new ConditionFailed();
						if (valueCase_ == (ValueOneofCase)(24))
						{
							num = 8;
							continue;
						}
						goto IL_130a;
					case 62:
						conditionLogicFirstIpId = new ConditionLogicFirstIpId();
						if (valueCase_ == (ValueOneofCase)(19))
						{
							num = 25;
							continue;
						}
						goto IL_19bd;
					case 67:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(conditionMustInScheduleList));
						((Cfg.Logiccondition.ConditionBase)(this)).ConditionMustInScheduleList = (Cfg.Logiccondition.ConditionMustInScheduleList)(conditionMustInScheduleList);
						break;
					case 9:
						num = ((num2 <= (uint)(50)) ? 22 : 89);
						continue;
					case 78:
						conditionCharacterPressureByShowOrder = new ConditionCharacterPressureByShowOrder();
						if (valueCase_ == (ValueOneofCase)13)
						{
							num = 101;
							continue;
						}
						goto IL_15de;
					case 141:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 107;
							continue;
						}
						return;
					case 17:
						num = ((num2 == (uint)(178)) ? 31 : 45);
						continue;
					case 91:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(conditionCharacterArrange));
						((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterArrange = (Cfg.Logiccondition.ConditionCharacterArrange)(conditionCharacterArrange);
						break;
					case 4:
						((Cfg.Logiccondition.ConditionBattleMvpIpId)(conditionBattleMvpIpId)).MergeFrom((Cfg.Logiccondition.ConditionBattleMvpIpId)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionBattleMvpIpId));
						goto IL_1295;
					case 34:
						((Cfg.Logiccondition.ConditionVtuberUnlockRP)(conditionVtuberUnlockRP)).MergeFrom((Cfg.Logiccondition.ConditionVtuberUnlockRP)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionVtuberUnlockRP));
						goto IL_125a;
					case 1:
						num = ((num2 == (uint)266) ? 135 : 139);
						continue;
					case 56:
						if (num2 != (uint)18)
						{
							goto IL_0ef8;
						}
						num = 156;
						continue;
					case 150:
						((Cfg.Logiccondition.ConditionWeather)(conditionWeather)).MergeFrom((Cfg.Logiccondition.ConditionWeather)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionWeather));
						goto IL_05fb;
					case 154:
						((Cfg.Logiccondition.ConditionRegion)(conditionRegion)).MergeFrom((Cfg.Logiccondition.ConditionRegion)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionRegion));
						goto IL_14ca;
					case 5:
						num = ((num2 != (uint)(218)) ? 18 : 82);
						continue;
					case 95:
						conditionDateCharacter = new ConditionDateCharacter();
						if (valueCase_ == (ValueOneofCase)18)
						{
							num = 113;
							continue;
						}
						goto IL_029c;
					case 11:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(conditionCompleteStoryIDInScript));
						((Cfg.Logiccondition.ConditionBase)(this)).ConditionCompleteStoryIDInScript = (Cfg.Logiccondition.ConditionCompleteStoryIDInScript)(conditionCompleteStoryIDInScript);
						break;
					case 21:
						if (num2 == (uint)ExprUtility.Xor((-481641651), (-481641513)))
						{
							num = 62;
							continue;
						}
						goto IL_0ef8;
					case 140:
						if (num2 != (uint)ExprUtility.Multiply((-1880000955), (1940949930)))
						{
							goto IL_0ef8;
						}
						num = 87;
						continue;
					case 20:
						num = ((num2 <= (uint)ExprUtility.Add((1108619749), (-1108619635))) ? 92 : 28);
						continue;
					case 15:
						((Cfg.Logiccondition.ConditionCharacterShowPos)(conditionCharacterShowPos)).MergeFrom((Cfg.Logiccondition.ConditionCharacterShowPos)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionCharacterShowPos));
						goto IL_03d1;
					case 66:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(conditionNone));
						((Cfg.Logiccondition.ConditionBase)(this)).ConditionNone = (Cfg.Logiccondition.ConditionNone)(conditionNone);
						break;
					case 25:
						((Cfg.Logiccondition.ConditionLogicFirstIpId)(conditionLogicFirstIpId)).MergeFrom((Cfg.Logiccondition.ConditionLogicFirstIpId)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionLogicFirstIpId));
						goto IL_19bd;
					case 137:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 10:
						num = ((num2 > (uint)34) ? 9 : 29);
						continue;
					case 123:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(conditionPlayMovieStoryID));
						((Cfg.Logiccondition.ConditionBase)(this)).ConditionPlayMovieStoryID = (Cfg.Logiccondition.ConditionPlayMovieStoryID)(conditionPlayMovieStoryID);
						break;
					case 50:
						num = ((num2 == (uint)(146)) ? 95 : 21);
						continue;
					case 94:
						conditionCharacterRelationByShowOrder = new ConditionCharacterRelationByShowOrder();
						if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((2145438344), (2145438343)))
						{
							num = 143;
							continue;
						}
						goto IL_11b2;
					case 149:
						num = ((num2 == (uint)ExprUtility.Add((1014709461), (-1014709267))) ? 120 : 7);
						continue;
					case 155:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(conditionLogicFirstIpId));
						((Cfg.Logiccondition.ConditionBase)(this)).ConditionLogicFirstIpId = (Cfg.Logiccondition.ConditionLogicFirstIpId)(conditionLogicFirstIpId);
						break;
					case 37:
						((Cfg.Logiccondition.ConditionBattleResult)(conditionBattleResult)).MergeFrom((Cfg.Logiccondition.ConditionBattleResult)(((Cfg.Logiccondition.ConditionBase)(this)).ConditionBattleResult));
						goto IL_0c9f;
					default:
						{
							num = ((num2 <= (uint)(0x17CF41DD ^ 399458647)) ? 99 : 83);
							continue;
						}
						IL_1995:
						num = 103;
						continue;
						IL_115c:
						num = 119;
						continue;
						IL_0884:
						num = 121;
						continue;
						IL_032b:
						num = 123;
						continue;
						IL_086c:
						num = 40;
						continue;
						IL_152f:
						num = 122;
						continue;
						IL_16b3:
						num = 76;
						continue;
						IL_0c9f:
						num = 148;
						continue;
						IL_19bd:
						num = 155;
						continue;
						IL_125a:
						num = 2;
						continue;
						IL_0806:
						num = 52;
						continue;
						IL_09b3:
						num = 19;
						continue;
						IL_03d1:
						num = 79;
						continue;
						IL_15de:
						num = 88;
						continue;
						IL_12b1:
						num = 127;
						continue;
						IL_05fb:
						num = 71;
						continue;
						IL_0fc8:
						num = 11;
						continue;
						IL_13d4:
						num = 12;
						continue;
						IL_07a8:
						num = 146;
						continue;
						IL_14ca:
						num = 108;
						continue;
						IL_1190:
						num = 110;
						continue;
						IL_1843:
						num = 67;
						continue;
						IL_0b7a:
						num = 77;
						continue;
						IL_0f84:
						num = 115;
						continue;
						IL_1295:
						num = 100;
						continue;
						IL_03fc:
						num = 130;
						continue;
						IL_1103:
						num = 16;
						continue;
						IL_02fb:
						num = 26;
						continue;
						IL_06ff:
						num = 66;
						continue;
						IL_11b2:
						num = 47;
						continue;
						IL_029c:
						num = 74;
						continue;
						IL_1928:
						num = 86;
						continue;
						IL_130a:
						num = 23;
						continue;
						IL_10bc:
						num = 91;
						continue;
						IL_0ef8:
						num = 137;
						continue;
						IL_1989:
						num = 96;
						continue;
					}
					break;
				}
			}
		}
	}
}
