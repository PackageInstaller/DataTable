namespace Cfg.Cultivation
{
	public sealed class TbRandomWeather : IMessage<TbRandomWeather>, IMessage, IEquatable<TbRandomWeather>, IDeepCloneable<TbRandomWeather>, IBufferMessage
	{
		private static readonly MessageParser<TbRandomWeather> _parser = new MessageParser<TbRandomWeather>(() => new TbRandomWeather());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CRandomWeather> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CRandomWeather>)(CRandomWeather.Parser));

		private readonly RepeatedField<CRandomWeather> dataList_ = new RepeatedField<CRandomWeather>();

		[DebuggerNonUserCode]
		public static MessageParser<TbRandomWeather> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[120];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbRandomWeather.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CRandomWeather> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbRandomWeather()
		{
		}

		[DebuggerNonUserCode]
		public TbRandomWeather(TbRandomWeather other)
			: this()
		{
			dataList_ = ((RepeatedField<CRandomWeather>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbRandomWeather Clone()
		{
			return new TbRandomWeather(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbRandomWeather)(this)).Equals((TbRandomWeather)(other as TbRandomWeather));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbRandomWeather other)
		{
			int num = ((other != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((other == this) ? 4 : 2);
					break;
				case 2:
					num = ((!((RepeatedField<CRandomWeather>)(dataList_)).Equals((RepeatedField<CRandomWeather>)(other.dataList_))) ? 5 : 1);
					break;
				case 4:
					return (byte)(1) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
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
				default:
					((RepeatedField<CRandomWeather>)(dataList_)).WriteTo(ref output, (FieldCodec<CRandomWeather>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 += ((RepeatedField<CRandomWeather>)(dataList_)).CalculateSize((FieldCodec<CRandomWeather>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_004d;
					}
					break;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_004d:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbRandomWeather other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CRandomWeather>)(dataList_)).Add((IEnumerable<CRandomWeather>)(other.dataList_));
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
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)(10)) ? 1 : 2);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 1:
						((RepeatedField<CRandomWeather>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CRandomWeather>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
