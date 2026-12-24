namespace Cfg.Commoncondition
{
	public sealed class CultivationBattleEnd : IMessage<CultivationBattleEnd>, IMessage, IEquatable<CultivationBattleEnd>, IDeepCloneable<CultivationBattleEnd>, IBufferMessage
	{
		private static readonly MessageParser<CultivationBattleEnd> _parser = new MessageParser<CultivationBattleEnd>(() => new CultivationBattleEnd());

		private UnknownFieldSet _unknownFields;

		public const int ScheduleIdFieldNumber = 1;

		private int scheduleId_;

		public const int BattleResultFieldNumber = 2;

		private static readonly FieldCodec<int> _repeated_battleResult_codec = FieldCodec.ForInt32(((uint)18));

		private readonly RepeatedField<int> battleResult_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<CultivationBattleEnd> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[87];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CultivationBattleEnd.Descriptor;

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
		public RepeatedField<int> BattleResult => battleResult_;

		[DebuggerNonUserCode]
		public CultivationBattleEnd()
		{
		}

		[DebuggerNonUserCode]
		public CultivationBattleEnd(CultivationBattleEnd other)
			: this()
		{
			scheduleId_ = other.scheduleId_;
			battleResult_ = ((RepeatedField<int>)(other.battleResult_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CultivationBattleEnd Clone()
		{
			return new CultivationBattleEnd(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CultivationBattleEnd)(this)).Equals((CultivationBattleEnd)(other as CultivationBattleEnd));
		}

		[DebuggerNonUserCode]
		public bool Equals(CultivationBattleEnd other)
		{
			int num = ((other != null) ? 3 : 5);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((((CultivationBattleEnd)(this)).ScheduleId != ((CultivationBattleEnd)(other)).ScheduleId) ? 6 : 7);
					break;
				case 6:
					return (byte)(0) != 0;
				case 7:
					num = ((!((RepeatedField<int>)(battleResult_)).Equals((RepeatedField<int>)(other.battleResult_))) ? 1 : 0);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((other != this) ? 4 : 2);
					break;
				case 1:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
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
				case 1:
					num2 ^= battleResult_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					num2 ^= ((CultivationBattleEnd)(this)).ScheduleId.GetHashCode();
					goto IL_0046;
				default:
					{
						num2 = 1;
						if (((CultivationBattleEnd)(this)).ScheduleId != 0)
						{
							num = 2;
							continue;
						}
						goto IL_0046;
					}
					IL_0046:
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
						goto __obf_state_1318_default;
			__obf_state_1318_default:
				if (((CultivationBattleEnd)(this)).ScheduleId != 0)
				{
					goto __obf_state_1318_1;
				}
				goto IL_009b;
			__obf_state_1318_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1318_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CultivationBattleEnd)(this)).ScheduleId));
				goto IL_009b;
			__obf_state_1318_2:
				{
					((RepeatedField<int>)(battleResult_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_battleResult_codec));
					if (_unknownFields != null)
					{
						goto __obf_state_1318_3;
					}
					return;
				}
			IL_009b:
				goto __obf_state_1318_2;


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
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((CultivationBattleEnd)(this)).ScheduleId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_005a;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CultivationBattleEnd)(this)).ScheduleId));
					goto IL_005a;
				case 2:
					{
						num2 += ((RepeatedField<int>)(battleResult_)).CalculateSize((FieldCodec<int>)(_repeated_battleResult_codec));
						if (_unknownFields != null)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_005a:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CultivationBattleEnd other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1319_default;
			__obf_state_1319_default:
				if (((CultivationBattleEnd)(other)).ScheduleId != 0)
				{
					goto __obf_state_1319_0;
				}
				goto IL_0040;
			__obf_state_1319_0:
				((CultivationBattleEnd)(this)).ScheduleId = (((CultivationBattleEnd)(other)).ScheduleId);
				goto IL_0040;
			__obf_state_1319_2:
				{
					((RepeatedField<int>)(battleResult_)).Add((IEnumerable<int>)(other.battleResult_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0040:
				goto __obf_state_1319_2;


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
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((RepeatedField<int>)(battleResult_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_battleResult_codec));
						break;
					case 1:
						((CultivationBattleEnd)(this)).ScheduleId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 1 : 4);
						continue;
					case 3:
						if (num2 != (uint)18)
						{
							num = 5;
							continue;
						}
						goto IL_0032;
					case 4:
						{
							if (num2 != (uint)16)
							{
								num = 3;
								continue;
							}
							goto IL_0032;
						}
						IL_0032:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
