namespace Cfg.Commoncondition
{
	public sealed class ScheduleParticipation : IMessage<ScheduleParticipation>, IMessage, IEquatable<ScheduleParticipation>, IDeepCloneable<ScheduleParticipation>, IBufferMessage
	{
		private static readonly MessageParser<ScheduleParticipation> _parser = new MessageParser<ScheduleParticipation>(() => new ScheduleParticipation());

		private UnknownFieldSet _unknownFields;

		public const int ScheduleTypeFieldNumber = 1;

		private global::Cfg.Cultivation.ECharacterScheduleType scheduleType_;

		public const int ScheduleSubTypeFieldNumber = 2;

		private int scheduleSubType_;

		public const int CountFieldNumber = 3;

		private int count_;

		public const int RequirePerfectFieldNumber = 4;

		private int requirePerfect_;

		public const int RequireJoinFieldNumber = 5;

		private int requireJoin_;

		public const int CompareLastScheduleFieldNumber = 6;

		private EScheduleParticipationCompareLastSchedule compareLastSchedule_;

		public const int WatchScopeFieldNumber = 7;

		private int watchScope_;

		[DebuggerNonUserCode]
		public static MessageParser<ScheduleParticipation> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[38];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.ScheduleParticipation.Descriptor;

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
		public int Count
		{
			get
			{
				return count_;
			}
			set
			{
				count_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RequirePerfect
		{
			get
			{
				return requirePerfect_;
			}
			set
			{
				requirePerfect_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RequireJoin
		{
			get
			{
				return requireJoin_;
			}
			set
			{
				requireJoin_ = value;
			}
		}

		[DebuggerNonUserCode]
		public EScheduleParticipationCompareLastSchedule CompareLastSchedule
		{
			get
			{
				return compareLastSchedule_;
			}
			set
			{
				compareLastSchedule_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int WatchScope
		{
			get
			{
				return watchScope_;
			}
			set
			{
				watchScope_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ScheduleParticipation()
		{
		}

		[DebuggerNonUserCode]
		public ScheduleParticipation(ScheduleParticipation other)
			: this()
		{
			scheduleType_ = other.scheduleType_;
			scheduleSubType_ = other.scheduleSubType_;
			count_ = other.count_;
			requirePerfect_ = other.requirePerfect_;
			requireJoin_ = other.requireJoin_;
			compareLastSchedule_ = other.compareLastSchedule_;
			watchScope_ = other.watchScope_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ScheduleParticipation Clone()
		{
			return new ScheduleParticipation(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.ScheduleParticipation)(this)).Equals((Cfg.Commoncondition.ScheduleParticipation)(other as ScheduleParticipation));
		}

		[DebuggerNonUserCode]
		public bool Equals(ScheduleParticipation other)
		{
			int num = ((other != null) ? 11 : 8);
			while (true)
			{
				switch (num)
				{
				case 11:
					num = ((other == this) ? 16 : 5);
					break;
				case 15:
					return (byte)(0) != 0;
				case 1:
					num = ((((Cfg.Commoncondition.ScheduleParticipation)(this)).RequireJoin != ((Cfg.Commoncondition.ScheduleParticipation)(other)).RequireJoin) ? 4 : 10);
					break;
				case 16:
					return (byte)(1) != 0;
				case 14:
					num = ((((Cfg.Commoncondition.ScheduleParticipation)(this)).WatchScope == ((Cfg.Commoncondition.ScheduleParticipation)(other)).WatchScope) ? 12 : 15);
					break;
				case 3:
					return (byte)(0) != 0;
				case 13:
					return (byte)(0) != 0;
				case 2:
					num = ((((Cfg.Commoncondition.ScheduleParticipation)(this)).Count != ((Cfg.Commoncondition.ScheduleParticipation)(other)).Count) ? 13 : 9);
					break;
				case 4:
					return (byte)(0) != 0;
				case 5:
					num = ((((Cfg.Commoncondition.ScheduleParticipation)(this)).ScheduleType != ((Cfg.Commoncondition.ScheduleParticipation)(other)).ScheduleType) ? 7 : 17);
					break;
				case 6:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 10:
					num = ((((Cfg.Commoncondition.ScheduleParticipation)(this)).CompareLastSchedule != ((Cfg.Commoncondition.ScheduleParticipation)(other)).CompareLastSchedule) ? 3 : 14);
					break;
				case 7:
					return (byte)(0) != 0;
				case 9:
					num = ((((Cfg.Commoncondition.ScheduleParticipation)(this)).RequirePerfect == ((Cfg.Commoncondition.ScheduleParticipation)(other)).RequirePerfect) ? 1 : 6);
					break;
				case 17:
					num = ((((Cfg.Commoncondition.ScheduleParticipation)(this)).ScheduleSubType != ((Cfg.Commoncondition.ScheduleParticipation)(other)).ScheduleSubType) ? 0 : 2);
					break;
				case 12:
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
				case 2:
					num2 ^= ((Cfg.Commoncondition.ScheduleParticipation)(this)).Count.GetHashCode();
					goto IL_01e6;
				case 12:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.ScheduleParticipation)(this)).CompareLastSchedule.GetHashCode()));
					goto IL_0255;
				case 15:
					num2 ^= ((Cfg.Commoncondition.ScheduleParticipation)(this)).ScheduleSubType.GetHashCode();
					goto IL_026b;
				case 7:
					num2 ^= ((Cfg.Commoncondition.ScheduleParticipation)(this)).RequireJoin.GetHashCode();
					goto IL_01f2;
				case 6:
					if (((Cfg.Commoncondition.ScheduleParticipation)(this)).CompareLastSchedule != EScheduleParticipationCompareLastSchedule.DontCare)
					{
						num = 12;
						continue;
					}
					goto IL_0255;
				case 4:
					num2 ^= ((Cfg.Commoncondition.ScheduleParticipation)(this)).ScheduleType.GetHashCode();
					goto IL_01da;
				case 5:
					num2 ^= ((Cfg.Commoncondition.ScheduleParticipation)(this)).WatchScope.GetHashCode();
					goto IL_015e;
				case 10:
					if (((Cfg.Commoncondition.ScheduleParticipation)(this)).Count != 0)
					{
						num = 2;
						continue;
					}
					goto IL_01e6;
				case 14:
					if (((Cfg.Commoncondition.ScheduleParticipation)(this)).RequireJoin != 0)
					{
						num = 7;
						continue;
					}
					goto IL_01f2;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Commoncondition.ScheduleParticipation)(this)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
					{
						num = 4;
						continue;
					}
					goto IL_01da;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 9:
					num2 ^= ((Cfg.Commoncondition.ScheduleParticipation)(this)).RequirePerfect.GetHashCode();
					goto IL_0053;
				case 11:
					if (((Cfg.Commoncondition.ScheduleParticipation)(this)).RequirePerfect != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0053;
				case 13:
					if (((Cfg.Commoncondition.ScheduleParticipation)(this)).ScheduleSubType != 0)
					{
						num = 15;
						continue;
					}
					goto IL_026b;
				case 8:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					{
						if (((Cfg.Commoncondition.ScheduleParticipation)(this)).WatchScope != 0)
						{
							num = 5;
							continue;
						}
						goto IL_015e;
					}
					IL_01f2:
					num = 6;
					continue;
					IL_026b:
					num = 10;
					continue;
					IL_0053:
					num = 14;
					continue;
					IL_0255:
					num = 1;
					continue;
					IL_015e:
					num = 8;
					continue;
					IL_01da:
					num = 13;
					continue;
					IL_01e6:
					num = 11;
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
						goto __obf_state_1246_default;
			__obf_state_1246_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1246_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.ScheduleParticipation)(this)).RequirePerfect));
				goto IL_017c;
			__obf_state_1246_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.ScheduleParticipation)(this)).Count));
				goto IL_01b5;
			__obf_state_1246_13:
				if (((Cfg.Commoncondition.ScheduleParticipation)(this)).ScheduleSubType != 0)
				{
					goto __obf_state_1246_15;
				}
				goto IL_0145;
			__obf_state_1246_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoncondition.ScheduleParticipation)(this)).ScheduleType));
				goto IL_0298;
			__obf_state_1246_11:
				if (((Cfg.Commoncondition.ScheduleParticipation)(this)).CompareLastSchedule != EScheduleParticipationCompareLastSchedule.DontCare)
				{
					goto __obf_state_1246_10;
				}
				goto IL_028d;
			__obf_state_1246_14:
				if (((Cfg.Commoncondition.ScheduleParticipation)(this)).RequireJoin != 0)
				{
					goto __obf_state_1246_6;
				}
				goto IL_0166;
			__obf_state_1246_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.ScheduleParticipation)(this)).RequireJoin));
				goto IL_0166;
			__obf_state_1246_1:
				if (((Cfg.Commoncondition.ScheduleParticipation)(this)).RequirePerfect != 0)
				{
					goto __obf_state_1246_7;
				}
				goto IL_017c;
			__obf_state_1246_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.ScheduleParticipation)(this)).ScheduleSubType));
				goto IL_0145;
			__obf_state_1246_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.ScheduleParticipation)(this)).WatchScope));
				goto IL_00cb;
			__obf_state_1246_5:
				if (_unknownFields != null)
				{
					goto __obf_state_1246_0;
				}
				return;
			__obf_state_1246_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((2107430259), (2107430211)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoncondition.ScheduleParticipation)(this)).CompareLastSchedule));
				goto IL_028d;
			__obf_state_1246_12:
				if (((Cfg.Commoncondition.ScheduleParticipation)(this)).WatchScope != 0)
				{
					goto __obf_state_1246_2;
				}
				goto IL_00cb;
			__obf_state_1246_default:
				if (((Cfg.Commoncondition.ScheduleParticipation)(this)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
				{
					goto __obf_state_1246_4;
				}
				goto IL_0298;
			__obf_state_1246_8:
				{
					if (((Cfg.Commoncondition.ScheduleParticipation)(this)).Count != 0)
					{
						goto __obf_state_1246_9;
					}
					goto IL_01b5;
				}
			IL_0145:
				goto __obf_state_1246_8;
			IL_00cb:
				goto __obf_state_1246_5;
			IL_01b5:
				goto __obf_state_1246_1;
			IL_0166:
				goto __obf_state_1246_11;
			IL_017c:
				goto __obf_state_1246_14;
			IL_028d:
				goto __obf_state_1246_12;
			IL_0298:
				goto __obf_state_1246_13;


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
				case 2:
					if (((Cfg.Commoncondition.ScheduleParticipation)(this)).RequireJoin != 0)
					{
						num = 12;
						continue;
					}
					goto IL_017c;
				case 6:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoncondition.ScheduleParticipation)(this)).CompareLastSchedule))));
					goto IL_0292;
				case 12:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.ScheduleParticipation)(this)).RequireJoin));
					goto IL_017c;
				case 13:
					if (((Cfg.Commoncondition.ScheduleParticipation)(this)).CompareLastSchedule != EScheduleParticipationCompareLastSchedule.DontCare)
					{
						num = 6;
						continue;
					}
					goto IL_0292;
				case 5:
					if (((Cfg.Commoncondition.ScheduleParticipation)(this)).Count != 0)
					{
						num = 14;
						continue;
					}
					goto IL_00db;
				default:
					num2 = 0;
					if (((Cfg.Commoncondition.ScheduleParticipation)(this)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
					{
						num = 4;
						continue;
					}
					goto IL_01ca;
				case 9:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.ScheduleParticipation)(this)).RequirePerfect))));
					goto IL_02b2;
				case 0:
					if (((Cfg.Commoncondition.ScheduleParticipation)(this)).WatchScope != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0066;
				case 10:
					if (_unknownFields != null)
					{
						num = 15;
						continue;
					}
					break;
				case 15:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 11:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.ScheduleParticipation)(this)).WatchScope));
					goto IL_0066;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoncondition.ScheduleParticipation)(this)).ScheduleType));
					goto IL_01ca;
				case 14:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.ScheduleParticipation)(this)).Count))));
					goto IL_00db;
				case 1:
					if (((Cfg.Commoncondition.ScheduleParticipation)(this)).ScheduleSubType != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0203;
				case 7:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.ScheduleParticipation)(this)).ScheduleSubType))));
					goto IL_0203;
				case 8:
					{
						if (((Cfg.Commoncondition.ScheduleParticipation)(this)).RequirePerfect != 0)
						{
							num = 9;
							continue;
						}
						goto IL_02b2;
					}
					IL_017c:
					num = 13;
					continue;
					IL_0203:
					num = 5;
					continue;
					IL_0066:
					num = 10;
					continue;
					IL_02b2:
					num = 2;
					continue;
					IL_0292:
					num = 0;
					continue;
					IL_01ca:
					num = 1;
					continue;
					IL_00db:
					num = 8;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ScheduleParticipation other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1247_default;
			__obf_state_1247_7:
				((Cfg.Commoncondition.ScheduleParticipation)(this)).WatchScope = (((Cfg.Commoncondition.ScheduleParticipation)(other)).WatchScope);
				goto IL_007f;
			__obf_state_1247_default:
				if (((Cfg.Commoncondition.ScheduleParticipation)(other)).ScheduleType != global::Cfg.Cultivation.ECharacterScheduleType.EmptyPlaceholder)
				{
					goto __obf_state_1247_13;
				}
				goto IL_006f;
			__obf_state_1247_1:
				if (((Cfg.Commoncondition.ScheduleParticipation)(other)).CompareLastSchedule != EScheduleParticipationCompareLastSchedule.DontCare)
				{
					goto __obf_state_1247_2;
				}
				goto IL_01e2;
			__obf_state_1247_2:
				((Cfg.Commoncondition.ScheduleParticipation)(this)).CompareLastSchedule = (Cfg.Commoncondition.EScheduleParticipationCompareLastSchedule)((int)((Cfg.Commoncondition.ScheduleParticipation)(other)).CompareLastSchedule);
				goto IL_01e2;
			__obf_state_1247_0:
				((Cfg.Commoncondition.ScheduleParticipation)(this)).Count = (((Cfg.Commoncondition.ScheduleParticipation)(other)).Count);
				goto IL_0077;
			__obf_state_1247_12:
				if (((Cfg.Commoncondition.ScheduleParticipation)(other)).RequirePerfect != 0)
				{
					goto __obf_state_1247_5;
				}
				goto IL_01d7;
			__obf_state_1247_14:
				((Cfg.Commoncondition.ScheduleParticipation)(this)).RequireJoin = (((Cfg.Commoncondition.ScheduleParticipation)(other)).RequireJoin);
				goto IL_0172;
			__obf_state_1247_13:
				((Cfg.Commoncondition.ScheduleParticipation)(this)).ScheduleType = (Cfg.Cultivation.ECharacterScheduleType)((int)((Cfg.Commoncondition.ScheduleParticipation)(other)).ScheduleType);
				goto IL_006f;
			__obf_state_1247_10:
				((Cfg.Commoncondition.ScheduleParticipation)(this)).ScheduleSubType = (((Cfg.Commoncondition.ScheduleParticipation)(other)).ScheduleSubType);
				goto IL_01c1;
			__obf_state_1247_4:
				if (((Cfg.Commoncondition.ScheduleParticipation)(other)).ScheduleSubType != 0)
				{
					goto __obf_state_1247_10;
				}
				goto IL_01c1;
			__obf_state_1247_5:
				((Cfg.Commoncondition.ScheduleParticipation)(this)).RequirePerfect = (((Cfg.Commoncondition.ScheduleParticipation)(other)).RequirePerfect);
				goto IL_01d7;
			__obf_state_1247_11:
				if (((Cfg.Commoncondition.ScheduleParticipation)(other)).WatchScope != 0)
				{
					goto __obf_state_1247_7;
				}
				goto IL_007f;
			__obf_state_1247_9:
				if (((Cfg.Commoncondition.ScheduleParticipation)(other)).Count != 0)
				{
					goto __obf_state_1247_0;
				}
				goto IL_0077;
			__obf_state_1247_6:
				if (((Cfg.Commoncondition.ScheduleParticipation)(other)).RequireJoin != 0)
				{
					goto __obf_state_1247_14;
				}
				goto IL_0172;
			__obf_state_1247_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_01e2:
				goto __obf_state_1247_11;
			IL_007f:
				goto __obf_state_1247_3;
			IL_01c1:
				goto __obf_state_1247_9;
			IL_0172:
				goto __obf_state_1247_1;
			IL_006f:
				goto __obf_state_1247_4;
			IL_01d7:
				goto __obf_state_1247_6;
			IL_0077:
				goto __obf_state_1247_12;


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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 14:
						num = ((num2 != (uint)8) ? 8 : 13);
						continue;
					case 3:
						if (num2 != (uint)(40))
						{
							goto IL_0286;
						}
						num = 15;
						continue;
					case 1:
						((Cfg.Commoncondition.ScheduleParticipation)(this)).ScheduleSubType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						num = ((num2 == (uint)32) ? 0 : 3);
						continue;
					case 13:
						((Cfg.Commoncondition.ScheduleParticipation)(this)).ScheduleType = (Cfg.Cultivation.ECharacterScheduleType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 9;
						continue;
					case 7:
						num = ((num2 == (uint)(2107430259 ^ 0x7D9CD543)) ? 10 : 4);
						continue;
					case 17:
						if (num2 == (uint)(24))
						{
							num = 16;
							continue;
						}
						goto IL_0286;
					default:
						num = ((num2 <= (uint)(24)) ? 14 : 12);
						continue;
					case 0:
						((Cfg.Commoncondition.ScheduleParticipation)(this)).RequirePerfect = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						num = ((num2 == (uint)16) ? 1 : 17);
						continue;
					case 6:
						((Cfg.Commoncondition.ScheduleParticipation)(this)).WatchScope = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						if (num2 == (uint)56)
						{
							num = 6;
							continue;
						}
						goto IL_0286;
					case 16:
						((Cfg.Commoncondition.ScheduleParticipation)(this)).Count = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						((Cfg.Commoncondition.ScheduleParticipation)(this)).CompareLastSchedule = (Cfg.Commoncondition.EScheduleParticipationCompareLastSchedule)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 15:
						((Cfg.Commoncondition.ScheduleParticipation)(this)).RequireJoin = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						{
							num = ((num2 > (uint)(40)) ? 7 : 11);
							continue;
						}
						IL_0286:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
