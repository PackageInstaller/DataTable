namespace Cfg.Commoncondition
{
	public sealed class CycleScheduleDay : IMessage<CycleScheduleDay>, IMessage, IEquatable<CycleScheduleDay>, IDeepCloneable<CycleScheduleDay>, IBufferMessage
	{
		private static readonly MessageParser<CycleScheduleDay> _parser = new MessageParser<CycleScheduleDay>(() => new CycleScheduleDay());

		private UnknownFieldSet _unknownFields;

		public const int DayTypeFieldNumber = 1;

		private global::Cfg.Cultivation.EScheduleType dayType_;

		public const int DayIndexFieldNumber = 2;

		private int dayIndex_;

		[DebuggerNonUserCode]
		public static MessageParser<CycleScheduleDay> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[75];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.CycleScheduleDay.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.Cultivation.EScheduleType DayType
		{
			get
			{
				return dayType_;
			}
			set
			{
				dayType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DayIndex
		{
			get
			{
				return dayIndex_;
			}
			set
			{
				dayIndex_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CycleScheduleDay()
		{
		}

		[DebuggerNonUserCode]
		public CycleScheduleDay(CycleScheduleDay other)
			: this()
		{
			dayType_ = other.dayType_;
			dayIndex_ = other.dayIndex_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CycleScheduleDay Clone()
		{
			return new CycleScheduleDay(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.CycleScheduleDay)(this)).Equals((Cfg.Commoncondition.CycleScheduleDay)(other as CycleScheduleDay));
		}

		[DebuggerNonUserCode]
		public bool Equals(CycleScheduleDay other)
		{
			int num = ((other == null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 1:
					num = ((other != this) ? 7 : 2);
					break;
				case 2:
					return (byte)(1) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((((Cfg.Commoncondition.CycleScheduleDay)(this)).DayIndex == ((Cfg.Commoncondition.CycleScheduleDay)(other)).DayIndex) ? 3 : 6);
					break;
				default:
					return (byte)(0) != 0;
				case 7:
					num = ((((Cfg.Commoncondition.CycleScheduleDay)(this)).DayType != ((Cfg.Commoncondition.CycleScheduleDay)(other)).DayType) ? 0 : 4);
					break;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 ^= ((Cfg.Commoncondition.CycleScheduleDay)(this)).DayIndex.GetHashCode();
					goto IL_005e;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 5:
					if (((Cfg.Commoncondition.CycleScheduleDay)(this)).DayIndex != 0)
					{
						num = 1;
						continue;
					}
					goto IL_005e;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Commoncondition.CycleScheduleDay)(this)).DayType != global::Cfg.Cultivation.EScheduleType.Cultivation)
					{
						num = 3;
						continue;
					}
					goto IL_00e1;
				case 3:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.CycleScheduleDay)(this)).DayType.GetHashCode()));
						goto IL_00e1;
					}
					IL_00e1:
					num = 5;
					continue;
					IL_005e:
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
						goto __obf_state_1304_default;
			__obf_state_1304_4:
				if (_unknownFields != null)
				{
					goto __obf_state_1304_0;
				}
				return;
			__obf_state_1304_default:
				if (((Cfg.Commoncondition.CycleScheduleDay)(this)).DayType != global::Cfg.Cultivation.EScheduleType.Cultivation)
				{
					goto __obf_state_1304_3;
				}
				goto IL_004a;
			__obf_state_1304_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1304_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoncondition.CycleScheduleDay)(this)).DayType));
				goto IL_004a;
			__obf_state_1304_5:
				if (((Cfg.Commoncondition.CycleScheduleDay)(this)).DayIndex != 0)
				{
					goto __obf_state_1304_1;
				}
				goto IL_0026;
			__obf_state_1304_1:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.CycleScheduleDay)(this)).DayIndex));
					goto IL_0026;
				}
			IL_004a:
				goto __obf_state_1304_5;
			IL_0026:
				goto __obf_state_1304_4;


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
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoncondition.CycleScheduleDay)(this)).DayType));
					goto IL_00bf;
				case 0:
					if (((Cfg.Commoncondition.CycleScheduleDay)(this)).DayIndex != 0)
					{
						num = 4;
						continue;
					}
					goto IL_007c;
				case 5:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((Cfg.Commoncondition.CycleScheduleDay)(this)).DayType != global::Cfg.Cultivation.EScheduleType.Cultivation)
					{
						num = 3;
						continue;
					}
					goto IL_00bf;
				case 4:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.CycleScheduleDay)(this)).DayIndex));
						goto IL_007c;
					}
					IL_007c:
					num = 5;
					continue;
					IL_00bf:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CycleScheduleDay other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1305_default;
			__obf_state_1305_4:
				((Cfg.Commoncondition.CycleScheduleDay)(this)).DayIndex = (((Cfg.Commoncondition.CycleScheduleDay)(other)).DayIndex);
				goto IL_0098;
			__obf_state_1305_2:
				((Cfg.Commoncondition.CycleScheduleDay)(this)).DayType = (Cfg.Cultivation.EScheduleType)((int)((Cfg.Commoncondition.CycleScheduleDay)(other)).DayType);
				goto IL_0071;
			__obf_state_1305_0:
				if (((Cfg.Commoncondition.CycleScheduleDay)(other)).DayIndex != 0)
				{
					goto __obf_state_1305_4;
				}
				goto IL_0098;
			__obf_state_1305_default:
				if (((Cfg.Commoncondition.CycleScheduleDay)(other)).DayType != global::Cfg.Cultivation.EScheduleType.Cultivation)
				{
					goto __obf_state_1305_2;
				}
				goto IL_0071;
			__obf_state_1305_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0098:
				goto __obf_state_1305_3;
			IL_0071:
				goto __obf_state_1305_0;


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
					case 2:
						((Cfg.Commoncondition.CycleScheduleDay)(this)).DayIndex = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 1 : 5);
						continue;
					case 5:
						((Cfg.Commoncondition.CycleScheduleDay)(this)).DayType = (Cfg.Cultivation.EScheduleType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 1:
						num = ((num2 != (uint)16) ? 4 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
