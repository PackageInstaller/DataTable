namespace Vcm.Protocol
{
	public sealed class ZoneConnectList : IMessage<ZoneConnectList>, IMessage, IEquatable<ZoneConnectList>, IDeepCloneable<ZoneConnectList>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneConnectList> _parser = new MessageParser<ZoneConnectList>(() => new ZoneConnectList());

		private UnknownFieldSet _unknownFields;

		public const int ConnectListFieldNumber = 1;

		private static readonly FieldCodec<ZoneConnectInfo> _repeated_connectList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<ZoneConnectInfo>)(ZoneConnectInfo.Parser));

		private readonly RepeatedField<ZoneConnectInfo> connectList_ = new RepeatedField<ZoneConnectInfo>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneConnectList> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[69];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneConnectList.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneConnectInfo> ConnectList => connectList_;

		[DebuggerNonUserCode]
		public ZoneConnectList()
		{
		}

		[DebuggerNonUserCode]
		public ZoneConnectList(ZoneConnectList other)
			: this()
		{
			connectList_ = ((RepeatedField<ZoneConnectInfo>)(other.connectList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneConnectList Clone()
		{
			return new ZoneConnectList(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneConnectList)(this)).Equals((ZoneConnectList)(other as ZoneConnectList));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneConnectList other)
		{
			int num = ((other != null) ? 3 : 4);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)(1) != 0;
				case 1:
					num = (((RepeatedField<ZoneConnectInfo>)(connectList_)).Equals((RepeatedField<ZoneConnectInfo>)(other.connectList_)) ? 0 : 2);
					break;
				case 3:
					num = ((other == this) ? 5 : 1);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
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
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					num2 ^= connectList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_002e;
					}
					break;
				}
				break;
				IL_002e:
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
				((RepeatedField<ZoneConnectInfo>)(connectList_)).WriteTo(ref output, (FieldCodec<ZoneConnectInfo>)(_repeated_connectList_codec));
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
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 = ExprUtility.Add((num2), (((RepeatedField<ZoneConnectInfo>)(connectList_)).CalculateSize((FieldCodec<ZoneConnectInfo>)(_repeated_connectList_codec))));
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
		public void MergeFrom(ZoneConnectList other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<ZoneConnectInfo>)(connectList_)).Add((IEnumerable<ZoneConnectInfo>)(other.connectList_));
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
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					default:
						num = ((num2 == (uint)(10)) ? 0 : 3);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						((RepeatedField<ZoneConnectInfo>)(connectList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneConnectInfo>)(_repeated_connectList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
