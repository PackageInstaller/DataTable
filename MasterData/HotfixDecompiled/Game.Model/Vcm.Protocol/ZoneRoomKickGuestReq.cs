namespace Vcm.Protocol
{
	public sealed class ZoneRoomKickGuestReq : IMessage<ZoneRoomKickGuestReq>, IMessage, IEquatable<ZoneRoomKickGuestReq>, IDeepCloneable<ZoneRoomKickGuestReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneRoomKickGuestReq> _parser = new MessageParser<ZoneRoomKickGuestReq>(() => new ZoneRoomKickGuestReq());

		private UnknownFieldSet _unknownFields;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneRoomKickGuestReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleRoomReflection.Descriptor)).MessageTypes[16];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneRoomKickGuestReq.Descriptor;

		[DebuggerNonUserCode]
		public ZoneRoomKickGuestReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneRoomKickGuestReq(ZoneRoomKickGuestReq other)
			: this()
		{
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneRoomKickGuestReq Clone()
		{
			return new ZoneRoomKickGuestReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneRoomKickGuestReq)(this)).Equals((ZoneRoomKickGuestReq)(other as ZoneRoomKickGuestReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneRoomKickGuestReq other)
		{
			int num = ((other != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((other != this) ? 2 : 1);
					break;
				case 2:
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
				default:
					num2 = 1;
					if (_unknownFields != null)
					{
						goto IL_002c;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_002c:
				num = 0;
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
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_unknownFields != null)
					{
						break;
					}
					return;
				case 0:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				num = 0;
			}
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
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				}
				break;
				IL_0016:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneRoomKickGuestReq other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
			}
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CodedInputStream input)
		{
			((CodedInputStream)(input)).ReadRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			while (true)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 1:
						if (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag() != 0)
						{
							num = 0;
							continue;
						}
						return;
					}
					break;
				}
				_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
			}
		}
	}
}
