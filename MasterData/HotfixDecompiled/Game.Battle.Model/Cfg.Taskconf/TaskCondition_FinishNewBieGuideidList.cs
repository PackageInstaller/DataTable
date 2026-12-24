namespace Cfg.Taskconf
{
	public sealed class TaskCondition_FinishNewBieGuideidList : IMessage<TaskCondition_FinishNewBieGuideidList>, IMessage, IEquatable<TaskCondition_FinishNewBieGuideidList>, IDeepCloneable<TaskCondition_FinishNewBieGuideidList>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_FinishNewBieGuideidList> _parser = new MessageParser<TaskCondition_FinishNewBieGuideidList>(() => new TaskCondition_FinishNewBieGuideidList());

		private UnknownFieldSet _unknownFields;

		public const int GuideIdListFieldNumber = 1;

		private static readonly FieldCodec<int> _repeated_guideIdList_codec = FieldCodec.ForInt32(((uint)(10)));

		private readonly RepeatedField<int> guideIdList_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_FinishNewBieGuideidList> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[54];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_FinishNewBieGuideidList.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<int> GuideIdList => guideIdList_;

		[DebuggerNonUserCode]
		public TaskCondition_FinishNewBieGuideidList()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_FinishNewBieGuideidList(TaskCondition_FinishNewBieGuideidList other)
			: this()
		{
			guideIdList_ = ((RepeatedField<int>)(other.guideIdList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_FinishNewBieGuideidList Clone()
		{
			return new TaskCondition_FinishNewBieGuideidList(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_FinishNewBieGuideidList)(this)).Equals((TaskCondition_FinishNewBieGuideidList)(other as TaskCondition_FinishNewBieGuideidList));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_FinishNewBieGuideidList other)
		{
			int num = ((other == null) ? 2 : 5);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = (((RepeatedField<int>)(guideIdList_)).Equals((RepeatedField<int>)(other.guideIdList_)) ? 4 : 0);
					break;
				case 5:
					num = ((other == this) ? 3 : 1);
					break;
				case 0:
					return (byte)(0) != 0;
				case 3:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 4:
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 ^= guideIdList_.GetHashCode();
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_0016:
				num = 1;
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
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((RepeatedField<int>)(guideIdList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_guideIdList_codec));
					if (_unknownFields != null)
					{
						break;
					}
					return;
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				num = 1;
			}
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
				default:
					num2 = 0;
					num2 += ((RepeatedField<int>)(guideIdList_)).CalculateSize((FieldCodec<int>)(_repeated_guideIdList_codec));
					if (_unknownFields != null)
					{
						goto IL_004c;
					}
					break;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				}
				break;
				IL_004c:
				num = 1;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_FinishNewBieGuideidList other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<int>)(guideIdList_)).Add((IEnumerable<int>)(other.guideIdList_));
				_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
			}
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
					case 3:
						((RepeatedField<int>)(guideIdList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_guideIdList_codec));
						break;
					default:
						if (num2 != (uint)8)
						{
							num = 0;
							continue;
						}
						goto IL_0050;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if (num2 != (uint)(10))
						{
							num = 4;
							continue;
						}
						goto IL_0050;
					case 2:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 1;
								continue;
							}
							return;
						}
						IL_0050:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
