namespace Cfg.Commoncondition
{
	public sealed class CellBoxUnlockCell : IMessage<CellBoxUnlockCell>, IMessage, IEquatable<CellBoxUnlockCell>, IDeepCloneable<CellBoxUnlockCell>, IBufferMessage
	{
		private static readonly MessageParser<CellBoxUnlockCell> _parser = new MessageParser<CellBoxUnlockCell>(() => new CellBoxUnlockCell());

		private UnknownFieldSet _unknownFields;

		public const int NumFieldNumber = 1;

		private int num_;

		[DebuggerNonUserCode]
		public static MessageParser<CellBoxUnlockCell> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[8];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.CellBoxUnlockCell.Descriptor;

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
		public CellBoxUnlockCell()
		{
		}

		[DebuggerNonUserCode]
		public CellBoxUnlockCell(CellBoxUnlockCell other)
			: this()
		{
			num_ = other.num_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CellBoxUnlockCell Clone()
		{
			return new CellBoxUnlockCell(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.CellBoxUnlockCell)(this)).Equals((Cfg.Commoncondition.CellBoxUnlockCell)(other as CellBoxUnlockCell));
		}

		[DebuggerNonUserCode]
		public bool Equals(CellBoxUnlockCell other)
		{
			int num = ((other == null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((other == this) ? 2 : 4);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(1) != 0;
				case 5:
					return (byte)(0) != 0;
				case 4:
					num = ((((Cfg.Commoncondition.CellBoxUnlockCell)(this)).Num == ((Cfg.Commoncondition.CellBoxUnlockCell)(other)).Num) ? 3 : 5);
					break;
				case 3:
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
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((Cfg.Commoncondition.CellBoxUnlockCell)(this)).Num != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0093;
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.CellBoxUnlockCell)(this)).Num.GetHashCode()));
					goto IL_0093;
				case 3:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0093:
					num = 1;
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
						goto __obf_state_1191_default;
			__obf_state_1191_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1191_default:
				if (((Cfg.Commoncondition.CellBoxUnlockCell)(this)).Num != 0)
				{
					goto __obf_state_1191_1;
				}
				goto IL_005a;
			__obf_state_1191_0:
				if (_unknownFields != null)
				{
					goto __obf_state_1191_3;
				}
				return;
			__obf_state_1191_1:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.CellBoxUnlockCell)(this)).Num));
					goto IL_005a;
				}
			IL_005a:
				goto __obf_state_1191_0;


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
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((Cfg.Commoncondition.CellBoxUnlockCell)(this)).Num != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0068;
				case 2:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.CellBoxUnlockCell)(this)).Num));
						goto IL_0068;
					}
					IL_0068:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CellBoxUnlockCell other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1192_default;
			__obf_state_1192_default:
				if (((Cfg.Commoncondition.CellBoxUnlockCell)(other)).Num != 0)
				{
					goto __obf_state_1192_2;
				}
				goto IL_001c;
			__obf_state_1192_2:
				((Cfg.Commoncondition.CellBoxUnlockCell)(this)).Num = (((Cfg.Commoncondition.CellBoxUnlockCell)(other)).Num);
				goto IL_001c;
			__obf_state_1192_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_1192_0;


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
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 3:
						((Cfg.Commoncondition.CellBoxUnlockCell)(this)).Num = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 1 : 3);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
