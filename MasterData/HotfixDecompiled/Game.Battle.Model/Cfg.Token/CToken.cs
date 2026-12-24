namespace Cfg.Token
{
	public sealed class CToken : IMessage<CToken>, IMessage, IEquatable<CToken>, IDeepCloneable<CToken>, IBufferMessage
	{
		private static readonly MessageParser<CToken> _parser = new MessageParser<CToken>(() => new CToken());

		private UnknownFieldSet _unknownFields;

		public const int TypeFieldNumber = 1;

		private ETokenType type_;

		public const int StateFieldNumber = 2;

		private int state_;

		public const int BInheritFieldNumber = 6;

		private bool bInherit_;

		public const int TokenFlagFieldNumber = 7;

		private ETokenFlag tokenFlag_;

		public const int HoldNumFieldNumber = 8;

		private global::Cfg.Numeric.ENumericId holdNum_;

		public const int ActiveNumFieldNumber = 9;

		private global::Cfg.Numeric.ENumericId activeNum_;

		public const int CostNumFieldNumber = 10;

		private global::Cfg.Numeric.ENumericId costNum_;

		public const int MaxFieldNumber = 11;

		private int max_;

		public const int TargetFieldNumber = 12;

		private ETokenTarget target_;

		public const int NumFieldNumber = 13;

		private static readonly FieldCodec<global::Cfg.Passiveskill.NumGroup> _repeated_num_codec = FieldCodec.ForMessage(((uint)106), (MessageParser<Cfg.Passiveskill.NumGroup>)(Cfg.Passiveskill.NumGroup.Parser));

		private readonly RepeatedField<global::Cfg.Passiveskill.NumGroup> num_ = new RepeatedField<global::Cfg.Passiveskill.NumGroup>();

		public const int PSkillFieldNumber = 14;

		private int pSkill_;

		[DebuggerNonUserCode]
		public static MessageParser<CToken> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTokenReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Token.CToken.Descriptor;

		[DebuggerNonUserCode]
		public ETokenType Type
		{
			get
			{
				return type_;
			}
			set
			{
				type_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int State
		{
			get
			{
				return state_;
			}
			set
			{
				state_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool BInherit
		{
			get
			{
				return bInherit_;
			}
			set
			{
				bInherit_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ETokenFlag TokenFlag
		{
			get
			{
				return tokenFlag_;
			}
			set
			{
				tokenFlag_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Numeric.ENumericId HoldNum
		{
			get
			{
				return holdNum_;
			}
			set
			{
				holdNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Numeric.ENumericId ActiveNum
		{
			get
			{
				return activeNum_;
			}
			set
			{
				activeNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Numeric.ENumericId CostNum
		{
			get
			{
				return costNum_;
			}
			set
			{
				costNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Max
		{
			get
			{
				return max_;
			}
			set
			{
				max_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ETokenTarget Target
		{
			get
			{
				return target_;
			}
			set
			{
				target_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<global::Cfg.Passiveskill.NumGroup> Num => num_;

		[DebuggerNonUserCode]
		public int PSkill
		{
			get
			{
				return pSkill_;
			}
			set
			{
				pSkill_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CToken()
		{
		}

		[DebuggerNonUserCode]
		public CToken(CToken other)
			: this()
		{
			type_ = other.type_;
			state_ = other.state_;
			bInherit_ = other.bInherit_;
			tokenFlag_ = other.tokenFlag_;
			holdNum_ = other.holdNum_;
			activeNum_ = other.activeNum_;
			costNum_ = other.costNum_;
			max_ = other.max_;
			target_ = other.target_;
			num_ = ((RepeatedField<Cfg.Passiveskill.NumGroup>)(other.num_)).Clone();
			pSkill_ = other.pSkill_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CToken Clone()
		{
			return new CToken(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Token.CToken)(this)).Equals((Cfg.Token.CToken)(other as CToken));
		}

		[DebuggerNonUserCode]
		public bool Equals(CToken other)
		{
			int num = ((other != null) ? 16 : 18);
			while (true)
			{
				switch (num)
				{
				case 23:
					return (byte)(0) != 0;
				case 0:
					num = ((((Cfg.Token.CToken)(this)).CostNum != ((Cfg.Token.CToken)(other)).CostNum) ? 6 : 2);
					break;
				case 14:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return (byte)(0) != 0;
				case 8:
					num = ((((Cfg.Token.CToken)(this)).ActiveNum != ((Cfg.Token.CToken)(other)).ActiveNum) ? 12 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((((Cfg.Token.CToken)(this)).Max == ((Cfg.Token.CToken)(other)).Max) ? 19 : 4);
					break;
				case 3:
					num = ((((Cfg.Token.CToken)(this)).State != ((Cfg.Token.CToken)(other)).State) ? 23 : 25);
					break;
				case 15:
					num = ((((Cfg.Token.CToken)(this)).PSkill != ((Cfg.Token.CToken)(other)).PSkill) ? 24 : 9);
					break;
				case 22:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)(0) != 0;
				case 13:
					num = ((((Cfg.Token.CToken)(this)).HoldNum == ((Cfg.Token.CToken)(other)).HoldNum) ? 8 : 10);
					break;
				case 21:
					num = ((!((RepeatedField<Cfg.Passiveskill.NumGroup>)(num_)).Equals((RepeatedField<Cfg.Passiveskill.NumGroup>)(other.num_))) ? 11 : 15);
					break;
				case 11:
					return (byte)(0) != 0;
				case 17:
					num = ((((Cfg.Token.CToken)(this)).TokenFlag != ((Cfg.Token.CToken)(other)).TokenFlag) ? 7 : 13);
					break;
				case 16:
					num = ((other == this) ? 14 : 5);
					break;
				case 20:
					return (byte)(0) != 0;
				case 24:
					return (byte)(0) != 0;
				case 19:
					num = ((((Cfg.Token.CToken)(this)).Target != ((Cfg.Token.CToken)(other)).Target) ? 1 : 21);
					break;
				case 25:
					num = ((((Cfg.Token.CToken)(this)).BInherit == ((Cfg.Token.CToken)(other)).BInherit) ? 17 : 22);
					break;
				case 12:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)(0) != 0;
				case 10:
					return (byte)(0) != 0;
				case 5:
					num = ((((Cfg.Token.CToken)(this)).Type != ((Cfg.Token.CToken)(other)).Type) ? 20 : 3);
					break;
				case 9:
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
					num2 ^= num_.GetHashCode();
					if (((Cfg.Token.CToken)(this)).PSkill != 0)
					{
						num = 12;
						continue;
					}
					goto IL_00bb;
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.Token.CToken)(this)).Max.GetHashCode()));
					goto IL_01b1;
				case 1:
					if (((Cfg.Token.CToken)(this)).CostNum != global::Cfg.Numeric.ENumericId.None)
					{
						num = 7;
						continue;
					}
					goto IL_03aa;
				case 11:
					if (_unknownFields != null)
					{
						num = 17;
						continue;
					}
					break;
				case 15:
					if (((Cfg.Token.CToken)(this)).Target != ETokenTarget.Self)
					{
						num = 21;
						continue;
					}
					goto IL_0249;
				case 9:
					num2 ^= ((Cfg.Token.CToken)(this)).ActiveNum.GetHashCode();
					goto IL_00af;
				case 7:
					num2 ^= ((Cfg.Token.CToken)(this)).CostNum.GetHashCode();
					goto IL_03aa;
				case 18:
					num2 ^= ((Cfg.Token.CToken)(this)).State.GetHashCode();
					goto IL_0309;
				default:
					num2 = 1;
					if (((Cfg.Token.CToken)(this)).Type != ETokenType.Focus)
					{
						num = 8;
						continue;
					}
					goto IL_0119;
				case 17:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 21:
					num2 ^= ((Cfg.Token.CToken)(this)).Target.GetHashCode();
					goto IL_0249;
				case 3:
					if (((Cfg.Token.CToken)(this)).State != 0)
					{
						num = 18;
						continue;
					}
					goto IL_0309;
				case 14:
					num2 = ExprUtility.Xor((num2), (((Cfg.Token.CToken)(this)).BInherit.GetHashCode()));
					goto IL_010d;
				case 12:
					num2 ^= ((Cfg.Token.CToken)(this)).PSkill.GetHashCode();
					goto IL_00bb;
				case 5:
					if (((Cfg.Token.CToken)(this)).Max != 0)
					{
						num = 2;
						continue;
					}
					goto IL_01b1;
				case 6:
					if (((Cfg.Token.CToken)(this)).BInherit)
					{
						num = 14;
						continue;
					}
					goto IL_010d;
				case 16:
					if (((Cfg.Token.CToken)(this)).TokenFlag != ETokenFlag.None)
					{
						num = 13;
						continue;
					}
					goto IL_0101;
				case 13:
					num2 ^= ((Cfg.Token.CToken)(this)).TokenFlag.GetHashCode();
					goto IL_0101;
				case 8:
					num2 ^= ((Cfg.Token.CToken)(this)).Type.GetHashCode();
					goto IL_0119;
				case 20:
					if (((Cfg.Token.CToken)(this)).ActiveNum != global::Cfg.Numeric.ENumericId.None)
					{
						num = 9;
						continue;
					}
					goto IL_00af;
				case 10:
					num2 ^= ((Cfg.Token.CToken)(this)).HoldNum.GetHashCode();
					goto IL_038c;
				case 19:
					{
						if (((Cfg.Token.CToken)(this)).HoldNum != global::Cfg.Numeric.ENumericId.None)
						{
							num = 10;
							continue;
						}
						goto IL_038c;
					}
					IL_0249:
					num = 4;
					continue;
					IL_038c:
					num = 20;
					continue;
					IL_0101:
					num = 19;
					continue;
					IL_00bb:
					num = 11;
					continue;
					IL_010d:
					num = 16;
					continue;
					IL_03aa:
					num = 5;
					continue;
					IL_0119:
					num = 3;
					continue;
					IL_0309:
					num = 6;
					continue;
					IL_00af:
					num = 1;
					continue;
					IL_01b1:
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
						goto __obf_state_39_default;
			__obf_state_39_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Token.CToken)(this)).Max));
				goto IL_041e;
			__obf_state_39_18:
				if (((Cfg.Token.CToken)(this)).State != 0)
				{
					goto __obf_state_39_13;
				}
				goto IL_0350;
			__obf_state_39_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Token.CToken)(this)).CostNum));
				goto IL_027b;
			__obf_state_39_10:
				if (((Cfg.Token.CToken)(this)).Max != 0)
				{
					goto __obf_state_39_11;
				}
				goto IL_041e;
			__obf_state_39_3:
				((RepeatedField<Cfg.Passiveskill.NumGroup>)(num_)).WriteTo(ref output, (FieldCodec<Cfg.Passiveskill.NumGroup>)(_repeated_num_codec));
				if (((Cfg.Token.CToken)(this)).PSkill != 0)
				{
					goto __obf_state_39_20;
				}
				goto IL_025e;
			__obf_state_39_12:
				if (((Cfg.Token.CToken)(this)).CostNum != global::Cfg.Numeric.ENumericId.None)
				{
					goto __obf_state_39_2;
				}
				goto IL_027b;
			__obf_state_39_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(537900291 ^ 0x200FB563))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Token.CToken)(this)).Target));
				goto IL_03a0;
			__obf_state_39_6:
				if (((Cfg.Token.CToken)(this)).BInherit)
				{
					goto __obf_state_39_16;
				}
				goto IL_0071;
			__obf_state_39_17:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Token.CToken)(this)).ActiveNum));
				goto IL_0243;
			__obf_state_39_14:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_39_default:
				if (((Cfg.Token.CToken)(this)).Type != ETokenType.Focus)
				{
					goto __obf_state_39_21;
				}
				goto IL_03dd;
			__obf_state_39_7:
				if (_unknownFields != null)
				{
					goto __obf_state_39_14;
				}
				return;
			__obf_state_39_15:
				if (((Cfg.Token.CToken)(this)).TokenFlag != ETokenFlag.None)
				{
					goto __obf_state_39_8;
				}
				goto IL_022d;
			__obf_state_39_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((2107430259), (2107430211)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Token.CToken)(this)).BInherit ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0071;
			__obf_state_39_20:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((-1283068237), (-1515113008)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Token.CToken)(this)).PSkill));
				goto IL_025e;
			__obf_state_39_21:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Token.CToken)(this)).Type));
				goto IL_03dd;
			__obf_state_39_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Token.CToken)(this)).HoldNum));
				goto IL_00aa;
			__obf_state_39_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Token.CToken)(this)).State));
				goto IL_0350;
			__obf_state_39_19:
				if (((Cfg.Token.CToken)(this)).HoldNum != global::Cfg.Numeric.ENumericId.None)
				{
					goto __obf_state_39_4;
				}
				goto IL_00aa;
			__obf_state_39_5:
				if (((Cfg.Token.CToken)(this)).Target != ETokenTarget.Self)
				{
					goto __obf_state_39_1;
				}
				goto IL_03a0;
			__obf_state_39_9:
				if (((Cfg.Token.CToken)(this)).ActiveNum != global::Cfg.Numeric.ENumericId.None)
				{
					goto __obf_state_39_17;
				}
				goto IL_0243;
			__obf_state_39_8:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Token.CToken)(this)).TokenFlag));
					goto IL_022d;
				}
			IL_0350:
				goto __obf_state_39_6;
			IL_025e:
				goto __obf_state_39_7;
			IL_00aa:
				goto __obf_state_39_9;
			IL_022d:
				goto __obf_state_39_19;
			IL_027b:
				goto __obf_state_39_10;
			IL_03dd:
				goto __obf_state_39_18;
			IL_0243:
				goto __obf_state_39_12;
			IL_0071:
				goto __obf_state_39_15;
			IL_03a0:
				goto __obf_state_39_3;
			IL_041e:
				goto __obf_state_39_5;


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
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Token.CToken)(this)).Max))));
					goto IL_043a;
				case 1:
					if (((Cfg.Token.CToken)(this)).TokenFlag != ETokenFlag.None)
					{
						num = 20;
						continue;
					}
					goto IL_0144;
				case 14:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 18:
					if (((Cfg.Token.CToken)(this)).BInherit)
					{
						num = 4;
						continue;
					}
					goto IL_015a;
				case 13:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Token.CToken)(this)).State));
					goto IL_01f4;
				case 9:
					if (((Cfg.Token.CToken)(this)).Max != 0)
					{
						num = 11;
						continue;
					}
					goto IL_043a;
				case 15:
					if (((Cfg.Token.CToken)(this)).State != 0)
					{
						num = 13;
						continue;
					}
					goto IL_01f4;
				case 8:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Token.CToken)(this)).Type))));
					goto IL_00f3;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Token.CToken)(this)).Type != ETokenType.Focus)
					{
						num = 8;
						continue;
					}
					goto IL_00f3;
				case 16:
					if (((Cfg.Token.CToken)(this)).HoldNum != global::Cfg.Numeric.ENumericId.None)
					{
						num = 21;
						continue;
					}
					goto IL_0304;
				case 17:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Token.CToken)(this)).Target))));
					goto IL_00a4;
				case 5:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Token.CToken)(this)).PSkill))));
					goto IL_03dd;
				case 12:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Token.CToken)(this)).ActiveNum));
					goto IL_03d2;
				case 3:
					if (((Cfg.Token.CToken)(this)).CostNum != global::Cfg.Numeric.ENumericId.None)
					{
						num = 10;
						continue;
					}
					goto IL_0170;
				case 4:
					num2 += 2;
					goto IL_015a;
				case 20:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Token.CToken)(this)).TokenFlag))));
					goto IL_0144;
				case 10:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Token.CToken)(this)).CostNum));
					goto IL_0170;
				case 7:
					if (((Cfg.Token.CToken)(this)).ActiveNum != global::Cfg.Numeric.ENumericId.None)
					{
						num = 12;
						continue;
					}
					goto IL_03d2;
				case 0:
					if (_unknownFields != null)
					{
						num = 14;
						continue;
					}
					break;
				case 6:
					num2 += ((RepeatedField<Cfg.Passiveskill.NumGroup>)(num_)).CalculateSize((FieldCodec<Cfg.Passiveskill.NumGroup>)(_repeated_num_codec));
					if (((Cfg.Token.CToken)(this)).PSkill != 0)
					{
						num = 5;
						continue;
					}
					goto IL_03dd;
				case 19:
					if (((Cfg.Token.CToken)(this)).Target != ETokenTarget.Self)
					{
						num = 17;
						continue;
					}
					goto IL_00a4;
				case 21:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Token.CToken)(this)).HoldNum))));
						goto IL_0304;
					}
					IL_01f4:
					num = 18;
					continue;
					IL_015a:
					num = 1;
					continue;
					IL_0170:
					num = 9;
					continue;
					IL_03d2:
					num = 3;
					continue;
					IL_03dd:
					num = 0;
					continue;
					IL_00a4:
					num = 6;
					continue;
					IL_0304:
					num = 7;
					continue;
					IL_00f3:
					num = 15;
					continue;
					IL_043a:
					num = 19;
					continue;
					IL_0144:
					num = 16;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CToken other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_40_default;
			__obf_state_40_10:
				((Cfg.Token.CToken)(this)).PSkill = (((Cfg.Token.CToken)(other)).PSkill);
				goto IL_02bf;
			__obf_state_40_18:
				((Cfg.Token.CToken)(this)).ActiveNum = (Cfg.Numeric.ENumericId)((int)((Cfg.Token.CToken)(other)).ActiveNum);
				goto IL_029c;
			__obf_state_40_0:
				((RepeatedField<Cfg.Passiveskill.NumGroup>)(num_)).Add((IEnumerable<Cfg.Passiveskill.NumGroup>)(other.num_));
				if (((Cfg.Token.CToken)(other)).PSkill != 0)
				{
					goto __obf_state_40_10;
				}
				goto IL_02bf;
			__obf_state_40_13:
				((Cfg.Token.CToken)(this)).CostNum = (Cfg.Numeric.ENumericId)((int)((Cfg.Token.CToken)(other)).CostNum);
				goto IL_022b;
			__obf_state_40_2:
				if (((Cfg.Token.CToken)(other)).Max != 0)
				{
					goto __obf_state_40_6;
				}
				goto IL_0126;
			__obf_state_40_1:
				((Cfg.Token.CToken)(this)).BInherit = ((((Cfg.Token.CToken)(other)).BInherit ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0103;
			__obf_state_40_default:
				if (((Cfg.Token.CToken)(other)).Type != ETokenType.Focus)
				{
					goto __obf_state_40_14;
				}
				goto IL_0286;
			__obf_state_40_6:
				((Cfg.Token.CToken)(this)).Max = (((Cfg.Token.CToken)(other)).Max);
				goto IL_0126;
			__obf_state_40_12:
				if (((Cfg.Token.CToken)(other)).State != 0)
				{
					goto __obf_state_40_17;
				}
				goto IL_0241;
			__obf_state_40_20:
				if (((Cfg.Token.CToken)(other)).ActiveNum != global::Cfg.Numeric.ENumericId.None)
				{
					goto __obf_state_40_18;
				}
				goto IL_029c;
			__obf_state_40_14:
				((Cfg.Token.CToken)(this)).Type = (Cfg.Token.ETokenType)((int)((Cfg.Token.CToken)(other)).Type);
				goto IL_0286;
			__obf_state_40_11:
				if (((Cfg.Token.CToken)(other)).TokenFlag != ETokenFlag.None)
				{
					goto __obf_state_40_9;
				}
				goto IL_019d;
			__obf_state_40_9:
				((Cfg.Token.CToken)(this)).TokenFlag = (Cfg.Token.ETokenFlag)((int)((Cfg.Token.CToken)(other)).TokenFlag);
				goto IL_019d;
			__obf_state_40_19:
				if (((Cfg.Token.CToken)(other)).BInherit)
				{
					goto __obf_state_40_1;
				}
				goto IL_0103;
			__obf_state_40_7:
				if (((Cfg.Token.CToken)(other)).CostNum != global::Cfg.Numeric.ENumericId.None)
				{
					goto __obf_state_40_13;
				}
				goto IL_022b;
			__obf_state_40_5:
				((Cfg.Token.CToken)(this)).HoldNum = (Cfg.Numeric.ENumericId)((int)((Cfg.Token.CToken)(other)).HoldNum);
				goto IL_024c;
			__obf_state_40_4:
				((Cfg.Token.CToken)(this)).Target = (Cfg.Token.ETokenTarget)((int)((Cfg.Token.CToken)(other)).Target);
				goto IL_00cb;
			__obf_state_40_17:
				((Cfg.Token.CToken)(this)).State = (((Cfg.Token.CToken)(other)).State);
				goto IL_0241;
			__obf_state_40_3:
				if (((Cfg.Token.CToken)(other)).Target != ETokenTarget.Self)
				{
					goto __obf_state_40_4;
				}
				goto IL_00cb;
			__obf_state_40_15:
				if (((Cfg.Token.CToken)(other)).HoldNum != global::Cfg.Numeric.ENumericId.None)
				{
					goto __obf_state_40_5;
				}
				goto IL_024c;
			__obf_state_40_8:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0126:
				goto __obf_state_40_3;
			IL_00cb:
				goto __obf_state_40_0;
			IL_024c:
				goto __obf_state_40_20;
			IL_022b:
				goto __obf_state_40_2;
			IL_019d:
				goto __obf_state_40_15;
			IL_02bf:
				goto __obf_state_40_8;
			IL_0241:
				goto __obf_state_40_19;
			IL_029c:
				goto __obf_state_40_7;
			IL_0286:
				goto __obf_state_40_12;
			IL_0103:
				goto __obf_state_40_11;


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
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 16:
						if (num2 != (uint)ExprUtility.Add((-1630708005), (1630708093)))
						{
							goto IL_0116;
						}
						num = 5;
						continue;
					case 26:
						num = ((num2 == (uint)80) ? 19 : 16);
						continue;
					case 9:
						num = ((num2 > (uint)16) ? 14 : 25);
						continue;
					case 13:
						((Cfg.Token.CToken)(this)).ActiveNum = (Cfg.Numeric.ENumericId)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 19:
						((Cfg.Token.CToken)(this)).CostNum = (Cfg.Numeric.ENumericId)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 15:
						if (num2 != (uint)(112))
						{
							goto IL_0116;
						}
						num = 20;
						continue;
					case 23:
						num = ((num2 != (uint)72) ? 26 : 13);
						continue;
					case 24:
						if (num2 == (uint)64)
						{
							num = 0;
							continue;
						}
						goto IL_0116;
					case 14:
						num = ((num2 != (uint)(2107430259 ^ 0x7D9CD543)) ? 7 : 8);
						continue;
					default:
						num = ((num2 <= (uint)64) ? 9 : 4);
						continue;
					case 11:
						if (num2 == (uint)16)
						{
							num = 22;
							continue;
						}
						goto IL_0116;
					case 12:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 18:
						((Cfg.Token.CToken)(this)).TokenFlag = (Cfg.Token.ETokenFlag)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 4:
						num = ((num2 > (uint)ExprUtility.Add((-1630708005), (1630708093))) ? 10 : 23);
						continue;
					case 25:
						num = ((num2 == (uint)8) ? 17 : 11);
						continue;
					case 20:
						((Cfg.Token.CToken)(this)).PSkill = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((Cfg.Token.CToken)(this)).HoldNum = (Cfg.Numeric.ENumericId)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 5:
						((Cfg.Token.CToken)(this)).Max = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						num = ((num2 != (uint)56) ? 24 : 18);
						continue;
					case 10:
						num = ((num2 != (uint)ExprUtility.Xor((537900291), (537900387))) ? 6 : 2);
						continue;
					case 6:
						num = ((num2 == (uint)106) ? 21 : 15);
						continue;
					case 8:
						((Cfg.Token.CToken)(this)).BInherit = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 21:
						((RepeatedField<Cfg.Passiveskill.NumGroup>)(num_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Passiveskill.NumGroup>)(_repeated_num_codec));
						break;
					case 2:
						((Cfg.Token.CToken)(this)).Target = (Cfg.Token.ETokenTarget)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 17:
						((Cfg.Token.CToken)(this)).Type = (Cfg.Token.ETokenType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 22:
						{
							((Cfg.Token.CToken)(this)).State = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_0116:
						num = 12;
						continue;
					}
					break;
				}
			}
		}
	}
}
