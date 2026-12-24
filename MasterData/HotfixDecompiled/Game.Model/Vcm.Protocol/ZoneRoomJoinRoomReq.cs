namespace Vcm.Protocol
{
	public sealed class ZoneRoomJoinRoomReq : IMessage<ZoneRoomJoinRoomReq>, IMessage, IEquatable<ZoneRoomJoinRoomReq>, IDeepCloneable<ZoneRoomJoinRoomReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneRoomJoinRoomReq> _parser = new MessageParser<ZoneRoomJoinRoomReq>(() => new ZoneRoomJoinRoomReq());

		private UnknownFieldSet _unknownFields;

		public const int InviteCodeFieldNumber = 1;

		private int inviteCode_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneRoomJoinRoomReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleRoomReflection.Descriptor)).MessageTypes[4];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneRoomJoinRoomReq.Descriptor;

		[DebuggerNonUserCode]
		public int InviteCode
		{
			get
			{
				return inviteCode_;
			}
			set
			{
				inviteCode_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneRoomJoinRoomReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneRoomJoinRoomReq(ZoneRoomJoinRoomReq other)
			: this()
		{
			inviteCode_ = other.inviteCode_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneRoomJoinRoomReq Clone()
		{
			return new ZoneRoomJoinRoomReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneRoomJoinRoomReq)(this)).Equals((ZoneRoomJoinRoomReq)(other as ZoneRoomJoinRoomReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneRoomJoinRoomReq other)
		{
			int num = ((other == null) ? 4 : 3);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(1) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((ZoneRoomJoinRoomReq)(this)).InviteCode == ((ZoneRoomJoinRoomReq)(other)).InviteCode) ? 2 : 0);
					break;
				case 3:
					num = ((other != this) ? 1 : 5);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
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
				default:
					num2 = 1;
					if (((ZoneRoomJoinRoomReq)(this)).InviteCode != 0)
					{
						num = 2;
						continue;
					}
					goto IL_001e;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					{
						num2 ^= ((ZoneRoomJoinRoomReq)(this)).InviteCode.GetHashCode();
						goto IL_001e;
					}
					IL_001e:
					num = 0;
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
						goto __obf_state_1083_default;
			__obf_state_1083_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1083_default:
				if (((ZoneRoomJoinRoomReq)(this)).InviteCode != 0)
				{
					goto __obf_state_1083_0;
				}
				goto IL_001e;
			__obf_state_1083_1:
				if (_unknownFields != null)
				{
					goto __obf_state_1083_2;
				}
				return;
			__obf_state_1083_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneRoomJoinRoomReq)(this)).InviteCode));
					goto IL_001e;
				}
			IL_001e:
				goto __obf_state_1083_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneRoomJoinRoomReq)(this)).InviteCode != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0082;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneRoomJoinRoomReq)(this)).InviteCode))));
					goto IL_0082;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0082:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneRoomJoinRoomReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1084_default;
			__obf_state_1084_default:
				if (((ZoneRoomJoinRoomReq)(other)).InviteCode != 0)
				{
					goto __obf_state_1084_2;
				}
				goto IL_0058;
			__obf_state_1084_2:
				((ZoneRoomJoinRoomReq)(this)).InviteCode = (((ZoneRoomJoinRoomReq)(other)).InviteCode);
				goto IL_0058;
			__obf_state_1084_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0058:
				goto __obf_state_1084_0;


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
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((ZoneRoomJoinRoomReq)(this)).InviteCode = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 0 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
