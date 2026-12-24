namespace Cfg.Task
{
	public sealed class TaskCondition_ScriptRefreshShopCnt : IMessage<TaskCondition_ScriptRefreshShopCnt>, IMessage, IEquatable<TaskCondition_ScriptRefreshShopCnt>, IDeepCloneable<TaskCondition_ScriptRefreshShopCnt>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_ScriptRefreshShopCnt> _parser = new MessageParser<TaskCondition_ScriptRefreshShopCnt>(() => new TaskCondition_ScriptRefreshShopCnt());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_ScriptRefreshShopCnt> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskReflection.Descriptor)).MessageTypes[13];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Task.TaskCondition_ScriptRefreshShopCnt.Descriptor;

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
		public TaskCondition_ScriptRefreshShopCnt()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_ScriptRefreshShopCnt(TaskCondition_ScriptRefreshShopCnt other)
			: this()
		{
			cnt_ = other.cnt_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_ScriptRefreshShopCnt Clone()
		{
			return new TaskCondition_ScriptRefreshShopCnt(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Task.TaskCondition_ScriptRefreshShopCnt)(this)).Equals((Cfg.Task.TaskCondition_ScriptRefreshShopCnt)(other as TaskCondition_ScriptRefreshShopCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_ScriptRefreshShopCnt other)
		{
			int num = ((other == null) ? 4 : 0);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(1) != 0;
				case 5:
					num = ((((Cfg.Task.TaskCondition_ScriptRefreshShopCnt)(this)).Cnt == ((Cfg.Task.TaskCondition_ScriptRefreshShopCnt)(other)).Cnt) ? 1 : 2);
					break;
				case 0:
					num = ((other != this) ? 5 : 3);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(0) != 0;
				case 1:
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
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Task.TaskCondition_ScriptRefreshShopCnt)(this)).Cnt != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0028;
				case 2:
					{
						num2 ^= ((Cfg.Task.TaskCondition_ScriptRefreshShopCnt)(this)).Cnt.GetHashCode();
						goto IL_0028;
					}
					IL_0028:
					num = 1;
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
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					return;
				default:
					if (((Cfg.Task.TaskCondition_ScriptRefreshShopCnt)(this)).Cnt != 0)
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 2:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Task.TaskCondition_ScriptRefreshShopCnt)(this)).Cnt));
					break;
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
					if (((Cfg.Task.TaskCondition_ScriptRefreshShopCnt)(this)).Cnt != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00a1;
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Task.TaskCondition_ScriptRefreshShopCnt)(this)).Cnt))))));
					goto IL_00a1;
				case 1:
					{
						if (_unknownFields != null)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_00a1:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_ScriptRefreshShopCnt other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_274_default;
			__obf_state_274_2:
				((Cfg.Task.TaskCondition_ScriptRefreshShopCnt)(this)).Cnt = (((Cfg.Task.TaskCondition_ScriptRefreshShopCnt)(other)).Cnt);
				goto IL_001c;
			__obf_state_274_default:
				if (((Cfg.Task.TaskCondition_ScriptRefreshShopCnt)(other)).Cnt != 0)
				{
					goto __obf_state_274_2;
				}
				goto IL_001c;
			__obf_state_274_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_274_1;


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
						((Cfg.Task.TaskCondition_ScriptRefreshShopCnt)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 3 : 1);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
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
