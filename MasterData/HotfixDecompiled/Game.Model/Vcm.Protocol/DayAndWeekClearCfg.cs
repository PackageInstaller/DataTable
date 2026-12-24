namespace Vcm.Protocol
{
	public sealed class DayAndWeekClearCfg : IMessage<DayAndWeekClearCfg>, IMessage, IEquatable<DayAndWeekClearCfg>, IDeepCloneable<DayAndWeekClearCfg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<DayAndWeekClearCfg> _parser = new MessageParser<DayAndWeekClearCfg>(() => new DayAndWeekClearCfg());

		private UnknownFieldSet _unknownFields;

		public const int WeekClearDayFieldNumber = 1;

		private int weekClearDay_;

		public const int WeekClearHourFieldNumber = 2;

		private int weekClearHour_;

		public const int WeekClearMinFieldNumber = 3;

		private int weekClearMin_;

		public const int DailyClearHourFieldNumber = 4;

		private int dailyClearHour_;

		public const int DailyClearMinFieldNumber = 5;

		private int dailyClearMin_;

		[DebuggerNonUserCode]
		public static MessageParser<DayAndWeekClearCfg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => DayAndWeekClearCfg.Descriptor;

		[DebuggerNonUserCode]
		public int WeekClearDay
		{
			get
			{
				return weekClearDay_;
			}
			set
			{
				weekClearDay_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int WeekClearHour
		{
			get
			{
				return weekClearHour_;
			}
			set
			{
				weekClearHour_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int WeekClearMin
		{
			get
			{
				return weekClearMin_;
			}
			set
			{
				weekClearMin_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DailyClearHour
		{
			get
			{
				return dailyClearHour_;
			}
			set
			{
				dailyClearHour_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DailyClearMin
		{
			get
			{
				return dailyClearMin_;
			}
			set
			{
				dailyClearMin_ = value;
			}
		}

		[DebuggerNonUserCode]
		public DayAndWeekClearCfg()
		{
		}

		[DebuggerNonUserCode]
		public DayAndWeekClearCfg(DayAndWeekClearCfg other)
			: this()
		{
			weekClearDay_ = other.weekClearDay_;
			weekClearHour_ = other.weekClearHour_;
			weekClearMin_ = other.weekClearMin_;
			dailyClearHour_ = other.dailyClearHour_;
			dailyClearMin_ = other.dailyClearMin_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public DayAndWeekClearCfg Clone()
		{
			return new DayAndWeekClearCfg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((DayAndWeekClearCfg)(this)).Equals((DayAndWeekClearCfg)(other as DayAndWeekClearCfg));
		}

		[DebuggerNonUserCode]
		public bool Equals(DayAndWeekClearCfg other)
		{
			int num = ((other == null) ? 12 : 5);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)(0) != 0;
				case 11:
					num = ((((DayAndWeekClearCfg)(this)).WeekClearHour == ((DayAndWeekClearCfg)(other)).WeekClearHour) ? 2 : 1);
					break;
				case 8:
					num = ((((DayAndWeekClearCfg)(this)).DailyClearMin == ((DayAndWeekClearCfg)(other)).DailyClearMin) ? 13 : 6);
					break;
				case 5:
					num = ((other != this) ? 0 : 3);
					break;
				case 4:
					return (byte)(0) != 0;
				case 3:
					return (byte)(1) != 0;
				case 10:
					num = ((((DayAndWeekClearCfg)(this)).DailyClearHour != ((DayAndWeekClearCfg)(other)).DailyClearHour) ? 7 : 8);
					break;
				case 0:
					num = ((((DayAndWeekClearCfg)(this)).WeekClearDay == ((DayAndWeekClearCfg)(other)).WeekClearDay) ? 11 : 4);
					break;
				case 2:
					num = ((((DayAndWeekClearCfg)(this)).WeekClearMin != ((DayAndWeekClearCfg)(other)).WeekClearMin) ? 9 : 10);
					break;
				case 13:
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
				case 0:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 2:
					if (((DayAndWeekClearCfg)(this)).WeekClearHour != 0)
					{
						num = 8;
						continue;
					}
					goto IL_00be;
				case 7:
					if (((DayAndWeekClearCfg)(this)).DailyClearHour != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0041;
				case 10:
					num2 ^= ((DayAndWeekClearCfg)(this)).WeekClearMin.GetHashCode();
					goto IL_015f;
				case 11:
					num2 = ExprUtility.Xor((num2), (((DayAndWeekClearCfg)(this)).DailyClearHour.GetHashCode()));
					goto IL_0041;
				case 4:
					if (((DayAndWeekClearCfg)(this)).DailyClearMin != 0)
					{
						num = 3;
						continue;
					}
					goto IL_006b;
				case 3:
					num2 ^= ((DayAndWeekClearCfg)(this)).DailyClearMin.GetHashCode();
					goto IL_006b;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((DayAndWeekClearCfg)(this)).WeekClearDay != 0)
					{
						num = 9;
						continue;
					}
					goto IL_00ff;
				case 6:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 9:
					num2 ^= ((DayAndWeekClearCfg)(this)).WeekClearDay.GetHashCode();
					goto IL_00ff;
				case 5:
					if (((DayAndWeekClearCfg)(this)).WeekClearMin != 0)
					{
						num = 10;
						continue;
					}
					goto IL_015f;
				case 8:
					{
						num2 ^= ((DayAndWeekClearCfg)(this)).WeekClearHour.GetHashCode();
						goto IL_00be;
					}
					IL_0041:
					num = 4;
					continue;
					IL_00ff:
					num = 2;
					continue;
					IL_006b:
					num = 0;
					continue;
					IL_015f:
					num = 7;
					continue;
					IL_00be:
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
						goto __obf_state_485_default;
			__obf_state_485_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((DayAndWeekClearCfg)(this)).WeekClearDay));
				goto IL_01c5;
			__obf_state_485_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((DayAndWeekClearCfg)(this)).WeekClearHour));
				goto IL_0131;
			__obf_state_485_7:
				if (((DayAndWeekClearCfg)(this)).DailyClearHour != 0)
				{
					goto __obf_state_485_11;
				}
				goto IL_01db;
			__obf_state_485_4:
				if (((DayAndWeekClearCfg)(this)).WeekClearMin != 0)
				{
					goto __obf_state_485_10;
				}
				goto IL_01fb;
			__obf_state_485_5:
				if (((DayAndWeekClearCfg)(this)).DailyClearMin != 0)
				{
					goto __obf_state_485_3;
				}
				goto IL_00e8;
			__obf_state_485_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((DayAndWeekClearCfg)(this)).WeekClearMin));
				goto IL_01fb;
			__obf_state_485_0:
				if (_unknownFields != null)
				{
					goto __obf_state_485_6;
				}
				return;
			__obf_state_485_default:
				if (((DayAndWeekClearCfg)(this)).WeekClearDay != 0)
				{
					goto __obf_state_485_9;
				}
				goto IL_01c5;
			__obf_state_485_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((DayAndWeekClearCfg)(this)).DailyClearHour));
				goto IL_01db;
			__obf_state_485_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((DayAndWeekClearCfg)(this)).DailyClearMin));
				goto IL_00e8;
			__obf_state_485_8:
				if (((DayAndWeekClearCfg)(this)).WeekClearHour != 0)
				{
					goto __obf_state_485_2;
				}
				goto IL_0131;
			__obf_state_485_6:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_01c5:
				goto __obf_state_485_8;
			IL_01db:
				goto __obf_state_485_5;
			IL_0131:
				goto __obf_state_485_4;
			IL_00e8:
				goto __obf_state_485_0;
			IL_01fb:
				goto __obf_state_485_7;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((DayAndWeekClearCfg)(this)).WeekClearMin != 0)
					{
						num = 1;
						continue;
					}
					goto IL_014c;
				case 2:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 7:
					if (((DayAndWeekClearCfg)(this)).WeekClearHour != 0)
					{
						num = 6;
						continue;
					}
					goto IL_01a0;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((DayAndWeekClearCfg)(this)).WeekClearHour));
					goto IL_01a0;
				case 3:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((DayAndWeekClearCfg)(this)).WeekClearDay))));
					goto IL_0102;
				case 11:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((DayAndWeekClearCfg)(this)).DailyClearHour));
					goto IL_00a9;
				case 9:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 10:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((DayAndWeekClearCfg)(this)).DailyClearMin));
					goto IL_016f;
				case 4:
					if (((DayAndWeekClearCfg)(this)).DailyClearHour != 0)
					{
						num = 11;
						continue;
					}
					goto IL_00a9;
				default:
					num2 = 0;
					if (((DayAndWeekClearCfg)(this)).WeekClearDay != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0102;
				case 8:
					if (((DayAndWeekClearCfg)(this)).DailyClearMin != 0)
					{
						num = 10;
						continue;
					}
					goto IL_016f;
				case 1:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((DayAndWeekClearCfg)(this)).WeekClearMin));
						goto IL_014c;
					}
					IL_01a0:
					num = 0;
					continue;
					IL_014c:
					num = 4;
					continue;
					IL_016f:
					num = 2;
					continue;
					IL_00a9:
					num = 8;
					continue;
					IL_0102:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(DayAndWeekClearCfg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_486_default;
			__obf_state_486_3:
				if (((DayAndWeekClearCfg)(other)).DailyClearHour != 0)
				{
					goto __obf_state_486_1;
				}
				goto IL_00f6;
			__obf_state_486_7:
				((DayAndWeekClearCfg)(this)).WeekClearHour = (((DayAndWeekClearCfg)(other)).WeekClearHour);
				goto IL_00b9;
			__obf_state_486_4:
				((DayAndWeekClearCfg)(this)).WeekClearDay = (((DayAndWeekClearCfg)(other)).WeekClearDay);
				goto IL_011b;
			__obf_state_486_10:
				if (((DayAndWeekClearCfg)(other)).WeekClearHour != 0)
				{
					goto __obf_state_486_7;
				}
				goto IL_00b9;
			__obf_state_486_0:
				((DayAndWeekClearCfg)(this)).WeekClearMin = (((DayAndWeekClearCfg)(other)).WeekClearMin);
				goto IL_00dc;
			__obf_state_486_default:
				if (((DayAndWeekClearCfg)(other)).WeekClearDay != 0)
				{
					goto __obf_state_486_4;
				}
				goto IL_011b;
			__obf_state_486_2:
				if (((DayAndWeekClearCfg)(other)).WeekClearMin != 0)
				{
					goto __obf_state_486_0;
				}
				goto IL_00dc;
			__obf_state_486_6:
				if (((DayAndWeekClearCfg)(other)).DailyClearMin != 0)
				{
					goto __obf_state_486_9;
				}
				goto IL_004a;
			__obf_state_486_9:
				((DayAndWeekClearCfg)(this)).DailyClearMin = (((DayAndWeekClearCfg)(other)).DailyClearMin);
				goto IL_004a;
			__obf_state_486_1:
				((DayAndWeekClearCfg)(this)).DailyClearHour = (((DayAndWeekClearCfg)(other)).DailyClearHour);
				goto IL_00f6;
			__obf_state_486_8:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_004a:
				goto __obf_state_486_8;
			IL_00b9:
				goto __obf_state_486_2;
			IL_00dc:
				goto __obf_state_486_3;
			IL_00f6:
				goto __obf_state_486_6;
			IL_011b:
				goto __obf_state_486_10;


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
				int num = 11;
				while (true)
				{
					switch (num)
					{
					case 7:
						((DayAndWeekClearCfg)(this)).WeekClearDay = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 12;
						continue;
					case 3:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 8 : 10);
						continue;
					case 5:
						if (num2 != (uint)(40))
						{
							goto IL_00ed;
						}
						num = 4;
						continue;
					default:
						num = ((num2 <= (uint)16) ? 1 : 3);
						continue;
					case 4:
						((DayAndWeekClearCfg)(this)).DailyClearMin = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						if (num2 == (uint)16)
						{
							num = 9;
							continue;
						}
						goto IL_00ed;
					case 8:
						num = ((num2 != (uint)32) ? 5 : 6);
						continue;
					case 9:
						((DayAndWeekClearCfg)(this)).WeekClearHour = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						((DayAndWeekClearCfg)(this)).DailyClearHour = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						num = ((num2 != (uint)8) ? 0 : 7);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 10:
						{
							((DayAndWeekClearCfg)(this)).WeekClearMin = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_00ed:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
