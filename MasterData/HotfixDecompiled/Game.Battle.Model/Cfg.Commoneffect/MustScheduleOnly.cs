namespace Cfg.Commoneffect
{
	public sealed class MustScheduleOnly : IMessage<MustScheduleOnly>, IMessage, IEquatable<MustScheduleOnly>, IDeepCloneable<MustScheduleOnly>, IBufferMessage
	{
		private static readonly MessageParser<MustScheduleOnly> _parser = new MessageParser<MustScheduleOnly>(() => new MustScheduleOnly());

		private UnknownFieldSet _unknownFields;

		public const int ScheduleTypeFieldNumber = 1;

		private global::Cfg.Cultivation.ECharacterScheduleType scheduleType_;

		public const int ScheduleSubTypeFieldNumber = 2;

		private int scheduleSubType_;

		[DebuggerNonUserCode]
		public static MessageParser<MustScheduleOnly> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-1379296056), (-1379296121))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.MustScheduleOnly.Descriptor;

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
		public MustScheduleOnly()
		{
		}

		[DebuggerNonUserCode]
		public MustScheduleOnly(MustScheduleOnly other)
			: this()
		{
			scheduleType_ = other.scheduleType_;
			scheduleSubType_ = other.scheduleSubType_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public MustScheduleOnly Clone()
		{
			return new MustScheduleOnly(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.MustScheduleOnly)(this)).Equals((Cfg.Commoneffect.MustScheduleOnly)(other as MustScheduleOnly));
		}

		[DebuggerNonUserCode]
		public bool Equals(MustScheduleOnly other)
		{
			int num = ((other == null) ? 0 : 6);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((other != this) ? 1 : 5);
					break;
				case 3:
					return (byte)(0) != 0;
				case 1:
					num = ((((Cfg.Commoneffect.MustScheduleOnly)(this)).ScheduleType != ((Cfg.Commoneffect.MustScheduleOnly)(other)).ScheduleType) ? 3 : 7);
					break;
				case 7:
					num = ((((Cfg.Commoneffect.MustScheduleOnly)(this)).ScheduleSubType == ((Cfg.Commoneffect.MustScheduleOnly)(other)).ScheduleSubType) ? 2 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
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
				case 3:
					if (((Cfg.Commoneffect.MustScheduleOnly)(this)).ScheduleSubType != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0080;
				case 5:
					num2 ^= ((Cfg.Commoneffect.MustScheduleOnly)(this)).ScheduleSubType.GetHashCode();
					goto IL_0080;
				default:
					num2 = 1;
					if (((Cfg.Commoneffect.MustScheduleOnly)(this)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
					{
						num = 0;
						continue;
					}
					goto IL_0078;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.MustScheduleOnly)(this)).ScheduleType.GetHashCode()));
					goto IL_0078;
				case 2:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0080:
					num = 2;
					continue;
					IL_0078:
					num = 3;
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
						goto __obf_state_1172_default;
			__obf_state_1172_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoneffect.MustScheduleOnly)(this)).ScheduleType));
				goto IL_0081;
			__obf_state_1172_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1172_1:
				if (_unknownFields != null)
				{
					goto __obf_state_1172_0;
				}
				return;
			__obf_state_1172_default:
				if (((Cfg.Commoneffect.MustScheduleOnly)(this)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
				{
					goto __obf_state_1172_2;
				}
				goto IL_0081;
			__obf_state_1172_3:
				if (((Cfg.Commoneffect.MustScheduleOnly)(this)).ScheduleSubType != 0)
				{
					goto __obf_state_1172_5;
				}
				goto IL_0071;
			__obf_state_1172_5:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.MustScheduleOnly)(this)).ScheduleSubType));
					goto IL_0071;
				}
			IL_0071:
				goto __obf_state_1172_1;
			IL_0081:
				goto __obf_state_1172_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.MustScheduleOnly)(this)).ScheduleSubType))));
					goto IL_005d;
				default:
					num2 = 0;
					if (((Cfg.Commoneffect.MustScheduleOnly)(this)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
					{
						num = 5;
						continue;
					}
					goto IL_0026;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					if (((Cfg.Commoneffect.MustScheduleOnly)(this)).ScheduleSubType != 0)
					{
						num = 0;
						continue;
					}
					goto IL_005d;
				case 4:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 5:
					{
						num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoneffect.MustScheduleOnly)(this)).ScheduleType))));
						goto IL_0026;
					}
					IL_0026:
					num = 3;
					continue;
					IL_005d:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(MustScheduleOnly other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1173_default;
			__obf_state_1173_3:
				((Cfg.Commoneffect.MustScheduleOnly)(this)).ScheduleType = (Cfg.Cultivation.ECharacterScheduleType)((int)((Cfg.Commoneffect.MustScheduleOnly)(other)).ScheduleType);
				goto IL_0034;
			__obf_state_1173_2:
				if (((Cfg.Commoneffect.MustScheduleOnly)(other)).ScheduleSubType != 0)
				{
					goto __obf_state_1173_4;
				}
				goto IL_0024;
			__obf_state_1173_default:
				if (((Cfg.Commoneffect.MustScheduleOnly)(other)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
				{
					goto __obf_state_1173_3;
				}
				goto IL_0034;
			__obf_state_1173_4:
				((Cfg.Commoneffect.MustScheduleOnly)(this)).ScheduleSubType = (((Cfg.Commoneffect.MustScheduleOnly)(other)).ScheduleSubType);
				goto IL_0024;
			__obf_state_1173_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0034:
				goto __obf_state_1173_2;
			IL_0024:
				goto __obf_state_1173_0;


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
					case 4:
						((Cfg.Commoneffect.MustScheduleOnly)(this)).ScheduleType = (Cfg.Cultivation.ECharacterScheduleType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 0:
						((Cfg.Commoneffect.MustScheduleOnly)(this)).ScheduleSubType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						num = ((num2 == (uint)16) ? 0 : 5);
						continue;
					default:
						num = ((num2 == (uint)8) ? 4 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
