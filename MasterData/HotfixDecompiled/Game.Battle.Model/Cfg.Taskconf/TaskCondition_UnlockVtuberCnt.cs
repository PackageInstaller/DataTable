namespace Cfg.Taskconf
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
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_UnlockVtuberCnt.Descriptor;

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
			return ((Cfg.Taskconf.TaskCondition_UnlockVtuberCnt)(this)).Equals((Cfg.Taskconf.TaskCondition_UnlockVtuberCnt)(other as TaskCondition_UnlockVtuberCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_UnlockVtuberCnt other)
		{
			int num = ((other != null) ? 1 : 4);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
				case 1:
					num = ((other == this) ? 5 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Taskconf.TaskCondition_UnlockVtuberCnt)(this)).Cnt == ((Cfg.Taskconf.TaskCondition_UnlockVtuberCnt)(other)).Cnt) ? 2 : 0);
					break;
				case 2:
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
					num2 ^= ((Cfg.Taskconf.TaskCondition_UnlockVtuberCnt)(this)).Cnt.GetHashCode();
					goto IL_001e;
				default:
					num2 = 1;
					if (((Cfg.Taskconf.TaskCondition_UnlockVtuberCnt)(this)).Cnt != 0)
					{
						num = 3;
						continue;
					}
					goto IL_001e;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_001e:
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
						goto __obf_state_53_default;
			__obf_state_53_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_UnlockVtuberCnt)(this)).Cnt));
				goto IL_0058;
			__obf_state_53_1:
				if (_unknownFields != null)
				{
					goto __obf_state_53_2;
				}
				return;
			__obf_state_53_default:
				if (((Cfg.Taskconf.TaskCondition_UnlockVtuberCnt)(this)).Cnt != 0)
				{
					goto __obf_state_53_3;
				}
				goto IL_0058;
			__obf_state_53_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0058:
				goto __obf_state_53_1;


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
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_UnlockVtuberCnt)(this)).Cnt))));
					goto IL_00ba;
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				default:
					num2 = 0;
					if (((Cfg.Taskconf.TaskCondition_UnlockVtuberCnt)(this)).Cnt != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00ba;
				case 1:
					{
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_00ba:
					num = 1;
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
						goto __obf_state_54_default;
			__obf_state_54_default:
				if (((Cfg.Taskconf.TaskCondition_UnlockVtuberCnt)(other)).Cnt != 0)
				{
					goto __obf_state_54_2;
				}
				goto IL_0039;
			__obf_state_54_2:
				((Cfg.Taskconf.TaskCondition_UnlockVtuberCnt)(this)).Cnt = (((Cfg.Taskconf.TaskCondition_UnlockVtuberCnt)(other)).Cnt);
				goto IL_0039;
			__obf_state_54_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0039:
				goto __obf_state_54_0;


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
					default:
						num = ((num2 != (uint)8) ? 2 : 1);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					case 1:
						((Cfg.Taskconf.TaskCondition_UnlockVtuberCnt)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
