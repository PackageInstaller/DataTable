namespace Cfg.Banner
{
	public sealed class TbBannerCONST : IMessage<TbBannerCONST>, IMessage, IEquatable<TbBannerCONST>, IDeepCloneable<TbBannerCONST>, IBufferMessage
	{
		private static readonly MessageParser<TbBannerCONST> _parser = new MessageParser<TbBannerCONST>(() => new TbBannerCONST());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CBannerCONST> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Banner.CBannerCONST>)(Cfg.Banner.CBannerCONST.Parser));

		private readonly RepeatedField<CBannerCONST> dataList_ = new RepeatedField<CBannerCONST>();

		[DebuggerNonUserCode]
		public static MessageParser<TbBannerCONST> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgBannerReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Banner.TbBannerCONST.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CBannerCONST> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbBannerCONST()
		{
		}

		[DebuggerNonUserCode]
		public TbBannerCONST(TbBannerCONST other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Banner.CBannerCONST>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbBannerCONST Clone()
		{
			return new TbBannerCONST(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Banner.TbBannerCONST)(this)).Equals((Cfg.Banner.TbBannerCONST)(other as TbBannerCONST));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbBannerCONST other)
		{
			int num = ((other == null) ? 4 : 5);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(1) != 0;
				case 1:
					num = (((RepeatedField<Cfg.Banner.CBannerCONST>)(dataList_)).Equals((RepeatedField<Cfg.Banner.CBannerCONST>)(other.dataList_)) ? 2 : 3);
					break;
				case 5:
					num = ((other != this) ? 1 : 0);
					break;
				case 3:
					return (byte)(0) != 0;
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
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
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
				case 0:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				((RepeatedField<Cfg.Banner.CBannerCONST>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Banner.CBannerCONST>)(_repeated_dataList_codec));
				if (_unknownFields != null)
				{
					num = 0;
					continue;
				}
				return;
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
					num2 += ((RepeatedField<Cfg.Banner.CBannerCONST>)(dataList_)).CalculateSize((FieldCodec<Cfg.Banner.CBannerCONST>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0044;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_0044:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbBannerCONST other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Banner.CBannerCONST>)(dataList_)).Add((IEnumerable<Cfg.Banner.CBannerCONST>)(other.dataList_));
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
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 0:
						((RepeatedField<Cfg.Banner.CBannerCONST>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Banner.CBannerCONST>)(_repeated_dataList_codec));
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)(10)) ? 1 : 0);
						continue;
					}
					break;
				}
			}
		}
	}
}
