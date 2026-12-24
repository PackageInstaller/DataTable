namespace Vcm.Protocol
{
	public sealed class PlayerCultivateTicketInfoMsg : IMessage<PlayerCultivateTicketInfoMsg>, IMessage, IEquatable<PlayerCultivateTicketInfoMsg>, IDeepCloneable<PlayerCultivateTicketInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<PlayerCultivateTicketInfoMsg> _parser = new MessageParser<PlayerCultivateTicketInfoMsg>(() => new PlayerCultivateTicketInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int MaxCountFieldNumber = 1;

		private int maxCount_;

		public const int RecoverBeginTimestampFieldNumber = 2;

		private int recoverBeginTimestamp_;

		public const int RecoverFullTimestampFieldNumber = 3;

		private int recoverFullTimestamp_;

		public const int RecoverDurationFieldNumber = 4;

		private int recoverDuration_;

		[DebuggerNonUserCode]
		public static MessageParser<PlayerCultivateTicketInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[70];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PlayerCultivateTicketInfoMsg.Descriptor;

		[DebuggerNonUserCode]
		public int MaxCount
		{
			get
			{
				return maxCount_;
			}
			set
			{
				maxCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RecoverBeginTimestamp
		{
			get
			{
				return recoverBeginTimestamp_;
			}
			set
			{
				recoverBeginTimestamp_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RecoverFullTimestamp
		{
			get
			{
				return recoverFullTimestamp_;
			}
			set
			{
				recoverFullTimestamp_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RecoverDuration
		{
			get
			{
				return recoverDuration_;
			}
			set
			{
				recoverDuration_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PlayerCultivateTicketInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public PlayerCultivateTicketInfoMsg(PlayerCultivateTicketInfoMsg other)
			: this()
		{
			maxCount_ = other.maxCount_;
			recoverBeginTimestamp_ = other.recoverBeginTimestamp_;
			recoverFullTimestamp_ = other.recoverFullTimestamp_;
			recoverDuration_ = other.recoverDuration_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PlayerCultivateTicketInfoMsg Clone()
		{
			return new PlayerCultivateTicketInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PlayerCultivateTicketInfoMsg)(this)).Equals((PlayerCultivateTicketInfoMsg)(other as PlayerCultivateTicketInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(PlayerCultivateTicketInfoMsg other)
		{
			int num = ((other != null) ? 7 : 11);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((((PlayerCultivateTicketInfoMsg)(this)).RecoverBeginTimestamp == ((PlayerCultivateTicketInfoMsg)(other)).RecoverBeginTimestamp) ? 1 : 5);
					break;
				case 7:
					num = ((other == this) ? 4 : 10);
					break;
				case 10:
					num = ((((PlayerCultivateTicketInfoMsg)(this)).MaxCount != ((PlayerCultivateTicketInfoMsg)(other)).MaxCount) ? 3 : 6);
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((((PlayerCultivateTicketInfoMsg)(this)).RecoverDuration == ((PlayerCultivateTicketInfoMsg)(other)).RecoverDuration) ? 9 : 8);
					break;
				case 4:
					return (byte)(1) != 0;
				case 2:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 1:
					num = ((((PlayerCultivateTicketInfoMsg)(this)).RecoverFullTimestamp != ((PlayerCultivateTicketInfoMsg)(other)).RecoverFullTimestamp) ? 2 : 0);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					num2 ^= ((PlayerCultivateTicketInfoMsg)(this)).RecoverDuration.GetHashCode();
					goto IL_00b7;
				case 8:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 0:
					num2 ^= ((PlayerCultivateTicketInfoMsg)(this)).RecoverBeginTimestamp.GetHashCode();
					goto IL_00d1;
				case 2:
					num2 ^= ((PlayerCultivateTicketInfoMsg)(this)).RecoverFullTimestamp.GetHashCode();
					goto IL_0170;
				case 5:
					if (((PlayerCultivateTicketInfoMsg)(this)).RecoverBeginTimestamp != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00d1;
				case 6:
					if (((PlayerCultivateTicketInfoMsg)(this)).RecoverFullTimestamp != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0170;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((PlayerCultivateTicketInfoMsg)(this)).MaxCount != 0)
					{
						num = 7;
						continue;
					}
					goto IL_005e;
				case 1:
					if (((PlayerCultivateTicketInfoMsg)(this)).RecoverDuration != 0)
					{
						num = 9;
						continue;
					}
					goto IL_00b7;
				case 7:
					num2 ^= ((PlayerCultivateTicketInfoMsg)(this)).MaxCount.GetHashCode();
					goto IL_005e;
				case 4:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_00d1:
					num = 6;
					continue;
					IL_005e:
					num = 5;
					continue;
					IL_00b7:
					num = 8;
					continue;
					IL_0170:
					num = 1;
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
						goto __obf_state_152_default;
			__obf_state_152_default:
				if (((PlayerCultivateTicketInfoMsg)(this)).MaxCount != 0)
				{
					goto __obf_state_152_7;
				}
				goto IL_0036;
			__obf_state_152_3:
				if (_unknownFields != null)
				{
					goto __obf_state_152_0;
				}
				return;
			__obf_state_152_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerCultivateTicketInfoMsg)(this)).RecoverBeginTimestamp));
				goto IL_0070;
			__obf_state_152_6:
				if (((PlayerCultivateTicketInfoMsg)(this)).RecoverBeginTimestamp != 0)
				{
					goto __obf_state_152_4;
				}
				goto IL_0070;
			__obf_state_152_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_152_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerCultivateTicketInfoMsg)(this)).RecoverDuration));
				goto IL_00a0;
			__obf_state_152_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerCultivateTicketInfoMsg)(this)).MaxCount));
				goto IL_0036;
			__obf_state_152_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PlayerCultivateTicketInfoMsg)(this)).RecoverFullTimestamp));
				goto IL_01a1;
			__obf_state_152_1:
				if (((PlayerCultivateTicketInfoMsg)(this)).RecoverDuration != 0)
				{
					goto __obf_state_152_2;
				}
				goto IL_00a0;
			__obf_state_152_5:
				{
					if (((PlayerCultivateTicketInfoMsg)(this)).RecoverFullTimestamp != 0)
					{
						goto __obf_state_152_9;
					}
					goto IL_01a1;
				}
			IL_0036:
				goto __obf_state_152_6;
			IL_01a1:
				goto __obf_state_152_1;
			IL_00a0:
				goto __obf_state_152_3;
			IL_0070:
				goto __obf_state_152_5;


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
				case 8:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 4:
					if (((PlayerCultivateTicketInfoMsg)(this)).RecoverBeginTimestamp != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0068;
				case 6:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((PlayerCultivateTicketInfoMsg)(this)).RecoverBeginTimestamp))));
					goto IL_0068;
				case 7:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 2:
					if (((PlayerCultivateTicketInfoMsg)(this)).RecoverFullTimestamp != 0)
					{
						num = 9;
						continue;
					}
					goto IL_00ed;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((PlayerCultivateTicketInfoMsg)(this)).RecoverDuration))))));
					goto IL_01e9;
				case 1:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((PlayerCultivateTicketInfoMsg)(this)).MaxCount))));
					goto IL_0039;
				default:
					num2 = 0;
					if (((PlayerCultivateTicketInfoMsg)(this)).MaxCount != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0039;
				case 9:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((PlayerCultivateTicketInfoMsg)(this)).RecoverFullTimestamp))));
					goto IL_00ed;
				case 0:
					{
						if (((PlayerCultivateTicketInfoMsg)(this)).RecoverDuration != 0)
						{
							num = 3;
							continue;
						}
						goto IL_01e9;
					}
					IL_0039:
					num = 4;
					continue;
					IL_01e9:
					num = 8;
					continue;
					IL_0068:
					num = 2;
					continue;
					IL_00ed:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PlayerCultivateTicketInfoMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_153_default;
			__obf_state_153_7:
				if (((PlayerCultivateTicketInfoMsg)(other)).RecoverDuration != 0)
				{
					goto __obf_state_153_6;
				}
				goto IL_0052;
			__obf_state_153_2:
				((PlayerCultivateTicketInfoMsg)(this)).MaxCount = (((PlayerCultivateTicketInfoMsg)(other)).MaxCount);
				goto IL_00d9;
			__obf_state_153_4:
				if (((PlayerCultivateTicketInfoMsg)(other)).RecoverBeginTimestamp != 0)
				{
					goto __obf_state_153_3;
				}
				goto IL_003a;
			__obf_state_153_6:
				((PlayerCultivateTicketInfoMsg)(this)).RecoverDuration = (((PlayerCultivateTicketInfoMsg)(other)).RecoverDuration);
				goto IL_0052;
			__obf_state_153_1:
				((PlayerCultivateTicketInfoMsg)(this)).RecoverFullTimestamp = (((PlayerCultivateTicketInfoMsg)(other)).RecoverFullTimestamp);
				goto IL_00e4;
			__obf_state_153_default:
				if (((PlayerCultivateTicketInfoMsg)(other)).MaxCount != 0)
				{
					goto __obf_state_153_2;
				}
				goto IL_00d9;
			__obf_state_153_5:
				if (((PlayerCultivateTicketInfoMsg)(other)).RecoverFullTimestamp != 0)
				{
					goto __obf_state_153_1;
				}
				goto IL_00e4;
			__obf_state_153_3:
				((PlayerCultivateTicketInfoMsg)(this)).RecoverBeginTimestamp = (((PlayerCultivateTicketInfoMsg)(other)).RecoverBeginTimestamp);
				goto IL_003a;
			__obf_state_153_8:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00d9:
				goto __obf_state_153_4;
			IL_00e4:
				goto __obf_state_153_7;
			IL_0052:
				goto __obf_state_153_8;
			IL_003a:
				goto __obf_state_153_5;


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
				int num = 8;
				while (true)
				{
					switch (num)
					{
					case 8:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 7:
						((PlayerCultivateTicketInfoMsg)(this)).RecoverDuration = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						if (num2 != (uint)16)
						{
							goto IL_0135;
						}
						num = 6;
						continue;
					case 10:
						num = ((num2 != (uint)8) ? 4 : 1);
						continue;
					case 1:
						((PlayerCultivateTicketInfoMsg)(this)).MaxCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						num = ((num2 != (uint)(24)) ? 9 : 5);
						continue;
					case 6:
						((PlayerCultivateTicketInfoMsg)(this)).RecoverBeginTimestamp = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						((PlayerCultivateTicketInfoMsg)(this)).RecoverFullTimestamp = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						if (num2 != (uint)32)
						{
							goto IL_0135;
						}
						num = 7;
						continue;
					default:
						{
							num = ((num2 <= (uint)16) ? 10 : 3);
							continue;
						}
						IL_0135:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
