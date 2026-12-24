namespace Vcm.Protocol
{
	public sealed class RoleLoginActInfoMsg : IMessage<RoleLoginActInfoMsg>, IMessage, IEquatable<RoleLoginActInfoMsg>, IDeepCloneable<RoleLoginActInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<RoleLoginActInfoMsg> _parser = new MessageParser<RoleLoginActInfoMsg>(() => new RoleLoginActInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int VtuberChallengeBatchListFieldNumber = 1;

		private static readonly FieldCodec<CActivityInfo> _repeated_vtuberChallengeBatchList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<CActivityInfo>)(CActivityInfo.Parser));

		private readonly RepeatedField<CActivityInfo> vtuberChallengeBatchList_ = new RepeatedField<CActivityInfo>();

		[DebuggerNonUserCode]
		public static MessageParser<RoleLoginActInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[537900291 ^ 0x200FB563];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => RoleLoginActInfoMsg.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CActivityInfo> VtuberChallengeBatchList => vtuberChallengeBatchList_;

		[DebuggerNonUserCode]
		public RoleLoginActInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public RoleLoginActInfoMsg(RoleLoginActInfoMsg other)
			: this()
		{
			vtuberChallengeBatchList_ = ((RepeatedField<CActivityInfo>)(other.vtuberChallengeBatchList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public RoleLoginActInfoMsg Clone()
		{
			return new RoleLoginActInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((RoleLoginActInfoMsg)(this)).Equals((RoleLoginActInfoMsg)(other as RoleLoginActInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(RoleLoginActInfoMsg other)
		{
			int num = ((other == null) ? 4 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((!((RepeatedField<CActivityInfo>)(vtuberChallengeBatchList_)).Equals((RepeatedField<CActivityInfo>)(other.vtuberChallengeBatchList_))) ? 3 : 1);
					break;
				case 3:
					return (byte)(0) != 0;
				case 2:
					num = ((other == this) ? 0 : 5);
					break;
				case 0:
					return (byte)(1) != 0;
				case 1:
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
					num2 = 1;
					num2 ^= vtuberChallengeBatchList_.GetHashCode();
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
				((RepeatedField<CActivityInfo>)(vtuberChallengeBatchList_)).WriteTo(ref output, (FieldCodec<CActivityInfo>)(_repeated_vtuberChallengeBatchList_codec));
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
					num2 += ((RepeatedField<CActivityInfo>)(vtuberChallengeBatchList_)).CalculateSize((FieldCodec<CActivityInfo>)(_repeated_vtuberChallengeBatchList_codec));
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				}
				break;
				IL_0016:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(RoleLoginActInfoMsg other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CActivityInfo>)(vtuberChallengeBatchList_)).Add((IEnumerable<CActivityInfo>)(other.vtuberChallengeBatchList_));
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
						num = 1;
						continue;
					case 2:
						((RepeatedField<CActivityInfo>)(vtuberChallengeBatchList_)).AddEntriesFrom(ref input, (FieldCodec<CActivityInfo>)(_repeated_vtuberChallengeBatchList_codec));
						break;
					default:
						num = ((num2 != (uint)(10)) ? 3 : 2);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
