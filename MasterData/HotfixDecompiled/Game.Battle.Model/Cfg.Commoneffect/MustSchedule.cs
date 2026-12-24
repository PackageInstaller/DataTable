namespace Cfg.Commoneffect
{
	public sealed class MustSchedule : IMessage<MustSchedule>, IMessage, IEquatable<MustSchedule>, IDeepCloneable<MustSchedule>, IBufferMessage
	{
		private static readonly MessageParser<MustSchedule> _parser = new MessageParser<MustSchedule>(() => new MustSchedule());

		private UnknownFieldSet _unknownFields;

		public const int ScheduleTypeFieldNumber = 1;

		private global::Cfg.Cultivation.ECharacterScheduleType scheduleType_;

		public const int ScheduleSubTypeFieldNumber = 2;

		private int scheduleSubType_;

		[DebuggerNonUserCode]
		public static MessageParser<MustSchedule> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.MustSchedule.Descriptor;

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
		public MustSchedule()
		{
		}

		[DebuggerNonUserCode]
		public MustSchedule(MustSchedule other)
			: this()
		{
			scheduleType_ = other.scheduleType_;
			scheduleSubType_ = other.scheduleSubType_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public MustSchedule Clone()
		{
			return new MustSchedule(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.MustSchedule)(this)).Equals((Cfg.Commoneffect.MustSchedule)(other as MustSchedule));
		}

		[DebuggerNonUserCode]
		public bool Equals(MustSchedule other)
		{
			int num = ((other != null) ? 7 : 6);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((((Cfg.Commoneffect.MustSchedule)(this)).ScheduleType != ((Cfg.Commoneffect.MustSchedule)(other)).ScheduleType) ? 4 : 2);
					break;
				case 2:
					num = ((((Cfg.Commoneffect.MustSchedule)(this)).ScheduleSubType == ((Cfg.Commoneffect.MustSchedule)(other)).ScheduleSubType) ? 3 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 7:
					num = ((other == this) ? 5 : 1);
					break;
				case 5:
					return (byte)(1) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(0) != 0;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					num2 ^= ((Cfg.Commoneffect.MustSchedule)(this)).ScheduleType.GetHashCode();
					goto IL_00d6;
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.MustSchedule)(this)).ScheduleSubType.GetHashCode()));
					goto IL_006a;
				case 1:
					if (((Cfg.Commoneffect.MustSchedule)(this)).ScheduleSubType != 0)
					{
						num = 2;
						continue;
					}
					goto IL_006a;
				default:
					num2 = 1;
					if (((Cfg.Commoneffect.MustSchedule)(this)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
					{
						num = 5;
						continue;
					}
					goto IL_00d6;
				case 0:
					{
						if (_unknownFields != null)
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_00d6:
					num = 1;
					continue;
					IL_006a:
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
						goto __obf_state_1061_default;
			__obf_state_1061_1:
				if (_unknownFields != null)
				{
					goto __obf_state_1061_2;
				}
				return;
			__obf_state_1061_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1061_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoneffect.MustSchedule)(this)).ScheduleType));
				goto IL_0097;
			__obf_state_1061_default:
				if (((Cfg.Commoneffect.MustSchedule)(this)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
				{
					goto __obf_state_1061_0;
				}
				goto IL_0097;
			__obf_state_1061_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.MustSchedule)(this)).ScheduleSubType));
				goto IL_0079;
			__obf_state_1061_4:
				{
					if (((Cfg.Commoneffect.MustSchedule)(this)).ScheduleSubType != 0)
					{
						goto __obf_state_1061_5;
					}
					goto IL_0079;
				}
			IL_0079:
				goto __obf_state_1061_1;
			IL_0097:
				goto __obf_state_1061_4;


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
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoneffect.MustSchedule)(this)).ScheduleType));
					goto IL_0049;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.MustSchedule)(this)).ScheduleSubType));
					goto IL_00fb;
				case 4:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Commoneffect.MustSchedule)(this)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
					{
						num = 2;
						continue;
					}
					goto IL_0049;
				case 0:
					{
						if (((Cfg.Commoneffect.MustSchedule)(this)).ScheduleSubType != 0)
						{
							num = 5;
							continue;
						}
						goto IL_00fb;
					}
					IL_0049:
					num = 0;
					continue;
					IL_00fb:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(MustSchedule other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1062_default;
			__obf_state_1062_0:
				((Cfg.Commoneffect.MustSchedule)(this)).ScheduleSubType = (((Cfg.Commoneffect.MustSchedule)(other)).ScheduleSubType);
				goto IL_0080;
			__obf_state_1062_default:
				if (((Cfg.Commoneffect.MustSchedule)(other)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
				{
					goto __obf_state_1062_3;
				}
				goto IL_002c;
			__obf_state_1062_1:
				if (((Cfg.Commoneffect.MustSchedule)(other)).ScheduleSubType != 0)
				{
					goto __obf_state_1062_0;
				}
				goto IL_0080;
			__obf_state_1062_3:
				((Cfg.Commoneffect.MustSchedule)(this)).ScheduleType = (Cfg.Cultivation.ECharacterScheduleType)((int)((Cfg.Commoneffect.MustSchedule)(other)).ScheduleType);
				goto IL_002c;
			__obf_state_1062_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0080:
				goto __obf_state_1062_2;
			IL_002c:
				goto __obf_state_1062_1;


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
						((Cfg.Commoneffect.MustSchedule)(this)).ScheduleSubType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 1:
						((Cfg.Commoneffect.MustSchedule)(this)).ScheduleType = (Cfg.Cultivation.ECharacterScheduleType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 0:
						num = ((num2 == (uint)16) ? 2 : 5);
						continue;
					default:
						num = ((num2 == (uint)8) ? 1 : 0);
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
