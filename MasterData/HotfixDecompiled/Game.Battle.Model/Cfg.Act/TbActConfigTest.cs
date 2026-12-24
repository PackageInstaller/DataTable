namespace Cfg.Act
{
	public sealed class TbActConfigTest : IMessage<TbActConfigTest>, IMessage, IEquatable<TbActConfigTest>, IDeepCloneable<TbActConfigTest>, IBufferMessage
	{
		private static readonly MessageParser<TbActConfigTest> _parser = new MessageParser<TbActConfigTest>(() => new TbActConfigTest());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CActConfig> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CActConfig>)(CActConfig.Parser));

		private readonly RepeatedField<CActConfig> dataList_ = new RepeatedField<CActConfig>();

		[DebuggerNonUserCode]
		public static MessageParser<TbActConfigTest> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgActReflection.Descriptor)).MessageTypes[4];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbActConfigTest.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CActConfig> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbActConfigTest()
		{
		}

		[DebuggerNonUserCode]
		public TbActConfigTest(TbActConfigTest other)
			: this()
		{
			dataList_ = ((RepeatedField<CActConfig>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbActConfigTest Clone()
		{
			return new TbActConfigTest(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbActConfigTest)(this)).Equals((TbActConfigTest)(other as TbActConfigTest));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbActConfigTest other)
		{
			int num = ((other == null) ? 3 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((other == this) ? 4 : 5);
					break;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					num = ((!((RepeatedField<CActConfig>)(dataList_)).Equals((RepeatedField<CActConfig>)(other.dataList_))) ? 0 : 1);
					break;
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
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_002e;
					}
					break;
				}
				break;
				IL_002e:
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
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 += ((RepeatedField<CActConfig>)(dataList_)).CalculateSize((FieldCodec<CActConfig>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0033;
					}
					break;
				}
				break;
				IL_0033:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbActConfigTest other)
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
					case 1:
						((RepeatedField<CActConfig>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CActConfig>)(_repeated_dataList_codec));
						break;
					default:
						num = ((num2 == (uint)(10)) ? 1 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}
