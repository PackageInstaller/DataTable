namespace Cfg.Script
{
	public sealed class CT_CompareTeamMemberNumericByVType : IMessage<CT_CompareTeamMemberNumericByVType>, IMessage, IEquatable<CT_CompareTeamMemberNumericByVType>, IDeepCloneable<CT_CompareTeamMemberNumericByVType>, IBufferMessage
	{
		private static readonly MessageParser<CT_CompareTeamMemberNumericByVType> _parser = new MessageParser<CT_CompareTeamMemberNumericByVType>(() => new CT_CompareTeamMemberNumericByVType());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		public const int NidFieldNumber = 2;

		private global::Cfg.Numeric.ENumericId nid_;

		public const int CmpTypeFieldNumber = 3;

		private ENumericCmpType cmpType_;

		public const int ValueFieldNumber = 4;

		private long value_;

		public const int VTypeIDFieldNumber = 5;

		private int vTypeID_;

		public const int IsEnemyFieldNumber = 6;

		private bool isEnemy_;

		[DebuggerNonUserCode]
		public static MessageParser<CT_CompareTeamMemberNumericByVType> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[20];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_CompareTeamMemberNumericByVType.Descriptor;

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
		public int VTypeID
		{
			get
			{
				return vTypeID_;
			}
			set
			{
				vTypeID_ = value;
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
		public CT_CompareTeamMemberNumericByVType()
		{
		}

		[DebuggerNonUserCode]
		public CT_CompareTeamMemberNumericByVType(CT_CompareTeamMemberNumericByVType other)
			: this()
		{
			invert_ = other.invert_;
			nid_ = other.nid_;
			cmpType_ = other.cmpType_;
			value_ = other.value_;
			vTypeID_ = other.vTypeID_;
			isEnemy_ = other.isEnemy_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_CompareTeamMemberNumericByVType Clone()
		{
			return new CT_CompareTeamMemberNumericByVType(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).Equals((Cfg.Script.CT_CompareTeamMemberNumericByVType)(other as CT_CompareTeamMemberNumericByVType));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_CompareTeamMemberNumericByVType other)
		{
			int num = ((other == null) ? 9 : 4);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					num = ((((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).VTypeID == ((Cfg.Script.CT_CompareTeamMemberNumericByVType)(other)).VTypeID) ? 11 : 7);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 2:
					num = ((((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).Value == ((Cfg.Script.CT_CompareTeamMemberNumericByVType)(other)).Value) ? 13 : 14);
					break;
				case 4:
					num = ((other != this) ? 0 : 12);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).Invert == ((Cfg.Script.CT_CompareTeamMemberNumericByVType)(other)).Invert) ? 8 : 3);
					break;
				case 8:
					num = ((((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).Nid == ((Cfg.Script.CT_CompareTeamMemberNumericByVType)(other)).Nid) ? 10 : 6);
					break;
				case 14:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 11:
					num = ((((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).IsEnemy == ((Cfg.Script.CT_CompareTeamMemberNumericByVType)(other)).IsEnemy) ? 1 : 15);
					break;
				case 12:
					return (byte)(1) != 0;
				case 10:
					num = ((((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).CmpType == ((Cfg.Script.CT_CompareTeamMemberNumericByVType)(other)).CmpType) ? 2 : 5);
					break;
				case 15:
					return (byte)(0) != 0;
				case 1:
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
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).VTypeID.GetHashCode()));
					goto IL_0110;
				case 7:
					num2 ^= ((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).Nid.GetHashCode();
					goto IL_004b;
				case 8:
					if (((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).CmpType != ENumericCmpType.Equal)
					{
						num = 2;
						continue;
					}
					goto IL_00c1;
				case 4:
					if (_unknownFields != null)
					{
						num = 11;
						continue;
					}
					break;
				case 6:
					if (((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).IsEnemy)
					{
						num = 13;
						continue;
					}
					goto IL_01e9;
				case 0:
					if (((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).Nid != global::Cfg.Numeric.ENumericId.None)
					{
						num = 7;
						continue;
					}
					goto IL_004b;
				case 12:
					num2 ^= ((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).Value.GetHashCode();
					goto IL_01dd;
				case 9:
					if (((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).VTypeID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0110;
				case 3:
					if (((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).Value != 0L)
					{
						num = 12;
						continue;
					}
					goto IL_01dd;
				default:
					num2 = 1;
					if (((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).Invert)
					{
						num = 5;
						continue;
					}
					goto IL_0097;
				case 5:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).Invert.GetHashCode()));
					goto IL_0097;
				case 13:
					num2 ^= ((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).IsEnemy.GetHashCode();
					goto IL_01e9;
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).CmpType.GetHashCode()));
					goto IL_00c1;
				case 11:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0097:
					num = 0;
					continue;
					IL_0110:
					num = 6;
					continue;
					IL_00c1:
					num = 3;
					continue;
					IL_01dd:
					num = 9;
					continue;
					IL_004b:
					num = 8;
					continue;
					IL_01e9:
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
						goto __obf_state_490_default;
			__obf_state_490_12:
				if (((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).IsEnemy)
				{
					goto __obf_state_490_1;
				}
				goto IL_0239;
			__obf_state_490_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((2107430259), (2107430211)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).IsEnemy ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0239;
			__obf_state_490_9:
				if (((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).CmpType != ENumericCmpType.Equal)
				{
					goto __obf_state_490_5;
				}
				goto IL_005e;
			__obf_state_490_4:
				if (((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).VTypeID != 0)
				{
					goto __obf_state_490_6;
				}
				goto IL_016a;
			__obf_state_490_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
				goto IL_01d5;
			__obf_state_490_13:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_490_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(33))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteSFixed64((((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).Value));
				goto IL_0280;
			__obf_state_490_10:
				if (((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).Value != 0L)
				{
					goto __obf_state_490_11;
				}
				goto IL_0280;
			__obf_state_490_2:
				if (((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).Nid != global::Cfg.Numeric.ENumericId.None)
				{
					goto __obf_state_490_7;
				}
				goto IL_028b;
			__obf_state_490_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).Nid));
				goto IL_028b;
			__obf_state_490_3:
				if (_unknownFields != null)
				{
					goto __obf_state_490_13;
				}
				return;
			__obf_state_490_default:
				if (((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).Invert)
				{
					goto __obf_state_490_0;
				}
				goto IL_01d5;
			__obf_state_490_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).CmpType));
				goto IL_005e;
			__obf_state_490_6:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).VTypeID));
					goto IL_016a;
				}
			IL_0239:
				goto __obf_state_490_3;
			IL_005e:
				goto __obf_state_490_10;
			IL_028b:
				goto __obf_state_490_9;
			IL_0280:
				goto __obf_state_490_4;
			IL_01d5:
				goto __obf_state_490_2;
			IL_016a:
				goto __obf_state_490_12;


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
				case 8:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).VTypeID));
					goto IL_013a;
				case 10:
					if (((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).VTypeID != 0)
					{
						num = 8;
						continue;
					}
					goto IL_013a;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).Invert)
					{
						num = 5;
						continue;
					}
					goto IL_0046;
				case 5:
					num2 += 2;
					goto IL_0046;
				case 9:
					if (((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).Nid != global::Cfg.Numeric.ENumericId.None)
					{
						num = 13;
						continue;
					}
					goto IL_00e3;
				case 2:
					if (((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).Value != 0L)
					{
						num = 7;
						continue;
					}
					goto IL_01fe;
				case 0:
					if (((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).IsEnemy)
					{
						num = 11;
						continue;
					}
					goto IL_0145;
				case 12:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).CmpType));
					goto IL_0209;
				case 13:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).Nid))));
					goto IL_00e3;
				case 4:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 6:
					if (((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).CmpType != ENumericCmpType.Equal)
					{
						num = 12;
						continue;
					}
					goto IL_0209;
				case 11:
					num2 += 2;
					goto IL_0145;
				case 7:
					num2 += 9;
					goto IL_01fe;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0209:
					num = 2;
					continue;
					IL_0046:
					num = 9;
					continue;
					IL_0145:
					num = 4;
					continue;
					IL_01fe:
					num = 10;
					continue;
					IL_013a:
					num = 0;
					continue;
					IL_00e3:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CT_CompareTeamMemberNumericByVType other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_491_default;
			__obf_state_491_0:
				((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).Value = (((Cfg.Script.CT_CompareTeamMemberNumericByVType)(other)).Value);
				goto IL_00dd;
			__obf_state_491_10:
				((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).Invert = ((((Cfg.Script.CT_CompareTeamMemberNumericByVType)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_00fe;
			__obf_state_491_8:
				if (((Cfg.Script.CT_CompareTeamMemberNumericByVType)(other)).Value != 0L)
				{
					goto __obf_state_491_0;
				}
				goto IL_00dd;
			__obf_state_491_2:
				((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).VTypeID = (((Cfg.Script.CT_CompareTeamMemberNumericByVType)(other)).VTypeID);
				goto IL_00e8;
			__obf_state_491_default:
				if (((Cfg.Script.CT_CompareTeamMemberNumericByVType)(other)).Invert)
				{
					goto __obf_state_491_10;
				}
				goto IL_00fe;
			__obf_state_491_6:
				((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).Nid = (Cfg.Numeric.ENumericId)((int)((Cfg.Script.CT_CompareTeamMemberNumericByVType)(other)).Nid);
				goto IL_0137;
			__obf_state_491_12:
				if (((Cfg.Script.CT_CompareTeamMemberNumericByVType)(other)).VTypeID != 0)
				{
					goto __obf_state_491_2;
				}
				goto IL_00e8;
			__obf_state_491_5:
				((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).IsEnemy = ((((Cfg.Script.CT_CompareTeamMemberNumericByVType)(other)).IsEnemy ? ((byte)1) : ((byte)0))) != 0;
				goto IL_00f3;
			__obf_state_491_3:
				if (((Cfg.Script.CT_CompareTeamMemberNumericByVType)(other)).CmpType != ENumericCmpType.Equal)
				{
					goto __obf_state_491_7;
				}
				goto IL_012c;
			__obf_state_491_11:
				if (((Cfg.Script.CT_CompareTeamMemberNumericByVType)(other)).Nid != global::Cfg.Numeric.ENumericId.None)
				{
					goto __obf_state_491_6;
				}
				goto IL_0137;
			__obf_state_491_7:
				((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).CmpType = (Cfg.Script.ENumericCmpType)((int)((Cfg.Script.CT_CompareTeamMemberNumericByVType)(other)).CmpType);
				goto IL_012c;
			__obf_state_491_1:
				if (((Cfg.Script.CT_CompareTeamMemberNumericByVType)(other)).IsEnemy)
				{
					goto __obf_state_491_5;
				}
				goto IL_00f3;
			__obf_state_491_9:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00dd:
				goto __obf_state_491_12;
			IL_012c:
				goto __obf_state_491_8;
			IL_00f3:
				goto __obf_state_491_9;
			IL_00fe:
				goto __obf_state_491_11;
			IL_0137:
				goto __obf_state_491_3;
			IL_00e8:
				goto __obf_state_491_1;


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
					case 5:
						num = ((num2 != (uint)8) ? 11 : 8);
						continue;
					case 8:
						((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 12:
						num = ((num2 != (uint)ExprUtility.Add((878968331), (-878968291))) ? 3 : 13);
						continue;
					case 7:
						((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).CmpType = (Cfg.Script.ENumericCmpType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 4:
						((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).IsEnemy = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 0:
						((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).Nid = (Cfg.Numeric.ENumericId)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					default:
						num = ((num2 <= (uint)(24)) ? 5 : 6);
						continue;
					case 2:
						if (num2 != (uint)(24))
						{
							goto IL_0092;
						}
						num = 7;
						continue;
					case 3:
						if (num2 != (uint)(2107430259 ^ 0x7D9CD543))
						{
							goto IL_0092;
						}
						num = 4;
						continue;
					case 11:
						num = ((num2 != (uint)16) ? 2 : 0);
						continue;
					case 9:
						((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).Value = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadSFixed64());
						break;
					case 13:
						((Cfg.Script.CT_CompareTeamMemberNumericByVType)(this)).VTypeID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 10;
							continue;
						}
						return;
					case 6:
						num = ((num2 == (uint)ExprUtility.Add((-1712765078), (1712765111))) ? 9 : 12);
						continue;
					case 14:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_0092:
						num = 14;
						continue;
					}
					break;
				}
			}
		}
	}
}
