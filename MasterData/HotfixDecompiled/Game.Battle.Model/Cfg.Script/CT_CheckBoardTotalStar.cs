namespace Cfg.Script
{
	public sealed class CT_CheckBoardTotalStar : IMessage<CT_CheckBoardTotalStar>, IMessage, IEquatable<CT_CheckBoardTotalStar>, IDeepCloneable<CT_CheckBoardTotalStar>, IBufferMessage
	{
		private static readonly MessageParser<CT_CheckBoardTotalStar> _parser = new MessageParser<CT_CheckBoardTotalStar>(() => new CT_CheckBoardTotalStar());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		public const int CmpTypeFieldNumber = 2;

		private ENumericCmpType cmpType_;

		public const int ValueFieldNumber = 3;

		private int value_;

		[DebuggerNonUserCode]
		public static MessageParser<CT_CheckBoardTotalStar> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[50];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_CheckBoardTotalStar.Descriptor;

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
		public CT_CheckBoardTotalStar()
		{
		}

		[DebuggerNonUserCode]
		public CT_CheckBoardTotalStar(CT_CheckBoardTotalStar other)
			: this()
		{
			invert_ = other.invert_;
			cmpType_ = other.cmpType_;
			value_ = other.value_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_CheckBoardTotalStar Clone()
		{
			return new CT_CheckBoardTotalStar(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_CheckBoardTotalStar)(this)).Equals((Cfg.Script.CT_CheckBoardTotalStar)(other as CT_CheckBoardTotalStar));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_CheckBoardTotalStar other)
		{
			int num = ((other == null) ? 5 : 2);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)(0) != 0;
				case 8:
					return (byte)(1) != 0;
				case 0:
					num = ((((Cfg.Script.CT_CheckBoardTotalStar)(this)).CmpType == ((Cfg.Script.CT_CheckBoardTotalStar)(other)).CmpType) ? 9 : 6);
					break;
				case 2:
					num = ((other != this) ? 4 : 8);
					break;
				case 9:
					num = ((((Cfg.Script.CT_CheckBoardTotalStar)(this)).Value != ((Cfg.Script.CT_CheckBoardTotalStar)(other)).Value) ? 3 : 7);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((((Cfg.Script.CT_CheckBoardTotalStar)(this)).Invert != ((Cfg.Script.CT_CheckBoardTotalStar)(other)).Invert) ? 1 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 7:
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
				case 6:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Script.CT_CheckBoardTotalStar)(this)).Invert)
					{
						num = 2;
						continue;
					}
					goto IL_00f8;
				case 3:
					num2 ^= ((Cfg.Script.CT_CheckBoardTotalStar)(this)).CmpType.GetHashCode();
					goto IL_00b0;
				case 1:
					if (((Cfg.Script.CT_CheckBoardTotalStar)(this)).CmpType != ENumericCmpType.Equal)
					{
						num = 3;
						continue;
					}
					goto IL_00b0;
				case 7:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 0:
					num2 ^= ((Cfg.Script.CT_CheckBoardTotalStar)(this)).Value.GetHashCode();
					goto IL_014c;
				case 5:
					if (((Cfg.Script.CT_CheckBoardTotalStar)(this)).Value != 0)
					{
						num = 0;
						continue;
					}
					goto IL_014c;
				case 2:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Script.CT_CheckBoardTotalStar)(this)).Invert.GetHashCode()));
						goto IL_00f8;
					}
					IL_014c:
					num = 6;
					continue;
					IL_00f8:
					num = 1;
					continue;
					IL_00b0:
					num = 5;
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
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 7:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 6:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					return;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CheckBoardTotalStar)(this)).CmpType));
					goto IL_0091;
				case 0:
					if (((Cfg.Script.CT_CheckBoardTotalStar)(this)).Value != 0)
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Script.CT_CheckBoardTotalStar)(this)).Value));
					break;
				default:
					if (((Cfg.Script.CT_CheckBoardTotalStar)(this)).Invert)
					{
						num = 2;
						continue;
					}
					goto IL_014b;
				case 2:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CheckBoardTotalStar)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
					goto IL_014b;
				case 1:
					{
						if (((Cfg.Script.CT_CheckBoardTotalStar)(this)).CmpType != ENumericCmpType.Equal)
						{
							num = 3;
							continue;
						}
						goto IL_0091;
					}
					IL_0091:
					num = 0;
					continue;
					IL_014b:
					num = 1;
					continue;
				}
				num = 6;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CheckBoardTotalStar)(this)).CmpType));
					goto IL_009a;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Script.CT_CheckBoardTotalStar)(this)).Value));
					goto IL_005f;
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (2));
					goto IL_010a;
				case 5:
					if (((Cfg.Script.CT_CheckBoardTotalStar)(this)).Value != 0)
					{
						num = 2;
						continue;
					}
					goto IL_005f;
				default:
					num2 = 0;
					if (((Cfg.Script.CT_CheckBoardTotalStar)(this)).Invert)
					{
						num = 1;
						continue;
					}
					goto IL_010a;
				case 4:
					if (((Cfg.Script.CT_CheckBoardTotalStar)(this)).CmpType != ENumericCmpType.Equal)
					{
						num = 7;
						continue;
					}
					goto IL_009a;
				case 3:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_005f:
					num = 0;
					continue;
					IL_010a:
					num = 4;
					continue;
					IL_009a:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CT_CheckBoardTotalStar other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_549_default;
			__obf_state_549_6:
				if (((Cfg.Script.CT_CheckBoardTotalStar)(other)).CmpType != ENumericCmpType.Equal)
				{
					goto __obf_state_549_3;
				}
				goto IL_006c;
			__obf_state_549_4:
				((Cfg.Script.CT_CheckBoardTotalStar)(this)).Invert = ((((Cfg.Script.CT_CheckBoardTotalStar)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0054;
			__obf_state_549_1:
				((Cfg.Script.CT_CheckBoardTotalStar)(this)).Value = (((Cfg.Script.CT_CheckBoardTotalStar)(other)).Value);
				goto IL_002f;
			__obf_state_549_3:
				((Cfg.Script.CT_CheckBoardTotalStar)(this)).CmpType = (Cfg.Script.ENumericCmpType)((int)((Cfg.Script.CT_CheckBoardTotalStar)(other)).CmpType);
				goto IL_006c;
			__obf_state_549_0:
				if (((Cfg.Script.CT_CheckBoardTotalStar)(other)).Value != 0)
				{
					goto __obf_state_549_1;
				}
				goto IL_002f;
			__obf_state_549_default:
				if (((Cfg.Script.CT_CheckBoardTotalStar)(other)).Invert)
				{
					goto __obf_state_549_4;
				}
				goto IL_0054;
			__obf_state_549_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_006c:
				goto __obf_state_549_0;
			IL_002f:
				goto __obf_state_549_2;
			IL_0054:
				goto __obf_state_549_6;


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
						((Cfg.Script.CT_CheckBoardTotalStar)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 5:
						((Cfg.Script.CT_CheckBoardTotalStar)(this)).Value = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						num = ((num2 == (uint)16) ? 7 : 4);
						continue;
					case 7:
						((Cfg.Script.CT_CheckBoardTotalStar)(this)).CmpType = (Cfg.Script.ENumericCmpType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					default:
						num = ((num2 != (uint)8) ? 0 : 6);
						continue;
					case 4:
						num = ((num2 != (uint)(24)) ? 3 : 5);
						continue;
					}
					break;
				}
			}
		}
	}
}
