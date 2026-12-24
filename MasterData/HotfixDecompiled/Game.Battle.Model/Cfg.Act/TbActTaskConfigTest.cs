namespace Cfg.Act
{
	public sealed class TbActTaskConfigTest : IMessage<TbActTaskConfigTest>, IMessage, IEquatable<TbActTaskConfigTest>, IDeepCloneable<TbActTaskConfigTest>, IBufferMessage
	{
		private static readonly MessageParser<TbActTaskConfigTest> _parser = new MessageParser<TbActTaskConfigTest>(() => new TbActTaskConfigTest());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CActTaskConfig> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CActTaskConfig>)(CActTaskConfig.Parser));

		private readonly RepeatedField<CActTaskConfig> dataList_ = new RepeatedField<CActTaskConfig>();

		[DebuggerNonUserCode]
		public static MessageParser<TbActTaskConfigTest> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgActReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbActTaskConfigTest.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CActTaskConfig> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbActTaskConfigTest()
		{
		}

		[DebuggerNonUserCode]
		public TbActTaskConfigTest(TbActTaskConfigTest other)
			: this()
		{
			dataList_ = ((RepeatedField<CActTaskConfig>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbActTaskConfigTest Clone()
		{
			return new TbActTaskConfigTest(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbActTaskConfigTest)(this)).Equals((TbActTaskConfigTest)(other as TbActTaskConfigTest));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbActTaskConfigTest other)
		{
			int num = ((other != null) ? 3 : 4);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = (((RepeatedField<CActTaskConfig>)(dataList_)).Equals((RepeatedField<CActTaskConfig>)(other.dataList_)) ? 2 : 0);
					break;
				case 3:
					num = ((other == this) ? 5 : 1);
					break;
				case 0:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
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
				default:
					num2 = 0;
					num2 = ExprUtility.Add((num2), (((RepeatedField<CActTaskConfig>)(dataList_)).CalculateSize((FieldCodec<CActTaskConfig>)(_repeated_dataList_codec))));
					if (_unknownFields != null)
					{
						goto IL_004d;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_004d:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbActTaskConfigTest other)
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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)(10)) ? 1 : 2);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 1:
						((RepeatedField<CActTaskConfig>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CActTaskConfig>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
