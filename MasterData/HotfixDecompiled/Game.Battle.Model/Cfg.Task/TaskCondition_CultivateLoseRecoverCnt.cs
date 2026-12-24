namespace Cfg.Task
{
	public sealed class TaskCondition_CultivateLoseRecoverCnt : IMessage<TaskCondition_CultivateLoseRecoverCnt>, IMessage, IEquatable<TaskCondition_CultivateLoseRecoverCnt>, IDeepCloneable<TaskCondition_CultivateLoseRecoverCnt>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_CultivateLoseRecoverCnt> _parser = new MessageParser<TaskCondition_CultivateLoseRecoverCnt>(() => new TaskCondition_CultivateLoseRecoverCnt());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_CultivateLoseRecoverCnt> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[23];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TaskCondition_CultivateLoseRecoverCnt.Descriptor;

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
		public TaskCondition_CultivateLoseRecoverCnt()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_CultivateLoseRecoverCnt(TaskCondition_CultivateLoseRecoverCnt other)
			: this()
		{
			cnt_ = other.cnt_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_CultivateLoseRecoverCnt Clone()
		{
			return new TaskCondition_CultivateLoseRecoverCnt(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Task.TaskCondition_CultivateLoseRecoverCnt)(this)).Equals((Cfg.Task.TaskCondition_CultivateLoseRecoverCnt)(other as TaskCondition_CultivateLoseRecoverCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_CultivateLoseRecoverCnt other)
		{
			int num = ((other == null) ? 5 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Task.TaskCondition_CultivateLoseRecoverCnt)(this)).Cnt != ((Cfg.Task.TaskCondition_CultivateLoseRecoverCnt)(other)).Cnt) ? 0 : 4);
					break;
				case 2:
					num = ((other == this) ? 1 : 3);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 ^= ((Cfg.Task.TaskCondition_CultivateLoseRecoverCnt)(this)).Cnt.GetHashCode();
					goto IL_007c;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((Cfg.Task.TaskCondition_CultivateLoseRecoverCnt)(this)).Cnt != 0)
						{
							num = 1;
							continue;
						}
						goto IL_007c;
					}
					IL_007c:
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
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					return;
				case 1:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_CultivateLoseRecoverCnt)(this)).Cnt));
					break;
				case 3:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				default:
					if (((Cfg.Task.TaskCondition_CultivateLoseRecoverCnt)(this)).Cnt != 0)
					{
						num = 1;
						continue;
					}
					break;
				}
				num = 0;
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
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((Cfg.Task.TaskCondition_CultivateLoseRecoverCnt)(this)).Cnt != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0068;
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_CultivateLoseRecoverCnt)(this)).Cnt))));
						goto IL_0068;
					}
					IL_0068:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_CultivateLoseRecoverCnt other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_291_default;
			__obf_state_291_0:
				((Cfg.Task.TaskCondition_CultivateLoseRecoverCnt)(this)).Cnt = (((Cfg.Task.TaskCondition_CultivateLoseRecoverCnt)(other)).Cnt);
				goto IL_001c;
			__obf_state_291_default:
				if (((Cfg.Task.TaskCondition_CultivateLoseRecoverCnt)(other)).Cnt != 0)
				{
					goto __obf_state_291_0;
				}
				goto IL_001c;
			__obf_state_291_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_291_1;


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
						((Cfg.Task.TaskCondition_CultivateLoseRecoverCnt)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					default:
						num = ((num2 == (uint)8) ? 3 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
