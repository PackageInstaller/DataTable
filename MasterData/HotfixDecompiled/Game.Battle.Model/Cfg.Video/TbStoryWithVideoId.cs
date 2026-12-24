namespace Cfg.Video
{
	public sealed class TbStoryWithVideoId : IMessage<TbStoryWithVideoId>, IMessage, IEquatable<TbStoryWithVideoId>, IDeepCloneable<TbStoryWithVideoId>, IBufferMessage
	{
		private static readonly MessageParser<TbStoryWithVideoId> _parser = new MessageParser<TbStoryWithVideoId>(() => new TbStoryWithVideoId());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CStoryWithVideoId> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CStoryWithVideoId>)(CStoryWithVideoId.Parser));

		private readonly RepeatedField<CStoryWithVideoId> dataList_ = new RepeatedField<CStoryWithVideoId>();

		[DebuggerNonUserCode]
		public static MessageParser<TbStoryWithVideoId> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgVideoReflection.Descriptor)).MessageTypes[4];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbStoryWithVideoId.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CStoryWithVideoId> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbStoryWithVideoId()
		{
		}

		[DebuggerNonUserCode]
		public TbStoryWithVideoId(TbStoryWithVideoId other)
			: this()
		{
			dataList_ = ((RepeatedField<CStoryWithVideoId>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbStoryWithVideoId Clone()
		{
			return new TbStoryWithVideoId(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbStoryWithVideoId)(this)).Equals((TbStoryWithVideoId)(other as TbStoryWithVideoId));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbStoryWithVideoId other)
		{
			int num = ((other == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((other == this) ? 4 : 1);
					break;
				case 1:
					num = (((RepeatedField<CStoryWithVideoId>)(dataList_)).Equals((RepeatedField<CStoryWithVideoId>)(other.dataList_)) ? 5 : 2);
					break;
				case 4:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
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
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					num2 ^= dataList_.GetHashCode();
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
				((RepeatedField<CStoryWithVideoId>)(dataList_)).WriteTo(ref output, (FieldCodec<CStoryWithVideoId>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 += ((RepeatedField<CStoryWithVideoId>)(dataList_)).CalculateSize((FieldCodec<CStoryWithVideoId>)(_repeated_dataList_codec));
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
		public void MergeFrom(TbStoryWithVideoId other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CStoryWithVideoId>)(dataList_)).Add((IEnumerable<CStoryWithVideoId>)(other.dataList_));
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
					default:
						num = ((num2 == (uint)(10)) ? 1 : 3);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((RepeatedField<CStoryWithVideoId>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CStoryWithVideoId>)(_repeated_dataList_codec));
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
