namespace Cfg.Commoncondition
{
	public sealed class CharacterArrange : IMessage<CharacterArrange>, IMessage, IEquatable<CharacterArrange>, IDeepCloneable<CharacterArrange>, IBufferMessage
	{
		private static readonly MessageParser<CharacterArrange> _parser = new MessageParser<CharacterArrange>(() => new CharacterArrange());

		private UnknownFieldSet _unknownFields;

		public const int ScheduleTypeFieldNumber = 1;

		private global::Cfg.Cultivation.ECharacterScheduleType scheduleType_;

		public const int ScheduleSubTypeFieldNumber = 2;

		private int scheduleSubType_;

		public const int SelectOrCancelFieldNumber = 3;

		private int selectOrCancel_;

		[DebuggerNonUserCode]
		public static MessageParser<CharacterArrange> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[72];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.CharacterArrange.Descriptor;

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
		public int SelectOrCancel
		{
			get
			{
				return selectOrCancel_;
			}
			set
			{
				selectOrCancel_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CharacterArrange()
		{
		}

		[DebuggerNonUserCode]
		public CharacterArrange(CharacterArrange other)
			: this()
		{
			scheduleType_ = other.scheduleType_;
			scheduleSubType_ = other.scheduleSubType_;
			selectOrCancel_ = other.selectOrCancel_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CharacterArrange Clone()
		{
			return new CharacterArrange(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.CharacterArrange)(this)).Equals((Cfg.Commoncondition.CharacterArrange)(other as CharacterArrange));
		}

		[DebuggerNonUserCode]
		public bool Equals(CharacterArrange other)
		{
			int num = ((other != null) ? 6 : 8);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 7:
					num = ((((Cfg.Commoncondition.CharacterArrange)(this)).SelectOrCancel == ((Cfg.Commoncondition.CharacterArrange)(other)).SelectOrCancel) ? 9 : 0);
					break;
				case 2:
					return (byte)(0) != 0;
				case 6:
					num = ((other != this) ? 1 : 5);
					break;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					return (byte)(0) != 0;
				case 1:
					num = ((((Cfg.Commoncondition.CharacterArrange)(this)).ScheduleType != ((Cfg.Commoncondition.CharacterArrange)(other)).ScheduleType) ? 4 : 3);
					break;
				case 3:
					num = ((((Cfg.Commoncondition.CharacterArrange)(this)).ScheduleSubType != ((Cfg.Commoncondition.CharacterArrange)(other)).ScheduleSubType) ? 2 : 7);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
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
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 5:
					if (((Cfg.Commoncondition.CharacterArrange)(this)).SelectOrCancel != 0)
					{
						num = 3;
						continue;
					}
					goto IL_003e;
				case 1:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 0:
					if (((Cfg.Commoncondition.CharacterArrange)(this)).ScheduleSubType != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0074;
				default:
					num2 = 1;
					if (((Cfg.Commoncondition.CharacterArrange)(this)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
					{
						num = 7;
						continue;
					}
					goto IL_0089;
				case 6:
					num2 ^= ((Cfg.Commoncondition.CharacterArrange)(this)).ScheduleSubType.GetHashCode();
					goto IL_0074;
				case 7:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.CharacterArrange)(this)).ScheduleType.GetHashCode()));
					goto IL_0089;
				case 3:
					{
						num2 ^= ((Cfg.Commoncondition.CharacterArrange)(this)).SelectOrCancel.GetHashCode();
						goto IL_003e;
					}
					IL_0089:
					num = 0;
					continue;
					IL_0074:
					num = 5;
					continue;
					IL_003e:
					num = 1;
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
						goto __obf_state_1298_default;
			__obf_state_1298_6:
				if (_unknownFields != null)
				{
					goto __obf_state_1298_3;
				}
				return;
			__obf_state_1298_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1298_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.CharacterArrange)(this)).SelectOrCancel));
				goto IL_0046;
			__obf_state_1298_5:
				if (((Cfg.Commoncondition.CharacterArrange)(this)).ScheduleSubType != 0)
				{
					goto __obf_state_1298_2;
				}
				goto IL_0064;
			__obf_state_1298_0:
				if (((Cfg.Commoncondition.CharacterArrange)(this)).SelectOrCancel != 0)
				{
					goto __obf_state_1298_1;
				}
				goto IL_0046;
			__obf_state_1298_default:
				if (((Cfg.Commoncondition.CharacterArrange)(this)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
				{
					goto __obf_state_1298_7;
				}
				goto IL_00a5;
			__obf_state_1298_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoncondition.CharacterArrange)(this)).ScheduleType));
				goto IL_00a5;
			__obf_state_1298_2:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.CharacterArrange)(this)).ScheduleSubType));
					goto IL_0064;
				}
			IL_0046:
				goto __obf_state_1298_6;
			IL_00a5:
				goto __obf_state_1298_5;
			IL_0064:
				goto __obf_state_1298_0;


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
				case 4:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Commoncondition.CharacterArrange)(this)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
					{
						num = 6;
						continue;
					}
					goto IL_00b6;
				case 0:
					if (((Cfg.Commoncondition.CharacterArrange)(this)).SelectOrCancel != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00a0;
				case 3:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 7:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.CharacterArrange)(this)).SelectOrCancel))));
					goto IL_00a0;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoncondition.CharacterArrange)(this)).ScheduleType));
					goto IL_00b6;
				case 5:
					if (((Cfg.Commoncondition.CharacterArrange)(this)).ScheduleSubType != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0036;
				case 1:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.CharacterArrange)(this)).ScheduleSubType))))));
						goto IL_0036;
					}
					IL_0036:
					num = 0;
					continue;
					IL_00b6:
					num = 5;
					continue;
					IL_00a0:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CharacterArrange other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1299_default;
			__obf_state_1299_0:
				if (((Cfg.Commoncondition.CharacterArrange)(other)).ScheduleSubType != 0)
				{
					goto __obf_state_1299_3;
				}
				goto IL_0037;
			__obf_state_1299_6:
				if (((Cfg.Commoncondition.CharacterArrange)(other)).SelectOrCancel != 0)
				{
					goto __obf_state_1299_2;
				}
				goto IL_0047;
			__obf_state_1299_3:
				((Cfg.Commoncondition.CharacterArrange)(this)).ScheduleSubType = (((Cfg.Commoncondition.CharacterArrange)(other)).ScheduleSubType);
				goto IL_0037;
			__obf_state_1299_default:
				if (((Cfg.Commoncondition.CharacterArrange)(other)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
				{
					goto __obf_state_1299_4;
				}
				goto IL_005e;
			__obf_state_1299_4:
				((Cfg.Commoncondition.CharacterArrange)(this)).ScheduleType = (Cfg.Cultivation.ECharacterScheduleType)((int)((Cfg.Commoncondition.CharacterArrange)(other)).ScheduleType);
				goto IL_005e;
			__obf_state_1299_2:
				((Cfg.Commoncondition.CharacterArrange)(this)).SelectOrCancel = (((Cfg.Commoncondition.CharacterArrange)(other)).SelectOrCancel);
				goto IL_0047;
			__obf_state_1299_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_005e:
				goto __obf_state_1299_0;
			IL_0037:
				goto __obf_state_1299_6;
			IL_0047:
				goto __obf_state_1299_5;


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
					case 2:
						num = ((num2 == (uint)(24)) ? 0 : 6);
						continue;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((Cfg.Commoncondition.CharacterArrange)(this)).ScheduleType = (Cfg.Cultivation.ECharacterScheduleType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 4:
						((Cfg.Commoncondition.CharacterArrange)(this)).ScheduleSubType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					default:
						num = ((num2 == (uint)8) ? 1 : 3);
						continue;
					case 0:
						((Cfg.Commoncondition.CharacterArrange)(this)).SelectOrCancel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						num = ((num2 != (uint)16) ? 2 : 4);
						continue;
					}
					break;
				}
			}
		}
	}
}
