namespace Cfg.ReflectionCardShop
{
	public sealed class TbArenaShopConf : IMessage<TbArenaShopConf>, IMessage, IEquatable<TbArenaShopConf>, IDeepCloneable<TbArenaShopConf>, IBufferMessage
	{
		private static readonly MessageParser<TbArenaShopConf> _parser = new MessageParser<TbArenaShopConf>(() => new TbArenaShopConf());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CArenaShopConf> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<Cfg.ReflectionCardShop.CArenaShopConf>)(Cfg.ReflectionCardShop.CArenaShopConf.Parser));

		private readonly RepeatedField<CArenaShopConf> dataList_ = new RepeatedField<CArenaShopConf>();

		[DebuggerNonUserCode]
		public static MessageParser<TbArenaShopConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgReflectionCardShopReflection.Descriptor)).MessageTypes[7];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.ReflectionCardShop.TbArenaShopConf.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CArenaShopConf> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbArenaShopConf()
		{
		}

		[DebuggerNonUserCode]
		public TbArenaShopConf(TbArenaShopConf other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.ReflectionCardShop.CArenaShopConf>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbArenaShopConf Clone()
		{
			return new TbArenaShopConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.ReflectionCardShop.TbArenaShopConf)(this)).Equals((Cfg.ReflectionCardShop.TbArenaShopConf)(other as TbArenaShopConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbArenaShopConf other)
		{
			int num = ((other == null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = (((RepeatedField<Cfg.ReflectionCardShop.CArenaShopConf>)(dataList_)).Equals((RepeatedField<Cfg.ReflectionCardShop.CArenaShopConf>)(other.dataList_)) ? 4 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 1:
					num = ((other == this) ? 5 : 3);
					break;
				case 5:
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
					num2 = ExprUtility.Xor((num2), (dataList_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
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
					((RepeatedField<Cfg.ReflectionCardShop.CArenaShopConf>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.ReflectionCardShop.CArenaShopConf>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.ReflectionCardShop.CArenaShopConf>)(dataList_)).CalculateSize((FieldCodec<Cfg.ReflectionCardShop.CArenaShopConf>)(_repeated_dataList_codec))));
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
		public void MergeFrom(TbArenaShopConf other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.ReflectionCardShop.CArenaShopConf>)(dataList_)).Add((IEnumerable<Cfg.ReflectionCardShop.CArenaShopConf>)(other.dataList_));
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
					case 2:
						((RepeatedField<Cfg.ReflectionCardShop.CArenaShopConf>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.ReflectionCardShop.CArenaShopConf>)(_repeated_dataList_codec));
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 0 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
