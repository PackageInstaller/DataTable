namespace Cfg.Cultivation
{
	public sealed class TbWeather : IMessage<TbWeather>, IMessage, IEquatable<TbWeather>, IDeepCloneable<TbWeather>, IBufferMessage
	{
		private static readonly MessageParser<TbWeather> _parser = new MessageParser<TbWeather>(() => new TbWeather());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CWeather> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<Cfg.Cultivation.CWeather>)(Cfg.Cultivation.CWeather.Parser));

		private readonly RepeatedField<CWeather> dataList_ = new RepeatedField<CWeather>();

		[DebuggerNonUserCode]
		public static MessageParser<TbWeather> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[123];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.TbWeather.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CWeather> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbWeather()
		{
		}

		[DebuggerNonUserCode]
		public TbWeather(TbWeather other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Cultivation.CWeather>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbWeather Clone()
		{
			return new TbWeather(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.TbWeather)(this)).Equals((Cfg.Cultivation.TbWeather)(other as TbWeather));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbWeather other)
		{
			int num = ((other != null) ? 3 : 5);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((other == this) ? 0 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((!((RepeatedField<Cfg.Cultivation.CWeather>)(dataList_)).Equals((RepeatedField<Cfg.Cultivation.CWeather>)(other.dataList_))) ? 2 : 4);
					break;
				case 0:
					return (byte)(1) != 0;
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
					num2 = 1;
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0042;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				}
				break;
				IL_0042:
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
					((RepeatedField<Cfg.Cultivation.CWeather>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Cultivation.CWeather>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<Cfg.Cultivation.CWeather>)(dataList_)).CalculateSize((FieldCodec<Cfg.Cultivation.CWeather>)(_repeated_dataList_codec));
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
		public void MergeFrom(TbWeather other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Cultivation.CWeather>)(dataList_)).Add((IEnumerable<Cfg.Cultivation.CWeather>)(other.dataList_));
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
						num = ((num2 != (uint)(10)) ? 0 : 2);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 2:
						((RepeatedField<Cfg.Cultivation.CWeather>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Cultivation.CWeather>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
