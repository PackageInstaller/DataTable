namespace Cfg.Commoneffect
{
	public sealed class ScheduleStressModification : IMessage<ScheduleStressModification>, IMessage, IEquatable<ScheduleStressModification>, IDeepCloneable<ScheduleStressModification>, IBufferMessage
	{
		private static readonly MessageParser<ScheduleStressModification> _parser = new MessageParser<ScheduleStressModification>(() => new ScheduleStressModification());

		private UnknownFieldSet _unknownFields;

		public const int ScheduleTypeFieldNumber = 1;

		private global::Cfg.Cultivation.ECharacterScheduleType scheduleType_;

		public const int ScheduleSubTypeFieldNumber = 2;

		private int scheduleSubType_;

		[DebuggerNonUserCode]
		public static MessageParser<ScheduleStressModification> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[23];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.ScheduleStressModification.Descriptor;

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
		public ScheduleStressModification()
		{
		}

		[DebuggerNonUserCode]
		public ScheduleStressModification(ScheduleStressModification other)
			: this()
		{
			scheduleType_ = other.scheduleType_;
			scheduleSubType_ = other.scheduleSubType_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ScheduleStressModification Clone()
		{
			return new ScheduleStressModification(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.ScheduleStressModification)(this)).Equals((Cfg.Commoneffect.ScheduleStressModification)(other as ScheduleStressModification));
		}

		[DebuggerNonUserCode]
		public bool Equals(ScheduleStressModification other)
		{
			int num = ((other == null) ? 2 : 6);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((((Cfg.Commoneffect.ScheduleStressModification)(this)).ScheduleSubType == ((Cfg.Commoneffect.ScheduleStressModification)(other)).ScheduleSubType) ? 3 : 4);
					break;
				case 6:
					num = ((other == this) ? 5 : 7);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)(1) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((((Cfg.Commoneffect.ScheduleStressModification)(this)).ScheduleType != ((Cfg.Commoneffect.ScheduleStressModification)(other)).ScheduleType) ? 1 : 0);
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
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Commoneffect.ScheduleStressModification)(this)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
					{
						num = 3;
						continue;
					}
					goto IL_005d;
				case 5:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.ScheduleStressModification)(this)).ScheduleSubType.GetHashCode()));
					goto IL_007f;
				case 3:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.ScheduleStressModification)(this)).ScheduleType.GetHashCode()));
					goto IL_005d;
				case 0:
					{
						if (((Cfg.Commoneffect.ScheduleStressModification)(this)).ScheduleSubType != 0)
						{
							num = 1;
							continue;
						}
						goto IL_007f;
					}
					IL_007f:
					num = 5;
					continue;
					IL_005d:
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
						goto __obf_state_1085_default;
			__obf_state_1085_2:
				if (_unknownFields != null)
				{
					goto __obf_state_1085_0;
				}
				return;
			__obf_state_1085_1:
				if (((Cfg.Commoneffect.ScheduleStressModification)(this)).ScheduleSubType != 0)
				{
					goto __obf_state_1085_4;
				}
				goto IL_004b;
			__obf_state_1085_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoneffect.ScheduleStressModification)(this)).ScheduleType));
				goto IL_0096;
			__obf_state_1085_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1085_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.ScheduleStressModification)(this)).ScheduleSubType));
				goto IL_004b;
			__obf_state_1085_default:
				{
					if (((Cfg.Commoneffect.ScheduleStressModification)(this)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
					{
						goto __obf_state_1085_3;
					}
					goto IL_0096;
				}
			IL_004b:
				goto __obf_state_1085_2;
			IL_0096:
				goto __obf_state_1085_1;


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
				default:
					num2 = 0;
					if (((Cfg.Commoneffect.ScheduleStressModification)(this)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
					{
						num = 4;
						continue;
					}
					goto IL_0026;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.ScheduleStressModification)(this)).ScheduleSubType));
					goto IL_00d8;
				case 5:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoneffect.ScheduleStressModification)(this)).ScheduleType));
					goto IL_0026;
				case 1:
					{
						if (((Cfg.Commoneffect.ScheduleStressModification)(this)).ScheduleSubType != 0)
						{
							num = 2;
							continue;
						}
						goto IL_00d8;
					}
					IL_0026:
					num = 1;
					continue;
					IL_00d8:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ScheduleStressModification other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1086_default;
			__obf_state_1086_0:
				((Cfg.Commoneffect.ScheduleStressModification)(this)).ScheduleType = (Cfg.Cultivation.ECharacterScheduleType)((int)((Cfg.Commoneffect.ScheduleStressModification)(other)).ScheduleType);
				goto IL_0098;
			__obf_state_1086_1:
				if (((Cfg.Commoneffect.ScheduleStressModification)(other)).ScheduleSubType != 0)
				{
					goto __obf_state_1086_4;
				}
				goto IL_0068;
			__obf_state_1086_4:
				((Cfg.Commoneffect.ScheduleStressModification)(this)).ScheduleSubType = (((Cfg.Commoneffect.ScheduleStressModification)(other)).ScheduleSubType);
				goto IL_0068;
			__obf_state_1086_default:
				if (((Cfg.Commoneffect.ScheduleStressModification)(other)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
				{
					goto __obf_state_1086_0;
				}
				goto IL_0098;
			__obf_state_1086_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0098:
				goto __obf_state_1086_1;
			IL_0068:
				goto __obf_state_1086_3;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 != (uint)8) ? 4 : 3);
						continue;
					case 4:
						num = ((num2 != (uint)16) ? 0 : 1);
						continue;
					case 1:
						((Cfg.Commoneffect.ScheduleStressModification)(this)).ScheduleSubType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 3:
						((Cfg.Commoneffect.ScheduleStressModification)(this)).ScheduleType = (Cfg.Cultivation.ECharacterScheduleType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					}
					break;
				}
			}
		}
	}
}
