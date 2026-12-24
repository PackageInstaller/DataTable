namespace Cfg.Cultivation
{
	public sealed class TbCultivationCONST : IMessage<TbCultivationCONST>, IMessage, IEquatable<TbCultivationCONST>, IDeepCloneable<TbCultivationCONST>, IBufferMessage
	{
		private static readonly MessageParser<TbCultivationCONST> _parser = new MessageParser<TbCultivationCONST>(() => new TbCultivationCONST());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCultivationCONST> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Cultivation.CCultivationCONST>)(Cfg.Cultivation.CCultivationCONST.Parser));

		private readonly RepeatedField<CCultivationCONST> dataList_ = new RepeatedField<CCultivationCONST>();

		[DebuggerNonUserCode]
		public static MessageParser<TbCultivationCONST> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[88];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.TbCultivationCONST.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCultivationCONST> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbCultivationCONST()
		{
		}

		[DebuggerNonUserCode]
		public TbCultivationCONST(TbCultivationCONST other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Cultivation.CCultivationCONST>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbCultivationCONST Clone()
		{
			return new TbCultivationCONST(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.TbCultivationCONST)(this)).Equals((Cfg.Cultivation.TbCultivationCONST)(other as TbCultivationCONST));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbCultivationCONST other)
		{
			int num = ((other != null) ? 3 : 2);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((other != this) ? 1 : 5);
					break;
				case 4:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((!((RepeatedField<Cfg.Cultivation.CCultivationCONST>)(dataList_)).Equals((RepeatedField<Cfg.Cultivation.CCultivationCONST>)(other.dataList_))) ? 4 : 0);
					break;
				case 5:
					return (byte)(1) != 0;
				case 0:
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_005b;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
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
					((RepeatedField<Cfg.Cultivation.CCultivationCONST>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Cultivation.CCultivationCONST>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Cultivation.CCultivationCONST>)(dataList_)).CalculateSize((FieldCodec<Cfg.Cultivation.CCultivationCONST>)(_repeated_dataList_codec))));
					if (_unknownFields != null)
					{
						goto IL_0073;
					}
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				}
				break;
				IL_0073:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbCultivationCONST other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Cultivation.CCultivationCONST>)(dataList_)).Add((IEnumerable<Cfg.Cultivation.CCultivationCONST>)(other.dataList_));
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
					default:
						num = ((num2 != (uint)(10)) ? 1 : 3);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((RepeatedField<Cfg.Cultivation.CCultivationCONST>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Cultivation.CCultivationCONST>)(_repeated_dataList_codec));
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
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
