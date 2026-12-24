namespace Cfg.Board
{
	public sealed class TbBoard : IMessage<TbBoard>, IMessage, IEquatable<TbBoard>, IDeepCloneable<TbBoard>, IBufferMessage
	{
		private static readonly MessageParser<TbBoard> _parser = new MessageParser<TbBoard>(() => new TbBoard());

		private UnknownFieldSet _unknownFields;

		public const int DataListFieldNumber = 1;

		private static readonly FieldCodec<CBoard> _repeated_dataList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Board.CBoard>)(Cfg.Board.CBoard.Parser));

		private readonly RepeatedField<CBoard> dataList_ = new RepeatedField<CBoard>();

		[DebuggerNonUserCode]
		public static MessageParser<TbBoard> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgBoardReflection.Descriptor)).MessageTypes[0x7FE0CA88 ^ 2145438343];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Board.TbBoard.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<CBoard> DataList => dataList_;

		[DebuggerNonUserCode]
		public TbBoard()
		{
		}

		[DebuggerNonUserCode]
		public TbBoard(TbBoard other)
			: this()
		{
			dataList_ = ((RepeatedField<Cfg.Board.CBoard>)(other.dataList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TbBoard Clone()
		{
			return new TbBoard(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Board.TbBoard)(this)).Equals((Cfg.Board.TbBoard)(other as TbBoard));
		}

		[DebuggerNonUserCode]
		public bool Equals(TbBoard other)
		{
			int num = ((other != null) ? 5 : 2);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = (((RepeatedField<Cfg.Board.CBoard>)(dataList_)).Equals((RepeatedField<Cfg.Board.CBoard>)(other.dataList_)) ? 0 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				case 5:
					num = ((other != this) ? 4 : 3);
					break;
				case 3:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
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
						goto IL_0016;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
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
				default:
					((RepeatedField<Cfg.Board.CBoard>)(dataList_)).WriteTo(ref output, (FieldCodec<Cfg.Board.CBoard>)(_repeated_dataList_codec));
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
					num2 += ((RepeatedField<Cfg.Board.CBoard>)(dataList_)).CalculateSize((FieldCodec<Cfg.Board.CBoard>)(_repeated_dataList_codec));
					if (_unknownFields != null)
					{
						goto IL_004c;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_004c:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TbBoard other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<Cfg.Board.CBoard>)(dataList_)).Add((IEnumerable<Cfg.Board.CBoard>)(other.dataList_));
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
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 0 : 2);
						continue;
					case 2:
						((RepeatedField<Cfg.Board.CBoard>)(dataList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Board.CBoard>)(_repeated_dataList_codec));
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
