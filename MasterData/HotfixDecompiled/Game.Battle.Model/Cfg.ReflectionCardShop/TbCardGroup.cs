namespace Cfg.ReflectionCardShop
{
	public sealed class TbCardGroup : IMessage<TbCardGroup>, IMessage, IEquatable<TbCardGroup>, IDeepCloneable<TbCardGroup>, IBufferMessage
	{
		private static readonly MessageParser<TbCardGroup> _parser = new MessageParser<TbCardGroup>(() => new TbCardGroup());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCardGroup> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.ReflectionCardShop.CCardGroup>)(Cfg.ReflectionCardShop.CCardGroup.Parser));

		private readonly RepeatedField<CCardGroup> dataList_ = new RepeatedField<CCardGroup>();

		[DebuggerNonUserCode]
		public static MessageParser<TbCardGroup> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgReflectionCardShopReflection.Descriptor)).MessageTypes[8];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.ReflectionCardShop.TbCardGroup.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCardGroup> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbCardGroup()
		{
		}

		[DebuggerNonUserCode]
		public TbCardGroup(TbCardGroup other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.ReflectionCardShop.CCardGroup>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbCardGroup Clone()
		{
			return new TbCardGroup(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.ReflectionCardShop.TbCardGroup)(this)).Equals((Cfg.ReflectionCardShop.TbCardGroup)(other as TbCardGroup));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbCardGroup other)
		{
			int num = ((other != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = (((RepeatedField<Cfg.ReflectionCardShop.CCardGroup>)(dataList_)).Equals((RepeatedField<Cfg.ReflectionCardShop.CCardGroup>)(other.dataList_)) ? 1 : 5);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((other == this) ? 2 : 4);
					break;
				case 2:
					return (byte)(1) != 0;
				default:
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
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					num2 = ExprUtility.Xor((num2), (dataList_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_001e;
					}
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
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				((RepeatedField<Cfg.ReflectionCardShop.CCardGroup>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.ReflectionCardShop.CCardGroup>)(_repeated_dataList_codec));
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
					num2 = 0;
					num2 += ((RepeatedField<Cfg.ReflectionCardShop.CCardGroup>)(dataList_)).CalculateSize((FieldCodec<Cfg.ReflectionCardShop.CCardGroup>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_001e;
					}
					break;
				}
				break;
				IL_001e:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbCardGroup other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.ReflectionCardShop.CCardGroup>)(dataList_)).Add((IEnumerable<Cfg.ReflectionCardShop.CCardGroup>)(other.dataList_));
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
					case 0:
						((RepeatedField<Cfg.ReflectionCardShop.CCardGroup>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.ReflectionCardShop.CCardGroup>)(_repeated_dataList_codec));
						break;
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 0 : 3);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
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
