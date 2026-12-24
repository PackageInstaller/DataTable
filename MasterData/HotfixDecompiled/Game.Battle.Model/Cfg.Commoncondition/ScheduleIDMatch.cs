namespace Cfg.Commoncondition
{
	public sealed class ScheduleIDMatch : IMessage<ScheduleIDMatch>, IMessage, IEquatable<ScheduleIDMatch>, IDeepCloneable<ScheduleIDMatch>, IBufferMessage
	{
		private static readonly MessageParser<ScheduleIDMatch> _parser = new MessageParser<ScheduleIDMatch>(() => new ScheduleIDMatch());

		private UnknownFieldSet _unknownFields;

		public const int ScheduleIDListFieldNumber = 1;

		private static readonly FieldCodec<int> _repeated_scheduleIDList_codec = FieldCodec.ForInt32(((uint)(10)));

		private readonly RepeatedField<int> scheduleIDList_ = new RepeatedField<int>();

		public const int IsBlackListFieldNumber = 2;

		private int isBlackList_;

		[DebuggerNonUserCode]
		public static MessageParser<ScheduleIDMatch> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[57];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.ScheduleIDMatch.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<int> ScheduleIDList => scheduleIDList_;

		[DebuggerNonUserCode]
		public int IsBlackList
		{
			get
			{
				return isBlackList_;
			}
			set
			{
				isBlackList_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ScheduleIDMatch()
		{
		}

		[DebuggerNonUserCode]
		public ScheduleIDMatch(ScheduleIDMatch other)
			: this()
		{
			scheduleIDList_ = ((RepeatedField<int>)(other.scheduleIDList_)).Clone();
			isBlackList_ = other.isBlackList_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ScheduleIDMatch Clone()
		{
			return new ScheduleIDMatch(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.ScheduleIDMatch)(this)).Equals((Cfg.Commoncondition.ScheduleIDMatch)(other as ScheduleIDMatch));
		}

		[DebuggerNonUserCode]
		public bool Equals(ScheduleIDMatch other)
		{
			int num = ((other != null) ? 5 : 6);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 4:
					return (byte)(1) != 0;
				case 5:
					num = ((other == this) ? 4 : 2);
					break;
				case 0:
					num = ((((Cfg.Commoncondition.ScheduleIDMatch)(this)).IsBlackList != ((Cfg.Commoncondition.ScheduleIDMatch)(other)).IsBlackList) ? 7 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((!((RepeatedField<int>)(scheduleIDList_)).Equals((RepeatedField<int>)(other.scheduleIDList_))) ? 3 : 0);
					break;
				case 1:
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
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 1;
					num2 ^= scheduleIDList_.GetHashCode();
					if (((Cfg.Commoncondition.ScheduleIDMatch)(this)).IsBlackList != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0097;
				case 3:
					{
						num2 ^= ((Cfg.Commoncondition.ScheduleIDMatch)(this)).IsBlackList.GetHashCode();
						goto IL_0097;
					}
					IL_0097:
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
						goto __obf_state_1273_default;
			__obf_state_1273_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.ScheduleIDMatch)(this)).IsBlackList));
				goto IL_00a6;
			__obf_state_1273_0:
				if (_unknownFields != null)
				{
					goto __obf_state_1273_1;
				}
				return;
			__obf_state_1273_default:
				((RepeatedField<int>)(scheduleIDList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_scheduleIDList_codec));
				if (((Cfg.Commoncondition.ScheduleIDMatch)(this)).IsBlackList != 0)
				{
					goto __obf_state_1273_3;
				}
				goto IL_00a6;
			__obf_state_1273_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_00a6:
				goto __obf_state_1273_0;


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
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.ScheduleIDMatch)(this)).IsBlackList))));
					goto IL_006a;
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						num2 += ((RepeatedField<int>)(scheduleIDList_)).CalculateSize((FieldCodec<int>)(_repeated_scheduleIDList_codec));
						if (((Cfg.Commoncondition.ScheduleIDMatch)(this)).IsBlackList != 0)
						{
							num = 3;
							continue;
						}
						goto IL_006a;
					}
					IL_006a:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ScheduleIDMatch other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1274_default;
			__obf_state_1274_default:
				((RepeatedField<int>)(scheduleIDList_)).Add((IEnumerable<int>)(other.scheduleIDList_));
				if (((Cfg.Commoncondition.ScheduleIDMatch)(other)).IsBlackList != 0)
				{
					goto __obf_state_1274_1;
				}
				goto IL_0067;
			__obf_state_1274_1:
				((Cfg.Commoncondition.ScheduleIDMatch)(this)).IsBlackList = (((Cfg.Commoncondition.ScheduleIDMatch)(other)).IsBlackList);
				goto IL_0067;
			__obf_state_1274_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0067:
				goto __obf_state_1274_2;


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
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 4:
						num = ((num2 == (uint)16) ? 1 : 0);
						continue;
					default:
						if (num2 != (uint)8)
						{
							num = 6;
							continue;
						}
						goto IL_00c6;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((RepeatedField<int>)(scheduleIDList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_scheduleIDList_codec));
						break;
					case 1:
						((Cfg.Commoncondition.ScheduleIDMatch)(this)).IsBlackList = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						{
							if (num2 != (uint)(10))
							{
								num = 4;
								continue;
							}
							goto IL_00c6;
						}
						IL_00c6:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
