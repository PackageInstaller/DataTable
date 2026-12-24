namespace Cfg.Commoneffect
{
	public sealed class DateDay : IMessage<DateDay>, IMessage, IEquatable<DateDay>, IDeepCloneable<DateDay>, IBufferMessage
	{
		private static readonly MessageParser<DateDay> _parser = new MessageParser<DateDay>(() => new DateDay());

		private UnknownFieldSet _unknownFields;

		public const int InviteLogicIDFieldNumber = 1;

		private int inviteLogicID_;

		public const int PigeonLogicIDFieldNumber = 2;

		private int pigeonLogicID_;

		public const int DateLogicIDFieldNumber = 3;

		private int dateLogicID_;

		public const int DatePressureFieldNumber = 4;

		private int datePressure_;

		public const int PigeonStatusIdFieldNumber = 5;

		private int pigeonStatusId_;

		public const int SkipScheduleIdFieldNumber = 6;

		private static readonly FieldCodec<int> _repeated_skipScheduleId_codec = FieldCodec.ForInt32(((uint)(50)));

		private readonly RepeatedField<int> skipScheduleId_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<DateDay> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[62];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.DateDay.Descriptor;

		[DebuggerNonUserCode]
		public int InviteLogicID
		{
			get
			{
				return inviteLogicID_;
			}
			set
			{
				inviteLogicID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int PigeonLogicID
		{
			get
			{
				return pigeonLogicID_;
			}
			set
			{
				pigeonLogicID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DateLogicID
		{
			get
			{
				return dateLogicID_;
			}
			set
			{
				dateLogicID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DatePressure
		{
			get
			{
				return datePressure_;
			}
			set
			{
				datePressure_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int PigeonStatusId
		{
			get
			{
				return pigeonStatusId_;
			}
			set
			{
				pigeonStatusId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> SkipScheduleId => skipScheduleId_;

		[DebuggerNonUserCode]
		public DateDay()
		{
		}

		[DebuggerNonUserCode]
		public DateDay(DateDay other)
			: this()
		{
			inviteLogicID_ = other.inviteLogicID_;
			pigeonLogicID_ = other.pigeonLogicID_;
			dateLogicID_ = other.dateLogicID_;
			datePressure_ = other.datePressure_;
			pigeonStatusId_ = other.pigeonStatusId_;
			skipScheduleId_ = ((RepeatedField<int>)(other.skipScheduleId_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public DateDay Clone()
		{
			return new DateDay(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.DateDay)(this)).Equals((Cfg.Commoneffect.DateDay)(other as DateDay));
		}

		[DebuggerNonUserCode]
		public bool Equals(DateDay other)
		{
			int num = ((other == null) ? 7 : 6);
			while (true)
			{
				switch (num)
				{
				case 13:
					num = ((!((RepeatedField<int>)(skipScheduleId_)).Equals((RepeatedField<int>)(other.skipScheduleId_))) ? 10 : 8);
					break;
				case 15:
					return (byte)(0) != 0;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(0) != 0;
				case 5:
					num = ((((Cfg.Commoneffect.DateDay)(this)).PigeonStatusId == ((Cfg.Commoneffect.DateDay)(other)).PigeonStatusId) ? 13 : 15);
					break;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					num = ((((Cfg.Commoneffect.DateDay)(this)).PigeonLogicID != ((Cfg.Commoneffect.DateDay)(other)).PigeonLogicID) ? 9 : 14);
					break;
				case 11:
					num = ((((Cfg.Commoneffect.DateDay)(this)).DatePressure != ((Cfg.Commoneffect.DateDay)(other)).DatePressure) ? 1 : 5);
					break;
				case 10:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 12:
					num = ((((Cfg.Commoneffect.DateDay)(this)).InviteLogicID == ((Cfg.Commoneffect.DateDay)(other)).InviteLogicID) ? 2 : 0);
					break;
				case 14:
					num = ((((Cfg.Commoneffect.DateDay)(this)).DateLogicID != ((Cfg.Commoneffect.DateDay)(other)).DateLogicID) ? 3 : 11);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((other != this) ? 12 : 4);
					break;
				case 8:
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
				case 0:
					num2 ^= ((Cfg.Commoneffect.DateDay)(this)).PigeonLogicID.GetHashCode();
					goto IL_0105;
				case 11:
					num2 ^= ((Cfg.Commoneffect.DateDay)(this)).DatePressure.GetHashCode();
					goto IL_0171;
				case 5:
					if (((Cfg.Commoneffect.DateDay)(this)).DatePressure != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0171;
				case 10:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.DateDay)(this)).DateLogicID.GetHashCode()));
					goto IL_0095;
				case 3:
					if (((Cfg.Commoneffect.DateDay)(this)).PigeonStatusId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_005c;
				case 8:
					if (((Cfg.Commoneffect.DateDay)(this)).DateLogicID != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0095;
				default:
					num2 = 1;
					if (((Cfg.Commoneffect.DateDay)(this)).InviteLogicID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00a0;
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.DateDay)(this)).PigeonStatusId.GetHashCode()));
					goto IL_005c;
				case 6:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 9:
					num2 ^= skipScheduleId_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 7:
					if (((Cfg.Commoneffect.DateDay)(this)).PigeonLogicID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0105;
				case 4:
					{
						num2 ^= ((Cfg.Commoneffect.DateDay)(this)).InviteLogicID.GetHashCode();
						goto IL_00a0;
					}
					IL_0105:
					num = 8;
					continue;
					IL_00a0:
					num = 7;
					continue;
					IL_0171:
					num = 3;
					continue;
					IL_005c:
					num = 9;
					continue;
					IL_0095:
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
						goto __obf_state_1141_default;
			__obf_state_1141_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.DateDay)(this)).InviteLogicID));
				goto IL_0196;
			__obf_state_1141_default:
				if (((Cfg.Commoneffect.DateDay)(this)).InviteLogicID != 0)
				{
					goto __obf_state_1141_8;
				}
				goto IL_0196;
			__obf_state_1141_2:
				((RepeatedField<int>)(skipScheduleId_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_skipScheduleId_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_1141_11;
				}
				return;
			__obf_state_1141_3:
				if (((Cfg.Commoneffect.DateDay)(this)).PigeonStatusId != 0)
				{
					goto __obf_state_1141_5;
				}
				goto IL_0081;
			__obf_state_1141_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.DateDay)(this)).DatePressure));
				goto IL_014b;
			__obf_state_1141_11:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1141_7:
				if (((Cfg.Commoneffect.DateDay)(this)).PigeonLogicID != 0)
				{
					goto __obf_state_1141_6;
				}
				goto IL_0114;
			__obf_state_1141_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.DateDay)(this)).PigeonStatusId));
				goto IL_0081;
			__obf_state_1141_4:
				if (((Cfg.Commoneffect.DateDay)(this)).DateLogicID != 0)
				{
					goto __obf_state_1141_10;
				}
				goto IL_00ac;
			__obf_state_1141_0:
				if (((Cfg.Commoneffect.DateDay)(this)).DatePressure != 0)
				{
					goto __obf_state_1141_9;
				}
				goto IL_014b;
			__obf_state_1141_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.DateDay)(this)).PigeonLogicID));
				goto IL_0114;
			__obf_state_1141_10:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.DateDay)(this)).DateLogicID));
					goto IL_00ac;
				}
			IL_00ac:
				goto __obf_state_1141_0;
			IL_0114:
				goto __obf_state_1141_4;
			IL_014b:
				goto __obf_state_1141_3;
			IL_0196:
				goto __obf_state_1141_7;
			IL_0081:
				goto __obf_state_1141_2;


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
				case 9:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.DateDay)(this)).PigeonStatusId));
					goto IL_008a;
				case 10:
					if (((Cfg.Commoneffect.DateDay)(this)).DatePressure != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00de;
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.DateDay)(this)).DatePressure))));
					goto IL_00de;
				case 6:
					if (((Cfg.Commoneffect.DateDay)(this)).DateLogicID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0051;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.DateDay)(this)).InviteLogicID))))));
					goto IL_00a4;
				case 7:
					num2 += ((RepeatedField<int>)(skipScheduleId_)).CalculateSize((FieldCodec<int>)(_repeated_skipScheduleId_codec));
					if (_unknownFields != null)
					{
						num = 11;
						continue;
					}
					break;
				case 5:
					if (((Cfg.Commoneffect.DateDay)(this)).PigeonLogicID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00fe;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Commoneffect.DateDay)(this)).InviteLogicID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00a4;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.DateDay)(this)).PigeonLogicID));
					goto IL_00fe;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.DateDay)(this)).DateLogicID))))));
					goto IL_0051;
				case 8:
					if (((Cfg.Commoneffect.DateDay)(this)).PigeonStatusId != 0)
					{
						num = 9;
						continue;
					}
					goto IL_008a;
				case 11:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_008a:
					num = 7;
					continue;
					IL_00fe:
					num = 6;
					continue;
					IL_00de:
					num = 8;
					continue;
					IL_00a4:
					num = 5;
					continue;
					IL_0051:
					num = 10;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(DateDay other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1142_default;
			__obf_state_1142_2:
				((Cfg.Commoneffect.DateDay)(this)).DateLogicID = (((Cfg.Commoneffect.DateDay)(other)).DateLogicID);
				goto IL_00ba;
			__obf_state_1142_3:
				if (((Cfg.Commoneffect.DateDay)(other)).PigeonLogicID != 0)
				{
					goto __obf_state_1142_9;
				}
				goto IL_0042;
			__obf_state_1142_4:
				if (((Cfg.Commoneffect.DateDay)(other)).DateLogicID != 0)
				{
					goto __obf_state_1142_2;
				}
				goto IL_00ba;
			__obf_state_1142_1:
				((Cfg.Commoneffect.DateDay)(this)).InviteLogicID = (((Cfg.Commoneffect.DateDay)(other)).InviteLogicID);
				goto IL_011b;
			__obf_state_1142_9:
				((Cfg.Commoneffect.DateDay)(this)).PigeonLogicID = (((Cfg.Commoneffect.DateDay)(other)).PigeonLogicID);
				goto IL_0042;
			__obf_state_1142_default:
				if (((Cfg.Commoneffect.DateDay)(other)).InviteLogicID != 0)
				{
					goto __obf_state_1142_1;
				}
				goto IL_011b;
			__obf_state_1142_5:
				if (((Cfg.Commoneffect.DateDay)(other)).PigeonStatusId != 0)
				{
					goto __obf_state_1142_7;
				}
				goto IL_00a4;
			__obf_state_1142_10:
				if (((Cfg.Commoneffect.DateDay)(other)).DatePressure != 0)
				{
					goto __obf_state_1142_0;
				}
				goto IL_013c;
			__obf_state_1142_0:
				((Cfg.Commoneffect.DateDay)(this)).DatePressure = (((Cfg.Commoneffect.DateDay)(other)).DatePressure);
				goto IL_013c;
			__obf_state_1142_7:
				((Cfg.Commoneffect.DateDay)(this)).PigeonStatusId = (((Cfg.Commoneffect.DateDay)(other)).PigeonStatusId);
				goto IL_00a4;
			__obf_state_1142_6:
				{
					((RepeatedField<int>)(skipScheduleId_)).Add((IEnumerable<int>)(other.skipScheduleId_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_013c:
				goto __obf_state_1142_5;
			IL_00ba:
				goto __obf_state_1142_10;
			IL_00a4:
				goto __obf_state_1142_6;
			IL_0042:
				goto __obf_state_1142_4;
			IL_011b:
				goto __obf_state_1142_3;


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
				int num = 11;
				while (true)
				{
					switch (num)
					{
					case 10:
						((Cfg.Commoneffect.DateDay)(this)).InviteLogicID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						((Cfg.Commoneffect.DateDay)(this)).PigeonStatusId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						num = ((num2 <= (uint)(40)) ? 13 : 7);
						continue;
					case 16:
						num = ((num2 != (uint)16) ? 0 : 12);
						continue;
					case 14:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 13:
						num = ((num2 == (uint)32) ? 2 : 9);
						continue;
					case 11:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 8;
						continue;
					case 5:
						if (num2 != (uint)(50))
						{
							goto IL_005a;
						}
						goto IL_0245;
					case 9:
						if (num2 == (uint)(40))
						{
							num = 6;
							continue;
						}
						goto IL_005a;
					case 2:
						((Cfg.Commoneffect.DateDay)(this)).DatePressure = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((RepeatedField<int>)(skipScheduleId_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_skipScheduleId_codec));
						break;
					case 7:
						if (num2 != (uint)(2107430259 ^ 0x7D9CD543))
						{
							num = 5;
							continue;
						}
						goto IL_0245;
					case 15:
						num = ((num2 != (uint)8) ? 16 : 10);
						continue;
					case 4:
						((Cfg.Commoneffect.DateDay)(this)).DateLogicID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						if (num2 != (uint)(24))
						{
							goto IL_005a;
						}
						num = 4;
						continue;
					default:
						num = ((num2 > (uint)(24)) ? 1 : 15);
						continue;
					case 12:
						{
							((Cfg.Commoneffect.DateDay)(this)).PigeonLogicID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_005a:
						num = 14;
						continue;
						IL_0245:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
