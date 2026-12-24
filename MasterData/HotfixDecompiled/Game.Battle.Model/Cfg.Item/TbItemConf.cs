namespace Cfg.Item
{
	public sealed class TbItemConf : IMessage<TbItemConf>, IMessage, IEquatable<TbItemConf>, IDeepCloneable<TbItemConf>, IBufferMessage
	{
		private static readonly MessageParser<TbItemConf> _parser = new MessageParser<TbItemConf>(() => new TbItemConf());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CItemConf> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<Cfg.Item.CItemConf>)(Cfg.Item.CItemConf.Parser));

		private readonly RepeatedField<CItemConf> dataList_ = new RepeatedField<CItemConf>();

		[DebuggerNonUserCode]
		public static MessageParser<TbItemConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgItemReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Item.TbItemConf.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CItemConf> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbItemConf()
		{
		}

		[DebuggerNonUserCode]
		public TbItemConf(TbItemConf other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Item.CItemConf>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbItemConf Clone()
		{
			return new TbItemConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Item.TbItemConf)(this)).Equals((Cfg.Item.TbItemConf)(other as TbItemConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbItemConf other)
		{
			int num = ((other == null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(1) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((other == this) ? 5 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					num = (((RepeatedField<Cfg.Item.CItemConf>)(dataList_)).Equals((RepeatedField<Cfg.Item.CItemConf>)(other.dataList_)) ? 4 : 2);
					break;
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
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					num2 = ExprUtility.Xor((num2), (dataList_.GetHashCode()));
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
				((RepeatedField<Cfg.Item.CItemConf>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Item.CItemConf>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Item.CItemConf>)(dataList_)).CalculateSize((FieldCodec<Cfg.Item.CItemConf>)(_repeated_dataList_codec))));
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
		public void MergeFrom(TbItemConf other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Item.CItemConf>)(dataList_)).Add((IEnumerable<Cfg.Item.CItemConf>)(other.dataList_));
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
						num = 1;
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((RepeatedField<Cfg.Item.CItemConf>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Item.CItemConf>)(_repeated_dataList_codec));
						break;
					default:
						num = ((num2 != (uint)(10)) ? 3 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
