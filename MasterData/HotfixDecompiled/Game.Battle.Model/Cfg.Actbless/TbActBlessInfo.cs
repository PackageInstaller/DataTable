namespace Cfg.Actbless
{
	public sealed class TbActBlessInfo : IMessage<TbActBlessInfo>, IMessage, IEquatable<TbActBlessInfo>, IDeepCloneable<TbActBlessInfo>, IBufferMessage
	{
		private static readonly MessageParser<TbActBlessInfo> _parser = new MessageParser<TbActBlessInfo>(() => new TbActBlessInfo());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CActBlessInfo> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CActBlessInfo>)(CActBlessInfo.Parser));

		private readonly RepeatedField<CActBlessInfo> dataList_ = new RepeatedField<CActBlessInfo>();

		[DebuggerNonUserCode]
		public static MessageParser<TbActBlessInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgActblessReflection.Descriptor)).MessageTypes[9];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbActBlessInfo.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CActBlessInfo> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbActBlessInfo()
		{
		}

		[DebuggerNonUserCode]
		public TbActBlessInfo(TbActBlessInfo other)
			: this()
		{
			dataList_ = ((RepeatedField<CActBlessInfo>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbActBlessInfo Clone()
		{
			return new TbActBlessInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbActBlessInfo)(this)).Equals((TbActBlessInfo)(other as TbActBlessInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbActBlessInfo other)
		{
			int num = ((other == null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(1) != 0;
				case 5:
					num = (((RepeatedField<CActBlessInfo>)(dataList_)).Equals((RepeatedField<CActBlessInfo>)(other.dataList_)) ? 1 : 3);
					break;
				case 3:
					return (byte)(0) != 0;
				case 0:
					num = ((other == this) ? 4 : 5);
					break;
				default:
					return (byte)(0) != 0;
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 = ExprUtility.Xor((num2), (dataList_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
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
				default:
					((RepeatedField<CActBlessInfo>)(dataList_)).WriteTo(ref output, (FieldCodec<CActBlessInfo>)(_repeated_dataList_codec));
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
					num2 = 0;
					num2 = ExprUtility.Add((num2), (((RepeatedField<CActBlessInfo>)(dataList_)).CalculateSize((FieldCodec<CActBlessInfo>)(_repeated_dataList_codec))));
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_0016:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbActBlessInfo other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CActBlessInfo>)(dataList_)).Add((IEnumerable<CActBlessInfo>)(other.dataList_));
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
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 2 : 0);
						continue;
					case 0:
						((RepeatedField<CActBlessInfo>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CActBlessInfo>)(_repeated_dataList_codec));
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
