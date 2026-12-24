namespace Vcm.Protocol
{
	public sealed class FightDetailTeamRound : IMessage<FightDetailTeamRound>, IMessage, IEquatable<FightDetailTeamRound>, IDeepCloneable<FightDetailTeamRound>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<FightDetailTeamRound> _parser = new MessageParser<FightDetailTeamRound>(() => new FightDetailTeamRound());

		private UnknownFieldSet _unknownFields;

		public const int PauseTimesFieldNumber = 1;

		private int pauseTimes_;

		public const int StalemateResultFieldNumber = 2;

		private int stalemateResult_;

		public const int TacticCardUsedListFieldNumber = 11;

		private static readonly FieldCodec<IntKV> _repeated_tacticCardUsedList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<IntKV>)(IntKV.Parser));

		private readonly RepeatedField<IntKV> tacticCardUsedList_ = new RepeatedField<IntKV>();

		[DebuggerNonUserCode]
		public static MessageParser<FightDetailTeamRound> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[42];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => FightDetailTeamRound.Descriptor;

		[DebuggerNonUserCode]
		public int PauseTimes
		{
			get
			{
				return pauseTimes_;
			}
			set
			{
				pauseTimes_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int StalemateResult
		{
			get
			{
				return stalemateResult_;
			}
			set
			{
				stalemateResult_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<IntKV> TacticCardUsedList => tacticCardUsedList_;

		[DebuggerNonUserCode]
		public FightDetailTeamRound()
		{
		}

		[DebuggerNonUserCode]
		public FightDetailTeamRound(FightDetailTeamRound other)
			: this()
		{
			pauseTimes_ = other.pauseTimes_;
			stalemateResult_ = other.stalemateResult_;
			tacticCardUsedList_ = ((RepeatedField<IntKV>)(other.tacticCardUsedList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public FightDetailTeamRound Clone()
		{
			return new FightDetailTeamRound(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((FightDetailTeamRound)(this)).Equals((FightDetailTeamRound)(other as FightDetailTeamRound));
		}

		[DebuggerNonUserCode]
		public bool Equals(FightDetailTeamRound other)
		{
			int num = ((other == null) ? 9 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = (((RepeatedField<IntKV>)(tacticCardUsedList_)).Equals((RepeatedField<IntKV>)(other.tacticCardUsedList_)) ? 6 : 1);
					break;
				case 7:
					return (byte)(0) != 0;
				case 0:
					num = ((((FightDetailTeamRound)(this)).PauseTimes != ((FightDetailTeamRound)(other)).PauseTimes) ? 7 : 5);
					break;
				case 5:
					num = ((((FightDetailTeamRound)(this)).StalemateResult == ((FightDetailTeamRound)(other)).StalemateResult) ? 2 : 4);
					break;
				case 8:
					return (byte)(1) != 0;
				case 4:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((other == this) ? 8 : 0);
					break;
				case 6:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = ExprUtility.Xor((num2), (((FightDetailTeamRound)(this)).PauseTimes.GetHashCode()));
					goto IL_0085;
				case 3:
					if (((FightDetailTeamRound)(this)).StalemateResult != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00e1;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((FightDetailTeamRound)(this)).PauseTimes != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0085;
				case 5:
					num2 ^= ((FightDetailTeamRound)(this)).StalemateResult.GetHashCode();
					goto IL_00e1;
				case 4:
					num2 ^= tacticCardUsedList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_00e1:
					num = 4;
					continue;
					IL_0085:
					num = 3;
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
						goto __obf_state_105_default;
			__obf_state_105_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_105_4:
				((RepeatedField<IntKV>)(tacticCardUsedList_)).WriteTo(ref output, (FieldCodec<IntKV>)(_repeated_tacticCardUsedList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_105_0;
				}
				return;
			__obf_state_105_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((FightDetailTeamRound)(this)).PauseTimes));
				goto IL_009a;
			__obf_state_105_default:
				if (((FightDetailTeamRound)(this)).PauseTimes != 0)
				{
					goto __obf_state_105_5;
				}
				goto IL_009a;
			__obf_state_105_3:
				if (((FightDetailTeamRound)(this)).StalemateResult != 0)
				{
					goto __obf_state_105_2;
				}
				goto IL_00b0;
			__obf_state_105_2:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((FightDetailTeamRound)(this)).StalemateResult));
					goto IL_00b0;
				}
			IL_00b0:
				goto __obf_state_105_4;
			IL_009a:
				goto __obf_state_105_3;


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
				case 3:
					if (((FightDetailTeamRound)(this)).StalemateResult != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0026;
				default:
					num2 = 0;
					if (((FightDetailTeamRound)(this)).PauseTimes != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00e4;
				case 4:
					num2 += ((RepeatedField<IntKV>)(tacticCardUsedList_)).CalculateSize((FieldCodec<IntKV>)(_repeated_tacticCardUsedList_codec));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((FightDetailTeamRound)(this)).PauseTimes));
					goto IL_00e4;
				case 5:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((FightDetailTeamRound)(this)).StalemateResult));
						goto IL_0026;
					}
					IL_0026:
					num = 4;
					continue;
					IL_00e4:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(FightDetailTeamRound other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_106_default;
			__obf_state_106_4:
				((FightDetailTeamRound)(this)).StalemateResult = (((FightDetailTeamRound)(other)).StalemateResult);
				goto IL_00a1;
			__obf_state_106_2:
				if (((FightDetailTeamRound)(other)).StalemateResult != 0)
				{
					goto __obf_state_106_4;
				}
				goto IL_00a1;
			__obf_state_106_1:
				((FightDetailTeamRound)(this)).PauseTimes = (((FightDetailTeamRound)(other)).PauseTimes);
				goto IL_007e;
			__obf_state_106_default:
				if (((FightDetailTeamRound)(other)).PauseTimes != 0)
				{
					goto __obf_state_106_1;
				}
				goto IL_007e;
			__obf_state_106_0:
				{
					((RepeatedField<IntKV>)(tacticCardUsedList_)).Add((IEnumerable<IntKV>)(other.tacticCardUsedList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_007e:
				goto __obf_state_106_2;
			IL_00a1:
				goto __obf_state_106_0;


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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 7:
						((RepeatedField<IntKV>)(tacticCardUsedList_)).AddEntriesFrom(ref input, (FieldCodec<IntKV>)(_repeated_tacticCardUsedList_codec));
						break;
					default:
						num = ((num2 != (uint)8) ? 6 : 1);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 6:
						num = ((num2 == (uint)16) ? 5 : 4);
						continue;
					case 4:
						num = ((num2 == (uint)90) ? 7 : 0);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						((FightDetailTeamRound)(this)).StalemateResult = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((FightDetailTeamRound)(this)).PauseTimes = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
