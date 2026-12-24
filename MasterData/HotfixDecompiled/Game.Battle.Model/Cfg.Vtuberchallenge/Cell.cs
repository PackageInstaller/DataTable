namespace Cfg.Vtuberchallenge
{
	public sealed class Cell : IMessage<Cell>, IMessage, IEquatable<Cell>, IDeepCloneable<Cell>, IBufferMessage
	{
		private static readonly MessageParser<Cell> _parser = new MessageParser<Cell>(() => new Cell());

		private UnknownFieldSet _unknownFields;

		public const int CellIdFieldNumber = 1;

		private int cellId_;

		public const int Vector2IntListFieldNumber = 2;

		private static readonly FieldCodec<Vector2Int> _repeated_vector2IntList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<Cfg.Vtuberchallenge.Vector2Int>)(Cfg.Vtuberchallenge.Vector2Int.Parser));

		private readonly RepeatedField<Vector2Int> vector2IntList_ = new RepeatedField<Vector2Int>();

		[DebuggerNonUserCode]
		public static MessageParser<Cell> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgVtuberchallengeReflection.Descriptor)).MessageTypes[4];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Vtuberchallenge.Cell.Descriptor;

		[DebuggerNonUserCode]
		public int CellId
		{
			get
			{
				return cellId_;
			}
			set
			{
				cellId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<Vector2Int> Vector2IntList => vector2IntList_;

		[DebuggerNonUserCode]
		public Cell()
		{
		}

		[DebuggerNonUserCode]
		public Cell(Cell other)
			: this()
		{
			cellId_ = other.cellId_;
			vector2IntList_ = ((RepeatedField<Cfg.Vtuberchallenge.Vector2Int>)(other.vector2IntList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public Cell Clone()
		{
			return new Cell(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Vtuberchallenge.Cell)(this)).Equals((Cfg.Vtuberchallenge.Cell)(other as Cell));
		}

		[DebuggerNonUserCode]
		public bool Equals(Cell other)
		{
			int num = ((other == null) ? 6 : 5);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (((RepeatedField<Cfg.Vtuberchallenge.Vector2Int>)(vector2IntList_)).Equals((RepeatedField<Cfg.Vtuberchallenge.Vector2Int>)(other.vector2IntList_)) ? 1 : 7);
					break;
				case 7:
					return (byte)(0) != 0;
				case 5:
					num = ((other != this) ? 0 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((((Cfg.Vtuberchallenge.Cell)(this)).CellId == ((Cfg.Vtuberchallenge.Cell)(other)).CellId) ? 2 : 4);
					break;
				case 4:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 ^= vector2IntList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((Cfg.Vtuberchallenge.Cell)(this)).CellId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0061;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 3:
					{
						num2 ^= ((Cfg.Vtuberchallenge.Cell)(this)).CellId.GetHashCode();
						goto IL_0061;
					}
					IL_0061:
					num = 0;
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
						goto __obf_state_26_default;
			__obf_state_26_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Vtuberchallenge.Cell)(this)).CellId));
				goto IL_0098;
			__obf_state_26_1:
				((RepeatedField<Cfg.Vtuberchallenge.Vector2Int>)(vector2IntList_)).WriteTo(ref output, (FieldCodec<Cfg.Vtuberchallenge.Vector2Int>)(_repeated_vector2IntList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_26_2;
				}
				return;
			__obf_state_26_default:
				if (((Cfg.Vtuberchallenge.Cell)(this)).CellId != 0)
				{
					goto __obf_state_26_3;
				}
				goto IL_0098;
			__obf_state_26_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0098:
				goto __obf_state_26_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 += ((RepeatedField<Cfg.Vtuberchallenge.Vector2Int>)(vector2IntList_)).CalculateSize((FieldCodec<Cfg.Vtuberchallenge.Vector2Int>)(_repeated_vector2IntList_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Vtuberchallenge.Cell)(this)).CellId))));
					goto IL_00cc;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					{
						num2 = 0;
						if (((Cfg.Vtuberchallenge.Cell)(this)).CellId != 0)
						{
							num = 3;
							continue;
						}
						goto IL_00cc;
					}
					IL_00cc:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(Cell other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_27_default;
			__obf_state_27_default:
				if (((Cfg.Vtuberchallenge.Cell)(other)).CellId != 0)
				{
					goto __obf_state_27_1;
				}
				goto IL_0030;
			__obf_state_27_1:
				((Cfg.Vtuberchallenge.Cell)(this)).CellId = (((Cfg.Vtuberchallenge.Cell)(other)).CellId);
				goto IL_0030;
			__obf_state_27_2:
				{
					((RepeatedField<Cfg.Vtuberchallenge.Vector2Int>)(vector2IntList_)).Add((IEnumerable<Cfg.Vtuberchallenge.Vector2Int>)(other.vector2IntList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0030:
				goto __obf_state_27_2;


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
					case 5:
						num = ((num2 == (uint)18) ? 1 : 4);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 1:
						((RepeatedField<Cfg.Vtuberchallenge.Vector2Int>)(vector2IntList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Vtuberchallenge.Vector2Int>)(_repeated_vector2IntList_codec));
						break;
					default:
						num = ((num2 == (uint)8) ? 2 : 5);
						continue;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((Cfg.Vtuberchallenge.Cell)(this)).CellId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
