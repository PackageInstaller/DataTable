namespace Vcm.Protocol
{
	public sealed class RoleLoginSystemInfoMsg : IMessage<RoleLoginSystemInfoMsg>, IMessage, IEquatable<RoleLoginSystemInfoMsg>, IDeepCloneable<RoleLoginSystemInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<RoleLoginSystemInfoMsg> _parser = new MessageParser<RoleLoginSystemInfoMsg>(() => new RoleLoginSystemInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int SystemInfoListFieldNumber = 1;

		private static readonly FieldCodec<PlayerSystemStatusInfoMsg> _repeated_systemInfoList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<PlayerSystemStatusInfoMsg>)(PlayerSystemStatusInfoMsg.Parser));

		private readonly RepeatedField<PlayerSystemStatusInfoMsg> systemInfoList_ = new RepeatedField<PlayerSystemStatusInfoMsg>();

		[DebuggerNonUserCode]
		public static MessageParser<RoleLoginSystemInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[98];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => RoleLoginSystemInfoMsg.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<PlayerSystemStatusInfoMsg> SystemInfoList => systemInfoList_;

		[DebuggerNonUserCode]
		public RoleLoginSystemInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public RoleLoginSystemInfoMsg(RoleLoginSystemInfoMsg other)
			: this()
		{
			systemInfoList_ = ((RepeatedField<PlayerSystemStatusInfoMsg>)(other.systemInfoList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public RoleLoginSystemInfoMsg Clone()
		{
			return new RoleLoginSystemInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((RoleLoginSystemInfoMsg)(this)).Equals((RoleLoginSystemInfoMsg)(other as RoleLoginSystemInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(RoleLoginSystemInfoMsg other)
		{
			int num = ((other != null) ? 5 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 4:
					num = ((!((RepeatedField<PlayerSystemStatusInfoMsg>)(systemInfoList_)).Equals((RepeatedField<PlayerSystemStatusInfoMsg>)(other.systemInfoList_))) ? 1 : 2);
					break;
				case 0:
					return (byte)(1) != 0;
				case 5:
					num = ((other != this) ? 4 : 0);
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
					num2 = 1;
					num2 ^= systemInfoList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_004a;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_004a:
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
					((RepeatedField<PlayerSystemStatusInfoMsg>)(systemInfoList_)).WriteTo(ref output, (FieldCodec<PlayerSystemStatusInfoMsg>)(_repeated_systemInfoList_codec));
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
					num2 = 0;
					num2 = ExprUtility.Add((num2), (((RepeatedField<PlayerSystemStatusInfoMsg>)(systemInfoList_)).CalculateSize((FieldCodec<PlayerSystemStatusInfoMsg>)(_repeated_systemInfoList_codec))));
					if (_unknownFields != null)
					{
						goto IL_004d;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_004d:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(RoleLoginSystemInfoMsg other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<PlayerSystemStatusInfoMsg>)(systemInfoList_)).Add((IEnumerable<PlayerSystemStatusInfoMsg>)(other.systemInfoList_));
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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						((RepeatedField<PlayerSystemStatusInfoMsg>)(systemInfoList_)).AddEntriesFrom(ref input, (FieldCodec<PlayerSystemStatusInfoMsg>)(_repeated_systemInfoList_codec));
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 1 : 0);
						continue;
					}
					break;
				}
			}
		}
	}
}
