namespace Cfg.ReflectionCardShop
{
	public sealed class TbArenaShopCardConf : IMessage<TbArenaShopCardConf>, IMessage, IEquatable<TbArenaShopCardConf>, IDeepCloneable<TbArenaShopCardConf>, IBufferMessage
	{
		private static readonly MessageParser<TbArenaShopCardConf> _parser = new MessageParser<TbArenaShopCardConf>(() => new TbArenaShopCardConf());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CArenaShopCardConf> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<Cfg.ReflectionCardShop.CArenaShopCardConf>)(Cfg.ReflectionCardShop.CArenaShopCardConf.Parser));

		private readonly RepeatedField<CArenaShopCardConf> dataList_ = new RepeatedField<CArenaShopCardConf>();

		[DebuggerNonUserCode]
		public static MessageParser<TbArenaShopCardConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgReflectionCardShopReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.ReflectionCardShop.TbArenaShopCardConf.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CArenaShopCardConf> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbArenaShopCardConf()
		{
		}

		[DebuggerNonUserCode]
		public TbArenaShopCardConf(TbArenaShopCardConf other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.ReflectionCardShop.CArenaShopCardConf>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbArenaShopCardConf Clone()
		{
			return new TbArenaShopCardConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.ReflectionCardShop.TbArenaShopCardConf)(this)).Equals((Cfg.ReflectionCardShop.TbArenaShopCardConf)(other as TbArenaShopCardConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbArenaShopCardConf other)
		{
			int num = ((other != null) ? 4 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					num = (((RepeatedField<Cfg.ReflectionCardShop.CArenaShopCardConf>)(dataList_)).Equals((RepeatedField<Cfg.ReflectionCardShop.CArenaShopCardConf>)(other.dataList_)) ? 3 : 5);
					break;
				case 4:
					num = ((other != this) ? 1 : 2);
					break;
				case 5:
					return (byte)(0) != 0;
				case 3:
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
					((RepeatedField<Cfg.ReflectionCardShop.CArenaShopCardConf>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.ReflectionCardShop.CArenaShopCardConf>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<Cfg.ReflectionCardShop.CArenaShopCardConf>)(dataList_)).CalculateSize((FieldCodec<Cfg.ReflectionCardShop.CArenaShopCardConf>)(_repeated_dataList_codec));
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
		public void MergeFrom(TbArenaShopCardConf other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.ReflectionCardShop.CArenaShopCardConf>)(dataList_)).Add((IEnumerable<Cfg.ReflectionCardShop.CArenaShopCardConf>)(other.dataList_));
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
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					default:
						num = ((num2 != (uint)(10)) ? 2 : 0);
						continue;
					case 0:
						((RepeatedField<Cfg.ReflectionCardShop.CArenaShopCardConf>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.ReflectionCardShop.CArenaShopCardConf>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
