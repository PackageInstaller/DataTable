namespace Cfg.Commoneffect
{
	public sealed class DisableSchedule : IMessage<DisableSchedule>, IMessage, IEquatable<DisableSchedule>, IDeepCloneable<DisableSchedule>, IBufferMessage
	{
		private static readonly MessageParser<DisableSchedule> _parser = new MessageParser<DisableSchedule>(() => new DisableSchedule());

		private UnknownFieldSet _unknownFields;

		public const int ScheduleTypeFieldNumber = 1;

		private global::Cfg.Cultivation.ECharacterScheduleType scheduleType_;

		public const int ScheduleSubTypeFieldNumber = 2;

		private int scheduleSubType_;

		[DebuggerNonUserCode]
		public static MessageParser<DisableSchedule> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.DisableSchedule.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.Cultivation.ECharacterScheduleType ScheduleType
		{
			get
			{
				return scheduleType_;
			}
			set
			{
				scheduleType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScheduleSubType
		{
			get
			{
				return scheduleSubType_;
			}
			set
			{
				scheduleSubType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public DisableSchedule()
		{
		}

		[DebuggerNonUserCode]
		public DisableSchedule(DisableSchedule other)
			: this()
		{
			scheduleType_ = other.scheduleType_;
			scheduleSubType_ = other.scheduleSubType_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public DisableSchedule Clone()
		{
			return new DisableSchedule(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.DisableSchedule)(this)).Equals((Cfg.Commoneffect.DisableSchedule)(other as DisableSchedule));
		}

		[DebuggerNonUserCode]
		public bool Equals(DisableSchedule other)
		{
			int num = ((other == null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((other != this) ? 7 : 0);
					break;
				case 3:
					num = ((((Cfg.Commoneffect.DisableSchedule)(this)).ScheduleSubType == ((Cfg.Commoneffect.DisableSchedule)(other)).ScheduleSubType) ? 4 : 5);
					break;
				case 5:
					return (byte)(0) != 0;
				case 0:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 7:
					num = ((((Cfg.Commoneffect.DisableSchedule)(this)).ScheduleType == ((Cfg.Commoneffect.DisableSchedule)(other)).ScheduleType) ? 3 : 6);
					break;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					num2 ^= ((Cfg.Commoneffect.DisableSchedule)(this)).ScheduleSubType.GetHashCode();
					goto IL_00e6;
				default:
					num2 = 1;
					if (((Cfg.Commoneffect.DisableSchedule)(this)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
					{
						num = 1;
						continue;
					}
					goto IL_00ab;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.DisableSchedule)(this)).ScheduleType.GetHashCode()));
					goto IL_00ab;
				case 5:
					{
						if (((Cfg.Commoneffect.DisableSchedule)(this)).ScheduleSubType != 0)
						{
							num = 3;
							continue;
						}
						goto IL_00e6;
					}
					IL_00e6:
					num = 0;
					continue;
					IL_00ab:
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
						goto __obf_state_1059_default;
			__obf_state_1059_5:
				if (_unknownFields != null)
				{
					goto __obf_state_1059_0;
				}
				return;
			__obf_state_1059_default:
				if (((Cfg.Commoneffect.DisableSchedule)(this)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
				{
					goto __obf_state_1059_1;
				}
				goto IL_00d2;
			__obf_state_1059_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.DisableSchedule)(this)).ScheduleSubType));
				goto IL_004d;
			__obf_state_1059_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoneffect.DisableSchedule)(this)).ScheduleType));
				goto IL_00d2;
			__obf_state_1059_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1059_2:
				{
					if (((Cfg.Commoneffect.DisableSchedule)(this)).ScheduleSubType != 0)
					{
						goto __obf_state_1059_3;
					}
					goto IL_004d;
				}
			IL_00d2:
				goto __obf_state_1059_2;
			IL_004d:
				goto __obf_state_1059_5;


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
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.DisableSchedule)(this)).ScheduleSubType));
					goto IL_0116;
				case 5:
					if (((Cfg.Commoneffect.DisableSchedule)(this)).ScheduleSubType != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0116;
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Commoneffect.DisableSchedule)(this)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
					{
						num = 1;
						continue;
					}
					goto IL_0099;
				case 1:
					{
						num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoneffect.DisableSchedule)(this)).ScheduleType))));
						goto IL_0099;
					}
					IL_0116:
					num = 0;
					continue;
					IL_0099:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(DisableSchedule other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1060_default;
			__obf_state_1060_default:
				if (((Cfg.Commoneffect.DisableSchedule)(other)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
				{
					goto __obf_state_1060_2;
				}
				goto IL_004b;
			__obf_state_1060_2:
				((Cfg.Commoneffect.DisableSchedule)(this)).ScheduleType = (Cfg.Cultivation.ECharacterScheduleType)((int)((Cfg.Commoneffect.DisableSchedule)(other)).ScheduleType);
				goto IL_004b;
			__obf_state_1060_3:
				((Cfg.Commoneffect.DisableSchedule)(this)).ScheduleSubType = (((Cfg.Commoneffect.DisableSchedule)(other)).ScheduleSubType);
				goto IL_005b;
			__obf_state_1060_0:
				if (((Cfg.Commoneffect.DisableSchedule)(other)).ScheduleSubType != 0)
				{
					goto __obf_state_1060_3;
				}
				goto IL_005b;
			__obf_state_1060_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_004b:
				goto __obf_state_1060_0;
			IL_005b:
				goto __obf_state_1060_4;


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
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 1:
						((Cfg.Commoneffect.DisableSchedule)(this)).ScheduleSubType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						num = ((num2 != (uint)16) ? 2 : 1);
						continue;
					case 5:
						((Cfg.Commoneffect.DisableSchedule)(this)).ScheduleType = (Cfg.Cultivation.ECharacterScheduleType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					default:
						num = ((num2 == (uint)8) ? 5 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}
