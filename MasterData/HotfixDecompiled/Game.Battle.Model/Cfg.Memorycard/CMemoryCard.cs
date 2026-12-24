namespace Cfg.Memorycard
{
	public sealed class CMemoryCard : IMessage<CMemoryCard>, IMessage, IEquatable<CMemoryCard>, IDeepCloneable<CMemoryCard>, IBufferMessage
	{
		private static readonly MessageParser<CMemoryCard> _parser = new MessageParser<CMemoryCard>(() => new CMemoryCard());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private int iD_;

		public const int EvaluationFieldNumber = 2;

		private global::Cfg.Cultivation.EMemoryCardGradeType evaluation_;

		public const int SmallCountFieldNumber = 3;

		private int smallCount_;

		public const int SmallCountProbabiltyFieldNumber = 4;

		private int smallCountProbabilty_;

		public const int BigCountFieldNumber = 5;

		private int bigCount_;

		public const int BigCountProbabiltyFieldNumber = 6;

		private int bigCountProbabilty_;

		public const int MaxDurabilityFieldNumber = 7;

		private int maxDurability_;

		public const int ConsumePerPlayFieldNumber = 8;

		private int consumePerPlay_;

		public const int RepairCostPerUnitFieldNumber = 9;

		private int repairCostPerUnit_;

		public const int GrouptIDFieldNumber = 10;

		private int grouptID_;

		public const int RecycleRewardFieldNumber = 11;

		private int recycleReward_;

		[DebuggerNonUserCode]
		public static MessageParser<CMemoryCard> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgMemorycardReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1691519837), (0))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Memorycard.CMemoryCard.Descriptor;

		[DebuggerNonUserCode]
		public int ID
		{
			get
			{
				return iD_;
			}
			set
			{
				iD_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Cultivation.EMemoryCardGradeType Evaluation
		{
			get
			{
				return evaluation_;
			}
			set
			{
				evaluation_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SmallCount
		{
			get
			{
				return smallCount_;
			}
			set
			{
				smallCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SmallCountProbabilty
		{
			get
			{
				return smallCountProbabilty_;
			}
			set
			{
				smallCountProbabilty_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int BigCount
		{
			get
			{
				return bigCount_;
			}
			set
			{
				bigCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int BigCountProbabilty
		{
			get
			{
				return bigCountProbabilty_;
			}
			set
			{
				bigCountProbabilty_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MaxDurability
		{
			get
			{
				return maxDurability_;
			}
			set
			{
				maxDurability_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ConsumePerPlay
		{
			get
			{
				return consumePerPlay_;
			}
			set
			{
				consumePerPlay_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RepairCostPerUnit
		{
			get
			{
				return repairCostPerUnit_;
			}
			set
			{
				repairCostPerUnit_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int GrouptID
		{
			get
			{
				return grouptID_;
			}
			set
			{
				grouptID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RecycleReward
		{
			get
			{
				return recycleReward_;
			}
			set
			{
				recycleReward_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CMemoryCard()
		{
		}

		[DebuggerNonUserCode]
		public CMemoryCard(CMemoryCard other)
			: this()
		{
			iD_ = other.iD_;
			evaluation_ = other.evaluation_;
			smallCount_ = other.smallCount_;
			smallCountProbabilty_ = other.smallCountProbabilty_;
			bigCount_ = other.bigCount_;
			bigCountProbabilty_ = other.bigCountProbabilty_;
			maxDurability_ = other.maxDurability_;
			consumePerPlay_ = other.consumePerPlay_;
			repairCostPerUnit_ = other.repairCostPerUnit_;
			grouptID_ = other.grouptID_;
			recycleReward_ = other.recycleReward_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CMemoryCard Clone()
		{
			return new CMemoryCard(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Memorycard.CMemoryCard)(this)).Equals((Cfg.Memorycard.CMemoryCard)(other as CMemoryCard));
		}

		[DebuggerNonUserCode]
		public bool Equals(CMemoryCard other)
		{
			int num = ((other != null) ? 10 : 4);
			while (true)
			{
				switch (num)
				{
				case 11:
					return (byte)(0) != 0;
				case 18:
					num = ((((Cfg.Memorycard.CMemoryCard)(this)).BigCount == ((Cfg.Memorycard.CMemoryCard)(other)).BigCount) ? 17 : 20);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					num = ((other != this) ? 19 : 14);
					break;
				case 12:
					num = ((((Cfg.Memorycard.CMemoryCard)(this)).MaxDurability == ((Cfg.Memorycard.CMemoryCard)(other)).MaxDurability) ? 0 : 11);
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 20:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(0) != 0;
				case 13:
					num = ((((Cfg.Memorycard.CMemoryCard)(this)).Evaluation == ((Cfg.Memorycard.CMemoryCard)(other)).Evaluation) ? 25 : 15);
					break;
				case 0:
					num = ((((Cfg.Memorycard.CMemoryCard)(this)).ConsumePerPlay != ((Cfg.Memorycard.CMemoryCard)(other)).ConsumePerPlay) ? 6 : 21);
					break;
				case 21:
					num = ((((Cfg.Memorycard.CMemoryCard)(this)).RepairCostPerUnit == ((Cfg.Memorycard.CMemoryCard)(other)).RepairCostPerUnit) ? 3 : 5);
					break;
				case 23:
					return (byte)(0) != 0;
				case 19:
					num = ((((Cfg.Memorycard.CMemoryCard)(this)).ID != ((Cfg.Memorycard.CMemoryCard)(other)).ID) ? 2 : 13);
					break;
				case 3:
					num = ((((Cfg.Memorycard.CMemoryCard)(this)).GrouptID == ((Cfg.Memorycard.CMemoryCard)(other)).GrouptID) ? 9 : 23);
					break;
				case 16:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)(0) != 0;
				case 17:
					num = ((((Cfg.Memorycard.CMemoryCard)(this)).BigCountProbabilty != ((Cfg.Memorycard.CMemoryCard)(other)).BigCountProbabilty) ? 7 : 12);
					break;
				case 9:
					num = ((((Cfg.Memorycard.CMemoryCard)(this)).RecycleReward != ((Cfg.Memorycard.CMemoryCard)(other)).RecycleReward) ? 1 : 22);
					break;
				case 14:
					return (byte)(1) != 0;
				case 24:
					num = ((((Cfg.Memorycard.CMemoryCard)(this)).SmallCountProbabilty != ((Cfg.Memorycard.CMemoryCard)(other)).SmallCountProbabilty) ? 8 : 18);
					break;
				case 15:
					return (byte)(0) != 0;
				case 25:
					num = ((((Cfg.Memorycard.CMemoryCard)(this)).SmallCount == ((Cfg.Memorycard.CMemoryCard)(other)).SmallCount) ? 24 : 16);
					break;
				case 22:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 9;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 23:
					num2 ^= ((Cfg.Memorycard.CMemoryCard)(this)).GrouptID.GetHashCode();
					goto IL_0368;
				case 5:
					if (((Cfg.Memorycard.CMemoryCard)(this)).SmallCount != 0)
					{
						num = 19;
						continue;
					}
					goto IL_00b8;
				case 1:
					if (((Cfg.Memorycard.CMemoryCard)(this)).SmallCountProbabilty != 0)
					{
						num = 10;
						continue;
					}
					goto IL_03a3;
				case 2:
					num2 ^= ((Cfg.Memorycard.CMemoryCard)(this)).BigCount.GetHashCode();
					goto IL_030a;
				case 16:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 15:
					if (((Cfg.Memorycard.CMemoryCard)(this)).GrouptID != 0)
					{
						num = 23;
						continue;
					}
					goto IL_0368;
				case 4:
					if (((Cfg.Memorycard.CMemoryCard)(this)).RecycleReward != 0)
					{
						num = 8;
						continue;
					}
					goto IL_02a9;
				case 18:
					num2 = ExprUtility.Xor((num2), (((Cfg.Memorycard.CMemoryCard)(this)).ID.GetHashCode()));
					goto IL_03b9;
				case 8:
					num2 = ExprUtility.Xor((num2), (((Cfg.Memorycard.CMemoryCard)(this)).RecycleReward.GetHashCode()));
					goto IL_02a9;
				case 6:
					if (((Cfg.Memorycard.CMemoryCard)(this)).Evaluation != global::Cfg.Cultivation.EMemoryCardGradeType.Level0)
					{
						num = 13;
						continue;
					}
					goto IL_017b;
				default:
					num2 = 1;
					if (((Cfg.Memorycard.CMemoryCard)(this)).ID != 0)
					{
						num = 18;
						continue;
					}
					goto IL_03b9;
				case 12:
					if (_unknownFields != null)
					{
						num = 16;
						continue;
					}
					break;
				case 21:
					if (((Cfg.Memorycard.CMemoryCard)(this)).ConsumePerPlay != 0)
					{
						num = 3;
						continue;
					}
					goto IL_01f5;
				case 22:
					if (((Cfg.Memorycard.CMemoryCard)(this)).MaxDurability != 0)
					{
						num = 20;
						continue;
					}
					goto IL_0170;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Memorycard.CMemoryCard)(this)).RepairCostPerUnit.GetHashCode()));
					goto IL_0245;
				case 17:
					if (((Cfg.Memorycard.CMemoryCard)(this)).RepairCostPerUnit != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0245;
				case 10:
					num2 ^= ((Cfg.Memorycard.CMemoryCard)(this)).SmallCountProbabilty.GetHashCode();
					goto IL_03a3;
				case 14:
					if (((Cfg.Memorycard.CMemoryCard)(this)).BigCountProbabilty != 0)
					{
						num = 11;
						continue;
					}
					goto IL_00ad;
				case 19:
					num2 ^= ((Cfg.Memorycard.CMemoryCard)(this)).SmallCount.GetHashCode();
					goto IL_00b8;
				case 20:
					num2 ^= ((Cfg.Memorycard.CMemoryCard)(this)).MaxDurability.GetHashCode();
					goto IL_0170;
				case 11:
					num2 = ExprUtility.Xor((num2), (((Cfg.Memorycard.CMemoryCard)(this)).BigCountProbabilty.GetHashCode()));
					goto IL_00ad;
				case 3:
					num2 = ExprUtility.Xor((num2), (((Cfg.Memorycard.CMemoryCard)(this)).ConsumePerPlay.GetHashCode()));
					goto IL_01f5;
				case 7:
					if (((Cfg.Memorycard.CMemoryCard)(this)).BigCount != 0)
					{
						num = 2;
						continue;
					}
					goto IL_030a;
				case 13:
					{
						num2 ^= ((Cfg.Memorycard.CMemoryCard)(this)).Evaluation.GetHashCode();
						goto IL_017b;
					}
					IL_00b8:
					num = 1;
					continue;
					IL_00ad:
					num = 22;
					continue;
					IL_0245:
					num = 15;
					continue;
					IL_030a:
					num = 14;
					continue;
					IL_0170:
					num = 21;
					continue;
					IL_01f5:
					num = 17;
					continue;
					IL_03a3:
					num = 7;
					continue;
					IL_017b:
					num = 5;
					continue;
					IL_03b9:
					num = 6;
					continue;
					IL_0368:
					num = 4;
					continue;
					IL_02a9:
					num = 12;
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
						goto __obf_state_704_default;
			__obf_state_704_11:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_704_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Memorycard.CMemoryCard)(this)).SmallCountProbabilty));
				goto IL_01b7;
			__obf_state_704_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Memorycard.CMemoryCard)(this)).SmallCount));
				goto IL_0156;
			__obf_state_704_5:
				if (((Cfg.Memorycard.CMemoryCard)(this)).BigCount != 0)
				{
					goto __obf_state_704_19;
				}
				goto IL_0140;
			__obf_state_704_default:
				if (((Cfg.Memorycard.CMemoryCard)(this)).ID != 0)
				{
					goto __obf_state_704_15;
				}
				goto IL_014b;
			__obf_state_704_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Memorycard.CMemoryCard)(this)).ConsumePerPlay));
				goto IL_0079;
			__obf_state_704_7:
				if (((Cfg.Memorycard.CMemoryCard)(this)).RepairCostPerUnit != 0)
				{
					goto __obf_state_704_9;
				}
				goto IL_0460;
			__obf_state_704_2:
				if (((Cfg.Memorycard.CMemoryCard)(this)).ConsumePerPlay != 0)
				{
					goto __obf_state_704_3;
				}
				goto IL_0079;
			__obf_state_704_10:
				if (((Cfg.Memorycard.CMemoryCard)(this)).GrouptID != 0)
				{
					goto __obf_state_704_22;
				}
				goto IL_0161;
			__obf_state_704_13:
				if (_unknownFields != null)
				{
					goto __obf_state_704_11;
				}
				return;
			__obf_state_704_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Memorycard.CMemoryCard)(this)).MaxDurability));
				goto IL_0278;
			__obf_state_704_17:
				if (((Cfg.Memorycard.CMemoryCard)(this)).RecycleReward != 0)
				{
					goto __obf_state_704_12;
				}
				goto IL_016c;
			__obf_state_704_18:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Memorycard.CMemoryCard)(this)).BigCountProbabilty));
				goto IL_00fb;
			__obf_state_704_19:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Memorycard.CMemoryCard)(this)).BigCount));
				goto IL_0140;
			__obf_state_704_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Memorycard.CMemoryCard)(this)).ID));
				goto IL_014b;
			__obf_state_704_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Memorycard.CMemoryCard)(this)).RepairCostPerUnit));
				goto IL_0460;
			__obf_state_704_23:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Memorycard.CMemoryCard)(this)).Evaluation));
				goto IL_0071;
			__obf_state_704_14:
				if (((Cfg.Memorycard.CMemoryCard)(this)).BigCountProbabilty != 0)
				{
					goto __obf_state_704_18;
				}
				goto IL_00fb;
			__obf_state_704_6:
				if (((Cfg.Memorycard.CMemoryCard)(this)).SmallCountProbabilty != 0)
				{
					goto __obf_state_704_16;
				}
				goto IL_01b7;
			__obf_state_704_21:
				if (((Cfg.Memorycard.CMemoryCard)(this)).SmallCount != 0)
				{
					goto __obf_state_704_4;
				}
				goto IL_0156;
			__obf_state_704_1:
				if (((Cfg.Memorycard.CMemoryCard)(this)).MaxDurability != 0)
				{
					goto __obf_state_704_8;
				}
				goto IL_0278;
			__obf_state_704_0:
				if (((Cfg.Memorycard.CMemoryCard)(this)).Evaluation != global::Cfg.Cultivation.EMemoryCardGradeType.Level0)
				{
					goto __obf_state_704_23;
				}
				goto IL_0071;
			__obf_state_704_22:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Memorycard.CMemoryCard)(this)).GrouptID));
				goto IL_0161;
			__obf_state_704_12:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Memorycard.CMemoryCard)(this)).RecycleReward));
					goto IL_016c;
				}
			IL_0079:
				goto __obf_state_704_7;
			IL_01b7:
				goto __obf_state_704_5;
			IL_014b:
				goto __obf_state_704_0;
			IL_0071:
				goto __obf_state_704_21;
			IL_00fb:
				goto __obf_state_704_1;
			IL_016c:
				goto __obf_state_704_13;
			IL_0278:
				goto __obf_state_704_2;
			IL_0140:
				goto __obf_state_704_14;
			IL_0161:
				goto __obf_state_704_17;
			IL_0156:
				goto __obf_state_704_6;
			IL_0460:
				goto __obf_state_704_10;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 16;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 20:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Memorycard.CMemoryCard)(this)).BigCountProbabilty))));
					goto IL_00d2;
				case 13:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Memorycard.CMemoryCard)(this)).BigCount))));
					goto IL_0322;
				case 19:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Memorycard.CMemoryCard)(this)).SmallCount))));
					goto IL_0290;
				case 8:
					if (((Cfg.Memorycard.CMemoryCard)(this)).ConsumePerPlay != 0)
					{
						num = 18;
						continue;
					}
					goto IL_0191;
				case 2:
					if (((Cfg.Memorycard.CMemoryCard)(this)).RecycleReward != 0)
					{
						num = 0;
						continue;
					}
					goto IL_03bb;
				case 12:
					if (((Cfg.Memorycard.CMemoryCard)(this)).Evaluation != global::Cfg.Cultivation.EMemoryCardGradeType.Level0)
					{
						num = 7;
						continue;
					}
					goto IL_04a0;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Memorycard.CMemoryCard)(this)).ID));
					goto IL_02bb;
				case 10:
					if (((Cfg.Memorycard.CMemoryCard)(this)).SmallCountProbabilty != 0)
					{
						num = 23;
						continue;
					}
					goto IL_01a7;
				case 22:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Memorycard.CMemoryCard)(this)).RepairCostPerUnit))))));
					goto IL_01f5;
				case 23:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Memorycard.CMemoryCard)(this)).SmallCountProbabilty))))));
					goto IL_01a7;
				default:
					num2 = 0;
					if (((Cfg.Memorycard.CMemoryCard)(this)).ID != 0)
					{
						num = 6;
						continue;
					}
					goto IL_02bb;
				case 11:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 9:
					if (((Cfg.Memorycard.CMemoryCard)(this)).BigCountProbabilty != 0)
					{
						num = 20;
						continue;
					}
					goto IL_00d2;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Memorycard.CMemoryCard)(this)).RecycleReward))))));
					goto IL_03bb;
				case 1:
					if (((Cfg.Memorycard.CMemoryCard)(this)).RepairCostPerUnit != 0)
					{
						num = 22;
						continue;
					}
					goto IL_01f5;
				case 3:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Memorycard.CMemoryCard)(this)).MaxDurability))));
					goto IL_0475;
				case 15:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Memorycard.CMemoryCard)(this)).GrouptID));
					goto IL_0200;
				case 5:
					if (((Cfg.Memorycard.CMemoryCard)(this)).MaxDurability != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0475;
				case 18:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Memorycard.CMemoryCard)(this)).ConsumePerPlay));
					goto IL_0191;
				case 21:
					if (((Cfg.Memorycard.CMemoryCard)(this)).SmallCount != 0)
					{
						num = 19;
						continue;
					}
					goto IL_0290;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Memorycard.CMemoryCard)(this)).Evaluation));
					goto IL_04a0;
				case 14:
					if (_unknownFields != null)
					{
						num = 11;
						continue;
					}
					break;
				case 17:
					if (((Cfg.Memorycard.CMemoryCard)(this)).BigCount != 0)
					{
						num = 13;
						continue;
					}
					goto IL_0322;
				case 4:
					{
						if (((Cfg.Memorycard.CMemoryCard)(this)).GrouptID != 0)
						{
							num = 15;
							continue;
						}
						goto IL_0200;
					}
					IL_03bb:
					num = 14;
					continue;
					IL_00d2:
					num = 5;
					continue;
					IL_0200:
					num = 2;
					continue;
					IL_0475:
					num = 8;
					continue;
					IL_0191:
					num = 1;
					continue;
					IL_0290:
					num = 10;
					continue;
					IL_01f5:
					num = 4;
					continue;
					IL_01a7:
					num = 17;
					continue;
					IL_02bb:
					num = 12;
					continue;
					IL_0322:
					num = 9;
					continue;
					IL_04a0:
					num = 21;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CMemoryCard other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_705_default;
			__obf_state_705_18:
				if (((Cfg.Memorycard.CMemoryCard)(other)).SmallCountProbabilty != 0)
				{
					goto __obf_state_705_2;
				}
				goto IL_0219;
			__obf_state_705_14:
				((Cfg.Memorycard.CMemoryCard)(this)).BigCountProbabilty = (((Cfg.Memorycard.CMemoryCard)(other)).BigCountProbabilty);
				goto IL_02e1;
			__obf_state_705_13:
				if (((Cfg.Memorycard.CMemoryCard)(other)).BigCountProbabilty != 0)
				{
					goto __obf_state_705_14;
				}
				goto IL_02e1;
			__obf_state_705_19:
				((Cfg.Memorycard.CMemoryCard)(this)).SmallCount = (((Cfg.Memorycard.CMemoryCard)(other)).SmallCount);
				goto IL_01db;
			__obf_state_705_default:
				if (((Cfg.Memorycard.CMemoryCard)(other)).ID != 0)
				{
					goto __obf_state_705_0;
				}
				goto IL_028e;
			__obf_state_705_2:
				((Cfg.Memorycard.CMemoryCard)(this)).SmallCountProbabilty = (((Cfg.Memorycard.CMemoryCard)(other)).SmallCountProbabilty);
				goto IL_0219;
			__obf_state_705_0:
				((Cfg.Memorycard.CMemoryCard)(this)).ID = (((Cfg.Memorycard.CMemoryCard)(other)).ID);
				goto IL_028e;
			__obf_state_705_3:
				if (((Cfg.Memorycard.CMemoryCard)(other)).BigCount != 0)
				{
					goto __obf_state_705_5;
				}
				goto IL_0283;
			__obf_state_705_8:
				if (((Cfg.Memorycard.CMemoryCard)(other)).GrouptID != 0)
				{
					goto __obf_state_705_10;
				}
				goto IL_0176;
			__obf_state_705_7:
				((Cfg.Memorycard.CMemoryCard)(this)).ConsumePerPlay = (((Cfg.Memorycard.CMemoryCard)(other)).ConsumePerPlay);
				goto IL_023a;
			__obf_state_705_21:
				if (((Cfg.Memorycard.CMemoryCard)(other)).RepairCostPerUnit != 0)
				{
					goto __obf_state_705_9;
				}
				goto IL_00a0;
			__obf_state_705_17:
				if (((Cfg.Memorycard.CMemoryCard)(other)).ConsumePerPlay != 0)
				{
					goto __obf_state_705_7;
				}
				goto IL_023a;
			__obf_state_705_9:
				((Cfg.Memorycard.CMemoryCard)(this)).RepairCostPerUnit = (((Cfg.Memorycard.CMemoryCard)(other)).RepairCostPerUnit);
				goto IL_00a0;
			__obf_state_705_11:
				if (((Cfg.Memorycard.CMemoryCard)(other)).RecycleReward != 0)
				{
					goto __obf_state_705_12;
				}
				goto IL_00db;
			__obf_state_705_6:
				((Cfg.Memorycard.CMemoryCard)(this)).Evaluation = (Cfg.Cultivation.EMemoryCardGradeType)((int)((Cfg.Memorycard.CMemoryCard)(other)).Evaluation);
				goto IL_025d;
			__obf_state_705_10:
				((Cfg.Memorycard.CMemoryCard)(this)).GrouptID = (((Cfg.Memorycard.CMemoryCard)(other)).GrouptID);
				goto IL_0176;
			__obf_state_705_20:
				if (((Cfg.Memorycard.CMemoryCard)(other)).MaxDurability != 0)
				{
					goto __obf_state_705_15;
				}
				goto IL_0139;
			__obf_state_705_1:
				if (((Cfg.Memorycard.CMemoryCard)(other)).SmallCount != 0)
				{
					goto __obf_state_705_19;
				}
				goto IL_01db;
			__obf_state_705_5:
				((Cfg.Memorycard.CMemoryCard)(this)).BigCount = (((Cfg.Memorycard.CMemoryCard)(other)).BigCount);
				goto IL_0283;
			__obf_state_705_15:
				((Cfg.Memorycard.CMemoryCard)(this)).MaxDurability = (((Cfg.Memorycard.CMemoryCard)(other)).MaxDurability);
				goto IL_0139;
			__obf_state_705_4:
				if (((Cfg.Memorycard.CMemoryCard)(other)).Evaluation != global::Cfg.Cultivation.EMemoryCardGradeType.Level0)
				{
					goto __obf_state_705_6;
				}
				goto IL_025d;
			__obf_state_705_12:
				((Cfg.Memorycard.CMemoryCard)(this)).RecycleReward = (((Cfg.Memorycard.CMemoryCard)(other)).RecycleReward);
				goto IL_00db;
			__obf_state_705_22:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_028e:
				goto __obf_state_705_4;
			IL_0139:
				goto __obf_state_705_17;
			IL_025d:
				goto __obf_state_705_1;
			IL_01db:
				goto __obf_state_705_18;
			IL_00db:
				goto __obf_state_705_22;
			IL_0219:
				goto __obf_state_705_3;
			IL_00a0:
				goto __obf_state_705_8;
			IL_023a:
				goto __obf_state_705_21;
			IL_0176:
				goto __obf_state_705_11;
			IL_02e1:
				goto __obf_state_705_20;
			IL_0283:
				goto __obf_state_705_13;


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
				int num = 18;
				while (true)
				{
					switch (num)
					{
					case 7:
						((Cfg.Memorycard.CMemoryCard)(this)).Evaluation = (Cfg.Cultivation.EMemoryCardGradeType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 14:
						num = ((num2 != (uint)8) ? 10 : 17);
						continue;
					case 20:
						num = ((num2 == (uint)(24)) ? 16 : 12);
						continue;
					case 9:
						((Cfg.Memorycard.CMemoryCard)(this)).RepairCostPerUnit = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 18:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 24;
						continue;
					case 19:
						((Cfg.Memorycard.CMemoryCard)(this)).SmallCountProbabilty = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						if (num2 != (uint)64)
						{
							goto IL_02cc;
						}
						num = 11;
						continue;
					case 8:
						num = ((num2 == (uint)56) ? 1 : 5);
						continue;
					case 16:
						((Cfg.Memorycard.CMemoryCard)(this)).SmallCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 25:
						((Cfg.Memorycard.CMemoryCard)(this)).BigCountProbabilty = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 15:
						((Cfg.Memorycard.CMemoryCard)(this)).BigCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						((Cfg.Memorycard.CMemoryCard)(this)).GrouptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 22:
						num = ((num2 <= (uint)64) ? 0 : 3);
						continue;
					case 21:
						((Cfg.Memorycard.CMemoryCard)(this)).RecycleReward = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						if (num2 == (uint)(88))
						{
							num = 21;
							continue;
						}
						goto IL_02cc;
					case 12:
						num = ((num2 != (uint)32) ? 4 : 19);
						continue;
					case 0:
						num = ((num2 != (uint)(2107430259 ^ 0x7D9CD543)) ? 8 : 25);
						continue;
					case 23:
						num = ((num2 == (uint)80) ? 13 : 6);
						continue;
					case 26:
						num = ((num2 <= (uint)16) ? 14 : 20);
						continue;
					case 4:
						if (num2 != (uint)ExprUtility.Add((878968331), (-878968291)))
						{
							goto IL_02cc;
						}
						num = 15;
						continue;
					case 17:
						((Cfg.Memorycard.CMemoryCard)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						if (num2 == (uint)16)
						{
							num = 7;
							continue;
						}
						goto IL_02cc;
					case 3:
						num = ((num2 == (uint)72) ? 9 : 23);
						continue;
					case 11:
						((Cfg.Memorycard.CMemoryCard)(this)).ConsumePerPlay = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 > (uint)(40)) ? 22 : 26);
						continue;
					case 1:
						{
							((Cfg.Memorycard.CMemoryCard)(this)).MaxDurability = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_02cc:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
