namespace Cfg.Taskconf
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
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1705688535), (-2088206810))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_CultivateLoseRecoverCnt.Descriptor;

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
			return ((Cfg.Taskconf.TaskCondition_CultivateLoseRecoverCnt)(this)).Equals((Cfg.Taskconf.TaskCondition_CultivateLoseRecoverCnt)(other as TaskCondition_CultivateLoseRecoverCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_CultivateLoseRecoverCnt other)
		{
			int num = ((other == null) ? 5 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((((Cfg.Taskconf.TaskCondition_CultivateLoseRecoverCnt)(this)).Cnt != ((Cfg.Taskconf.TaskCondition_CultivateLoseRecoverCnt)(other)).Cnt) ? 2 : 4);
					break;
				case 3:
					num = ((other != this) ? 1 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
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
					num2 ^= ((Cfg.Taskconf.TaskCondition_CultivateLoseRecoverCnt)(this)).Cnt.GetHashCode();
					goto IL_0060;
				default:
					{
						num2 = 1;
						if (((Cfg.Taskconf.TaskCondition_CultivateLoseRecoverCnt)(this)).Cnt != 0)
						{
							num = 1;
							continue;
						}
						goto IL_0060;
					}
					IL_0060:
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
						goto __obf_state_83_default;
			__obf_state_83_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_83_default:
				if (((Cfg.Taskconf.TaskCondition_CultivateLoseRecoverCnt)(this)).Cnt != 0)
				{
					goto __obf_state_83_2;
				}
				goto IL_0082;
			__obf_state_83_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_CultivateLoseRecoverCnt)(this)).Cnt));
				goto IL_0082;
			__obf_state_83_1:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_83_3;
					}
					return;
				}
			IL_0082:
				goto __obf_state_83_1;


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
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_CultivateLoseRecoverCnt)(this)).Cnt))));
					goto IL_0051;
				default:
					{
						num2 = 0;
						if (((Cfg.Taskconf.TaskCondition_CultivateLoseRecoverCnt)(this)).Cnt != 0)
						{
							num = 2;
							continue;
						}
						goto IL_0051;
					}
					IL_0051:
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
						goto __obf_state_84_default;
			__obf_state_84_2:
				((Cfg.Taskconf.TaskCondition_CultivateLoseRecoverCnt)(this)).Cnt = (((Cfg.Taskconf.TaskCondition_CultivateLoseRecoverCnt)(other)).Cnt);
				goto IL_0034;
			__obf_state_84_default:
				if (((Cfg.Taskconf.TaskCondition_CultivateLoseRecoverCnt)(other)).Cnt != 0)
				{
					goto __obf_state_84_2;
				}
				goto IL_0034;
			__obf_state_84_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0034:
				goto __obf_state_84_0;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((Cfg.Taskconf.TaskCondition_CultivateLoseRecoverCnt)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					default:
						num = ((num2 != (uint)8) ? 2 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}
