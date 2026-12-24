namespace Cfg.Actbless
{
	public sealed class TbVtuberInitBless : IMessage<TbVtuberInitBless>, IMessage, IEquatable<TbVtuberInitBless>, IDeepCloneable<TbVtuberInitBless>, IBufferMessage
	{
		private static readonly MessageParser<TbVtuberInitBless> _parser = new MessageParser<TbVtuberInitBless>(() => new TbVtuberInitBless());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CVtuberInitBless> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CVtuberInitBless>)(CVtuberInitBless.Parser));

		private readonly RepeatedField<CVtuberInitBless> dataList_ = new RepeatedField<CVtuberInitBless>();

		[DebuggerNonUserCode]
		public static MessageParser<TbVtuberInitBless> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgActblessReflection.Descriptor)).MessageTypes[11];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbVtuberInitBless.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CVtuberInitBless> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbVtuberInitBless()
		{
		}

		[DebuggerNonUserCode]
		public TbVtuberInitBless(TbVtuberInitBless other)
			: this()
		{
			dataList_ = ((RepeatedField<CVtuberInitBless>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbVtuberInitBless Clone()
		{
			return new TbVtuberInitBless(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbVtuberInitBless)(this)).Equals((TbVtuberInitBless)(other as TbVtuberInitBless));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbVtuberInitBless other)
		{
			int num = ((other == null) ? 3 : 2);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((!((RepeatedField<CVtuberInitBless>)(dataList_)).Equals((RepeatedField<CVtuberInitBless>)(other.dataList_))) ? 0 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((other != this) ? 5 : 4);
					break;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
					num2 = 1;
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0042;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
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
					((RepeatedField<CVtuberInitBless>)(dataList_)).WriteTo(ref output, (FieldCodec<CVtuberInitBless>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<CVtuberInitBless>)(dataList_)).CalculateSize((FieldCodec<CVtuberInitBless>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0055;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				}
				break;
				IL_0055:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbVtuberInitBless other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CVtuberInitBless>)(dataList_)).Add((IEnumerable<CVtuberInitBless>)(other.dataList_));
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
					default:
						num = ((num2 != (uint)(10)) ? 0 : 1);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((RepeatedField<CVtuberInitBless>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CVtuberInitBless>)(_repeated_dataList_codec));
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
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
