namespace Cfg.Video
{
	public sealed class TbVideoIdWithKey : IMessage<TbVideoIdWithKey>, IMessage, IEquatable<TbVideoIdWithKey>, IDeepCloneable<TbVideoIdWithKey>, IBufferMessage
	{
		private static readonly MessageParser<TbVideoIdWithKey> _parser = new MessageParser<TbVideoIdWithKey>(() => new TbVideoIdWithKey());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CVideoIdWithKey> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CVideoIdWithKey>)(CVideoIdWithKey.Parser));

		private readonly RepeatedField<CVideoIdWithKey> dataList_ = new RepeatedField<CVideoIdWithKey>();

		[DebuggerNonUserCode]
		public static MessageParser<TbVideoIdWithKey> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgVideoReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbVideoIdWithKey.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CVideoIdWithKey> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbVideoIdWithKey()
		{
		}

		[DebuggerNonUserCode]
		public TbVideoIdWithKey(TbVideoIdWithKey other)
			: this()
		{
			dataList_ = ((RepeatedField<CVideoIdWithKey>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbVideoIdWithKey Clone()
		{
			return new TbVideoIdWithKey(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbVideoIdWithKey)(this)).Equals((TbVideoIdWithKey)(other as TbVideoIdWithKey));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbVideoIdWithKey other)
		{
			int num = ((other != null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 3:
					return (byte)(1) != 0;
				case 5:
					num = ((other == this) ? 3 : 2);
					break;
				case 2:
					num = (((RepeatedField<CVideoIdWithKey>)(dataList_)).Equals((RepeatedField<CVideoIdWithKey>)(other.dataList_)) ? 0 : 4);
					break;
				default:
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
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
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
				((RepeatedField<CVideoIdWithKey>)(dataList_)).WriteTo(ref output, (FieldCodec<CVideoIdWithKey>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<CVideoIdWithKey>)(dataList_)).CalculateSize((FieldCodec<CVideoIdWithKey>)(_repeated_dataList_codec));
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
		public void MergeFrom(TbVideoIdWithKey other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CVideoIdWithKey>)(dataList_)).Add((IEnumerable<CVideoIdWithKey>)(other.dataList_));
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
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 1 : 3);
						continue;
					case 1:
						((RepeatedField<CVideoIdWithKey>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CVideoIdWithKey>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
