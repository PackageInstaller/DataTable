namespace Cfg.Task
{
	public sealed class TaskCondition_StartPvpArenaCnt : IMessage<TaskCondition_StartPvpArenaCnt>, IMessage, IEquatable<TaskCondition_StartPvpArenaCnt>, IDeepCloneable<TaskCondition_StartPvpArenaCnt>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_StartPvpArenaCnt> _parser = new MessageParser<TaskCondition_StartPvpArenaCnt>(() => new TaskCondition_StartPvpArenaCnt());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_StartPvpArenaCnt> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[20];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TaskCondition_StartPvpArenaCnt.Descriptor;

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
		public TaskCondition_StartPvpArenaCnt()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_StartPvpArenaCnt(TaskCondition_StartPvpArenaCnt other)
			: this()
		{
			cnt_ = other.cnt_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_StartPvpArenaCnt Clone()
		{
			return new TaskCondition_StartPvpArenaCnt(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Task.TaskCondition_StartPvpArenaCnt)(this)).Equals((Cfg.Task.TaskCondition_StartPvpArenaCnt)(other as TaskCondition_StartPvpArenaCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_StartPvpArenaCnt other)
		{
			int num = ((other == null) ? 0 : 3);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((other == this) ? 5 : 1);
					break;
				case 2:
					return (byte)(0) != 0;
				case 1:
					num = ((((Cfg.Task.TaskCondition_StartPvpArenaCnt)(this)).Cnt == ((Cfg.Task.TaskCondition_StartPvpArenaCnt)(other)).Cnt) ? 4 : 2);
					break;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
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
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Task.TaskCondition_StartPvpArenaCnt)(this)).Cnt.GetHashCode()));
					goto IL_001e;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Task.TaskCondition_StartPvpArenaCnt)(this)).Cnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_001e;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_001e:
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
						goto __obf_state_285_default;
			__obf_state_285_default:
				if (((Cfg.Task.TaskCondition_StartPvpArenaCnt)(this)).Cnt != 0)
				{
					goto __obf_state_285_0;
				}
				goto IL_003d;
			__obf_state_285_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_285_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_StartPvpArenaCnt)(this)).Cnt));
				goto IL_003d;
			__obf_state_285_3:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_285_1;
					}
					return;
				}
			IL_003d:
				goto __obf_state_285_3;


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
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_StartPvpArenaCnt)(this)).Cnt))));
					goto IL_006b;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					{
						num2 = 0;
						if (((Cfg.Task.TaskCondition_StartPvpArenaCnt)(this)).Cnt != 0)
						{
							num = 2;
							continue;
						}
						goto IL_006b;
					}
					IL_006b:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_StartPvpArenaCnt other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_286_default;
			__obf_state_286_default:
				if (((Cfg.Task.TaskCondition_StartPvpArenaCnt)(other)).Cnt != 0)
				{
					goto __obf_state_286_2;
				}
				goto IL_0025;
			__obf_state_286_2:
				((Cfg.Task.TaskCondition_StartPvpArenaCnt)(this)).Cnt = (((Cfg.Task.TaskCondition_StartPvpArenaCnt)(other)).Cnt);
				goto IL_0025;
			__obf_state_286_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0025:
				goto __obf_state_286_0;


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
					case 2:
						((Cfg.Task.TaskCondition_StartPvpArenaCnt)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 2 : 3);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					}
					break;
				}
			}
		}
	}
}
