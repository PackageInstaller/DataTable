namespace Cfg.Script
{
	public sealed class CT_CheckRound : IMessage<CT_CheckRound>, IMessage, IEquatable<CT_CheckRound>, IDeepCloneable<CT_CheckRound>, IBufferMessage
	{
		private static readonly MessageParser<CT_CheckRound> _parser = new MessageParser<CT_CheckRound>(() => new CT_CheckRound());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		public const int CheckTypeFieldNumber = 2;

		private ERoundCheckType checkType_;

		public const int CmpTypeFieldNumber = 3;

		private ENumericCmpType cmpType_;

		public const int RoundNumFieldNumber = 4;

		private int roundNum_;

		[DebuggerNonUserCode]
		public static MessageParser<CT_CheckRound> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[ExprUtility.Xor((1470916642), (1470916667))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_CheckRound.Descriptor;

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
		public ERoundCheckType CheckType
		{
			get
			{
				return checkType_;
			}
			set
			{
				checkType_ = value;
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
		public int RoundNum
		{
			get
			{
				return roundNum_;
			}
			set
			{
				roundNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CT_CheckRound()
		{
		}

		[DebuggerNonUserCode]
		public CT_CheckRound(CT_CheckRound other)
			: this()
		{
			invert_ = other.invert_;
			checkType_ = other.checkType_;
			cmpType_ = other.cmpType_;
			roundNum_ = other.roundNum_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_CheckRound Clone()
		{
			return new CT_CheckRound(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_CheckRound)(this)).Equals((Cfg.Script.CT_CheckRound)(other as CT_CheckRound));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_CheckRound other)
		{
			int num = ((other != null) ? 7 : 11);
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((other != this) ? 4 : 3);
					break;
				case 10:
					num = ((((Cfg.Script.CT_CheckRound)(this)).CheckType != ((Cfg.Script.CT_CheckRound)(other)).CheckType) ? 9 : 6);
					break;
				case 2:
					return (byte)(0) != 0;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(1) != 0;
				case 5:
					return (byte)(0) != 0;
				case 1:
					num = ((((Cfg.Script.CT_CheckRound)(this)).RoundNum != ((Cfg.Script.CT_CheckRound)(other)).RoundNum) ? 8 : 0);
					break;
				case 6:
					num = ((((Cfg.Script.CT_CheckRound)(this)).CmpType == ((Cfg.Script.CT_CheckRound)(other)).CmpType) ? 1 : 5);
					break;
				case 4:
					num = ((((Cfg.Script.CT_CheckRound)(this)).Invert != ((Cfg.Script.CT_CheckRound)(other)).Invert) ? 2 : 10);
					break;
				case 8:
					return (byte)(0) != 0;
				case 0:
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
				case 8:
					if (((Cfg.Script.CT_CheckRound)(this)).CmpType != ENumericCmpType.Equal)
					{
						num = 9;
						continue;
					}
					goto IL_00a7;
				case 2:
					num2 ^= ((Cfg.Script.CT_CheckRound)(this)).CheckType.GetHashCode();
					goto IL_0053;
				case 1:
					num2 ^= ((Cfg.Script.CT_CheckRound)(this)).Invert.GetHashCode();
					goto IL_004a;
				case 6:
					if (((Cfg.Script.CT_CheckRound)(this)).CheckType != ERoundCheckType.FromStart)
					{
						num = 2;
						continue;
					}
					goto IL_0053;
				case 9:
					num2 ^= ((Cfg.Script.CT_CheckRound)(this)).CmpType.GetHashCode();
					goto IL_00a7;
				case 4:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					if (((Cfg.Script.CT_CheckRound)(this)).Invert)
					{
						num = 1;
						continue;
					}
					goto IL_004a;
				case 3:
					if (((Cfg.Script.CT_CheckRound)(this)).RoundNum != 0)
					{
						num = 7;
						continue;
					}
					goto IL_007a;
				case 7:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CT_CheckRound)(this)).RoundNum.GetHashCode()));
					goto IL_007a;
				case 5:
					{
						if (_unknownFields != null)
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_0053:
					num = 8;
					continue;
					IL_007a:
					num = 5;
					continue;
					IL_00a7:
					num = 3;
					continue;
					IL_004a:
					num = 6;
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
						goto __obf_state_500_default;
			__obf_state_500_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CheckRound)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0071;
			__obf_state_500_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CheckRound)(this)).CheckType));
				goto IL_017f;
			__obf_state_500_8:
				if (((Cfg.Script.CT_CheckRound)(this)).CheckType != ERoundCheckType.FromStart)
				{
					goto __obf_state_500_2;
				}
				goto IL_017f;
			__obf_state_500_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CheckRound)(this)).CmpType));
				goto IL_018a;
			__obf_state_500_1:
				if (((Cfg.Script.CT_CheckRound)(this)).RoundNum != 0)
				{
					goto __obf_state_500_7;
				}
				goto IL_011a;
			__obf_state_500_4:
				if (_unknownFields != null)
				{
					goto __obf_state_500_0;
				}
				return;
			__obf_state_500_default:
				if (((Cfg.Script.CT_CheckRound)(this)).Invert)
				{
					goto __obf_state_500_6;
				}
				goto IL_0071;
			__obf_state_500_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_500_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Script.CT_CheckRound)(this)).RoundNum));
				goto IL_011a;
			__obf_state_500_3:
				{
					if (((Cfg.Script.CT_CheckRound)(this)).CmpType != ENumericCmpType.Equal)
					{
						goto __obf_state_500_9;
					}
					goto IL_018a;
				}
			IL_0071:
				goto __obf_state_500_8;
			IL_017f:
				goto __obf_state_500_3;
			IL_011a:
				goto __obf_state_500_4;
			IL_018a:
				goto __obf_state_500_1;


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
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Script.CT_CheckRound)(this)).RoundNum));
					goto IL_01a7;
				case 3:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((Cfg.Script.CT_CheckRound)(this)).Invert)
					{
						num = 6;
						continue;
					}
					goto IL_0068;
				case 1:
					if (((Cfg.Script.CT_CheckRound)(this)).RoundNum != 0)
					{
						num = 4;
						continue;
					}
					goto IL_01a7;
				case 2:
					if (((Cfg.Script.CT_CheckRound)(this)).CmpType != ENumericCmpType.Equal)
					{
						num = 0;
						continue;
					}
					goto IL_0170;
				case 8:
					if (((Cfg.Script.CT_CheckRound)(this)).CheckType != ERoundCheckType.FromStart)
					{
						num = 7;
						continue;
					}
					goto IL_0121;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CheckRound)(this)).CmpType));
					goto IL_0170;
				case 9:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 7:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CheckRound)(this)).CheckType))));
					goto IL_0121;
				case 6:
					{
						num2 = ExprUtility.Add((num2), (2));
						goto IL_0068;
					}
					IL_0068:
					num = 8;
					continue;
					IL_0121:
					num = 2;
					continue;
					IL_0170:
					num = 1;
					continue;
					IL_01a7:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CT_CheckRound other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_501_default;
			__obf_state_501_4:
				((Cfg.Script.CT_CheckRound)(this)).Invert = ((((Cfg.Script.CT_CheckRound)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_007c;
			__obf_state_501_6:
				((Cfg.Script.CT_CheckRound)(this)).CheckType = (Cfg.Script.ERoundCheckType)((int)((Cfg.Script.CT_CheckRound)(other)).CheckType);
				goto IL_00e3;
			__obf_state_501_5:
				if (((Cfg.Script.CT_CheckRound)(other)).CmpType != ENumericCmpType.Equal)
				{
					goto __obf_state_501_1;
				}
				goto IL_0074;
			__obf_state_501_1:
				((Cfg.Script.CT_CheckRound)(this)).CmpType = (Cfg.Script.ENumericCmpType)((int)((Cfg.Script.CT_CheckRound)(other)).CmpType);
				goto IL_0074;
			__obf_state_501_7:
				if (((Cfg.Script.CT_CheckRound)(other)).RoundNum != 0)
				{
					goto __obf_state_501_3;
				}
				goto IL_012e;
			__obf_state_501_0:
				if (((Cfg.Script.CT_CheckRound)(other)).CheckType != ERoundCheckType.FromStart)
				{
					goto __obf_state_501_6;
				}
				goto IL_00e3;
			__obf_state_501_3:
				((Cfg.Script.CT_CheckRound)(this)).RoundNum = (((Cfg.Script.CT_CheckRound)(other)).RoundNum);
				goto IL_012e;
			__obf_state_501_default:
				if (((Cfg.Script.CT_CheckRound)(other)).Invert)
				{
					goto __obf_state_501_4;
				}
				goto IL_007c;
			__obf_state_501_8:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00e3:
				goto __obf_state_501_5;
			IL_012e:
				goto __obf_state_501_8;
			IL_007c:
				goto __obf_state_501_0;
			IL_0074:
				goto __obf_state_501_7;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						if (num2 != (uint)16)
						{
							goto IL_0197;
						}
						num = 3;
						continue;
					case 0:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 7 : 4);
						continue;
					case 4:
						if (num2 == (uint)32)
						{
							num = 8;
							continue;
						}
						goto IL_0197;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 8:
						((Cfg.Script.CT_CheckRound)(this)).RoundNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 <= (uint)16) ? 5 : 0);
						continue;
					case 5:
						num = ((num2 == (uint)8) ? 9 : 2);
						continue;
					case 7:
						((Cfg.Script.CT_CheckRound)(this)).CmpType = (Cfg.Script.ENumericCmpType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 3:
						((Cfg.Script.CT_CheckRound)(this)).CheckType = (Cfg.Script.ERoundCheckType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 9:
						((Cfg.Script.CT_CheckRound)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 1:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 10;
								continue;
							}
							return;
						}
						IL_0197:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}
