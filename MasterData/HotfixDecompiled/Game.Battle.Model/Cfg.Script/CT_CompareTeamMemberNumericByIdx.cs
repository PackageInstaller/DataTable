namespace Cfg.Script
{
	public sealed class CT_CompareTeamMemberNumericByIdx : IMessage<CT_CompareTeamMemberNumericByIdx>, IMessage, IEquatable<CT_CompareTeamMemberNumericByIdx>, IDeepCloneable<CT_CompareTeamMemberNumericByIdx>, IBufferMessage
	{
		private static readonly MessageParser<CT_CompareTeamMemberNumericByIdx> _parser = new MessageParser<CT_CompareTeamMemberNumericByIdx>(() => new CT_CompareTeamMemberNumericByIdx());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		public const int NidFieldNumber = 2;

		private global::Cfg.Numeric.ENumericId nid_;

		public const int CmpTypeFieldNumber = 3;

		private ENumericCmpType cmpType_;

		public const int ValueFieldNumber = 4;

		private long value_;

		public const int IdxFieldNumber = 5;

		private int idx_;

		public const int IsEnemyFieldNumber = 6;

		private bool isEnemy_;

		[DebuggerNonUserCode]
		public static MessageParser<CT_CompareTeamMemberNumericByIdx> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[19];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_CompareTeamMemberNumericByIdx.Descriptor;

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
		public int Idx
		{
			get
			{
				return idx_;
			}
			set
			{
				idx_ = value;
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
		public CT_CompareTeamMemberNumericByIdx()
		{
		}

		[DebuggerNonUserCode]
		public CT_CompareTeamMemberNumericByIdx(CT_CompareTeamMemberNumericByIdx other)
			: this()
		{
			invert_ = other.invert_;
			nid_ = other.nid_;
			cmpType_ = other.cmpType_;
			value_ = other.value_;
			idx_ = other.idx_;
			isEnemy_ = other.isEnemy_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_CompareTeamMemberNumericByIdx Clone()
		{
			return new CT_CompareTeamMemberNumericByIdx(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).Equals((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(other as CT_CompareTeamMemberNumericByIdx));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_CompareTeamMemberNumericByIdx other)
		{
			int num = ((other != null) ? 12 : 6);
			while (true)
			{
				switch (num)
				{
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 9:
					num = ((((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).Nid == ((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(other)).Nid) ? 15 : 3);
					break;
				case 1:
					num = ((((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).Idx != ((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(other)).Idx) ? 10 : 2);
					break;
				case 7:
					num = ((((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).Invert != ((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(other)).Invert) ? 14 : 9);
					break;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 15:
					num = ((((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).CmpType == ((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(other)).CmpType) ? 8 : 0);
					break;
				case 14:
					return (byte)(0) != 0;
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).IsEnemy != ((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(other)).IsEnemy) ? 13 : 4);
					break;
				case 8:
					num = ((((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).Value != ((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(other)).Value) ? 11 : 1);
					break;
				case 12:
					num = ((other == this) ? 5 : 7);
					break;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					num2 ^= ((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).Idx.GetHashCode();
					goto IL_0135;
				case 8:
					num2 ^= ((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).Invert.GetHashCode();
					goto IL_0091;
				case 11:
					if (((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).Idx != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0135;
				case 10:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).Invert)
					{
						num = 8;
						continue;
					}
					goto IL_0091;
				case 3:
					num2 ^= ((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).Nid.GetHashCode();
					goto IL_0159;
				case 2:
					num2 ^= ((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).Value.GetHashCode();
					goto IL_0174;
				case 4:
					if (((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).IsEnemy)
					{
						num = 6;
						continue;
					}
					goto IL_01dd;
				case 13:
					if (((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).Value != 0L)
					{
						num = 2;
						continue;
					}
					goto IL_0174;
				case 6:
					num2 ^= ((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).IsEnemy.GetHashCode();
					goto IL_01dd;
				case 0:
					if (((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).Nid != global::Cfg.Numeric.ENumericId.None)
					{
						num = 3;
						continue;
					}
					goto IL_0159;
				case 9:
					num2 ^= ((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).CmpType.GetHashCode();
					goto IL_0141;
				case 7:
					if (((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).CmpType != ENumericCmpType.Equal)
					{
						num = 9;
						continue;
					}
					goto IL_0141;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0141:
					num = 13;
					continue;
					IL_0135:
					num = 4;
					continue;
					IL_01dd:
					num = 10;
					continue;
					IL_0174:
					num = 11;
					continue;
					IL_0159:
					num = 7;
					continue;
					IL_0091:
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
						goto __obf_state_488_default;
			__obf_state_488_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).Nid));
				goto IL_019f;
			__obf_state_488_13:
				if (((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).Idx != 0)
				{
					goto __obf_state_488_3;
				}
				goto IL_01e9;
			__obf_state_488_2:
				if (((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).Value != 0L)
				{
					goto __obf_state_488_0;
				}
				goto IL_01f4;
			__obf_state_488_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).CmpType));
				goto IL_0051;
			__obf_state_488_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).IsEnemy ? ((byte)1) : ((byte)0))) != 0);
				goto IL_01c9;
			__obf_state_488_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-1712765078), (1712765111)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteSFixed64((((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).Value));
				goto IL_01f4;
			__obf_state_488_11:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_488_5:
				if (((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).Nid != global::Cfg.Numeric.ENumericId.None)
				{
					goto __obf_state_488_9;
				}
				goto IL_019f;
			__obf_state_488_7:
				if (_unknownFields != null)
				{
					goto __obf_state_488_11;
				}
				return;
			__obf_state_488_12:
				if (((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).CmpType != ENumericCmpType.Equal)
				{
					goto __obf_state_488_8;
				}
				goto IL_0051;
			__obf_state_488_default:
				if (((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).Invert)
				{
					goto __obf_state_488_6;
				}
				goto IL_0049;
			__obf_state_488_10:
				if (((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).IsEnemy)
				{
					goto __obf_state_488_1;
				}
				goto IL_01c9;
			__obf_state_488_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0049;
			__obf_state_488_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).Idx));
					goto IL_01e9;
				}
			IL_01f4:
				goto __obf_state_488_13;
			IL_0049:
				goto __obf_state_488_5;
			IL_019f:
				goto __obf_state_488_12;
			IL_01e9:
				goto __obf_state_488_10;
			IL_01c9:
				goto __obf_state_488_7;
			IL_0051:
				goto __obf_state_488_2;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).Idx))));
					goto IL_01bd;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).Nid));
					goto IL_012e;
				default:
					num2 = 0;
					if (((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).Invert)
					{
						num = 4;
						continue;
					}
					goto IL_0183;
				case 5:
					if (((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).Value != 0L)
					{
						num = 10;
						continue;
					}
					goto IL_01a0;
				case 0:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 11:
					if (((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).CmpType != ENumericCmpType.Equal)
					{
						num = 12;
						continue;
					}
					goto IL_00d5;
				case 8:
					if (((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).Idx != 0)
					{
						num = 9;
						continue;
					}
					goto IL_01bd;
				case 12:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).CmpType));
					goto IL_00d5;
				case 13:
					if (((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).IsEnemy)
					{
						num = 1;
						continue;
					}
					goto IL_0046;
				case 2:
					if (((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).Nid != global::Cfg.Numeric.ENumericId.None)
					{
						num = 3;
						continue;
					}
					goto IL_012e;
				case 1:
					num2 += 2;
					goto IL_0046;
				case 6:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					num2 += 2;
					goto IL_0183;
				case 10:
					{
						num2 += 9;
						goto IL_01a0;
					}
					IL_01bd:
					num = 13;
					continue;
					IL_0046:
					num = 0;
					continue;
					IL_0183:
					num = 2;
					continue;
					IL_00d5:
					num = 5;
					continue;
					IL_012e:
					num = 11;
					continue;
					IL_01a0:
					num = 8;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CT_CompareTeamMemberNumericByIdx other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_489_default;
			__obf_state_489_12:
				((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).Value = (((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(other)).Value);
				goto IL_010a;
			__obf_state_489_0:
				if (((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(other)).Nid != global::Cfg.Numeric.ENumericId.None)
				{
					goto __obf_state_489_9;
				}
				goto IL_00d2;
			__obf_state_489_default:
				if (((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(other)).Invert)
				{
					goto __obf_state_489_5;
				}
				goto IL_01d3;
			__obf_state_489_3:
				((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).IsEnemy = ((((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(other)).IsEnemy ? ((byte)1) : ((byte)0))) != 0;
				goto IL_00c7;
			__obf_state_489_6:
				((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).CmpType = (Cfg.Script.ENumericCmpType)((int)((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(other)).CmpType);
				goto IL_0127;
			__obf_state_489_4:
				if (((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(other)).IsEnemy)
				{
					goto __obf_state_489_3;
				}
				goto IL_00c7;
			__obf_state_489_5:
				((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).Invert = ((((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_01d3;
			__obf_state_489_10:
				if (((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(other)).CmpType != ENumericCmpType.Equal)
				{
					goto __obf_state_489_6;
				}
				goto IL_0127;
			__obf_state_489_1:
				if (((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(other)).Idx != 0)
				{
					goto __obf_state_489_11;
				}
				goto IL_0185;
			__obf_state_489_11:
				((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).Idx = (((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(other)).Idx);
				goto IL_0185;
			__obf_state_489_9:
				((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).Nid = (Cfg.Numeric.ENumericId)((int)((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(other)).Nid);
				goto IL_00d2;
			__obf_state_489_7:
				if (((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(other)).Value != 0L)
				{
					goto __obf_state_489_12;
				}
				goto IL_010a;
			__obf_state_489_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_01d3:
				goto __obf_state_489_0;
			IL_0185:
				goto __obf_state_489_4;
			IL_010a:
				goto __obf_state_489_1;
			IL_00d2:
				goto __obf_state_489_10;
			IL_0127:
				goto __obf_state_489_7;
			IL_00c7:
				goto __obf_state_489_2;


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
				int num = 9;
				while (true)
				{
					switch (num)
					{
					case 11:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						num = ((num2 == (uint)8) ? 7 : 12);
						continue;
					case 3:
						((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).Value = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadSFixed64());
						break;
					case 9:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 10;
						continue;
					case 2:
						((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).Idx = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						if (num2 != (uint)(2107430259 ^ 0x7D9CD543))
						{
							goto IL_020b;
						}
						num = 13;
						continue;
					case 5:
						num = ((num2 != (uint)(33)) ? 8 : 3);
						continue;
					case 6:
						((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).CmpType = (Cfg.Script.ENumericCmpType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 13:
						((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).IsEnemy = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 7:
						((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					default:
						num = ((num2 <= (uint)(24)) ? 1 : 5);
						continue;
					case 0:
						if (num2 != (uint)(24))
						{
							goto IL_020b;
						}
						num = 6;
						continue;
					case 12:
						num = ((num2 == (uint)16) ? 14 : 0);
						continue;
					case 14:
						((Cfg.Script.CT_CompareTeamMemberNumericByIdx)(this)).Nid = (Cfg.Numeric.ENumericId)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 8:
						{
							num = ((num2 != (uint)(40)) ? 4 : 2);
							continue;
						}
						IL_020b:
						num = 11;
						continue;
					}
					break;
				}
			}
		}
	}
}
