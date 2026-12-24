namespace Cfg.Passiveskill
{
	public sealed class CNumericSkill : IMessage<CNumericSkill>, IMessage, IEquatable<CNumericSkill>, IDeepCloneable<CNumericSkill>, IBufferMessage
	{
		private static readonly MessageParser<CNumericSkill> _parser = new MessageParser<CNumericSkill>(() => new CNumericSkill());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int VTypeIDFieldNumber = 2;

		private int vTypeID_;

		public const int StyleIDFieldNumber = 3;

		private int styleID_;

		public const int UnlockValueFieldNumber = 4;

		private int unlockValue_;

		public const int NumFieldNumber = 10;

		private static readonly FieldCodec<NumGroup> _repeated_num_codec = FieldCodec.ForMessage(((uint)82), (MessageParser<Cfg.Passiveskill.NumGroup>)(Cfg.Passiveskill.NumGroup.Parser));

		private readonly RepeatedField<NumGroup> num_ = new RepeatedField<NumGroup>();

		public const int PSkillIDFieldNumber = 11;

		private int pSkillID_;

		public const int PSkillLevelFieldNumber = 12;

		private int pSkillLevel_;

		public const int NumericStarIntervalFieldNumber = 19;

		private int numericStarInterval_;

		public const int NumOtherCoreboxCharactersFieldNumber = 20;

		private bool numOtherCoreboxCharacters_;

		[DebuggerNonUserCode]
		public static MessageParser<CNumericSkill> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPassiveskillReflection.Descriptor)).MessageTypes[7];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Passiveskill.CNumericSkill.Descriptor;

		[DebuggerNonUserCode]
		public int Id
		{
			get
			{
				return id_;
			}
			set
			{
				id_ = value;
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
		public int StyleID
		{
			get
			{
				return styleID_;
			}
			set
			{
				styleID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int UnlockValue
		{
			get
			{
				return unlockValue_;
			}
			set
			{
				unlockValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<NumGroup> Num => num_;

		[DebuggerNonUserCode]
		public int PSkillID
		{
			get
			{
				return pSkillID_;
			}
			set
			{
				pSkillID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int PSkillLevel
		{
			get
			{
				return pSkillLevel_;
			}
			set
			{
				pSkillLevel_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int NumericStarInterval
		{
			get
			{
				return numericStarInterval_;
			}
			set
			{
				numericStarInterval_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool NumOtherCoreboxCharacters
		{
			get
			{
				return numOtherCoreboxCharacters_;
			}
			set
			{
				numOtherCoreboxCharacters_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CNumericSkill()
		{
		}

		[DebuggerNonUserCode]
		public CNumericSkill(CNumericSkill other)
			: this()
		{
			id_ = other.id_;
			vTypeID_ = other.vTypeID_;
			styleID_ = other.styleID_;
			unlockValue_ = other.unlockValue_;
			num_ = ((RepeatedField<Cfg.Passiveskill.NumGroup>)(other.num_)).Clone();
			pSkillID_ = other.pSkillID_;
			pSkillLevel_ = other.pSkillLevel_;
			numericStarInterval_ = other.numericStarInterval_;
			numOtherCoreboxCharacters_ = other.numOtherCoreboxCharacters_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CNumericSkill Clone()
		{
			return new CNumericSkill(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Passiveskill.CNumericSkill)(this)).Equals((Cfg.Passiveskill.CNumericSkill)(other as CNumericSkill));
		}

		[DebuggerNonUserCode]
		public bool Equals(CNumericSkill other)
		{
			int num = ((other == null) ? 18 : 15);
			while (true)
			{
				switch (num)
				{
				case 15:
					num = ((other != this) ? 0 : 6);
					break;
				case 14:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 17:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((((Cfg.Passiveskill.CNumericSkill)(this)).PSkillID != ((Cfg.Passiveskill.CNumericSkill)(other)).PSkillID) ? 10 : 16);
					break;
				case 11:
					num = ((((Cfg.Passiveskill.CNumericSkill)(this)).NumericStarInterval == ((Cfg.Passiveskill.CNumericSkill)(other)).NumericStarInterval) ? 3 : 13);
					break;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((((Cfg.Passiveskill.CNumericSkill)(this)).Id != ((Cfg.Passiveskill.CNumericSkill)(other)).Id) ? 9 : 2);
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					return (byte)(0) != 0;
				case 16:
					num = ((((Cfg.Passiveskill.CNumericSkill)(this)).PSkillLevel != ((Cfg.Passiveskill.CNumericSkill)(other)).PSkillLevel) ? 17 : 11);
					break;
				case 19:
					num = ((!((RepeatedField<Cfg.Passiveskill.NumGroup>)(num_)).Equals((RepeatedField<Cfg.Passiveskill.NumGroup>)(other.num_))) ? 1 : 7);
					break;
				case 3:
					num = ((((Cfg.Passiveskill.CNumericSkill)(this)).NumOtherCoreboxCharacters == ((Cfg.Passiveskill.CNumericSkill)(other)).NumOtherCoreboxCharacters) ? 20 : 5);
					break;
				case 1:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((((Cfg.Passiveskill.CNumericSkill)(this)).VTypeID != ((Cfg.Passiveskill.CNumericSkill)(other)).VTypeID) ? 21 : 4);
					break;
				case 21:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 4:
					num = ((((Cfg.Passiveskill.CNumericSkill)(this)).StyleID != ((Cfg.Passiveskill.CNumericSkill)(other)).StyleID) ? 8 : 12);
					break;
				case 12:
					num = ((((Cfg.Passiveskill.CNumericSkill)(this)).UnlockValue == ((Cfg.Passiveskill.CNumericSkill)(other)).UnlockValue) ? 19 : 14);
					break;
				case 6:
					return (byte)(1) != 0;
				case 20:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 15;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 14:
					num2 ^= num_.GetHashCode();
					if (((Cfg.Passiveskill.CNumericSkill)(this)).PSkillID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_01b1;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Passiveskill.CNumericSkill)(this)).PSkillLevel.GetHashCode()));
					goto IL_0271;
				case 8:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 11:
					num2 = ExprUtility.Xor((num2), (((Cfg.Passiveskill.CNumericSkill)(this)).UnlockValue.GetHashCode()));
					goto IL_01ee;
				case 13:
					if (((Cfg.Passiveskill.CNumericSkill)(this)).NumOtherCoreboxCharacters)
					{
						num = 17;
						continue;
					}
					goto IL_0266;
				case 6:
					num2 ^= ((Cfg.Passiveskill.CNumericSkill)(this)).VTypeID.GetHashCode();
					goto IL_0158;
				case 2:
					if (((Cfg.Passiveskill.CNumericSkill)(this)).VTypeID != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0158;
				case 9:
					num2 = ExprUtility.Xor((num2), (((Cfg.Passiveskill.CNumericSkill)(this)).StyleID.GetHashCode()));
					goto IL_00a8;
				case 1:
					if (((Cfg.Passiveskill.CNumericSkill)(this)).NumericStarInterval != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0219;
				case 5:
					num2 ^= ((Cfg.Passiveskill.CNumericSkill)(this)).PSkillID.GetHashCode();
					goto IL_01b1;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Passiveskill.CNumericSkill)(this)).Id != 0)
					{
						num = 16;
						continue;
					}
					goto IL_016e;
				case 3:
					if (((Cfg.Passiveskill.CNumericSkill)(this)).StyleID != 0)
					{
						num = 9;
						continue;
					}
					goto IL_00a8;
				case 7:
					if (((Cfg.Passiveskill.CNumericSkill)(this)).PSkillLevel != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0271;
				case 16:
					num2 = ExprUtility.Xor((num2), (((Cfg.Passiveskill.CNumericSkill)(this)).Id.GetHashCode()));
					goto IL_016e;
				case 10:
					if (((Cfg.Passiveskill.CNumericSkill)(this)).UnlockValue != 0)
					{
						num = 11;
						continue;
					}
					goto IL_01ee;
				case 17:
					num2 = ExprUtility.Xor((num2), (((Cfg.Passiveskill.CNumericSkill)(this)).NumOtherCoreboxCharacters.GetHashCode()));
					goto IL_0266;
				case 4:
					num2 ^= ((Cfg.Passiveskill.CNumericSkill)(this)).NumericStarInterval.GetHashCode();
					goto IL_0219;
				case 12:
					{
						if (_unknownFields != null)
						{
							num = 8;
							continue;
						}
						break;
					}
					IL_0266:
					num = 12;
					continue;
					IL_01ee:
					num = 14;
					continue;
					IL_016e:
					num = 2;
					continue;
					IL_0271:
					num = 1;
					continue;
					IL_0219:
					num = 13;
					continue;
					IL_00a8:
					num = 10;
					continue;
					IL_0158:
					num = 3;
					continue;
					IL_01b1:
					num = 7;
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
						goto __obf_state_645_default;
			__obf_state_645_0:
				if (((Cfg.Passiveskill.CNumericSkill)(this)).VTypeID != 0)
				{
					goto __obf_state_645_11;
				}
				goto IL_0207;
			__obf_state_645_1:
				if (((Cfg.Passiveskill.CNumericSkill)(this)).StyleID != 0)
				{
					goto __obf_state_645_4;
				}
				goto IL_028f;
			__obf_state_645_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)160)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Passiveskill.CNumericSkill)(this)).NumOtherCoreboxCharacters ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0083;
			__obf_state_645_14:
				if (((Cfg.Passiveskill.CNumericSkill)(this)).NumericStarInterval != 0)
				{
					goto __obf_state_645_10;
				}
				goto IL_033f;
			__obf_state_645_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Passiveskill.CNumericSkill)(this)).VTypeID));
				goto IL_0207;
			__obf_state_645_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Passiveskill.CNumericSkill)(this)).UnlockValue));
				goto IL_0168;
			__obf_state_645_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)152)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Passiveskill.CNumericSkill)(this)).NumericStarInterval));
				goto IL_033f;
			__obf_state_645_7:
				if (((Cfg.Passiveskill.CNumericSkill)(this)).PSkillLevel != 0)
				{
					goto __obf_state_645_9;
				}
				goto IL_0114;
			__obf_state_645_3:
				((RepeatedField<Cfg.Passiveskill.NumGroup>)(num_)).WriteTo(ref output, (FieldCodec<Cfg.Passiveskill.NumGroup>)(_repeated_num_codec));
				if (((Cfg.Passiveskill.CNumericSkill)(this)).PSkillID != 0)
				{
					goto __obf_state_645_12;
				}
				goto IL_01bf;
			__obf_state_645_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((537900291), (537900387)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Passiveskill.CNumericSkill)(this)).PSkillLevel));
				goto IL_0114;
			__obf_state_645_13:
				if (((Cfg.Passiveskill.CNumericSkill)(this)).UnlockValue != 0)
				{
					goto __obf_state_645_6;
				}
				goto IL_0168;
			__obf_state_645_15:
				if (_unknownFields != null)
				{
					goto __obf_state_645_17;
				}
				return;
			__obf_state_645_2:
				if (((Cfg.Passiveskill.CNumericSkill)(this)).NumOtherCoreboxCharacters)
				{
					goto __obf_state_645_8;
				}
				goto IL_0083;
			__obf_state_645_default:
				if (((Cfg.Passiveskill.CNumericSkill)(this)).Id != 0)
				{
					goto __obf_state_645_5;
				}
				goto IL_0284;
			__obf_state_645_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Passiveskill.CNumericSkill)(this)).PSkillID));
				goto IL_01bf;
			__obf_state_645_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Passiveskill.CNumericSkill)(this)).StyleID));
				goto IL_028f;
			__obf_state_645_17:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_645_5:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Passiveskill.CNumericSkill)(this)).Id));
					goto IL_0284;
				}
			IL_033f:
				goto __obf_state_645_2;
			IL_0284:
				goto __obf_state_645_0;
			IL_0083:
				goto __obf_state_645_15;
			IL_0207:
				goto __obf_state_645_1;
			IL_01bf:
				goto __obf_state_645_7;
			IL_028f:
				goto __obf_state_645_13;
			IL_0114:
				goto __obf_state_645_14;
			IL_0168:
				goto __obf_state_645_3;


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
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 10:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Passiveskill.CNumericSkill)(this)).PSkillLevel))));
					goto IL_028b;
				case 8:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Passiveskill.CNumericSkill)(this)).PSkillID))));
					goto IL_015f;
				case 1:
					if (((Cfg.Passiveskill.CNumericSkill)(this)).UnlockValue != 0)
					{
						num = 11;
						continue;
					}
					goto IL_01c9;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Passiveskill.CNumericSkill)(this)).Id))));
					goto IL_0175;
				case 5:
					num2 += 3;
					goto IL_01e4;
				default:
					num2 = 0;
					if (((Cfg.Passiveskill.CNumericSkill)(this)).Id != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0175;
				case 6:
					if (((Cfg.Passiveskill.CNumericSkill)(this)).PSkillLevel != 0)
					{
						num = 10;
						continue;
					}
					goto IL_028b;
				case 4:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 16:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((Cfg.Passiveskill.CNumericSkill)(this)).NumericStarInterval))))));
					goto IL_01be;
				case 0:
					num2 += ((RepeatedField<Cfg.Passiveskill.NumGroup>)(num_)).CalculateSize((FieldCodec<Cfg.Passiveskill.NumGroup>)(_repeated_num_codec));
					if (((Cfg.Passiveskill.CNumericSkill)(this)).PSkillID != 0)
					{
						num = 8;
						continue;
					}
					goto IL_015f;
				case 12:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Passiveskill.CNumericSkill)(this)).StyleID));
					goto IL_0365;
				case 17:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Passiveskill.CNumericSkill)(this)).VTypeID))));
					goto IL_02e2;
				case 14:
					if (((Cfg.Passiveskill.CNumericSkill)(this)).NumOtherCoreboxCharacters)
					{
						num = 5;
						continue;
					}
					goto IL_01e4;
				case 15:
					if (((Cfg.Passiveskill.CNumericSkill)(this)).NumericStarInterval != 0)
					{
						num = 16;
						continue;
					}
					goto IL_01be;
				case 7:
					if (((Cfg.Passiveskill.CNumericSkill)(this)).VTypeID != 0)
					{
						num = 17;
						continue;
					}
					goto IL_02e2;
				case 13:
					if (((Cfg.Passiveskill.CNumericSkill)(this)).StyleID != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0365;
				case 11:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Passiveskill.CNumericSkill)(this)).UnlockValue));
						goto IL_01c9;
					}
					IL_0175:
					num = 7;
					continue;
					IL_01c9:
					num = 0;
					continue;
					IL_02e2:
					num = 13;
					continue;
					IL_0365:
					num = 1;
					continue;
					IL_01be:
					num = 14;
					continue;
					IL_015f:
					num = 6;
					continue;
					IL_028b:
					num = 15;
					continue;
					IL_01e4:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CNumericSkill other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_646_default;
			__obf_state_646_9:
				((Cfg.Passiveskill.CNumericSkill)(this)).StyleID = (((Cfg.Passiveskill.CNumericSkill)(other)).StyleID);
				goto IL_0262;
			__obf_state_646_15:
				((Cfg.Passiveskill.CNumericSkill)(this)).UnlockValue = (((Cfg.Passiveskill.CNumericSkill)(other)).UnlockValue);
				goto IL_00f8;
			__obf_state_646_1:
				((RepeatedField<Cfg.Passiveskill.NumGroup>)(num_)).Add((IEnumerable<Cfg.Passiveskill.NumGroup>)(other.num_));
				if (((Cfg.Passiveskill.CNumericSkill)(other)).PSkillID != 0)
				{
					goto __obf_state_646_12;
				}
				goto IL_01af;
			__obf_state_646_11:
				if (((Cfg.Passiveskill.CNumericSkill)(other)).UnlockValue != 0)
				{
					goto __obf_state_646_15;
				}
				goto IL_00f8;
			__obf_state_646_16:
				((Cfg.Passiveskill.CNumericSkill)(this)).NumericStarInterval = (((Cfg.Passiveskill.CNumericSkill)(other)).NumericStarInterval);
				goto IL_0280;
			__obf_state_646_3:
				if (((Cfg.Passiveskill.CNumericSkill)(other)).NumOtherCoreboxCharacters)
				{
					goto __obf_state_646_14;
				}
				goto IL_0173;
			__obf_state_646_8:
				((Cfg.Passiveskill.CNumericSkill)(this)).PSkillLevel = (((Cfg.Passiveskill.CNumericSkill)(other)).PSkillLevel);
				goto IL_0075;
			__obf_state_646_13:
				if (((Cfg.Passiveskill.CNumericSkill)(other)).VTypeID != 0)
				{
					goto __obf_state_646_2;
				}
				goto IL_009d;
			__obf_state_646_7:
				((Cfg.Passiveskill.CNumericSkill)(this)).Id = (((Cfg.Passiveskill.CNumericSkill)(other)).Id);
				goto IL_028b;
			__obf_state_646_default:
				if (((Cfg.Passiveskill.CNumericSkill)(other)).Id != 0)
				{
					goto __obf_state_646_7;
				}
				goto IL_028b;
			__obf_state_646_12:
				((Cfg.Passiveskill.CNumericSkill)(this)).PSkillID = (((Cfg.Passiveskill.CNumericSkill)(other)).PSkillID);
				goto IL_01af;
			__obf_state_646_14:
				((Cfg.Passiveskill.CNumericSkill)(this)).NumOtherCoreboxCharacters = ((((Cfg.Passiveskill.CNumericSkill)(other)).NumOtherCoreboxCharacters ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0173;
			__obf_state_646_2:
				((Cfg.Passiveskill.CNumericSkill)(this)).VTypeID = (((Cfg.Passiveskill.CNumericSkill)(other)).VTypeID);
				goto IL_009d;
			__obf_state_646_0:
				if (((Cfg.Passiveskill.CNumericSkill)(other)).PSkillLevel != 0)
				{
					goto __obf_state_646_8;
				}
				goto IL_0075;
			__obf_state_646_4:
				if (((Cfg.Passiveskill.CNumericSkill)(other)).NumericStarInterval != 0)
				{
					goto __obf_state_646_16;
				}
				goto IL_0280;
			__obf_state_646_6:
				if (((Cfg.Passiveskill.CNumericSkill)(other)).StyleID != 0)
				{
					goto __obf_state_646_9;
				}
				goto IL_0262;
			__obf_state_646_10:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0262:
				goto __obf_state_646_11;
			IL_01af:
				goto __obf_state_646_0;
			IL_028b:
				goto __obf_state_646_13;
			IL_009d:
				goto __obf_state_646_6;
			IL_0075:
				goto __obf_state_646_4;
			IL_00f8:
				goto __obf_state_646_1;
			IL_0173:
				goto __obf_state_646_10;
			IL_0280:
				goto __obf_state_646_3;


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
					case 10:
						num = ((num2 != (uint)(537900291 ^ 0x200FB563)) ? 13 : 21);
						continue;
					case 22:
						((Cfg.Passiveskill.CNumericSkill)(this)).NumericStarInterval = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 16:
						num = ((num2 == (uint)82) ? 19 : 5);
						continue;
					case 14:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 8:
						((Cfg.Passiveskill.CNumericSkill)(this)).NumOtherCoreboxCharacters = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 15:
						((Cfg.Passiveskill.CNumericSkill)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						if (num2 != (uint)ExprUtility.Add((-1630708005), (1630708093)))
						{
							goto IL_00b3;
						}
						num = 0;
						continue;
					case 19:
						((RepeatedField<Cfg.Passiveskill.NumGroup>)(num_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Passiveskill.NumGroup>)(_repeated_num_codec));
						break;
					case 13:
						num = ((num2 == (uint)152) ? 22 : 9);
						continue;
					default:
						num = ((num2 > (uint)32) ? 11 : 6);
						continue;
					case 21:
						((Cfg.Passiveskill.CNumericSkill)(this)).PSkillLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((Cfg.Passiveskill.CNumericSkill)(this)).VTypeID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						if (num2 == (uint)16)
						{
							num = 1;
							continue;
						}
						goto IL_00b3;
					case 18:
						num = ((num2 != (uint)8) ? 4 : 15);
						continue;
					case 17:
						((Cfg.Passiveskill.CNumericSkill)(this)).StyleID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 12;
						continue;
					case 7:
						num = ((num2 == (uint)(24)) ? 17 : 2);
						continue;
					case 9:
						if (num2 != (uint)160)
						{
							goto IL_00b3;
						}
						num = 8;
						continue;
					case 0:
						((Cfg.Passiveskill.CNumericSkill)(this)).PSkillID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						num = ((num2 <= (uint)16) ? 18 : 7);
						continue;
					case 2:
						if (num2 != (uint)32)
						{
							goto IL_00b3;
						}
						num = 20;
						continue;
					case 20:
						((Cfg.Passiveskill.CNumericSkill)(this)).UnlockValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						{
							num = ((num2 <= (uint)ExprUtility.Add((-1630708005), (1630708093))) ? 16 : 10);
							continue;
						}
						IL_00b3:
						num = 14;
						continue;
					}
					break;
				}
			}
		}
	}
}
