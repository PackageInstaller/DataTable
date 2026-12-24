namespace Cfg.Act
{
	public sealed class TbActConfig : IMessage<TbActConfig>, IMessage, IEquatable<TbActConfig>, IDeepCloneable<TbActConfig>, IBufferMessage
	{
		private static readonly MessageParser<TbActConfig> _parser = new MessageParser<TbActConfig>(() => new TbActConfig());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CActConfig> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CActConfig>)(CActConfig.Parser));

		private readonly RepeatedField<CActConfig> dataList_ = new RepeatedField<CActConfig>();

		[DebuggerNonUserCode]
		public static MessageParser<TbActConfig> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgActReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbActConfig.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CActConfig> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbActConfig()
		{
		}

		[DebuggerNonUserCode]
		public TbActConfig(TbActConfig other)
			: this()
		{
			dataList_ = ((RepeatedField<CActConfig>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbActConfig Clone()
		{
			return new TbActConfig(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbActConfig)(this)).Equals((TbActConfig)(other as TbActConfig));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbActConfig other)
		{
			int num = ((other != null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (((RepeatedField<CActConfig>)(dataList_)).Equals((RepeatedField<CActConfig>)(other.dataList_)) ? 0 : 3);
					break;
				case 5:
					num = ((other == this) ? 4 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)(1) != 0;
				case 3:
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
				((RepeatedField<CActConfig>)(dataList_)).WriteTo(ref output, (FieldCodec<CActConfig>)(_repeated_dataList_codec));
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
					num2 = 0;
					num2 += ((RepeatedField<CActConfig>)(dataList_)).CalculateSize((FieldCodec<CActConfig>)(_repeated_dataList_codec));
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
		public void MergeFrom(TbActConfig other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CActConfig>)(dataList_)).Add((IEnumerable<CActConfig>)(other.dataList_));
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
						num = ((num2 != (uint)(10)) ? 3 : 1);
						continue;
					case 1:
						((RepeatedField<CActConfig>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CActConfig>)(_repeated_dataList_codec));
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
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
