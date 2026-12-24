namespace Cfg.Vtuberchallenge
{
	public sealed class CChessBoard : IMessage<CChessBoard>, IMessage, IEquatable<CChessBoard>, IDeepCloneable<CChessBoard>, IBufferMessage
	{
		private static readonly MessageParser<CChessBoard> _parser = new MessageParser<CChessBoard>(() => new CChessBoard());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private int iD_;

		public const int CellListFieldNumber = 2;

		private static readonly FieldCodec<Cell> _repeated_cellList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<Cfg.Vtuberchallenge.Cell>)(Cfg.Vtuberchallenge.Cell.Parser));

		private readonly RepeatedField<Cell> cellList_ = new RepeatedField<Cell>();

		[DebuggerNonUserCode]
		public static MessageParser<CChessBoard> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgVtuberchallengeReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Vtuberchallenge.CChessBoard.Descriptor;

		[DebuggerNonUserCode]
		public int ID
		{
			get
			{
				return iD_;
			}
			set
			{
				iD_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<Cell> CellList => cellList_;

		[DebuggerNonUserCode]
		public CChessBoard()
		{
		}

		[DebuggerNonUserCode]
		public CChessBoard(CChessBoard other)
			: this()
		{
			iD_ = other.iD_;
			cellList_ = ((RepeatedField<Cfg.Vtuberchallenge.Cell>)(other.cellList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CChessBoard Clone()
		{
			return new CChessBoard(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Vtuberchallenge.CChessBoard)(this)).Equals((Cfg.Vtuberchallenge.CChessBoard)(other as CChessBoard));
		}

		[DebuggerNonUserCode]
		public bool Equals(CChessBoard other)
		{
			int num = ((other != null) ? 7 : 6);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (((RepeatedField<Cfg.Vtuberchallenge.Cell>)(cellList_)).Equals((RepeatedField<Cfg.Vtuberchallenge.Cell>)(other.cellList_)) ? 3 : 4);
					break;
				case 1:
					num = ((((Cfg.Vtuberchallenge.CChessBoard)(this)).ID == ((Cfg.Vtuberchallenge.CChessBoard)(other)).ID) ? 2 : 0);
					break;
				case 5:
					return (byte)(1) != 0;
				case 7:
					num = ((other == this) ? 5 : 1);
					break;
				case 4:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 3:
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
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 3:
					num2 ^= cellList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.Vtuberchallenge.CChessBoard)(this)).ID.GetHashCode()));
					goto IL_004f;
				default:
					{
						num2 = 1;
						if (((Cfg.Vtuberchallenge.CChessBoard)(this)).ID != 0)
						{
							num = 2;
							continue;
						}
						goto IL_004f;
					}
					IL_004f:
					num = 3;
					continue;
				}
				break;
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
						goto __obf_state_24_default;
			__obf_state_24_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_24_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Vtuberchallenge.CChessBoard)(this)).ID));
				goto IL_0059;
			__obf_state_24_3:
				((RepeatedField<Cfg.Vtuberchallenge.Cell>)(cellList_)).WriteTo(ref output, (FieldCodec<Cfg.Vtuberchallenge.Cell>)(_repeated_cellList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_24_0;
				}
				return;
			__obf_state_24_default:
				{
					if (((Cfg.Vtuberchallenge.CChessBoard)(this)).ID != 0)
					{
						goto __obf_state_24_2;
					}
					goto IL_0059;
				}
			IL_0059:
				goto __obf_state_24_3;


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
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((Cfg.Vtuberchallenge.CChessBoard)(this)).ID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00aa;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Vtuberchallenge.CChessBoard)(this)).ID))))));
					goto IL_00aa;
				case 3:
					{
						num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Vtuberchallenge.Cell>)(cellList_)).CalculateSize((FieldCodec<Cfg.Vtuberchallenge.Cell>)(_repeated_cellList_codec))));
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_00aa:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CChessBoard other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_25_default;
			__obf_state_25_default:
				if (((Cfg.Vtuberchallenge.CChessBoard)(other)).ID != 0)
				{
					goto __obf_state_25_0;
				}
				goto IL_001c;
			__obf_state_25_0:
				((Cfg.Vtuberchallenge.CChessBoard)(this)).ID = (((Cfg.Vtuberchallenge.CChessBoard)(other)).ID);
				goto IL_001c;
			__obf_state_25_2:
				{
					((RepeatedField<Cfg.Vtuberchallenge.Cell>)(cellList_)).Add((IEnumerable<Cfg.Vtuberchallenge.Cell>)(other.cellList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_25_2;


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
					default:
						num = ((num2 == (uint)8) ? 1 : 0);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 0:
						num = ((num2 != (uint)18) ? 2 : 4);
						continue;
					case 4:
						((RepeatedField<Cfg.Vtuberchallenge.Cell>)(cellList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Vtuberchallenge.Cell>)(_repeated_cellList_codec));
						break;
					case 1:
						((Cfg.Vtuberchallenge.CChessBoard)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
