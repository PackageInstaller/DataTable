namespace Vcm.Protocol
{
	public sealed class ZoneRoomGetRoomHistoryReq : IMessage<ZoneRoomGetRoomHistoryReq>, IMessage, IEquatable<ZoneRoomGetRoomHistoryReq>, IDeepCloneable<ZoneRoomGetRoomHistoryReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneRoomGetRoomHistoryReq> _parser = new MessageParser<ZoneRoomGetRoomHistoryReq>(() => new ZoneRoomGetRoomHistoryReq());

		private UnknownFieldSet _unknownFields;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneRoomGetRoomHistoryReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleRoomReflection.Descriptor)).MessageTypes[14];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneRoomGetRoomHistoryReq.Descriptor;

		[DebuggerNonUserCode]
		public ZoneRoomGetRoomHistoryReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneRoomGetRoomHistoryReq(ZoneRoomGetRoomHistoryReq other)
			: this()
		{
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneRoomGetRoomHistoryReq Clone()
		{
			return new ZoneRoomGetRoomHistoryReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneRoomGetRoomHistoryReq)(this)).Equals((ZoneRoomGetRoomHistoryReq)(other as ZoneRoomGetRoomHistoryReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneRoomGetRoomHistoryReq other)
		{
			int num = ((other == null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((other != this) ? 3 : 1);
					break;
				case 1:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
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
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (_unknownFields != null)
					{
						goto IL_001e;
					}
					break;
				}
				break;
				IL_001e:
				num = 1;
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
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				if (_unknownFields != null)
				{
					num = 1;
					continue;
				}
				return;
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
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (_unknownFields != null)
					{
						goto IL_001e;
					}
					break;
				}
				break;
				IL_001e:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneRoomGetRoomHistoryReq other)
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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 0:
						if (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag() == 0)
						{
							return;
						}
						num = 1;
						continue;
					}
					break;
				}
				_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
			}
		}
	}
}
