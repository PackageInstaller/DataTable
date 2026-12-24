namespace Cfg.Script
{
	public sealed class CT_CheckCharacterChessNumeric : IMessage<CT_CheckCharacterChessNumeric>, IMessage, IEquatable<CT_CheckCharacterChessNumeric>, IDeepCloneable<CT_CheckCharacterChessNumeric>, IBufferMessage
	{
		private static readonly MessageParser<CT_CheckCharacterChessNumeric> _parser = new MessageParser<CT_CheckCharacterChessNumeric>(() => new CT_CheckCharacterChessNumeric());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		public const int CheckRangeFieldNumber = 2;

		private EChessCheckRange checkRange_;

		public const int LogicTypeFieldNumber = 3;

		private ECheckLogicType logicType_;

		public const int CmpTypeFieldNumber = 4;

		private ENumericCmpType cmpType_;

		public const int NidFieldNumber = 5;

		private global::Cfg.Numeric.ENumericId nid_;

		public const int ValueFieldNumber = 6;

		private int value_;

		[DebuggerNonUserCode]
		public static MessageParser<CT_CheckCharacterChessNumeric> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[53];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_CheckCharacterChessNumeric.Descriptor;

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
		public EChessCheckRange CheckRange
		{
			get
			{
				return checkRange_;
			}
			set
			{
				checkRange_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ECheckLogicType LogicType
		{
			get
			{
				return logicType_;
			}
			set
			{
				logicType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ENumericCmpType CmpType
		{
			get
			{
				return cmpType_;
			}
			set
			{
				cmpType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Numeric.ENumericId Nid
		{
			get
			{
				return nid_;
			}
			set
			{
				nid_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Value
		{
			get
			{
				return value_;
			}
			set
			{
				value_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckCharacterChessNumeric()
		{
		}

		[DebuggerNonUserCode]
		public CT_CheckCharacterChessNumeric(CT_CheckCharacterChessNumeric other)
			: this()
		{
			invert_ = other.invert_;
			checkRange_ = other.checkRange_;
			logicType_ = other.logicType_;
			cmpType_ = other.cmpType_;
			nid_ = other.nid_;
			value_ = other.value_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_CheckCharacterChessNumeric Clone()
		{
			return new CT_CheckCharacterChessNumeric(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).Equals((Cfg.Script.CT_CheckCharacterChessNumeric)(other as CT_CheckCharacterChessNumeric));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_CheckCharacterChessNumeric other)
		{
			int num = ((other == null) ? 11 : 12);
			while (true)
			{
				switch (num)
				{
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 13:
					return (byte)(0) != 0;
				case 1:
					num = ((((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).CheckRange != ((Cfg.Script.CT_CheckCharacterChessNumeric)(other)).CheckRange) ? 2 : 8);
					break;
				case 3:
					return (byte)(1) != 0;
				case 0:
					num = ((((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).CmpType == ((Cfg.Script.CT_CheckCharacterChessNumeric)(other)).CmpType) ? 6 : 14);
					break;
				case 5:
					return (byte)(0) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					num = ((((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).Invert == ((Cfg.Script.CT_CheckCharacterChessNumeric)(other)).Invert) ? 1 : 5);
					break;
				case 8:
					num = ((((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).LogicType != ((Cfg.Script.CT_CheckCharacterChessNumeric)(other)).LogicType) ? 13 : 0);
					break;
				case 12:
					num = ((other == this) ? 3 : 10);
					break;
				case 14:
					return (byte)(0) != 0;
				case 15:
					num = ((((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).Value != ((Cfg.Script.CT_CheckCharacterChessNumeric)(other)).Value) ? 9 : 4);
					break;
				case 6:
					num = ((((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).Nid == ((Cfg.Script.CT_CheckCharacterChessNumeric)(other)).Nid) ? 15 : 7);
					break;
				case 2:
					return (byte)(0) != 0;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 12;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).CheckRange != EChessCheckRange.Self)
					{
						num = 13;
						continue;
					}
					goto IL_024b;
				case 5:
					num2 ^= ((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).LogicType.GetHashCode();
					goto IL_012e;
				case 0:
					num2 ^= ((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).Nid.GetHashCode();
					goto IL_023f;
				case 9:
					if (((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).Value != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0195;
				case 3:
					if (_unknownFields != null)
					{
						num = 8;
						continue;
					}
					break;
				case 13:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).CheckRange.GetHashCode()));
					goto IL_024b;
				case 2:
					if (((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).CmpType != ENumericCmpType.Equal)
					{
						num = 11;
						continue;
					}
					goto IL_01db;
				case 10:
					if (((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).LogicType != ECheckLogicType.Any)
					{
						num = 5;
						continue;
					}
					goto IL_012e;
				case 11:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).CmpType.GetHashCode()));
					goto IL_01db;
				case 1:
					if (((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).Nid != global::Cfg.Numeric.ENumericId.None)
					{
						num = 0;
						continue;
					}
					goto IL_023f;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).Invert)
					{
						num = 6;
						continue;
					}
					goto IL_01e7;
				case 8:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 6:
					num2 ^= ((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).Invert.GetHashCode();
					goto IL_01e7;
				case 7:
					{
						num2 ^= ((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).Value.GetHashCode();
						goto IL_0195;
					}
					IL_01e7:
					num = 4;
					continue;
					IL_023f:
					num = 9;
					continue;
					IL_012e:
					num = 2;
					continue;
					IL_01db:
					num = 1;
					continue;
					IL_024b:
					num = 10;
					continue;
					IL_0195:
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
						goto __obf_state_553_default;
			__obf_state_553_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).LogicType));
				goto IL_0140;
			__obf_state_553_10:
				if (((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).CmpType != ENumericCmpType.Equal)
				{
					goto __obf_state_553_7;
				}
				goto IL_01bc;
			__obf_state_553_4:
				if (((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).Nid != global::Cfg.Numeric.ENumericId.None)
				{
					goto __obf_state_553_0;
				}
				goto IL_0168;
			__obf_state_553_5:
				if (_unknownFields != null)
				{
					goto __obf_state_553_13;
				}
				return;
			__obf_state_553_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).Nid));
				goto IL_0168;
			__obf_state_553_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).CmpType));
				goto IL_01bc;
			__obf_state_553_9:
				if (((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).CheckRange != EChessCheckRange.Self)
				{
					goto __obf_state_553_11;
				}
				goto IL_010d;
			__obf_state_553_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0173;
			__obf_state_553_13:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_553_default:
				if (((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).Invert)
				{
					goto __obf_state_553_6;
				}
				goto IL_0173;
			__obf_state_553_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).CheckRange));
				goto IL_010d;
			__obf_state_553_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((2107430259), (2107430211)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).Value));
				goto IL_007a;
			__obf_state_553_2:
				if (((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).LogicType != ECheckLogicType.Any)
				{
					goto __obf_state_553_8;
				}
				goto IL_0140;
			__obf_state_553_12:
				{
					if (((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).Value != 0)
					{
						goto __obf_state_553_1;
					}
					goto IL_007a;
				}
			IL_0168:
				goto __obf_state_553_12;
			IL_007a:
				goto __obf_state_553_5;
			IL_0173:
				goto __obf_state_553_9;
			IL_0140:
				goto __obf_state_553_10;
			IL_010d:
				goto __obf_state_553_2;
			IL_01bc:
				goto __obf_state_553_4;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).CheckRange))));
					goto IL_012f;
				case 5:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).CmpType))));
					goto IL_0221;
				case 13:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).LogicType));
					goto IL_0189;
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).Nid))));
					goto IL_01d2;
				case 1:
					if (((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).Value != 0)
					{
						num = 12;
						continue;
					}
					goto IL_015f;
				case 7:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 10:
					if (((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).CheckRange != EChessCheckRange.Self)
					{
						num = 11;
						continue;
					}
					goto IL_012f;
				case 9:
					if (((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).LogicType != ECheckLogicType.Any)
					{
						num = 13;
						continue;
					}
					goto IL_0189;
				default:
					num2 = 0;
					if (((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).Invert)
					{
						num = 4;
						continue;
					}
					goto IL_0145;
				case 8:
					if (((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).CmpType != ENumericCmpType.Equal)
					{
						num = 5;
						continue;
					}
					goto IL_0221;
				case 6:
					if (((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).Nid != global::Cfg.Numeric.ENumericId.None)
					{
						num = 0;
						continue;
					}
					goto IL_01d2;
				case 4:
					num2 += 2;
					goto IL_0145;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 12:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).Value));
						goto IL_015f;
					}
					IL_01d2:
					num = 1;
					continue;
					IL_0189:
					num = 8;
					continue;
					IL_0145:
					num = 10;
					continue;
					IL_0221:
					num = 6;
					continue;
					IL_012f:
					num = 9;
					continue;
					IL_015f:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CT_CheckCharacterChessNumeric other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_554_default;
			__obf_state_554_5:
				if (((Cfg.Script.CT_CheckCharacterChessNumeric)(other)).Value != 0)
				{
					goto __obf_state_554_2;
				}
				goto IL_0076;
			__obf_state_554_3:
				if (((Cfg.Script.CT_CheckCharacterChessNumeric)(other)).Nid != global::Cfg.Numeric.ENumericId.None)
				{
					goto __obf_state_554_12;
				}
				goto IL_00b6;
			__obf_state_554_0:
				if (((Cfg.Script.CT_CheckCharacterChessNumeric)(other)).CheckRange != EChessCheckRange.Self)
				{
					goto __obf_state_554_11;
				}
				goto IL_0114;
			__obf_state_554_11:
				((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).CheckRange = (Cfg.Script.EChessCheckRange)((int)((Cfg.Script.CT_CheckCharacterChessNumeric)(other)).CheckRange);
				goto IL_0114;
			__obf_state_554_8:
				((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).LogicType = (Cfg.Script.ECheckLogicType)((int)((Cfg.Script.CT_CheckCharacterChessNumeric)(other)).LogicType);
				goto IL_0047;
			__obf_state_554_7:
				if (((Cfg.Script.CT_CheckCharacterChessNumeric)(other)).LogicType != ECheckLogicType.Any)
				{
					goto __obf_state_554_8;
				}
				goto IL_0047;
			__obf_state_554_12:
				((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).Nid = (Cfg.Numeric.ENumericId)((int)((Cfg.Script.CT_CheckCharacterChessNumeric)(other)).Nid);
				goto IL_00b6;
			__obf_state_554_9:
				((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).CmpType = (Cfg.Script.ENumericCmpType)((int)((Cfg.Script.CT_CheckCharacterChessNumeric)(other)).CmpType);
				goto IL_019c;
			__obf_state_554_4:
				if (((Cfg.Script.CT_CheckCharacterChessNumeric)(other)).CmpType != ENumericCmpType.Equal)
				{
					goto __obf_state_554_9;
				}
				goto IL_019c;
			__obf_state_554_10:
				((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).Invert = ((((Cfg.Script.CT_CheckCharacterChessNumeric)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_009f;
			__obf_state_554_default:
				if (((Cfg.Script.CT_CheckCharacterChessNumeric)(other)).Invert)
				{
					goto __obf_state_554_10;
				}
				goto IL_009f;
			__obf_state_554_2:
				((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).Value = (((Cfg.Script.CT_CheckCharacterChessNumeric)(other)).Value);
				goto IL_0076;
			__obf_state_554_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_009f:
				goto __obf_state_554_0;
			IL_0076:
				goto __obf_state_554_1;
			IL_019c:
				goto __obf_state_554_3;
			IL_00b6:
				goto __obf_state_554_5;
			IL_0047:
				goto __obf_state_554_4;
			IL_0114:
				goto __obf_state_554_7;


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
					case 5:
						((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).Value = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 14;
						continue;
					default:
						num = ((num2 > (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 7 : 10);
						continue;
					case 2:
						((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).CheckRange = (Cfg.Script.EChessCheckRange)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 12:
						num = ((num2 == (uint)(40)) ? 13 : 0);
						continue;
					case 13:
						((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).Nid = (Cfg.Numeric.ENumericId)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 7:
						num = ((num2 == (uint)32) ? 9 : 12);
						continue;
					case 3:
						((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 6:
						if (num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341)))
						{
							num = 8;
							continue;
						}
						goto IL_00da;
					case 8:
						((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).LogicType = (Cfg.Script.ECheckLogicType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 9:
						((Cfg.Script.CT_CheckCharacterChessNumeric)(this)).CmpType = (Cfg.Script.ENumericCmpType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if (num2 == (uint)(2107430259 ^ 0x7D9CD543))
						{
							num = 5;
							continue;
						}
						goto IL_00da;
					case 11:
						num = ((num2 != (uint)16) ? 6 : 2);
						continue;
					case 10:
						{
							num = ((num2 != (uint)8) ? 11 : 3);
							continue;
						}
						IL_00da:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
