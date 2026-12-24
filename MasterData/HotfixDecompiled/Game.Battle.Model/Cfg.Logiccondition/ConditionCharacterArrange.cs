namespace Cfg.Logiccondition
{
	public sealed class ConditionCharacterArrange : IMessage<ConditionCharacterArrange>, IMessage, IEquatable<ConditionCharacterArrange>, IDeepCloneable<ConditionCharacterArrange>, IBufferMessage
	{
		private static readonly MessageParser<ConditionCharacterArrange> _parser = new MessageParser<ConditionCharacterArrange>(() => new ConditionCharacterArrange());

		private UnknownFieldSet _unknownFields;

		public const int ScheduleIdFieldNumber = 1;

		private int scheduleId_;

		public const int IpIDListFieldNumber = 2;

		private static readonly FieldCodec<global::Cfg.IpCharacter.IPCharacterEnum> _repeated_ipIDList_codec = FieldCodec.ForEnum(((uint)16), (Func<Cfg.IpCharacter.IPCharacterEnum, int>)((Func<global::Cfg.IpCharacter.IPCharacterEnum, int>)((global::Cfg.IpCharacter.IPCharacterEnum x) => (int)x)), (Func<int, Cfg.IpCharacter.IPCharacterEnum>)((Func<int, global::Cfg.IpCharacter.IPCharacterEnum>)((int x) => (global::Cfg.IpCharacter.IPCharacterEnum)x)));

		private readonly RepeatedField<global::Cfg.IpCharacter.IPCharacterEnum> ipIDList_ = new RepeatedField<global::Cfg.IpCharacter.IPCharacterEnum>();

		public const int ScheduleTypeFieldNumber = 3;

		private global::Cfg.Cultivation.ECharacterScheduleType scheduleType_;

		public const int ScheduleSubTypeFieldNumber = 4;

		private int scheduleSubType_;

		public const int CheckWatchingFieldNumber = 5;

		private bool checkWatching_;

		[DebuggerNonUserCode]
		public static MessageParser<ConditionCharacterArrange> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgLogicconditionReflection.Descriptor)).MessageTypes[8];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Logiccondition.ConditionCharacterArrange.Descriptor;

		[DebuggerNonUserCode]
		public int ScheduleId
		{
			get
			{
				return scheduleId_;
			}
			set
			{
				scheduleId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<global::Cfg.IpCharacter.IPCharacterEnum> IpIDList => ipIDList_;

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
		public bool CheckWatching
		{
			get
			{
				return checkWatching_;
			}
			set
			{
				checkWatching_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ConditionCharacterArrange()
		{
		}

		[DebuggerNonUserCode]
		public ConditionCharacterArrange(ConditionCharacterArrange other)
			: this()
		{
			scheduleId_ = other.scheduleId_;
			ipIDList_ = ((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(other.ipIDList_)).Clone();
			scheduleType_ = other.scheduleType_;
			scheduleSubType_ = other.scheduleSubType_;
			checkWatching_ = other.checkWatching_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ConditionCharacterArrange Clone()
		{
			return new ConditionCharacterArrange(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Logiccondition.ConditionCharacterArrange)(this)).Equals((Cfg.Logiccondition.ConditionCharacterArrange)(other as ConditionCharacterArrange));
		}

		[DebuggerNonUserCode]
		public bool Equals(ConditionCharacterArrange other)
		{
			int num = ((other != null) ? 7 : 8);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((Cfg.Logiccondition.ConditionCharacterArrange)(this)).ScheduleId != ((Cfg.Logiccondition.ConditionCharacterArrange)(other)).ScheduleId) ? 1 : 0);
					break;
				case 1:
					return (byte)(0) != 0;
				case 7:
					num = ((other != this) ? 2 : 10);
					break;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					num = ((!((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(ipIDList_)).Equals((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(other.ipIDList_))) ? 6 : 13);
					break;
				case 11:
					num = ((((Cfg.Logiccondition.ConditionCharacterArrange)(this)).ScheduleSubType == ((Cfg.Logiccondition.ConditionCharacterArrange)(other)).ScheduleSubType) ? 12 : 3);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 12:
					num = ((((Cfg.Logiccondition.ConditionCharacterArrange)(this)).CheckWatching == ((Cfg.Logiccondition.ConditionCharacterArrange)(other)).CheckWatching) ? 5 : 4);
					break;
				case 13:
					num = ((((Cfg.Logiccondition.ConditionCharacterArrange)(this)).ScheduleType != ((Cfg.Logiccondition.ConditionCharacterArrange)(other)).ScheduleType) ? 9 : 11);
					break;
				case 5:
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
				case 7:
					num2 ^= ((Cfg.Logiccondition.ConditionCharacterArrange)(this)).ScheduleSubType.GetHashCode();
					goto IL_0124;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 3:
					if (((Cfg.Logiccondition.ConditionCharacterArrange)(this)).CheckWatching)
					{
						num = 4;
						continue;
					}
					goto IL_0165;
				default:
					num2 = 1;
					if (((Cfg.Logiccondition.ConditionCharacterArrange)(this)).ScheduleId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0159;
				case 2:
					num2 ^= ((Cfg.Logiccondition.ConditionCharacterArrange)(this)).ScheduleId.GetHashCode();
					goto IL_0159;
				case 5:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 9:
					num2 ^= ((Cfg.Logiccondition.ConditionCharacterArrange)(this)).ScheduleType.GetHashCode();
					goto IL_0198;
				case 4:
					num2 ^= ((Cfg.Logiccondition.ConditionCharacterArrange)(this)).CheckWatching.GetHashCode();
					goto IL_0165;
				case 1:
					num2 ^= ipIDList_.GetHashCode();
					if (((Cfg.Logiccondition.ConditionCharacterArrange)(this)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
					{
						num = 9;
						continue;
					}
					goto IL_0198;
				case 6:
					{
						if (((Cfg.Logiccondition.ConditionCharacterArrange)(this)).ScheduleSubType != 0)
						{
							num = 7;
							continue;
						}
						goto IL_0124;
					}
					IL_0124:
					num = 3;
					continue;
					IL_0165:
					num = 5;
					continue;
					IL_0198:
					num = 6;
					continue;
					IL_0159:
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
						goto __obf_state_742_default;
			__obf_state_742_default:
				if (((Cfg.Logiccondition.ConditionCharacterArrange)(this)).ScheduleId != 0)
				{
					goto __obf_state_742_1;
				}
				goto IL_01b9;
			__obf_state_742_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_742_0:
				((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(ipIDList_)).WriteTo(ref output, (FieldCodec<Cfg.IpCharacter.IPCharacterEnum>)(_repeated_ipIDList_codec));
				if (((Cfg.Logiccondition.ConditionCharacterArrange)(this)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
				{
					goto __obf_state_742_2;
				}
				goto IL_01ae;
			__obf_state_742_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Logiccondition.ConditionCharacterArrange)(this)).CheckWatching ? ((byte)1) : ((byte)0))) != 0);
				goto IL_01c4;
			__obf_state_742_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Logiccondition.ConditionCharacterArrange)(this)).ScheduleId));
				goto IL_01b9;
			__obf_state_742_3:
				if (((Cfg.Logiccondition.ConditionCharacterArrange)(this)).CheckWatching)
				{
					goto __obf_state_742_4;
				}
				goto IL_01c4;
			__obf_state_742_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Logiccondition.ConditionCharacterArrange)(this)).ScheduleSubType));
				goto IL_0091;
			__obf_state_742_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Logiccondition.ConditionCharacterArrange)(this)).ScheduleType));
				goto IL_01ae;
			__obf_state_742_6:
				if (_unknownFields != null)
				{
					goto __obf_state_742_7;
				}
				return;
			__obf_state_742_8:
				{
					if (((Cfg.Logiccondition.ConditionCharacterArrange)(this)).ScheduleSubType != 0)
					{
						goto __obf_state_742_9;
					}
					goto IL_0091;
				}
			IL_01ae:
				goto __obf_state_742_8;
			IL_0091:
				goto __obf_state_742_3;
			IL_01c4:
				goto __obf_state_742_6;
			IL_01b9:
				goto __obf_state_742_0;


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
				case 1:
					num2 += 2;
					goto IL_01d0;
				case 4:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 8:
					num2 += ((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(ipIDList_)).CalculateSize((FieldCodec<Cfg.IpCharacter.IPCharacterEnum>)(_repeated_ipIDList_codec));
					if (((Cfg.Logiccondition.ConditionCharacterArrange)(this)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
					{
						num = 0;
						continue;
					}
					goto IL_008a;
				case 7:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Logiccondition.ConditionCharacterArrange)(this)).ScheduleId))));
					goto IL_00f5;
				case 2:
					if (((Cfg.Logiccondition.ConditionCharacterArrange)(this)).ScheduleSubType != 0)
					{
						num = 3;
						continue;
					}
					goto IL_016c;
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Logiccondition.ConditionCharacterArrange)(this)).ScheduleType))));
					goto IL_008a;
				case 3:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Logiccondition.ConditionCharacterArrange)(this)).ScheduleSubType))));
					goto IL_016c;
				case 6:
					if (((Cfg.Logiccondition.ConditionCharacterArrange)(this)).CheckWatching)
					{
						num = 1;
						continue;
					}
					goto IL_01d0;
				default:
					num2 = 0;
					if (((Cfg.Logiccondition.ConditionCharacterArrange)(this)).ScheduleId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00f5;
				case 9:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_008a:
					num = 2;
					continue;
					IL_01d0:
					num = 4;
					continue;
					IL_016c:
					num = 6;
					continue;
					IL_00f5:
					num = 8;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ConditionCharacterArrange other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_743_default;
			__obf_state_743_1:
				((Cfg.Logiccondition.ConditionCharacterArrange)(this)).ScheduleType = (Cfg.Cultivation.ECharacterScheduleType)((int)((Cfg.Logiccondition.ConditionCharacterArrange)(other)).ScheduleType);
				goto IL_00cb;
			__obf_state_743_4:
				if (((Cfg.Logiccondition.ConditionCharacterArrange)(other)).CheckWatching)
				{
					goto __obf_state_743_6;
				}
				goto IL_0066;
			__obf_state_743_8:
				((Cfg.Logiccondition.ConditionCharacterArrange)(this)).ScheduleId = (((Cfg.Logiccondition.ConditionCharacterArrange)(other)).ScheduleId);
				goto IL_00d6;
			__obf_state_743_default:
				if (((Cfg.Logiccondition.ConditionCharacterArrange)(other)).ScheduleId != 0)
				{
					goto __obf_state_743_8;
				}
				goto IL_00d6;
			__obf_state_743_0:
				((Cfg.Logiccondition.ConditionCharacterArrange)(this)).ScheduleSubType = (((Cfg.Logiccondition.ConditionCharacterArrange)(other)).ScheduleSubType);
				goto IL_0107;
			__obf_state_743_6:
				((Cfg.Logiccondition.ConditionCharacterArrange)(this)).CheckWatching = ((((Cfg.Logiccondition.ConditionCharacterArrange)(other)).CheckWatching ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0066;
			__obf_state_743_5:
				((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(ipIDList_)).Add((IEnumerable<Cfg.IpCharacter.IPCharacterEnum>)(other.ipIDList_));
				if (((Cfg.Logiccondition.ConditionCharacterArrange)(other)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
				{
					goto __obf_state_743_1;
				}
				goto IL_00cb;
			__obf_state_743_7:
				if (((Cfg.Logiccondition.ConditionCharacterArrange)(other)).ScheduleSubType != 0)
				{
					goto __obf_state_743_0;
				}
				goto IL_0107;
			__obf_state_743_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00cb:
				goto __obf_state_743_7;
			IL_0066:
				goto __obf_state_743_3;
			IL_0107:
				goto __obf_state_743_4;
			IL_00d6:
				goto __obf_state_743_5;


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
				int num = 13;
				while (true)
				{
					switch (num)
					{
					case 2:
						num = ((num2 != (uint)8) ? 3 : 8);
						continue;
					case 7:
						if (num2 != (uint)18)
						{
							goto IL_00a8;
						}
						goto IL_00f5;
					case 8:
						((Cfg.Logiccondition.ConditionCharacterArrange)(this)).ScheduleId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						num = ((num2 == (uint)32) ? 1 : 5);
						continue;
					case 9:
						((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(ipIDList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.IpCharacter.IPCharacterEnum>)(_repeated_ipIDList_codec));
						break;
					case 3:
						if (num2 != (uint)16)
						{
							num = 7;
							continue;
						}
						goto IL_00f5;
					case 1:
						((Cfg.Logiccondition.ConditionCharacterArrange)(this)).ScheduleSubType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						((Cfg.Logiccondition.ConditionCharacterArrange)(this)).CheckWatching = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 6:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 10 : 12);
						continue;
					case 12:
						((Cfg.Logiccondition.ConditionCharacterArrange)(this)).ScheduleType = (Cfg.Cultivation.ECharacterScheduleType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 5:
						if (num2 == (uint)(40))
						{
							num = 11;
							continue;
						}
						goto IL_00a8;
					case 13:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						{
							num = ((num2 <= (uint)18) ? 2 : 6);
							continue;
						}
						IL_00f5:
						num = 9;
						continue;
						IL_00a8:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
