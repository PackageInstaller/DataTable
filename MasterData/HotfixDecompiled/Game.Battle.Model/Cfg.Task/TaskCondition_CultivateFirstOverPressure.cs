namespace Cfg.Task
{
	public sealed class TaskCondition_CultivateFirstOverPressure : IMessage<TaskCondition_CultivateFirstOverPressure>, IMessage, IEquatable<TaskCondition_CultivateFirstOverPressure>, IDeepCloneable<TaskCondition_CultivateFirstOverPressure>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_CultivateFirstOverPressure> _parser = new MessageParser<TaskCondition_CultivateFirstOverPressure>(() => new TaskCondition_CultivateFirstOverPressure());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_CultivateFirstOverPressure> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[32];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TaskCondition_CultivateFirstOverPressure.Descriptor;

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
		public TaskCondition_CultivateFirstOverPressure()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_CultivateFirstOverPressure(TaskCondition_CultivateFirstOverPressure other)
			: this()
		{
			cnt_ = other.cnt_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_CultivateFirstOverPressure Clone()
		{
			return new TaskCondition_CultivateFirstOverPressure(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Task.TaskCondition_CultivateFirstOverPressure)(this)).Equals((Cfg.Task.TaskCondition_CultivateFirstOverPressure)(other as TaskCondition_CultivateFirstOverPressure));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_CultivateFirstOverPressure other)
		{
			int num = ((other == null) ? 4 : 1);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((((Cfg.Task.TaskCondition_CultivateFirstOverPressure)(this)).Cnt != ((Cfg.Task.TaskCondition_CultivateFirstOverPressure)(other)).Cnt) ? 5 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((other != this) ? 3 : 2);
					break;
				case 0:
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
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Task.TaskCondition_CultivateFirstOverPressure)(this)).Cnt != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0036;
				case 2:
					{
						num2 ^= ((Cfg.Task.TaskCondition_CultivateFirstOverPressure)(this)).Cnt.GetHashCode();
						goto IL_0036;
					}
					IL_0036:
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
						goto __obf_state_304_default;
			__obf_state_304_default:
				if (((Cfg.Task.TaskCondition_CultivateFirstOverPressure)(this)).Cnt != 0)
				{
					goto __obf_state_304_2;
				}
				goto IL_0035;
			__obf_state_304_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_304_0:
				if (_unknownFields != null)
				{
					goto __obf_state_304_1;
				}
				return;
			__obf_state_304_2:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_CultivateFirstOverPressure)(this)).Cnt));
					goto IL_0035;
				}
			IL_0035:
				goto __obf_state_304_0;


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
				default:
					num2 = 0;
					if (((Cfg.Task.TaskCondition_CultivateFirstOverPressure)(this)).Cnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_008a;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_CultivateFirstOverPressure)(this)).Cnt));
					goto IL_008a;
				case 1:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_008a:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_CultivateFirstOverPressure other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_305_default;
			__obf_state_305_0:
				((Cfg.Task.TaskCondition_CultivateFirstOverPressure)(this)).Cnt = (((Cfg.Task.TaskCondition_CultivateFirstOverPressure)(other)).Cnt);
				goto IL_0041;
			__obf_state_305_default:
				if (((Cfg.Task.TaskCondition_CultivateFirstOverPressure)(other)).Cnt != 0)
				{
					goto __obf_state_305_0;
				}
				goto IL_0041;
			__obf_state_305_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0041:
				goto __obf_state_305_2;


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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 0 : 2);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 2:
						((Cfg.Task.TaskCondition_CultivateFirstOverPressure)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
