namespace Vcm.Protocol
{
	public sealed class ZoneRoomGetRoomHistoryDetailReq : IMessage<ZoneRoomGetRoomHistoryDetailReq>, IMessage, IEquatable<ZoneRoomGetRoomHistoryDetailReq>, IDeepCloneable<ZoneRoomGetRoomHistoryDetailReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneRoomGetRoomHistoryDetailReq> _parser = new MessageParser<ZoneRoomGetRoomHistoryDetailReq>(() => new ZoneRoomGetRoomHistoryDetailReq());

		private UnknownFieldSet _unknownFields;

		public const int IndexFieldNumber = 1;

		private int index_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneRoomGetRoomHistoryDetailReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleRoomReflection.Descriptor)).MessageTypes[22];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneRoomGetRoomHistoryDetailReq.Descriptor;

		[DebuggerNonUserCode]
		public int Index
		{
			get
			{
				return index_;
			}
			set
			{
				index_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneRoomGetRoomHistoryDetailReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneRoomGetRoomHistoryDetailReq(ZoneRoomGetRoomHistoryDetailReq other)
			: this()
		{
			index_ = other.index_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneRoomGetRoomHistoryDetailReq Clone()
		{
			return new ZoneRoomGetRoomHistoryDetailReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneRoomGetRoomHistoryDetailReq)(this)).Equals((ZoneRoomGetRoomHistoryDetailReq)(other as ZoneRoomGetRoomHistoryDetailReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneRoomGetRoomHistoryDetailReq other)
		{
			int num = ((other == null) ? 4 : 5);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((((ZoneRoomGetRoomHistoryDetailReq)(this)).Index != ((ZoneRoomGetRoomHistoryDetailReq)(other)).Index) ? 3 : 2);
					break;
				case 0:
					return (byte)(1) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((other == this) ? 0 : 1);
					break;
				case 2:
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
					num2 ^= ((ZoneRoomGetRoomHistoryDetailReq)(this)).Index.GetHashCode();
					goto IL_0098;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneRoomGetRoomHistoryDetailReq)(this)).Index != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0098;
				case 2:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0098:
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
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					return;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneRoomGetRoomHistoryDetailReq)(this)).Index));
					break;
				default:
					if (((ZoneRoomGetRoomHistoryDetailReq)(this)).Index != 0)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				num = 1;
			}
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
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneRoomGetRoomHistoryDetailReq)(this)).Index))));
					goto IL_007d;
				default:
					num2 = 0;
					if (((ZoneRoomGetRoomHistoryDetailReq)(this)).Index != 0)
					{
						num = 3;
						continue;
					}
					goto IL_007d;
				case 1:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_007d:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneRoomGetRoomHistoryDetailReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1111_default;
			__obf_state_1111_default:
				if (((ZoneRoomGetRoomHistoryDetailReq)(other)).Index != 0)
				{
					goto __obf_state_1111_1;
				}
				goto IL_0039;
			__obf_state_1111_1:
				((ZoneRoomGetRoomHistoryDetailReq)(this)).Index = (((ZoneRoomGetRoomHistoryDetailReq)(other)).Index);
				goto IL_0039;
			__obf_state_1111_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0039:
				goto __obf_state_1111_2;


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
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((ZoneRoomGetRoomHistoryDetailReq)(this)).Index = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 2 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
