namespace Cfg.Task
{
	public sealed class TaskCondition_GloryMemoryCircleStoryEnd : IMessage<TaskCondition_GloryMemoryCircleStoryEnd>, IMessage, IEquatable<TaskCondition_GloryMemoryCircleStoryEnd>, IDeepCloneable<TaskCondition_GloryMemoryCircleStoryEnd>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_GloryMemoryCircleStoryEnd> _parser = new MessageParser<TaskCondition_GloryMemoryCircleStoryEnd>(() => new TaskCondition_GloryMemoryCircleStoryEnd());

		private UnknownFieldSet _unknownFields;

		public const int ResultIdListFieldNumber = 1;

		private static readonly FieldCodec<int> _repeated_resultIdList_codec = FieldCodec.ForInt32(((uint)(10)));

		private readonly RepeatedField<int> resultIdList_ = new RepeatedField<int>();

		public const int TeamIdFieldNumber = 2;

		private int teamId_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_GloryMemoryCircleStoryEnd> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[0x7D30D9B4 ^ 2100353423];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TaskCondition_GloryMemoryCircleStoryEnd.Descriptor;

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
		public TaskCondition_GloryMemoryCircleStoryEnd()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_GloryMemoryCircleStoryEnd(TaskCondition_GloryMemoryCircleStoryEnd other)
			: this()
		{
			resultIdList_ = ((RepeatedField<int>)(other.resultIdList_)).Clone();
			teamId_ = other.teamId_;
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
			return ((Cfg.Task.TaskCondition_GloryMemoryCircleStoryEnd)(this)).Equals((Cfg.Task.TaskCondition_GloryMemoryCircleStoryEnd)(other as TaskCondition_GloryMemoryCircleStoryEnd));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_GloryMemoryCircleStoryEnd other)
		{
			int num = ((other != null) ? 2 : 4);
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((!((RepeatedField<int>)(resultIdList_)).Equals((RepeatedField<int>)(other.resultIdList_))) ? 5 : 0);
					break;
				case 2:
					num = ((other == this) ? 1 : 7);
					break;
				case 5:
					return (byte)(0) != 0;
				case 1:
					return (byte)(1) != 0;
				case 6:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((((Cfg.Task.TaskCondition_GloryMemoryCircleStoryEnd)(this)).TeamId != ((Cfg.Task.TaskCondition_GloryMemoryCircleStoryEnd)(other)).TeamId) ? 6 : 3);
					break;
				case 3:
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
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 ^= resultIdList_.GetHashCode();
					if (((Cfg.Task.TaskCondition_GloryMemoryCircleStoryEnd)(this)).TeamId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_001e;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					{
						num2 ^= ((Cfg.Task.TaskCondition_GloryMemoryCircleStoryEnd)(this)).TeamId.GetHashCode();
						goto IL_001e;
					}
					IL_001e:
					num = 2;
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
						goto __obf_state_356_default;
			__obf_state_356_2:
				if (_unknownFields != null)
				{
					goto __obf_state_356_1;
				}
				return;
			__obf_state_356_default:
				((RepeatedField<int>)(resultIdList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_resultIdList_codec));
				if (((Cfg.Task.TaskCondition_GloryMemoryCircleStoryEnd)(this)).TeamId != 0)
				{
					goto __obf_state_356_0;
				}
				goto IL_0033;
			__obf_state_356_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_356_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_GloryMemoryCircleStoryEnd)(this)).TeamId));
					goto IL_0033;
				}
			IL_0033:
				goto __obf_state_356_2;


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
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_GloryMemoryCircleStoryEnd)(this)).TeamId))))));
					goto IL_005f;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = 0;
					num2 += ((RepeatedField<int>)(resultIdList_)).CalculateSize((FieldCodec<int>)(_repeated_resultIdList_codec));
					if (((Cfg.Task.TaskCondition_GloryMemoryCircleStoryEnd)(this)).TeamId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_005f;
				case 2:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_005f:
					num = 1;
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
						goto __obf_state_357_default;
			__obf_state_357_2:
				((Cfg.Task.TaskCondition_GloryMemoryCircleStoryEnd)(this)).TeamId = (((Cfg.Task.TaskCondition_GloryMemoryCircleStoryEnd)(other)).TeamId);
				goto IL_0024;
			__obf_state_357_default:
				((RepeatedField<int>)(resultIdList_)).Add((IEnumerable<int>)(other.resultIdList_));
				if (((Cfg.Task.TaskCondition_GloryMemoryCircleStoryEnd)(other)).TeamId != 0)
				{
					goto __obf_state_357_2;
				}
				goto IL_0024;
			__obf_state_357_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0024:
				goto __obf_state_357_0;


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
					case 4:
						((Cfg.Task.TaskCondition_GloryMemoryCircleStoryEnd)(this)).TeamId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						((RepeatedField<int>)(resultIdList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_resultIdList_codec));
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						num = ((num2 == (uint)16) ? 4 : 0);
						continue;
					case 3:
						if (num2 != (uint)ExprUtility.Add((-201418147), (201418157)))
						{
							num = 5;
							continue;
						}
						goto IL_009a;
					default:
						if (num2 != (uint)8)
						{
							num = 3;
							continue;
						}
						goto IL_009a;
					case 2:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 1;
								continue;
							}
							return;
						}
						IL_009a:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}
