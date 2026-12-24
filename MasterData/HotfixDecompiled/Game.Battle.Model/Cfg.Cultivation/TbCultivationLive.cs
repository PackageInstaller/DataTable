namespace Cfg.Cultivation
{
	public sealed class TbCultivationLive : IMessage<TbCultivationLive>, IMessage, IEquatable<TbCultivationLive>, IDeepCloneable<TbCultivationLive>, IBufferMessage
	{
		private static readonly MessageParser<TbCultivationLive> _parser = new MessageParser<TbCultivationLive>(() => new TbCultivationLive());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCultivationLive> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<CCultivationLive>)(CCultivationLive.Parser));

		private readonly RepeatedField<CCultivationLive> dataList_ = new RepeatedField<CCultivationLive>();

		[DebuggerNonUserCode]
		public static MessageParser<TbCultivationLive> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[91];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TbCultivationLive.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCultivationLive> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbCultivationLive()
		{
		}

		[DebuggerNonUserCode]
		public TbCultivationLive(TbCultivationLive other)
			: this()
		{
			dataList_ = ((RepeatedField<CCultivationLive>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbCultivationLive Clone()
		{
			return new TbCultivationLive(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TbCultivationLive)(this)).Equals((TbCultivationLive)(other as TbCultivationLive));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbCultivationLive other)
		{
			int num = ((other != null) ? 3 : 2);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((other == this) ? 0 : 4);
					break;
				case 4:
					num = (((RepeatedField<CCultivationLive>)(dataList_)).Equals((RepeatedField<CCultivationLive>)(other.dataList_)) ? 1 : 5);
					break;
				case 0:
					return (byte)(1) != 0;
				case 5:
					return (byte)(0) != 0;
				case 1:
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
				((RepeatedField<CCultivationLive>)(dataList_)).WriteTo(ref output, (FieldCodec<CCultivationLive>)(_repeated_dataList_codec));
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
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					num2 = ExprUtility.Add((num2), (((RepeatedField<CCultivationLive>)(dataList_)).CalculateSize((FieldCodec<CCultivationLive>)(_repeated_dataList_codec))));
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
		public void MergeFrom(TbCultivationLive other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<CCultivationLive>)(dataList_)).Add((IEnumerable<CCultivationLive>)(other.dataList_));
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
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)(10)) ? 0 : 3);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 0:
						((RepeatedField<CCultivationLive>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<CCultivationLive>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
