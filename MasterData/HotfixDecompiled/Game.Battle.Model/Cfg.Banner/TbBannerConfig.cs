namespace Cfg.Banner
{
	public sealed class TbBannerConfig : IMessage<TbBannerConfig>, IMessage, IEquatable<TbBannerConfig>, IDeepCloneable<TbBannerConfig>, IBufferMessage
	{
		private static readonly MessageParser<TbBannerConfig> _parser = new MessageParser<TbBannerConfig>(() => new TbBannerConfig());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CBannerConfig> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<CBannerConfig>)(CBannerConfig.Parser));

		private readonly RepeatedField<CBannerConfig> dataList_ = new RepeatedField<CBannerConfig>();

		[DebuggerNonUserCode]
		public static MessageParser<TbBannerConfig> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgBannerReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbBannerConfig.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CBannerConfig> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbBannerConfig()
		{
		}

		[DebuggerNonUserCode]
		public TbBannerConfig(TbBannerConfig other)
			: this()
		{
			dataList_ = ((RepeatedField<CBannerConfig>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbBannerConfig Clone()
		{
			return new TbBannerConfig(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbBannerConfig)(this)).Equals((TbBannerConfig)(other as TbBannerConfig));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbBannerConfig other)
		{
			int num = ((other == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					num = ((other == this) ? 1 : 5);
					break;
				case 5:
					num = ((!((RepeatedField<CBannerConfig>)(dataList_)).Equals((RepeatedField<CBannerConfig>)(other.dataList_))) ? 2 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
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
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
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
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				((RepeatedField<CBannerConfig>)(dataList_)).WriteTo(ref output, (FieldCodec<CBannerConfig>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<CBannerConfig>)(dataList_)).CalculateSize((FieldCodec<CBannerConfig>)(_repeated_dataList_codec));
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
		public void MergeFrom(TbBannerConfig other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CBannerConfig>)(dataList_)).Add((IEnumerable<CBannerConfig>)(other.dataList_));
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
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((RepeatedField<CBannerConfig>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CBannerConfig>)(_repeated_dataList_codec));
						break;
					default:
						num = ((num2 == (uint)(10)) ? 1 : 3);
						continue;
					case 0:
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
