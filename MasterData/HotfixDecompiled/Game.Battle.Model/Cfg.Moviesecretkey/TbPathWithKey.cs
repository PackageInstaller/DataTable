namespace Cfg.Moviesecretkey
{
	public sealed class TbPathWithKey : IMessage<TbPathWithKey>, IMessage, IEquatable<TbPathWithKey>, IDeepCloneable<TbPathWithKey>, IBufferMessage
	{
		private static readonly MessageParser<TbPathWithKey> _parser = new MessageParser<TbPathWithKey>(() => new TbPathWithKey());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CPathWithKey> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CPathWithKey>)(CPathWithKey.Parser));

		private readonly RepeatedField<CPathWithKey> dataList_ = new RepeatedField<CPathWithKey>();

		[DebuggerNonUserCode]
		public static MessageParser<TbPathWithKey> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgMoviesecretkeyReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbPathWithKey.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CPathWithKey> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbPathWithKey()
		{
		}

		[DebuggerNonUserCode]
		public TbPathWithKey(TbPathWithKey other)
			: this()
		{
			dataList_ = ((RepeatedField<CPathWithKey>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbPathWithKey Clone()
		{
			return new TbPathWithKey(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbPathWithKey)(this)).Equals((TbPathWithKey)(other as TbPathWithKey));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbPathWithKey other)
		{
			int num = ((other != null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((other != this) ? 1 : 4);
					break;
				case 3:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = (((RepeatedField<CPathWithKey>)(dataList_)).Equals((RepeatedField<CPathWithKey>)(other.dataList_)) ? 5 : 3);
					break;
				case 5:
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
					num2 ^= dataList_.GetHashCode();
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
				((RepeatedField<CPathWithKey>)(dataList_)).WriteTo(ref output, (FieldCodec<CPathWithKey>)(_repeated_dataList_codec));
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
				default:
					num2 = 0;
					num2 += ((RepeatedField<CPathWithKey>)(dataList_)).CalculateSize((FieldCodec<CPathWithKey>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0062;
					}
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				}
				break;
				IL_0062:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbPathWithKey other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CPathWithKey>)(dataList_)).Add((IEnumerable<CPathWithKey>)(other.dataList_));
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
						num = ((num2 != (uint)(10)) ? 2 : 1);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 1:
						((RepeatedField<CPathWithKey>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CPathWithKey>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
