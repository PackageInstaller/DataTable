namespace Cfg.Commoncondition
{
	public sealed class SameScheduleAsSrc : IMessage<SameScheduleAsSrc>, IMessage, IEquatable<SameScheduleAsSrc>, IDeepCloneable<SameScheduleAsSrc>, IBufferMessage
	{
		private static readonly MessageParser<SameScheduleAsSrc> _parser = new MessageParser<SameScheduleAsSrc>(() => new SameScheduleAsSrc());

		private UnknownFieldSet _unknownFields;

		public const int ScheduleTypeFieldNumber = 1;

		private global::Cfg.Cultivation.ECharacterScheduleType scheduleType_;

		[DebuggerNonUserCode]
		public static MessageParser<SameScheduleAsSrc> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[40];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.SameScheduleAsSrc.Descriptor;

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
		public SameScheduleAsSrc()
		{
		}

		[DebuggerNonUserCode]
		public SameScheduleAsSrc(SameScheduleAsSrc other)
			: this()
		{
			scheduleType_ = other.scheduleType_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public SameScheduleAsSrc Clone()
		{
			return new SameScheduleAsSrc(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.SameScheduleAsSrc)(this)).Equals((Cfg.Commoncondition.SameScheduleAsSrc)(other as SameScheduleAsSrc));
		}

		[DebuggerNonUserCode]
		public bool Equals(SameScheduleAsSrc other)
		{
			int num = ((other == null) ? 2 : 4);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((other != this) ? 1 : 3);
					break;
				case 1:
					num = ((((Cfg.Commoncondition.SameScheduleAsSrc)(this)).ScheduleType == ((Cfg.Commoncondition.SameScheduleAsSrc)(other)).ScheduleType) ? 5 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(1) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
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
				case 3:
					num2 ^= ((Cfg.Commoncondition.SameScheduleAsSrc)(this)).ScheduleType.GetHashCode();
					goto IL_00a1;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Commoncondition.SameScheduleAsSrc)(this)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
					{
						num = 3;
						continue;
					}
					goto IL_00a1;
				case 1:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_00a1:
					num = 2;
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
						goto __obf_state_1250_default;
			__obf_state_1250_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1250_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoncondition.SameScheduleAsSrc)(this)).ScheduleType));
				goto IL_008d;
			__obf_state_1250_default:
				if (((Cfg.Commoncondition.SameScheduleAsSrc)(this)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
				{
					goto __obf_state_1250_3;
				}
				goto IL_008d;
			__obf_state_1250_1:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_1250_2;
					}
					return;
				}
			IL_008d:
				goto __obf_state_1250_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoncondition.SameScheduleAsSrc)(this)).ScheduleType));
					goto IL_0095;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					{
						num2 = 0;
						if (((Cfg.Commoncondition.SameScheduleAsSrc)(this)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
						{
							num = 3;
							continue;
						}
						goto IL_0095;
					}
					IL_0095:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(SameScheduleAsSrc other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1251_default;
			__obf_state_1251_default:
				if (((Cfg.Commoncondition.SameScheduleAsSrc)(other)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
				{
					goto __obf_state_1251_2;
				}
				goto IL_0039;
			__obf_state_1251_2:
				((Cfg.Commoncondition.SameScheduleAsSrc)(this)).ScheduleType = (Cfg.Cultivation.ECharacterScheduleType)((int)((Cfg.Commoncondition.SameScheduleAsSrc)(other)).ScheduleType);
				goto IL_0039;
			__obf_state_1251_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0039:
				goto __obf_state_1251_1;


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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 1:
						((Cfg.Commoncondition.SameScheduleAsSrc)(this)).ScheduleType = (Cfg.Cultivation.ECharacterScheduleType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 2 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
