namespace Cfg.Board
{
	public sealed class CCellBuff : IMessage<CCellBuff>, IMessage, IEquatable<CCellBuff>, IDeepCloneable<CCellBuff>, IBufferMessage
	{
		private static readonly MessageParser<CCellBuff> _parser = new MessageParser<CCellBuff>(() => new CCellBuff());

		private UnknownFieldSet _unknownFields;

		public const int CellBuffTypeFieldNumber = 1;

		private ECellBuff cellBuffType_;

		public const int BuffCellActionFieldNumber = 6;

		private static readonly FieldCodec<global::Cfg.Script.CActionTask> _repeated_buffCellAction_codec = FieldCodec.ForMessage(((uint)ExprUtility.Multiply((204414885), (71198922))), (MessageParser<Cfg.Script.CActionTask>)(Cfg.Script.CActionTask.Parser));

		private readonly RepeatedField<global::Cfg.Script.CActionTask> buffCellAction_ = new RepeatedField<global::Cfg.Script.CActionTask>();

		[DebuggerNonUserCode]
		public static MessageParser<CCellBuff> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgBoardReflection.Descriptor)).MessageTypes[4];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Board.CCellBuff.Descriptor;

		[DebuggerNonUserCode]
		public ECellBuff CellBuffType
		{
			get
			{
				return cellBuffType_;
			}
			set
			{
				cellBuffType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<global::Cfg.Script.CActionTask> BuffCellAction => buffCellAction_;

		[DebuggerNonUserCode]
		public CCellBuff()
		{
		}

		[DebuggerNonUserCode]
		public CCellBuff(CCellBuff other)
			: this()
		{
			cellBuffType_ = other.cellBuffType_;
			buffCellAction_ = ((RepeatedField<Cfg.Script.CActionTask>)(other.buffCellAction_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CCellBuff Clone()
		{
			return new CCellBuff(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Board.CCellBuff)(this)).Equals((Cfg.Board.CCellBuff)(other as CCellBuff));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCellBuff other)
		{
			int num = ((other == null) ? 0 : 6);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Board.CCellBuff)(this)).CellBuffType != ((Cfg.Board.CCellBuff)(other)).CellBuffType) ? 2 : 1);
					break;
				case 5:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 6:
					num = ((other != this) ? 3 : 5);
					break;
				case 1:
					num = ((!((RepeatedField<Cfg.Script.CActionTask>)(buffCellAction_)).Equals((RepeatedField<Cfg.Script.CActionTask>)(other.buffCellAction_))) ? 4 : 7);
					break;
				case 7:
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
					num2 ^= buffCellAction_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Board.CCellBuff)(this)).CellBuffType.GetHashCode()));
					goto IL_004e;
				default:
					{
						num2 = 1;
						if (((Cfg.Board.CCellBuff)(this)).CellBuffType != ECellBuff.Nan)
						{
							num = 0;
							continue;
						}
						goto IL_004e;
					}
					IL_004e:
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
						goto __obf_state_1399_default;
			__obf_state_1399_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1399_3:
				((RepeatedField<Cfg.Script.CActionTask>)(buffCellAction_)).WriteTo(ref output, (FieldCodec<Cfg.Script.CActionTask>)(_repeated_buffCellAction_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_1399_2;
				}
				return;
			__obf_state_1399_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Board.CCellBuff)(this)).CellBuffType));
				goto IL_0051;
			__obf_state_1399_default:
				{
					if (((Cfg.Board.CCellBuff)(this)).CellBuffType != ECellBuff.Nan)
					{
						goto __obf_state_1399_0;
					}
					goto IL_0051;
				}
			IL_0051:
				goto __obf_state_1399_3;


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
					num2 = 0;
					if (((Cfg.Board.CCellBuff)(this)).CellBuffType != ECellBuff.Nan)
					{
						num = 0;
						continue;
					}
					goto IL_001e;
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Board.CCellBuff)(this)).CellBuffType))));
					goto IL_001e;
				case 3:
					{
						num2 += ((RepeatedField<Cfg.Script.CActionTask>)(buffCellAction_)).CalculateSize((FieldCodec<Cfg.Script.CActionTask>)(_repeated_buffCellAction_codec));
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_001e:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCellBuff other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1400_default;
			__obf_state_1400_2:
				((Cfg.Board.CCellBuff)(this)).CellBuffType = (Cfg.Board.ECellBuff)((int)((Cfg.Board.CCellBuff)(other)).CellBuffType);
				goto IL_0034;
			__obf_state_1400_default:
				if (((Cfg.Board.CCellBuff)(other)).CellBuffType != ECellBuff.Nan)
				{
					goto __obf_state_1400_2;
				}
				goto IL_0034;
			__obf_state_1400_0:
				{
					((RepeatedField<Cfg.Script.CActionTask>)(buffCellAction_)).Add((IEnumerable<Cfg.Script.CActionTask>)(other.buffCellAction_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0034:
				goto __obf_state_1400_0;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((RepeatedField<Cfg.Script.CActionTask>)(buffCellAction_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Script.CActionTask>)(_repeated_buffCellAction_codec));
						break;
					default:
						num = ((num2 == (uint)8) ? 2 : 0);
						continue;
					case 0:
						num = ((num2 == (uint)(50)) ? 3 : 1);
						continue;
					case 2:
						((Cfg.Board.CCellBuff)(this)).CellBuffType = (Cfg.Board.ECellBuff)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					}
					break;
				}
			}
		}
	}
}
