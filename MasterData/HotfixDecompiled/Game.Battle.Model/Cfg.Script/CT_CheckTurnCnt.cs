namespace Cfg.Script
{
	public sealed class CT_CheckTurnCnt : IMessage<CT_CheckTurnCnt>, IMessage, IEquatable<CT_CheckTurnCnt>, IDeepCloneable<CT_CheckTurnCnt>, IBufferMessage
	{
		private static readonly MessageParser<CT_CheckTurnCnt> _parser = new MessageParser<CT_CheckTurnCnt>(() => new CT_CheckTurnCnt());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		public const int CntFieldNumber = 2;

		private int cnt_;

		public const int CmpTypeFieldNumber = 3;

		private ENumericCmpType cmpType_;

		[DebuggerNonUserCode]
		public static MessageParser<CT_CheckTurnCnt> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[35];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_CheckTurnCnt.Descriptor;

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
		public int Cnt
		{
			get
			{
				return cnt_;
			}
			set
			{
				cnt_ = value;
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
		public CT_CheckTurnCnt()
		{
		}

		[DebuggerNonUserCode]
		public CT_CheckTurnCnt(CT_CheckTurnCnt other)
			: this()
		{
			invert_ = other.invert_;
			cnt_ = other.cnt_;
			cmpType_ = other.cmpType_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_CheckTurnCnt Clone()
		{
			return new CT_CheckTurnCnt(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_CheckTurnCnt)(this)).Equals((Cfg.Script.CT_CheckTurnCnt)(other as CT_CheckTurnCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_CheckTurnCnt other)
		{
			int num = ((other != null) ? 8 : 2);
			while (true)
			{
				switch (num)
				{
				case 8:
					num = ((other == this) ? 9 : 3);
					break;
				case 0:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Script.CT_CheckTurnCnt)(this)).Invert == ((Cfg.Script.CT_CheckTurnCnt)(other)).Invert) ? 5 : 6);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)(0) != 0;
				case 1:
					num = ((((Cfg.Script.CT_CheckTurnCnt)(this)).CmpType == ((Cfg.Script.CT_CheckTurnCnt)(other)).CmpType) ? 4 : 0);
					break;
				case 9:
					return (byte)(1) != 0;
				case 5:
					num = ((((Cfg.Script.CT_CheckTurnCnt)(this)).Cnt == ((Cfg.Script.CT_CheckTurnCnt)(other)).Cnt) ? 1 : 7);
					break;
				case 7:
					return (byte)(0) != 0;
				case 4:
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
				case 5:
					if (((Cfg.Script.CT_CheckTurnCnt)(this)).Cnt != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00ab;
				case 2:
					num2 ^= ((Cfg.Script.CT_CheckTurnCnt)(this)).CmpType.GetHashCode();
					goto IL_0137;
				case 1:
					num2 ^= ((Cfg.Script.CT_CheckTurnCnt)(this)).Invert.GetHashCode();
					goto IL_0033;
				case 3:
					num2 ^= ((Cfg.Script.CT_CheckTurnCnt)(this)).Cnt.GetHashCode();
					goto IL_00ab;
				case 6:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Script.CT_CheckTurnCnt)(this)).Invert)
					{
						num = 1;
						continue;
					}
					goto IL_0033;
				case 4:
					if (((Cfg.Script.CT_CheckTurnCnt)(this)).CmpType != ENumericCmpType.Equal)
					{
						num = 2;
						continue;
					}
					goto IL_0137;
				case 7:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0137:
					num = 6;
					continue;
					IL_00ab:
					num = 4;
					continue;
					IL_0033:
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
						goto __obf_state_520_default;
			__obf_state_520_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Script.CT_CheckTurnCnt)(this)).Cnt));
				goto IL_00cf;
			__obf_state_520_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CheckTurnCnt)(this)).CmpType));
				goto IL_014f;
			__obf_state_520_5:
				if (((Cfg.Script.CT_CheckTurnCnt)(this)).CmpType != ENumericCmpType.Equal)
				{
					goto __obf_state_520_0;
				}
				goto IL_014f;
			__obf_state_520_1:
				if (_unknownFields != null)
				{
					goto __obf_state_520_7;
				}
				return;
			__obf_state_520_default:
				if (((Cfg.Script.CT_CheckTurnCnt)(this)).Invert)
				{
					goto __obf_state_520_2;
				}
				goto IL_0059;
			__obf_state_520_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_520_6:
				if (((Cfg.Script.CT_CheckTurnCnt)(this)).Cnt != 0)
				{
					goto __obf_state_520_3;
				}
				goto IL_00cf;
			__obf_state_520_2:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CheckTurnCnt)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0059;
				}
			IL_014f:
				goto __obf_state_520_1;
			IL_0059:
				goto __obf_state_520_6;
			IL_00cf:
				goto __obf_state_520_5;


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
					if (((Cfg.Script.CT_CheckTurnCnt)(this)).Cnt != 0)
					{
						num = 7;
						continue;
					}
					goto IL_002e;
				case 4:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 2:
					num2 += 2;
					goto IL_005f;
				default:
					num2 = 0;
					if (((Cfg.Script.CT_CheckTurnCnt)(this)).Invert)
					{
						num = 2;
						continue;
					}
					goto IL_005f;
				case 7:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Script.CT_CheckTurnCnt)(this)).Cnt))));
					goto IL_002e;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CheckTurnCnt)(this)).CmpType))))));
					goto IL_0120;
				case 6:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					{
						if (((Cfg.Script.CT_CheckTurnCnt)(this)).CmpType != ENumericCmpType.Equal)
						{
							num = 3;
							continue;
						}
						goto IL_0120;
					}
					IL_002e:
					num = 5;
					continue;
					IL_0120:
					num = 4;
					continue;
					IL_005f:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CT_CheckTurnCnt other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_521_default;
			__obf_state_521_5:
				((Cfg.Script.CT_CheckTurnCnt)(this)).CmpType = (Cfg.Script.ENumericCmpType)((int)((Cfg.Script.CT_CheckTurnCnt)(other)).CmpType);
				goto IL_0086;
			__obf_state_521_0:
				((Cfg.Script.CT_CheckTurnCnt)(this)).Cnt = (((Cfg.Script.CT_CheckTurnCnt)(other)).Cnt);
				goto IL_0067;
			__obf_state_521_default:
				if (((Cfg.Script.CT_CheckTurnCnt)(other)).Invert)
				{
					goto __obf_state_521_2;
				}
				goto IL_006f;
			__obf_state_521_6:
				if (((Cfg.Script.CT_CheckTurnCnt)(other)).Cnt != 0)
				{
					goto __obf_state_521_0;
				}
				goto IL_0067;
			__obf_state_521_3:
				if (((Cfg.Script.CT_CheckTurnCnt)(other)).CmpType != ENumericCmpType.Equal)
				{
					goto __obf_state_521_5;
				}
				goto IL_0086;
			__obf_state_521_2:
				((Cfg.Script.CT_CheckTurnCnt)(this)).Invert = ((((Cfg.Script.CT_CheckTurnCnt)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_006f;
			__obf_state_521_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0067:
				goto __obf_state_521_3;
			IL_0086:
				goto __obf_state_521_1;
			IL_006f:
				goto __obf_state_521_6;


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
					case 6:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 3 : 4);
						continue;
					case 0:
						((Cfg.Script.CT_CheckTurnCnt)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						num = ((num2 != (uint)16) ? 6 : 7);
						continue;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 7:
						((Cfg.Script.CT_CheckTurnCnt)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((Cfg.Script.CT_CheckTurnCnt)(this)).CmpType = (Cfg.Script.ENumericCmpType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					default:
						num = ((num2 == (uint)8) ? 0 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
