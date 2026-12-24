namespace Vcm.Protocol
{
	public sealed class PlayerCultivateScriptRatingMsg : IMessage<PlayerCultivateScriptRatingMsg>, IMessage, IEquatable<PlayerCultivateScriptRatingMsg>, IDeepCloneable<PlayerCultivateScriptRatingMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<PlayerCultivateScriptRatingMsg> _parser = new MessageParser<PlayerCultivateScriptRatingMsg>(() => new PlayerCultivateScriptRatingMsg());

		private UnknownFieldSet _unknownFields;

		public const int ScriptRatingFieldNumber = 1;

		private int scriptRating_;

		public const int ScriptRatingGradeFieldNumber = 2;

		private int scriptRatingGrade_;

		public const int RatingGradeNameFieldNumber = 3;

		private int ratingGradeName_;

		public const int FansScoreFieldNumber = 11;

		private int fansScore_;

		public const int AttrScoreFieldNumber = 12;

		private int attrScore_;

		public const int CardScoreFieldNumber = 13;

		private int cardScore_;

		public const int BattleWinScoreFieldNumber = 14;

		private int battleWinScore_;

		public const int MvpScoreFieldNumber = 15;

		private int mvpScore_;

		public const int CurrentMaxNumFieldNumber = 21;

		private int currentMaxNum_;

		public const int NextGradeIdFieldNumber = 22;

		private int nextGradeId_;

		public const int NextGradeLimitFieldNumber = 23;

		private int nextGradeLimit_;

		public const int NextMaxNumFieldNumber = 24;

		private int nextMaxNum_;

		public const int NextGradeNameFieldNumber = 25;

		private int nextGradeName_;

		public const int MaxStateGradeFieldNumber = 26;

		private int maxStateGrade_;

		[DebuggerNonUserCode]
		public static MessageParser<PlayerCultivateScriptRatingMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[99];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PlayerCultivateScriptRatingMsg.Descriptor;

		[DebuggerNonUserCode]
		public int ScriptRating
		{
			get
			{
				return scriptRating_;
			}
			set
			{
				scriptRating_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScriptRatingGrade
		{
			get
			{
				return scriptRatingGrade_;
			}
			set
			{
				scriptRatingGrade_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RatingGradeName
		{
			get
			{
				return ratingGradeName_;
			}
			set
			{
				ratingGradeName_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int FansScore
		{
			get
			{
				return fansScore_;
			}
			set
			{
				fansScore_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int AttrScore
		{
			get
			{
				return attrScore_;
			}
			set
			{
				attrScore_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CardScore
		{
			get
			{
				return cardScore_;
			}
			set
			{
				cardScore_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int BattleWinScore
		{
			get
			{
				return battleWinScore_;
			}
			set
			{
				battleWinScore_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MvpScore
		{
			get
			{
				return mvpScore_;
			}
			set
			{
				mvpScore_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CurrentMaxNum
		{
			get
			{
				return currentMaxNum_;
			}
			set
			{
				currentMaxNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int NextGradeId
		{
			get
			{
				return nextGradeId_;
			}
			set
			{
				nextGradeId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int NextGradeLimit
		{
			get
			{
				return nextGradeLimit_;
			}
			set
			{
				nextGradeLimit_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int NextMaxNum
		{
			get
			{
				return nextMaxNum_;
			}
			set
			{
				nextMaxNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int NextGradeName
		{
			get
			{
				return nextGradeName_;
			}
			set
			{
				nextGradeName_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MaxStateGrade
		{
			get
			{
				return maxStateGrade_;
			}
			set
			{
				maxStateGrade_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PlayerCultivateScriptRatingMsg()
		{
		}

		[DebuggerNonUserCode]
		public PlayerCultivateScriptRatingMsg(PlayerCultivateScriptRatingMsg other)
			: this()
		{
			scriptRating_ = other.scriptRating_;
			scriptRatingGrade_ = other.scriptRatingGrade_;
			ratingGradeName_ = other.ratingGradeName_;
			fansScore_ = other.fansScore_;
			attrScore_ = other.attrScore_;
			cardScore_ = other.cardScore_;
			battleWinScore_ = other.battleWinScore_;
			mvpScore_ = other.mvpScore_;
			currentMaxNum_ = other.currentMaxNum_;
			nextGradeId_ = other.nextGradeId_;
			nextGradeLimit_ = other.nextGradeLimit_;
			nextMaxNum_ = other.nextMaxNum_;
			nextGradeName_ = other.nextGradeName_;
			maxStateGrade_ = other.maxStateGrade_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PlayerCultivateScriptRatingMsg Clone()
		{
			return new PlayerCultivateScriptRatingMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PlayerCultivateScriptRatingMsg)(this)).Equals((PlayerCultivateScriptRatingMsg)(other as PlayerCultivateScriptRatingMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(PlayerCultivateScriptRatingMsg other)
		{
			int num = ((other == null) ? 17 : 22);
			while (true)
			{
				switch (num)
				{
				case 21:
					num = ((((PlayerCultivateScriptRatingMsg)(this)).NextGradeLimit == ((PlayerCultivateScriptRatingMsg)(other)).NextGradeLimit) ? 1 : 12);
					break;
				case 26:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 30:
					num = ((((PlayerCultivateScriptRatingMsg)(this)).NextGradeName == ((PlayerCultivateScriptRatingMsg)(other)).NextGradeName) ? 4 : 24);
					break;
				case 5:
					return (byte)(0) != 0;
				case 12:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 16:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 9:
					num = ((((PlayerCultivateScriptRatingMsg)(this)).AttrScore != ((PlayerCultivateScriptRatingMsg)(other)).AttrScore) ? 16 : 18);
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 28:
					num = ((((PlayerCultivateScriptRatingMsg)(this)).MvpScore == ((PlayerCultivateScriptRatingMsg)(other)).MvpScore) ? 31 : 8);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((PlayerCultivateScriptRatingMsg)(this)).NextMaxNum != ((PlayerCultivateScriptRatingMsg)(other)).NextMaxNum) ? 25 : 30);
					break;
				case 29:
					return (byte)(0) != 0;
				case 4:
					num = ((((PlayerCultivateScriptRatingMsg)(this)).MaxStateGrade == ((PlayerCultivateScriptRatingMsg)(other)).MaxStateGrade) ? 23 : 20);
					break;
				case 11:
					return (byte)(0) != 0;
				case 19:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					num = ((((PlayerCultivateScriptRatingMsg)(this)).ScriptRatingGrade == ((PlayerCultivateScriptRatingMsg)(other)).ScriptRatingGrade) ? 2 : 11);
					break;
				case 18:
					num = ((((PlayerCultivateScriptRatingMsg)(this)).CardScore != ((PlayerCultivateScriptRatingMsg)(other)).CardScore) ? 7 : 14);
					break;
				case 0:
					return (byte)(0) != 0;
				case 15:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 14:
					num = ((((PlayerCultivateScriptRatingMsg)(this)).BattleWinScore == ((PlayerCultivateScriptRatingMsg)(other)).BattleWinScore) ? 28 : 26);
					break;
				case 24:
					return (byte)(0) != 0;
				case 2:
					num = ((((PlayerCultivateScriptRatingMsg)(this)).RatingGradeName != ((PlayerCultivateScriptRatingMsg)(other)).RatingGradeName) ? 19 : 27);
					break;
				case 13:
					num = ((((PlayerCultivateScriptRatingMsg)(this)).NextGradeId == ((PlayerCultivateScriptRatingMsg)(other)).NextGradeId) ? 21 : 5);
					break;
				case 27:
					num = ((((PlayerCultivateScriptRatingMsg)(this)).FansScore == ((PlayerCultivateScriptRatingMsg)(other)).FansScore) ? 9 : 29);
					break;
				case 20:
					return (byte)(0) != 0;
				case 25:
					return (byte)(0) != 0;
				case 22:
					num = ((other == this) ? 15 : 6);
					break;
				case 31:
					num = ((((PlayerCultivateScriptRatingMsg)(this)).CurrentMaxNum == ((PlayerCultivateScriptRatingMsg)(other)).CurrentMaxNum) ? 13 : 3);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((((PlayerCultivateScriptRatingMsg)(this)).ScriptRating == ((PlayerCultivateScriptRatingMsg)(other)).ScriptRating) ? 10 : 0);
					break;
				case 23:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 18;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 14:
					num2 = ExprUtility.Xor((num2), (((PlayerCultivateScriptRatingMsg)(this)).AttrScore.GetHashCode()));
					goto IL_0404;
				case 23:
					if (((PlayerCultivateScriptRatingMsg)(this)).FansScore != 0)
					{
						num = 29;
						continue;
					}
					goto IL_0318;
				case 8:
					if (((PlayerCultivateScriptRatingMsg)(this)).MvpScore != 0)
					{
						num = 3;
						continue;
					}
					goto IL_02f2;
				case 9:
					if (((PlayerCultivateScriptRatingMsg)(this)).CurrentMaxNum != 0)
					{
						num = 7;
						continue;
					}
					goto IL_027b;
				case 10:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 22:
					num2 ^= ((PlayerCultivateScriptRatingMsg)(this)).CardScore.GetHashCode();
					goto IL_010d;
				case 15:
					num2 ^= ((PlayerCultivateScriptRatingMsg)(this)).RatingGradeName.GetHashCode();
					goto IL_0265;
				case 26:
					if (((PlayerCultivateScriptRatingMsg)(this)).ScriptRatingGrade != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00e2;
				case 29:
					num2 ^= ((PlayerCultivateScriptRatingMsg)(this)).FansScore.GetHashCode();
					goto IL_0318;
				default:
					num2 = 1;
					if (((PlayerCultivateScriptRatingMsg)(this)).ScriptRating != 0)
					{
						num = 0;
						continue;
					}
					goto IL_018a;
				case 28:
					num2 ^= ((PlayerCultivateScriptRatingMsg)(this)).NextGradeName.GetHashCode();
					goto IL_00ed;
				case 4:
					if (((PlayerCultivateScriptRatingMsg)(this)).NextGradeId != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0195;
				case 7:
					num2 = ExprUtility.Xor((num2), (((PlayerCultivateScriptRatingMsg)(this)).CurrentMaxNum.GetHashCode()));
					goto IL_027b;
				case 0:
					num2 ^= ((PlayerCultivateScriptRatingMsg)(this)).ScriptRating.GetHashCode();
					goto IL_018a;
				case 2:
					num2 = ExprUtility.Xor((num2), (((PlayerCultivateScriptRatingMsg)(this)).ScriptRatingGrade.GetHashCode()));
					goto IL_00e2;
				case 16:
					if (_unknownFields != null)
					{
						num = 10;
						continue;
					}
					break;
				case 5:
					if (((PlayerCultivateScriptRatingMsg)(this)).BattleWinScore != 0)
					{
						num = 21;
						continue;
					}
					goto IL_0399;
				case 6:
					num2 ^= ((PlayerCultivateScriptRatingMsg)(this)).NextGradeId.GetHashCode();
					goto IL_0195;
				case 25:
					num2 = ExprUtility.Xor((num2), (((PlayerCultivateScriptRatingMsg)(this)).NextGradeLimit.GetHashCode()));
					goto IL_00c2;
				case 17:
					if (((PlayerCultivateScriptRatingMsg)(this)).NextMaxNum != 0)
					{
						num = 12;
						continue;
					}
					goto IL_038e;
				case 24:
					if (((PlayerCultivateScriptRatingMsg)(this)).CardScore != 0)
					{
						num = 22;
						continue;
					}
					goto IL_010d;
				case 13:
					if (((PlayerCultivateScriptRatingMsg)(this)).RatingGradeName != 0)
					{
						num = 15;
						continue;
					}
					goto IL_0265;
				case 3:
					num2 ^= ((PlayerCultivateScriptRatingMsg)(this)).MvpScore.GetHashCode();
					goto IL_02f2;
				case 1:
					if (((PlayerCultivateScriptRatingMsg)(this)).NextGradeName != 0)
					{
						num = 28;
						continue;
					}
					goto IL_00ed;
				case 20:
					if (((PlayerCultivateScriptRatingMsg)(this)).MaxStateGrade != 0)
					{
						num = 11;
						continue;
					}
					goto IL_040f;
				case 12:
					num2 = ExprUtility.Xor((num2), (((PlayerCultivateScriptRatingMsg)(this)).NextMaxNum.GetHashCode()));
					goto IL_038e;
				case 27:
					if (((PlayerCultivateScriptRatingMsg)(this)).NextGradeLimit != 0)
					{
						num = 25;
						continue;
					}
					goto IL_00c2;
				case 11:
					num2 = ExprUtility.Xor((num2), (((PlayerCultivateScriptRatingMsg)(this)).MaxStateGrade.GetHashCode()));
					goto IL_040f;
				case 21:
					num2 = ExprUtility.Xor((num2), (((PlayerCultivateScriptRatingMsg)(this)).BattleWinScore.GetHashCode()));
					goto IL_0399;
				case 19:
					{
						if (((PlayerCultivateScriptRatingMsg)(this)).AttrScore != 0)
						{
							num = 14;
							continue;
						}
						goto IL_0404;
					}
					IL_0265:
					num = 23;
					continue;
					IL_010d:
					num = 5;
					continue;
					IL_040f:
					num = 16;
					continue;
					IL_0318:
					num = 19;
					continue;
					IL_027b:
					num = 4;
					continue;
					IL_038e:
					num = 1;
					continue;
					IL_00c2:
					num = 17;
					continue;
					IL_0399:
					num = 8;
					continue;
					IL_02f2:
					num = 9;
					continue;
					IL_0195:
					num = 27;
					continue;
					IL_00ed:
					num = 20;
					continue;
					IL_018a:
					num = 26;
					continue;
					IL_0404:
					num = 24;
					continue;
					IL_00e2:
					num = 13;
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
						goto __obf_state_199_default;
			__obf_state_199_19:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(208))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerCultivateScriptRatingMsg)(this)).MaxStateGrade));
				goto IL_01bf;
			__obf_state_199_17:
				if (((PlayerCultivateScriptRatingMsg)(this)).NextGradeName != 0)
				{
					goto __obf_state_199_1;
				}
				goto IL_03ca;
			__obf_state_199_15:
				if (_unknownFields != null)
				{
					goto __obf_state_199_21;
				}
				return;
			__obf_state_199_18:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((-1283068237), (-1515113008)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerCultivateScriptRatingMsg)(this)).BattleWinScore));
				goto IL_0495;
			__obf_state_199_13:
				if (((PlayerCultivateScriptRatingMsg)(this)).RatingGradeName != 0)
				{
					goto __obf_state_199_28;
				}
				goto IL_016a;
			__obf_state_199_25:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)176)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerCultivateScriptRatingMsg)(this)).NextGradeId));
				goto IL_03b4;
			__obf_state_199_5:
				if (((PlayerCultivateScriptRatingMsg)(this)).NextGradeId != 0)
				{
					goto __obf_state_199_25;
				}
				goto IL_03b4;
			__obf_state_199_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(168))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerCultivateScriptRatingMsg)(this)).CurrentMaxNum));
				goto IL_0281;
			__obf_state_199_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)184)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerCultivateScriptRatingMsg)(this)).NextGradeLimit));
				goto IL_05f4;
			__obf_state_199_22:
				if (((PlayerCultivateScriptRatingMsg)(this)).NextMaxNum != 0)
				{
					goto __obf_state_199_10;
				}
				goto IL_0321;
			__obf_state_199_7:
				if (((PlayerCultivateScriptRatingMsg)(this)).ScriptRatingGrade != 0)
				{
					goto __obf_state_199_29;
				}
				goto IL_03bf;
			__obf_state_199_16:
				if (((PlayerCultivateScriptRatingMsg)(this)).CardScore != 0)
				{
					goto __obf_state_199_24;
				}
				goto IL_03d5;
			__obf_state_199_8:
				if (((PlayerCultivateScriptRatingMsg)(this)).BattleWinScore != 0)
				{
					goto __obf_state_199_18;
				}
				goto IL_0495;
			__obf_state_199_29:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerCultivateScriptRatingMsg)(this)).ScriptRatingGrade));
				goto IL_03bf;
			__obf_state_199_0:
				if (((PlayerCultivateScriptRatingMsg)(this)).MaxStateGrade != 0)
				{
					goto __obf_state_199_19;
				}
				goto IL_01bf;
			__obf_state_199_27:
				if (((PlayerCultivateScriptRatingMsg)(this)).AttrScore != 0)
				{
					goto __obf_state_199_20;
				}
				goto IL_0586;
			__obf_state_199_11:
				if (((PlayerCultivateScriptRatingMsg)(this)).CurrentMaxNum != 0)
				{
					goto __obf_state_199_6;
				}
				goto IL_0281;
			__obf_state_199_28:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerCultivateScriptRatingMsg)(this)).RatingGradeName));
				goto IL_016a;
			__obf_state_199_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(200))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerCultivateScriptRatingMsg)(this)).NextGradeName));
				goto IL_03ca;
			__obf_state_199_23:
				if (((PlayerCultivateScriptRatingMsg)(this)).MvpScore != 0)
				{
					goto __obf_state_199_14;
				}
				goto IL_02e1;
			__obf_state_199_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-1630708005), (1630708093)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerCultivateScriptRatingMsg)(this)).FansScore));
				goto IL_055b;
			__obf_state_199_20:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((537900291), (537900387)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerCultivateScriptRatingMsg)(this)).AttrScore));
				goto IL_0586;
			__obf_state_199_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)192)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerCultivateScriptRatingMsg)(this)).NextMaxNum));
				goto IL_0321;
			__obf_state_199_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-171522565), (171522685)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerCultivateScriptRatingMsg)(this)).MvpScore));
				goto IL_02e1;
			__obf_state_199_26:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerCultivateScriptRatingMsg)(this)).ScriptRating));
				goto IL_040b;
			__obf_state_199_3:
				if (((PlayerCultivateScriptRatingMsg)(this)).NextGradeLimit != 0)
				{
					goto __obf_state_199_2;
				}
				goto IL_05f4;
			__obf_state_199_default:
				if (((PlayerCultivateScriptRatingMsg)(this)).ScriptRating != 0)
				{
					goto __obf_state_199_26;
				}
				goto IL_040b;
			__obf_state_199_9:
				if (((PlayerCultivateScriptRatingMsg)(this)).FansScore != 0)
				{
					goto __obf_state_199_12;
				}
				goto IL_055b;
			__obf_state_199_21:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_199_24:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)104)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerCultivateScriptRatingMsg)(this)).CardScore));
					goto IL_03d5;
				}
			IL_01bf:
				goto __obf_state_199_15;
			IL_03b4:
				goto __obf_state_199_3;
			IL_040b:
				goto __obf_state_199_7;
			IL_055b:
				goto __obf_state_199_27;
			IL_02e1:
				goto __obf_state_199_11;
			IL_03ca:
				goto __obf_state_199_0;
			IL_016a:
				goto __obf_state_199_9;
			IL_0586:
				goto __obf_state_199_16;
			IL_0495:
				goto __obf_state_199_23;
			IL_03d5:
				goto __obf_state_199_8;
			IL_03bf:
				goto __obf_state_199_13;
			IL_0321:
				goto __obf_state_199_17;
			IL_05f4:
				goto __obf_state_199_22;
			IL_0281:
				goto __obf_state_199_5;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (((PlayerCultivateScriptRatingMsg)(this)).CurrentMaxNum != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0177;
				case 29:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((PlayerCultivateScriptRatingMsg)(this)).CardScore))));
					goto IL_0325;
				case 15:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((PlayerCultivateScriptRatingMsg)(this)).AttrScore));
					goto IL_02bc;
				case 13:
					if (((PlayerCultivateScriptRatingMsg)(this)).BattleWinScore != 0)
					{
						num = 6;
						continue;
					}
					goto IL_024d;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((PlayerCultivateScriptRatingMsg)(this)).ScriptRating != 0)
					{
						num = 18;
						continue;
					}
					goto IL_03a8;
				case 1:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((PlayerCultivateScriptRatingMsg)(this)).CurrentMaxNum));
					goto IL_0177;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((PlayerCultivateScriptRatingMsg)(this)).BattleWinScore));
					goto IL_024d;
				case 3:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((PlayerCultivateScriptRatingMsg)(this)).NextGradeId))));
					goto IL_037c;
				case 27:
					if (((PlayerCultivateScriptRatingMsg)(this)).AttrScore != 0)
					{
						num = 15;
						continue;
					}
					goto IL_02bc;
				case 7:
					if (((PlayerCultivateScriptRatingMsg)(this)).NextGradeLimit != 0)
					{
						num = 16;
						continue;
					}
					goto IL_03b3;
				case 20:
					if (((PlayerCultivateScriptRatingMsg)(this)).FansScore != 0)
					{
						num = 0;
						continue;
					}
					goto IL_02dc;
				case 16:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((PlayerCultivateScriptRatingMsg)(this)).NextGradeLimit))));
					goto IL_03b3;
				case 11:
					if (((PlayerCultivateScriptRatingMsg)(this)).NextMaxNum != 0)
					{
						num = 10;
						continue;
					}
					goto IL_01b6;
				case 14:
					if (_unknownFields != null)
					{
						num = 28;
						continue;
					}
					break;
				case 9:
					if (((PlayerCultivateScriptRatingMsg)(this)).ScriptRatingGrade != 0)
					{
						num = 17;
						continue;
					}
					goto IL_03c9;
				case 25:
					if (((PlayerCultivateScriptRatingMsg)(this)).MaxStateGrade != 0)
					{
						num = 19;
						continue;
					}
					goto IL_0514;
				case 18:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((PlayerCultivateScriptRatingMsg)(this)).ScriptRating));
					goto IL_03a8;
				case 26:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((PlayerCultivateScriptRatingMsg)(this)).MvpScore))));
					goto IL_0330;
				case 23:
					if (((PlayerCultivateScriptRatingMsg)(this)).NextGradeId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_037c;
				case 24:
					if (((PlayerCultivateScriptRatingMsg)(this)).RatingGradeName != 0)
					{
						num = 8;
						continue;
					}
					goto IL_03d4;
				case 8:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((PlayerCultivateScriptRatingMsg)(this)).RatingGradeName))))));
					goto IL_03d4;
				case 12:
					if (((PlayerCultivateScriptRatingMsg)(this)).MvpScore != 0)
					{
						num = 26;
						continue;
					}
					goto IL_0330;
				case 22:
					if (((PlayerCultivateScriptRatingMsg)(this)).CardScore != 0)
					{
						num = 29;
						continue;
					}
					goto IL_0325;
				case 2:
					if (((PlayerCultivateScriptRatingMsg)(this)).NextGradeName != 0)
					{
						num = 21;
						continue;
					}
					goto IL_0222;
				case 10:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((PlayerCultivateScriptRatingMsg)(this)).NextMaxNum));
					goto IL_01b6;
				case 28:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 19:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((PlayerCultivateScriptRatingMsg)(this)).MaxStateGrade))));
					goto IL_0514;
				case 17:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((PlayerCultivateScriptRatingMsg)(this)).ScriptRatingGrade))));
					goto IL_03c9;
				case 21:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((PlayerCultivateScriptRatingMsg)(this)).NextGradeName))))));
					goto IL_0222;
				case 0:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((PlayerCultivateScriptRatingMsg)(this)).FansScore));
						goto IL_02dc;
					}
					IL_0222:
					num = 25;
					continue;
					IL_03d4:
					num = 20;
					continue;
					IL_03a8:
					num = 9;
					continue;
					IL_0330:
					num = 4;
					continue;
					IL_0514:
					num = 14;
					continue;
					IL_0177:
					num = 23;
					continue;
					IL_03c9:
					num = 24;
					continue;
					IL_024d:
					num = 12;
					continue;
					IL_01b6:
					num = 2;
					continue;
					IL_02bc:
					num = 22;
					continue;
					IL_02dc:
					num = 27;
					continue;
					IL_03b3:
					num = 11;
					continue;
					IL_0325:
					num = 13;
					continue;
					IL_037c:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PlayerCultivateScriptRatingMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_200_default;
			__obf_state_200_17:
				((PlayerCultivateScriptRatingMsg)(this)).AttrScore = (((PlayerCultivateScriptRatingMsg)(other)).AttrScore);
				goto IL_0231;
			__obf_state_200_23:
				if (((PlayerCultivateScriptRatingMsg)(other)).NextGradeLimit != 0)
				{
					goto __obf_state_200_20;
				}
				goto IL_011c;
			__obf_state_200_27:
				if (((PlayerCultivateScriptRatingMsg)(other)).RatingGradeName != 0)
				{
					goto __obf_state_200_26;
				}
				goto IL_025c;
			__obf_state_200_3:
				((PlayerCultivateScriptRatingMsg)(this)).ScriptRating = (((PlayerCultivateScriptRatingMsg)(other)).ScriptRating);
				goto IL_03e4;
			__obf_state_200_6:
				((PlayerCultivateScriptRatingMsg)(this)).BattleWinScore = (((PlayerCultivateScriptRatingMsg)(other)).BattleWinScore);
				goto IL_0132;
			__obf_state_200_19:
				if (((PlayerCultivateScriptRatingMsg)(other)).MvpScore != 0)
				{
					goto __obf_state_200_1;
				}
				goto IL_0127;
			__obf_state_200_5:
				if (((PlayerCultivateScriptRatingMsg)(other)).NextGradeName != 0)
				{
					goto __obf_state_200_21;
				}
				goto IL_02fc;
			__obf_state_200_11:
				((PlayerCultivateScriptRatingMsg)(this)).ScriptRatingGrade = (((PlayerCultivateScriptRatingMsg)(other)).ScriptRatingGrade);
				goto IL_03a3;
			__obf_state_200_22:
				((PlayerCultivateScriptRatingMsg)(this)).CurrentMaxNum = (((PlayerCultivateScriptRatingMsg)(other)).CurrentMaxNum);
				goto IL_03ef;
			__obf_state_200_4:
				if (((PlayerCultivateScriptRatingMsg)(other)).NextGradeId != 0)
				{
					goto __obf_state_200_0;
				}
				goto IL_0354;
			__obf_state_200_14:
				if (((PlayerCultivateScriptRatingMsg)(other)).FansScore != 0)
				{
					goto __obf_state_200_25;
				}
				goto IL_0267;
			__obf_state_200_16:
				if (((PlayerCultivateScriptRatingMsg)(other)).AttrScore != 0)
				{
					goto __obf_state_200_17;
				}
				goto IL_0231;
			__obf_state_200_1:
				((PlayerCultivateScriptRatingMsg)(this)).MvpScore = (((PlayerCultivateScriptRatingMsg)(other)).MvpScore);
				goto IL_0127;
			__obf_state_200_15:
				if (((PlayerCultivateScriptRatingMsg)(other)).BattleWinScore != 0)
				{
					goto __obf_state_200_6;
				}
				goto IL_0132;
			__obf_state_200_12:
				((PlayerCultivateScriptRatingMsg)(this)).MaxStateGrade = (((PlayerCultivateScriptRatingMsg)(other)).MaxStateGrade);
				goto IL_01a9;
			__obf_state_200_25:
				((PlayerCultivateScriptRatingMsg)(this)).FansScore = (((PlayerCultivateScriptRatingMsg)(other)).FansScore);
				goto IL_0267;
			__obf_state_200_0:
				((PlayerCultivateScriptRatingMsg)(this)).NextGradeId = (((PlayerCultivateScriptRatingMsg)(other)).NextGradeId);
				goto IL_0354;
			__obf_state_200_26:
				((PlayerCultivateScriptRatingMsg)(this)).RatingGradeName = (((PlayerCultivateScriptRatingMsg)(other)).RatingGradeName);
				goto IL_025c;
			__obf_state_200_28:
				if (((PlayerCultivateScriptRatingMsg)(other)).CurrentMaxNum != 0)
				{
					goto __obf_state_200_22;
				}
				goto IL_03ef;
			__obf_state_200_20:
				((PlayerCultivateScriptRatingMsg)(this)).NextGradeLimit = (((PlayerCultivateScriptRatingMsg)(other)).NextGradeLimit);
				goto IL_011c;
			__obf_state_200_default:
				if (((PlayerCultivateScriptRatingMsg)(other)).ScriptRating != 0)
				{
					goto __obf_state_200_3;
				}
				goto IL_03e4;
			__obf_state_200_2:
				if (((PlayerCultivateScriptRatingMsg)(other)).CardScore != 0)
				{
					goto __obf_state_200_18;
				}
				goto IL_013d;
			__obf_state_200_21:
				((PlayerCultivateScriptRatingMsg)(this)).NextGradeName = (((PlayerCultivateScriptRatingMsg)(other)).NextGradeName);
				goto IL_02fc;
			__obf_state_200_18:
				((PlayerCultivateScriptRatingMsg)(this)).CardScore = (((PlayerCultivateScriptRatingMsg)(other)).CardScore);
				goto IL_013d;
			__obf_state_200_24:
				((PlayerCultivateScriptRatingMsg)(this)).NextMaxNum = (((PlayerCultivateScriptRatingMsg)(other)).NextMaxNum);
				goto IL_0272;
			__obf_state_200_7:
				if (((PlayerCultivateScriptRatingMsg)(other)).NextMaxNum != 0)
				{
					goto __obf_state_200_24;
				}
				goto IL_0272;
			__obf_state_200_9:
				if (((PlayerCultivateScriptRatingMsg)(other)).MaxStateGrade != 0)
				{
					goto __obf_state_200_12;
				}
				goto IL_01a9;
			__obf_state_200_13:
				if (((PlayerCultivateScriptRatingMsg)(other)).ScriptRatingGrade != 0)
				{
					goto __obf_state_200_11;
				}
				goto IL_03a3;
			__obf_state_200_10:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_011c:
				goto __obf_state_200_7;
			IL_0127:
				goto __obf_state_200_28;
			IL_0272:
				goto __obf_state_200_5;
			IL_0132:
				goto __obf_state_200_19;
			IL_013d:
				goto __obf_state_200_15;
			IL_03e4:
				goto __obf_state_200_13;
			IL_01a9:
				goto __obf_state_200_10;
			IL_025c:
				goto __obf_state_200_14;
			IL_0267:
				goto __obf_state_200_16;
			IL_0354:
				goto __obf_state_200_23;
			IL_03ef:
				goto __obf_state_200_4;
			IL_03a3:
				goto __obf_state_200_27;
			IL_0231:
				goto __obf_state_200_2;
			IL_02fc:
				goto __obf_state_200_9;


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
				int num = 33;
				while (true)
				{
					switch (num)
					{
					case 16:
						num = ((num2 != (uint)(120)) ? 28 : 30);
						continue;
					case 0:
						((PlayerCultivateScriptRatingMsg)(this)).FansScore = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						((PlayerCultivateScriptRatingMsg)(this)).ScriptRatingGrade = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 20:
						num = ((num2 != (uint)16) ? 7 : 13);
						continue;
					case 23:
						num = ((num2 != (uint)104) ? 2 : 9);
						continue;
					case 5:
						((PlayerCultivateScriptRatingMsg)(this)).CurrentMaxNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						if (num2 != (uint)(24))
						{
							goto IL_018a;
						}
						num = 26;
						continue;
					default:
						num = ((num2 <= (uint)(112)) ? 25 : 18);
						continue;
					case 8:
						((PlayerCultivateScriptRatingMsg)(this)).NextGradeId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 31:
						num = ((num2 > (uint)ExprUtility.Xor((537900291), (537900387))) ? 23 : 11);
						continue;
					case 1:
						((PlayerCultivateScriptRatingMsg)(this)).NextMaxNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						((PlayerCultivateScriptRatingMsg)(this)).AttrScore = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 26:
						((PlayerCultivateScriptRatingMsg)(this)).RatingGradeName = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						((PlayerCultivateScriptRatingMsg)(this)).MaxStateGrade = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 34:
						if (num2 != (uint)(537900291 ^ 0x200FB563))
						{
							goto IL_018a;
						}
						num = 6;
						continue;
					case 21:
						((PlayerCultivateScriptRatingMsg)(this)).ScriptRating = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 15:
						if (num2 != (uint)ExprUtility.Xor((-110743789), (-110743613)))
						{
							goto IL_018a;
						}
						num = 12;
						continue;
					case 3:
						((PlayerCultivateScriptRatingMsg)(this)).NextGradeName = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 19:
						((PlayerCultivateScriptRatingMsg)(this)).NextGradeLimit = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 22:
						if (num2 == (uint)192)
						{
							num = 1;
							continue;
						}
						goto IL_018a;
					case 9:
						((PlayerCultivateScriptRatingMsg)(this)).CardScore = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 24:
						if (num2 == (uint)176)
						{
							num = 8;
							continue;
						}
						goto IL_018a;
					case 28:
						num = ((num2 == (uint)(168)) ? 5 : 24);
						continue;
					case 25:
						num = ((num2 <= (uint)(24)) ? 10 : 31);
						continue;
					case 33:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 32;
							continue;
						}
						return;
					case 10:
						num = ((num2 != (uint)8) ? 20 : 21);
						continue;
					case 18:
						num = ((num2 > (uint)176) ? 27 : 16);
						continue;
					case 27:
						num = ((num2 <= (uint)192) ? 29 : 14);
						continue;
					case 30:
						((PlayerCultivateScriptRatingMsg)(this)).MvpScore = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 17:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						if (num2 != (uint)ExprUtility.Multiply((-1283068237), (-1515113008)))
						{
							goto IL_018a;
						}
						num = 4;
						continue;
					case 4:
						((PlayerCultivateScriptRatingMsg)(this)).BattleWinScore = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 14:
						num = ((num2 == (uint)(200)) ? 3 : 15);
						continue;
					case 11:
						num = ((num2 != (uint)(88)) ? 34 : 0);
						continue;
					case 29:
						{
							num = ((num2 != (uint)184) ? 22 : 19);
							continue;
						}
						IL_018a:
						num = 17;
						continue;
					}
					break;
				}
			}
		}
	}
}
