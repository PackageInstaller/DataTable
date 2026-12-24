namespace Cfg.Cultivation
{
	public sealed class TbCultivationScheduleDifficulty : IMessage<TbCultivationScheduleDifficulty>, IMessage, IEquatable<TbCultivationScheduleDifficulty>, IDeepCloneable<TbCultivationScheduleDifficulty>, IBufferMessage
	{
		private static readonly MessageParser<TbCultivationScheduleDifficulty> _parser = new MessageParser<TbCultivationScheduleDifficulty>(() => new TbCultivationScheduleDifficulty());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCultivationScheduleDifficulty> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<Cfg.Cultivation.CCultivationScheduleDifficulty>)(Cfg.Cultivation.CCultivationScheduleDifficulty.Parser));

		private readonly RepeatedField<CCultivationScheduleDifficulty> dataList_ = new RepeatedField<CCultivationScheduleDifficulty>();

		[DebuggerNonUserCode]
		public static MessageParser<TbCultivationScheduleDifficulty> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[102];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.TbCultivationScheduleDifficulty.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCultivationScheduleDifficulty> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbCultivationScheduleDifficulty()
		{
		}

		[DebuggerNonUserCode]
		public TbCultivationScheduleDifficulty(TbCultivationScheduleDifficulty other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Cultivation.CCultivationScheduleDifficulty>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbCultivationScheduleDifficulty Clone()
		{
			return new TbCultivationScheduleDifficulty(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.TbCultivationScheduleDifficulty)(this)).Equals((Cfg.Cultivation.TbCultivationScheduleDifficulty)(other as TbCultivationScheduleDifficulty));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbCultivationScheduleDifficulty other)
		{
			int num = ((other != null) ? 0 : 4);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((other != this) ? 5 : 3);
					break;
				case 5:
					num = ((!((RepeatedField<Cfg.Cultivation.CCultivationScheduleDifficulty>)(dataList_)).Equals((RepeatedField<Cfg.Cultivation.CCultivationScheduleDifficulty>)(other.dataList_))) ? 2 : 1);
					break;
				case 3:
					return (byte)(1) != 0;
				case 2:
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
					((RepeatedField<Cfg.Cultivation.CCultivationScheduleDifficulty>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Cultivation.CCultivationScheduleDifficulty>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<Cfg.Cultivation.CCultivationScheduleDifficulty>)(dataList_)).CalculateSize((FieldCodec<Cfg.Cultivation.CCultivationScheduleDifficulty>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				}
				break;
				IL_0016:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbCultivationScheduleDifficulty other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Cultivation.CCultivationScheduleDifficulty>)(dataList_)).Add((IEnumerable<Cfg.Cultivation.CCultivationScheduleDifficulty>)(other.dataList_));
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
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 2 : 0);
						continue;
					case 0:
						((RepeatedField<Cfg.Cultivation.CCultivationScheduleDifficulty>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Cultivation.CCultivationScheduleDifficulty>)(_repeated_dataList_codec));
						break;
					}
					break;
				}
			}
		}
	}
}
