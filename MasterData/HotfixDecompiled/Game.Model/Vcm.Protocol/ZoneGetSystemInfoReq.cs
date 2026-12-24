namespace Vcm.Protocol
{
	public sealed class ZoneGetSystemInfoReq : IMessage<ZoneGetSystemInfoReq>, IMessage, IEquatable<ZoneGetSystemInfoReq>, IDeepCloneable<ZoneGetSystemInfoReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneGetSystemInfoReq> _parser = new MessageParser<ZoneGetSystemInfoReq>(() => new ZoneGetSystemInfoReq());

		private UnknownFieldSet _unknownFields;

		public const int SysIdFieldNumber = 1;

		private static readonly FieldCodec<int> _repeated_sysId_codec = FieldCodec.ForInt32(((uint)ExprUtility.Add((-201418147), (201418157))));

		private readonly RepeatedField<int> sysId_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneGetSystemInfoReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[51];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneGetSystemInfoReq.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<int> SysId => sysId_;

		[DebuggerNonUserCode]
		public ZoneGetSystemInfoReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneGetSystemInfoReq(ZoneGetSystemInfoReq other)
			: this()
		{
			sysId_ = ((RepeatedField<int>)(other.sysId_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneGetSystemInfoReq Clone()
		{
			return new ZoneGetSystemInfoReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneGetSystemInfoReq)(this)).Equals((ZoneGetSystemInfoReq)(other as ZoneGetSystemInfoReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneGetSystemInfoReq other)
		{
			int num = ((other == null) ? 5 : 2);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((other == this) ? 1 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				case 4:
					num = ((!((RepeatedField<int>)(sysId_)).Equals((RepeatedField<int>)(other.sysId_))) ? 3 : 0);
					break;
				case 0:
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
					num2 ^= sysId_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_003a;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_003a:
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
				((RepeatedField<int>)(sysId_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_sysId_codec));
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
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(sysId_)).CalculateSize((FieldCodec<int>)(_repeated_sysId_codec))));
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
		public void MergeFrom(ZoneGetSystemInfoReq other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<int>)(sysId_)).Add((IEnumerable<int>)(other.sysId_));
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
			uint num2 = default;
			while (true)
			{
				int num = 4;
				while (true)
				{
					switch (num)
					{
					default:
						if (num2 != (uint)8)
						{
							num = 1;
							continue;
						}
						goto IL_0038;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((RepeatedField<int>)(sysId_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_sysId_codec));
						break;
					case 1:
						if (num2 != (uint)ExprUtility.Add((-201418147), (201418157)))
						{
							num = 3;
							continue;
						}
						goto IL_0038;
					case 4:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 0;
								continue;
							}
							return;
						}
						IL_0038:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
