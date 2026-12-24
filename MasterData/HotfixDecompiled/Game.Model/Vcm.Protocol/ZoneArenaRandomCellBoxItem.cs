namespace Vcm.Protocol
{
	public sealed class ZoneArenaRandomCellBoxItem : IMessage<ZoneArenaRandomCellBoxItem>, IMessage, IEquatable<ZoneArenaRandomCellBoxItem>, IDeepCloneable<ZoneArenaRandomCellBoxItem>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneArenaRandomCellBoxItem> _parser = new MessageParser<ZoneArenaRandomCellBoxItem>(() => new ZoneArenaRandomCellBoxItem());

		private UnknownFieldSet _unknownFields;

		public const int CellBoxIdFieldNumber = 1;

		private int cellBoxId_;

		public const int ChessCardItemFieldNumber = 2;

		private static readonly FieldCodec<ItemMsg> _repeated_chessCardItem_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<ItemMsg>)(ItemMsg.Parser));

		private readonly RepeatedField<ItemMsg> chessCardItem_ = new RepeatedField<ItemMsg>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneArenaRandomCellBoxItem> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleArenaReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneArenaRandomCellBoxItem.Descriptor;

		[DebuggerNonUserCode]
		public int CellBoxId
		{
			get
			{
				return cellBoxId_;
			}
			set
			{
				cellBoxId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ItemMsg> ChessCardItem => chessCardItem_;

		[DebuggerNonUserCode]
		public ZoneArenaRandomCellBoxItem()
		{
		}

		[DebuggerNonUserCode]
		public ZoneArenaRandomCellBoxItem(ZoneArenaRandomCellBoxItem other)
			: this()
		{
			cellBoxId_ = other.cellBoxId_;
			chessCardItem_ = ((RepeatedField<ItemMsg>)(other.chessCardItem_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneArenaRandomCellBoxItem Clone()
		{
			return new ZoneArenaRandomCellBoxItem(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneArenaRandomCellBoxItem)(this)).Equals((ZoneArenaRandomCellBoxItem)(other as ZoneArenaRandomCellBoxItem));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneArenaRandomCellBoxItem other)
		{
			int num = ((other == null) ? 5 : 2);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = (((RepeatedField<ItemMsg>)(chessCardItem_)).Equals((RepeatedField<ItemMsg>)(other.chessCardItem_)) ? 6 : 3);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((other == this) ? 4 : 7);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((((ZoneArenaRandomCellBoxItem)(this)).CellBoxId != ((ZoneArenaRandomCellBoxItem)(other)).CellBoxId) ? 1 : 0);
					break;
				case 6:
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
				case 3:
					num2 = ExprUtility.Xor((num2), (chessCardItem_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					num2 ^= ((ZoneArenaRandomCellBoxItem)(this)).CellBoxId.GetHashCode();
					goto IL_003f;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					{
						num2 = 1;
						if (((ZoneArenaRandomCellBoxItem)(this)).CellBoxId != 0)
						{
							num = 2;
							continue;
						}
						goto IL_003f;
					}
					IL_003f:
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
						goto __obf_state_411_default;
			__obf_state_411_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_411_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneArenaRandomCellBoxItem)(this)).CellBoxId));
				goto IL_0069;
			__obf_state_411_3:
				((RepeatedField<ItemMsg>)(chessCardItem_)).WriteTo(ref output, (FieldCodec<ItemMsg>)(_repeated_chessCardItem_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_411_1;
				}
				return;
			__obf_state_411_default:
				{
					if (((ZoneArenaRandomCellBoxItem)(this)).CellBoxId != 0)
					{
						goto __obf_state_411_0;
					}
					goto IL_0069;
				}
			IL_0069:
				goto __obf_state_411_3;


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
					if (((ZoneArenaRandomCellBoxItem)(this)).CellBoxId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0057;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneArenaRandomCellBoxItem)(this)).CellBoxId));
					goto IL_0057;
				case 3:
					{
						num2 = ExprUtility.Add((num2), (((RepeatedField<ItemMsg>)(chessCardItem_)).CalculateSize((FieldCodec<ItemMsg>)(_repeated_chessCardItem_codec))));
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_0057:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneArenaRandomCellBoxItem other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_412_default;
			__obf_state_412_default:
				if (((ZoneArenaRandomCellBoxItem)(other)).CellBoxId != 0)
				{
					goto __obf_state_412_0;
				}
				goto IL_0038;
			__obf_state_412_0:
				((ZoneArenaRandomCellBoxItem)(this)).CellBoxId = (((ZoneArenaRandomCellBoxItem)(other)).CellBoxId);
				goto IL_0038;
			__obf_state_412_1:
				{
					((RepeatedField<ItemMsg>)(chessCardItem_)).Add((IEnumerable<ItemMsg>)(other.chessCardItem_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0038:
				goto __obf_state_412_1;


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
					case 4:
						((RepeatedField<ItemMsg>)(chessCardItem_)).AddEntriesFrom(ref input, (FieldCodec<ItemMsg>)(_repeated_chessCardItem_codec));
						break;
					default:
						num = ((num2 != (uint)8) ? 2 : 1);
						continue;
					case 2:
						num = ((num2 == (uint)18) ? 4 : 5);
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((ZoneArenaRandomCellBoxItem)(this)).CellBoxId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
