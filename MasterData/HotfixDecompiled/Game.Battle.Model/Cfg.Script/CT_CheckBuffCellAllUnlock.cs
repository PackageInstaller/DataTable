namespace Cfg.Script
{
	public sealed class CT_CheckBuffCellAllUnlock : IMessage<CT_CheckBuffCellAllUnlock>, IMessage, IEquatable<CT_CheckBuffCellAllUnlock>, IDeepCloneable<CT_CheckBuffCellAllUnlock>, IBufferMessage
	{
		private static readonly MessageParser<CT_CheckBuffCellAllUnlock> _parser = new MessageParser<CT_CheckBuffCellAllUnlock>(() => new CT_CheckBuffCellAllUnlock());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		public const int BuffTypeFieldNumber = 2;

		private global::Cfg.Board.ECellBuff buffType_;

		[DebuggerNonUserCode]
		public static MessageParser<CT_CheckBuffCellAllUnlock> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[63];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_CheckBuffCellAllUnlock.Descriptor;

		[DebuggerNonUserCode]
		public bool Invert
		{
			get
			{
				return invert_;
			}
			set
			{
				invert_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Board.ECellBuff BuffType
		{
			get
			{
				return buffType_;
			}
			set
			{
				buffType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckBuffCellAllUnlock()
		{
		}

		[DebuggerNonUserCode]
		public CT_CheckBuffCellAllUnlock(CT_CheckBuffCellAllUnlock other)
			: this()
		{
			invert_ = other.invert_;
			buffType_ = other.buffType_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_CheckBuffCellAllUnlock Clone()
		{
			return new CT_CheckBuffCellAllUnlock(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_CheckBuffCellAllUnlock)(this)).Equals((Cfg.Script.CT_CheckBuffCellAllUnlock)(other as CT_CheckBuffCellAllUnlock));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_CheckBuffCellAllUnlock other)
		{
			int num = ((other != null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 7:
					num = ((((Cfg.Script.CT_CheckBuffCellAllUnlock)(this)).Invert != ((Cfg.Script.CT_CheckBuffCellAllUnlock)(other)).Invert) ? 3 : 2);
					break;
				case 5:
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				case 1:
					num = ((other == this) ? 5 : 7);
					break;
				case 2:
					num = ((((Cfg.Script.CT_CheckBuffCellAllUnlock)(this)).BuffType != ((Cfg.Script.CT_CheckBuffCellAllUnlock)(other)).BuffType) ? 6 : 4);
					break;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					if (((Cfg.Script.CT_CheckBuffCellAllUnlock)(this)).BuffType != global::Cfg.Board.ECellBuff.Nan)
					{
						num = 2;
						continue;
					}
					goto IL_00db;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Script.CT_CheckBuffCellAllUnlock)(this)).Invert)
					{
						num = 3;
						continue;
					}
					goto IL_005b;
				case 2:
					num2 ^= ((Cfg.Script.CT_CheckBuffCellAllUnlock)(this)).BuffType.GetHashCode();
					goto IL_00db;
				case 3:
					{
						num2 ^= ((Cfg.Script.CT_CheckBuffCellAllUnlock)(this)).Invert.GetHashCode();
						goto IL_005b;
					}
					IL_005b:
					num = 5;
					continue;
					IL_00db:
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
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					return;
				case 1:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CheckBuffCellAllUnlock)(this)).BuffType));
					break;
				default:
					if (((Cfg.Script.CT_CheckBuffCellAllUnlock)(this)).Invert)
					{
						num = 3;
						continue;
					}
					goto IL_008c;
				case 4:
					if (((Cfg.Script.CT_CheckBuffCellAllUnlock)(this)).BuffType != global::Cfg.Board.ECellBuff.Nan)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 3:
					{
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CheckBuffCellAllUnlock)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
						goto IL_008c;
					}
					IL_008c:
					num = 4;
					continue;
				}
				num = 5;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 += 2;
					goto IL_0060;
				default:
					num2 = 0;
					if (((Cfg.Script.CT_CheckBuffCellAllUnlock)(this)).Invert)
					{
						num = 3;
						continue;
					}
					goto IL_0060;
				case 4:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					if (((Cfg.Script.CT_CheckBuffCellAllUnlock)(this)).BuffType != global::Cfg.Board.ECellBuff.Nan)
					{
						num = 2;
						continue;
					}
					goto IL_0077;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CheckBuffCellAllUnlock)(this)).BuffType));
					goto IL_0077;
				case 0:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0060:
					num = 1;
					continue;
					IL_0077:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CT_CheckBuffCellAllUnlock other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_572_default;
			__obf_state_572_2:
				if (((Cfg.Script.CT_CheckBuffCellAllUnlock)(other)).BuffType != global::Cfg.Board.ECellBuff.Nan)
				{
					goto __obf_state_572_3;
				}
				goto IL_0036;
			__obf_state_572_default:
				if (((Cfg.Script.CT_CheckBuffCellAllUnlock)(other)).Invert)
				{
					goto __obf_state_572_0;
				}
				goto IL_0055;
			__obf_state_572_0:
				((Cfg.Script.CT_CheckBuffCellAllUnlock)(this)).Invert = ((((Cfg.Script.CT_CheckBuffCellAllUnlock)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0055;
			__obf_state_572_3:
				((Cfg.Script.CT_CheckBuffCellAllUnlock)(this)).BuffType = (Cfg.Board.ECellBuff)((int)((Cfg.Script.CT_CheckBuffCellAllUnlock)(other)).BuffType);
				goto IL_0036;
			__obf_state_572_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0036:
				goto __obf_state_572_4;
			IL_0055:
				goto __obf_state_572_2;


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
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 4 : 5);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 2:
						((Cfg.Script.CT_CheckBuffCellAllUnlock)(this)).BuffType = (Cfg.Board.ECellBuff)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 5:
						((Cfg.Script.CT_CheckBuffCellAllUnlock)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 4:
						num = ((num2 != (uint)16) ? 1 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
