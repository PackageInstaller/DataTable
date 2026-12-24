namespace Cfg.Commoncondition
{
	public sealed class BoardEquipVtype : IMessage<BoardEquipVtype>, IMessage, IEquatable<BoardEquipVtype>, IDeepCloneable<BoardEquipVtype>, IBufferMessage
	{
		private static readonly MessageParser<BoardEquipVtype> _parser = new MessageParser<BoardEquipVtype>(() => new BoardEquipVtype());

		private UnknownFieldSet _unknownFields;

		public const int NumFieldNumber = 1;

		private int num_;

		[DebuggerNonUserCode]
		public static MessageParser<BoardEquipVtype> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[32];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.BoardEquipVtype.Descriptor;

		[DebuggerNonUserCode]
		public int Num
		{
			get
			{
				return num_;
			}
			set
			{
				num_ = value;
			}
		}

		[DebuggerNonUserCode]
		public BoardEquipVtype()
		{
		}

		[DebuggerNonUserCode]
		public BoardEquipVtype(BoardEquipVtype other)
			: this()
		{
			num_ = other.num_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public BoardEquipVtype Clone()
		{
			return new BoardEquipVtype(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.BoardEquipVtype)(this)).Equals((Cfg.Commoncondition.BoardEquipVtype)(other as BoardEquipVtype));
		}

		[DebuggerNonUserCode]
		public bool Equals(BoardEquipVtype other)
		{
			int num = ((other != null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 4:
					num = ((((Cfg.Commoncondition.BoardEquipVtype)(this)).Num != ((Cfg.Commoncondition.BoardEquipVtype)(other)).Num) ? 2 : 5);
					break;
				case 0:
					num = ((other != this) ? 4 : 1);
					break;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					return (byte)(0) != 0;
				case 5:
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
					if (((Cfg.Commoncondition.BoardEquipVtype)(this)).Num != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0051;
				case 2:
					num2 ^= ((Cfg.Commoncondition.BoardEquipVtype)(this)).Num.GetHashCode();
					goto IL_0051;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_0051:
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
						goto __obf_state_1236_default;
			__obf_state_1236_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.BoardEquipVtype)(this)).Num));
				goto IL_0080;
			__obf_state_1236_default:
				if (((Cfg.Commoncondition.BoardEquipVtype)(this)).Num != 0)
				{
					goto __obf_state_1236_2;
				}
				goto IL_0080;
			__obf_state_1236_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1236_3:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_1236_0;
					}
					return;
				}
			IL_0080:
				goto __obf_state_1236_3;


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
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.BoardEquipVtype)(this)).Num))));
					goto IL_0069;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					{
						num2 = 0;
						if (((Cfg.Commoncondition.BoardEquipVtype)(this)).Num != 0)
						{
							num = 0;
							continue;
						}
						goto IL_0069;
					}
					IL_0069:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(BoardEquipVtype other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1237_default;
			__obf_state_1237_default:
				if (((Cfg.Commoncondition.BoardEquipVtype)(other)).Num != 0)
				{
					goto __obf_state_1237_1;
				}
				goto IL_0054;
			__obf_state_1237_1:
				((Cfg.Commoncondition.BoardEquipVtype)(this)).Num = (((Cfg.Commoncondition.BoardEquipVtype)(other)).Num);
				goto IL_0054;
			__obf_state_1237_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0054:
				goto __obf_state_1237_2;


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
						num = ((num2 == (uint)8) ? 0 : 3);
						continue;
					case 0:
						((Cfg.Commoncondition.BoardEquipVtype)(this)).Num = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
