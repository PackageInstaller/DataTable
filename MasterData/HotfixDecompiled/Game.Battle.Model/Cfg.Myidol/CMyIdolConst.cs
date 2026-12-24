namespace Cfg.Myidol
{
	public sealed class CMyIdolConst : IMessage<CMyIdolConst>, IMessage, IEquatable<CMyIdolConst>, IDeepCloneable<CMyIdolConst>, IBufferMessage
	{
		private static readonly MessageParser<CMyIdolConst> _parser = new MessageParser<CMyIdolConst>(() => new CMyIdolConst());

		private UnknownFieldSet _unknownFields;

		public const int ExpPerLetterFieldNumber = 1;

		private int expPerLetter_;

		public const int ExpPerLevelFieldNumber = 2;

		private int expPerLevel_;

		public const int LetterExpPerPhysicalFieldNumber = 3;

		private int letterExpPerPhysical_;

		public const int StreamerGetCDSecFieldNumber = 4;

		private int streamerGetCDSec_;

		public const int FakeDeltaTimeLimitMinFieldNumber = 5;

		private int fakeDeltaTimeLimitMin_;

		public const int FakeJitterCFieldNumber = 6;

		private float fakeJitterC_;

		public const int FakeBaseRatioPerMinFieldNumber = 7;

		private int fakeBaseRatioPerMin_;

		public const int FakePowerFieldNumber = 8;

		private float fakePower_;

		public const int OptLetterNumFieldNumber = 11;

		private static readonly FieldCodec<int> _repeated_optLetterNum_codec = FieldCodec.ForInt32(((uint)90));

		private readonly RepeatedField<int> optLetterNum_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<CMyIdolConst> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgMyidolReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Myidol.CMyIdolConst.Descriptor;

		[DebuggerNonUserCode]
		public int ExpPerLetter
		{
			get
			{
				return expPerLetter_;
			}
			set
			{
				expPerLetter_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ExpPerLevel
		{
			get
			{
				return expPerLevel_;
			}
			set
			{
				expPerLevel_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LetterExpPerPhysical
		{
			get
			{
				return letterExpPerPhysical_;
			}
			set
			{
				letterExpPerPhysical_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int StreamerGetCDSec
		{
			get
			{
				return streamerGetCDSec_;
			}
			set
			{
				streamerGetCDSec_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int FakeDeltaTimeLimitMin
		{
			get
			{
				return fakeDeltaTimeLimitMin_;
			}
			set
			{
				fakeDeltaTimeLimitMin_ = value;
			}
		}

		[DebuggerNonUserCode]
		public float FakeJitterC
		{
			get
			{
				return fakeJitterC_;
			}
			set
			{
				fakeJitterC_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int FakeBaseRatioPerMin
		{
			get
			{
				return fakeBaseRatioPerMin_;
			}
			set
			{
				fakeBaseRatioPerMin_ = value;
			}
		}

		[DebuggerNonUserCode]
		public float FakePower
		{
			get
			{
				return fakePower_;
			}
			set
			{
				fakePower_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> OptLetterNum => optLetterNum_;

		[DebuggerNonUserCode]
		public CMyIdolConst()
		{
		}

		[DebuggerNonUserCode]
		public CMyIdolConst(CMyIdolConst other)
			: this()
		{
			expPerLetter_ = other.expPerLetter_;
			expPerLevel_ = other.expPerLevel_;
			letterExpPerPhysical_ = other.letterExpPerPhysical_;
			streamerGetCDSec_ = other.streamerGetCDSec_;
			fakeDeltaTimeLimitMin_ = other.fakeDeltaTimeLimitMin_;
			fakeJitterC_ = other.fakeJitterC_;
			fakeBaseRatioPerMin_ = other.fakeBaseRatioPerMin_;
			fakePower_ = other.fakePower_;
			optLetterNum_ = ((RepeatedField<int>)(other.optLetterNum_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CMyIdolConst Clone()
		{
			return new CMyIdolConst(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Myidol.CMyIdolConst)(this)).Equals((Cfg.Myidol.CMyIdolConst)(other as CMyIdolConst));
		}

		[DebuggerNonUserCode]
		public bool Equals(CMyIdolConst other)
		{
			int num = ((other != null) ? 15 : 13);
			while (true)
			{
				switch (num)
				{
				case 12:
					return (byte)(0) != 0;
				case 15:
					num = ((other == this) ? 18 : 4);
					break;
				case 14:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 10:
					num = ((((Cfg.Myidol.CMyIdolConst)(this)).LetterExpPerPhysical == ((Cfg.Myidol.CMyIdolConst)(other)).LetterExpPerPhysical) ? 0 : 16);
					break;
				case 11:
					num = ((((Cfg.Myidol.CMyIdolConst)(this)).ExpPerLevel != ((Cfg.Myidol.CMyIdolConst)(other)).ExpPerLevel) ? 14 : 10);
					break;
				case 20:
					num = ((!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(((Cfg.Myidol.CMyIdolConst)(this)).FakeJitterC, ((Cfg.Myidol.CMyIdolConst)(other)).FakeJitterC)) ? 3 : 19);
					break;
				case 19:
					num = ((((Cfg.Myidol.CMyIdolConst)(this)).FakeBaseRatioPerMin == ((Cfg.Myidol.CMyIdolConst)(other)).FakeBaseRatioPerMin) ? 9 : 8);
					break;
				case 6:
					num = ((!((RepeatedField<int>)(optLetterNum_)).Equals((RepeatedField<int>)(other.optLetterNum_))) ? 12 : 7);
					break;
				case 16:
					return (byte)(0) != 0;
				case 17:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((((Cfg.Myidol.CMyIdolConst)(this)).ExpPerLetter == ((Cfg.Myidol.CMyIdolConst)(other)).ExpPerLetter) ? 11 : 17);
					break;
				case 18:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					num = ((((Cfg.Myidol.CMyIdolConst)(this)).FakeDeltaTimeLimitMin != ((Cfg.Myidol.CMyIdolConst)(other)).FakeDeltaTimeLimitMin) ? 21 : 20);
					break;
				case 21:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					num = ((!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(((Cfg.Myidol.CMyIdolConst)(this)).FakePower, ((Cfg.Myidol.CMyIdolConst)(other)).FakePower)) ? 5 : 6);
					break;
				case 8:
					return (byte)(0) != 0;
				case 0:
					num = ((((Cfg.Myidol.CMyIdolConst)(this)).StreamerGetCDSec != ((Cfg.Myidol.CMyIdolConst)(other)).StreamerGetCDSec) ? 1 : 2);
					break;
				case 1:
					return (byte)(0) != 0;
				case 7:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 17;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 1;
					if (((Cfg.Myidol.CMyIdolConst)(this)).ExpPerLetter != 0)
					{
						num = 15;
						continue;
					}
					goto IL_0229;
				case 5:
					num2 = ExprUtility.Xor((num2), (optLetterNum_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 12:
					if (((Cfg.Myidol.CMyIdolConst)(this)).LetterExpPerPhysical != 0)
					{
						num = 3;
						continue;
					}
					goto IL_019a;
				case 4:
					num2 ^= ((Cfg.Myidol.CMyIdolConst)(this)).FakeBaseRatioPerMin.GetHashCode();
					goto IL_01fc;
				case 0:
					if (((Cfg.Myidol.CMyIdolConst)(this)).FakePower != 1913848805)
					{
						num = 13;
						continue;
					}
					goto IL_0148;
				case 13:
					num2 ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(((Cfg.Myidol.CMyIdolConst)(this)).FakePower);
					goto IL_0148;
				case 15:
					num2 ^= ((Cfg.Myidol.CMyIdolConst)(this)).ExpPerLetter.GetHashCode();
					goto IL_0229;
				case 11:
					if (((Cfg.Myidol.CMyIdolConst)(this)).ExpPerLevel != 0)
					{
						num = 14;
						continue;
					}
					goto IL_018f;
				case 1:
					if (((Cfg.Myidol.CMyIdolConst)(this)).FakeDeltaTimeLimitMin != 0)
					{
						num = 8;
						continue;
					}
					goto IL_01e6;
				case 8:
					num2 ^= ((Cfg.Myidol.CMyIdolConst)(this)).FakeDeltaTimeLimitMin.GetHashCode();
					goto IL_01e6;
				case 14:
					num2 ^= ((Cfg.Myidol.CMyIdolConst)(this)).ExpPerLevel.GetHashCode();
					goto IL_018f;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 6:
					if (((Cfg.Myidol.CMyIdolConst)(this)).FakeJitterC != 1913848805)
					{
						num = 9;
						continue;
					}
					goto IL_0122;
				case 9:
					num2 ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(((Cfg.Myidol.CMyIdolConst)(this)).FakeJitterC);
					goto IL_0122;
				case 3:
					num2 ^= ((Cfg.Myidol.CMyIdolConst)(this)).LetterExpPerPhysical.GetHashCode();
					goto IL_019a;
				case 10:
					if (((Cfg.Myidol.CMyIdolConst)(this)).StreamerGetCDSec != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0287;
				case 7:
					num2 ^= ((Cfg.Myidol.CMyIdolConst)(this)).StreamerGetCDSec.GetHashCode();
					goto IL_0287;
				case 16:
					{
						if (((Cfg.Myidol.CMyIdolConst)(this)).FakeBaseRatioPerMin != 0)
						{
							num = 4;
							continue;
						}
						goto IL_01fc;
					}
					IL_01fc:
					num = 0;
					continue;
					IL_0287:
					num = 1;
					continue;
					IL_0122:
					num = 16;
					continue;
					IL_019a:
					num = 10;
					continue;
					IL_01e6:
					num = 6;
					continue;
					IL_018f:
					num = 12;
					continue;
					IL_0229:
					num = 11;
					continue;
					IL_0148:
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
						goto __obf_state_688_default;
			__obf_state_688_default:
				if (((Cfg.Myidol.CMyIdolConst)(this)).ExpPerLetter != 0)
				{
					goto __obf_state_688_15;
				}
				goto IL_0306;
			__obf_state_688_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Myidol.CMyIdolConst)(this)).FakeDeltaTimeLimitMin));
				goto IL_00f4;
			__obf_state_688_10:
				((RepeatedField<int>)(optLetterNum_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_optLetterNum_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_688_3;
				}
				return;
			__obf_state_688_9:
				if (((Cfg.Myidol.CMyIdolConst)(this)).LetterExpPerPhysical != 0)
				{
					goto __obf_state_688_1;
				}
				goto IL_0073;
			__obf_state_688_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Myidol.CMyIdolConst)(this)).ExpPerLetter));
				goto IL_0306;
			__obf_state_688_12:
				if (((Cfg.Myidol.CMyIdolConst)(this)).StreamerGetCDSec != 0)
				{
					goto __obf_state_688_7;
				}
				goto IL_02b4;
			__obf_state_688_6:
				if (((Cfg.Myidol.CMyIdolConst)(this)).ExpPerLevel != 0)
				{
					goto __obf_state_688_13;
				}
				goto IL_031c;
			__obf_state_688_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Myidol.CMyIdolConst)(this)).FakeBaseRatioPerMin));
				goto IL_0226;
			__obf_state_688_11:
				if (((Cfg.Myidol.CMyIdolConst)(this)).FakeBaseRatioPerMin != 0)
				{
					goto __obf_state_688_0;
				}
				goto IL_0226;
			__obf_state_688_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Myidol.CMyIdolConst)(this)).ExpPerLevel));
				goto IL_031c;
			__obf_state_688_17:
				if (((Cfg.Myidol.CMyIdolConst)(this)).FakeDeltaTimeLimitMin != 0)
				{
					goto __obf_state_688_5;
				}
				goto IL_00f4;
			__obf_state_688_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(53))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteFloat((((Cfg.Myidol.CMyIdolConst)(this)).FakeJitterC));
				goto IL_0056;
			__obf_state_688_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(69))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteFloat((((Cfg.Myidol.CMyIdolConst)(this)).FakePower));
				goto IL_02a9;
			__obf_state_688_14:
				if (((Cfg.Myidol.CMyIdolConst)(this)).FakePower != 1913848805)
				{
					goto __obf_state_688_16;
				}
				goto IL_02a9;
			__obf_state_688_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Myidol.CMyIdolConst)(this)).StreamerGetCDSec));
				goto IL_02b4;
			__obf_state_688_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Myidol.CMyIdolConst)(this)).LetterExpPerPhysical));
				goto IL_0073;
			__obf_state_688_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_688_8:
				{
					if (((Cfg.Myidol.CMyIdolConst)(this)).FakeJitterC != 1913848805)
					{
						goto __obf_state_688_2;
					}
					goto IL_0056;
				}
			IL_0073:
				goto __obf_state_688_12;
			IL_02a9:
				goto __obf_state_688_10;
			IL_0056:
				goto __obf_state_688_11;
			IL_0306:
				goto __obf_state_688_6;
			IL_0226:
				goto __obf_state_688_14;
			IL_031c:
				goto __obf_state_688_9;
			IL_00f4:
				goto __obf_state_688_8;
			IL_02b4:
				goto __obf_state_688_17;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 17:
					if (((Cfg.Myidol.CMyIdolConst)(this)).LetterExpPerPhysical != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0286;
				case 13:
					num2 += 5;
					goto IL_0291;
				case 15:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Myidol.CMyIdolConst)(this)).FakeBaseRatioPerMin))));
					goto IL_022d;
				case 16:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Myidol.CMyIdolConst)(this)).ExpPerLetter))));
					goto IL_02b1;
				case 11:
					if (((Cfg.Myidol.CMyIdolConst)(this)).StreamerGetCDSec != 0)
					{
						num = 14;
						continue;
					}
					goto IL_0222;
				case 2:
					if (((Cfg.Myidol.CMyIdolConst)(this)).FakeJitterC != 1913848805)
					{
						num = 13;
						continue;
					}
					goto IL_0291;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Myidol.CMyIdolConst)(this)).ExpPerLevel));
					goto IL_00de;
				case 9:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					if (((Cfg.Myidol.CMyIdolConst)(this)).FakeDeltaTimeLimitMin != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00e9;
				default:
					num2 = 0;
					if (((Cfg.Myidol.CMyIdolConst)(this)).ExpPerLetter != 0)
					{
						num = 16;
						continue;
					}
					goto IL_02b1;
				case 0:
					if (((Cfg.Myidol.CMyIdolConst)(this)).FakePower != 1913848805)
					{
						num = 8;
						continue;
					}
					goto IL_01be;
				case 6:
					num2 += ((RepeatedField<int>)(optLetterNum_)).CalculateSize((FieldCodec<int>)(_repeated_optLetterNum_codec));
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 14:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Myidol.CMyIdolConst)(this)).StreamerGetCDSec));
					goto IL_0222;
				case 12:
					if (((Cfg.Myidol.CMyIdolConst)(this)).ExpPerLevel != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00de;
				case 10:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Myidol.CMyIdolConst)(this)).LetterExpPerPhysical));
					goto IL_0286;
				case 5:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Myidol.CMyIdolConst)(this)).FakeDeltaTimeLimitMin))));
					goto IL_00e9;
				case 8:
					num2 = ExprUtility.Add((num2), (5));
					goto IL_01be;
				case 1:
					{
						if (((Cfg.Myidol.CMyIdolConst)(this)).FakeBaseRatioPerMin != 0)
						{
							num = 15;
							continue;
						}
						goto IL_022d;
					}
					IL_02b1:
					num = 12;
					continue;
					IL_022d:
					num = 0;
					continue;
					IL_01be:
					num = 6;
					continue;
					IL_0291:
					num = 1;
					continue;
					IL_00e9:
					num = 2;
					continue;
					IL_00de:
					num = 17;
					continue;
					IL_0286:
					num = 11;
					continue;
					IL_0222:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CMyIdolConst other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_689_default;
			__obf_state_689_13:
				if (((Cfg.Myidol.CMyIdolConst)(other)).StreamerGetCDSec != 0)
				{
					goto __obf_state_689_15;
				}
				goto IL_026e;
			__obf_state_689_0:
				((Cfg.Myidol.CMyIdolConst)(this)).FakeBaseRatioPerMin = (((Cfg.Myidol.CMyIdolConst)(other)).FakeBaseRatioPerMin);
				goto IL_0104;
			__obf_state_689_3:
				((Cfg.Myidol.CMyIdolConst)(this)).FakePower = (((Cfg.Myidol.CMyIdolConst)(other)).FakePower);
				goto IL_024e;
			__obf_state_689_2:
				if (((Cfg.Myidol.CMyIdolConst)(other)).LetterExpPerPhysical != 0)
				{
					goto __obf_state_689_1;
				}
				goto IL_0243;
			__obf_state_689_7:
				if (((Cfg.Myidol.CMyIdolConst)(other)).FakeJitterC != 1913848805)
				{
					goto __obf_state_689_16;
				}
				goto IL_013e;
			__obf_state_689_10:
				if (((Cfg.Myidol.CMyIdolConst)(other)).FakeBaseRatioPerMin != 0)
				{
					goto __obf_state_689_0;
				}
				goto IL_0104;
			__obf_state_689_4:
				if (((Cfg.Myidol.CMyIdolConst)(other)).FakeDeltaTimeLimitMin != 0)
				{
					goto __obf_state_689_12;
				}
				goto IL_01b4;
			__obf_state_689_1:
				((Cfg.Myidol.CMyIdolConst)(this)).LetterExpPerPhysical = (((Cfg.Myidol.CMyIdolConst)(other)).LetterExpPerPhysical);
				goto IL_0243;
			__obf_state_689_11:
				if (((Cfg.Myidol.CMyIdolConst)(other)).FakePower != 1913848805)
				{
					goto __obf_state_689_3;
				}
				goto IL_024e;
			__obf_state_689_16:
				((Cfg.Myidol.CMyIdolConst)(this)).FakeJitterC = (((Cfg.Myidol.CMyIdolConst)(other)).FakeJitterC);
				goto IL_013e;
			__obf_state_689_6:
				((Cfg.Myidol.CMyIdolConst)(this)).ExpPerLevel = (((Cfg.Myidol.CMyIdolConst)(other)).ExpPerLevel);
				goto IL_005a;
			__obf_state_689_12:
				((Cfg.Myidol.CMyIdolConst)(this)).FakeDeltaTimeLimitMin = (((Cfg.Myidol.CMyIdolConst)(other)).FakeDeltaTimeLimitMin);
				goto IL_01b4;
			__obf_state_689_14:
				if (((Cfg.Myidol.CMyIdolConst)(other)).ExpPerLevel != 0)
				{
					goto __obf_state_689_6;
				}
				goto IL_005a;
			__obf_state_689_9:
				((Cfg.Myidol.CMyIdolConst)(this)).ExpPerLetter = (((Cfg.Myidol.CMyIdolConst)(other)).ExpPerLetter);
				goto IL_01bf;
			__obf_state_689_15:
				((Cfg.Myidol.CMyIdolConst)(this)).StreamerGetCDSec = (((Cfg.Myidol.CMyIdolConst)(other)).StreamerGetCDSec);
				goto IL_026e;
			__obf_state_689_default:
				if (((Cfg.Myidol.CMyIdolConst)(other)).ExpPerLetter != 0)
				{
					goto __obf_state_689_9;
				}
				goto IL_01bf;
			__obf_state_689_5:
				{
					((RepeatedField<int>)(optLetterNum_)).Add((IEnumerable<int>)(other.optLetterNum_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0243:
				goto __obf_state_689_13;
			IL_01bf:
				goto __obf_state_689_14;
			IL_005a:
				goto __obf_state_689_2;
			IL_024e:
				goto __obf_state_689_5;
			IL_01b4:
				goto __obf_state_689_7;
			IL_0104:
				goto __obf_state_689_11;
			IL_013e:
				goto __obf_state_689_10;
			IL_026e:
				goto __obf_state_689_4;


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
				int num = 19;
				while (true)
				{
					switch (num)
					{
					case 2:
						((Cfg.Myidol.CMyIdolConst)(this)).ExpPerLetter = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 18:
						if (num2 != (uint)16)
						{
							goto IL_01b4;
						}
						num = 3;
						continue;
					default:
						num = ((num2 > (uint)(40)) ? 13 : 12);
						continue;
					case 3:
						((Cfg.Myidol.CMyIdolConst)(this)).ExpPerLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((Cfg.Myidol.CMyIdolConst)(this)).FakePower = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadFloat());
						break;
					case 11:
						num = ((num2 != (uint)8) ? 18 : 2);
						continue;
					case 16:
						if (num2 == (uint)90)
						{
							goto IL_00ce;
						}
						goto IL_01b4;
					case 19:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 23;
						continue;
					case 10:
						((Cfg.Myidol.CMyIdolConst)(this)).LetterExpPerPhysical = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 21:
						((Cfg.Myidol.CMyIdolConst)(this)).FakeJitterC = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadFloat());
						break;
					case 6:
						if (num2 != (uint)ExprUtility.Add((-1630708005), (1630708093)))
						{
							num = 16;
							continue;
						}
						goto IL_00ce;
					case 8:
						((Cfg.Myidol.CMyIdolConst)(this)).FakeDeltaTimeLimitMin = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						num = ((num2 > (uint)56) ? 17 : 14);
						continue;
					case 4:
						((RepeatedField<int>)(optLetterNum_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_optLetterNum_codec));
						break;
					case 0:
						num = ((num2 == (uint)32) ? 20 : 15);
						continue;
					case 12:
						num = ((num2 <= (uint)16) ? 11 : 7);
						continue;
					case 14:
						num = ((num2 == (uint)(53)) ? 21 : 22);
						continue;
					case 5:
						((Cfg.Myidol.CMyIdolConst)(this)).FakeBaseRatioPerMin = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 15:
						if (num2 != (uint)(40))
						{
							goto IL_01b4;
						}
						num = 8;
						continue;
					case 7:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 0 : 10);
						continue;
					case 17:
						num = ((num2 == (uint)(69)) ? 1 : 6);
						continue;
					case 22:
						if (num2 == (uint)56)
						{
							num = 5;
							continue;
						}
						goto IL_01b4;
					case 20:
						{
							((Cfg.Myidol.CMyIdolConst)(this)).StreamerGetCDSec = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_01b4:
						num = 9;
						continue;
						IL_00ce:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
