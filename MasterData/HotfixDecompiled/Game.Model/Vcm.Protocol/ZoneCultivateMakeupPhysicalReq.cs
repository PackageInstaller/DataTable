namespace Vcm.Protocol
{
	public sealed class ZoneCultivateMakeupPhysicalReq : IMessage<ZoneCultivateMakeupPhysicalReq>, IMessage, IEquatable<ZoneCultivateMakeupPhysicalReq>, IDeepCloneable<ZoneCultivateMakeupPhysicalReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateMakeupPhysicalReq> _parser = new MessageParser<ZoneCultivateMakeupPhysicalReq>(() => new ZoneCultivateMakeupPhysicalReq());

		private UnknownFieldSet _unknownFields;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateMakeupPhysicalReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[143];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateMakeupPhysicalReq.Descriptor;

		[DebuggerNonUserCode]
		public ZoneCultivateMakeupPhysicalReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateMakeupPhysicalReq(ZoneCultivateMakeupPhysicalReq other)
			: this()
		{
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateMakeupPhysicalReq Clone()
		{
			return new ZoneCultivateMakeupPhysicalReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateMakeupPhysicalReq)(this)).Equals((ZoneCultivateMakeupPhysicalReq)(other as ZoneCultivateMakeupPhysicalReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateMakeupPhysicalReq other)
		{
			int num = ((other == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(1) != 0;
				case 0:
					num = ((other == this) ? 3 : 2);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (_unknownFields != null)
					{
						goto IL_004d;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_004d:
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
				case 0:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				if (_unknownFields != null)
				{
					num = 0;
					continue;
				}
				return;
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
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					if (_unknownFields != null)
					{
						goto IL_0052;
					}
					break;
				}
				break;
				IL_0052:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateMakeupPhysicalReq other)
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
						if (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag() == 0)
						{
							return;
						}
						num = 0;
						continue;
					}
					break;
				}
				_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
			}
		}
	}
}
