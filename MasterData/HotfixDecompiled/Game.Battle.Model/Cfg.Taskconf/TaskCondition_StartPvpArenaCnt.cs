namespace Cfg.Taskconf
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
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-875938825), (1760768908))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_StartPvpArenaCnt.Descriptor;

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
			return ((Cfg.Taskconf.TaskCondition_StartPvpArenaCnt)(this)).Equals((Cfg.Taskconf.TaskCondition_StartPvpArenaCnt)(other as TaskCondition_StartPvpArenaCnt));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_StartPvpArenaCnt other)
		{
			int num = ((other == null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Taskconf.TaskCondition_StartPvpArenaCnt)(this)).Cnt == ((Cfg.Taskconf.TaskCondition_StartPvpArenaCnt)(other)).Cnt) ? 2 : 0);
					break;
				case 1:
					num = ((other != this) ? 3 : 4);
					break;
				case 2:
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
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((Cfg.Taskconf.TaskCondition_StartPvpArenaCnt)(this)).Cnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0079;
				case 0:
					num2 ^= ((Cfg.Taskconf.TaskCondition_StartPvpArenaCnt)(this)).Cnt.GetHashCode();
					goto IL_0079;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_0079:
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
						goto __obf_state_79_default;
			__obf_state_79_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_79_default:
				if (((Cfg.Taskconf.TaskCondition_StartPvpArenaCnt)(this)).Cnt != 0)
				{
					goto __obf_state_79_2;
				}
				goto IL_001e;
			__obf_state_79_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_StartPvpArenaCnt)(this)).Cnt));
				goto IL_001e;
			__obf_state_79_3:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_79_0;
					}
					return;
				}
			IL_001e:
				goto __obf_state_79_3;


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
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_StartPvpArenaCnt)(this)).Cnt));
					goto IL_0028;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					{
						num2 = 0;
						if (((Cfg.Taskconf.TaskCondition_StartPvpArenaCnt)(this)).Cnt != 0)
						{
							num = 2;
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
		public void MergeFrom(TaskCondition_StartPvpArenaCnt other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_80_default;
			__obf_state_80_default:
				if (((Cfg.Taskconf.TaskCondition_StartPvpArenaCnt)(other)).Cnt != 0)
				{
					goto __obf_state_80_2;
				}
				goto IL_0038;
			__obf_state_80_2:
				((Cfg.Taskconf.TaskCondition_StartPvpArenaCnt)(this)).Cnt = (((Cfg.Taskconf.TaskCondition_StartPvpArenaCnt)(other)).Cnt);
				goto IL_0038;
			__obf_state_80_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0038:
				goto __obf_state_80_0;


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
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 3 : 2);
						continue;
					case 2:
						((Cfg.Taskconf.TaskCondition_StartPvpArenaCnt)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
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
