namespace Vcm.Protocol
{
	public sealed class CultivateScoreMatchRecord : IMessage<CultivateScoreMatchRecord>, IMessage, IEquatable<CultivateScoreMatchRecord>, IDeepCloneable<CultivateScoreMatchRecord>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<CultivateScoreMatchRecord> _parser = new MessageParser<CultivateScoreMatchRecord>(() => new CultivateScoreMatchRecord());

		private UnknownFieldSet _unknownFields;

		public const int ScheduleIdFieldNumber = 1;

		private int scheduleId_;

		public const int MatchResultFieldNumber = 2;

		private int matchResult_;

		public const int ScoreDeltaFieldNumber = 3;

		private int scoreDelta_;

		[DebuggerNonUserCode]
		public static MessageParser<CultivateScoreMatchRecord> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[53];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CultivateScoreMatchRecord.Descriptor;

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
		public int MatchResult
		{
			get
			{
				return matchResult_;
			}
			set
			{
				matchResult_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScoreDelta
		{
			get
			{
				return scoreDelta_;
			}
			set
			{
				scoreDelta_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CultivateScoreMatchRecord()
		{
		}

		[DebuggerNonUserCode]
		public CultivateScoreMatchRecord(CultivateScoreMatchRecord other)
			: this()
		{
			scheduleId_ = other.scheduleId_;
			matchResult_ = other.matchResult_;
			scoreDelta_ = other.scoreDelta_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CultivateScoreMatchRecord Clone()
		{
			return new CultivateScoreMatchRecord(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CultivateScoreMatchRecord)(this)).Equals((CultivateScoreMatchRecord)(other as CultivateScoreMatchRecord));
		}

		[DebuggerNonUserCode]
		public bool Equals(CultivateScoreMatchRecord other)
		{
			int num = ((other != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((other == this) ? 5 : 7);
					break;
				case 1:
					num = ((((CultivateScoreMatchRecord)(this)).ScoreDelta == ((CultivateScoreMatchRecord)(other)).ScoreDelta) ? 9 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 6:
					return (byte)(0) != 0;
				case 7:
					num = ((((CultivateScoreMatchRecord)(this)).ScheduleId != ((CultivateScoreMatchRecord)(other)).ScheduleId) ? 8 : 3);
					break;
				case 3:
					num = ((((CultivateScoreMatchRecord)(this)).MatchResult != ((CultivateScoreMatchRecord)(other)).MatchResult) ? 6 : 1);
					break;
				case 8:
					return (byte)(0) != 0;
				case 9:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 6:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					if (((CultivateScoreMatchRecord)(this)).MatchResult != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0116;
				case 4:
					num2 = ExprUtility.Xor((num2), (((CultivateScoreMatchRecord)(this)).ScheduleId.GetHashCode()));
					goto IL_0121;
				case 7:
					num2 ^= ((CultivateScoreMatchRecord)(this)).ScoreDelta.GetHashCode();
					goto IL_012c;
				case 5:
					if (((CultivateScoreMatchRecord)(this)).ScoreDelta != 0)
					{
						num = 7;
						continue;
					}
					goto IL_012c;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((CultivateScoreMatchRecord)(this)).ScheduleId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0121;
				case 1:
					{
						num2 ^= ((CultivateScoreMatchRecord)(this)).MatchResult.GetHashCode();
						goto IL_0116;
					}
					IL_0116:
					num = 5;
					continue;
					IL_012c:
					num = 6;
					continue;
					IL_0121:
					num = 2;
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
						goto __obf_state_126_default;
			__obf_state_126_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CultivateScoreMatchRecord)(this)).MatchResult));
				goto IL_002e;
			__obf_state_126_default:
				if (((CultivateScoreMatchRecord)(this)).ScheduleId != 0)
				{
					goto __obf_state_126_3;
				}
				goto IL_00ea;
			__obf_state_126_6:
				if (((CultivateScoreMatchRecord)(this)).ScoreDelta != 0)
				{
					goto __obf_state_126_7;
				}
				goto IL_0075;
			__obf_state_126_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CultivateScoreMatchRecord)(this)).ScoreDelta));
				goto IL_0075;
			__obf_state_126_5:
				if (_unknownFields != null)
				{
					goto __obf_state_126_0;
				}
				return;
			__obf_state_126_1:
				if (((CultivateScoreMatchRecord)(this)).MatchResult != 0)
				{
					goto __obf_state_126_2;
				}
				goto IL_002e;
			__obf_state_126_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CultivateScoreMatchRecord)(this)).ScheduleId));
				goto IL_00ea;
			__obf_state_126_0:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_002e:
				goto __obf_state_126_6;
			IL_00ea:
				goto __obf_state_126_1;
			IL_0075:
				goto __obf_state_126_5;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 7:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((CultivateScoreMatchRecord)(this)).ScheduleId))));
					goto IL_00bc;
				case 6:
					if (((CultivateScoreMatchRecord)(this)).ScoreDelta != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00b1;
				default:
					num2 = 0;
					if (((CultivateScoreMatchRecord)(this)).ScheduleId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00bc;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CultivateScoreMatchRecord)(this)).MatchResult))))));
					goto IL_00a6;
				case 5:
					if (((CultivateScoreMatchRecord)(this)).MatchResult != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00a6;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CultivateScoreMatchRecord)(this)).ScoreDelta))));
					goto IL_00b1;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_00b1:
					num = 3;
					continue;
					IL_00a6:
					num = 6;
					continue;
					IL_00bc:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CultivateScoreMatchRecord other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_127_default;
			__obf_state_127_default:
				if (((CultivateScoreMatchRecord)(other)).ScheduleId != 0)
				{
					goto __obf_state_127_2;
				}
				goto IL_008c;
			__obf_state_127_0:
				((CultivateScoreMatchRecord)(this)).ScoreDelta = (((CultivateScoreMatchRecord)(other)).ScoreDelta);
				goto IL_003e;
			__obf_state_127_4:
				((CultivateScoreMatchRecord)(this)).MatchResult = (((CultivateScoreMatchRecord)(other)).MatchResult);
				goto IL_00e3;
			__obf_state_127_6:
				if (((CultivateScoreMatchRecord)(other)).MatchResult != 0)
				{
					goto __obf_state_127_4;
				}
				goto IL_00e3;
			__obf_state_127_3:
				if (((CultivateScoreMatchRecord)(other)).ScoreDelta != 0)
				{
					goto __obf_state_127_0;
				}
				goto IL_003e;
			__obf_state_127_2:
				((CultivateScoreMatchRecord)(this)).ScheduleId = (((CultivateScoreMatchRecord)(other)).ScheduleId);
				goto IL_008c;
			__obf_state_127_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_008c:
				goto __obf_state_127_6;
			IL_00e3:
				goto __obf_state_127_3;
			IL_003e:
				goto __obf_state_127_5;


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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 == (uint)8) ? 3 : 4);
						continue;
					case 5:
						((CultivateScoreMatchRecord)(this)).ScoreDelta = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((CultivateScoreMatchRecord)(this)).ScheduleId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 6:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 7 : 5);
						continue;
					case 1:
						((CultivateScoreMatchRecord)(this)).MatchResult = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						num = ((num2 != (uint)16) ? 6 : 1);
						continue;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
