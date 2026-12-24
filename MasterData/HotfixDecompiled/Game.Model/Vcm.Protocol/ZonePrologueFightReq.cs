namespace Vcm.Protocol
{
	public sealed class ZonePrologueFightReq : IMessage<ZonePrologueFightReq>, IMessage, IEquatable<ZonePrologueFightReq>, IDeepCloneable<ZonePrologueFightReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZonePrologueFightReq> _parser = new MessageParser<ZonePrologueFightReq>(() => new ZonePrologueFightReq());

		private UnknownFieldSet _unknownFields;

		[DebuggerNonUserCode]
		public static MessageParser<ZonePrologueFightReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[45];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZonePrologueFightReq.Descriptor;

		[DebuggerNonUserCode]
		public ZonePrologueFightReq()
		{
		}

		[DebuggerNonUserCode]
		public ZonePrologueFightReq(ZonePrologueFightReq other)
			: this()
		{
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZonePrologueFightReq Clone()
		{
			return new ZonePrologueFightReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZonePrologueFightReq)(this)).Equals((ZonePrologueFightReq)(other as ZonePrologueFightReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZonePrologueFightReq other)
		{
			int num = ((other == null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(1) != 0;
				case 3:
					num = ((other == this) ? 0 : 1);
					break;
				case 1:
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
						goto IL_0045;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				}
				break;
				IL_0045:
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
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (_unknownFields != null)
					{
						goto IL_0035;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_0035:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZonePrologueFightReq other)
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
