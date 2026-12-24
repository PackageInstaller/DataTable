namespace Cfg.Taskconf
{
	public sealed class TaskCondition_FinishScriptResultIDs : IMessage<TaskCondition_FinishScriptResultIDs>, IMessage, IEquatable<TaskCondition_FinishScriptResultIDs>, IDeepCloneable<TaskCondition_FinishScriptResultIDs>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_FinishScriptResultIDs> _parser = new MessageParser<TaskCondition_FinishScriptResultIDs>(() => new TaskCondition_FinishScriptResultIDs());

		private UnknownFieldSet _unknownFields;

		public const int ResultIdFieldNumber = 1;

		private static readonly FieldCodec<int> _repeated_resultId_codec = FieldCodec.ForInt32(((uint)(10)));

		private readonly RepeatedField<int> resultId_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_FinishScriptResultIDs> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[49];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_FinishScriptResultIDs.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<int> ResultId => resultId_;

		[DebuggerNonUserCode]
		public TaskCondition_FinishScriptResultIDs()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_FinishScriptResultIDs(TaskCondition_FinishScriptResultIDs other)
			: this()
		{
			resultId_ = ((RepeatedField<int>)(other.resultId_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_FinishScriptResultIDs Clone()
		{
			return new TaskCondition_FinishScriptResultIDs(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Taskconf.TaskCondition_FinishScriptResultIDs)(this)).Equals((Cfg.Taskconf.TaskCondition_FinishScriptResultIDs)(other as TaskCondition_FinishScriptResultIDs));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_FinishScriptResultIDs other)
		{
			int num = ((other == null) ? 3 : 5);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(1) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = (((RepeatedField<int>)(resultId_)).Equals((RepeatedField<int>)(other.resultId_)) ? 0 : 2);
					break;
				case 5:
					num = ((other != this) ? 1 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					num2 = ExprUtility.Xor((num2), (resultId_.GetHashCode()));
					if (_unknownFields != null)
					{
						goto IL_005c;
					}
					break;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				}
				break;
				IL_005c:
				num = 0;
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
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
				((RepeatedField<int>)(resultId_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_resultId_codec));
				if (_unknownFields != null)
				{
					num = 0;
					continue;
				}
				return;
			}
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
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					num2 += ((RepeatedField<int>)(resultId_)).CalculateSize((FieldCodec<int>)(_repeated_resultId_codec));
					if (_unknownFields != null)
					{
						goto IL_0016;
					}
					break;
				}
				break;
				IL_0016:
				num = 0;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_FinishScriptResultIDs other)
		{
			if (other != null)
			{
				switch (0)
				{
				}
				((RepeatedField<int>)(resultId_)).Add((IEnumerable<int>)(other.resultId_));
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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 4:
						((RepeatedField<int>)(resultId_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_resultId_codec));
						break;
					case 1:
						if (num2 != (uint)(10))
						{
							num = 3;
							continue;
						}
						goto IL_0058;
					default:
						if (num2 != (uint)8)
						{
							num = 1;
							continue;
						}
						goto IL_0058;
					case 3:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_0058:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
