namespace Cfg.Script
{
	public sealed class CT_CheckBoardLogic : IMessage<CT_CheckBoardLogic>, IMessage, IEquatable<CT_CheckBoardLogic>, IDeepCloneable<CT_CheckBoardLogic>, IBufferMessage
	{
		private static readonly MessageParser<CT_CheckBoardLogic> _parser = new MessageParser<CT_CheckBoardLogic>(() => new CT_CheckBoardLogic());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		public const int CmpTypeFieldNumber = 2;

		private ENumericCmpType cmpType_;

		public const int ValueFieldNumber = 3;

		private int value_;

		[DebuggerNonUserCode]
		public static MessageParser<CT_CheckBoardLogic> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[64];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_CheckBoardLogic.Descriptor;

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
		public CT_CheckBoardLogic()
		{
		}

		[DebuggerNonUserCode]
		public CT_CheckBoardLogic(CT_CheckBoardLogic other)
			: this()
		{
			invert_ = other.invert_;
			cmpType_ = other.cmpType_;
			value_ = other.value_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_CheckBoardLogic Clone()
		{
			return new CT_CheckBoardLogic(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_CheckBoardLogic)(this)).Equals((Cfg.Script.CT_CheckBoardLogic)(other as CT_CheckBoardLogic));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_CheckBoardLogic other)
		{
			int num = ((other == null) ? 6 : 5);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					num = ((((Cfg.Script.CT_CheckBoardLogic)(this)).Invert == ((Cfg.Script.CT_CheckBoardLogic)(other)).Invert) ? 0 : 1);
					break;
				case 9:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					num = ((((Cfg.Script.CT_CheckBoardLogic)(this)).Value == ((Cfg.Script.CT_CheckBoardLogic)(other)).Value) ? 7 : 3);
					break;
				case 0:
					num = ((((Cfg.Script.CT_CheckBoardLogic)(this)).CmpType != ((Cfg.Script.CT_CheckBoardLogic)(other)).CmpType) ? 9 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((other != this) ? 8 : 4);
					break;
				case 7:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 7:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					if (((Cfg.Script.CT_CheckBoardLogic)(this)).CmpType != ENumericCmpType.Equal)
					{
						num = 3;
						continue;
					}
					goto IL_0068;
				case 3:
					num2 ^= ((Cfg.Script.CT_CheckBoardLogic)(this)).CmpType.GetHashCode();
					goto IL_0068;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CT_CheckBoardLogic)(this)).Invert.GetHashCode()));
					goto IL_0033;
				default:
					num2 = 1;
					if (((Cfg.Script.CT_CheckBoardLogic)(this)).Invert)
					{
						num = 1;
						continue;
					}
					goto IL_0033;
				case 0:
					if (((Cfg.Script.CT_CheckBoardLogic)(this)).Value != 0)
					{
						num = 4;
						continue;
					}
					goto IL_013a;
				case 4:
					{
						num2 ^= ((Cfg.Script.CT_CheckBoardLogic)(this)).Value.GetHashCode();
						goto IL_013a;
					}
					IL_0068:
					num = 0;
					continue;
					IL_013a:
					num = 5;
					continue;
					IL_0033:
					num = 2;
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
						goto __obf_state_573_default;
			__obf_state_573_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CheckBoardLogic)(this)).CmpType));
				goto IL_00bf;
			__obf_state_573_4:
				if (((Cfg.Script.CT_CheckBoardLogic)(this)).CmpType != ENumericCmpType.Equal)
				{
					goto __obf_state_573_3;
				}
				goto IL_00bf;
			__obf_state_573_6:
				if (_unknownFields != null)
				{
					goto __obf_state_573_7;
				}
				return;
			__obf_state_573_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Script.CT_CheckBoardLogic)(this)).Value));
				goto IL_0155;
			__obf_state_573_1:
				if (((Cfg.Script.CT_CheckBoardLogic)(this)).Value != 0)
				{
					goto __obf_state_573_0;
				}
				goto IL_0155;
			__obf_state_573_default:
				if (((Cfg.Script.CT_CheckBoardLogic)(this)).Invert)
				{
					goto __obf_state_573_2;
				}
				goto IL_0070;
			__obf_state_573_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CheckBoardLogic)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0070;
			__obf_state_573_7:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0070:
				goto __obf_state_573_4;
			IL_00bf:
				goto __obf_state_573_1;
			IL_0155:
				goto __obf_state_573_6;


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
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Script.CT_CheckBoardLogic)(this)).Value));
					goto IL_011d;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Script.CT_CheckBoardLogic)(this)).Invert)
					{
						num = 2;
						continue;
					}
					goto IL_008d;
				case 2:
					num2 += 2;
					goto IL_008d;
				case 1:
					if (((Cfg.Script.CT_CheckBoardLogic)(this)).CmpType != ENumericCmpType.Equal)
					{
						num = 7;
						continue;
					}
					goto IL_0137;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 6:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 7:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CheckBoardLogic)(this)).CmpType))));
					goto IL_0137;
				case 4:
					{
						if (((Cfg.Script.CT_CheckBoardLogic)(this)).Value != 0)
						{
							num = 0;
							continue;
						}
						goto IL_011d;
					}
					IL_011d:
					num = 6;
					continue;
					IL_008d:
					num = 1;
					continue;
					IL_0137:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CT_CheckBoardLogic other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_574_default;
			__obf_state_574_5:
				((Cfg.Script.CT_CheckBoardLogic)(this)).Invert = ((((Cfg.Script.CT_CheckBoardLogic)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_002f;
			__obf_state_574_1:
				if (((Cfg.Script.CT_CheckBoardLogic)(other)).CmpType != ENumericCmpType.Equal)
				{
					goto __obf_state_574_0;
				}
				goto IL_003f;
			__obf_state_574_0:
				((Cfg.Script.CT_CheckBoardLogic)(this)).CmpType = (Cfg.Script.ENumericCmpType)((int)((Cfg.Script.CT_CheckBoardLogic)(other)).CmpType);
				goto IL_003f;
			__obf_state_574_default:
				if (((Cfg.Script.CT_CheckBoardLogic)(other)).Invert)
				{
					goto __obf_state_574_5;
				}
				goto IL_002f;
			__obf_state_574_2:
				((Cfg.Script.CT_CheckBoardLogic)(this)).Value = (((Cfg.Script.CT_CheckBoardLogic)(other)).Value);
				goto IL_004f;
			__obf_state_574_4:
				if (((Cfg.Script.CT_CheckBoardLogic)(other)).Value != 0)
				{
					goto __obf_state_574_2;
				}
				goto IL_004f;
			__obf_state_574_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_003f:
				goto __obf_state_574_4;
			IL_004f:
				goto __obf_state_574_6;
			IL_002f:
				goto __obf_state_574_1;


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
					case 6:
						((Cfg.Script.CT_CheckBoardLogic)(this)).Value = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						num = ((num2 == (uint)16) ? 7 : 5);
						continue;
					case 5:
						num = ((num2 != (uint)(24)) ? 4 : 6);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 7:
						((Cfg.Script.CT_CheckBoardLogic)(this)).CmpType = (Cfg.Script.ENumericCmpType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					default:
						num = ((num2 == (uint)8) ? 3 : 0);
						continue;
					case 3:
						((Cfg.Script.CT_CheckBoardLogic)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					}
					break;
				}
			}
		}
	}
}
