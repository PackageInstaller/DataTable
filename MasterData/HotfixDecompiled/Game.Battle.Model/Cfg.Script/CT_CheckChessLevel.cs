namespace Cfg.Script
{
	public sealed class CT_CheckChessLevel : IMessage<CT_CheckChessLevel>, IMessage, IEquatable<CT_CheckChessLevel>, IDeepCloneable<CT_CheckChessLevel>, IBufferMessage
	{
		private static readonly MessageParser<CT_CheckChessLevel> _parser = new MessageParser<CT_CheckChessLevel>(() => new CT_CheckChessLevel());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		public const int CheckRangeFieldNumber = 2;

		private EChessCheckRange checkRange_;

		public const int LogicTypeFieldNumber = 3;

		private ECheckLogicType logicType_;

		public const int CmpTypeFieldNumber = 4;

		private ENumericCmpType cmpType_;

		public const int ValueFieldNumber = 5;

		private int value_;

		[DebuggerNonUserCode]
		public static MessageParser<CT_CheckChessLevel> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[52];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_CheckChessLevel.Descriptor;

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
		public CT_CheckChessLevel()
		{
		}

		[DebuggerNonUserCode]
		public CT_CheckChessLevel(CT_CheckChessLevel other)
			: this()
		{
			invert_ = other.invert_;
			checkRange_ = other.checkRange_;
			logicType_ = other.logicType_;
			cmpType_ = other.cmpType_;
			value_ = other.value_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_CheckChessLevel Clone()
		{
			return new CT_CheckChessLevel(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_CheckChessLevel)(this)).Equals((Cfg.Script.CT_CheckChessLevel)(other as CT_CheckChessLevel));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_CheckChessLevel other)
		{
			int num = ((other == null) ? 4 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 11:
					return (byte)(0) != 0;
				case 2:
					num = ((((Cfg.Script.CT_CheckChessLevel)(this)).CheckRange == ((Cfg.Script.CT_CheckChessLevel)(other)).CheckRange) ? 10 : 11);
					break;
				case 9:
					num = ((((Cfg.Script.CT_CheckChessLevel)(this)).CmpType == ((Cfg.Script.CT_CheckChessLevel)(other)).CmpType) ? 0 : 12);
					break;
				case 6:
					return (byte)(0) != 0;
				case 3:
					num = ((other != this) ? 1 : 7);
					break;
				case 7:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 10:
					num = ((((Cfg.Script.CT_CheckChessLevel)(this)).LogicType == ((Cfg.Script.CT_CheckChessLevel)(other)).LogicType) ? 9 : 13);
					break;
				case 0:
					num = ((((Cfg.Script.CT_CheckChessLevel)(this)).Value != ((Cfg.Script.CT_CheckChessLevel)(other)).Value) ? 5 : 8);
					break;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((Cfg.Script.CT_CheckChessLevel)(this)).Invert == ((Cfg.Script.CT_CheckChessLevel)(other)).Invert) ? 2 : 6);
					break;
				case 12:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 10;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					if (((Cfg.Script.CT_CheckChessLevel)(this)).CmpType != ENumericCmpType.Equal)
					{
						num = 7;
						continue;
					}
					goto IL_01ee;
				case 7:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CT_CheckChessLevel)(this)).CmpType.GetHashCode()));
					goto IL_01ee;
				case 4:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Script.CT_CheckChessLevel)(this)).Invert)
					{
						num = 6;
						continue;
					}
					goto IL_0123;
				case 3:
					if (((Cfg.Script.CT_CheckChessLevel)(this)).LogicType != ECheckLogicType.Any)
					{
						num = 8;
						continue;
					}
					goto IL_00bd;
				case 2:
					if (((Cfg.Script.CT_CheckChessLevel)(this)).Value != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0150;
				case 6:
					num2 ^= ((Cfg.Script.CT_CheckChessLevel)(this)).Invert.GetHashCode();
					goto IL_0123;
				case 0:
					num2 ^= ((Cfg.Script.CT_CheckChessLevel)(this)).CheckRange.GetHashCode();
					goto IL_01e2;
				case 5:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CT_CheckChessLevel)(this)).Value.GetHashCode()));
					goto IL_0150;
				case 8:
					num2 ^= ((Cfg.Script.CT_CheckChessLevel)(this)).LogicType.GetHashCode();
					goto IL_00bd;
				case 1:
					if (((Cfg.Script.CT_CheckChessLevel)(this)).CheckRange != EChessCheckRange.Self)
					{
						num = 0;
						continue;
					}
					goto IL_01e2;
				case 9:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_01e2:
					num = 3;
					continue;
					IL_01ee:
					num = 2;
					continue;
					IL_0150:
					num = 4;
					continue;
					IL_00bd:
					num = 11;
					continue;
					IL_0123:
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
						goto __obf_state_551_default;
			__obf_state_551_2:
				if (((Cfg.Script.CT_CheckChessLevel)(this)).CheckRange != EChessCheckRange.Self)
				{
					goto __obf_state_551_10;
				}
				goto IL_0202;
			__obf_state_551_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CheckChessLevel)(this)).CheckRange));
				goto IL_0202;
			__obf_state_551_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Script.CT_CheckChessLevel)(this)).Value));
				goto IL_00f0;
			__obf_state_551_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_551_11:
				if (_unknownFields != null)
				{
					goto __obf_state_551_5;
				}
				return;
			__obf_state_551_6:
				if (((Cfg.Script.CT_CheckChessLevel)(this)).LogicType != ECheckLogicType.Any)
				{
					goto __obf_state_551_4;
				}
				goto IL_0143;
			__obf_state_551_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CheckChessLevel)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
				goto IL_020d;
			__obf_state_551_0:
				if (((Cfg.Script.CT_CheckChessLevel)(this)).CmpType != ENumericCmpType.Equal)
				{
					goto __obf_state_551_7;
				}
				goto IL_0223;
			__obf_state_551_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CheckChessLevel)(this)).CmpType));
				goto IL_0223;
			__obf_state_551_default:
				if (((Cfg.Script.CT_CheckChessLevel)(this)).Invert)
				{
					goto __obf_state_551_8;
				}
				goto IL_020d;
			__obf_state_551_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CheckChessLevel)(this)).LogicType));
				goto IL_0143;
			__obf_state_551_9:
				{
					if (((Cfg.Script.CT_CheckChessLevel)(this)).Value != 0)
					{
						goto __obf_state_551_1;
					}
					goto IL_00f0;
				}
			IL_00f0:
				goto __obf_state_551_11;
			IL_0223:
				goto __obf_state_551_9;
			IL_020d:
				goto __obf_state_551_2;
			IL_0143:
				goto __obf_state_551_0;
			IL_0202:
				goto __obf_state_551_6;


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
				case 9:
					if (((Cfg.Script.CT_CheckChessLevel)(this)).LogicType != ECheckLogicType.Any)
					{
						num = 1;
						continue;
					}
					goto IL_01f4;
				case 5:
					if (((Cfg.Script.CT_CheckChessLevel)(this)).CmpType != ENumericCmpType.Equal)
					{
						num = 4;
						continue;
					}
					goto IL_0049;
				case 6:
					num2 = ExprUtility.Add((num2), (2));
					goto IL_007a;
				case 7:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CheckChessLevel)(this)).CheckRange))));
					goto IL_0142;
				case 8:
					if (((Cfg.Script.CT_CheckChessLevel)(this)).CheckRange != EChessCheckRange.Self)
					{
						num = 7;
						continue;
					}
					goto IL_0142;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CheckChessLevel)(this)).CmpType));
					goto IL_0049;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CheckChessLevel)(this)).LogicType))));
					goto IL_01f4;
				case 11:
					if (_unknownFields != null)
					{
						num = 10;
						continue;
					}
					break;
				case 10:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Script.CT_CheckChessLevel)(this)).Value));
					goto IL_01ff;
				default:
					num2 = 0;
					if (((Cfg.Script.CT_CheckChessLevel)(this)).Invert)
					{
						num = 6;
						continue;
					}
					goto IL_007a;
				case 2:
					{
						if (((Cfg.Script.CT_CheckChessLevel)(this)).Value != 0)
						{
							num = 0;
							continue;
						}
						goto IL_01ff;
					}
					IL_01f4:
					num = 5;
					continue;
					IL_01ff:
					num = 11;
					continue;
					IL_0049:
					num = 2;
					continue;
					IL_0142:
					num = 9;
					continue;
					IL_007a:
					num = 8;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CT_CheckChessLevel other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_552_default;
			__obf_state_552_4:
				((Cfg.Script.CT_CheckChessLevel)(this)).LogicType = (Cfg.Script.ECheckLogicType)((int)((Cfg.Script.CT_CheckChessLevel)(other)).LogicType);
				goto IL_011e;
			__obf_state_552_7:
				if (((Cfg.Script.CT_CheckChessLevel)(other)).CmpType != ENumericCmpType.Equal)
				{
					goto __obf_state_552_2;
				}
				goto IL_0179;
			__obf_state_552_1:
				((Cfg.Script.CT_CheckChessLevel)(this)).Value = (((Cfg.Script.CT_CheckChessLevel)(other)).Value);
				goto IL_00ee;
			__obf_state_552_3:
				((Cfg.Script.CT_CheckChessLevel)(this)).CheckRange = (Cfg.Script.EChessCheckRange)((int)((Cfg.Script.CT_CheckChessLevel)(other)).CheckRange);
				goto IL_0104;
			__obf_state_552_10:
				if (((Cfg.Script.CT_CheckChessLevel)(other)).Value != 0)
				{
					goto __obf_state_552_1;
				}
				goto IL_00ee;
			__obf_state_552_2:
				((Cfg.Script.CT_CheckChessLevel)(this)).CmpType = (Cfg.Script.ENumericCmpType)((int)((Cfg.Script.CT_CheckChessLevel)(other)).CmpType);
				goto IL_0179;
			__obf_state_552_0:
				if (((Cfg.Script.CT_CheckChessLevel)(other)).LogicType != ECheckLogicType.Any)
				{
					goto __obf_state_552_4;
				}
				goto IL_011e;
			__obf_state_552_default:
				if (((Cfg.Script.CT_CheckChessLevel)(other)).Invert)
				{
					goto __obf_state_552_5;
				}
				goto IL_015b;
			__obf_state_552_5:
				((Cfg.Script.CT_CheckChessLevel)(this)).Invert = ((((Cfg.Script.CT_CheckChessLevel)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_015b;
			__obf_state_552_9:
				if (((Cfg.Script.CT_CheckChessLevel)(other)).CheckRange != EChessCheckRange.Self)
				{
					goto __obf_state_552_3;
				}
				goto IL_0104;
			__obf_state_552_8:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_011e:
				goto __obf_state_552_7;
			IL_015b:
				goto __obf_state_552_9;
			IL_0179:
				goto __obf_state_552_10;
			IL_0104:
				goto __obf_state_552_0;
			IL_00ee:
				goto __obf_state_552_8;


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
				int num = 6;
				while (true)
				{
					switch (num)
					{
					case 11:
						((Cfg.Script.CT_CheckChessLevel)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 10;
						continue;
					default:
						num = ((num2 <= (uint)16) ? 12 : 4);
						continue;
					case 3:
						if (num2 != (uint)ExprUtility.Add((878968331), (-878968291)))
						{
							goto IL_00dd;
						}
						num = 9;
						continue;
					case 5:
						((Cfg.Script.CT_CheckChessLevel)(this)).CmpType = (Cfg.Script.ENumericCmpType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 4:
						num = ((num2 != (uint)(24)) ? 7 : 8);
						continue;
					case 1:
						((Cfg.Script.CT_CheckChessLevel)(this)).CheckRange = (Cfg.Script.EChessCheckRange)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 12:
						num = ((num2 != (uint)8) ? 0 : 11);
						continue;
					case 9:
						((Cfg.Script.CT_CheckChessLevel)(this)).Value = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						num = ((num2 != (uint)32) ? 3 : 5);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 8:
						((Cfg.Script.CT_CheckChessLevel)(this)).LogicType = (Cfg.Script.ECheckLogicType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 0:
						{
							if (num2 == (uint)16)
							{
								num = 1;
								continue;
							}
							goto IL_00dd;
						}
						IL_00dd:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
