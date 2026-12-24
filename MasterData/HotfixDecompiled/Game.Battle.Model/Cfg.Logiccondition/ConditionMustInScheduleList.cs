namespace Cfg.Logiccondition
{
	public sealed class ConditionMustInScheduleList : IMessage<ConditionMustInScheduleList>, IMessage, IEquatable<ConditionMustInScheduleList>, IDeepCloneable<ConditionMustInScheduleList>, IBufferMessage
	{
		private static readonly MessageParser<ConditionMustInScheduleList> _parser = new MessageParser<ConditionMustInScheduleList>(() => new ConditionMustInScheduleList());

		private UnknownFieldSet _unknownFields;

		public const int MustInListFieldNumber = 1;

		private bool mustInList_;

		public const int ScheduleIdListFieldNumber = 2;

		private static readonly FieldCodec<int> _repeated_scheduleIdList_codec = FieldCodec.ForInt32(((uint)18));

		private readonly RepeatedField<int> scheduleIdList_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<ConditionMustInScheduleList> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgLogicconditionReflection.Descriptor)).MessageTypes[20];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Logiccondition.ConditionMustInScheduleList.Descriptor;

		[DebuggerNonUserCode]
		public bool MustInList
		{
			get
			{
				return mustInList_;
			}
			set
			{
				mustInList_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> ScheduleIdList => scheduleIdList_;

		[DebuggerNonUserCode]
		public ConditionMustInScheduleList()
		{
		}

		[DebuggerNonUserCode]
		public ConditionMustInScheduleList(ConditionMustInScheduleList other)
			: this()
		{
			mustInList_ = other.mustInList_;
			scheduleIdList_ = ((RepeatedField<int>)(other.scheduleIdList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ConditionMustInScheduleList Clone()
		{
			return new ConditionMustInScheduleList(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Logiccondition.ConditionMustInScheduleList)(this)).Equals((Cfg.Logiccondition.ConditionMustInScheduleList)(other as ConditionMustInScheduleList));
		}

		[DebuggerNonUserCode]
		public bool Equals(ConditionMustInScheduleList other)
		{
			int num = ((other == null) ? 0 : 2);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((((Cfg.Logiccondition.ConditionMustInScheduleList)(this)).MustInList != ((Cfg.Logiccondition.ConditionMustInScheduleList)(other)).MustInList) ? 5 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(0) != 0;
				case 1:
					num = (((RepeatedField<int>)(scheduleIdList_)).Equals((RepeatedField<int>)(other.scheduleIdList_)) ? 7 : 4);
					break;
				case 6:
					return (byte)(1) != 0;
				case 5:
					return (byte)(0) != 0;
				case 2:
					num = ((other != this) ? 3 : 6);
					break;
				case 7:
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
				case 3:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					if (((Cfg.Logiccondition.ConditionMustInScheduleList)(this)).MustInList)
					{
						num = 1;
						continue;
					}
					goto IL_008a;
				case 1:
					num2 ^= ((Cfg.Logiccondition.ConditionMustInScheduleList)(this)).MustInList.GetHashCode();
					goto IL_008a;
				case 0:
					{
						num2 ^= scheduleIdList_.GetHashCode();
						if (_unknownFields != null)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_008a:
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
						goto __obf_state_765_default;
			__obf_state_765_1:
				((RepeatedField<int>)(scheduleIdList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_scheduleIdList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_765_3;
				}
				return;
			__obf_state_765_default:
				if (((Cfg.Logiccondition.ConditionMustInScheduleList)(this)).MustInList)
				{
					goto __obf_state_765_2;
				}
				goto IL_0055;
			__obf_state_765_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Logiccondition.ConditionMustInScheduleList)(this)).MustInList ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0055;
			__obf_state_765_3:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0055:
				goto __obf_state_765_1;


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
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 2:
					num2 += ((RepeatedField<int>)(scheduleIdList_)).CalculateSize((FieldCodec<int>)(_repeated_scheduleIdList_codec));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 += 2;
					goto IL_009f;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((Cfg.Logiccondition.ConditionMustInScheduleList)(this)).MustInList)
						{
							num = 1;
							continue;
						}
						goto IL_009f;
					}
					IL_009f:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ConditionMustInScheduleList other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_766_default;
			__obf_state_766_default:
				if (((Cfg.Logiccondition.ConditionMustInScheduleList)(other)).MustInList)
				{
					goto __obf_state_766_0;
				}
				goto IL_0038;
			__obf_state_766_0:
				((Cfg.Logiccondition.ConditionMustInScheduleList)(this)).MustInList = ((((Cfg.Logiccondition.ConditionMustInScheduleList)(other)).MustInList ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0038;
			__obf_state_766_1:
				{
					((RepeatedField<int>)(scheduleIdList_)).Add((IEnumerable<int>)(other.scheduleIdList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0038:
				goto __obf_state_766_1;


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
					case 4:
						if (num2 != (uint)16)
						{
							num = 3;
							continue;
						}
						goto IL_0085;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						((RepeatedField<int>)(scheduleIdList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_scheduleIdList_codec));
						break;
					case 3:
						if (num2 != (uint)18)
						{
							num = 2;
							continue;
						}
						goto IL_0085;
					default:
						num = ((num2 != (uint)8) ? 4 : 1);
						continue;
					case 1:
						((Cfg.Logiccondition.ConditionMustInScheduleList)(this)).MustInList = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 5:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 0;
								continue;
							}
							return;
						}
						IL_0085:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}
