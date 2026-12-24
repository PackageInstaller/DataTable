namespace Cfg.Script
{
	public sealed class CT_CheckTeamPerception : IMessage<CT_CheckTeamPerception>, IMessage, IEquatable<CT_CheckTeamPerception>, IDeepCloneable<CT_CheckTeamPerception>, IBufferMessage
	{
		private static readonly MessageParser<CT_CheckTeamPerception> _parser = new MessageParser<CT_CheckTeamPerception>(() => new CT_CheckTeamPerception());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		public const int CmpTypeFieldNumber = 2;

		private ENumericCmpType cmpType_;

		public const int ValueFieldNumber = 3;

		private int value_;

		[DebuggerNonUserCode]
		public static MessageParser<CT_CheckTeamPerception> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[65];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_CheckTeamPerception.Descriptor;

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
		public CT_CheckTeamPerception()
		{
		}

		[DebuggerNonUserCode]
		public CT_CheckTeamPerception(CT_CheckTeamPerception other)
			: this()
		{
			invert_ = other.invert_;
			cmpType_ = other.cmpType_;
			value_ = other.value_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_CheckTeamPerception Clone()
		{
			return new CT_CheckTeamPerception(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_CheckTeamPerception)(this)).Equals((Cfg.Script.CT_CheckTeamPerception)(other as CT_CheckTeamPerception));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_CheckTeamPerception other)
		{
			int num = ((other == null) ? 8 : 9);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((((Cfg.Script.CT_CheckTeamPerception)(this)).Invert != ((Cfg.Script.CT_CheckTeamPerception)(other)).Invert) ? 4 : 7);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					num = ((other == this) ? 5 : 0);
					break;
				case 1:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(0) != 0;
				case 2:
					num = ((((Cfg.Script.CT_CheckTeamPerception)(this)).Value == ((Cfg.Script.CT_CheckTeamPerception)(other)).Value) ? 6 : 3);
					break;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					num = ((((Cfg.Script.CT_CheckTeamPerception)(this)).CmpType == ((Cfg.Script.CT_CheckTeamPerception)(other)).CmpType) ? 2 : 1);
					break;
				case 6:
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
				case 7:
					num2 ^= ((Cfg.Script.CT_CheckTeamPerception)(this)).CmpType.GetHashCode();
					goto IL_00a7;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((Cfg.Script.CT_CheckTeamPerception)(this)).Invert)
					{
						num = 1;
						continue;
					}
					goto IL_0110;
				case 6:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CT_CheckTeamPerception)(this)).Value.GetHashCode()));
					goto IL_0030;
				case 4:
					if (((Cfg.Script.CT_CheckTeamPerception)(this)).CmpType != ENumericCmpType.Equal)
					{
						num = 7;
						continue;
					}
					goto IL_00a7;
				case 5:
					if (((Cfg.Script.CT_CheckTeamPerception)(this)).Value != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0030;
				case 1:
					{
						num2 ^= ((Cfg.Script.CT_CheckTeamPerception)(this)).Invert.GetHashCode();
						goto IL_0110;
					}
					IL_00a7:
					num = 5;
					continue;
					IL_0030:
					num = 2;
					continue;
					IL_0110:
					num = 4;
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
						goto __obf_state_575_default;
			__obf_state_575_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_575_2:
				if (_unknownFields != null)
				{
					goto __obf_state_575_3;
				}
				return;
			__obf_state_575_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Script.CT_CheckTeamPerception)(this)).Value));
				goto IL_010b;
			__obf_state_575_4:
				if (((Cfg.Script.CT_CheckTeamPerception)(this)).Value != 0)
				{
					goto __obf_state_575_6;
				}
				goto IL_010b;
			__obf_state_575_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CheckTeamPerception)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0142;
			__obf_state_575_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CheckTeamPerception)(this)).CmpType));
				goto IL_0047;
			__obf_state_575_0:
				if (((Cfg.Script.CT_CheckTeamPerception)(this)).CmpType != ENumericCmpType.Equal)
				{
					goto __obf_state_575_7;
				}
				goto IL_0047;
			__obf_state_575_default:
				{
					if (((Cfg.Script.CT_CheckTeamPerception)(this)).Invert)
					{
						goto __obf_state_575_1;
					}
					goto IL_0142;
				}
			IL_010b:
				goto __obf_state_575_2;
			IL_0047:
				goto __obf_state_575_4;
			IL_0142:
				goto __obf_state_575_0;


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
				case 1:
					if (((Cfg.Script.CT_CheckTeamPerception)(this)).Value != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00ac;
				case 7:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					num2 += 2;
					goto IL_0159;
				case 5:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Script.CT_CheckTeamPerception)(this)).Value));
					goto IL_00ac;
				case 3:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CheckTeamPerception)(this)).CmpType))));
					goto IL_00c2;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Script.CT_CheckTeamPerception)(this)).Invert)
					{
						num = 4;
						continue;
					}
					goto IL_0159;
				case 6:
					{
						if (((Cfg.Script.CT_CheckTeamPerception)(this)).CmpType != ENumericCmpType.Equal)
						{
							num = 3;
							continue;
						}
						goto IL_00c2;
					}
					IL_00c2:
					num = 1;
					continue;
					IL_00ac:
					num = 5;
					continue;
					IL_0159:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CT_CheckTeamPerception other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_576_default;
			__obf_state_576_4:
				if (((Cfg.Script.CT_CheckTeamPerception)(other)).CmpType != ENumericCmpType.Equal)
				{
					goto __obf_state_576_6;
				}
				goto IL_0037;
			__obf_state_576_default:
				if (((Cfg.Script.CT_CheckTeamPerception)(other)).Invert)
				{
					goto __obf_state_576_3;
				}
				goto IL_008e;
			__obf_state_576_6:
				((Cfg.Script.CT_CheckTeamPerception)(this)).CmpType = (Cfg.Script.ENumericCmpType)((int)((Cfg.Script.CT_CheckTeamPerception)(other)).CmpType);
				goto IL_0037;
			__obf_state_576_3:
				((Cfg.Script.CT_CheckTeamPerception)(this)).Invert = ((((Cfg.Script.CT_CheckTeamPerception)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_008e;
			__obf_state_576_2:
				((Cfg.Script.CT_CheckTeamPerception)(this)).Value = (((Cfg.Script.CT_CheckTeamPerception)(other)).Value);
				goto IL_0099;
			__obf_state_576_5:
				if (((Cfg.Script.CT_CheckTeamPerception)(other)).Value != 0)
				{
					goto __obf_state_576_2;
				}
				goto IL_0099;
			__obf_state_576_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0099:
				goto __obf_state_576_0;
			IL_0037:
				goto __obf_state_576_5;
			IL_008e:
				goto __obf_state_576_4;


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
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 4 : 7);
						continue;
					case 4:
						((Cfg.Script.CT_CheckTeamPerception)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 2:
						((Cfg.Script.CT_CheckTeamPerception)(this)).CmpType = (Cfg.Script.ENumericCmpType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 7:
						num = ((num2 != (uint)16) ? 5 : 2);
						continue;
					case 5:
						num = ((num2 == (uint)(24)) ? 6 : 3);
						continue;
					case 6:
						((Cfg.Script.CT_CheckTeamPerception)(this)).Value = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
