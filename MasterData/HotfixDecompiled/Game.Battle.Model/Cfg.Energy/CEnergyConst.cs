namespace Cfg.Energy
{
	public sealed class CEnergyConst : IMessage<CEnergyConst>, IMessage, IEquatable<CEnergyConst>, IDeepCloneable<CEnergyConst>, IBufferMessage
	{
		private static readonly MessageParser<CEnergyConst> _parser = new MessageParser<CEnergyConst>(() => new CEnergyConst());

		private UnknownFieldSet _unknownFields;

		public const int UpperLimitFieldNumber = 1;

		private int upperLimit_;

		public const int CycleSecondsFieldNumber = 2;

		private int cycleSeconds_;

		public const int DailyPurchaseTimeFieldNumber = 3;

		private int dailyPurchaseTime_;

		public const int ItemReference0FieldNumber = 4;

		private int itemReference0_;

		public const int MaxPhysicalCntFieldNumber = 5;

		private int maxPhysicalCnt_;

		public const int CycleMinutesFieldNumber = 6;

		private int cycleMinutes_;

		public const int CompensateItemFieldNumber = 7;

		private int compensateItem_;

		public const int CompensateItemCntFieldNumber = 8;

		private int compensateItemCnt_;

		[DebuggerNonUserCode]
		public static MessageParser<CEnergyConst> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgEnergyReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Energy.CEnergyConst.Descriptor;

		[DebuggerNonUserCode]
		public int UpperLimit
		{
			get
			{
				return upperLimit_;
			}
			set
			{
				upperLimit_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CycleSeconds
		{
			get
			{
				return cycleSeconds_;
			}
			set
			{
				cycleSeconds_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DailyPurchaseTime
		{
			get
			{
				return dailyPurchaseTime_;
			}
			set
			{
				dailyPurchaseTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ItemReference0
		{
			get
			{
				return itemReference0_;
			}
			set
			{
				itemReference0_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MaxPhysicalCnt
		{
			get
			{
				return maxPhysicalCnt_;
			}
			set
			{
				maxPhysicalCnt_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CycleMinutes
		{
			get
			{
				return cycleMinutes_;
			}
			set
			{
				cycleMinutes_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CompensateItem
		{
			get
			{
				return compensateItem_;
			}
			set
			{
				compensateItem_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CompensateItemCnt
		{
			get
			{
				return compensateItemCnt_;
			}
			set
			{
				compensateItemCnt_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CEnergyConst()
		{
		}

		[DebuggerNonUserCode]
		public CEnergyConst(CEnergyConst other)
			: this()
		{
			upperLimit_ = other.upperLimit_;
			cycleSeconds_ = other.cycleSeconds_;
			dailyPurchaseTime_ = other.dailyPurchaseTime_;
			itemReference0_ = other.itemReference0_;
			maxPhysicalCnt_ = other.maxPhysicalCnt_;
			cycleMinutes_ = other.cycleMinutes_;
			compensateItem_ = other.compensateItem_;
			compensateItemCnt_ = other.compensateItemCnt_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CEnergyConst Clone()
		{
			return new CEnergyConst(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Energy.CEnergyConst)(this)).Equals((Cfg.Energy.CEnergyConst)(other as CEnergyConst));
		}

		[DebuggerNonUserCode]
		public bool Equals(CEnergyConst other)
		{
			int num = ((other != null) ? 3 : 13);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 14:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					num = ((((Cfg.Energy.CEnergyConst)(this)).CompensateItemCnt == ((Cfg.Energy.CEnergyConst)(other)).CompensateItemCnt) ? 18 : 14);
					break;
				case 7:
					num = ((((Cfg.Energy.CEnergyConst)(this)).CycleSeconds == ((Cfg.Energy.CEnergyConst)(other)).CycleSeconds) ? 0 : 9);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 16:
					return (byte)(0) != 0;
				case 11:
					num = ((((Cfg.Energy.CEnergyConst)(this)).MaxPhysicalCnt != ((Cfg.Energy.CEnergyConst)(other)).MaxPhysicalCnt) ? 2 : 8);
					break;
				case 0:
					num = ((((Cfg.Energy.CEnergyConst)(this)).DailyPurchaseTime == ((Cfg.Energy.CEnergyConst)(other)).DailyPurchaseTime) ? 10 : 19);
					break;
				case 6:
					return (byte)(1) != 0;
				case 5:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 10:
					num = ((((Cfg.Energy.CEnergyConst)(this)).ItemReference0 != ((Cfg.Energy.CEnergyConst)(other)).ItemReference0) ? 4 : 11);
					break;
				case 19:
					return (byte)(0) != 0;
				case 15:
					num = ((((Cfg.Energy.CEnergyConst)(this)).CompensateItem == ((Cfg.Energy.CEnergyConst)(other)).CompensateItem) ? 12 : 16);
					break;
				case 17:
					num = ((((Cfg.Energy.CEnergyConst)(this)).UpperLimit != ((Cfg.Energy.CEnergyConst)(other)).UpperLimit) ? 1 : 7);
					break;
				case 3:
					num = ((other == this) ? 6 : 17);
					break;
				case 9:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					num = ((((Cfg.Energy.CEnergyConst)(this)).CycleMinutes != ((Cfg.Energy.CEnergyConst)(other)).CycleMinutes) ? 5 : 15);
					break;
				case 18:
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
				case 17:
					if (((Cfg.Energy.CEnergyConst)(this)).CycleMinutes != 0)
					{
						num = 13;
						continue;
					}
					goto IL_00bd;
				default:
					num2 = 1;
					if (((Cfg.Energy.CEnergyConst)(this)).UpperLimit != 0)
					{
						num = 15;
						continue;
					}
					goto IL_00d3;
				case 7:
					num2 = ExprUtility.Xor((num2), (((Cfg.Energy.CEnergyConst)(this)).ItemReference0.GetHashCode()));
					goto IL_0270;
				case 10:
					if (((Cfg.Energy.CEnergyConst)(this)).CycleSeconds != 0)
					{
						num = 8;
						continue;
					}
					goto IL_015b;
				case 12:
					if (_unknownFields != null)
					{
						num = 16;
						continue;
					}
					break;
				case 9:
					num2 = ExprUtility.Xor((num2), (((Cfg.Energy.CEnergyConst)(this)).CompensateItem.GetHashCode()));
					goto IL_00b2;
				case 14:
					if (((Cfg.Energy.CEnergyConst)(this)).ItemReference0 != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0270;
				case 11:
					if (((Cfg.Energy.CEnergyConst)(this)).CompensateItem != 0)
					{
						num = 9;
						continue;
					}
					goto IL_00b2;
				case 4:
					num2 = ExprUtility.Xor((num2), (((Cfg.Energy.CEnergyConst)(this)).DailyPurchaseTime.GetHashCode()));
					goto IL_00c8;
				case 15:
					num2 ^= ((Cfg.Energy.CEnergyConst)(this)).UpperLimit.GetHashCode();
					goto IL_00d3;
				case 13:
					num2 = ExprUtility.Xor((num2), (((Cfg.Energy.CEnergyConst)(this)).CycleMinutes.GetHashCode()));
					goto IL_00bd;
				case 2:
					if (((Cfg.Energy.CEnergyConst)(this)).DailyPurchaseTime != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00c8;
				case 16:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 6:
					if (((Cfg.Energy.CEnergyConst)(this)).MaxPhysicalCnt != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0228;
				case 5:
					num2 ^= ((Cfg.Energy.CEnergyConst)(this)).MaxPhysicalCnt.GetHashCode();
					goto IL_0228;
				case 3:
					num2 ^= ((Cfg.Energy.CEnergyConst)(this)).CompensateItemCnt.GetHashCode();
					goto IL_024d;
				case 8:
					num2 = ExprUtility.Xor((num2), (((Cfg.Energy.CEnergyConst)(this)).CycleSeconds.GetHashCode()));
					goto IL_015b;
				case 0:
					{
						if (((Cfg.Energy.CEnergyConst)(this)).CompensateItemCnt != 0)
						{
							num = 3;
							continue;
						}
						goto IL_024d;
					}
					IL_015b:
					num = 2;
					continue;
					IL_024d:
					num = 12;
					continue;
					IL_0228:
					num = 17;
					continue;
					IL_0270:
					num = 6;
					continue;
					IL_00c8:
					num = 14;
					continue;
					IL_00bd:
					num = 11;
					continue;
					IL_00b2:
					num = 0;
					continue;
					IL_00d3:
					num = 10;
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
						goto __obf_state_884_default;
			__obf_state_884_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Energy.CEnergyConst)(this)).CycleMinutes));
				goto IL_023f;
			__obf_state_884_2:
				if (((Cfg.Energy.CEnergyConst)(this)).DailyPurchaseTime != 0)
				{
					goto __obf_state_884_1;
				}
				goto IL_0234;
			__obf_state_884_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Energy.CEnergyConst)(this)).CycleSeconds));
				goto IL_01cc;
			__obf_state_884_10:
				if (((Cfg.Energy.CEnergyConst)(this)).CycleMinutes != 0)
				{
					goto __obf_state_884_12;
				}
				goto IL_023f;
			__obf_state_884_default:
				if (((Cfg.Energy.CEnergyConst)(this)).UpperLimit != 0)
				{
					goto __obf_state_884_15;
				}
				goto IL_0108;
			__obf_state_884_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Energy.CEnergyConst)(this)).CompensateItemCnt));
				goto IL_0300;
			__obf_state_884_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Energy.CEnergyConst)(this)).MaxPhysicalCnt));
				goto IL_00fd;
			__obf_state_884_16:
				if (((Cfg.Energy.CEnergyConst)(this)).ItemReference0 != 0)
				{
					goto __obf_state_884_7;
				}
				goto IL_00d5;
			__obf_state_884_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Energy.CEnergyConst)(this)).ItemReference0));
				goto IL_00d5;
			__obf_state_884_6:
				if (((Cfg.Energy.CEnergyConst)(this)).MaxPhysicalCnt != 0)
				{
					goto __obf_state_884_5;
				}
				goto IL_00fd;
			__obf_state_884_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Energy.CEnergyConst)(this)).CompensateItem));
				goto IL_00f2;
			__obf_state_884_4:
				if (((Cfg.Energy.CEnergyConst)(this)).CompensateItem != 0)
				{
					goto __obf_state_884_3;
				}
				goto IL_00f2;
			__obf_state_884_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Energy.CEnergyConst)(this)).UpperLimit));
				goto IL_0108;
			__obf_state_884_8:
				if (((Cfg.Energy.CEnergyConst)(this)).CompensateItemCnt != 0)
				{
					goto __obf_state_884_13;
				}
				goto IL_0300;
			__obf_state_884_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Energy.CEnergyConst)(this)).DailyPurchaseTime));
				goto IL_0234;
			__obf_state_884_9:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_884_11:
				if (_unknownFields != null)
				{
					goto __obf_state_884_9;
				}
				return;
			__obf_state_884_0:
				{
					if (((Cfg.Energy.CEnergyConst)(this)).CycleSeconds != 0)
					{
						goto __obf_state_884_14;
					}
					goto IL_01cc;
				}
			IL_01cc:
				goto __obf_state_884_2;
			IL_00f2:
				goto __obf_state_884_8;
			IL_023f:
				goto __obf_state_884_4;
			IL_00d5:
				goto __obf_state_884_6;
			IL_00fd:
				goto __obf_state_884_10;
			IL_0300:
				goto __obf_state_884_11;
			IL_0234:
				goto __obf_state_884_16;
			IL_0108:
				goto __obf_state_884_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 17;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Energy.CEnergyConst)(this)).ItemReference0));
					goto IL_0266;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 7:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Energy.CEnergyConst)(this)).CompensateItemCnt));
					goto IL_02d2;
				case 14:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Energy.CEnergyConst)(this)).MaxPhysicalCnt));
					goto IL_0096;
				case 8:
					if (((Cfg.Energy.CEnergyConst)(this)).CycleMinutes != 0)
					{
						num = 3;
						continue;
					}
					goto IL_021e;
				case 13:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Energy.CEnergyConst)(this)).CycleSeconds));
					goto IL_0234;
				case 9:
					if (((Cfg.Energy.CEnergyConst)(this)).CycleSeconds != 0)
					{
						num = 13;
						continue;
					}
					goto IL_0234;
				case 15:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Energy.CEnergyConst)(this)).CompensateItem));
					goto IL_00b9;
				case 4:
					if (((Cfg.Energy.CEnergyConst)(this)).MaxPhysicalCnt != 0)
					{
						num = 14;
						continue;
					}
					goto IL_0096;
				default:
					num2 = 0;
					if (((Cfg.Energy.CEnergyConst)(this)).UpperLimit != 0)
					{
						num = 6;
						continue;
					}
					goto IL_02f5;
				case 10:
					if (((Cfg.Energy.CEnergyConst)(this)).CompensateItemCnt != 0)
					{
						num = 7;
						continue;
					}
					goto IL_02d2;
				case 5:
					if (((Cfg.Energy.CEnergyConst)(this)).DailyPurchaseTime != 0)
					{
						num = 0;
						continue;
					}
					goto IL_01ca;
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Energy.CEnergyConst)(this)).DailyPurchaseTime))));
					goto IL_01ca;
				case 6:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Energy.CEnergyConst)(this)).UpperLimit))));
					goto IL_02f5;
				case 11:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 12:
					if (((Cfg.Energy.CEnergyConst)(this)).ItemReference0 != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0266;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Energy.CEnergyConst)(this)).CycleMinutes));
					goto IL_021e;
				case 16:
					{
						if (((Cfg.Energy.CEnergyConst)(this)).CompensateItem != 0)
						{
							num = 15;
							continue;
						}
						goto IL_00b9;
					}
					IL_0266:
					num = 4;
					continue;
					IL_021e:
					num = 16;
					continue;
					IL_0096:
					num = 8;
					continue;
					IL_01ca:
					num = 12;
					continue;
					IL_02d2:
					num = 11;
					continue;
					IL_02f5:
					num = 9;
					continue;
					IL_00b9:
					num = 10;
					continue;
					IL_0234:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CEnergyConst other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_885_default;
			__obf_state_885_12:
				((Cfg.Energy.CEnergyConst)(this)).CycleMinutes = (((Cfg.Energy.CEnergyConst)(other)).CycleMinutes);
				goto IL_022d;
			__obf_state_885_4:
				((Cfg.Energy.CEnergyConst)(this)).CompensateItem = (((Cfg.Energy.CEnergyConst)(other)).CompensateItem);
				goto IL_0222;
			__obf_state_885_0:
				if (((Cfg.Energy.CEnergyConst)(other)).CycleSeconds != 0)
				{
					goto __obf_state_885_2;
				}
				goto IL_020c;
			__obf_state_885_default:
				if (((Cfg.Energy.CEnergyConst)(other)).UpperLimit != 0)
				{
					goto __obf_state_885_13;
				}
				goto IL_0201;
			__obf_state_885_11:
				if (((Cfg.Energy.CEnergyConst)(other)).CompensateItem != 0)
				{
					goto __obf_state_885_4;
				}
				goto IL_0222;
			__obf_state_885_3:
				((Cfg.Energy.CEnergyConst)(this)).ItemReference0 = (((Cfg.Energy.CEnergyConst)(other)).ItemReference0);
				goto IL_0118;
			__obf_state_885_16:
				if (((Cfg.Energy.CEnergyConst)(other)).DailyPurchaseTime != 0)
				{
					goto __obf_state_885_8;
				}
				goto IL_01c3;
			__obf_state_885_5:
				if (((Cfg.Energy.CEnergyConst)(other)).MaxPhysicalCnt != 0)
				{
					goto __obf_state_885_1;
				}
				goto IL_025b;
			__obf_state_885_7:
				if (((Cfg.Energy.CEnergyConst)(other)).CompensateItemCnt != 0)
				{
					goto __obf_state_885_10;
				}
				goto IL_00d5;
			__obf_state_885_8:
				((Cfg.Energy.CEnergyConst)(this)).DailyPurchaseTime = (((Cfg.Energy.CEnergyConst)(other)).DailyPurchaseTime);
				goto IL_01c3;
			__obf_state_885_9:
				if (((Cfg.Energy.CEnergyConst)(other)).CycleMinutes != 0)
				{
					goto __obf_state_885_12;
				}
				goto IL_022d;
			__obf_state_885_1:
				((Cfg.Energy.CEnergyConst)(this)).MaxPhysicalCnt = (((Cfg.Energy.CEnergyConst)(other)).MaxPhysicalCnt);
				goto IL_025b;
			__obf_state_885_10:
				((Cfg.Energy.CEnergyConst)(this)).CompensateItemCnt = (((Cfg.Energy.CEnergyConst)(other)).CompensateItemCnt);
				goto IL_00d5;
			__obf_state_885_2:
				((Cfg.Energy.CEnergyConst)(this)).CycleSeconds = (((Cfg.Energy.CEnergyConst)(other)).CycleSeconds);
				goto IL_020c;
			__obf_state_885_13:
				((Cfg.Energy.CEnergyConst)(this)).UpperLimit = (((Cfg.Energy.CEnergyConst)(other)).UpperLimit);
				goto IL_0201;
			__obf_state_885_15:
				if (((Cfg.Energy.CEnergyConst)(other)).ItemReference0 != 0)
				{
					goto __obf_state_885_3;
				}
				goto IL_0118;
			__obf_state_885_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0201:
				goto __obf_state_885_0;
			IL_022d:
				goto __obf_state_885_11;
			IL_00d5:
				goto __obf_state_885_6;
			IL_020c:
				goto __obf_state_885_16;
			IL_025b:
				goto __obf_state_885_9;
			IL_01c3:
				goto __obf_state_885_15;
			IL_0118:
				goto __obf_state_885_5;
			IL_0222:
				goto __obf_state_885_7;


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
				int num = 7;
				while (true)
				{
					switch (num)
					{
					case 10:
						num = ((num2 > (uint)16) ? 1 : 9);
						continue;
					case 18:
						((Cfg.Energy.CEnergyConst)(this)).MaxPhysicalCnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						num = ((num2 != (uint)(40)) ? 19 : 18);
						continue;
					case 11:
						((Cfg.Energy.CEnergyConst)(this)).CompensateItemCnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 19:
						if (num2 == (uint)(2107430259 ^ 0x7D9CD543))
						{
							num = 0;
							continue;
						}
						goto IL_0132;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 13;
						continue;
					case 8:
						((Cfg.Energy.CEnergyConst)(this)).UpperLimit = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 14:
						if (num2 == (uint)16)
						{
							num = 17;
							continue;
						}
						goto IL_0132;
					case 17:
						((Cfg.Energy.CEnergyConst)(this)).CycleSeconds = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 20:
						((Cfg.Energy.CEnergyConst)(this)).ItemReference0 = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 16:
						if (num2 == (uint)32)
						{
							num = 20;
							continue;
						}
						goto IL_0132;
					default:
						num = ((num2 <= (uint)32) ? 10 : 2);
						continue;
					case 2:
						num = ((num2 <= (uint)ExprUtility.Xor((2107430259), (2107430211))) ? 5 : 12);
						continue;
					case 1:
						num = ((num2 != (uint)(24)) ? 16 : 15);
						continue;
					case 6:
						((Cfg.Energy.CEnergyConst)(this)).CompensateItem = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						num = ((num2 == (uint)56) ? 6 : 3);
						continue;
					case 15:
						((Cfg.Energy.CEnergyConst)(this)).DailyPurchaseTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						((Cfg.Energy.CEnergyConst)(this)).CycleMinutes = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						num = ((num2 == (uint)8) ? 8 : 14);
						continue;
					case 3:
						if (num2 == (uint)64)
						{
							num = 11;
							continue;
						}
						goto IL_0132;
					case 4:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_0132:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
