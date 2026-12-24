namespace Cfg.Energy
{
	public sealed class TbPurchaseConf : IMessage<TbPurchaseConf>, IMessage, IEquatable<TbPurchaseConf>, IDeepCloneable<TbPurchaseConf>, IBufferMessage
	{
		private static readonly MessageParser<TbPurchaseConf> _parser = new MessageParser<TbPurchaseConf>(() => new TbPurchaseConf());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CPurchaseConf> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CPurchaseConf>)(CPurchaseConf.Parser));

		private readonly RepeatedField<CPurchaseConf> dataList_ = new RepeatedField<CPurchaseConf>();

		[DebuggerNonUserCode]
		public static MessageParser<TbPurchaseConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgEnergyReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbPurchaseConf.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CPurchaseConf> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbPurchaseConf()
		{
		}

		[DebuggerNonUserCode]
		public TbPurchaseConf(TbPurchaseConf other)
			: this()
		{
			dataList_ = ((RepeatedField<CPurchaseConf>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbPurchaseConf Clone()
		{
			return new TbPurchaseConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbPurchaseConf)(this)).Equals((TbPurchaseConf)(other as TbPurchaseConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbPurchaseConf other)
		{
			int num = ((other == null) ? 5 : 4);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 4:
					num = ((other != this) ? 3 : 1);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = (((RepeatedField<CPurchaseConf>)(dataList_)).Equals((RepeatedField<CPurchaseConf>)(other.dataList_)) ? 0 : 2);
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
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_003a;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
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
				default:
					((RepeatedField<CPurchaseConf>)(dataList_)).WriteTo(ref output, (FieldCodec<CPurchaseConf>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<CPurchaseConf>)(dataList_)).CalculateSize((FieldCodec<CPurchaseConf>)(_repeated_dataList_codec));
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
		public void MergeFrom(TbPurchaseConf other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CPurchaseConf>)(dataList_)).Add((IEnumerable<CPurchaseConf>)(other.dataList_));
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
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 2:
						((RepeatedField<CPurchaseConf>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CPurchaseConf>)(_repeated_dataList_codec));
						break;
					default:
						num = ((num2 != (uint)(10)) ? 1 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
