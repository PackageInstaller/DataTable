namespace Cfg.Script
{
	public sealed class CT_CompareTwoNumeric : IMessage<CT_CompareTwoNumeric>, IMessage, IEquatable<CT_CompareTwoNumeric>, IDeepCloneable<CT_CompareTwoNumeric>, IBufferMessage
	{
		private static readonly MessageParser<CT_CompareTwoNumeric> _parser = new MessageParser<CT_CompareTwoNumeric>(() => new CT_CompareTwoNumeric());

		private UnknownFieldSet _unknownFields;

		public const int InvertFieldNumber = 1;

		private bool invert_;

		public const int CmpTypeFieldNumber = 2;

		private ENumericCmpType cmpType_;

		public const int Nid1FieldNumber = 3;

		private global::Cfg.Numeric.ENumericId nid1_;

		public const int IsTeam1FieldNumber = 4;

		private bool isTeam1_;

		public const int IsEnemy1FieldNumber = 5;

		private bool isEnemy1_;

		public const int Nid2FieldNumber = 6;

		private global::Cfg.Numeric.ENumericId nid2_;

		public const int IsTeam2FieldNumber = 7;

		private bool isTeam2_;

		public const int IsEnemy2FieldNumber = 8;

		private bool isEnemy2_;

		[DebuggerNonUserCode]
		public static MessageParser<CT_CompareTwoNumeric> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgScriptReflection.Descriptor)).MessageTypes[22];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Script.CT_CompareTwoNumeric.Descriptor;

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
		public global::Cfg.Numeric.ENumericId Nid1
		{
			get
			{
				return nid1_;
			}
			set
			{
				nid1_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool IsTeam1
		{
			get
			{
				return isTeam1_;
			}
			set
			{
				isTeam1_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool IsEnemy1
		{
			get
			{
				return isEnemy1_;
			}
			set
			{
				isEnemy1_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Numeric.ENumericId Nid2
		{
			get
			{
				return nid2_;
			}
			set
			{
				nid2_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool IsTeam2
		{
			get
			{
				return isTeam2_;
			}
			set
			{
				isTeam2_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool IsEnemy2
		{
			get
			{
				return isEnemy2_;
			}
			set
			{
				isEnemy2_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CT_CompareTwoNumeric()
		{
		}

		[DebuggerNonUserCode]
		public CT_CompareTwoNumeric(CT_CompareTwoNumeric other)
			: this()
		{
			invert_ = other.invert_;
			cmpType_ = other.cmpType_;
			nid1_ = other.nid1_;
			isTeam1_ = other.isTeam1_;
			isEnemy1_ = other.isEnemy1_;
			nid2_ = other.nid2_;
			isTeam2_ = other.isTeam2_;
			isEnemy2_ = other.isEnemy2_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CT_CompareTwoNumeric Clone()
		{
			return new CT_CompareTwoNumeric(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Script.CT_CompareTwoNumeric)(this)).Equals((Cfg.Script.CT_CompareTwoNumeric)(other as CT_CompareTwoNumeric));
		}

		[DebuggerNonUserCode]
		public bool Equals(CT_CompareTwoNumeric other)
		{
			int num = ((other != null) ? 17 : 0);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 5:
					num = ((((Cfg.Script.CT_CompareTwoNumeric)(this)).IsTeam2 != ((Cfg.Script.CT_CompareTwoNumeric)(other)).IsTeam2) ? 2 : 10);
					break;
				case 18:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					num = ((((Cfg.Script.CT_CompareTwoNumeric)(this)).IsTeam1 != ((Cfg.Script.CT_CompareTwoNumeric)(other)).IsTeam1) ? 12 : 14);
					break;
				case 14:
					num = ((((Cfg.Script.CT_CompareTwoNumeric)(this)).IsEnemy1 != ((Cfg.Script.CT_CompareTwoNumeric)(other)).IsEnemy1) ? 1 : 15);
					break;
				case 6:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 15:
					num = ((((Cfg.Script.CT_CompareTwoNumeric)(this)).Nid2 != ((Cfg.Script.CT_CompareTwoNumeric)(other)).Nid2) ? 19 : 5);
					break;
				case 8:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Script.CT_CompareTwoNumeric)(this)).CmpType != ((Cfg.Script.CT_CompareTwoNumeric)(other)).CmpType) ? 13 : 7);
					break;
				case 2:
					return (byte)(0) != 0;
				case 13:
					return (byte)(0) != 0;
				case 7:
					num = ((((Cfg.Script.CT_CompareTwoNumeric)(this)).Nid1 == ((Cfg.Script.CT_CompareTwoNumeric)(other)).Nid1) ? 11 : 18);
					break;
				case 17:
					num = ((other == this) ? 9 : 4);
					break;
				case 19:
					return (byte)(0) != 0;
				case 4:
					num = ((((Cfg.Script.CT_CompareTwoNumeric)(this)).Invert != ((Cfg.Script.CT_CompareTwoNumeric)(other)).Invert) ? 6 : 3);
					break;
				case 10:
					num = ((((Cfg.Script.CT_CompareTwoNumeric)(this)).IsEnemy2 != ((Cfg.Script.CT_CompareTwoNumeric)(other)).IsEnemy2) ? 8 : 16);
					break;
				case 9:
					return (byte)(1) != 0;
				case 12:
					return (byte)(0) != 0;
				case 16:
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
				case 10:
					num2 ^= ((Cfg.Script.CT_CompareTwoNumeric)(this)).IsEnemy2.GetHashCode();
					goto IL_015e;
				case 8:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CT_CompareTwoNumeric)(this)).IsTeam2.GetHashCode()));
					goto IL_01cd;
				case 7:
					if (((Cfg.Script.CT_CompareTwoNumeric)(this)).IsEnemy1)
					{
						num = 9;
						continue;
					}
					goto IL_01d9;
				case 16:
					num2 ^= ((Cfg.Script.CT_CompareTwoNumeric)(this)).CmpType.GetHashCode();
					goto IL_00b8;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Script.CT_CompareTwoNumeric)(this)).Invert)
					{
						num = 17;
						continue;
					}
					goto IL_02f1;
				case 5:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					if (((Cfg.Script.CT_CompareTwoNumeric)(this)).IsTeam2)
					{
						num = 8;
						continue;
					}
					goto IL_01cd;
				case 13:
					if (((Cfg.Script.CT_CompareTwoNumeric)(this)).Nid1 != global::Cfg.Numeric.ENumericId.None)
					{
						num = 11;
						continue;
					}
					goto IL_022d;
				case 14:
					if (((Cfg.Script.CT_CompareTwoNumeric)(this)).Nid2 != global::Cfg.Numeric.ENumericId.None)
					{
						num = 2;
						continue;
					}
					goto IL_0260;
				case 15:
					if (((Cfg.Script.CT_CompareTwoNumeric)(this)).CmpType != ENumericCmpType.Equal)
					{
						num = 16;
						continue;
					}
					goto IL_00b8;
				case 9:
					num2 ^= ((Cfg.Script.CT_CompareTwoNumeric)(this)).IsEnemy1.GetHashCode();
					goto IL_01d9;
				case 0:
					if (((Cfg.Script.CT_CompareTwoNumeric)(this)).IsTeam1)
					{
						num = 4;
						continue;
					}
					goto IL_016a;
				case 11:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CT_CompareTwoNumeric)(this)).Nid1.GetHashCode()));
					goto IL_022d;
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.Script.CT_CompareTwoNumeric)(this)).Nid2.GetHashCode()));
					goto IL_0260;
				case 12:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 17:
					num2 ^= ((Cfg.Script.CT_CompareTwoNumeric)(this)).Invert.GetHashCode();
					goto IL_02f1;
				case 4:
					num2 ^= ((Cfg.Script.CT_CompareTwoNumeric)(this)).IsTeam1.GetHashCode();
					goto IL_016a;
				case 3:
					{
						if (((Cfg.Script.CT_CompareTwoNumeric)(this)).IsEnemy2)
						{
							num = 10;
							continue;
						}
						goto IL_015e;
					}
					IL_00b8:
					num = 13;
					continue;
					IL_016a:
					num = 7;
					continue;
					IL_015e:
					num = 12;
					continue;
					IL_01d9:
					num = 14;
					continue;
					IL_0260:
					num = 1;
					continue;
					IL_022d:
					num = 0;
					continue;
					IL_01cd:
					num = 3;
					continue;
					IL_02f1:
					num = 15;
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
						goto __obf_state_494_default;
			__obf_state_494_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CompareTwoNumeric)(this)).CmpType));
				goto IL_0205;
			__obf_state_494_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((2107430259), (2107430211)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CompareTwoNumeric)(this)).Nid2));
				goto IL_00b7;
			__obf_state_494_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CompareTwoNumeric)(this)).IsEnemy2 ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0337;
			__obf_state_494_17:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CompareTwoNumeric)(this)).IsTeam2 ? ((byte)1) : ((byte)0))) != 0);
				goto IL_022d;
			__obf_state_494_7:
				if (((Cfg.Script.CT_CompareTwoNumeric)(this)).Nid1 != global::Cfg.Numeric.ENumericId.None)
				{
					goto __obf_state_494_0;
				}
				goto IL_013a;
			__obf_state_494_15:
				if (((Cfg.Script.CT_CompareTwoNumeric)(this)).CmpType != ENumericCmpType.Equal)
				{
					goto __obf_state_494_5;
				}
				goto IL_0205;
			__obf_state_494_3:
				if (_unknownFields != null)
				{
					goto __obf_state_494_16;
				}
				return;
			__obf_state_494_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CompareTwoNumeric)(this)).IsTeam1 ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0079;
			__obf_state_494_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CompareTwoNumeric)(this)).Invert ? ((byte)1) : ((byte)0))) != 0);
				goto IL_00cd;
			__obf_state_494_4:
				if (((Cfg.Script.CT_CompareTwoNumeric)(this)).Nid2 != global::Cfg.Numeric.ENumericId.None)
				{
					goto __obf_state_494_1;
				}
				goto IL_00b7;
			__obf_state_494_12:
				if (((Cfg.Script.CT_CompareTwoNumeric)(this)).IsEnemy2)
				{
					goto __obf_state_494_13;
				}
				goto IL_0337;
			__obf_state_494_8:
				if (((Cfg.Script.CT_CompareTwoNumeric)(this)).IsEnemy1)
				{
					goto __obf_state_494_6;
				}
				goto IL_0317;
			__obf_state_494_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Script.CT_CompareTwoNumeric)(this)).IsEnemy1 ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0317;
			__obf_state_494_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Script.CT_CompareTwoNumeric)(this)).Nid1));
				goto IL_013a;
			__obf_state_494_default:
				if (((Cfg.Script.CT_CompareTwoNumeric)(this)).Invert)
				{
					goto __obf_state_494_11;
				}
				goto IL_00cd;
			__obf_state_494_16:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_494_10:
				if (((Cfg.Script.CT_CompareTwoNumeric)(this)).IsTeam1)
				{
					goto __obf_state_494_9;
				}
				goto IL_0079;
			__obf_state_494_14:
				{
					if (((Cfg.Script.CT_CompareTwoNumeric)(this)).IsTeam2)
					{
						goto __obf_state_494_17;
					}
					goto IL_022d;
				}
			IL_013a:
				goto __obf_state_494_10;
			IL_022d:
				goto __obf_state_494_12;
			IL_0317:
				goto __obf_state_494_4;
			IL_0337:
				goto __obf_state_494_3;
			IL_00cd:
				goto __obf_state_494_15;
			IL_0079:
				goto __obf_state_494_8;
			IL_00b7:
				goto __obf_state_494_14;
			IL_0205:
				goto __obf_state_494_7;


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
				default:
					num2 = 0;
					if (((Cfg.Script.CT_CompareTwoNumeric)(this)).Invert)
					{
						num = 16;
						continue;
					}
					goto IL_0100;
				case 10:
					if (((Cfg.Script.CT_CompareTwoNumeric)(this)).IsTeam1)
					{
						num = 6;
						continue;
					}
					goto IL_029c;
				case 9:
					num2 += 2;
					goto IL_02b2;
				case 3:
					if (((Cfg.Script.CT_CompareTwoNumeric)(this)).CmpType != ENumericCmpType.Equal)
					{
						num = 4;
						continue;
					}
					goto IL_02a7;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CompareTwoNumeric)(this)).Nid2));
					goto IL_01bd;
				case 8:
					if (((Cfg.Script.CT_CompareTwoNumeric)(this)).Nid2 != global::Cfg.Numeric.ENumericId.None)
					{
						num = 5;
						continue;
					}
					goto IL_01bd;
				case 16:
					num2 += 2;
					goto IL_0100;
				case 11:
					if (_unknownFields != null)
					{
						num = 14;
						continue;
					}
					break;
				case 17:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CompareTwoNumeric)(this)).Nid1))));
					goto IL_0116;
				case 15:
					if (((Cfg.Script.CT_CompareTwoNumeric)(this)).IsEnemy2)
					{
						num = 9;
						continue;
					}
					goto IL_02b2;
				case 13:
					if (((Cfg.Script.CT_CompareTwoNumeric)(this)).Nid1 != global::Cfg.Numeric.ENumericId.None)
					{
						num = 17;
						continue;
					}
					goto IL_0116;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Script.CT_CompareTwoNumeric)(this)).CmpType))))));
					goto IL_02a7;
				case 2:
					if (((Cfg.Script.CT_CompareTwoNumeric)(this)).IsTeam2)
					{
						num = 12;
						continue;
					}
					goto IL_010b;
				case 1:
					num2 = ExprUtility.Add((num2), (2));
					goto IL_01c8;
				case 12:
					num2 += 2;
					goto IL_010b;
				case 14:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					if (((Cfg.Script.CT_CompareTwoNumeric)(this)).IsEnemy1)
					{
						num = 1;
						continue;
					}
					goto IL_01c8;
				case 6:
					{
						num2 += 2;
						goto IL_029c;
					}
					IL_02a7:
					num = 13;
					continue;
					IL_01c8:
					num = 8;
					continue;
					IL_010b:
					num = 15;
					continue;
					IL_02b2:
					num = 11;
					continue;
					IL_0116:
					num = 10;
					continue;
					IL_0100:
					num = 3;
					continue;
					IL_029c:
					num = 0;
					continue;
					IL_01bd:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CT_CompareTwoNumeric other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_495_default;
			__obf_state_495_default:
				if (((Cfg.Script.CT_CompareTwoNumeric)(other)).Invert)
				{
					goto __obf_state_495_16;
				}
				goto IL_023f;
			__obf_state_495_13:
				((Cfg.Script.CT_CompareTwoNumeric)(this)).IsEnemy1 = ((((Cfg.Script.CT_CompareTwoNumeric)(other)).IsEnemy1 ? ((byte)1) : ((byte)0))) != 0;
				goto IL_015d;
			__obf_state_495_2:
				if (((Cfg.Script.CT_CompareTwoNumeric)(other)).Nid2 != global::Cfg.Numeric.ENumericId.None)
				{
					goto __obf_state_495_14;
				}
				goto IL_0183;
			__obf_state_495_3:
				((Cfg.Script.CT_CompareTwoNumeric)(this)).IsTeam2 = ((((Cfg.Script.CT_CompareTwoNumeric)(other)).IsTeam2 ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0112;
			__obf_state_495_11:
				((Cfg.Script.CT_CompareTwoNumeric)(this)).Nid1 = (Cfg.Numeric.ENumericId)((int)((Cfg.Script.CT_CompareTwoNumeric)(other)).Nid1);
				goto IL_0152;
			__obf_state_495_6:
				((Cfg.Script.CT_CompareTwoNumeric)(this)).IsTeam1 = ((((Cfg.Script.CT_CompareTwoNumeric)(other)).IsTeam1 ? ((byte)1) : ((byte)0))) != 0;
				goto IL_00cc;
			__obf_state_495_15:
				if (((Cfg.Script.CT_CompareTwoNumeric)(other)).IsEnemy1)
				{
					goto __obf_state_495_13;
				}
				goto IL_015d;
			__obf_state_495_0:
				((Cfg.Script.CT_CompareTwoNumeric)(this)).IsEnemy2 = ((((Cfg.Script.CT_CompareTwoNumeric)(other)).IsEnemy2 ? ((byte)1) : ((byte)0))) != 0;
				goto IL_01c6;
			__obf_state_495_16:
				((Cfg.Script.CT_CompareTwoNumeric)(this)).Invert = ((((Cfg.Script.CT_CompareTwoNumeric)(other)).Invert ? ((byte)1) : ((byte)0))) != 0;
				goto IL_023f;
			__obf_state_495_1:
				if (((Cfg.Script.CT_CompareTwoNumeric)(other)).IsTeam2)
				{
					goto __obf_state_495_3;
				}
				goto IL_0112;
			__obf_state_495_9:
				if (((Cfg.Script.CT_CompareTwoNumeric)(other)).CmpType != ENumericCmpType.Equal)
				{
					goto __obf_state_495_5;
				}
				goto IL_020d;
			__obf_state_495_14:
				((Cfg.Script.CT_CompareTwoNumeric)(this)).Nid2 = (Cfg.Numeric.ENumericId)((int)((Cfg.Script.CT_CompareTwoNumeric)(other)).Nid2);
				goto IL_0183;
			__obf_state_495_10:
				if (((Cfg.Script.CT_CompareTwoNumeric)(other)).IsEnemy2)
				{
					goto __obf_state_495_0;
				}
				goto IL_01c6;
			__obf_state_495_8:
				if (((Cfg.Script.CT_CompareTwoNumeric)(other)).Nid1 != global::Cfg.Numeric.ENumericId.None)
				{
					goto __obf_state_495_11;
				}
				goto IL_0152;
			__obf_state_495_5:
				((Cfg.Script.CT_CompareTwoNumeric)(this)).CmpType = (Cfg.Script.ENumericCmpType)((int)((Cfg.Script.CT_CompareTwoNumeric)(other)).CmpType);
				goto IL_020d;
			__obf_state_495_7:
				if (((Cfg.Script.CT_CompareTwoNumeric)(other)).IsTeam1)
				{
					goto __obf_state_495_6;
				}
				goto IL_00cc;
			__obf_state_495_12:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_023f:
				goto __obf_state_495_9;
			IL_0183:
				goto __obf_state_495_1;
			IL_020d:
				goto __obf_state_495_8;
			IL_015d:
				goto __obf_state_495_2;
			IL_01c6:
				goto __obf_state_495_12;
			IL_00cc:
				goto __obf_state_495_15;
			IL_0152:
				goto __obf_state_495_7;
			IL_0112:
				goto __obf_state_495_10;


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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 1:
						num = ((num2 != (uint)(40)) ? 16 : 0);
						continue;
					case 11:
						if (num2 != (uint)32)
						{
							goto IL_00bf;
						}
						num = 4;
						continue;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 14;
							continue;
						}
						return;
					case 4:
						((Cfg.Script.CT_CompareTwoNumeric)(this)).IsTeam1 = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 18:
						((Cfg.Script.CT_CompareTwoNumeric)(this)).Nid1 = (Cfg.Numeric.ENumericId)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 13:
						((Cfg.Script.CT_CompareTwoNumeric)(this)).CmpType = (Cfg.Script.ENumericCmpType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 16:
						if (num2 != (uint)ExprUtility.Xor((2107430259), (2107430211)))
						{
							goto IL_00bf;
						}
						num = 20;
						continue;
					case 2:
						num = ((num2 == (uint)8) ? 10 : 15);
						continue;
					case 0:
						((Cfg.Script.CT_CompareTwoNumeric)(this)).IsEnemy1 = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 20:
						((Cfg.Script.CT_CompareTwoNumeric)(this)).Nid2 = (Cfg.Numeric.ENumericId)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 8:
						((Cfg.Script.CT_CompareTwoNumeric)(this)).IsEnemy2 = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 7:
						num = ((num2 > (uint)(2107430259 ^ 0x7D9CD543)) ? 19 : 1);
						continue;
					case 9:
						if (num2 != (uint)64)
						{
							goto IL_00bf;
						}
						num = 8;
						continue;
					case 17:
						((Cfg.Script.CT_CompareTwoNumeric)(this)).IsTeam2 = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 15:
						if (num2 != (uint)16)
						{
							goto IL_00bf;
						}
						num = 13;
						continue;
					default:
						num = ((num2 <= (uint)32) ? 12 : 7);
						continue;
					case 12:
						num = ((num2 > (uint)16) ? 5 : 2);
						continue;
					case 10:
						((Cfg.Script.CT_CompareTwoNumeric)(this)).Invert = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 5:
						num = ((num2 == (uint)(24)) ? 18 : 11);
						continue;
					case 19:
						{
							num = ((num2 != (uint)56) ? 9 : 17);
							continue;
						}
						IL_00bf:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}
