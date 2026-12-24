namespace Vcm.Protocol
{
	public sealed class ZoneFightPvpHistoryListReq : IMessage<ZoneFightPvpHistoryListReq>, IMessage, IEquatable<ZoneFightPvpHistoryListReq>, IDeepCloneable<ZoneFightPvpHistoryListReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneFightPvpHistoryListReq> _parser = new MessageParser<ZoneFightPvpHistoryListReq>(() => new ZoneFightPvpHistoryListReq());

		private UnknownFieldSet _unknownFields;

		public const int OffsetFieldNumber = 1;

		private int offset_;

		public const int LimitFieldNumber = 2;

		private int limit_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneFightPvpHistoryListReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModulePvpReflection.Descriptor)).MessageTypes[7];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneFightPvpHistoryListReq.Descriptor;

		[DebuggerNonUserCode]
		public int Offset
		{
			get
			{
				return offset_;
			}
			set
			{
				offset_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Limit
		{
			get
			{
				return limit_;
			}
			set
			{
				limit_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneFightPvpHistoryListReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneFightPvpHistoryListReq(ZoneFightPvpHistoryListReq other)
			: this()
		{
			offset_ = other.offset_;
			limit_ = other.limit_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneFightPvpHistoryListReq Clone()
		{
			return new ZoneFightPvpHistoryListReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneFightPvpHistoryListReq)(this)).Equals((ZoneFightPvpHistoryListReq)(other as ZoneFightPvpHistoryListReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneFightPvpHistoryListReq other)
		{
			int num = ((other != null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					num = ((((ZoneFightPvpHistoryListReq)(this)).Offset != ((ZoneFightPvpHistoryListReq)(other)).Offset) ? 6 : 5);
					break;
				case 5:
					num = ((((ZoneFightPvpHistoryListReq)(this)).Limit == ((ZoneFightPvpHistoryListReq)(other)).Limit) ? 3 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((other != this) ? 2 : 7);
					break;
				case 4:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 ^= ((ZoneFightPvpHistoryListReq)(this)).Limit.GetHashCode();
					goto IL_0081;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneFightPvpHistoryListReq)(this)).Offset != 0)
					{
						num = 5;
						continue;
					}
					goto IL_003e;
				case 4:
					if (((ZoneFightPvpHistoryListReq)(this)).Limit != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0081;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					{
						num2 ^= ((ZoneFightPvpHistoryListReq)(this)).Offset.GetHashCode();
						goto IL_003e;
					}
					IL_003e:
					num = 4;
					continue;
					IL_0081:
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
						goto __obf_state_1068_default;
			__obf_state_1068_1:
				if (_unknownFields != null)
				{
					goto __obf_state_1068_2;
				}
				return;
			__obf_state_1068_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1068_3:
				if (((ZoneFightPvpHistoryListReq)(this)).Limit != 0)
				{
					goto __obf_state_1068_0;
				}
				goto IL_0054;
			__obf_state_1068_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneFightPvpHistoryListReq)(this)).Limit));
				goto IL_0054;
			__obf_state_1068_default:
				if (((ZoneFightPvpHistoryListReq)(this)).Offset != 0)
				{
					goto __obf_state_1068_5;
				}
				goto IL_0073;
			__obf_state_1068_5:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneFightPvpHistoryListReq)(this)).Offset));
					goto IL_0073;
				}
			IL_0073:
				goto __obf_state_1068_3;
			IL_0054:
				goto __obf_state_1068_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (((ZoneFightPvpHistoryListReq)(this)).Limit != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0093;
				case 4:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((ZoneFightPvpHistoryListReq)(this)).Offset != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0035;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneFightPvpHistoryListReq)(this)).Limit));
					goto IL_0093;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneFightPvpHistoryListReq)(this)).Offset));
					goto IL_0035;
				case 5:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0035:
					num = 3;
					continue;
					IL_0093:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneFightPvpHistoryListReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1069_default;
			__obf_state_1069_4:
				((ZoneFightPvpHistoryListReq)(this)).Offset = (((ZoneFightPvpHistoryListReq)(other)).Offset);
				goto IL_0079;
			__obf_state_1069_0:
				((ZoneFightPvpHistoryListReq)(this)).Limit = (((ZoneFightPvpHistoryListReq)(other)).Limit);
				goto IL_0059;
			__obf_state_1069_default:
				if (((ZoneFightPvpHistoryListReq)(other)).Offset != 0)
				{
					goto __obf_state_1069_4;
				}
				goto IL_0079;
			__obf_state_1069_2:
				if (((ZoneFightPvpHistoryListReq)(other)).Limit != 0)
				{
					goto __obf_state_1069_0;
				}
				goto IL_0059;
			__obf_state_1069_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0079:
				goto __obf_state_1069_2;
			IL_0059:
				goto __obf_state_1069_1;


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
					case 5:
						((ZoneFightPvpHistoryListReq)(this)).Limit = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						num = ((num2 != (uint)16) ? 3 : 5);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					default:
						num = ((num2 != (uint)8) ? 4 : 1);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((ZoneFightPvpHistoryListReq)(this)).Offset = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
