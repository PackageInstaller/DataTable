namespace Vcm.Protocol
{
	public sealed class FrameDataSegmentList : IMessage<FrameDataSegmentList>, IMessage, IEquatable<FrameDataSegmentList>, IDeepCloneable<FrameDataSegmentList>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<FrameDataSegmentList> _parser = new MessageParser<FrameDataSegmentList>(() => new FrameDataSegmentList());

		private UnknownFieldSet _unknownFields;

		public const int SegmentsFieldNumber = 1;

		private static readonly FieldCodec<FrameDataSegment> _repeated_segments_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<FrameDataSegment>)(FrameDataSegment.Parser));

		private readonly RepeatedField<FrameDataSegment> segments_ = new RepeatedField<FrameDataSegment>();

		[DebuggerNonUserCode]
		public static MessageParser<FrameDataSegmentList> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[64];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => FrameDataSegmentList.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<FrameDataSegment> Segments => segments_;

		[DebuggerNonUserCode]
		public FrameDataSegmentList()
		{
		}

		[DebuggerNonUserCode]
		public FrameDataSegmentList(FrameDataSegmentList other)
			: this()
		{
			segments_ = ((RepeatedField<FrameDataSegment>)(other.segments_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public FrameDataSegmentList Clone()
		{
			return new FrameDataSegmentList(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((FrameDataSegmentList)(this)).Equals((FrameDataSegmentList)(other as FrameDataSegmentList));
		}

		[DebuggerNonUserCode]
		public bool Equals(FrameDataSegmentList other)
		{
			int num = ((other == null) ? 4 : 0);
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
				case 1:
					return (byte)(0) != 0;
				case 2:
					num = (((RepeatedField<FrameDataSegment>)(segments_)).Equals((RepeatedField<FrameDataSegment>)(other.segments_)) ? 5 : 1);
					break;
				case 5:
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
				default:
					num2 = 1;
					num2 ^= segments_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0042;
					}
					break;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_0042:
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
				default:
					((RepeatedField<FrameDataSegment>)(segments_)).WriteTo(ref output, (FieldCodec<FrameDataSegment>)(_repeated_segments_codec));
					if (_unknownFields != null)
					{
						break;
					}
					return;
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				num = 1;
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
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 += ((RepeatedField<FrameDataSegment>)(segments_)).CalculateSize((FieldCodec<FrameDataSegment>)(_repeated_segments_codec));
					if (_unknownFields != null)
					{
						goto IL_0055;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_0055:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(FrameDataSegmentList other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<FrameDataSegment>)(segments_)).Add((IEnumerable<FrameDataSegment>)(other.segments_));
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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 2:
						((RepeatedField<FrameDataSegment>)(segments_)).AddEntriesFrom(ref input, (FieldCodec<FrameDataSegment>)(_repeated_segments_codec));
						break;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 0 : 2);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
