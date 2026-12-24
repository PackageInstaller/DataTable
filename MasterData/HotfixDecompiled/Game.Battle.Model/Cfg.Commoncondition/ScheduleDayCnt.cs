namespace Cfg.Commoncondition
{
	public sealed class ScheduleDayCnt : IMessage<ScheduleDayCnt>, IMessage, IEquatable<ScheduleDayCnt>, IDeepCloneable<ScheduleDayCnt>, IBufferMessage
	{
		private static readonly MessageParser<ScheduleDayCnt> _parser = new MessageParser<ScheduleDayCnt>(() => new ScheduleDayCnt());

		private UnknownFieldSet _unknownFields;

		public const int ScheduleTypeFieldNumber = 1;

		private global::Cfg.Cultivation.ECharacterScheduleType scheduleType_;

		public const int ScheduleSubTypeFieldNumber = 2;

		private int scheduleSubType_;

		public const int DayCntFieldNumber = 3;

		private int dayCnt_;

		public const int IsContinuousFieldNumber = 4;

		private int isContinuous_;

		[DebuggerNonUserCode]
		public static MessageParser<ScheduleDayCnt> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[ExprUtility.Add((211491680), (-211491641))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.ScheduleDayCnt.Descriptor;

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
		public int DayCnt
		{
			get
			{
				return dayCnt_;
			}
			set
			{
				dayCnt_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int IsContinuous
		{
			get
			{
				return isContinuous_;
			}
			set
			{
				isContinuous_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ScheduleDayCnt()
		{
		}

		[DebuggerNonUserCode]
		public ScheduleDayCnt(ScheduleDayCnt other)
			: this()
		{
			scheduleType_ = other.scheduleType_;
			scheduleSubType_ = other.scheduleSubType_;
			dayCnt_ = other.dayCnt_;
			isContinuous_ = other.isContinuous_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ScheduleDayCnt Clone()
		{
			return new ScheduleDayCnt(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.ScheduleDayCnt)(this)).Equals((Cfg.Commoncondition.ScheduleDayCnt)(other as ScheduleDayCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(ScheduleDayCnt other)
		{
			int num = ((other != null) ? 9 : 7);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((Cfg.Commoncondition.ScheduleDayCnt)(this)).DayCnt != ((Cfg.Commoncondition.ScheduleDayCnt)(other)).DayCnt) ? 10 : 11);
					break;
				case 5:
					return (byte)(0) != 0;
				case 11:
					num = ((((Cfg.Commoncondition.ScheduleDayCnt)(this)).IsContinuous != ((Cfg.Commoncondition.ScheduleDayCnt)(other)).IsContinuous) ? 6 : 8);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((((Cfg.Commoncondition.ScheduleDayCnt)(this)).ScheduleSubType != ((Cfg.Commoncondition.ScheduleDayCnt)(other)).ScheduleSubType) ? 0 : 2);
					break;
				case 1:
					return (byte)(1) != 0;
				case 10:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 9:
					num = ((other == this) ? 1 : 3);
					break;
				case 0:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Commoncondition.ScheduleDayCnt)(this)).ScheduleType == ((Cfg.Commoncondition.ScheduleDayCnt)(other)).ScheduleType) ? 4 : 5);
					break;
				case 8:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 7:
					if (((Cfg.Commoncondition.ScheduleDayCnt)(this)).DayCnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_004c;
				case 2:
					num2 ^= ((Cfg.Commoncondition.ScheduleDayCnt)(this)).IsContinuous.GetHashCode();
					goto IL_00f5;
				case 6:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.ScheduleDayCnt)(this)).ScheduleSubType.GetHashCode()));
					goto IL_00db;
				case 0:
					num2 ^= ((Cfg.Commoncondition.ScheduleDayCnt)(this)).DayCnt.GetHashCode();
					goto IL_004c;
				case 5:
					if (((Cfg.Commoncondition.ScheduleDayCnt)(this)).IsContinuous != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00f5;
				case 9:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 4:
					if (((Cfg.Commoncondition.ScheduleDayCnt)(this)).ScheduleSubType != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00db;
				default:
					num2 = 1;
					if (((Cfg.Commoncondition.ScheduleDayCnt)(this)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
					{
						num = 3;
						continue;
					}
					goto IL_00aa;
				case 3:
					{
						num2 ^= ((Cfg.Commoncondition.ScheduleDayCnt)(this)).ScheduleType.GetHashCode();
						goto IL_00aa;
					}
					IL_00f5:
					num = 9;
					continue;
					IL_00aa:
					num = 4;
					continue;
					IL_004c:
					num = 5;
					continue;
					IL_00db:
					num = 7;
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
						goto __obf_state_1248_default;
			__obf_state_1248_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoncondition.ScheduleDayCnt)(this)).ScheduleType));
				goto IL_011e;
			__obf_state_1248_4:
				if (((Cfg.Commoncondition.ScheduleDayCnt)(this)).ScheduleSubType != 0)
				{
					goto __obf_state_1248_6;
				}
				goto IL_00de;
			__obf_state_1248_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.ScheduleDayCnt)(this)).ScheduleSubType));
				goto IL_00de;
			__obf_state_1248_default:
				if (((Cfg.Commoncondition.ScheduleDayCnt)(this)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
				{
					goto __obf_state_1248_3;
				}
				goto IL_011e;
			__obf_state_1248_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1248_7:
				if (((Cfg.Commoncondition.ScheduleDayCnt)(this)).DayCnt != 0)
				{
					goto __obf_state_1248_2;
				}
				goto IL_00ae;
			__obf_state_1248_8:
				if (_unknownFields != null)
				{
					goto __obf_state_1248_1;
				}
				return;
			__obf_state_1248_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.ScheduleDayCnt)(this)).DayCnt));
				goto IL_00ae;
			__obf_state_1248_5:
				if (((Cfg.Commoncondition.ScheduleDayCnt)(this)).IsContinuous != 0)
				{
					goto __obf_state_1248_0;
				}
				goto IL_00a3;
			__obf_state_1248_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.ScheduleDayCnt)(this)).IsContinuous));
					goto IL_00a3;
				}
			IL_00a3:
				goto __obf_state_1248_8;
			IL_011e:
				goto __obf_state_1248_4;
			IL_00de:
				goto __obf_state_1248_7;
			IL_00ae:
				goto __obf_state_1248_5;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (((Cfg.Commoncondition.ScheduleDayCnt)(this)).IsContinuous != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0068;
				case 5:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 9:
					if (((Cfg.Commoncondition.ScheduleDayCnt)(this)).DayCnt != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0116;
				case 6:
					if (((Cfg.Commoncondition.ScheduleDayCnt)(this)).ScheduleSubType != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0100;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.ScheduleDayCnt)(this)).IsContinuous));
					goto IL_0068;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((Cfg.Commoncondition.ScheduleDayCnt)(this)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
					{
						num = 3;
						continue;
					}
					goto IL_008d;
				case 8:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.ScheduleDayCnt)(this)).DayCnt))));
					goto IL_0116;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoncondition.ScheduleDayCnt)(this)).ScheduleType));
					goto IL_008d;
				case 0:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.ScheduleDayCnt)(this)).ScheduleSubType));
						goto IL_0100;
					}
					IL_008d:
					num = 6;
					continue;
					IL_0068:
					num = 5;
					continue;
					IL_0100:
					num = 9;
					continue;
					IL_0116:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ScheduleDayCnt other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1249_default;
			__obf_state_1249_5:
				if (((Cfg.Commoncondition.ScheduleDayCnt)(other)).IsContinuous != 0)
				{
					goto __obf_state_1249_6;
				}
				goto IL_0059;
			__obf_state_1249_2:
				if (((Cfg.Commoncondition.ScheduleDayCnt)(other)).DayCnt != 0)
				{
					goto __obf_state_1249_8;
				}
				goto IL_00ad;
			__obf_state_1249_default:
				if (((Cfg.Commoncondition.ScheduleDayCnt)(other)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
				{
					goto __obf_state_1249_0;
				}
				goto IL_0037;
			__obf_state_1249_8:
				((Cfg.Commoncondition.ScheduleDayCnt)(this)).DayCnt = (((Cfg.Commoncondition.ScheduleDayCnt)(other)).DayCnt);
				goto IL_00ad;
			__obf_state_1249_0:
				((Cfg.Commoncondition.ScheduleDayCnt)(this)).ScheduleType = (Cfg.Cultivation.ECharacterScheduleType)((int)((Cfg.Commoncondition.ScheduleDayCnt)(other)).ScheduleType);
				goto IL_0037;
			__obf_state_1249_1:
				if (((Cfg.Commoncondition.ScheduleDayCnt)(other)).ScheduleSubType != 0)
				{
					goto __obf_state_1249_4;
				}
				goto IL_0073;
			__obf_state_1249_4:
				((Cfg.Commoncondition.ScheduleDayCnt)(this)).ScheduleSubType = (((Cfg.Commoncondition.ScheduleDayCnt)(other)).ScheduleSubType);
				goto IL_0073;
			__obf_state_1249_6:
				((Cfg.Commoncondition.ScheduleDayCnt)(this)).IsContinuous = (((Cfg.Commoncondition.ScheduleDayCnt)(other)).IsContinuous);
				goto IL_0059;
			__obf_state_1249_7:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00ad:
				goto __obf_state_1249_5;
			IL_0073:
				goto __obf_state_1249_2;
			IL_0037:
				goto __obf_state_1249_1;
			IL_0059:
				goto __obf_state_1249_7;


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
				int num = 6;
				while (true)
				{
					switch (num)
					{
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 5:
						if (num2 != (uint)32)
						{
							goto IL_00f2;
						}
						num = 8;
						continue;
					case 7:
						((Cfg.Commoncondition.ScheduleDayCnt)(this)).ScheduleSubType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						num = ((num2 == (uint)8) ? 4 : 10);
						continue;
					case 9:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 2 : 5);
						continue;
					default:
						num = ((num2 > (uint)16) ? 9 : 1);
						continue;
					case 4:
						((Cfg.Commoncondition.ScheduleDayCnt)(this)).ScheduleType = (Cfg.Cultivation.ECharacterScheduleType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 10:
						if (num2 == (uint)16)
						{
							num = 7;
							continue;
						}
						goto IL_00f2;
					case 2:
						((Cfg.Commoncondition.ScheduleDayCnt)(this)).DayCnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						{
							((Cfg.Commoncondition.ScheduleDayCnt)(this)).IsContinuous = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_00f2:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
