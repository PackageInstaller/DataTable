namespace Cfg.Task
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
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[ExprUtility.Xor((1715253908), (1715253903))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TaskCondition_UnlockAssistCardCnt.Descriptor;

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
			return ((Cfg.Task.TaskCondition_UnlockAssistCardCnt)(this)).Equals((Cfg.Task.TaskCondition_UnlockAssistCardCnt)(other as TaskCondition_UnlockAssistCardCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_UnlockAssistCardCnt other)
		{
			int num = ((other != null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((other != this) ? 2 : 4);
					break;
				case 2:
					num = ((((Cfg.Task.TaskCondition_UnlockAssistCardCnt)(this)).Cnt != ((Cfg.Task.TaskCondition_UnlockAssistCardCnt)(other)).Cnt) ? 5 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(1) != 0;
				case 1:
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
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Task.TaskCondition_UnlockAssistCardCnt)(this)).Cnt.GetHashCode()));
					goto IL_0028;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((Cfg.Task.TaskCondition_UnlockAssistCardCnt)(this)).Cnt != 0)
						{
							num = 0;
							continue;
						}
						goto IL_0028;
					}
					IL_0028:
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
						goto __obf_state_295_default;
			__obf_state_295_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_295_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_UnlockAssistCardCnt)(this)).Cnt));
				goto IL_0031;
			__obf_state_295_3:
				if (_unknownFields != null)
				{
					goto __obf_state_295_2;
				}
				return;
			__obf_state_295_default:
				{
					if (((Cfg.Task.TaskCondition_UnlockAssistCardCnt)(this)).Cnt != 0)
					{
						goto __obf_state_295_0;
					}
					goto IL_0031;
				}
			IL_0031:
				goto __obf_state_295_3;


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
				default:
					num2 = 0;
					if (((Cfg.Task.TaskCondition_UnlockAssistCardCnt)(this)).Cnt != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0070;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_UnlockAssistCardCnt)(this)).Cnt));
					goto IL_0070;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 0;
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
						goto __obf_state_296_default;
			__obf_state_296_0:
				((Cfg.Task.TaskCondition_UnlockAssistCardCnt)(this)).Cnt = (((Cfg.Task.TaskCondition_UnlockAssistCardCnt)(other)).Cnt);
				goto IL_0041;
			__obf_state_296_default:
				if (((Cfg.Task.TaskCondition_UnlockAssistCardCnt)(other)).Cnt != 0)
				{
					goto __obf_state_296_0;
				}
				goto IL_0041;
			__obf_state_296_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0041:
				goto __obf_state_296_2;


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
						((Cfg.Task.TaskCondition_UnlockAssistCardCnt)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					default:
						num = ((num2 == (uint)8) ? 0 : 3);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
