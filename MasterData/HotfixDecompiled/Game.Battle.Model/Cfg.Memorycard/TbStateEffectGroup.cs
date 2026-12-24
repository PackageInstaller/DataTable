namespace Cfg.Memorycard
{
	public sealed class TbStateEffectGroup : IMessage<TbStateEffectGroup>, IMessage, IEquatable<TbStateEffectGroup>, IDeepCloneable<TbStateEffectGroup>, IBufferMessage
	{
		private static readonly MessageParser<TbStateEffectGroup> _parser = new MessageParser<TbStateEffectGroup>(() => new TbStateEffectGroup());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CStateEffectGroup> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<CStateEffectGroup>)(CStateEffectGroup.Parser));

		private readonly RepeatedField<CStateEffectGroup> dataList_ = new RepeatedField<CStateEffectGroup>();

		[DebuggerNonUserCode]
		public static MessageParser<TbStateEffectGroup> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgMemorycardReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1698596379), (-1555418321))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbStateEffectGroup.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CStateEffectGroup> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbStateEffectGroup()
		{
		}

		[DebuggerNonUserCode]
		public TbStateEffectGroup(TbStateEffectGroup other)
			: this()
		{
			dataList_ = ((RepeatedField<CStateEffectGroup>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbStateEffectGroup Clone()
		{
			return new TbStateEffectGroup(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbStateEffectGroup)(this)).Equals((TbStateEffectGroup)(other as TbStateEffectGroup));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbStateEffectGroup other)
		{
			int num = ((other != null) ? 3 : 5);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 2:
					num = (((RepeatedField<CStateEffectGroup>)(dataList_)).Equals((RepeatedField<CStateEffectGroup>)(other.dataList_)) ? 0 : 4);
					break;
				case 1:
					return (byte)(1) != 0;
				case 3:
					num = ((other != this) ? 2 : 1);
					break;
				default:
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
				default:
					num2 = 1;
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_001e;
					}
					break;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_001e:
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
					((RepeatedField<CStateEffectGroup>)(dataList_)).WriteTo(ref output, (FieldCodec<CStateEffectGroup>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<CStateEffectGroup>)(dataList_)).CalculateSize((FieldCodec<CStateEffectGroup>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_001e;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_001e:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbStateEffectGroup other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CStateEffectGroup>)(dataList_)).Add((IEnumerable<CStateEffectGroup>)(other.dataList_));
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
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 1 : 0);
						continue;
					case 1:
						((RepeatedField<CStateEffectGroup>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CStateEffectGroup>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
