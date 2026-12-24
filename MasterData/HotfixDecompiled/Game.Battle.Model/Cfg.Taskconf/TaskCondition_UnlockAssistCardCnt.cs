namespace Cfg.Taskconf
{
	public sealed class TaskCondition_UnlockAssistCardCnt : IMessage<TaskCondition_UnlockAssistCardCnt>, IMessage, IEquatable<TaskCondition_UnlockAssistCardCnt>, IDeepCloneable<TaskCondition_UnlockAssistCardCnt>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_UnlockAssistCardCnt> _parser = new MessageParser<TaskCondition_UnlockAssistCardCnt>(() => new TaskCondition_UnlockAssistCardCnt());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_UnlockAssistCardCnt> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[ExprUtility.Add((2138361805), (-2138361779))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_UnlockAssistCardCnt.Descriptor;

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
		public TaskCondition_UnlockAssistCardCnt()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_UnlockAssistCardCnt(TaskCondition_UnlockAssistCardCnt other)
			: this()
		{
			cnt_ = other.cnt_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_UnlockAssistCardCnt Clone()
		{
			return new TaskCondition_UnlockAssistCardCnt(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Taskconf.TaskCondition_UnlockAssistCardCnt)(this)).Equals((Cfg.Taskconf.TaskCondition_UnlockAssistCardCnt)(other as TaskCondition_UnlockAssistCardCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_UnlockAssistCardCnt other)
		{
			int num = ((other == null) ? 5 : 2);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((((Cfg.Taskconf.TaskCondition_UnlockAssistCardCnt)(this)).Cnt != ((Cfg.Taskconf.TaskCondition_UnlockAssistCardCnt)(other)).Cnt) ? 1 : 0);
					break;
				case 4:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 2:
					num = ((other != this) ? 3 : 4);
					break;
				case 0:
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
					num2 ^= ((Cfg.Taskconf.TaskCondition_UnlockAssistCardCnt)(this)).Cnt.GetHashCode();
					goto IL_0036;
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					{
						num2 = 1;
						if (((Cfg.Taskconf.TaskCondition_UnlockAssistCardCnt)(this)).Cnt != 0)
						{
							num = 0;
							continue;
						}
						goto IL_0036;
					}
					IL_0036:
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
						goto __obf_state_91_default;
			__obf_state_91_3:
				if (_unknownFields != null)
				{
					goto __obf_state_91_1;
				}
				return;
			__obf_state_91_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_91_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_UnlockAssistCardCnt)(this)).Cnt));
				goto IL_001e;
			__obf_state_91_default:
				{
					if (((Cfg.Taskconf.TaskCondition_UnlockAssistCardCnt)(this)).Cnt != 0)
					{
						goto __obf_state_91_0;
					}
					goto IL_001e;
				}
			IL_001e:
				goto __obf_state_91_3;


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
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_UnlockAssistCardCnt)(this)).Cnt))));
					goto IL_0070;
				default:
					num2 = 0;
					if (((Cfg.Taskconf.TaskCondition_UnlockAssistCardCnt)(this)).Cnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0070;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_0070:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_UnlockAssistCardCnt other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_92_default;
			__obf_state_92_default:
				if (((Cfg.Taskconf.TaskCondition_UnlockAssistCardCnt)(other)).Cnt != 0)
				{
					goto __obf_state_92_0;
				}
				goto IL_003b;
			__obf_state_92_0:
				((Cfg.Taskconf.TaskCondition_UnlockAssistCardCnt)(this)).Cnt = (((Cfg.Taskconf.TaskCondition_UnlockAssistCardCnt)(other)).Cnt);
				goto IL_003b;
			__obf_state_92_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_003b:
				goto __obf_state_92_2;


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
					case 0:
						((Cfg.Taskconf.TaskCondition_UnlockAssistCardCnt)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 3 : 0);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
