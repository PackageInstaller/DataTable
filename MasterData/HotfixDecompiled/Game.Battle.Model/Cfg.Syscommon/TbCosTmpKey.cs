namespace Cfg.Syscommon
{
	public sealed class TbCosTmpKey : IMessage<TbCosTmpKey>, IMessage, IEquatable<TbCosTmpKey>, IDeepCloneable<TbCosTmpKey>, IBufferMessage
	{
		private static readonly MessageParser<TbCosTmpKey> _parser = new MessageParser<TbCosTmpKey>(() => new TbCosTmpKey());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCosTmpKey> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CCosTmpKey>)(CCosTmpKey.Parser));

		private readonly RepeatedField<CCosTmpKey> dataList_ = new RepeatedField<CCosTmpKey>();

		[DebuggerNonUserCode]
		public static MessageParser<TbCosTmpKey> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgSyscommonReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbCosTmpKey.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCosTmpKey> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbCosTmpKey()
		{
		}

		[DebuggerNonUserCode]
		public TbCosTmpKey(TbCosTmpKey other)
			: this()
		{
			dataList_ = ((RepeatedField<CCosTmpKey>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbCosTmpKey Clone()
		{
			return new TbCosTmpKey(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbCosTmpKey)(this)).Equals((TbCosTmpKey)(other as TbCosTmpKey));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbCosTmpKey other)
		{
			int num = ((other != null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					num = (((RepeatedField<CCosTmpKey>)(dataList_)).Equals((RepeatedField<CCosTmpKey>)(other.dataList_)) ? 5 : 4);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(1) != 0;
				case 2:
					num = ((other != this) ? 0 : 3);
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
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					num2 ^= dataList_.GetHashCode();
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
				((RepeatedField<CCosTmpKey>)(dataList_)).WriteTo(ref output, (FieldCodec<CCosTmpKey>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<CCosTmpKey>)(dataList_)).CalculateSize((FieldCodec<CCosTmpKey>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0061;
					}
					break;
				}
				break;
				IL_0061:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbCosTmpKey other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CCosTmpKey>)(dataList_)).Add((IEnumerable<CCosTmpKey>)(other.dataList_));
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
					default:
						num = ((num2 != (uint)(10)) ? 1 : 3);
						continue;
					case 3:
						((RepeatedField<CCosTmpKey>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CCosTmpKey>)(_repeated_dataList_codec));
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
