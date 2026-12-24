namespace Vcm.Protocol
{
	public sealed class PlayerCultivateSimpleCycleInfoMsg : IMessage<PlayerCultivateSimpleCycleInfoMsg>, IMessage, IEquatable<PlayerCultivateSimpleCycleInfoMsg>, IDeepCloneable<PlayerCultivateSimpleCycleInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<PlayerCultivateSimpleCycleInfoMsg> _parser = new MessageParser<PlayerCultivateSimpleCycleInfoMsg>(() => new PlayerCultivateSimpleCycleInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIdFieldNumber = 1;

		private int scriptId_;

		public const int ScriptStateFieldNumber = 2;

		private int scriptState_;

		public const int CharacterListFieldNumber = 3;

		private static readonly FieldCodec<PlayerCultivateSimpleCharacterInfoMsg> _repeated_characterList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((2138361805), (-2138361779))), (MessageParser<PlayerCultivateSimpleCharacterInfoMsg>)(PlayerCultivateSimpleCharacterInfoMsg.Parser));

		private readonly RepeatedField<PlayerCultivateSimpleCharacterInfoMsg> characterList_;

		public const int CurrentDayOrderFieldNumber = 4;

		private int currentDayOrder_;

		public const int MaxDayOrderFieldNumber = 5;

		private int maxDayOrder_;

		public const int RatingInfoFieldNumber = 6;

		private PlayerCultivateScriptRatingMsg ratingInfo_;

		public const int ScriptTypeFieldNumber = 7;

		private int scriptType_;

		public const int DifficultyFieldNumber = 8;

		private int difficulty_;

		public const int ScheduleIdFieldNumber = 9;

		private int scheduleId_;

		public const int ScheduleTypeFieldNumber = 10;

		private int scheduleType_;

		public const int ScheduleStageFieldNumber = 11;

		private int scheduleStage_;

		public const int CurScriptStartCountFieldNumber = 12;

		private int curScriptStartCount_;

		public const int SkipConsumePhysicalFieldNumber = 13;

		private int skipConsumePhysical_;

		[DebuggerNonUserCode]
		public static MessageParser<PlayerCultivateSimpleCycleInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1623632489), (-1807565381))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PlayerCultivateSimpleCycleInfoMsg.Descriptor;

		[DebuggerNonUserCode]
		public int ScriptId
		{
			get
			{
				return scriptId_;
			}
			set
			{
				scriptId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScriptState
		{
			get
			{
				return scriptState_;
			}
			set
			{
				scriptState_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<PlayerCultivateSimpleCharacterInfoMsg> CharacterList => characterList_;

		[DebuggerNonUserCode]
		public int CurrentDayOrder
		{
			get
			{
				return currentDayOrder_;
			}
			set
			{
				currentDayOrder_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MaxDayOrder
		{
			get
			{
				return maxDayOrder_;
			}
			set
			{
				maxDayOrder_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PlayerCultivateScriptRatingMsg RatingInfo
		{
			get
			{
				return ratingInfo_;
			}
			set
			{
				ratingInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScriptType
		{
			get
			{
				return scriptType_;
			}
			set
			{
				scriptType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Difficulty
		{
			get
			{
				return difficulty_;
			}
			set
			{
				difficulty_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScheduleId
		{
			get
			{
				return scheduleId_;
			}
			set
			{
				scheduleId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScheduleType
		{
			get
			{
				return scheduleType_;
			}
			set
			{
				scheduleType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScheduleStage
		{
			get
			{
				return scheduleStage_;
			}
			set
			{
				scheduleStage_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CurScriptStartCount
		{
			get
			{
				return curScriptStartCount_;
			}
			set
			{
				curScriptStartCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SkipConsumePhysical
		{
			get
			{
				return skipConsumePhysical_;
			}
			set
			{
				skipConsumePhysical_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PlayerCultivateSimpleCycleInfoMsg()
		{
			characterList_ = new RepeatedField<PlayerCultivateSimpleCharacterInfoMsg>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public PlayerCultivateSimpleCycleInfoMsg(PlayerCultivateSimpleCycleInfoMsg other)
		{
			int num = 1;
			PlayerCultivateSimpleCycleInfoMsg playerCultivateSimpleCycleInfoMsg3 = default;
			PlayerCultivateSimpleCycleInfoMsg playerCultivateSimpleCycleInfoMsg = default;
			object obj = default;
			while (true)
			{
				PlayerCultivateSimpleCycleInfoMsg playerCultivateSimpleCycleInfoMsg2;
				object obj2;
				switch (num)
				{
				case 3:
					playerCultivateSimpleCycleInfoMsg2 = playerCultivateSimpleCycleInfoMsg3;
					obj2 = null;
					goto IL_00af;
				case 2:
					playerCultivateSimpleCycleInfoMsg2 = playerCultivateSimpleCycleInfoMsg3;
					obj2 = ((PlayerCultivateScriptRatingMsg)(other.ratingInfo_)).Clone();
					goto IL_00af;
				case 0:
					{
						playerCultivateSimpleCycleInfoMsg.ratingInfo_ = (PlayerCultivateScriptRatingMsg)obj;
						scriptType_ = other.scriptType_;
						difficulty_ = other.difficulty_;
						scheduleId_ = other.scheduleId_;
						scheduleType_ = other.scheduleType_;
						scheduleStage_ = other.scheduleStage_;
						curScriptStartCount_ = other.curScriptStartCount_;
						skipConsumePhysical_ = other.skipConsumePhysical_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00af:
					obj = obj2;
					playerCultivateSimpleCycleInfoMsg = playerCultivateSimpleCycleInfoMsg2;
					num = 0;
					continue;
				}
				this..ctor();
				scriptId_ = other.scriptId_;
				scriptState_ = other.scriptState_;
				characterList_ = ((RepeatedField<PlayerCultivateSimpleCharacterInfoMsg>)(other.characterList_)).Clone();
				currentDayOrder_ = other.currentDayOrder_;
				maxDayOrder_ = other.maxDayOrder_;
				if (other.ratingInfo_ == null)
				{
					playerCultivateSimpleCycleInfoMsg3 = this;
					num = 3;
				}
				else
				{
					playerCultivateSimpleCycleInfoMsg3 = this;
					num = 2;
				}
			}
		}

		[DebuggerNonUserCode]
		public PlayerCultivateSimpleCycleInfoMsg Clone()
		{
			return new PlayerCultivateSimpleCycleInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PlayerCultivateSimpleCycleInfoMsg)(this)).Equals((PlayerCultivateSimpleCycleInfoMsg)(other as PlayerCultivateSimpleCycleInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(PlayerCultivateSimpleCycleInfoMsg other)
		{
			int num = ((other != null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 10:
					num = ((((PlayerCultivateSimpleCycleInfoMsg)(this)).ScheduleStage == ((PlayerCultivateSimpleCycleInfoMsg)(other)).ScheduleStage) ? 6 : 9);
					break;
				case 15:
					num = ((((PlayerCultivateSimpleCycleInfoMsg)(this)).ScriptId != ((PlayerCultivateSimpleCycleInfoMsg)(other)).ScriptId) ? 20 : 25);
					break;
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					num = ((((PlayerCultivateSimpleCycleInfoMsg)(this)).Difficulty != ((PlayerCultivateSimpleCycleInfoMsg)(other)).Difficulty) ? 14 : 5);
					break;
				case 7:
					num = ((((PlayerCultivateSimpleCycleInfoMsg)(this)).MaxDayOrder == ((PlayerCultivateSimpleCycleInfoMsg)(other)).MaxDayOrder) ? 12 : 18);
					break;
				case 4:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 25:
					num = ((((PlayerCultivateSimpleCycleInfoMsg)(this)).ScriptState == ((PlayerCultivateSimpleCycleInfoMsg)(other)).ScriptState) ? 17 : 24);
					break;
				case 12:
					num = ((!object.Equals(((PlayerCultivateSimpleCycleInfoMsg)(this)).RatingInfo, ((PlayerCultivateSimpleCycleInfoMsg)(other)).RatingInfo)) ? 11 : 29);
					break;
				case 5:
					num = ((((PlayerCultivateSimpleCycleInfoMsg)(this)).ScheduleId != ((PlayerCultivateSimpleCycleInfoMsg)(other)).ScheduleId) ? 16 : 0);
					break;
				case 13:
					return (byte)(0) != 0;
				case 2:
					num = ((other == this) ? 27 : 15);
					break;
				case 19:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(0) != 0;
				case 17:
					num = ((!((RepeatedField<PlayerCultivateSimpleCharacterInfoMsg>)(characterList_)).Equals((RepeatedField<PlayerCultivateSimpleCharacterInfoMsg>)(other.characterList_))) ? 23 : 21);
					break;
				case 23:
					return (byte)(0) != 0;
				case 27:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 29:
					num = ((((PlayerCultivateSimpleCycleInfoMsg)(this)).ScriptType != ((PlayerCultivateSimpleCycleInfoMsg)(other)).ScriptType) ? 13 : 8);
					break;
				case 14:
					return (byte)(0) != 0;
				case 18:
					return (byte)(0) != 0;
				case 16:
					return (byte)(0) != 0;
				case 0:
					num = ((((PlayerCultivateSimpleCycleInfoMsg)(this)).ScheduleType != ((PlayerCultivateSimpleCycleInfoMsg)(other)).ScheduleType) ? 4 : 10);
					break;
				case 6:
					num = ((((PlayerCultivateSimpleCycleInfoMsg)(this)).CurScriptStartCount != ((PlayerCultivateSimpleCycleInfoMsg)(other)).CurScriptStartCount) ? 3 : 26);
					break;
				case 28:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 24:
					return (byte)(0) != 0;
				case 26:
					num = ((((PlayerCultivateSimpleCycleInfoMsg)(this)).SkipConsumePhysical != ((PlayerCultivateSimpleCycleInfoMsg)(other)).SkipConsumePhysical) ? 19 : 22);
					break;
				case 20:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 21:
					num = ((((PlayerCultivateSimpleCycleInfoMsg)(this)).CurrentDayOrder != ((PlayerCultivateSimpleCycleInfoMsg)(other)).CurrentDayOrder) ? 28 : 7);
					break;
				case 22:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 23;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 22:
					num2 = ExprUtility.Xor((num2), (((PlayerCultivateSimpleCycleInfoMsg)(this)).ScriptState.GetHashCode()));
					goto IL_0237;
				case 0:
					num2 ^= ((PlayerCultivateSimpleCycleInfoMsg)(this)).CurrentDayOrder.GetHashCode();
					goto IL_01e1;
				case 19:
					num2 ^= ((PlayerCultivateSimpleCycleInfoMsg)(this)).Difficulty.GetHashCode();
					goto IL_01ec;
				case 4:
					num2 ^= ((PlayerCultivateSimpleCycleInfoMsg)(this)).ScheduleId.GetHashCode();
					goto IL_02a3;
				case 21:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 11:
					if (((PlayerCultivateSimpleCycleInfoMsg)(this)).ScheduleStage != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0383;
				case 6:
					num2 ^= ((PlayerCultivateSimpleCycleInfoMsg)(this)).SkipConsumePhysical.GetHashCode();
					goto IL_0121;
				case 24:
					if (_unknownFields != null)
					{
						num = 21;
						continue;
					}
					break;
				case 5:
					num2 = ExprUtility.Xor((num2), (((PlayerCultivateSimpleCycleInfoMsg)(this)).ScheduleType.GetHashCode()));
					goto IL_03ee;
				case 7:
					if (((PlayerCultivateSimpleCycleInfoMsg)(this)).ScheduleType != 0)
					{
						num = 5;
						continue;
					}
					goto IL_03ee;
				case 12:
					if (((PlayerCultivateSimpleCycleInfoMsg)(this)).ScriptType != 0)
					{
						num = 20;
						continue;
					}
					goto IL_038e;
				case 8:
					if (((PlayerCultivateSimpleCycleInfoMsg)(this)).ScriptState != 0)
					{
						num = 22;
						continue;
					}
					goto IL_0237;
				case 10:
					num2 ^= ((PlayerCultivateSimpleCycleInfoMsg)(this)).ScriptId.GetHashCode();
					goto IL_0298;
				case 13:
					if (((PlayerCultivateSimpleCycleInfoMsg)(this)).CurScriptStartCount != 0)
					{
						num = 25;
						continue;
					}
					goto IL_01f7;
				case 25:
					num2 ^= ((PlayerCultivateSimpleCycleInfoMsg)(this)).CurScriptStartCount.GetHashCode();
					goto IL_01f7;
				case 20:
					num2 = ExprUtility.Xor((num2), (((PlayerCultivateSimpleCycleInfoMsg)(this)).ScriptType.GetHashCode()));
					goto IL_038e;
				case 1:
					if (((PlayerCultivateSimpleCycleInfoMsg)(this)).MaxDayOrder != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00b8;
				case 16:
					num2 ^= characterList_.GetHashCode();
					if (((PlayerCultivateSimpleCycleInfoMsg)(this)).CurrentDayOrder != 0)
					{
						num = 0;
						continue;
					}
					goto IL_01e1;
				default:
					num2 = 1;
					if (((PlayerCultivateSimpleCycleInfoMsg)(this)).ScriptId != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0298;
				case 17:
					if (((PlayerCultivateSimpleCycleInfoMsg)(this)).SkipConsumePhysical != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0121;
				case 18:
					if (((PlayerCultivateSimpleCycleInfoMsg)(this)).ScheduleId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_02a3;
				case 2:
					num2 ^= ((PlayerCultivateSimpleCycleInfoMsg)(this)).MaxDayOrder.GetHashCode();
					goto IL_00b8;
				case 15:
					if (ratingInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_024d;
				case 3:
					num2 ^= ((PlayerCultivateSimpleCycleInfoMsg)(this)).RatingInfo.GetHashCode();
					goto IL_024d;
				case 9:
					num2 ^= ((PlayerCultivateSimpleCycleInfoMsg)(this)).ScheduleStage.GetHashCode();
					goto IL_0383;
				case 14:
					{
						if (((PlayerCultivateSimpleCycleInfoMsg)(this)).Difficulty != 0)
						{
							num = 19;
							continue;
						}
						goto IL_01ec;
					}
					IL_0121:
					num = 24;
					continue;
					IL_024d:
					num = 12;
					continue;
					IL_0237:
					num = 16;
					continue;
					IL_0383:
					num = 13;
					continue;
					IL_02a3:
					num = 7;
					continue;
					IL_00b8:
					num = 15;
					continue;
					IL_01f7:
					num = 17;
					continue;
					IL_0298:
					num = 8;
					continue;
					IL_01ec:
					num = 18;
					continue;
					IL_038e:
					num = 14;
					continue;
					IL_01e1:
					num = 1;
					continue;
					IL_03ee:
					num = 11;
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
						goto __obf_state_164_default;
			__obf_state_164_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(50))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((PlayerCultivateSimpleCycleInfoMsg)(this)).RatingInfo));
				goto IL_047a;
			__obf_state_164_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerCultivateSimpleCycleInfoMsg)(this)).CurrentDayOrder));
				goto IL_03f4;
			__obf_state_164_14:
				if (((PlayerCultivateSimpleCycleInfoMsg)(this)).SkipConsumePhysical != 0)
				{
					goto __obf_state_164_10;
				}
				goto IL_0292;
			__obf_state_164_2:
				if (_unknownFields != null)
				{
					goto __obf_state_164_9;
				}
				return;
			__obf_state_164_18:
				if (ratingInfo_ != null)
				{
					goto __obf_state_164_13;
				}
				goto IL_047a;
			__obf_state_164_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)104)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerCultivateSimpleCycleInfoMsg)(this)).SkipConsumePhysical));
				goto IL_0292;
			__obf_state_164_3:
				if (((PlayerCultivateSimpleCycleInfoMsg)(this)).ScheduleId != 0)
				{
					goto __obf_state_164_5;
				}
				goto IL_02f4;
			__obf_state_164_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerCultivateSimpleCycleInfoMsg)(this)).ScriptState));
				goto IL_01f7;
			__obf_state_164_20:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerCultivateSimpleCycleInfoMsg)(this)).Difficulty));
				goto IL_0271;
			__obf_state_164_21:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(537900291 ^ 0x200FB563))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerCultivateSimpleCycleInfoMsg)(this)).CurScriptStartCount));
				goto IL_0130;
			__obf_state_164_12:
				if (((PlayerCultivateSimpleCycleInfoMsg)(this)).ScriptState != 0)
				{
					goto __obf_state_164_8;
				}
				goto IL_01f7;
			__obf_state_164_15:
				if (((PlayerCultivateSimpleCycleInfoMsg)(this)).ScheduleStage != 0)
				{
					goto __obf_state_164_25;
				}
				goto IL_0079;
			__obf_state_164_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerCultivateSimpleCycleInfoMsg)(this)).ScheduleId));
				goto IL_02f4;
			__obf_state_164_default:
				if (((PlayerCultivateSimpleCycleInfoMsg)(this)).ScriptId != 0)
				{
					goto __obf_state_164_19;
				}
				goto IL_0287;
			__obf_state_164_4:
				if (((PlayerCultivateSimpleCycleInfoMsg)(this)).Difficulty != 0)
				{
					goto __obf_state_164_20;
				}
				goto IL_0271;
			__obf_state_164_19:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerCultivateSimpleCycleInfoMsg)(this)).ScriptId));
				goto IL_0287;
			__obf_state_164_6:
				if (((PlayerCultivateSimpleCycleInfoMsg)(this)).ScriptType != 0)
				{
					goto __obf_state_164_17;
				}
				goto IL_027c;
			__obf_state_164_11:
				if (((PlayerCultivateSimpleCycleInfoMsg)(this)).MaxDayOrder != 0)
				{
					goto __obf_state_164_1;
				}
				goto IL_0146;
			__obf_state_164_16:
				if (((PlayerCultivateSimpleCycleInfoMsg)(this)).ScheduleType != 0)
				{
					goto __obf_state_164_24;
				}
				goto IL_025b;
			__obf_state_164_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerCultivateSimpleCycleInfoMsg)(this)).MaxDayOrder));
				goto IL_0146;
			__obf_state_164_7:
				((RepeatedField<PlayerCultivateSimpleCharacterInfoMsg>)(characterList_)).WriteTo(ref output, (FieldCodec<PlayerCultivateSimpleCharacterInfoMsg>)(_repeated_characterList_codec));
				if (((PlayerCultivateSimpleCycleInfoMsg)(this)).CurrentDayOrder != 0)
				{
					goto __obf_state_164_0;
				}
				goto IL_03f4;
			__obf_state_164_22:
				if (((PlayerCultivateSimpleCycleInfoMsg)(this)).CurScriptStartCount != 0)
				{
					goto __obf_state_164_21;
				}
				goto IL_0130;
			__obf_state_164_25:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-1630708005), (1630708093)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerCultivateSimpleCycleInfoMsg)(this)).ScheduleStage));
				goto IL_0079;
			__obf_state_164_17:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerCultivateSimpleCycleInfoMsg)(this)).ScriptType));
				goto IL_027c;
			__obf_state_164_9:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_164_24:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerCultivateSimpleCycleInfoMsg)(this)).ScheduleType));
					goto IL_025b;
				}
			IL_02f4:
				goto __obf_state_164_16;
			IL_025b:
				goto __obf_state_164_15;
			IL_03f4:
				goto __obf_state_164_11;
			IL_0146:
				goto __obf_state_164_18;
			IL_027c:
				goto __obf_state_164_4;
			IL_0287:
				goto __obf_state_164_12;
			IL_047a:
				goto __obf_state_164_6;
			IL_0079:
				goto __obf_state_164_22;
			IL_0292:
				goto __obf_state_164_2;
			IL_0130:
				goto __obf_state_164_14;
			IL_0271:
				goto __obf_state_164_3;
			IL_01f7:
				goto __obf_state_164_7;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 18;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					num2 = ExprUtility.Add((num2), (((RepeatedField<PlayerCultivateSimpleCharacterInfoMsg>)(characterList_)).CalculateSize((FieldCodec<PlayerCultivateSimpleCharacterInfoMsg>)(_repeated_characterList_codec))));
					if (((PlayerCultivateSimpleCycleInfoMsg)(this)).CurrentDayOrder != 0)
					{
						num = 9;
						continue;
					}
					goto IL_034c;
				case 12:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((PlayerCultivateSimpleCycleInfoMsg)(this)).ScheduleStage));
					goto IL_01cd;
				case 15:
					if (((PlayerCultivateSimpleCycleInfoMsg)(this)).Difficulty != 0)
					{
						num = 19;
						continue;
					}
					goto IL_01e8;
				case 25:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((PlayerCultivateSimpleCycleInfoMsg)(this)).ScriptId != 0)
					{
						num = 13;
						continue;
					}
					goto IL_038d;
				case 20:
					if (((PlayerCultivateSimpleCycleInfoMsg)(this)).MaxDayOrder != 0)
					{
						num = 22;
						continue;
					}
					goto IL_017a;
				case 24:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((PlayerCultivateSimpleCycleInfoMsg)(this)).CurScriptStartCount));
					goto IL_0190;
				case 13:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((PlayerCultivateSimpleCycleInfoMsg)(this)).ScriptId));
					goto IL_038d;
				case 21:
					if (_unknownFields != null)
					{
						num = 25;
						continue;
					}
					break;
				case 11:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((PlayerCultivateSimpleCycleInfoMsg)(this)).SkipConsumePhysical))));
					goto IL_0222;
				case 23:
					if (((PlayerCultivateSimpleCycleInfoMsg)(this)).CurScriptStartCount != 0)
					{
						num = 24;
						continue;
					}
					goto IL_0190;
				case 19:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((PlayerCultivateSimpleCycleInfoMsg)(this)).Difficulty))));
					goto IL_01e8;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((PlayerCultivateSimpleCycleInfoMsg)(this)).ScheduleType));
					goto IL_03ae;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((PlayerCultivateSimpleCycleInfoMsg)(this)).ScriptState));
					goto IL_036d;
				case 14:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((PlayerCultivateSimpleCycleInfoMsg)(this)).ScriptType))));
					goto IL_04b0;
				case 8:
					if (((PlayerCultivateSimpleCycleInfoMsg)(this)).ScriptState != 0)
					{
						num = 0;
						continue;
					}
					goto IL_036d;
				case 1:
					if (((PlayerCultivateSimpleCycleInfoMsg)(this)).SkipConsumePhysical != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0222;
				case 2:
					if (ratingInfo_ != null)
					{
						num = 17;
						continue;
					}
					goto IL_0357;
				case 5:
					if (((PlayerCultivateSimpleCycleInfoMsg)(this)).ScheduleId != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0362;
				case 7:
					if (((PlayerCultivateSimpleCycleInfoMsg)(this)).ScheduleStage != 0)
					{
						num = 12;
						continue;
					}
					goto IL_01cd;
				case 4:
					if (((PlayerCultivateSimpleCycleInfoMsg)(this)).ScheduleType != 0)
					{
						num = 3;
						continue;
					}
					goto IL_03ae;
				case 6:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((PlayerCultivateSimpleCycleInfoMsg)(this)).ScheduleId))));
					goto IL_0362;
				case 22:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((PlayerCultivateSimpleCycleInfoMsg)(this)).MaxDayOrder));
					goto IL_017a;
				case 17:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((PlayerCultivateSimpleCycleInfoMsg)(this)).RatingInfo));
					goto IL_0357;
				case 9:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((PlayerCultivateSimpleCycleInfoMsg)(this)).CurrentDayOrder))));
					goto IL_034c;
				case 16:
					{
						if (((PlayerCultivateSimpleCycleInfoMsg)(this)).ScriptType != 0)
						{
							num = 14;
							continue;
						}
						goto IL_04b0;
					}
					IL_017a:
					num = 2;
					continue;
					IL_038d:
					num = 8;
					continue;
					IL_0362:
					num = 4;
					continue;
					IL_0357:
					num = 16;
					continue;
					IL_034c:
					num = 20;
					continue;
					IL_04b0:
					num = 15;
					continue;
					IL_036d:
					num = 10;
					continue;
					IL_03ae:
					num = 7;
					continue;
					IL_01e8:
					num = 5;
					continue;
					IL_0222:
					num = 21;
					continue;
					IL_0190:
					num = 1;
					continue;
					IL_01cd:
					num = 23;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PlayerCultivateSimpleCycleInfoMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_165_default;
			__obf_state_165_19:
				((PlayerCultivateSimpleCycleInfoMsg)(this)).ScriptType = (((PlayerCultivateSimpleCycleInfoMsg)(other)).ScriptType);
				goto IL_021a;
			__obf_state_165_11:
				if (ratingInfo_ == null)
				{
					goto __obf_state_165_17;
				}
				goto IL_0353;
			__obf_state_165_12:
				((PlayerCultivateSimpleCycleInfoMsg)(this)).Difficulty = (((PlayerCultivateSimpleCycleInfoMsg)(other)).Difficulty);
				goto IL_019e;
			__obf_state_165_10:
				if (((PlayerCultivateSimpleCycleInfoMsg)(other)).ScheduleStage != 0)
				{
					goto __obf_state_165_7;
				}
				goto IL_0193;
			__obf_state_165_0:
				if (((PlayerCultivateSimpleCycleInfoMsg)(other)).Difficulty != 0)
				{
					goto __obf_state_165_12;
				}
				goto IL_019e;
			__obf_state_165_15:
				if (((PlayerCultivateSimpleCycleInfoMsg)(other)).CurScriptStartCount != 0)
				{
					goto __obf_state_165_18;
				}
				goto IL_01b4;
			__obf_state_165_1:
				if (((PlayerCultivateSimpleCycleInfoMsg)(other)).ScheduleType != 0)
				{
					goto __obf_state_165_5;
				}
				goto IL_0373;
			__obf_state_165_16:
				if (other.ratingInfo_ != null)
				{
					goto __obf_state_165_11;
				}
				goto IL_01ca;
			__obf_state_165_default:
				if (((PlayerCultivateSimpleCycleInfoMsg)(other)).ScriptId != 0)
				{
					goto __obf_state_165_2;
				}
				goto IL_02a2;
			__obf_state_165_9:
				((PlayerCultivateSimpleCycleInfoMsg)(this)).SkipConsumePhysical = (((PlayerCultivateSimpleCycleInfoMsg)(other)).SkipConsumePhysical);
				goto IL_00d3;
			__obf_state_165_17:
				((PlayerCultivateSimpleCycleInfoMsg)(this)).RatingInfo = (PlayerCultivateScriptRatingMsg)(new PlayerCultivateScriptRatingMsg());
				goto IL_0353;
			__obf_state_165_20:
				if (((PlayerCultivateSimpleCycleInfoMsg)(other)).ScriptType != 0)
				{
					goto __obf_state_165_19;
				}
				goto IL_021a;
			__obf_state_165_26:
				((PlayerCultivateSimpleCycleInfoMsg)(this)).MaxDayOrder = (((PlayerCultivateSimpleCycleInfoMsg)(other)).MaxDayOrder);
				goto IL_00c8;
			__obf_state_165_5:
				((PlayerCultivateSimpleCycleInfoMsg)(this)).ScheduleType = (((PlayerCultivateSimpleCycleInfoMsg)(other)).ScheduleType);
				goto IL_0373;
			__obf_state_165_18:
				((PlayerCultivateSimpleCycleInfoMsg)(this)).CurScriptStartCount = (((PlayerCultivateSimpleCycleInfoMsg)(other)).CurScriptStartCount);
				goto IL_01b4;
			__obf_state_165_13:
				((PlayerCultivateSimpleCycleInfoMsg)(this)).ScheduleId = (((PlayerCultivateSimpleCycleInfoMsg)(other)).ScheduleId);
				goto IL_0105;
			__obf_state_165_23:
				((RepeatedField<PlayerCultivateSimpleCharacterInfoMsg>)(characterList_)).Add((IEnumerable<PlayerCultivateSimpleCharacterInfoMsg>)(other.characterList_));
				if (((PlayerCultivateSimpleCycleInfoMsg)(other)).CurrentDayOrder != 0)
				{
					goto __obf_state_165_3;
				}
				goto IL_0303;
			__obf_state_165_2:
				((PlayerCultivateSimpleCycleInfoMsg)(this)).ScriptId = (((PlayerCultivateSimpleCycleInfoMsg)(other)).ScriptId);
				goto IL_02a2;
			__obf_state_165_25:
				if (((PlayerCultivateSimpleCycleInfoMsg)(other)).MaxDayOrder != 0)
				{
					goto __obf_state_165_26;
				}
				goto IL_00c8;
			__obf_state_165_21:
				if (((PlayerCultivateSimpleCycleInfoMsg)(other)).SkipConsumePhysical != 0)
				{
					goto __obf_state_165_9;
				}
				goto IL_00d3;
			__obf_state_165_4:
				if (((PlayerCultivateSimpleCycleInfoMsg)(other)).ScheduleId != 0)
				{
					goto __obf_state_165_13;
				}
				goto IL_0105;
			__obf_state_165_3:
				((PlayerCultivateSimpleCycleInfoMsg)(this)).CurrentDayOrder = (((PlayerCultivateSimpleCycleInfoMsg)(other)).CurrentDayOrder);
				goto IL_0303;
			__obf_state_165_8:
				if (((PlayerCultivateSimpleCycleInfoMsg)(other)).ScriptState != 0)
				{
					goto __obf_state_165_22;
				}
				goto IL_01a9;
			__obf_state_165_22:
				((PlayerCultivateSimpleCycleInfoMsg)(this)).ScriptState = (((PlayerCultivateSimpleCycleInfoMsg)(other)).ScriptState);
				goto IL_01a9;
			__obf_state_165_7:
				((PlayerCultivateSimpleCycleInfoMsg)(this)).ScheduleStage = (((PlayerCultivateSimpleCycleInfoMsg)(other)).ScheduleStage);
				goto IL_0193;
			__obf_state_165_14:
				((PlayerCultivateScriptRatingMsg)(((PlayerCultivateSimpleCycleInfoMsg)(this)).RatingInfo)).MergeFrom((PlayerCultivateScriptRatingMsg)(((PlayerCultivateSimpleCycleInfoMsg)(other)).RatingInfo));
				goto IL_01ca;
			__obf_state_165_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_01b4:
				goto __obf_state_165_21;
			IL_01a9:
				goto __obf_state_165_23;
			IL_0353:
				goto __obf_state_165_14;
			IL_0303:
				goto __obf_state_165_25;
			IL_0105:
				goto __obf_state_165_1;
			IL_00c8:
				goto __obf_state_165_16;
			IL_0193:
				goto __obf_state_165_15;
			IL_00d3:
				goto __obf_state_165_6;
			IL_02a2:
				goto __obf_state_165_8;
			IL_019e:
				goto __obf_state_165_4;
			IL_01ca:
				goto __obf_state_165_20;
			IL_0373:
				goto __obf_state_165_10;
			IL_021a:
				goto __obf_state_165_0;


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
				int num = 16;
				while (true)
				{
					switch (num)
					{
					case 33:
						((PlayerCultivateSimpleCycleInfoMsg)(this)).ScriptState = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 20:
						((PlayerCultivateSimpleCycleInfoMsg)(this)).CurScriptStartCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 19:
						((PlayerCultivateSimpleCycleInfoMsg)(this)).ScheduleId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((PlayerCultivateSimpleCycleInfoMsg)(this)).RatingInfo));
						break;
					case 1:
						num = ((num2 != (uint)16) ? 3 : 33);
						continue;
					case 13:
						((PlayerCultivateSimpleCycleInfoMsg)(this)).ScriptId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						((PlayerCultivateSimpleCycleInfoMsg)(this)).SkipConsumePhysical = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 23:
						((PlayerCultivateSimpleCycleInfoMsg)(this)).MaxDayOrder = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 31:
						num = ((num2 == (uint)32) ? 27 : 12);
						continue;
					default:
						num = ((num2 <= (uint)ExprUtility.Multiply((204414885), (71198922))) ? 2 : 6);
						continue;
					case 16:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 10;
							continue;
						}
						return;
					case 12:
						num = ((num2 == (uint)(40)) ? 23 : 4);
						continue;
					case 21:
						((PlayerCultivateSimpleCycleInfoMsg)(this)).RatingInfo = (PlayerCultivateScriptRatingMsg)(new PlayerCultivateScriptRatingMsg());
						goto IL_02c7;
					case 15:
						((PlayerCultivateSimpleCycleInfoMsg)(this)).ScriptType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 22:
						((PlayerCultivateSimpleCycleInfoMsg)(this)).ScheduleType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 32:
						num = ((num2 != (uint)56) ? 17 : 15);
						continue;
					case 26:
						num = ((num2 != (uint)8) ? 1 : 13);
						continue;
					case 3:
						if (num2 == (uint)(26))
						{
							num = 9;
							continue;
						}
						goto IL_01f2;
					case 29:
						((PlayerCultivateSimpleCycleInfoMsg)(this)).Difficulty = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 30:
						num = ((num2 == (uint)80) ? 22 : 18);
						continue;
					case 7:
						if (num2 != (uint)104)
						{
							goto IL_01f2;
						}
						num = 5;
						continue;
					case 2:
						num = ((num2 > (uint)(26)) ? 31 : 26);
						continue;
					case 6:
						num = ((num2 > (uint)72) ? 28 : 32);
						continue;
					case 27:
						((PlayerCultivateSimpleCycleInfoMsg)(this)).CurrentDayOrder = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						((PlayerCultivateSimpleCycleInfoMsg)(this)).ScheduleStage = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 28:
						num = ((num2 > (uint)ExprUtility.Add((-1630708005), (1630708093))) ? 0 : 30);
						continue;
					case 17:
						num = ((num2 == (uint)64) ? 29 : 24);
						continue;
					case 9:
						((RepeatedField<PlayerCultivateSimpleCharacterInfoMsg>)(characterList_)).AddEntriesFrom(ref input, (FieldCodec<PlayerCultivateSimpleCharacterInfoMsg>)(_repeated_characterList_codec));
						break;
					case 4:
						if (num2 == (uint)(50))
						{
							num = 25;
							continue;
						}
						goto IL_01f2;
					case 24:
						if (num2 != (uint)72)
						{
							goto IL_01f2;
						}
						num = 19;
						continue;
					case 0:
						num = ((num2 == (uint)ExprUtility.Xor((537900291), (537900387))) ? 20 : 7);
						continue;
					case 14:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 25:
						if (ratingInfo_ == null)
						{
							num = 21;
							continue;
						}
						goto IL_02c7;
					case 18:
						{
							if (num2 != (uint)(88))
							{
								goto IL_01f2;
							}
							num = 11;
							continue;
						}
						IL_02c7:
						num = 8;
						continue;
						IL_01f2:
						num = 14;
						continue;
					}
					break;
				}
			}
		}
	}
}
