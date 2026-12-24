namespace Cfg.Act
{
	public sealed class TbActTaskConfig : IMessage<TbActTaskConfig>, IMessage, IEquatable<TbActTaskConfig>, IDeepCloneable<TbActTaskConfig>, IBufferMessage
	{
		private static readonly MessageParser<TbActTaskConfig> _parser = new MessageParser<TbActTaskConfig>(() => new TbActTaskConfig());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CActTaskConfig> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CActTaskConfig>)(CActTaskConfig.Parser));

		private readonly RepeatedField<CActTaskConfig> dataList_ = new RepeatedField<CActTaskConfig>();

		[DebuggerNonUserCode]
		public static MessageParser<TbActTaskConfig> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgActReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbActTaskConfig.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CActTaskConfig> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbActTaskConfig()
		{
		}

		[DebuggerNonUserCode]
		public TbActTaskConfig(TbActTaskConfig other)
			: this()
		{
			dataList_ = ((RepeatedField<CActTaskConfig>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbActTaskConfig Clone()
		{
			return new TbActTaskConfig(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbActTaskConfig)(this)).Equals((TbActTaskConfig)(other as TbActTaskConfig));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbActTaskConfig other)
		{
			int num = ((other != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((other != this) ? 2 : 5);
					break;
				case 5:
					return (byte)(1) != 0;
				case 2:
					num = (((RepeatedField<CActTaskConfig>)(dataList_)).Equals((RepeatedField<CActTaskConfig>)(other.dataList_)) ? 4 : 1);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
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
						goto IL_0052;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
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
				default:
					((RepeatedField<CActTaskConfig>)(dataList_)).WriteTo(ref output, (FieldCodec<CActTaskConfig>)(_repeated_dataList_codec));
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
					num2 = 0;
					num2 = ExprUtility.Add((num2), (((RepeatedField<CActTaskConfig>)(dataList_)).CalculateSize((FieldCodec<CActTaskConfig>)(_repeated_dataList_codec))));
					if (_unknownFields != null)
					{
						goto IL_006a;
					}
					break;
				}
				break;
				IL_006a:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbActTaskConfig other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CActTaskConfig>)(dataList_)).Add((IEnumerable<CActTaskConfig>)(other.dataList_));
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
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 3 : 1);
						continue;
					case 3:
						((RepeatedField<CActTaskConfig>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CActTaskConfig>)(_repeated_dataList_codec));
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					}
					break;
				}
			}
		}
	}
}
