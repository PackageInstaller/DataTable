namespace Cfg.Taskconf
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
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[ExprUtility.Xor((597055633), (597055631))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Taskconf.TaskCondition_CultivateFirstOverPressure.Descriptor;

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
			return ((Cfg.Taskconf.TaskCondition_CultivateFirstOverPressure)(this)).Equals((Cfg.Taskconf.TaskCondition_CultivateFirstOverPressure)(other as TaskCondition_CultivateFirstOverPressure));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_CultivateFirstOverPressure other)
		{
			int num = ((other == null) ? 1 : 4);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 2:
					num = ((((Cfg.Taskconf.TaskCondition_CultivateFirstOverPressure)(this)).Cnt == ((Cfg.Taskconf.TaskCondition_CultivateFirstOverPressure)(other)).Cnt) ? 5 : 0);
					break;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
				case 4:
					num = ((other != this) ? 2 : 3);
					break;
				case 5:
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
				default:
					num2 = 1;
					if (((Cfg.Taskconf.TaskCondition_CultivateFirstOverPressure)(this)).Cnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0039;
				case 2:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Taskconf.TaskCondition_CultivateFirstOverPressure)(this)).Cnt.GetHashCode()));
						goto IL_0039;
					}
					IL_0039:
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
						goto __obf_state_98_default;
			__obf_state_98_default:
				if (((Cfg.Taskconf.TaskCondition_CultivateFirstOverPressure)(this)).Cnt != 0)
				{
					goto __obf_state_98_0;
				}
				goto IL_002d;
			__obf_state_98_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_98_1:
				if (_unknownFields != null)
				{
					goto __obf_state_98_2;
				}
				return;
			__obf_state_98_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Taskconf.TaskCondition_CultivateFirstOverPressure)(this)).Cnt));
					goto IL_002d;
				}
			IL_002d:
				goto __obf_state_98_1;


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
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((Cfg.Taskconf.TaskCondition_CultivateFirstOverPressure)(this)).Cnt != 0)
					{
						num = 2;
						continue;
					}
					goto IL_002b;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Taskconf.TaskCondition_CultivateFirstOverPressure)(this)).Cnt));
					goto IL_002b;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_002b:
					num = 0;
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
						goto __obf_state_99_default;
			__obf_state_99_default:
				if (((Cfg.Taskconf.TaskCondition_CultivateFirstOverPressure)(other)).Cnt != 0)
				{
					goto __obf_state_99_1;
				}
				goto IL_0051;
			__obf_state_99_1:
				((Cfg.Taskconf.TaskCondition_CultivateFirstOverPressure)(this)).Cnt = (((Cfg.Taskconf.TaskCondition_CultivateFirstOverPressure)(other)).Cnt);
				goto IL_0051;
			__obf_state_99_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0051:
				goto __obf_state_99_2;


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
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					default:
						num = ((num2 != (uint)8) ? 0 : 2);
						continue;
					case 2:
						((Cfg.Taskconf.TaskCondition_CultivateFirstOverPressure)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
