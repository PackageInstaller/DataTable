namespace Cfg.Script
{
	public sealed class CT_CompareTeamMemberNum : IMessage<CT_CompareTeamMemberNum>, IMessage, IEquatable<CT_CompareTeamMemberNum>, IDeepCloneable<CT_CompareTeamMemberNum>, IBufferMessage
	{
		private static readonly MessageParser<CT_CompareTeamMemberNum> _parser = new MessageParser<CT_CompareTeamMemberNum>(() => new CT_CompareTeamMemberNum());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		public const int CmpTypeFieldNumber = 2;

		private ENumericCmpType cmpType_;

		public const int ValueFieldNumber = 3;

		private int value_;

		[DebuggerNonUserCode]
		public static MessageParser<CT_CompareTeamMemberNum> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[23];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_CompareTeamMemberNum.Descriptor;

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
		public CT_CompareTeamMemberNum()
		{
		}

		[DebuggerNonUserCode]
		public CT_CompareTeamMemberNum(CT_CompareTeamMemberNum other)
			: this()
		{
			invert_ = other.invert_;
			cmpType_ = other.cmpType_;
			value_ = other.value_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_CompareTeamMemberNum Clone()
		{
			return new CT_CompareTeamMemberNum(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_CompareTeamMemberNum)(this)).Equals((Cfg.Script.CT_CompareTeamMemberNum)(other as CT_CompareTeamMemberNum));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_CompareTeamMemberNum other)
		{
			int num = ((other != null) ? 3 : 7);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(0) != 0;
				case 3:
					num = ((other == this) ? 9 : 5);
					break;
				case 1:
					num = ((((Cfg.Script.CT_CompareTeamMemberNum)(this)).Value == ((Cfg.Script.CT_CompareTeamMemberNum)(other)).Value) ? 6 : 2);
					break;
				case 5:
					num = ((((Cfg.Script.CT_CompareTeamMemberNum)(this)).Invert == ((Cfg.Script.CT_CompareTeamMemberNum)(other)).Invert) ? 8 : 0);
					break;
				case 8:
					num = ((((Cfg.Script.CT_CompareTeamMemberNum)(this)).CmpType != ((Cfg.Script.CT_CompareTeamMemberNum)(other)).CmpType) ? 4 : 1);
					break;
				case 9:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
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
				case 4:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CT_CompareTeamMemberNum)(this)).Invert.GetHashCode()));
					goto IL_0045;
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CT_CompareTeamMemberNum)(this)).CmpType.GetHashCode()));
					goto IL_0125;
				case 1:
					if (((Cfg.Script.CT_CompareTeamMemberNum)(this)).CmpType != ENumericCmpType.Equal)
					{
						num = 2;
						continue;
					}
					goto IL_0125;
				case 3:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 5:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 7:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CT_CompareTeamMemberNum)(this)).Value.GetHashCode()));
					goto IL_004e;
				case 6:
					if (((Cfg.Script.CT_CompareTeamMemberNum)(this)).Value != 0)
					{
						num = 7;
						continue;
					}
					goto IL_004e;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((Cfg.Script.CT_CompareTeamMemberNum)(this)).Invert)
						{
							num = 4;
							continue;
						}
						goto IL_0045;
					}
					IL_0125:
					num = 6;
					continue;
					IL_004e:
					num = 5;
					continue;
					IL_0045:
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
						goto __obf_state_496_default;
			__obf_state_496_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CompareTeamMemberNum)(this)).CmpType));
				goto IL_00b3;
			__obf_state_496_6:
				if (((Cfg.Script.CT_CompareTeamMemberNum)(this)).CmpType != ENumericCmpType.Equal)
				{
					goto __obf_state_496_1;
				}
				goto IL_00b3;
			__obf_state_496_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CompareTeamMemberNum)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0039;
			__obf_state_496_default:
				if (((Cfg.Script.CT_CompareTeamMemberNum)(this)).Invert)
				{
					goto __obf_state_496_3;
				}
				goto IL_0039;
			__obf_state_496_2:
				if (((Cfg.Script.CT_CompareTeamMemberNum)(this)).Value != 0)
				{
					goto __obf_state_496_7;
				}
				goto IL_00be;
			__obf_state_496_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Script.CT_CompareTeamMemberNum)(this)).Value));
				goto IL_00be;
			__obf_state_496_0:
				if (_unknownFields != null)
				{
					goto __obf_state_496_4;
				}
				return;
			__obf_state_496_4:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_00b3:
				goto __obf_state_496_2;
			IL_00be:
				goto __obf_state_496_0;
			IL_0039:
				goto __obf_state_496_6;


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
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Script.CT_CompareTeamMemberNum)(this)).Value));
					goto IL_0134;
				case 5:
					if (((Cfg.Script.CT_CompareTeamMemberNum)(this)).CmpType != ENumericCmpType.Equal)
					{
						num = 4;
						continue;
					}
					goto IL_007b;
				case 7:
					num2 += 2;
					goto IL_013f;
				case 6:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					if (((Cfg.Script.CT_CompareTeamMemberNum)(this)).Value != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0134;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CompareTeamMemberNum)(this)).CmpType))))));
					goto IL_007b;
				default:
					{
						num2 = 0;
						if (((Cfg.Script.CT_CompareTeamMemberNum)(this)).Invert)
						{
							num = 7;
							continue;
						}
						goto IL_013f;
					}
					IL_0134:
					num = 6;
					continue;
					IL_007b:
					num = 1;
					continue;
					IL_013f:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CT_CompareTeamMemberNum other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_497_default;
			__obf_state_497_default:
				if (((Cfg.Script.CT_CompareTeamMemberNum)(other)).Invert)
				{
					goto __obf_state_497_5;
				}
				goto IL_00e9;
			__obf_state_497_4:
				if (((Cfg.Script.CT_CompareTeamMemberNum)(other)).CmpType != ENumericCmpType.Equal)
				{
					goto __obf_state_497_1;
				}
				goto IL_0055;
			__obf_state_497_3:
				if (((Cfg.Script.CT_CompareTeamMemberNum)(other)).Value != 0)
				{
					goto __obf_state_497_2;
				}
				goto IL_00d3;
			__obf_state_497_1:
				((Cfg.Script.CT_CompareTeamMemberNum)(this)).CmpType = (Cfg.Script.ENumericCmpType)((int)((Cfg.Script.CT_CompareTeamMemberNum)(other)).CmpType);
				goto IL_0055;
			__obf_state_497_5:
				((Cfg.Script.CT_CompareTeamMemberNum)(this)).Invert = ((((Cfg.Script.CT_CompareTeamMemberNum)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_00e9;
			__obf_state_497_2:
				((Cfg.Script.CT_CompareTeamMemberNum)(this)).Value = (((Cfg.Script.CT_CompareTeamMemberNum)(other)).Value);
				goto IL_00d3;
			__obf_state_497_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00d3:
				goto __obf_state_497_0;
			IL_00e9:
				goto __obf_state_497_4;
			IL_0055:
				goto __obf_state_497_3;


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
					case 3:
						((Cfg.Script.CT_CompareTeamMemberNum)(this)).Value = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((Cfg.Script.CT_CompareTeamMemberNum)(this)).CmpType = (Cfg.Script.ENumericCmpType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 6:
						num = ((num2 != (uint)16) ? 2 : 1);
						continue;
					case 0:
						((Cfg.Script.CT_CompareTeamMemberNum)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					default:
						num = ((num2 != (uint)8) ? 6 : 0);
						continue;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 7 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}
