namespace Cfg.ReflectionCardShop
{
	public sealed class TbCultivationShopRule : IMessage<TbCultivationShopRule>, IMessage, IEquatable<TbCultivationShopRule>, IDeepCloneable<TbCultivationShopRule>, IBufferMessage
	{
		private static readonly MessageParser<TbCultivationShopRule> _parser = new MessageParser<TbCultivationShopRule>(() => new TbCultivationShopRule());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCultivationShopRule> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.ReflectionCardShop.CCultivationShopRule>)(Cfg.ReflectionCardShop.CCultivationShopRule.Parser));

		private readonly RepeatedField<CCultivationShopRule> dataList_ = new RepeatedField<CCultivationShopRule>();

		[DebuggerNonUserCode]
		public static MessageParser<TbCultivationShopRule> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgReflectionCardShopReflection.Descriptor)).MessageTypes[9];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.ReflectionCardShop.TbCultivationShopRule.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCultivationShopRule> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbCultivationShopRule()
		{
		}

		[DebuggerNonUserCode]
		public TbCultivationShopRule(TbCultivationShopRule other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.ReflectionCardShop.CCultivationShopRule>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbCultivationShopRule Clone()
		{
			return new TbCultivationShopRule(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.ReflectionCardShop.TbCultivationShopRule)(this)).Equals((Cfg.ReflectionCardShop.TbCultivationShopRule)(other as TbCultivationShopRule));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbCultivationShopRule other)
		{
			int num = ((other == null) ? 4 : 5);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!((RepeatedField<Cfg.ReflectionCardShop.CCultivationShopRule>)(dataList_)).Equals((RepeatedField<Cfg.ReflectionCardShop.CCultivationShopRule>)(other.dataList_))) ? 3 : 2);
					break;
				case 0:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((other == this) ? 0 : 1);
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
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					num2 = ExprUtility.Xor((num2), (dataList_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_005b;
					}
					break;
				}
				break;
				IL_005b:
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
					((RepeatedField<Cfg.ReflectionCardShop.CCultivationShopRule>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.ReflectionCardShop.CCultivationShopRule>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.ReflectionCardShop.CCultivationShopRule>)(dataList_)).CalculateSize((FieldCodec<Cfg.ReflectionCardShop.CCultivationShopRule>)(_repeated_dataList_codec))));
					if (_unknownFields != null)
					{
						goto IL_006a;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_006a:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbCultivationShopRule other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.ReflectionCardShop.CCultivationShopRule>)(dataList_)).Add((IEnumerable<Cfg.ReflectionCardShop.CCultivationShopRule>)(other.dataList_));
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
					case 3:
						((RepeatedField<Cfg.ReflectionCardShop.CCultivationShopRule>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.ReflectionCardShop.CCultivationShopRule>)(_repeated_dataList_codec));
						break;
					default:
						num = ((num2 != (uint)(10)) ? 1 : 3);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
