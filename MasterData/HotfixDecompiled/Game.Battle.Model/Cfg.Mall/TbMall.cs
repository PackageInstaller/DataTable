namespace Cfg.Mall
{
	public sealed class TbMall : IMessage<TbMall>, IMessage, IEquatable<TbMall>, IDeepCloneable<TbMall>, IBufferMessage
	{
		private static readonly MessageParser<TbMall> _parser = new MessageParser<TbMall>(() => new TbMall());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CMall> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CMall>)(CMall.Parser));

		private readonly RepeatedField<CMall> dataList_ = new RepeatedField<CMall>();

		[DebuggerNonUserCode]
		public static MessageParser<TbMall> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgMallReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-2097817526), (-2097817525))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbMall.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CMall> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbMall()
		{
		}

		[DebuggerNonUserCode]
		public TbMall(TbMall other)
			: this()
		{
			dataList_ = ((RepeatedField<CMall>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbMall Clone()
		{
			return new TbMall(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbMall)(this)).Equals((TbMall)(other as TbMall));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbMall other)
		{
			int num = ((other != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((other == this) ? 2 : 1);
					break;
				case 1:
					num = ((!((RepeatedField<CMall>)(dataList_)).Equals((RepeatedField<CMall>)(other.dataList_))) ? 5 : 4);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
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
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_004b;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				}
				break;
				IL_004b:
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
					((RepeatedField<CMall>)(dataList_)).WriteTo(ref output, (FieldCodec<CMall>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Add((num2), (((RepeatedField<CMall>)(dataList_)).CalculateSize((FieldCodec<CMall>)(_repeated_dataList_codec))));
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
		public void MergeFrom(TbMall other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CMall>)(dataList_)).Add((IEnumerable<CMall>)(other.dataList_));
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
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 2:
						((RepeatedField<CMall>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CMall>)(_repeated_dataList_codec));
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)(10)) ? 0 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
