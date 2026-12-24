namespace Vcm.Protocol
{
	public sealed class PveStartRespExtraParam : IMessage<PveStartRespExtraParam>, IMessage, IEquatable<PveStartRespExtraParam>, IDeepCloneable<PveStartRespExtraParam>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<PveStartRespExtraParam> _parser = new MessageParser<PveStartRespExtraParam>(() => new PveStartRespExtraParam());

		private UnknownFieldSet _unknownFields;

		public const int MaxRemainTimesFieldNumber = 2;

		private int maxRemainTimes_;

		public const int RemainTimesFieldNumber = 3;

		private int remainTimes_;

		public const int AssistRemainTimesFieldNumber = 4;

		private int assistRemainTimes_;

		public const int BaseRemainTimesFieldNumber = 5;

		private int baseRemainTimes_;

		public const int UnknownRemainTimesFieldNumber = 6;

		private int unknownRemainTimes_;

		public const int MatchScheduleIdFieldNumber = 7;

		private int matchScheduleId_;

		public const int PreviewOpponentMaskFieldNumber = 8;

		private int previewOpponentMask_;

		public const int MatchScheduleTypeFieldNumber = 9;

		private int matchScheduleType_;

		public const int MatchConditionsAllArchivedFieldNumber = 10;

		private bool matchConditionsAllArchived_;

		public const int MatchRecordsFieldNumber = 21;

		private static readonly FieldCodec<CultivateScoreMatchRecord> _repeated_matchRecords_codec = FieldCodec.ForMessage(((uint)170), (MessageParser<CultivateScoreMatchRecord>)(CultivateScoreMatchRecord.Parser));

		private readonly RepeatedField<CultivateScoreMatchRecord> matchRecords_ = new RepeatedField<CultivateScoreMatchRecord>();

		[DebuggerNonUserCode]
		public static MessageParser<PveStartRespExtraParam> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-246486711), (-246486657))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PveStartRespExtraParam.Descriptor;

		[DebuggerNonUserCode]
		public int MaxRemainTimes
		{
			get
			{
				return maxRemainTimes_;
			}
			set
			{
				maxRemainTimes_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RemainTimes
		{
			get
			{
				return remainTimes_;
			}
			set
			{
				remainTimes_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int AssistRemainTimes
		{
			get
			{
				return assistRemainTimes_;
			}
			set
			{
				assistRemainTimes_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int BaseRemainTimes
		{
			get
			{
				return baseRemainTimes_;
			}
			set
			{
				baseRemainTimes_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int UnknownRemainTimes
		{
			get
			{
				return unknownRemainTimes_;
			}
			set
			{
				unknownRemainTimes_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MatchScheduleId
		{
			get
			{
				return matchScheduleId_;
			}
			set
			{
				matchScheduleId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int PreviewOpponentMask
		{
			get
			{
				return previewOpponentMask_;
			}
			set
			{
				previewOpponentMask_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MatchScheduleType
		{
			get
			{
				return matchScheduleType_;
			}
			set
			{
				matchScheduleType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool MatchConditionsAllArchived
		{
			get
			{
				return matchConditionsAllArchived_;
			}
			set
			{
				matchConditionsAllArchived_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<CultivateScoreMatchRecord> MatchRecords => matchRecords_;

		[DebuggerNonUserCode]
		public PveStartRespExtraParam()
		{
		}

		[DebuggerNonUserCode]
		public PveStartRespExtraParam(PveStartRespExtraParam other)
			: this()
		{
			maxRemainTimes_ = other.maxRemainTimes_;
			remainTimes_ = other.remainTimes_;
			assistRemainTimes_ = other.assistRemainTimes_;
			baseRemainTimes_ = other.baseRemainTimes_;
			unknownRemainTimes_ = other.unknownRemainTimes_;
			matchScheduleId_ = other.matchScheduleId_;
			previewOpponentMask_ = other.previewOpponentMask_;
			matchScheduleType_ = other.matchScheduleType_;
			matchConditionsAllArchived_ = other.matchConditionsAllArchived_;
			matchRecords_ = ((RepeatedField<CultivateScoreMatchRecord>)(other.matchRecords_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PveStartRespExtraParam Clone()
		{
			return new PveStartRespExtraParam(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PveStartRespExtraParam)(this)).Equals((PveStartRespExtraParam)(other as PveStartRespExtraParam));
		}

		[DebuggerNonUserCode]
		public bool Equals(PveStartRespExtraParam other)
		{
			int num = ((other != null) ? 3 : 22);
			while (true)
			{
				switch (num)
				{
				case 12:
					return (byte)(0) != 0;
				case 15:
					num = ((((PveStartRespExtraParam)(this)).RemainTimes != ((PveStartRespExtraParam)(other)).RemainTimes) ? 5 : 23);
					break;
				case 13:
					num = ((((PveStartRespExtraParam)(this)).BaseRemainTimes == ((PveStartRespExtraParam)(other)).BaseRemainTimes) ? 7 : 0);
					break;
				case 20:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 18:
					return (byte)(0) != 0;
				case 6:
					num = ((((PveStartRespExtraParam)(this)).MatchScheduleType == ((PveStartRespExtraParam)(other)).MatchScheduleType) ? 4 : 20);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					num = ((((PveStartRespExtraParam)(this)).MatchConditionsAllArchived != ((PveStartRespExtraParam)(other)).MatchConditionsAllArchived) ? 12 : 1);
					break;
				case 8:
					num = ((((PveStartRespExtraParam)(this)).PreviewOpponentMask == ((PveStartRespExtraParam)(other)).PreviewOpponentMask) ? 6 : 10);
					break;
				case 11:
					num = ((((PveStartRespExtraParam)(this)).MaxRemainTimes == ((PveStartRespExtraParam)(other)).MaxRemainTimes) ? 15 : 14);
					break;
				case 19:
					num = ((((PveStartRespExtraParam)(this)).MatchScheduleId != ((PveStartRespExtraParam)(other)).MatchScheduleId) ? 18 : 8);
					break;
				case 23:
					num = ((((PveStartRespExtraParam)(this)).AssistRemainTimes == ((PveStartRespExtraParam)(other)).AssistRemainTimes) ? 13 : 16);
					break;
				case 1:
					num = ((!((RepeatedField<CultivateScoreMatchRecord>)(matchRecords_)).Equals((RepeatedField<CultivateScoreMatchRecord>)(other.matchRecords_))) ? 21 : 2);
					break;
				case 21:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					return (byte)(0) != 0;
				case 16:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 14:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((other != this) ? 11 : 9);
					break;
				case 9:
					return (byte)(1) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 17:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((((PveStartRespExtraParam)(this)).UnknownRemainTimes != ((PveStartRespExtraParam)(other)).UnknownRemainTimes) ? 17 : 19);
					break;
				case 2:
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
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 10:
					if (((PveStartRespExtraParam)(this)).MatchScheduleId != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0240;
				case 19:
					num2 ^= ((PveStartRespExtraParam)(this)).PreviewOpponentMask.GetHashCode();
					goto IL_00b2;
				case 1:
					num2 ^= ((PveStartRespExtraParam)(this)).UnknownRemainTimes.GetHashCode();
					goto IL_025a;
				case 8:
					num2 ^= ((PveStartRespExtraParam)(this)).MatchScheduleType.GetHashCode();
					goto IL_00bd;
				case 6:
					num2 = ExprUtility.Xor((num2), (((PveStartRespExtraParam)(this)).MatchScheduleId.GetHashCode()));
					goto IL_0240;
				case 2:
					if (((PveStartRespExtraParam)(this)).UnknownRemainTimes != 0)
					{
						num = 1;
						continue;
					}
					goto IL_025a;
				case 15:
					if (((PveStartRespExtraParam)(this)).BaseRemainTimes != 0)
					{
						num = 0;
						continue;
					}
					goto IL_008f;
				case 7:
					if (((PveStartRespExtraParam)(this)).AssistRemainTimes != 0)
					{
						num = 5;
						continue;
					}
					goto IL_01f2;
				case 3:
					num2 = ExprUtility.Xor((num2), (matchRecords_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 14;
						continue;
					}
					break;
				case 4:
					num2 ^= ((PveStartRespExtraParam)(this)).MaxRemainTimes.GetHashCode();
					goto IL_02ce;
				case 13:
					if (((PveStartRespExtraParam)(this)).MatchScheduleType != 0)
					{
						num = 8;
						continue;
					}
					goto IL_00bd;
				case 11:
					num2 ^= ((PveStartRespExtraParam)(this)).MatchConditionsAllArchived.GetHashCode();
					goto IL_029d;
				case 16:
					if (((PveStartRespExtraParam)(this)).MatchConditionsAllArchived)
					{
						num = 11;
						continue;
					}
					goto IL_029d;
				case 12:
					if (((PveStartRespExtraParam)(this)).RemainTimes != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0160;
				case 0:
					num2 ^= ((PveStartRespExtraParam)(this)).BaseRemainTimes.GetHashCode();
					goto IL_008f;
				case 9:
					num2 ^= ((PveStartRespExtraParam)(this)).RemainTimes.GetHashCode();
					goto IL_0160;
				case 17:
					if (((PveStartRespExtraParam)(this)).PreviewOpponentMask != 0)
					{
						num = 19;
						continue;
					}
					goto IL_00b2;
				default:
					num2 = 1;
					if (((PveStartRespExtraParam)(this)).MaxRemainTimes != 0)
					{
						num = 4;
						continue;
					}
					goto IL_02ce;
				case 5:
					{
						num2 = ExprUtility.Xor((num2), (((PveStartRespExtraParam)(this)).AssistRemainTimes.GetHashCode()));
						goto IL_01f2;
					}
					IL_00bd:
					num = 16;
					continue;
					IL_0160:
					num = 7;
					continue;
					IL_025a:
					num = 10;
					continue;
					IL_029d:
					num = 3;
					continue;
					IL_02ce:
					num = 12;
					continue;
					IL_00b2:
					num = 13;
					continue;
					IL_01f2:
					num = 15;
					continue;
					IL_008f:
					num = 2;
					continue;
					IL_0240:
					num = 17;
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
						goto __obf_state_128_default;
			__obf_state_128_17:
				if (((PveStartRespExtraParam)(this)).MatchConditionsAllArchived)
				{
					goto __obf_state_128_9;
				}
				goto IL_01c0;
			__obf_state_128_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PveStartRespExtraParam)(this)).MatchScheduleType));
				goto IL_0313;
			__obf_state_128_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((2107430259), (2107430211)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PveStartRespExtraParam)(this)).UnknownRemainTimes));
				goto IL_018a;
			__obf_state_128_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((PveStartRespExtraParam)(this)).MatchConditionsAllArchived ? ((byte)1) : ((byte)0))) != 0);
				goto IL_01c0;
			__obf_state_128_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PveStartRespExtraParam)(this)).BaseRemainTimes));
				goto IL_0293;
			__obf_state_128_5:
				if (((PveStartRespExtraParam)(this)).UnknownRemainTimes != 0)
				{
					goto __obf_state_128_0;
				}
				goto IL_018a;
			__obf_state_128_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PveStartRespExtraParam)(this)).AssistRemainTimes));
				goto IL_02bf;
			__obf_state_128_12:
				if (((PveStartRespExtraParam)(this)).PreviewOpponentMask != 0)
				{
					goto __obf_state_128_14;
				}
				goto IL_0111;
			__obf_state_128_15:
				if (((PveStartRespExtraParam)(this)).BaseRemainTimes != 0)
				{
					goto __obf_state_128_6;
				}
				goto IL_0293;
			__obf_state_128_7:
				if (((PveStartRespExtraParam)(this)).AssistRemainTimes != 0)
				{
					goto __obf_state_128_10;
				}
				goto IL_02bf;
			__obf_state_128_2:
				if (((PveStartRespExtraParam)(this)).RemainTimes != 0)
				{
					goto __obf_state_128_13;
				}
				goto IL_0288;
			__obf_state_128_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PveStartRespExtraParam)(this)).PreviewOpponentMask));
				goto IL_0111;
			__obf_state_128_8:
				if (((PveStartRespExtraParam)(this)).MatchScheduleType != 0)
				{
					goto __obf_state_128_3;
				}
				goto IL_0313;
			__obf_state_128_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PveStartRespExtraParam)(this)).RemainTimes));
				goto IL_0288;
			__obf_state_128_16:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_128_11:
				if (((PveStartRespExtraParam)(this)).MatchScheduleId != 0)
				{
					goto __obf_state_128_1;
				}
				goto IL_0106;
			__obf_state_128_18:
				((RepeatedField<CultivateScoreMatchRecord>)(matchRecords_)).WriteTo(ref output, (FieldCodec<CultivateScoreMatchRecord>)(_repeated_matchRecords_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_128_16;
				}
				return;
			__obf_state_128_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PveStartRespExtraParam)(this)).MatchScheduleId));
				goto IL_0106;
			__obf_state_128_default:
				if (((PveStartRespExtraParam)(this)).MaxRemainTimes != 0)
				{
					goto __obf_state_128_19;
				}
				goto IL_01b5;
			__obf_state_128_19:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PveStartRespExtraParam)(this)).MaxRemainTimes));
					goto IL_01b5;
				}
			IL_01b5:
				goto __obf_state_128_2;
			IL_0293:
				goto __obf_state_128_5;
			IL_0106:
				goto __obf_state_128_12;
			IL_018a:
				goto __obf_state_128_11;
			IL_0288:
				goto __obf_state_128_7;
			IL_0313:
				goto __obf_state_128_17;
			IL_0111:
				goto __obf_state_128_8;
			IL_02bf:
				goto __obf_state_128_15;
			IL_01c0:
				goto __obf_state_128_18;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 15:
					num2 = ExprUtility.Add((num2), (((RepeatedField<CultivateScoreMatchRecord>)(matchRecords_)).CalculateSize((FieldCodec<CultivateScoreMatchRecord>)(_repeated_matchRecords_codec))));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((PveStartRespExtraParam)(this)).MatchScheduleId))));
					goto IL_0358;
				case 11:
					if (((PveStartRespExtraParam)(this)).BaseRemainTimes != 0)
					{
						num = 10;
						continue;
					}
					goto IL_013f;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((PveStartRespExtraParam)(this)).RemainTimes))));
					goto IL_014a;
				case 9:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((PveStartRespExtraParam)(this)).MatchScheduleType))));
					goto IL_0105;
				default:
					num2 = 0;
					if (((PveStartRespExtraParam)(this)).MaxRemainTimes != 0)
					{
						num = 14;
						continue;
					}
					goto IL_02b5;
				case 13:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((PveStartRespExtraParam)(this)).PreviewOpponentMask));
					goto IL_01b2;
				case 12:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((PveStartRespExtraParam)(this)).AssistRemainTimes))));
					goto IL_0342;
				case 17:
					if (((PveStartRespExtraParam)(this)).RemainTimes != 0)
					{
						num = 1;
						continue;
					}
					goto IL_014a;
				case 6:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((PveStartRespExtraParam)(this)).UnknownRemainTimes))));
					goto IL_0337;
				case 18:
					if (((PveStartRespExtraParam)(this)).MatchScheduleId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0358;
				case 4:
					if (((PveStartRespExtraParam)(this)).MatchScheduleType != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0105;
				case 14:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((PveStartRespExtraParam)(this)).MaxRemainTimes))));
					goto IL_02b5;
				case 0:
					if (((PveStartRespExtraParam)(this)).AssistRemainTimes != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0342;
				case 5:
					if (((PveStartRespExtraParam)(this)).PreviewOpponentMask != 0)
					{
						num = 13;
						continue;
					}
					goto IL_01b2;
				case 19:
					num2 += 2;
					goto IL_0270;
				case 7:
					if (((PveStartRespExtraParam)(this)).UnknownRemainTimes != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0337;
				case 16:
					if (((PveStartRespExtraParam)(this)).MatchConditionsAllArchived)
					{
						num = 19;
						continue;
					}
					goto IL_0270;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 10:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((PveStartRespExtraParam)(this)).BaseRemainTimes))))));
						goto IL_013f;
					}
					IL_0105:
					num = 16;
					continue;
					IL_0270:
					num = 15;
					continue;
					IL_014a:
					num = 0;
					continue;
					IL_013f:
					num = 7;
					continue;
					IL_0337:
					num = 18;
					continue;
					IL_0342:
					num = 11;
					continue;
					IL_01b2:
					num = 4;
					continue;
					IL_0358:
					num = 5;
					continue;
					IL_02b5:
					num = 17;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PveStartRespExtraParam other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_129_default;
			__obf_state_129_0:
				((PveStartRespExtraParam)(this)).MatchScheduleType = (((PveStartRespExtraParam)(other)).MatchScheduleType);
				goto IL_021a;
			__obf_state_129_11:
				((PveStartRespExtraParam)(this)).MatchScheduleId = (((PveStartRespExtraParam)(other)).MatchScheduleId);
				goto IL_00f6;
			__obf_state_129_18:
				if (((PveStartRespExtraParam)(other)).AssistRemainTimes != 0)
				{
					goto __obf_state_129_16;
				}
				goto IL_00ba;
			__obf_state_129_2:
				((PveStartRespExtraParam)(this)).PreviewOpponentMask = (((PveStartRespExtraParam)(other)).PreviewOpponentMask);
				goto IL_020f;
			__obf_state_129_17:
				((PveStartRespExtraParam)(this)).BaseRemainTimes = (((PveStartRespExtraParam)(other)).BaseRemainTimes);
				goto IL_0085;
			__obf_state_129_6:
				if (((PveStartRespExtraParam)(other)).PreviewOpponentMask != 0)
				{
					goto __obf_state_129_2;
				}
				goto IL_020f;
			__obf_state_129_12:
				((PveStartRespExtraParam)(this)).RemainTimes = (((PveStartRespExtraParam)(other)).RemainTimes);
				goto IL_025f;
			__obf_state_129_8:
				if (((PveStartRespExtraParam)(other)).MatchConditionsAllArchived)
				{
					goto __obf_state_129_4;
				}
				goto IL_0127;
			__obf_state_129_7:
				((PveStartRespExtraParam)(this)).UnknownRemainTimes = (((PveStartRespExtraParam)(other)).UnknownRemainTimes);
				goto IL_01b1;
			__obf_state_129_15:
				if (((PveStartRespExtraParam)(other)).MatchScheduleType != 0)
				{
					goto __obf_state_129_0;
				}
				goto IL_021a;
			__obf_state_129_9:
				if (((PveStartRespExtraParam)(other)).UnknownRemainTimes != 0)
				{
					goto __obf_state_129_7;
				}
				goto IL_01b1;
			__obf_state_129_16:
				((PveStartRespExtraParam)(this)).AssistRemainTimes = (((PveStartRespExtraParam)(other)).AssistRemainTimes);
				goto IL_00ba;
			__obf_state_129_4:
				((PveStartRespExtraParam)(this)).MatchConditionsAllArchived = ((((PveStartRespExtraParam)(other)).MatchConditionsAllArchived ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0127;
			__obf_state_129_14:
				if (((PveStartRespExtraParam)(other)).BaseRemainTimes != 0)
				{
					goto __obf_state_129_17;
				}
				goto IL_0085;
			__obf_state_129_13:
				if (((PveStartRespExtraParam)(other)).MatchScheduleId != 0)
				{
					goto __obf_state_129_11;
				}
				goto IL_00f6;
			__obf_state_129_3:
				((PveStartRespExtraParam)(this)).MaxRemainTimes = (((PveStartRespExtraParam)(other)).MaxRemainTimes);
				goto IL_0101;
			__obf_state_129_10:
				if (((PveStartRespExtraParam)(other)).RemainTimes != 0)
				{
					goto __obf_state_129_12;
				}
				goto IL_025f;
			__obf_state_129_default:
				if (((PveStartRespExtraParam)(other)).MaxRemainTimes != 0)
				{
					goto __obf_state_129_3;
				}
				goto IL_0101;
			__obf_state_129_1:
				{
					((RepeatedField<CultivateScoreMatchRecord>)(matchRecords_)).Add((IEnumerable<CultivateScoreMatchRecord>)(other.matchRecords_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_020f:
				goto __obf_state_129_15;
			IL_0101:
				goto __obf_state_129_10;
			IL_021a:
				goto __obf_state_129_8;
			IL_00ba:
				goto __obf_state_129_14;
			IL_01b1:
				goto __obf_state_129_13;
			IL_00f6:
				goto __obf_state_129_6;
			IL_0127:
				goto __obf_state_129_1;
			IL_025f:
				goto __obf_state_129_18;
			IL_0085:
				goto __obf_state_129_9;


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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 0:
						num = ((num2 == (uint)56) ? 16 : 12);
						continue;
					case 15:
						if (num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341)))
						{
							goto IL_0299;
						}
						num = 7;
						continue;
					case 6:
						num = ((num2 <= (uint)64) ? 0 : 21);
						continue;
					case 19:
						num = ((num2 == (uint)(40)) ? 10 : 18);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 14;
							continue;
						}
						return;
					case 18:
						if (num2 != (uint)ExprUtility.Xor((2107430259), (2107430211)))
						{
							goto IL_0299;
						}
						num = 9;
						continue;
					case 13:
						num = ((num2 != (uint)80) ? 2 : 23);
						continue;
					case 10:
						((PveStartRespExtraParam)(this)).BaseRemainTimes = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						num = ((num2 <= (uint)(24)) ? 22 : 8);
						continue;
					case 16:
						((PveStartRespExtraParam)(this)).MatchScheduleId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						num = ((num2 == (uint)32) ? 1 : 19);
						continue;
					case 21:
						num = ((num2 != (uint)72) ? 13 : 11);
						continue;
					case 2:
						if (num2 == (uint)170)
						{
							num = 5;
							continue;
						}
						goto IL_0299;
					case 5:
						((RepeatedField<CultivateScoreMatchRecord>)(matchRecords_)).AddEntriesFrom(ref input, (FieldCodec<CultivateScoreMatchRecord>)(_repeated_matchRecords_codec));
						break;
					case 17:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 22:
						num = ((num2 == (uint)16) ? 24 : 15);
						continue;
					case 1:
						((PveStartRespExtraParam)(this)).AssistRemainTimes = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 > (uint)ExprUtility.Xor((2107430259), (2107430211))) ? 6 : 4);
						continue;
					case 20:
						((PveStartRespExtraParam)(this)).PreviewOpponentMask = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 23:
						((PveStartRespExtraParam)(this)).MatchConditionsAllArchived = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 9:
						((PveStartRespExtraParam)(this)).UnknownRemainTimes = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						if (num2 == (uint)64)
						{
							num = 20;
							continue;
						}
						goto IL_0299;
					case 7:
						((PveStartRespExtraParam)(this)).RemainTimes = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 24:
						((PveStartRespExtraParam)(this)).MaxRemainTimes = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						{
							((PveStartRespExtraParam)(this)).MatchScheduleType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_0299:
						num = 17;
						continue;
					}
					break;
				}
			}
		}
	}
}
