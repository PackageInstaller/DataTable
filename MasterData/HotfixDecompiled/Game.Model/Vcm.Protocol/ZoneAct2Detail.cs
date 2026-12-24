namespace Vcm.Protocol
{
	public sealed class ZoneAct2Detail : IMessage<ZoneAct2Detail>, IMessage, IEquatable<ZoneAct2Detail>, IDeepCloneable<ZoneAct2Detail>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneAct2Detail> _parser = new MessageParser<ZoneAct2Detail>(() => new ZoneAct2Detail());

		private UnknownFieldSet _unknownFields;

		public const int BatchListFieldNumber = 1;

		private static readonly FieldCodec<ZoneAct2BatchInfo> _repeated_batchList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<ZoneAct2BatchInfo>)(ZoneAct2BatchInfo.Parser));

		private readonly RepeatedField<ZoneAct2BatchInfo> batchList_ = new RepeatedField<ZoneAct2BatchInfo>();

		public const int RedDotTaskListFieldNumber = 2;

		private static readonly FieldCodec<int> _repeated_redDotTaskList_codec = FieldCodec.ForInt32(((uint)18));

		private readonly RepeatedField<int> redDotTaskList_ = new RepeatedField<int>();

		public const int EntryInfoListFieldNumber = 3;

		private static readonly FieldCodec<CEntryAndBuff> _repeated_entryInfoList_codec = FieldCodec.ForMessage(((uint)(26)), (MessageParser<CEntryAndBuff>)(CEntryAndBuff.Parser));

		private readonly RepeatedField<CEntryAndBuff> entryInfoList_ = new RepeatedField<CEntryAndBuff>();

		public const int ChallengeStateFieldNumber = 11;

		private int challengeState_;

		public const int FinalBoosPassTaskCountFieldNumber = 12;

		private int finalBoosPassTaskCount_;

		public const int FinalBossPassCountFieldNumber = 13;

		private int finalBossPassCount_;

		public const int AlreadySetQuestionFieldNumber = 14;

		private bool alreadySetQuestion_;

		public const int QuestUrlFieldNumber = 15;

		private string questUrl_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<ZoneAct2Detail> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleActReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-875938825), (1760768908))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneAct2Detail.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneAct2BatchInfo> BatchList => batchList_;

		[DebuggerNonUserCode]
		public RepeatedField<int> RedDotTaskList => redDotTaskList_;

		[DebuggerNonUserCode]
		public RepeatedField<CEntryAndBuff> EntryInfoList => entryInfoList_;

		[DebuggerNonUserCode]
		public int ChallengeState
		{
			get
			{
				return challengeState_;
			}
			set
			{
				challengeState_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int FinalBoosPassTaskCount
		{
			get
			{
				return finalBoosPassTaskCount_;
			}
			set
			{
				finalBoosPassTaskCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int FinalBossPassCount
		{
			get
			{
				return finalBossPassCount_;
			}
			set
			{
				finalBossPassCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool AlreadySetQuestion
		{
			get
			{
				return alreadySetQuestion_;
			}
			set
			{
				alreadySetQuestion_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string QuestUrl
		{
			get
			{
				return questUrl_;
			}
			set
			{
				questUrl_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public ZoneAct2Detail()
		{
		}

		[DebuggerNonUserCode]
		public ZoneAct2Detail(ZoneAct2Detail other)
			: this()
		{
			batchList_ = ((RepeatedField<ZoneAct2BatchInfo>)(other.batchList_)).Clone();
			redDotTaskList_ = ((RepeatedField<int>)(other.redDotTaskList_)).Clone();
			entryInfoList_ = ((RepeatedField<CEntryAndBuff>)(other.entryInfoList_)).Clone();
			challengeState_ = other.challengeState_;
			finalBoosPassTaskCount_ = other.finalBoosPassTaskCount_;
			finalBossPassCount_ = other.finalBossPassCount_;
			alreadySetQuestion_ = other.alreadySetQuestion_;
			questUrl_ = other.questUrl_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneAct2Detail Clone()
		{
			return new ZoneAct2Detail(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneAct2Detail)(this)).Equals((ZoneAct2Detail)(other as ZoneAct2Detail));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneAct2Detail other)
		{
			int num = ((other == null) ? 5 : 7);
			while (true)
			{
				switch (num)
				{
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					num = ((((ZoneAct2Detail)(this)).FinalBoosPassTaskCount == ((ZoneAct2Detail)(other)).FinalBoosPassTaskCount) ? 18 : 14);
					break;
				case 4:
					return (byte)(0) != 0;
				case 12:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 8:
					num = ((!((RepeatedField<int>)(redDotTaskList_)).Equals((RepeatedField<int>)(other.redDotTaskList_))) ? 13 : 17);
					break;
				case 16:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 18:
					num = ((((ZoneAct2Detail)(this)).FinalBossPassCount == ((ZoneAct2Detail)(other)).FinalBossPassCount) ? 1 : 10);
					break;
				case 6:
					num = ((((ZoneAct2Detail)(this)).QuestUrl != ((ZoneAct2Detail)(other)).QuestUrl) ? 4 : 9);
					break;
				case 19:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 15:
					num = (((RepeatedField<ZoneAct2BatchInfo>)(batchList_)).Equals((RepeatedField<ZoneAct2BatchInfo>)(other.batchList_)) ? 8 : 3);
					break;
				case 7:
					num = ((other != this) ? 15 : 12);
					break;
				case 0:
					num = ((((ZoneAct2Detail)(this)).ChallengeState == ((ZoneAct2Detail)(other)).ChallengeState) ? 11 : 2);
					break;
				case 1:
					num = ((((ZoneAct2Detail)(this)).AlreadySetQuestion != ((ZoneAct2Detail)(other)).AlreadySetQuestion) ? 19 : 6);
					break;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(0) != 0;
				case 14:
					return (byte)(0) != 0;
				case 17:
					num = ((!((RepeatedField<CEntryAndBuff>)(entryInfoList_)).Equals((RepeatedField<CEntryAndBuff>)(other.entryInfoList_))) ? 16 : 0);
					break;
				case 9:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 11;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 ^= ((ZoneAct2Detail)(this)).AlreadySetQuestion.GetHashCode();
					goto IL_0049;
				case 10:
					if (((ZoneAct2Detail)(this)).QuestUrl.Length != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0139;
				case 5:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 0:
					if (((ZoneAct2Detail)(this)).AlreadySetQuestion)
					{
						num = 1;
						continue;
					}
					goto IL_0049;
				case 9:
					if (((ZoneAct2Detail)(this)).FinalBossPassCount != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0144;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					num2 ^= ((ZoneAct2Detail)(this)).ChallengeState.GetHashCode();
					goto IL_0119;
				case 3:
					if (((ZoneAct2Detail)(this)).FinalBoosPassTaskCount != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0059;
				case 6:
					num2 ^= ((ZoneAct2Detail)(this)).QuestUrl.GetHashCode();
					goto IL_0139;
				case 7:
					num2 ^= ((ZoneAct2Detail)(this)).FinalBossPassCount.GetHashCode();
					goto IL_0144;
				default:
					num2 = 1;
					num2 ^= batchList_.GetHashCode();
					num2 ^= redDotTaskList_.GetHashCode();
					num2 = ExprUtility.Xor((num2), (entryInfoList_.GetHashCode()));
					if (((ZoneAct2Detail)(this)).ChallengeState != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0119;
				case 8:
					{
						num2 ^= ((ZoneAct2Detail)(this)).FinalBoosPassTaskCount.GetHashCode();
						goto IL_0059;
					}
					IL_0059:
					num = 9;
					continue;
					IL_0119:
					num = 3;
					continue;
					IL_0049:
					num = 10;
					continue;
					IL_0144:
					num = 0;
					continue;
					IL_0139:
					num = 5;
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
						goto __obf_state_364_default;
			__obf_state_364_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(537900291 ^ 0x200FB563))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAct2Detail)(this)).FinalBoosPassTaskCount));
				goto IL_017e;
			__obf_state_364_3:
				if (_unknownFields != null)
				{
					goto __obf_state_364_9;
				}
				return;
			__obf_state_364_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)104)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAct2Detail)(this)).FinalBossPassCount));
				goto IL_024f;
			__obf_state_364_6:
				if (((ZoneAct2Detail)(this)).QuestUrl.Length != 0)
				{
					goto __obf_state_364_0;
				}
				goto IL_0133;
			__obf_state_364_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-2075063251), (2075063373)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneAct2Detail)(this)).QuestUrl));
				goto IL_0133;
			__obf_state_364_10:
				if (((ZoneAct2Detail)(this)).FinalBoosPassTaskCount != 0)
				{
					goto __obf_state_364_4;
				}
				goto IL_017e;
			__obf_state_364_8:
				if (((ZoneAct2Detail)(this)).AlreadySetQuestion)
				{
					goto __obf_state_364_5;
				}
				goto IL_0216;
			__obf_state_364_9:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_364_2:
				if (((ZoneAct2Detail)(this)).FinalBossPassCount != 0)
				{
					goto __obf_state_364_7;
				}
				goto IL_024f;
			__obf_state_364_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAct2Detail)(this)).ChallengeState));
				goto IL_0189;
			__obf_state_364_default:
				((RepeatedField<ZoneAct2BatchInfo>)(batchList_)).WriteTo(ref output, (FieldCodec<ZoneAct2BatchInfo>)(_repeated_batchList_codec));
				((RepeatedField<int>)(redDotTaskList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_redDotTaskList_codec));
				((RepeatedField<CEntryAndBuff>)(entryInfoList_)).WriteTo(ref output, (FieldCodec<CEntryAndBuff>)(_repeated_entryInfoList_codec));
				if (((ZoneAct2Detail)(this)).ChallengeState != 0)
				{
					goto __obf_state_364_1;
				}
				goto IL_0189;
			__obf_state_364_5:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(112))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneAct2Detail)(this)).AlreadySetQuestion ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0216;
				}
			IL_0189:
				goto __obf_state_364_10;
			IL_024f:
				goto __obf_state_364_8;
			IL_0216:
				goto __obf_state_364_6;
			IL_017e:
				goto __obf_state_364_2;
			IL_0133:
				goto __obf_state_364_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					if (((ZoneAct2Detail)(this)).AlreadySetQuestion)
					{
						num = 8;
						continue;
					}
					goto IL_0160;
				default:
					num2 = 0;
					num2 = ExprUtility.Add((num2), (((RepeatedField<ZoneAct2BatchInfo>)(batchList_)).CalculateSize((FieldCodec<ZoneAct2BatchInfo>)(_repeated_batchList_codec))));
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(redDotTaskList_)).CalculateSize((FieldCodec<int>)(_repeated_redDotTaskList_codec))));
					num2 += ((RepeatedField<CEntryAndBuff>)(entryInfoList_)).CalculateSize((FieldCodec<CEntryAndBuff>)(_repeated_entryInfoList_codec));
					if (((ZoneAct2Detail)(this)).ChallengeState != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0176;
				case 8:
					num2 = ExprUtility.Add((num2), (2));
					goto IL_0160;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((ZoneAct2Detail)(this)).QuestUrl));
					goto IL_016b;
				case 11:
					if (((ZoneAct2Detail)(this)).FinalBossPassCount != 0)
					{
						num = 6;
						continue;
					}
					goto IL_01b3;
				case 9:
					if (((ZoneAct2Detail)(this)).QuestUrl.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_016b;
				case 5:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneAct2Detail)(this)).FinalBoosPassTaskCount))));
					goto IL_0248;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneAct2Detail)(this)).FinalBossPassCount));
					goto IL_01b3;
				case 7:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneAct2Detail)(this)).ChallengeState));
					goto IL_0176;
				case 10:
					{
						if (((ZoneAct2Detail)(this)).FinalBoosPassTaskCount != 0)
						{
							num = 5;
							continue;
						}
						goto IL_0248;
					}
					IL_0160:
					num = 9;
					continue;
					IL_0176:
					num = 10;
					continue;
					IL_0248:
					num = 11;
					continue;
					IL_01b3:
					num = 2;
					continue;
					IL_016b:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneAct2Detail other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_365_default;
			__obf_state_365_8:
				if (((ZoneAct2Detail)(other)).AlreadySetQuestion)
				{
					goto __obf_state_365_10;
				}
				goto IL_0045;
			__obf_state_365_1:
				((ZoneAct2Detail)(this)).ChallengeState = (((ZoneAct2Detail)(other)).ChallengeState);
				goto IL_0125;
			__obf_state_365_4:
				if (((ZoneAct2Detail)(other)).QuestUrl.Length != 0)
				{
					goto __obf_state_365_7;
				}
				goto IL_011a;
			__obf_state_365_default:
				((RepeatedField<ZoneAct2BatchInfo>)(batchList_)).Add((IEnumerable<ZoneAct2BatchInfo>)(other.batchList_));
				((RepeatedField<int>)(redDotTaskList_)).Add((IEnumerable<int>)(other.redDotTaskList_));
				((RepeatedField<CEntryAndBuff>)(entryInfoList_)).Add((IEnumerable<CEntryAndBuff>)(other.entryInfoList_));
				if (((ZoneAct2Detail)(other)).ChallengeState != 0)
				{
					goto __obf_state_365_1;
				}
				goto IL_0125;
			__obf_state_365_5:
				if (((ZoneAct2Detail)(other)).FinalBoosPassTaskCount != 0)
				{
					goto __obf_state_365_2;
				}
				goto IL_003d;
			__obf_state_365_10:
				((ZoneAct2Detail)(this)).AlreadySetQuestion = ((((ZoneAct2Detail)(other)).AlreadySetQuestion ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0045;
			__obf_state_365_7:
				((ZoneAct2Detail)(this)).QuestUrl = (string)(((ZoneAct2Detail)(other)).QuestUrl);
				goto IL_011a;
			__obf_state_365_2:
				((ZoneAct2Detail)(this)).FinalBoosPassTaskCount = (((ZoneAct2Detail)(other)).FinalBoosPassTaskCount);
				goto IL_003d;
			__obf_state_365_3:
				((ZoneAct2Detail)(this)).FinalBossPassCount = (((ZoneAct2Detail)(other)).FinalBossPassCount);
				goto IL_0067;
			__obf_state_365_0:
				if (((ZoneAct2Detail)(other)).FinalBossPassCount != 0)
				{
					goto __obf_state_365_3;
				}
				goto IL_0067;
			__obf_state_365_9:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0067:
				goto __obf_state_365_8;
			IL_0125:
				goto __obf_state_365_5;
			IL_003d:
				goto __obf_state_365_0;
			IL_0045:
				goto __obf_state_365_4;
			IL_011a:
				goto __obf_state_365_9;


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
				int num = 9;
				while (true)
				{
					switch (num)
					{
					case 17:
						if (num2 != (uint)16)
						{
							goto IL_00c3;
						}
						goto IL_0203;
					case 10:
						((ZoneAct2Detail)(this)).ChallengeState = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 17 : 14);
						continue;
					case 19:
						((RepeatedField<int>)(redDotTaskList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_redDotTaskList_codec));
						break;
					case 1:
						if (num2 != (uint)(26))
						{
							goto IL_00c3;
						}
						num = 6;
						continue;
					case 12:
						if (num2 != (uint)18)
						{
							num = 1;
							continue;
						}
						goto IL_0203;
					case 9:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 8;
						continue;
					case 4:
						((ZoneAct2Detail)(this)).FinalBoosPassTaskCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						num = ((num2 <= (uint)ExprUtility.Xor((537900291), (537900387))) ? 11 : 21);
						continue;
					case 21:
						num = ((num2 != (uint)104) ? 18 : 20);
						continue;
					case 5:
						num = ((num2 <= (uint)16) ? 7 : 12);
						continue;
					case 6:
						((RepeatedField<CEntryAndBuff>)(entryInfoList_)).AddEntriesFrom(ref input, (FieldCodec<CEntryAndBuff>)(_repeated_entryInfoList_codec));
						break;
					case 3:
						if (num2 != (uint)(537900291 ^ 0x200FB563))
						{
							goto IL_00c3;
						}
						num = 4;
						continue;
					case 0:
						((ZoneAct2Detail)(this)).AlreadySetQuestion = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 15:
						((ZoneAct2Detail)(this)).QuestUrl = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 14:
						((RepeatedField<ZoneAct2BatchInfo>)(batchList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneAct2BatchInfo>)(_repeated_batchList_codec));
						break;
					case 18:
						num = ((num2 != (uint)(112)) ? 13 : 0);
						continue;
					case 11:
						num = ((num2 == (uint)(88)) ? 10 : 3);
						continue;
					default:
						num = ((num2 <= (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 5 : 2);
						continue;
					case 13:
						if (num2 != (uint)(122))
						{
							goto IL_00c3;
						}
						num = 15;
						continue;
					case 20:
						((ZoneAct2Detail)(this)).FinalBossPassCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 16:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_00c3:
						num = 16;
						continue;
						IL_0203:
						num = 19;
						continue;
					}
					break;
				}
			}
		}
	}
}
