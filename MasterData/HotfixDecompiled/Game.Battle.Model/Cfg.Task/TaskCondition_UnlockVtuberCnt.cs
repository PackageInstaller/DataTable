namespace Cfg.Task
{
	public sealed class TaskCondition_UnlockVtuberCnt : IMessage<TaskCondition_UnlockVtuberCnt>, IMessage, IEquatable<TaskCondition_UnlockVtuberCnt>, IDeepCloneable<TaskCondition_UnlockVtuberCnt>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_UnlockVtuberCnt> _parser = new MessageParser<TaskCondition_UnlockVtuberCnt>(() => new TaskCondition_UnlockVtuberCnt());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_UnlockVtuberCnt> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TaskCondition_UnlockVtuberCnt.Descriptor;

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
		public TaskCondition_UnlockVtuberCnt()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_UnlockVtuberCnt(TaskCondition_UnlockVtuberCnt other)
			: this()
		{
			cnt_ = other.cnt_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_UnlockVtuberCnt Clone()
		{
			return new TaskCondition_UnlockVtuberCnt(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Task.TaskCondition_UnlockVtuberCnt)(this)).Equals((Cfg.Task.TaskCondition_UnlockVtuberCnt)(other as TaskCondition_UnlockVtuberCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_UnlockVtuberCnt other)
		{
			int num = ((other != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((((Cfg.Task.TaskCondition_UnlockVtuberCnt)(this)).Cnt == ((Cfg.Task.TaskCondition_UnlockVtuberCnt)(other)).Cnt) ? 4 : 5);
					break;
				case 5:
					return (byte)(0) != 0;
				case 3:
					num = ((other == this) ? 1 : 2);
					break;
				case 1:
					return (byte)(1) != 0;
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Task.TaskCondition_UnlockVtuberCnt)(this)).Cnt != 0)
					{
						num = 3;
						continue;
					}
					goto IL_001e;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					{
						num2 ^= ((Cfg.Task.TaskCondition_UnlockVtuberCnt)(this)).Cnt.GetHashCode();
						goto IL_001e;
					}
					IL_001e:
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
						goto __obf_state_263_default;
			__obf_state_263_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_UnlockVtuberCnt)(this)).Cnt));
				goto IL_001e;
			__obf_state_263_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_263_default:
				if (((Cfg.Task.TaskCondition_UnlockVtuberCnt)(this)).Cnt != 0)
				{
					goto __obf_state_263_3;
				}
				goto IL_001e;
			__obf_state_263_0:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_263_1;
					}
					return;
				}
			IL_001e:
				goto __obf_state_263_0;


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
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_UnlockVtuberCnt)(this)).Cnt))))));
					goto IL_00b7;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					{
						num2 = 0;
						if (((Cfg.Task.TaskCondition_UnlockVtuberCnt)(this)).Cnt != 0)
						{
							num = 3;
							continue;
						}
						goto IL_00b7;
					}
					IL_00b7:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_UnlockVtuberCnt other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_264_default;
			__obf_state_264_0:
				((Cfg.Task.TaskCondition_UnlockVtuberCnt)(this)).Cnt = (((Cfg.Task.TaskCondition_UnlockVtuberCnt)(other)).Cnt);
				goto IL_0025;
			__obf_state_264_default:
				if (((Cfg.Task.TaskCondition_UnlockVtuberCnt)(other)).Cnt != 0)
				{
					goto __obf_state_264_0;
				}
				goto IL_0025;
			__obf_state_264_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0025:
				goto __obf_state_264_1;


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
						num = 3;
						continue;
					default:
						num = ((num2 == (uint)8) ? 1 : 2);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((Cfg.Task.TaskCondition_UnlockVtuberCnt)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
