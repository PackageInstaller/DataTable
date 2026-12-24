namespace Cfg.Script
{
	public sealed class CT_CompareNumeric : IMessage<CT_CompareNumeric>, IMessage, IEquatable<CT_CompareNumeric>, IDeepCloneable<CT_CompareNumeric>, IBufferMessage
	{
		private static readonly MessageParser<CT_CompareNumeric> _parser = new MessageParser<CT_CompareNumeric>(() => new CT_CompareNumeric());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		public const int NidFieldNumber = 2;

		private global::Cfg.Numeric.ENumericId nid_;

		public const int CmpTypeFieldNumber = 3;

		private ENumericCmpType cmpType_;

		public const int ValueFieldNumber = 4;

		private long value_;

		public const int IsTeamFieldNumber = 5;

		private bool isTeam_;

		public const int IsEnemyFieldNumber = 6;

		private bool isEnemy_;

		[DebuggerNonUserCode]
		public static MessageParser<CT_CompareNumeric> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[18];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_CompareNumeric.Descriptor;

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
		public long Value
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
		public bool IsTeam
		{
			get
			{
				return isTeam_;
			}
			set
			{
				isTeam_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool IsEnemy
		{
			get
			{
				return isEnemy_;
			}
			set
			{
				isEnemy_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CT_CompareNumeric()
		{
		}

		[DebuggerNonUserCode]
		public CT_CompareNumeric(CT_CompareNumeric other)
			: this()
		{
			invert_ = other.invert_;
			nid_ = other.nid_;
			cmpType_ = other.cmpType_;
			value_ = other.value_;
			isTeam_ = other.isTeam_;
			isEnemy_ = other.isEnemy_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_CompareNumeric Clone()
		{
			return new CT_CompareNumeric(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_CompareNumeric)(this)).Equals((Cfg.Script.CT_CompareNumeric)(other as CT_CompareNumeric));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_CompareNumeric other)
		{
			int num = ((other != null) ? 14 : 12);
			while (true)
			{
				switch (num)
				{
				case 14:
					num = ((other == this) ? 4 : 8);
					break;
				case 15:
					num = ((((Cfg.Script.CT_CompareNumeric)(this)).CmpType == ((Cfg.Script.CT_CompareNumeric)(other)).CmpType) ? 6 : 13);
					break;
				case 5:
					return (byte)(0) != 0;
				case 11:
					return (byte)(0) != 0;
				case 8:
					num = ((((Cfg.Script.CT_CompareNumeric)(this)).Invert != ((Cfg.Script.CT_CompareNumeric)(other)).Invert) ? 5 : 2);
					break;
				case 7:
					num = ((((Cfg.Script.CT_CompareNumeric)(this)).IsEnemy != ((Cfg.Script.CT_CompareNumeric)(other)).IsEnemy) ? 9 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 6:
					num = ((((Cfg.Script.CT_CompareNumeric)(this)).Value != ((Cfg.Script.CT_CompareNumeric)(other)).Value) ? 11 : 3);
					break;
				case 10:
					return (byte)(0) != 0;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((((Cfg.Script.CT_CompareNumeric)(this)).IsTeam == ((Cfg.Script.CT_CompareNumeric)(other)).IsTeam) ? 7 : 10);
					break;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((((Cfg.Script.CT_CompareNumeric)(this)).Nid != ((Cfg.Script.CT_CompareNumeric)(other)).Nid) ? 1 : 15);
					break;
				case 4:
					return (byte)(1) != 0;
				case 0:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 ^= ((Cfg.Script.CT_CompareNumeric)(this)).Invert.GetHashCode();
					goto IL_0075;
				case 8:
					if (_unknownFields != null)
					{
						num = 11;
						continue;
					}
					break;
				case 11:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 7:
					num2 ^= ((Cfg.Script.CT_CompareNumeric)(this)).CmpType.GetHashCode();
					goto IL_00ad;
				case 3:
					if (((Cfg.Script.CT_CompareNumeric)(this)).IsEnemy)
					{
						num = 6;
						continue;
					}
					goto IL_0210;
				default:
					num2 = 1;
					if (((Cfg.Script.CT_CompareNumeric)(this)).Invert)
					{
						num = 2;
						continue;
					}
					goto IL_0075;
				case 6:
					num2 ^= ((Cfg.Script.CT_CompareNumeric)(this)).IsEnemy.GetHashCode();
					goto IL_0210;
				case 5:
					num2 ^= ((Cfg.Script.CT_CompareNumeric)(this)).Nid.GetHashCode();
					goto IL_00b9;
				case 12:
					if (((Cfg.Script.CT_CompareNumeric)(this)).CmpType != ENumericCmpType.Equal)
					{
						num = 7;
						continue;
					}
					goto IL_00ad;
				case 0:
					num2 ^= ((Cfg.Script.CT_CompareNumeric)(this)).Value.GetHashCode();
					goto IL_0228;
				case 13:
					num2 ^= ((Cfg.Script.CT_CompareNumeric)(this)).IsTeam.GetHashCode();
					goto IL_0063;
				case 4:
					if (((Cfg.Script.CT_CompareNumeric)(this)).Value != 0L)
					{
						num = 0;
						continue;
					}
					goto IL_0228;
				case 10:
					if (((Cfg.Script.CT_CompareNumeric)(this)).IsTeam)
					{
						num = 13;
						continue;
					}
					goto IL_0063;
				case 9:
					{
						if (((Cfg.Script.CT_CompareNumeric)(this)).Nid != global::Cfg.Numeric.ENumericId.None)
						{
							num = 5;
							continue;
						}
						goto IL_00b9;
					}
					IL_00ad:
					num = 4;
					continue;
					IL_0063:
					num = 3;
					continue;
					IL_0228:
					num = 10;
					continue;
					IL_00b9:
					num = 12;
					continue;
					IL_0075:
					num = 9;
					continue;
					IL_0210:
					num = 8;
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
						goto __obf_state_486_default;
			__obf_state_486_9:
				if (((Cfg.Script.CT_CompareNumeric)(this)).Nid != global::Cfg.Numeric.ENumericId.None)
				{
					goto __obf_state_486_5;
				}
				goto IL_00d1;
			__obf_state_486_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-1712765078), (1712765111)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteSFixed64((((Cfg.Script.CT_CompareNumeric)(this)).Value));
				goto IL_026d;
			__obf_state_486_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CompareNumeric)(this)).CmpType));
				goto IL_0049;
			__obf_state_486_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CompareNumeric)(this)).IsEnemy ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0287;
			__obf_state_486_0:
				if (_unknownFields != null)
				{
					goto __obf_state_486_7;
				}
				return;
			__obf_state_486_default:
				if (((Cfg.Script.CT_CompareNumeric)(this)).Invert)
				{
					goto __obf_state_486_12;
				}
				goto IL_009a;
			__obf_state_486_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CompareNumeric)(this)).Nid));
				goto IL_00d1;
			__obf_state_486_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_486_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CompareNumeric)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
				goto IL_009a;
			__obf_state_486_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CompareNumeric)(this)).IsTeam ? ((byte)1) : ((byte)0))) != 0);
				goto IL_00bb;
			__obf_state_486_1:
				if (((Cfg.Script.CT_CompareNumeric)(this)).Value != 0L)
				{
					goto __obf_state_486_4;
				}
				goto IL_026d;
			__obf_state_486_6:
				if (((Cfg.Script.CT_CompareNumeric)(this)).CmpType != ENumericCmpType.Equal)
				{
					goto __obf_state_486_13;
				}
				goto IL_0049;
			__obf_state_486_8:
				if (((Cfg.Script.CT_CompareNumeric)(this)).IsTeam)
				{
					goto __obf_state_486_11;
				}
				goto IL_00bb;
			__obf_state_486_3:
				{
					if (((Cfg.Script.CT_CompareNumeric)(this)).IsEnemy)
					{
						goto __obf_state_486_10;
					}
					goto IL_0287;
				}
			IL_0049:
				goto __obf_state_486_1;
			IL_026d:
				goto __obf_state_486_8;
			IL_00bb:
				goto __obf_state_486_3;
			IL_009a:
				goto __obf_state_486_9;
			IL_00d1:
				goto __obf_state_486_6;
			IL_0287:
				goto __obf_state_486_0;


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
				case 11:
					num2 += 2;
					goto IL_01f9;
				case 1:
					if (((Cfg.Script.CT_CompareNumeric)(this)).CmpType != ENumericCmpType.Equal)
					{
						num = 4;
						continue;
					}
					goto IL_0132;
				case 9:
					if (((Cfg.Script.CT_CompareNumeric)(this)).Value != 0L)
					{
						num = 0;
						continue;
					}
					goto IL_0177;
				case 6:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CompareNumeric)(this)).CmpType));
					goto IL_0132;
				case 8:
					if (((Cfg.Script.CT_CompareNumeric)(this)).IsTeam)
					{
						num = 11;
						continue;
					}
					goto IL_01f9;
				case 13:
					num2 = ExprUtility.Add((num2), (2));
					goto IL_011a;
				case 7:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 12:
					num2 += 2;
					goto IL_00f1;
				case 3:
					if (((Cfg.Script.CT_CompareNumeric)(this)).Nid != global::Cfg.Numeric.ENumericId.None)
					{
						num = 10;
						continue;
					}
					goto IL_0161;
				case 0:
					num2 += 9;
					goto IL_0177;
				case 10:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CompareNumeric)(this)).Nid));
					goto IL_0161;
				case 5:
					if (((Cfg.Script.CT_CompareNumeric)(this)).IsEnemy)
					{
						num = 13;
						continue;
					}
					goto IL_011a;
				default:
					{
						num2 = 0;
						if (((Cfg.Script.CT_CompareNumeric)(this)).Invert)
						{
							num = 12;
							continue;
						}
						goto IL_00f1;
					}
					IL_0177:
					num = 8;
					continue;
					IL_0161:
					num = 1;
					continue;
					IL_00f1:
					num = 3;
					continue;
					IL_01f9:
					num = 5;
					continue;
					IL_011a:
					num = 7;
					continue;
					IL_0132:
					num = 9;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CT_CompareNumeric other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_487_default;
			__obf_state_487_8:
				if (((Cfg.Script.CT_CompareNumeric)(other)).CmpType != ENumericCmpType.Equal)
				{
					goto __obf_state_487_3;
				}
				goto IL_01c8;
			__obf_state_487_9:
				((Cfg.Script.CT_CompareNumeric)(this)).IsEnemy = ((((Cfg.Script.CT_CompareNumeric)(other)).IsEnemy ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0084;
			__obf_state_487_0:
				((Cfg.Script.CT_CompareNumeric)(this)).IsTeam = ((((Cfg.Script.CT_CompareNumeric)(other)).IsTeam ? ((byte)1) : ((byte)0))) != 0;
				goto IL_01d3;
			__obf_state_487_5:
				if (((Cfg.Script.CT_CompareNumeric)(other)).IsEnemy)
				{
					goto __obf_state_487_9;
				}
				goto IL_0084;
			__obf_state_487_7:
				if (((Cfg.Script.CT_CompareNumeric)(other)).Value != 0L)
				{
					goto __obf_state_487_1;
				}
				goto IL_00e1;
			__obf_state_487_12:
				((Cfg.Script.CT_CompareNumeric)(this)).Nid = (Cfg.Numeric.ENumericId)((int)((Cfg.Script.CT_CompareNumeric)(other)).Nid);
				goto IL_00b5;
			__obf_state_487_default:
				if (((Cfg.Script.CT_CompareNumeric)(other)).Invert)
				{
					goto __obf_state_487_11;
				}
				goto IL_0121;
			__obf_state_487_6:
				if (((Cfg.Script.CT_CompareNumeric)(other)).Nid != global::Cfg.Numeric.ENumericId.None)
				{
					goto __obf_state_487_12;
				}
				goto IL_00b5;
			__obf_state_487_11:
				((Cfg.Script.CT_CompareNumeric)(this)).Invert = ((((Cfg.Script.CT_CompareNumeric)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0121;
			__obf_state_487_4:
				if (((Cfg.Script.CT_CompareNumeric)(other)).IsTeam)
				{
					goto __obf_state_487_0;
				}
				goto IL_01d3;
			__obf_state_487_1:
				((Cfg.Script.CT_CompareNumeric)(this)).Value = (((Cfg.Script.CT_CompareNumeric)(other)).Value);
				goto IL_00e1;
			__obf_state_487_3:
				((Cfg.Script.CT_CompareNumeric)(this)).CmpType = (Cfg.Script.ENumericCmpType)((int)((Cfg.Script.CT_CompareNumeric)(other)).CmpType);
				goto IL_01c8;
			__obf_state_487_10:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_01d3:
				goto __obf_state_487_5;
			IL_0084:
				goto __obf_state_487_10;
			IL_0121:
				goto __obf_state_487_6;
			IL_00b5:
				goto __obf_state_487_8;
			IL_00e1:
				goto __obf_state_487_4;
			IL_01c8:
				goto __obf_state_487_7;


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
					case 2:
						num = ((num2 == (uint)(33)) ? 6 : 8);
						continue;
					default:
						num = ((num2 <= (uint)(24)) ? 10 : 2);
						continue;
					case 5:
						((Cfg.Script.CT_CompareNumeric)(this)).IsTeam = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 12:
						((Cfg.Script.CT_CompareNumeric)(this)).IsEnemy = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 13:
						((Cfg.Script.CT_CompareNumeric)(this)).CmpType = (Cfg.Script.ENumericCmpType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 9:
						if (num2 != (uint)(2107430259 ^ 0x7D9CD543))
						{
							goto IL_00c2;
						}
						num = 12;
						continue;
					case 11:
						((Cfg.Script.CT_CompareNumeric)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 14:
						((Cfg.Script.CT_CompareNumeric)(this)).Nid = (Cfg.Numeric.ENumericId)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 8:
						num = ((num2 != (uint)(40)) ? 9 : 5);
						continue;
					case 10:
						num = ((num2 != (uint)8) ? 7 : 11);
						continue;
					case 3:
						if (num2 == (uint)(24))
						{
							num = 13;
							continue;
						}
						goto IL_00c2;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						((Cfg.Script.CT_CompareNumeric)(this)).Value = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadSFixed64());
						break;
					case 7:
						{
							num = ((num2 == (uint)16) ? 14 : 3);
							continue;
						}
						IL_00c2:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
