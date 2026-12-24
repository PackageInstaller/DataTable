namespace Cfg.Numeric
{
	public sealed class TbCharacterNumeric : IMessage<TbCharacterNumeric>, IMessage, IEquatable<TbCharacterNumeric>, IDeepCloneable<TbCharacterNumeric>, IBufferMessage
	{
		private static readonly MessageParser<TbCharacterNumeric> _parser = new MessageParser<TbCharacterNumeric>(() => new TbCharacterNumeric());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCharacterNumeric> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Numeric.CCharacterNumeric>)(Cfg.Numeric.CCharacterNumeric.Parser));

		private readonly RepeatedField<CCharacterNumeric> dataList_ = new RepeatedField<CCharacterNumeric>();

		[DebuggerNonUserCode]
		public static MessageParser<TbCharacterNumeric> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgNumericReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Numeric.TbCharacterNumeric.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCharacterNumeric> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbCharacterNumeric()
		{
		}

		[DebuggerNonUserCode]
		public TbCharacterNumeric(TbCharacterNumeric other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Numeric.CCharacterNumeric>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbCharacterNumeric Clone()
		{
			return new TbCharacterNumeric(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Numeric.TbCharacterNumeric)(this)).Equals((Cfg.Numeric.TbCharacterNumeric)(other as TbCharacterNumeric));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbCharacterNumeric other)
		{
			int num = ((other != null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((other != this) ? 0 : 4);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = (((RepeatedField<Cfg.Numeric.CCharacterNumeric>)(dataList_)).Equals((RepeatedField<Cfg.Numeric.CCharacterNumeric>)(other.dataList_)) ? 5 : 3);
					break;
				case 4:
					return (byte)(1) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 = ExprUtility.Xor((num2), (dataList_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_006d;
					}
					break;
				}
				break;
				IL_006d:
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
					((RepeatedField<Cfg.Numeric.CCharacterNumeric>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Numeric.CCharacterNumeric>)(_repeated_dataList_codec));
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
				default:
					num2 = 0;
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Numeric.CCharacterNumeric>)(dataList_)).CalculateSize((FieldCodec<Cfg.Numeric.CCharacterNumeric>)(_repeated_dataList_codec))));
					if (_unknownFields != null)
					{
						goto IL_006a;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_006a:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbCharacterNumeric other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Numeric.CCharacterNumeric>)(dataList_)).Add((IEnumerable<Cfg.Numeric.CCharacterNumeric>)(other.dataList_));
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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 3:
						((RepeatedField<Cfg.Numeric.CCharacterNumeric>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Numeric.CCharacterNumeric>)(_repeated_dataList_codec));
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					default:
						num = ((num2 == (uint)(10)) ? 3 : 2);
						continue;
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
