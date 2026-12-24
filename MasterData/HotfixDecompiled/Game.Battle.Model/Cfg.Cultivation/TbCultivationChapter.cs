namespace Cfg.Cultivation
{
	public sealed class TbCultivationChapter : IMessage<TbCultivationChapter>, IMessage, IEquatable<TbCultivationChapter>, IDeepCloneable<TbCultivationChapter>, IBufferMessage
	{
		private static readonly MessageParser<TbCultivationChapter> _parser = new MessageParser<TbCultivationChapter>(() => new TbCultivationChapter());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CCultivationChapter> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Cultivation.CCultivationChapter>)(Cfg.Cultivation.CCultivationChapter.Parser));

		private readonly RepeatedField<CCultivationChapter> dataList_ = new RepeatedField<CCultivationChapter>();

		[DebuggerNonUserCode]
		public static MessageParser<TbCultivationChapter> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[84];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.TbCultivationChapter.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CCultivationChapter> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbCultivationChapter()
		{
		}

		[DebuggerNonUserCode]
		public TbCultivationChapter(TbCultivationChapter other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Cultivation.CCultivationChapter>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbCultivationChapter Clone()
		{
			return new TbCultivationChapter(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.TbCultivationChapter)(this)).Equals((Cfg.Cultivation.TbCultivationChapter)(other as TbCultivationChapter));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbCultivationChapter other)
		{
			int num = ((other != null) ? 5 : 2);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((!((RepeatedField<Cfg.Cultivation.CCultivationChapter>)(dataList_)).Equals((RepeatedField<Cfg.Cultivation.CCultivationChapter>)(other.dataList_))) ? 1 : 0);
					break;
				case 3:
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((other != this) ? 4 : 3);
					break;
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
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 ^= dataList_.GetHashCode();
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
				case 0:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				((RepeatedField<Cfg.Cultivation.CCultivationChapter>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Cultivation.CCultivationChapter>)(_repeated_dataList_codec));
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
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					num2 += ((RepeatedField<Cfg.Cultivation.CCultivationChapter>)(dataList_)).CalculateSize((FieldCodec<Cfg.Cultivation.CCultivationChapter>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_0061;
					}
					break;
				}
				break;
				IL_0061:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbCultivationChapter other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Cultivation.CCultivationChapter>)(dataList_)).Add((IEnumerable<Cfg.Cultivation.CCultivationChapter>)(other.dataList_));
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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 != (uint)(10)) ? 2 : 3);
						continue;
					case 3:
						((RepeatedField<Cfg.Cultivation.CCultivationChapter>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Cultivation.CCultivationChapter>)(_repeated_dataList_codec));
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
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
