namespace Cfg.Taskconf
{
	public sealed class TaskCondition_GloryMemoryCircleStoryEnd : IMessage<TaskCondition_GloryMemoryCircleStoryEnd>, IMessage, IEquatable<TaskCondition_GloryMemoryCircleStoryEnd>, IDeepCloneable<TaskCondition_GloryMemoryCircleStoryEnd>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_GloryMemoryCircleStoryEnd> _parser = new MessageParser<TaskCondition_GloryMemoryCircleStoryEnd>(() => new TaskCondition_GloryMemoryCircleStoryEnd());

		private UnknownFieldSet _unknownFields;

		public const int ResultIdListFieldNumber = 1;

		private static readonly FieldCodec<int> _repeated_resultIdList_codec = FieldCodec.ForInt32(((uint)ExprUtility.Add((-201418147), (201418157))));

		private readonly RepeatedField<int> resultIdList_ = new RepeatedField<int>();

		public const int TeamIdFieldNumber = 2;

		private int teamId_;

		public const int CntFieldNumber = 3;

		private int cnt_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_GloryMemoryCircleStoryEnd> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[ExprUtility.Xor((2100353460), (2100353423))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryEnd.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<int> ResultIdList => resultIdList_;

		[DebuggerNonUserCode]
		public int TeamId
		{
			get
			{
				return teamId_;
			}
			set
			{
				teamId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Cnt
		{
			get
			{
				return cnt_;
			}
			set
			{
				cnt_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_GloryMemoryCircleStoryEnd()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_GloryMemoryCircleStoryEnd(TaskCondition_GloryMemoryCircleStoryEnd other)
			: this()
		{
			resultIdList_ = ((RepeatedField<int>)(other.resultIdList_)).Clone();
			teamId_ = other.teamId_;
			cnt_ = other.cnt_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_GloryMemoryCircleStoryEnd Clone()
		{
			return new TaskCondition_GloryMemoryCircleStoryEnd(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryEnd)(this)).Equals((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryEnd)(other as TaskCondition_GloryMemoryCircleStoryEnd));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_GloryMemoryCircleStoryEnd other)
		{
			int num = ((other == null) ? 2 : 1);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					num = ((((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryEnd)(this)).Cnt != ((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryEnd)(other)).Cnt) ? 3 : 8);
					break;
				case 4:
					return (byte)(0) != 0;
				case 7:
					num = (((RepeatedField<int>)(resultIdList_)).Equals((RepeatedField<int>)(other.resultIdList_)) ? 9 : 4);
					break;
				case 3:
					return (byte)(0) != 0;
				case 1:
					num = ((other == this) ? 6 : 7);
					break;
				default:
					return (byte)(0) != 0;
				case 9:
					num = ((((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryEnd)(this)).TeamId != ((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryEnd)(other)).TeamId) ? 5 : 0);
					break;
				case 5:
					return (byte)(0) != 0;
				case 8:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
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
					if (((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryEnd)(this)).Cnt != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0052;
				case 5:
					num2 ^= ((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryEnd)(this)).Cnt.GetHashCode();
					goto IL_0052;
				default:
					num2 = 1;
					num2 ^= resultIdList_.GetHashCode();
					if (((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryEnd)(this)).TeamId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00c3;
				case 0:
					num2 ^= ((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryEnd)(this)).TeamId.GetHashCode();
					goto IL_00c3;
				case 2:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0052:
					num = 1;
					continue;
					IL_00c3:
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
						goto __obf_state_148_default;
			__obf_state_148_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryEnd)(this)).Cnt));
				goto IL_0054;
			__obf_state_148_default:
				((RepeatedField<int>)(resultIdList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_resultIdList_codec));
				if (((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryEnd)(this)).TeamId != 0)
				{
					goto __obf_state_148_0;
				}
				goto IL_005c;
			__obf_state_148_4:
				if (((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryEnd)(this)).Cnt != 0)
				{
					goto __obf_state_148_2;
				}
				goto IL_0054;
			__obf_state_148_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryEnd)(this)).TeamId));
				goto IL_005c;
			__obf_state_148_3:
				if (_unknownFields != null)
				{
					goto __obf_state_148_5;
				}
				return;
			__obf_state_148_5:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_005c:
				goto __obf_state_148_4;
			IL_0054:
				goto __obf_state_148_3;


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
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryEnd)(this)).TeamId));
					goto IL_0073;
				case 3:
					if (((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryEnd)(this)).Cnt != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0063;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num2 += ((RepeatedField<int>)(resultIdList_)).CalculateSize((FieldCodec<int>)(_repeated_resultIdList_codec));
					if (((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryEnd)(this)).TeamId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0073;
				case 4:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryEnd)(this)).Cnt))));
					goto IL_0063;
				case 0:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0063:
					num = 4;
					continue;
					IL_0073:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_GloryMemoryCircleStoryEnd other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_149_default;
			__obf_state_149_0:
				((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryEnd)(this)).Cnt = (((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryEnd)(other)).Cnt);
				goto IL_0069;
			__obf_state_149_4:
				((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryEnd)(this)).TeamId = (((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryEnd)(other)).TeamId);
				goto IL_0024;
			__obf_state_149_default:
				((RepeatedField<int>)(resultIdList_)).Add((IEnumerable<int>)(other.resultIdList_));
				if (((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryEnd)(other)).TeamId != 0)
				{
					goto __obf_state_149_4;
				}
				goto IL_0024;
			__obf_state_149_1:
				if (((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryEnd)(other)).Cnt != 0)
				{
					goto __obf_state_149_0;
				}
				goto IL_0069;
			__obf_state_149_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0069:
				goto __obf_state_149_3;
			IL_0024:
				goto __obf_state_149_1;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						num = ((num2 == (uint)16) ? 8 : 9);
						continue;
					case 3:
						((RepeatedField<int>)(resultIdList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_resultIdList_codec));
						break;
					case 7:
						if (num2 != (uint)8)
						{
							num = 0;
							continue;
						}
						goto IL_00fe;
					case 0:
						if (num2 != (uint)(10))
						{
							goto IL_00a4;
						}
						goto IL_00fe;
					default:
						num = ((num2 > (uint)(10)) ? 5 : 7);
						continue;
					case 9:
						if (num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341)))
						{
							num = 2;
							continue;
						}
						goto IL_00a4;
					case 2:
						((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryEnd)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 6;
						continue;
					case 8:
						{
							((Cfg.Taskconf.TaskCondition_GloryMemoryCircleStoryEnd)(this)).TeamId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_00fe:
						num = 3;
						continue;
						IL_00a4:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
