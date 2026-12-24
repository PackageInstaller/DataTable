namespace Vcm.Protocol
{
	public sealed class ZoneGmCmdPlayMovieInfoMsg : IMessage<ZoneGmCmdPlayMovieInfoMsg>, IMessage, IEquatable<ZoneGmCmdPlayMovieInfoMsg>, IDeepCloneable<ZoneGmCmdPlayMovieInfoMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneGmCmdPlayMovieInfoMsg> _parser = new MessageParser<ZoneGmCmdPlayMovieInfoMsg>(() => new ZoneGmCmdPlayMovieInfoMsg());

		private UnknownFieldSet _unknownFields;

		public const int HistoryBlockListFieldNumber = 1;

		private static readonly FieldCodec<ZoneGmCmdPlayMovieHistoryBlockMsg> _repeated_historyBlockList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<ZoneGmCmdPlayMovieHistoryBlockMsg>)(ZoneGmCmdPlayMovieHistoryBlockMsg.Parser));

		private readonly RepeatedField<ZoneGmCmdPlayMovieHistoryBlockMsg> historyBlockList_ = new RepeatedField<ZoneGmCmdPlayMovieHistoryBlockMsg>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneGmCmdPlayMovieInfoMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[131];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneGmCmdPlayMovieInfoMsg.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneGmCmdPlayMovieHistoryBlockMsg> HistoryBlockList => historyBlockList_;

		[DebuggerNonUserCode]
		public ZoneGmCmdPlayMovieInfoMsg()
		{
		}

		[DebuggerNonUserCode]
		public ZoneGmCmdPlayMovieInfoMsg(ZoneGmCmdPlayMovieInfoMsg other)
			: this()
		{
			historyBlockList_ = ((RepeatedField<ZoneGmCmdPlayMovieHistoryBlockMsg>)(other.historyBlockList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneGmCmdPlayMovieInfoMsg Clone()
		{
			return new ZoneGmCmdPlayMovieInfoMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneGmCmdPlayMovieInfoMsg)(this)).Equals((ZoneGmCmdPlayMovieInfoMsg)(other as ZoneGmCmdPlayMovieInfoMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneGmCmdPlayMovieInfoMsg other)
		{
			int num = ((other != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(1) != 0;
				case 5:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = (((RepeatedField<ZoneGmCmdPlayMovieHistoryBlockMsg>)(historyBlockList_)).Equals((RepeatedField<ZoneGmCmdPlayMovieHistoryBlockMsg>)(other.historyBlockList_)) ? 0 : 5);
					break;
				case 1:
					num = ((other == this) ? 4 : 3);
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
					num2 = ExprUtility.Xor((num2), (historyBlockList_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_005c;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				}
				break;
				IL_005c:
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
					((RepeatedField<ZoneGmCmdPlayMovieHistoryBlockMsg>)(historyBlockList_)).WriteTo(ref output, (FieldCodec<ZoneGmCmdPlayMovieHistoryBlockMsg>)(_repeated_historyBlockList_codec));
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
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 += ((RepeatedField<ZoneGmCmdPlayMovieHistoryBlockMsg>)(historyBlockList_)).CalculateSize((FieldCodec<ZoneGmCmdPlayMovieHistoryBlockMsg>)(_repeated_historyBlockList_codec));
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
		public void MergeFrom(ZoneGmCmdPlayMovieInfoMsg other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<ZoneGmCmdPlayMovieHistoryBlockMsg>)(historyBlockList_)).Add((IEnumerable<ZoneGmCmdPlayMovieHistoryBlockMsg>)(other.historyBlockList_));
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
						num = 3;
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((RepeatedField<ZoneGmCmdPlayMovieHistoryBlockMsg>)(historyBlockList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneGmCmdPlayMovieHistoryBlockMsg>)(_repeated_historyBlockList_codec));
						break;
					default:
						num = ((num2 != (uint)(10)) ? 2 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
