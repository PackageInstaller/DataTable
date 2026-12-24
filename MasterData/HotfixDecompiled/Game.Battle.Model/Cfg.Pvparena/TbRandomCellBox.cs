namespace Cfg.Pvparena
{
	public sealed class TbRandomCellBox : IMessage<TbRandomCellBox>, IMessage, IEquatable<TbRandomCellBox>, IDeepCloneable<TbRandomCellBox>, IBufferMessage
	{
		private static readonly MessageParser<TbRandomCellBox> _parser = new MessageParser<TbRandomCellBox>(() => new TbRandomCellBox());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CRandomCellBox> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Pvparena.CRandomCellBox>)(Cfg.Pvparena.CRandomCellBox.Parser));

		private readonly RepeatedField<CRandomCellBox> dataList_ = new RepeatedField<CRandomCellBox>();

		[DebuggerNonUserCode]
		public static MessageParser<TbRandomCellBox> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPvparenaReflection.Descriptor)).MessageTypes[12];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Pvparena.TbRandomCellBox.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CRandomCellBox> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbRandomCellBox()
		{
		}

		[DebuggerNonUserCode]
		public TbRandomCellBox(TbRandomCellBox other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Pvparena.CRandomCellBox>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbRandomCellBox Clone()
		{
			return new TbRandomCellBox(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Pvparena.TbRandomCellBox)(this)).Equals((Cfg.Pvparena.TbRandomCellBox)(other as TbRandomCellBox));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbRandomCellBox other)
		{
			int num = ((other != null) ? 2 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 5:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((!((RepeatedField<Cfg.Pvparena.CRandomCellBox>)(dataList_)).Equals((RepeatedField<Cfg.Pvparena.CRandomCellBox>)(other.dataList_))) ? 1 : 4);
					break;
				case 2:
					num = ((other != this) ? 3 : 5);
					break;
				case 4:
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
					num2 = 1;
					num2 ^= dataList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_003a;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_003a:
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
					((RepeatedField<Cfg.Pvparena.CRandomCellBox>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Pvparena.CRandomCellBox>)(_repeated_dataList_codec));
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
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Pvparena.CRandomCellBox>)(dataList_)).CalculateSize((FieldCodec<Cfg.Pvparena.CRandomCellBox>)(_repeated_dataList_codec))));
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
		public void MergeFrom(TbRandomCellBox other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Pvparena.CRandomCellBox>)(dataList_)).Add((IEnumerable<Cfg.Pvparena.CRandomCellBox>)(other.dataList_));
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
						((RepeatedField<Cfg.Pvparena.CRandomCellBox>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Pvparena.CRandomCellBox>)(_repeated_dataList_codec));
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
