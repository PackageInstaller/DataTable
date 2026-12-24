namespace Cfg.Chessbagconf
{
	public sealed class TbChessBagConf : IMessage<TbChessBagConf>, IMessage, IEquatable<TbChessBagConf>, IDeepCloneable<TbChessBagConf>, IBufferMessage
	{
		private static readonly MessageParser<TbChessBagConf> _parser = new MessageParser<TbChessBagConf>(() => new TbChessBagConf());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CChessBagConf> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<Cfg.Chessbagconf.CChessBagConf>)(Cfg.Chessbagconf.CChessBagConf.Parser));

		private readonly RepeatedField<CChessBagConf> dataList_ = new RepeatedField<CChessBagConf>();

		[DebuggerNonUserCode]
		public static MessageParser<TbChessBagConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgChessbagconfReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Chessbagconf.TbChessBagConf.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CChessBagConf> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbChessBagConf()
		{
		}

		[DebuggerNonUserCode]
		public TbChessBagConf(TbChessBagConf other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Chessbagconf.CChessBagConf>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbChessBagConf Clone()
		{
			return new TbChessBagConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Chessbagconf.TbChessBagConf)(this)).Equals((Cfg.Chessbagconf.TbChessBagConf)(other as TbChessBagConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbChessBagConf other)
		{
			int num = ((other != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 4:
					num = (((RepeatedField<Cfg.Chessbagconf.CChessBagConf>)(dataList_)).Equals((RepeatedField<Cfg.Chessbagconf.CChessBagConf>)(other.dataList_)) ? 2 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				case 3:
					num = ((other != this) ? 4 : 5);
					break;
				case 5:
					return (byte)(1) != 0;
				case 2:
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
					num2 = ExprUtility.Xor((num2), (dataList_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_001e;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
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
					((RepeatedField<Cfg.Chessbagconf.CChessBagConf>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Chessbagconf.CChessBagConf>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Chessbagconf.CChessBagConf>)(dataList_)).CalculateSize((FieldCodec<Cfg.Chessbagconf.CChessBagConf>)(_repeated_dataList_codec))));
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
		public void MergeFrom(TbChessBagConf other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Chessbagconf.CChessBagConf>)(dataList_)).Add((IEnumerable<Cfg.Chessbagconf.CChessBagConf>)(other.dataList_));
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
					default:
						num = ((num2 != (uint)(10)) ? 0 : 1);
						continue;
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
					case 1:
						((RepeatedField<Cfg.Chessbagconf.CChessBagConf>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Chessbagconf.CChessBagConf>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
