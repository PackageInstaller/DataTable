namespace Cfg.Board
{
	public sealed class CChessBuffEffect : IMessage<CChessBuffEffect>, IMessage, IEquatable<CChessBuffEffect>, IDeepCloneable<CChessBuffEffect>, IBufferMessage
	{
		private static readonly MessageParser<CChessBuffEffect> _parser = new MessageParser<CChessBuffEffect>(() => new CChessBuffEffect());

		private UnknownFieldSet _unknownFields;

		public const int BuffConditionListFieldNumber = 1;

		private static readonly FieldCodec<global::Cfg.Script.CConditionTask> _repeated_buffConditionList_codec = FieldCodec.ForMessage(((uint)(10)), (MessageParser<Cfg.Script.CConditionTask>)(Cfg.Script.CConditionTask.Parser));

		private readonly RepeatedField<global::Cfg.Script.CConditionTask> buffConditionList_ = new RepeatedField<global::Cfg.Script.CConditionTask>();

		public const int PowerStarFieldNumber = 2;

		private int powerStar_;

		public const int BuffRangeFieldNumber = 3;

		private global::Cfg.Script.EChessCheckRange buffRange_;

		public const int IntervalBuffNumericFieldNumber = 4;

		private global::Cfg.Cultivation.EAttributeType intervalBuffNumeric_;

		public const int IntervalBuffCheckRangeFieldNumber = 5;

		private global::Cfg.Script.EChessCheckRange intervalBuffCheckRange_;

		public const int IntervalBuffValueFieldNumber = 6;

		private long intervalBuffValue_;

		public const int BuffConditionTagFieldNumber = 7;

		private EChessTag buffConditionTag_;

		[DebuggerNonUserCode]
		public static MessageParser<CChessBuffEffect> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgBoardReflection.Descriptor)).MessageTypes[10];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Board.CChessBuffEffect.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<global::Cfg.Script.CConditionTask> BuffConditionList => buffConditionList_;

		[DebuggerNonUserCode]
		public int PowerStar
		{
			get
			{
				return powerStar_;
			}
			set
			{
				powerStar_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Script.EChessCheckRange BuffRange
		{
			get
			{
				return buffRange_;
			}
			set
			{
				buffRange_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Cultivation.EAttributeType IntervalBuffNumeric
		{
			get
			{
				return intervalBuffNumeric_;
			}
			set
			{
				intervalBuffNumeric_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Script.EChessCheckRange IntervalBuffCheckRange
		{
			get
			{
				return intervalBuffCheckRange_;
			}
			set
			{
				intervalBuffCheckRange_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long IntervalBuffValue
		{
			get
			{
				return intervalBuffValue_;
			}
			set
			{
				intervalBuffValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public EChessTag BuffConditionTag
		{
			get
			{
				return buffConditionTag_;
			}
			set
			{
				buffConditionTag_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CChessBuffEffect()
		{
		}

		[DebuggerNonUserCode]
		public CChessBuffEffect(CChessBuffEffect other)
			: this()
		{
			buffConditionList_ = ((RepeatedField<Cfg.Script.CConditionTask>)(other.buffConditionList_)).Clone();
			powerStar_ = other.powerStar_;
			buffRange_ = other.buffRange_;
			intervalBuffNumeric_ = other.intervalBuffNumeric_;
			intervalBuffCheckRange_ = other.intervalBuffCheckRange_;
			intervalBuffValue_ = other.intervalBuffValue_;
			buffConditionTag_ = other.buffConditionTag_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CChessBuffEffect Clone()
		{
			return new CChessBuffEffect(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Board.CChessBuffEffect)(this)).Equals((Cfg.Board.CChessBuffEffect)(other as CChessBuffEffect));
		}

		[DebuggerNonUserCode]
		public bool Equals(CChessBuffEffect other)
		{
			int num = ((other != null) ? 10 : 15);
			while (true)
			{
				switch (num)
				{
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					num = ((((Cfg.Board.CChessBuffEffect)(this)).BuffRange != ((Cfg.Board.CChessBuffEffect)(other)).BuffRange) ? 5 : 14);
					break;
				case 12:
					num = ((((Cfg.Board.CChessBuffEffect)(this)).IntervalBuffValue != ((Cfg.Board.CChessBuffEffect)(other)).IntervalBuffValue) ? 6 : 17);
					break;
				case 1:
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
				case 8:
					num = ((((Cfg.Board.CChessBuffEffect)(this)).PowerStar != ((Cfg.Board.CChessBuffEffect)(other)).PowerStar) ? 13 : 11);
					break;
				case 6:
					return (byte)(0) != 0;
				case 9:
					num = (((RepeatedField<Cfg.Script.CConditionTask>)(buffConditionList_)).Equals((RepeatedField<Cfg.Script.CConditionTask>)(other.buffConditionList_)) ? 8 : 0);
					break;
				case 7:
					return (byte)(0) != 0;
				case 16:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 14:
					num = ((((Cfg.Board.CChessBuffEffect)(this)).IntervalBuffNumeric != ((Cfg.Board.CChessBuffEffect)(other)).IntervalBuffNumeric) ? 2 : 4);
					break;
				case 17:
					num = ((((Cfg.Board.CChessBuffEffect)(this)).BuffConditionTag == ((Cfg.Board.CChessBuffEffect)(other)).BuffConditionTag) ? 3 : 16);
					break;
				case 4:
					num = ((((Cfg.Board.CChessBuffEffect)(this)).IntervalBuffCheckRange == ((Cfg.Board.CChessBuffEffect)(other)).IntervalBuffCheckRange) ? 12 : 7);
					break;
				case 10:
					num = ((other == this) ? 1 : 9);
					break;
				case 5:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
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
				case 4:
					if (((Cfg.Board.CChessBuffEffect)(this)).IntervalBuffNumeric != global::Cfg.Cultivation.EAttributeType.Willpower)
					{
						num = 11;
						continue;
					}
					goto IL_0073;
				case 6:
					if (_unknownFields != null)
					{
						num = 10;
						continue;
					}
					break;
				case 12:
					num2 = ExprUtility.Xor((num2), (((Cfg.Board.CChessBuffEffect)(this)).BuffConditionTag.GetHashCode()));
					goto IL_025e;
				case 0:
					num2 ^= ((Cfg.Board.CChessBuffEffect)(this)).BuffRange.GetHashCode();
					goto IL_0160;
				case 5:
					num2 ^= ((Cfg.Board.CChessBuffEffect)(this)).IntervalBuffCheckRange.GetHashCode();
					goto IL_026a;
				case 8:
					num2 = ExprUtility.Xor((num2), (((Cfg.Board.CChessBuffEffect)(this)).IntervalBuffValue.GetHashCode()));
					goto IL_005a;
				case 10:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 9:
					if (((Cfg.Board.CChessBuffEffect)(this)).IntervalBuffCheckRange != global::Cfg.Script.EChessCheckRange.Self)
					{
						num = 5;
						continue;
					}
					goto IL_026a;
				default:
					num2 = 1;
					num2 = ExprUtility.Xor((num2), (buffConditionList_.GetHashCode()));
					if (((Cfg.Board.CChessBuffEffect)(this)).PowerStar != 0)
					{
						num = 13;
						continue;
					}
					goto IL_0085;
				case 11:
					num2 ^= ((Cfg.Board.CChessBuffEffect)(this)).IntervalBuffNumeric.GetHashCode();
					goto IL_0073;
				case 2:
					if (((Cfg.Board.CChessBuffEffect)(this)).IntervalBuffValue != 0L)
					{
						num = 8;
						continue;
					}
					goto IL_005a;
				case 7:
					if (((Cfg.Board.CChessBuffEffect)(this)).BuffConditionTag != EChessTag.AllTag)
					{
						num = 12;
						continue;
					}
					goto IL_025e;
				case 3:
					if (((Cfg.Board.CChessBuffEffect)(this)).BuffRange != global::Cfg.Script.EChessCheckRange.Self)
					{
						num = 0;
						continue;
					}
					goto IL_0160;
				case 13:
					{
						num2 ^= ((Cfg.Board.CChessBuffEffect)(this)).PowerStar.GetHashCode();
						goto IL_0085;
					}
					IL_025e:
					num = 6;
					continue;
					IL_0073:
					num = 9;
					continue;
					IL_0085:
					num = 3;
					continue;
					IL_005a:
					num = 7;
					continue;
					IL_026a:
					num = 2;
					continue;
					IL_0160:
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
						goto __obf_state_1410_default;
			__obf_state_1410_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Board.CChessBuffEffect)(this)).IntervalBuffCheckRange));
				goto IL_0190;
			__obf_state_1410_6:
				if (_unknownFields != null)
				{
					goto __obf_state_1410_11;
				}
				return;
			__obf_state_1410_default:
				((RepeatedField<Cfg.Script.CConditionTask>)(buffConditionList_)).WriteTo(ref output, (FieldCodec<Cfg.Script.CConditionTask>)(_repeated_buffConditionList_codec));
				if (((Cfg.Board.CChessBuffEffect)(this)).PowerStar != 0)
				{
					goto __obf_state_1410_10;
				}
				goto IL_0291;
			__obf_state_1410_0:
				if (((Cfg.Board.CChessBuffEffect)(this)).IntervalBuffNumeric != global::Cfg.Cultivation.EAttributeType.Willpower)
				{
					goto __obf_state_1410_13;
				}
				goto IL_024c;
			__obf_state_1410_11:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1410_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Board.CChessBuffEffect)(this)).BuffConditionTag));
				goto IL_00af;
			__obf_state_1410_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Board.CChessBuffEffect)(this)).BuffRange));
				goto IL_01e3;
			__obf_state_1410_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Board.CChessBuffEffect)(this)).IntervalBuffNumeric));
				goto IL_024c;
			__obf_state_1410_9:
				if (((Cfg.Board.CChessBuffEffect)(this)).BuffRange != global::Cfg.Script.EChessCheckRange.Self)
				{
					goto __obf_state_1410_2;
				}
				goto IL_01e3;
			__obf_state_1410_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Board.CChessBuffEffect)(this)).PowerStar));
				goto IL_0291;
			__obf_state_1410_3:
				if (((Cfg.Board.CChessBuffEffect)(this)).IntervalBuffValue != 0L)
				{
					goto __obf_state_1410_12;
				}
				goto IL_01ad;
			__obf_state_1410_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(49))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteSFixed64((((Cfg.Board.CChessBuffEffect)(this)).IntervalBuffValue));
				goto IL_01ad;
			__obf_state_1410_8:
				if (((Cfg.Board.CChessBuffEffect)(this)).IntervalBuffCheckRange != global::Cfg.Script.EChessCheckRange.Self)
				{
					goto __obf_state_1410_4;
				}
				goto IL_0190;
			__obf_state_1410_7:
				{
					if (((Cfg.Board.CChessBuffEffect)(this)).BuffConditionTag != EChessTag.AllTag)
					{
						goto __obf_state_1410_5;
					}
					goto IL_00af;
				}
			IL_0291:
				goto __obf_state_1410_9;
			IL_01ad:
				goto __obf_state_1410_7;
			IL_01e3:
				goto __obf_state_1410_0;
			IL_00af:
				goto __obf_state_1410_6;
			IL_0190:
				goto __obf_state_1410_3;
			IL_024c:
				goto __obf_state_1410_8;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 9;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (((Cfg.Board.CChessBuffEffect)(this)).BuffRange != global::Cfg.Script.EChessCheckRange.Self)
					{
						num = 13;
						continue;
					}
					goto IL_02b8;
				case 8:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 3:
					if (((Cfg.Board.CChessBuffEffect)(this)).IntervalBuffCheckRange != global::Cfg.Script.EChessCheckRange.Self)
					{
						num = 2;
						continue;
					}
					goto IL_0083;
				case 13:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Board.CChessBuffEffect)(this)).BuffRange))))));
					goto IL_02b8;
				case 12:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Board.CChessBuffEffect)(this)).BuffConditionTag));
					goto IL_0049;
				case 10:
					if (((Cfg.Board.CChessBuffEffect)(this)).BuffConditionTag != EChessTag.AllTag)
					{
						num = 12;
						continue;
					}
					goto IL_0049;
				case 7:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Board.CChessBuffEffect)(this)).IntervalBuffNumeric))))));
					goto IL_008e;
				case 5:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 11:
					num2 = ExprUtility.Add((num2), (9));
					goto IL_00a4;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Board.CChessBuffEffect)(this)).IntervalBuffCheckRange));
					goto IL_0083;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Board.CChessBuffEffect)(this)).PowerStar));
					goto IL_0104;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Script.CConditionTask>)(buffConditionList_)).CalculateSize((FieldCodec<Cfg.Script.CConditionTask>)(_repeated_buffConditionList_codec))));
					if (((Cfg.Board.CChessBuffEffect)(this)).PowerStar != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0104;
				case 4:
					if (((Cfg.Board.CChessBuffEffect)(this)).IntervalBuffValue != 0L)
					{
						num = 11;
						continue;
					}
					goto IL_00a4;
				case 1:
					{
						if (((Cfg.Board.CChessBuffEffect)(this)).IntervalBuffNumeric != global::Cfg.Cultivation.EAttributeType.Willpower)
						{
							num = 7;
							continue;
						}
						goto IL_008e;
					}
					IL_0083:
					num = 4;
					continue;
					IL_0104:
					num = 6;
					continue;
					IL_00a4:
					num = 10;
					continue;
					IL_008e:
					num = 3;
					continue;
					IL_02b8:
					num = 1;
					continue;
					IL_0049:
					num = 8;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CChessBuffEffect other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1411_default;
			__obf_state_1411_11:
				if (((Cfg.Board.CChessBuffEffect)(other)).BuffRange != global::Cfg.Script.EChessCheckRange.Self)
				{
					goto __obf_state_1411_2;
				}
				goto IL_0069;
			__obf_state_1411_4:
				((Cfg.Board.CChessBuffEffect)(this)).PowerStar = (((Cfg.Board.CChessBuffEffect)(other)).PowerStar);
				goto IL_0190;
			__obf_state_1411_8:
				if (((Cfg.Board.CChessBuffEffect)(other)).BuffConditionTag != EChessTag.AllTag)
				{
					goto __obf_state_1411_0;
				}
				goto IL_01c6;
			__obf_state_1411_3:
				if (((Cfg.Board.CChessBuffEffect)(other)).IntervalBuffCheckRange != global::Cfg.Script.EChessCheckRange.Self)
				{
					goto __obf_state_1411_1;
				}
				goto IL_0097;
			__obf_state_1411_default:
				((RepeatedField<Cfg.Script.CConditionTask>)(buffConditionList_)).Add((IEnumerable<Cfg.Script.CConditionTask>)(other.buffConditionList_));
				if (((Cfg.Board.CChessBuffEffect)(other)).PowerStar != 0)
				{
					goto __obf_state_1411_4;
				}
				goto IL_0190;
			__obf_state_1411_0:
				((Cfg.Board.CChessBuffEffect)(this)).BuffConditionTag = (Cfg.Board.EChessTag)((int)((Cfg.Board.CChessBuffEffect)(other)).BuffConditionTag);
				goto IL_01c6;
			__obf_state_1411_6:
				((Cfg.Board.CChessBuffEffect)(this)).IntervalBuffValue = (((Cfg.Board.CChessBuffEffect)(other)).IntervalBuffValue);
				goto IL_012c;
			__obf_state_1411_7:
				((Cfg.Board.CChessBuffEffect)(this)).IntervalBuffNumeric = (Cfg.Cultivation.EAttributeType)((int)((Cfg.Board.CChessBuffEffect)(other)).IntervalBuffNumeric);
				goto IL_019b;
			__obf_state_1411_10:
				if (((Cfg.Board.CChessBuffEffect)(other)).IntervalBuffNumeric != global::Cfg.Cultivation.EAttributeType.Willpower)
				{
					goto __obf_state_1411_7;
				}
				goto IL_019b;
			__obf_state_1411_2:
				((Cfg.Board.CChessBuffEffect)(this)).BuffRange = (Cfg.Script.EChessCheckRange)((int)((Cfg.Board.CChessBuffEffect)(other)).BuffRange);
				goto IL_0069;
			__obf_state_1411_5:
				if (((Cfg.Board.CChessBuffEffect)(other)).IntervalBuffValue != 0L)
				{
					goto __obf_state_1411_6;
				}
				goto IL_012c;
			__obf_state_1411_1:
				((Cfg.Board.CChessBuffEffect)(this)).IntervalBuffCheckRange = (Cfg.Script.EChessCheckRange)((int)((Cfg.Board.CChessBuffEffect)(other)).IntervalBuffCheckRange);
				goto IL_0097;
			__obf_state_1411_9:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_01c6:
				goto __obf_state_1411_9;
			IL_019b:
				goto __obf_state_1411_3;
			IL_012c:
				goto __obf_state_1411_8;
			IL_0190:
				goto __obf_state_1411_11;
			IL_0097:
				goto __obf_state_1411_5;
			IL_0069:
				goto __obf_state_1411_10;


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
					case 8:
						num = ((num2 > (uint)(40)) ? 15 : 3);
						continue;
					case 17:
						if (num2 != (uint)56)
						{
							goto IL_009e;
						}
						num = 10;
						continue;
					case 10:
						((Cfg.Board.CChessBuffEffect)(this)).BuffConditionTag = (Cfg.Board.EChessTag)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					default:
						num = ((num2 > (uint)(24)) ? 8 : 2);
						continue;
					case 1:
						((Cfg.Board.CChessBuffEffect)(this)).IntervalBuffCheckRange = (Cfg.Script.EChessCheckRange)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 12 : 14);
						continue;
					case 15:
						num = ((num2 == (uint)(49)) ? 6 : 17);
						continue;
					case 6:
						((Cfg.Board.CChessBuffEffect)(this)).IntervalBuffValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadSFixed64());
						break;
					case 7:
						((Cfg.Board.CChessBuffEffect)(this)).BuffRange = (Cfg.Script.EChessCheckRange)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 3:
						num = ((num2 == (uint)32) ? 13 : 16);
						continue;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 11;
						continue;
					case 14:
						num = ((num2 != (uint)16) ? 9 : 0);
						continue;
					case 0:
						((Cfg.Board.CChessBuffEffect)(this)).PowerStar = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						((RepeatedField<Cfg.Script.CConditionTask>)(buffConditionList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Script.CConditionTask>)(_repeated_buffConditionList_codec));
						break;
					case 13:
						((Cfg.Board.CChessBuffEffect)(this)).IntervalBuffNumeric = (Cfg.Cultivation.EAttributeType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 16:
						if (num2 == (uint)(40))
						{
							num = 1;
							continue;
						}
						goto IL_009e;
					case 9:
						{
							if (num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341)))
							{
								num = 7;
								continue;
							}
							goto IL_009e;
						}
						IL_009e:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
